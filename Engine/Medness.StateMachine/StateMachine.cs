using Medness.StateMachine.Junctions;
using Medness.StateMachine.States;
using Medness.StateMachine.Transitions;

namespace Medness.StateMachine
{
	public class StateMachine
	{
		#region Fields

		private State entryPoint;
		private IStateMachineElement currentElement;

		#endregion

		#region Constructor

		public StateMachine()
		{

		}

		#endregion

		#region Public methods

		public void Execute()
		{
			// Execute all junctions until we get to a state
			// Junctions execution has to happen in the same step of execution
			while(currentElement is Junction junction)
			{
				junction.Execute();
				if (junction.NextElement == junction)
				{
					// FATAL ERROR ! Junction didn't found an exit to antoher state machine element !
					// The state machine is malformed.
					throw new ApplicationException("FATAL! Junction didn't found exit.");
				}
				currentElement = junction.NextElement;
			}

			// Execute state 
			if (currentElement is State state)
			{
				// Execute state entry, during, or exit actions if required
				state.Execute();
				currentElement = state.NextElement;
			}
		}

		#endregion
	}
}
