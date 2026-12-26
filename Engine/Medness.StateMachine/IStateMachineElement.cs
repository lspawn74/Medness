using Medness.StateMachine.Transitions;

namespace Medness.StateMachine
{
	public interface IStateMachineElement
	{
		IStateMachineElement NextElement { get; }

		void AddArrivingTransition(Transition transition);

		void AddLeavingTransition(Transition transition);

		void Execute();
	}
}
