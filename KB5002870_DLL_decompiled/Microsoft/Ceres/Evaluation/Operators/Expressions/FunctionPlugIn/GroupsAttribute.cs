using System;

namespace Microsoft.Ceres.Evaluation.Operators.Expressions.FunctionPlugIn;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
public sealed class GroupsAttribute : Attribute
{
	public const string StringGroup = "String";

	public const string ConvertGroup = "Convert";

	public const string BooleanGroup = "Boolean";

	public const string EnvironmentGroup = "Environment";

	public const string ConditionalGroup = "Conditional";

	public const string CollectionsGroup = "Collections";

	public const string MathGroup = "Math";

	public const string XmlGroup = "Xml";

	public const string DateGroup = "Date";

	public const string QueryTransformGroup = "QueryTransform";

	public string Group { get; private set; }

	public GroupsAttribute(string group)
	{
		Group = group;
	}
}
