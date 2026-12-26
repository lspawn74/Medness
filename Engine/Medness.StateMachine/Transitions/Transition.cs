namespace Medness.StateMachine.Transitions
{
	public class Transition
	{
		#region Fields

		private TransitionConditionCombo conditionCombo;

		#endregion

		#region Properties

		public IStateMachineElement Start { get; }
		public IStateMachineElement End { get; }

		#endregion

		#region Constructor

		/// <summary>
		/// Creates a new instance of class <see cref="Transition"/>.
		/// </summary>
		/// <param name="combo">Transition condition. (can be null)</param>
		/// <param name="startPoint">Transition Start point (state or junction).</param>
		/// <param name="endPoint">Transition End point (state or junction).</param>
		public Transition(TransitionConditionCombo combo, IStateMachineElement startPoint, IStateMachineElement endPoint)
		{
			ArgumentNullException.ThrowIfNull(startPoint);
			ArgumentNullException.ThrowIfNull(endPoint);

			conditionCombo = combo;
			Start = startPoint;
			End = endPoint;

			Start.AddLeavingTransition(this);
			End.AddArrivingTransition(this);
		}

		#endregion

		#region Public methods

		public bool Evaluate()
		{
			return conditionCombo.Execute();
		}

		#endregion
	}
}
