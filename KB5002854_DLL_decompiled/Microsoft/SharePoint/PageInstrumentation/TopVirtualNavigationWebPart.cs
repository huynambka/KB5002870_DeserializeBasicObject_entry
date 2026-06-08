namespace Microsoft.SharePoint.PageInstrumentation;

internal class TopVirtualNavigationWebPart : VirtualNavigationWebPart
{
	public override string Id => VirtualNavigationWebPart.TopNavigationWebPartId;

	public override string Name => "TopNavMenu";

	public override NavigationDirection Direction => NavigationDirection.TopNavigation;

	public override string ListType => "TopNavMenu";

	public TopVirtualNavigationWebPart(PageImpressionManager piMgr)
	{
		base.PageImpressionManager = piMgr;
	}
}
