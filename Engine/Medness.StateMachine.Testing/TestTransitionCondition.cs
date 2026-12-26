using Medness.StateMachine.GameVariables;
using Medness.StateMachine.Transitions;

namespace Medness.StateMachine.Testing
{
	[TestClass]
	public class TestTransitionCondition
	{
		[TestMethod]
		public void TestNoCondition()
		{
			TransitionConditionBuilder tcb = new TransitionConditionBuilder();
			TransitionConditionCombo combo = tcb.Build();
			Assert.IsNotNull(combo);

			// Transition without any condition should be automatically true
			Assert.IsTrue(combo.Execute());
		}

		[TestMethod]
		public void TestSingleIntCondition()
		{
			GameVariableInt theInt = new GameVariableInt("theInt", 5);
			TransitionConditionBuilder tcb = new TransitionConditionBuilder();
			TransitionConditionCombo combo = tcb
				.FirstCondition(theInt, 1)
				.Build();
			Assert.IsFalse(combo.Execute());
			
			tcb = new TransitionConditionBuilder();
			combo = tcb
				.FirstCondition(theInt, 5)
				.Build();
			Assert.IsTrue(combo.Execute());
		}

		[TestMethod]
		public void TestSingleStringCondition()
		{
			GameVariableString theString = new GameVariableString("theString", "Don't Panic");
			TransitionConditionBuilder tcb = new TransitionConditionBuilder();
			TransitionConditionCombo combo = tcb
				.FirstCondition(theString, "Mostly Harmless")
				.Build();
			Assert.IsFalse(combo.Execute());

			tcb = new TransitionConditionBuilder();
			combo = tcb
				.FirstCondition(theString, "Don't Panic")
				.Build();
			Assert.IsTrue(combo.Execute());
		}


		[TestMethod]
		public void TestMultipleConditions()
		{
			GameVariableInt int1 = new GameVariableInt("int1", 5);
			GameVariableInt int2 = new GameVariableInt("int2", 42);
			GameVariableString string1 = new GameVariableString("string1", "Don't Panic");
			GameVariableString string2 = new GameVariableString("string2", "Mostly Harmless");
			TransitionConditionBuilder tcb = new TransitionConditionBuilder();
			TransitionConditionCombo combo = tcb
				.FirstCondition(int1, 0)
				.AndCondition(string1, "Don't Panic")
				.AndCondition(int2, 42)
				.AndCondition(string2, "Mostly Harmless")
				.Build();
			Assert.IsFalse(combo.Execute());

			tcb = new TransitionConditionBuilder();
			combo = tcb
				.FirstCondition(int1, 5)
				.AndCondition(string1, "Obiwan Kenobi")
				.AndCondition(int2, 42)
				.AndCondition(string2, "Mostly Harmless")
				.Build();
			Assert.IsFalse(combo.Execute());

			tcb = new TransitionConditionBuilder();
			combo = tcb
				.FirstCondition(int1, 5)
				.AndCondition(string1, "Don't Panic")
				.AndCondition(int2, 0)
				.AndCondition(string2, "Mostly Harmless")
				.Build();
			Assert.IsFalse(combo.Execute());

			tcb = new TransitionConditionBuilder();
			combo = tcb
				.FirstCondition(int1, 5)
				.AndCondition(string1, "Don't Panic")
				.AndCondition(int2, 42)
				.AndCondition(string2, "Obiwan Kenobi")
				.Build();
			Assert.IsFalse(combo.Execute());

			tcb = new TransitionConditionBuilder();
			combo = tcb
				.FirstCondition(int1, 5)
				.AndCondition(string1, "Don't Panic")
				.AndCondition(int2, 42)
				.AndCondition(string2, "Mostly Harmless")
				.Build();
			Assert.IsTrue(combo.Execute());

			tcb = new TransitionConditionBuilder();
			combo = tcb
				.FirstCondition(int1, 0)
				.AndCondition(string1, "Don't Panic")
				.OrCondition(int2, 42)
				.OrCondition(string2, "Mostly Harmless")
				.Build();
			Assert.IsTrue(combo.Execute());

			tcb = new TransitionConditionBuilder();
			combo = tcb
				.FirstCondition(int1, 5)
				.AndCondition(string1, "Obiwan Kenobi")
				.OrCondition(int2, 42)
				.OrCondition(string2, "Mostly Harmless")
				.Build();
			Assert.IsTrue(combo.Execute());

			tcb = new TransitionConditionBuilder();
			combo = tcb
				.FirstCondition(int1, 5)
				.AndCondition(string1, "Don't Panic")
				.OrCondition(int2, 0)
				.OrCondition(string2, "Mostly Harmless")
				.Build();
			Assert.IsTrue(combo.Execute());

			tcb = new TransitionConditionBuilder();
			combo = tcb
				.FirstCondition(int1, 5)
				.AndCondition(string1, "Don't Panic")
				.OrCondition(int2, 42)
				.OrCondition(string2, "Obiwan Kenobi")
				.Build();
			Assert.IsTrue(combo.Execute());

			tcb = new TransitionConditionBuilder();
			combo = tcb
				.FirstCondition(int1, 5)
				.AndCondition(string1, "Don't Panic")
				.OrCondition(int2, 42)
				.OrCondition(string2, "Mostly Harmless")
				.Build();
			Assert.IsTrue(combo.Execute());
		}
	}
}