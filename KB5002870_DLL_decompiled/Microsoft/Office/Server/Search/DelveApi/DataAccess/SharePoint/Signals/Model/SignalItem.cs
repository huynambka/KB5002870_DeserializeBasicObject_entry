namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.Signals.Model;

internal sealed class SignalItem : JsonConvertibleWithId
{
	public SignalItem(string id)
	{
		base.Id = id;
	}
}
