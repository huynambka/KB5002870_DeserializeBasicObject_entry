namespace Microsoft.Web.CommandUI;

internal class VisibilityRecord
{
	public string Id;

	public string Context;

	public VisibilityRecord(string id, string context)
	{
		Id = id;
		Context = context;
	}
}
