using System;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F90 RID: 12176
	internal class DeleteMenuItemHandler
	{
		// Token: 0x0601D7F3 RID: 120819 RVA: 0x00A27BE1 File Offset: 0x00A25DE1
		internal DeleteMenuItemHandler(WebPart part)
		{
			this._part = part;
		}

		// Token: 0x0601D7F4 RID: 120820 RVA: 0x00A27BF0 File Offset: 0x00A25DF0
		internal void DeleteMenuOptionClick(object sender, EventArgs eventArgs)
		{
			WebPart.DeleteMenuOptionClick(this._part, sender, eventArgs);
		}

		// Token: 0x04018B42 RID: 101186
		private WebPart _part;
	}
}
