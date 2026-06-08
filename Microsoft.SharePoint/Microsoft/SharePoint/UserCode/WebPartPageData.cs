using System;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F65 RID: 8037
	[Serializable]
	internal sealed class WebPartPageData
	{
		// Token: 0x0400CFE6 RID: 53222
		internal char PageIDSeparator;

		// Token: 0x0400CFE7 RID: 53223
		internal string SPWebPartManagerID;

		// Token: 0x0400CFE8 RID: 53224
		internal string SPWebPartManagerUniqueID;

		// Token: 0x0400CFE9 RID: 53225
		internal bool EnablePageProperties;

		// Token: 0x0400CFEA RID: 53226
		internal object PageProperties;

		// Token: 0x0400CFEB RID: 53227
		internal object PageStateCache;

		// Token: 0x0400CFEC RID: 53228
		internal string FormID;

		// Token: 0x0400CFED RID: 53229
		internal string FormUniqueID;

		// Token: 0x0400CFEE RID: 53230
		internal string ZoneId;

		// Token: 0x0400CFEF RID: 53231
		internal bool ZoneAllowPersonalization;

		// Token: 0x0400CFF0 RID: 53232
		internal bool ZoneAllowCustomization;

		// Token: 0x0400CFF1 RID: 53233
		internal string ZoneHeaderText;

		// Token: 0x0400CFF2 RID: 53234
		internal bool ZoneAllowLayoutChange;

		// Token: 0x0400CFF3 RID: 53235
		internal byte ZonePartChromeType;

		// Token: 0x0400CFF4 RID: 53236
		internal byte ZoneLayoutOrientation;

		// Token: 0x0400CFF5 RID: 53237
		internal string ZoneContainerWidth;

		// Token: 0x0400CFF6 RID: 53238
		internal bool RenderToolPane;

		// Token: 0x0400CFF7 RID: 53239
		internal bool EditorPartApplyCalled;

		// Token: 0x0400CFF8 RID: 53240
		internal bool EditorPartSyncChangesCalled;

		// Token: 0x0400CFF9 RID: 53241
		internal string ToolPaneParentID;

		// Token: 0x0400CFFA RID: 53242
		internal string ToolPaneParentUniqueID;

		// Token: 0x0400CFFB RID: 53243
		internal string ToolPaneID;
	}
}
