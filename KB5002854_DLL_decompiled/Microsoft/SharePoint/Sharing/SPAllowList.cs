namespace Microsoft.SharePoint.Sharing;

internal class SPAllowList : SPAllowDenyList
{
	internal override SPAllowDenyItemType ListType => SPAllowDenyItemType.Allow;
}
