using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023D5 RID: 9173
	[ParseChildren(false)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class FormattedString : SPControl
	{
		// Token: 0x17006C11 RID: 27665
		// (get) Token: 0x060168A8 RID: 92328 RVA: 0x0089F6F8 File Offset: 0x0089D8F8
		// (set) Token: 0x060168A9 RID: 92329 RVA: 0x0089F700 File Offset: 0x0089D900
		public string FormatText
		{
			get
			{
				return this.m_formatText;
			}
			set
			{
				this.m_formatText = value;
			}
		}

		// Token: 0x17006C12 RID: 27666
		// (get) Token: 0x060168AA RID: 92330 RVA: 0x0089F709 File Offset: 0x0089D909
		// (set) Token: 0x060168AB RID: 92331 RVA: 0x0089F734 File Offset: 0x0089D934
		[Category("Appearance")]
		[DefaultValue("SPEncodeMethod.HtmlEncode")]
		public SPEncodeMethod EncodeMethod
		{
			get
			{
				if (this.ViewState["EncodeMethod"] == null)
				{
					return SPEncodeMethod.HtmlEncode;
				}
				return (SPEncodeMethod)this.ViewState["EncodeMethod"];
			}
			set
			{
				this.ViewState["EncodeMethod"] = value;
			}
		}

		// Token: 0x060168AC RID: 92332 RVA: 0x0089F74C File Offset: 0x0089D94C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			FormattedString.RenderFormattedString(output, this.ClientID, this.FormatText, this.EncodeMethod, this.Controls);
		}

		// Token: 0x060168AD RID: 92333 RVA: 0x0089F76C File Offset: 0x0089D96C
		internal static void RenderFormattedString(HtmlTextWriter output, string ClientID, string FormatText, SPEncodeMethod EncodeMethod, ControlCollection Controls)
		{
			if (string.IsNullOrEmpty(FormatText))
			{
				return;
			}
			string[] array = new string[Controls.Count];
			int num = 0;
			StringBuilder stringBuilder = new StringBuilder();
			HtmlTextWriter htmlTextWriter = new HtmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
			foreach (object obj in Controls)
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
			string text = null;
			switch (EncodeMethod)
			{
			case SPEncodeMethod.NoEncode:
				text = FormatText;
				break;
			case SPEncodeMethod.HtmlEncode:
				text = SPHttpUtility.HtmlEncode(FormatText);
				break;
			case SPEncodeMethod.HtmlEncodeAllowSimpleTextFormatting:
				text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(FormatText);
				break;
			case SPEncodeMethod.EcmaScriptStringLiteralEncode:
				text = SPHttpUtility.EcmaScriptStringLiteralEncode(FormatText);
				break;
			}
			output.AddAttribute(HtmlTextWriterAttribute.Id, ClientID);
			output.RenderBeginTag(HtmlTextWriterTag.Span);
			string text2 = string.Empty;
			try
			{
				text2 = string.Format(CultureInfo.InvariantCulture, text, array);
			}
			catch (FormatException)
			{
				text2 = string.Format(CultureInfo.InvariantCulture, SPUtility.EscapeForStringFormat(text), array);
			}
			output.Write(text2);
			output.RenderEndTag();
		}

		// Token: 0x0400E699 RID: 59033
		private string m_formatText;
	}
}
