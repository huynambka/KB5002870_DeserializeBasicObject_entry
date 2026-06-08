using System;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This class has been deprecated.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class OWSNumberField : OWSControl, IPostBackDataHandler
{
	private string m_strDisplayName = "";

	private string m_strValue = "";

	private string m_strMin = "";

	private string m_strMax = "";

	private bool m_fRequired;

	public string DisplayName
	{
		get
		{
			return m_strDisplayName;
		}
		set
		{
			m_strDisplayName = value;
		}
	}

	public string Value
	{
		get
		{
			return m_strValue;
		}
		set
		{
			m_strValue = value;
		}
	}

	public string Min
	{
		get
		{
			return m_strMin;
		}
		set
		{
			m_strMin = value;
		}
	}

	public string Max
	{
		get
		{
			return m_strMax;
		}
		set
		{
			m_strMax = value;
		}
	}

	public bool Required
	{
		get
		{
			return m_fRequired;
		}
		set
		{
			m_fRequired = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public bool LoadPostData(string postDataKey, NameValueCollection postCollection)
	{
		string text = postCollection[postDataKey];
		if (text != null && text != "" && text != Value)
		{
			Value = text;
			return true;
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaisePostDataChangedEvent()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		output.WriteLine("<script type=\"text/javascript\">fld=new NumberField(" + base.ParentOWSForm.Name + ", \"" + UniqueID + "\", \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(DisplayName) + "\", \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(Value) + "\");");
		output.WriteLine("fld.wMin = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(Min) + "\";");
		output.WriteLine("fld.wMax = \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(Max) + "\";");
		output.WriteLine("fld.BuildUI();");
		output.WriteLine("</script>");
	}
}
