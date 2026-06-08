using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ToolbarRefreshButton : ToolbarImageButton, ToolbarButton.IRibbonEnabled
{
	internal override ToolbarButtonAction Action => ToolbarButtonAction.refresh;

	protected override InfoPathResourceManager.Ids DefaultCaptionId => InfoPathResourceManager.Ids.ToolbarButtonDefaultCaptionRefresh;

	protected override SQMDP SqmId => SQMDP.DATAID_IPFSCHROMENUMTOTALPOSTBACKBUTTONS;

	protected override ServerFile Image => ServerFile.RefreshImage;

	public RibbonDefinition.CommandIndex RibbonCommand => RibbonDefinition.CommandIndex.Update;

	public string RibbonControlId => RibbonDefinition.UpdateControlId;

	public string RibbonGroupId => RibbonDefinition.UpdateGroupId;

	internal ToolbarRefreshButton(Toolbar toolbar, string caption, string accessKey)
		: base(toolbar, caption, accessKey)
	{
	}
}
