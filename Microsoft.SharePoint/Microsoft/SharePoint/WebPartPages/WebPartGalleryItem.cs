using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E8B RID: 11915
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class WebPartGalleryItem
	{
		// Token: 0x1700956C RID: 38252
		// (get) Token: 0x0601CD12 RID: 118034
		public abstract WebPartGallerySource Source { get; }

		// Token: 0x1700956D RID: 38253
		// (get) Token: 0x0601CD13 RID: 118035
		public abstract string Category { get; }

		// Token: 0x1700956E RID: 38254
		// (get) Token: 0x0601CD14 RID: 118036
		public abstract string Description { get; }

		// Token: 0x1700956F RID: 38255
		// (get) Token: 0x0601CD15 RID: 118037
		public abstract string IconUrl { get; }

		// Token: 0x17009570 RID: 38256
		// (get) Token: 0x0601CD16 RID: 118038
		public abstract string Id { get; }

		// Token: 0x17009571 RID: 38257
		// (get) Token: 0x0601CD17 RID: 118039
		public abstract bool IsRecommended { get; }

		// Token: 0x17009572 RID: 38258
		// (get) Token: 0x0601CD18 RID: 118040
		public abstract bool IsSafeAgainstScript { get; }

		// Token: 0x17009573 RID: 38259
		// (get) Token: 0x0601CD19 RID: 118041
		public abstract string V3PickerKey { get; }

		// Token: 0x17009574 RID: 38260
		// (get) Token: 0x0601CD1A RID: 118042
		public abstract string Title { get; }

		// Token: 0x17009575 RID: 38261
		// (get) Token: 0x0601CD1B RID: 118043
		internal abstract string ListTemplate { get; }

		// Token: 0x17009576 RID: 38262
		// (get) Token: 0x0601CD1C RID: 118044
		public abstract string RibbonCommand { get; }

		// Token: 0x17009577 RID: 38263
		// (get) Token: 0x0601CD1D RID: 118045
		// (set) Token: 0x0601CD1E RID: 118046
		public abstract string WebPartContent { get; set; }

		// Token: 0x0601CD1F RID: 118047
		public abstract string GetPreviewHtml();

		// Token: 0x17009578 RID: 38264
		// (get) Token: 0x0601CD20 RID: 118048
		public abstract string OnClientAdd { get; }

		// Token: 0x17009579 RID: 38265
		// (get) Token: 0x0601CD21 RID: 118049
		internal abstract bool SafeControlCheckEnabled { get; }

		// Token: 0x0601CD22 RID: 118050
		internal abstract bool IsSafeToAdd();

		// Token: 0x1700957A RID: 38266
		// (get) Token: 0x0601CD23 RID: 118051
		public abstract SPWeb CurrentWeb { get; }
	}
}
