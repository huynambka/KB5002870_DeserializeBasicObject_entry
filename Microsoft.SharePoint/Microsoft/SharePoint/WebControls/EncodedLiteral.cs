using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023D7 RID: 9175
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class EncodedLiteral : Literal
	{
		// Token: 0x17006C13 RID: 27667
		// (get) Token: 0x060168AF RID: 92335 RVA: 0x0089F8C0 File Offset: 0x0089DAC0
		// (set) Token: 0x060168B0 RID: 92336 RVA: 0x0089F8EB File Offset: 0x0089DAEB
		[DefaultValue("SPEncodeMethod.HtmlEncode")]
		[Category("Appearance")]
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

		// Token: 0x060168B1 RID: 92337 RVA: 0x0089F904 File Offset: 0x0089DB04
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			if (base.Mode == LiteralMode.PassThrough || base.Mode == LiteralMode.Encode)
			{
				throw new SPException(SPResource.GetString("EncodedLiteralNotSupportMode", new object[0]));
			}
			switch (this.EncodeMethod)
			{
			case SPEncodeMethod.NoEncode:
				output.Write(base.Text);
				return;
			case SPEncodeMethod.HtmlEncode:
				SPHttpUtility.HtmlEncode(base.Text, output);
				return;
			case SPEncodeMethod.HtmlEncodeAllowSimpleTextFormatting:
				SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(base.Text, output);
				return;
			case SPEncodeMethod.EcmaScriptStringLiteralEncode:
				SPHttpUtility.EcmaScriptStringLiteralEncode(base.Text, output);
				return;
			default:
				return;
			}
		}
	}
}
