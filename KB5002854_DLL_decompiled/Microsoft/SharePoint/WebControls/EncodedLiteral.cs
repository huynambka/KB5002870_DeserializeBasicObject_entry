using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class EncodedLiteral : Literal
{
	[Category("Appearance")]
	[DefaultValue("SPEncodeMethod.HtmlEncode")]
	public SPEncodeMethod EncodeMethod
	{
		get
		{
			if (ViewState["EncodeMethod"] == null)
			{
				return SPEncodeMethod.HtmlEncode;
			}
			return (SPEncodeMethod)ViewState["EncodeMethod"];
		}
		set
		{
			ViewState["EncodeMethod"] = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		if (base.Mode == LiteralMode.PassThrough || base.Mode == LiteralMode.Encode)
		{
			throw new SPException(SPResource.GetString("EncodedLiteralNotSupportMode"));
		}
		switch (EncodeMethod)
		{
		case SPEncodeMethod.NoEncode:
			output.Write(base.Text);
			break;
		case SPEncodeMethod.HtmlEncode:
			SPHttpUtility.HtmlEncode(base.Text, output);
			break;
		case SPEncodeMethod.HtmlEncodeAllowSimpleTextFormatting:
			SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(base.Text, output);
			break;
		case SPEncodeMethod.EcmaScriptStringLiteralEncode:
			SPHttpUtility.EcmaScriptStringLiteralEncode(base.Text, output);
			break;
		}
	}
}
