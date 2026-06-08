using System;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002279 RID: 8825
	public class ClientPivotControlMenuOption
	{
		// Token: 0x170066E2 RID: 26338
		// (get) Token: 0x06015A78 RID: 88696 RVA: 0x0084EAF1 File Offset: 0x0084CCF1
		// (set) Token: 0x06015A79 RID: 88697 RVA: 0x0084EAF9 File Offset: 0x0084CCF9
		public string DisplayText { get; set; }

		// Token: 0x170066E3 RID: 26339
		// (get) Token: 0x06015A7A RID: 88698 RVA: 0x0084EB02 File Offset: 0x0084CD02
		// (set) Token: 0x06015A7B RID: 88699 RVA: 0x0084EB0A File Offset: 0x0084CD0A
		public string Description { get; set; }

		// Token: 0x170066E4 RID: 26340
		// (get) Token: 0x06015A7C RID: 88700 RVA: 0x0084EB13 File Offset: 0x0084CD13
		// (set) Token: 0x06015A7D RID: 88701 RVA: 0x0084EB1B File Offset: 0x0084CD1B
		public string OnClickAction { get; set; }

		// Token: 0x170066E5 RID: 26341
		// (get) Token: 0x06015A7E RID: 88702 RVA: 0x0084EB24 File Offset: 0x0084CD24
		// (set) Token: 0x06015A7F RID: 88703 RVA: 0x0084EB2C File Offset: 0x0084CD2C
		public Uri ImageUrl { get; set; }

		// Token: 0x170066E6 RID: 26342
		// (get) Token: 0x06015A80 RID: 88704 RVA: 0x0084EB35 File Offset: 0x0084CD35
		// (set) Token: 0x06015A81 RID: 88705 RVA: 0x0084EB3D File Offset: 0x0084CD3D
		public string ImageAltText { get; set; }

		// Token: 0x170066E7 RID: 26343
		// (get) Token: 0x06015A82 RID: 88706 RVA: 0x0084EB46 File Offset: 0x0084CD46
		// (set) Token: 0x06015A83 RID: 88707 RVA: 0x0084EB4E File Offset: 0x0084CD4E
		public bool SelectedOption { get; set; }

		// Token: 0x170066E8 RID: 26344
		// (get) Token: 0x06015A84 RID: 88708 RVA: 0x0084EB57 File Offset: 0x0084CD57
		public ClientPivotControlMenuItemType MenuOptionType
		{
			get
			{
				return ClientPivotControlMenuItemType.MenuOption;
			}
		}
	}
}
