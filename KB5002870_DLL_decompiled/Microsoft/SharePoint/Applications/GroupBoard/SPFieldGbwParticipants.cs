namespace Microsoft.SharePoint.Applications.GroupBoard;

internal class SPFieldGbwParticipants : SPFieldUser
{
	public SPFieldGbwParticipants(SPFieldCollection fields, string fieldName)
		: base(fields, fieldName)
	{
	}

	public SPFieldGbwParticipants(SPFieldCollection fields, string typeName, string displayName)
		: base(fields, typeName, displayName)
	{
	}

	internal SPFieldGbwParticipants(SPFieldCollection fields, int index)
		: base(fields, index)
	{
	}
}
