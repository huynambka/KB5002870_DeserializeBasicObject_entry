namespace Microsoft.SharePoint.Sharing;

internal class SPDenyList : SPAllowDenyList
{
	internal override SPAllowDenyItemType ListType => SPAllowDenyItemType.Deny;
}
