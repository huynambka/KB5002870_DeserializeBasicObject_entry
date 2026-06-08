using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E63 RID: 11875
	internal class LabelTagControl : Control
	{
		// Token: 0x0601CAEE RID: 117486 RVA: 0x009C8EA8 File Offset: 0x009C70A8
		public LabelTagControl(Control forCtl, string labelText)
		{
			this.forControl = forCtl;
			this.RenderFor = !(forCtl is DropDownList);
			this.Text = labelText;
		}

		// Token: 0x0601CAEF RID: 117487 RVA: 0x009C8F08 File Offset: 0x009C7108
		private void RenderHelper(HtmlTextWriter output)
		{
			string text = "for=\"" + this.forControl.ClientID + "\"";
			if (!this.RenderFor)
			{
				text = "";
			}
			string text2 = "";
			if (this.Title != null && this.Title.Length > 0)
			{
				string text3;
				if (this.RenderEncoded)
				{
					text3 = SPHttpUtility.HtmlEncode(this.Title);
				}
				else
				{
					text3 = this.Title;
				}
				text2 = " title=\"" + text3 + "\"";
			}
			output.Write("<label " + text);
			output.Write(SPHttpUtility.NoEncode(text2));
			if (!this.Display)
			{
				output.Write(" style='display:none;'");
			}
			output.Write(">");
			if (this.RenderEncoded)
			{
				output.Write(SPHttpUtility.HtmlEncode(this.Text));
			}
			else
			{
				output.Write(this.Text);
			}
			this.RenderChildren(output);
			output.Write("</label>");
		}

		// Token: 0x0601CAF0 RID: 117488 RVA: 0x009C9004 File Offset: 0x009C7204
		protected override void Render(HtmlTextWriter output)
		{
			this.RenderHelper(output);
			if (this.forControl is DropDownList && Utility.BrowserIsIE(this.Context.Request.Browser))
			{
				new LabelTagControl(this.forControl, this.Text)
				{
					Display = false,
					RenderFor = true
				}.RenderHelper(output);
			}
		}

		// Token: 0x04017EE4 RID: 98020
		private Control forControl;

		// Token: 0x04017EE5 RID: 98021
		public string Title = "";

		// Token: 0x04017EE6 RID: 98022
		public string Text = "";

		// Token: 0x04017EE7 RID: 98023
		public bool Display = true;

		// Token: 0x04017EE8 RID: 98024
		public bool RenderFor = true;

		// Token: 0x04017EE9 RID: 98025
		internal bool RenderEncoded = true;
	}
}
