namespace Microsoft.SharePoint.Upgrade;

[Phase(-1)]
[TargetUpgradableObject(typeof(SPWeb))]
internal class SPWebTemplateSequenceForWeb : SPWebTemplateSequence
{
	internal override SPWeb Web => base.UpgradableObject as SPWeb;

	internal override SPSite Site => Web.Site;
}
