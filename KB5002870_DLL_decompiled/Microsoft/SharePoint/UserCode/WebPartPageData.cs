using System;

namespace Microsoft.SharePoint.UserCode;

[Serializable]
internal sealed class WebPartPageData
{
	internal char PageIDSeparator;

	internal string SPWebPartManagerID;

	internal string SPWebPartManagerUniqueID;

	internal bool EnablePageProperties;

	internal object PageProperties;

	internal object PageStateCache;

	internal string FormID;

	internal string FormUniqueID;

	internal string ZoneId;

	internal bool ZoneAllowPersonalization;

	internal bool ZoneAllowCustomization;

	internal string ZoneHeaderText;

	internal bool ZoneAllowLayoutChange;

	internal byte ZonePartChromeType;

	internal byte ZoneLayoutOrientation;

	internal string ZoneContainerWidth;

	internal bool RenderToolPane;

	internal bool EditorPartApplyCalled;

	internal bool EditorPartSyncChangesCalled;

	internal string ToolPaneParentID;

	internal string ToolPaneParentUniqueID;

	internal string ToolPaneID;
}
