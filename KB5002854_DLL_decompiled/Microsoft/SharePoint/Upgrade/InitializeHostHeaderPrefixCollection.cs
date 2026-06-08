namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.2.0")]
internal class InitializeHostHeaderPrefixCollection : SPWebServiceAction
{
	public override string Description => "Initialize the host header prefix collection.";

	public override void Upgrade()
	{
		base.Log.InfoTag(2458629u, "Initializing host header prefix collection.");
		base.WebService.InitializeHostHeaderPrefixCollection();
		base.WebService.Update();
		base.Log.InfoTag(2458630u, "Successfully initialized the host header prefix collection.");
	}
}
