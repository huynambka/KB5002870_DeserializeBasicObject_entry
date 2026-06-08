namespace Microsoft.SharePoint.Upgrade;

[Phase(-1)]
[TargetUpgradableObject(typeof(SPSite))]
internal class SPWebTemplateSequenceForSite : SPWebTemplateSequence
{
	internal override SPSite Site => base.UpgradableObject as SPSite;

	internal override SPWeb Web => Site.RootWeb;
}
