namespace Microsoft.Search.Administration.CommandLine;

internal class RoleParameter : Parameter
{
	internal RoleParameter(ActionParameter dependentParameter)
		: base("role", new Field(null, required: false), new RegexValidator("^index$|^query$|^indexquery$"))
	{
	}
}
