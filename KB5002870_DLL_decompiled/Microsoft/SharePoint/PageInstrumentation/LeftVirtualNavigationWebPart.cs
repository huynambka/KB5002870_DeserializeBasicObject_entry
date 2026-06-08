namespace Microsoft.SharePoint.PageInstrumentation;

internal class LeftVirtualNavigationWebPart : VirtualNavigationWebPart
{
	public override string Id => VirtualNavigationWebPart.LeftNavigationWebPartId;

	public override string Name => "QuickLaunchMenu";

	public override NavigationDirection Direction => NavigationDirection.LeftNavigation;

	public override string ListType => "QuickLaunchMenu";

	public LeftVirtualNavigationWebPart(PageImpressionManager piMgr)
	{
		base.PageImpressionManager = piMgr;
	}
}
