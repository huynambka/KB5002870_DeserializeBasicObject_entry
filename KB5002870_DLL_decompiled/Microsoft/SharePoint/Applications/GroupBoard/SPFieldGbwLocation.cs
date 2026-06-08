namespace Microsoft.SharePoint.Applications.GroupBoard;

internal class SPFieldGbwLocation : SPFieldText
{
	public SPFieldGbwLocation(SPFieldCollection fields, string fieldName)
		: base(fields, fieldName)
	{
	}

	public SPFieldGbwLocation(SPFieldCollection fields, string typeName, string displayName)
		: base(fields, typeName, displayName)
	{
	}

	internal SPFieldGbwLocation(SPFieldCollection fields, int index)
		: base(fields, index)
	{
	}
}
