namespace Microsoft.Office.Project.Server.Library;

public class Rules
{
	public enum RuleType
	{
		RuleTypeNone = 0,
		RuleTypeNewTaskAndAssignments = 1,
		RuleTypeDelegations = 2,
		RuleTypeUpdateTasks = 4,
		RuleTypeDeletes = 8
	}

	public enum ConditionType
	{
		ConditionTypeNone,
		ConditionTypeCompareWithFixedString,
		ConditionTypeCompareWithDatabaseColumn
	}

	public enum RuleListItemType
	{
		RuleListItemTypeProject,
		RuleListItemTypeResource,
		RuleListItemTypeDelegation
	}

	public enum FieldSource
	{
		SubmittedStaticAssignment,
		SubmittedStaticTask,
		SubmittedCustomFieldTask,
		PublishedStaticAssignment,
		PublishedStaticTask,
		PublishedCustomFieldTask,
		BaselineStaticTask,
		BaselineStaticAssignment
	}

	public enum ValueType
	{
		StringType,
		IntType,
		DateType,
		DoubleType,
		BoolType
	}

	public enum OperatorType
	{
		Equal,
		NotEqual,
		LessThan,
		GreaterThan,
		LessThanOrEqual,
		GreaterThanOrEqual
	}

	private static readonly char[] _InvalidCharacters = new char[2] { '[', ']' };

	public static char[] InvalidCharacters()
	{
		return (char[])_InvalidCharacters.Clone();
	}
}
