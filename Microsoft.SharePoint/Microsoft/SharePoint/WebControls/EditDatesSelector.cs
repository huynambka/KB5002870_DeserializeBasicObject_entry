using System;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200228C RID: 8844
	public class EditDatesSelector : PlaceHolder
	{
		// Token: 0x17006738 RID: 26424
		// (get) Token: 0x06015B7A RID: 88954 RVA: 0x00852260 File Offset: 0x00850460
		// (set) Token: 0x06015B7B RID: 88955 RVA: 0x00852268 File Offset: 0x00850468
		public bool RenderInEditDatesMode
		{
			get
			{
				return this.m_renderInEditDatesMode;
			}
			set
			{
				this.m_renderInEditDatesMode = value;
				this.SetVisibility();
			}
		}

		// Token: 0x06015B7C RID: 88956 RVA: 0x00852277 File Offset: 0x00850477
		private void SetVisibility()
		{
			this.Visible = (SPRequestParameterUtility.QueryStringEquals(this.Context.Request, "EditDates", "1", StringComparison.OrdinalIgnoreCase) ? this.RenderInEditDatesMode : (!this.RenderInEditDatesMode));
		}

		// Token: 0x06015B7D RID: 88957 RVA: 0x008522AD File Offset: 0x008504AD
		public EditDatesSelector()
		{
			this.SetVisibility();
		}

		// Token: 0x0400DFE2 RID: 57314
		private bool m_renderInEditDatesMode;
	}
}
