using Medness.StateMachine.Transitions;

namespace Medness.StateMachine.States
{
	public class State : IStateMachineElement
	{
		#region Fields

		private Action entryAction;
		private Action duringAction;
		private Action exitAction;

		private bool stateActive;

		private List<Transition> transitionEntering = [];
		private List<Transition> transitionExiting = [];

		#endregion

		#region Properties

		public IStateMachineElement NextElement { get; private set; }

		#endregion

		#region Constructor

		/// <summary>
		/// Creates an new instance of class <see cref="State"/>.
		/// </summary>
		/// <param name="entry">Action executed after the state has been entered. (can be null)</param>
		/// <param name="during">Action executed at each step during the time the state is active. (can be null)</param>
		/// <param name="exit">Action executed just before leaving the state. (can be null)</param>
		public State(Action entry, Action during, Action exit)
		{
			entryAction = entry;
			duringAction = during;
			exitAction = exit;

			stateActive = false;
		}

		#endregion

		#region Public methods

		public void Execute()
		{
			// Evaluate entry action once
			if (!stateActive)
			{
				Enter();
				stateActive = true;
			}

			// Evalute during action
			if (duringAction != null)
				duringAction.Invoke();

			// Evaluate exit action if a transition is valid
			EvaluateLeavingTransitions();
			if (NextElement != this)
			{
				Exit();
				stateActive = false;
			}

		}

		public void AddArrivingTransition(Transition transition)
		{
			transitionEntering.Add(transition);
		}

		public void AddLeavingTransition(Transition transition)
		{
			transitionExiting.Add(transition);
		}

		#endregion

		#region Subroutines

		private void EvaluateLeavingTransitions()
		{
			foreach (Transition transition in transitionExiting)
			{
				if (transition.Evaluate())
				{
					NextElement = transition.End;
					break;
				}
			}
		}

		private void Enter()
		{
			if (entryAction != null)
				entryAction.Invoke();
		}

		private void Exit()
		{
			if (exitAction != null)
				exitAction.Invoke();
		}

		#endregion
	}
}
