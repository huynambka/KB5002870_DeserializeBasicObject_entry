using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class FormattedStringWithListType : Control
{
	private string m_str;

	public string String
	{
		get
		{
			return m_str;
		}
		set
		{
			m_str = value;
		}
	}

	public bool LowerCase
	{
		get
		{
			object obj = ViewState["LowerCase"];
			if (obj == null)
			{
				return true;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["LowerCase"] = value;
		}
	}

	public bool AllowSimpleTextFormatting
	{
		get
		{
			object obj = ViewState["AllowSimpleTextFormatting"];
			if (obj == null)
			{
				return false;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["AllowSimpleTextFormatting"] = value;
		}
	}

	private SPList List => SPControl.GetContextWeb(Context).Lists[SPRequestParameterUtility.GetValue<Guid?>(Context.Request, "List").Value];

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		string valueToEncode = SPUtility.FormatStringWithListType(m_str, List, LowerCase);
		if (AllowSimpleTextFormatting)
		{
			SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(valueToEncode, output);
		}
		else
		{
			SPHttpUtility.HtmlEncode(valueToEncode, output);
		}
	}
}
