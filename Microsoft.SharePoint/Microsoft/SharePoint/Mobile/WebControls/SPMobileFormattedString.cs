using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x0200259E RID: 9630
	[ParseChildren(false)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileFormattedString : WebControl
	{
		// Token: 0x170070EC RID: 28908
		// (get) Token: 0x060178A0 RID: 96416 RVA: 0x008F6C35 File Offset: 0x008F4E35
		// (set) Token: 0x060178A1 RID: 96417 RVA: 0x008F6C3D File Offset: 0x008F4E3D
		public string FormatText
		{
			get
			{
				return this.m_FormatText;
			}
			set
			{
				this.m_FormatText = value;
			}
		}

		// Token: 0x060178A2 RID: 96418 RVA: 0x008F6C48 File Offset: 0x008F4E48
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			string[] array = new string[this.Controls.Count];
			StringBuilder stringBuilder = new StringBuilder();
			HtmlTextWriter htmlTextWriter = new HtmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
			int num = 0;
			foreach (object obj in this.Controls)
			{
				Control control = (Control)obj;
				if (!(control is LiteralControl))
				{
					stringBuilder.Length = 0;
					control.RenderControl(htmlTextWriter);
					htmlTextWriter.Flush();
					array[num] = stringBuilder.ToString();
					num++;
				}
			}
			string text = string.Format(CultureInfo.InvariantCulture, this.FormatText, array);
			output.Write(text);
		}

		// Token: 0x0400F22E RID: 61998
		private string m_FormatText = string.Empty;
	}
}
