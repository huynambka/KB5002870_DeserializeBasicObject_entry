namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.Signals.Model;

internal sealed class SignalActor : JsonConvertibleWithId
{
	public SignalActor(string id)
	{
		base.Id = id;
	}
}
