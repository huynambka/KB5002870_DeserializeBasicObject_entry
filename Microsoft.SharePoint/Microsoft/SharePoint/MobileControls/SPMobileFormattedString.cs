using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002646 RID: 9798
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[ParseChildren(false)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileFormattedString : MobileControl
	{
		// Token: 0x170072B2 RID: 29362
		// (get) Token: 0x06017C86 RID: 97414 RVA: 0x00905294 File Offset: 0x00903494
		// (set) Token: 0x06017C87 RID: 97415 RVA: 0x0090529C File Offset: 0x0090349C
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

		// Token: 0x06017C88 RID: 97416 RVA: 0x009052A8 File Offset: 0x009034A8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			string[] array = new string[this.Controls.Count];
			StringBuilder stringBuilder = new StringBuilder();
			HtmlTextWriter htmlTextWriter = base.MobilePage.Adapter.CreateTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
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

		// Token: 0x0400F2F1 RID: 62193
		private string m_FormatText = string.Empty;
	}
}
