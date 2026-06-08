using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F64 RID: 12132
	internal struct ToolBarButton
	{
		// Token: 0x0601D699 RID: 120473 RVA: 0x00A1DD7D File Offset: 0x00A1BF7D
		public ToolBarButton(string id, string caption, string onclick, bool selected)
		{
			this.Id = id;
			this.Caption = caption;
			this.OnClick = onclick;
			this.Selected = selected;
		}

		// Token: 0x04018A4C RID: 100940
		public string Id;

		// Token: 0x04018A4D RID: 100941
		public string Caption;

		// Token: 0x04018A4E RID: 100942
		public string OnClick;

		// Token: 0x04018A4F RID: 100943
		public bool Selected;
	}
}
