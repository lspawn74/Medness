using Medness.StateMachine.Transitions;

namespace Medness.StateMachine.Junctions
{
	public class Junction : IStateMachineElement
	{
		#region Fields

		private List<Transition> transitionEntering = [];
		private List<Transition> transitionExiting = [];

		#endregion

		#region Properties

		public IStateMachineElement NextElement {  get; private set; }

		#endregion

		#region Constructor

		/// <summary>
		/// Creates an new instance of class <see cref="Junction"/>.
		/// </summary>
		public Junction()
		{
			NextElement = this;
		}

		#endregion

		#region Public methods

		public void Execute()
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

		public void AddArrivingTransition(Transition transition)
		{
			transitionEntering.Add(transition);
		}

		public void AddLeavingTransition(Transition transition)
		{
			transitionExiting.Add(transition);
		}

		#endregion
	}
}
