namespace Microsoft.SharePoint.Applications.GroupBoard;

internal class SPFieldGbwSRDateTime : SPFieldDateTime
{
	public SPFieldGbwSRDateTime(SPFieldCollection fields, string fieldName)
		: base(fields, fieldName)
	{
	}

	public SPFieldGbwSRDateTime(SPFieldCollection fields, string typeName, string displayName)
		: base(fields, typeName, displayName)
	{
	}

	internal SPFieldGbwSRDateTime(SPFieldCollection fields, int index)
		: base(fields, index)
	{
	}
}
