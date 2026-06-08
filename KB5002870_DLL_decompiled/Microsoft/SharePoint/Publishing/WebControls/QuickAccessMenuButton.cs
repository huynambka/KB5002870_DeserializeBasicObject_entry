namespace Microsoft.SharePoint.Publishing.WebControls;

internal class QuickAccessMenuButton : PublishingMenuItem
{
	internal QuickAccessMenuButton(ConsoleHierarchyData data, object item)
		: base(data, item)
	{
		PublishingButton child = new PublishingButton
		{
			ClientOnClickScript = base.ClientOnClickScript,
			NavigateUrl = base.NavigateUrl,
			ImageUrl = base.ImageUrl,
			ID = ID,
			DisplayText = base.DisplayText
		};
		Controls.Add(child);
	}
}
