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
public class OWSDateField : OWSControl, IPostBackDataHandler
{
	private string m_strDisplayName = "";

	private string m_strValue = "";

	private bool m_fRequired;

	private bool m_fDateOnly;

	private bool m_fHideDescription;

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

	public bool DateOnly
	{
		get
		{
			return m_fDateOnly;
		}
		set
		{
			m_fDateOnly = value;
		}
	}

	public bool HideDescription
	{
		get
		{
			return m_fHideDescription;
		}
		set
		{
			m_fHideDescription = value;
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
		if (Context != null)
		{
			if (Value == "[Today]")
			{
				Value = DateTime.Now.ToString("u");
			}
			output.WriteLine("<script type=\"text/javascript\">");
			output.WriteLine("\tg_fld=new DateField(" + base.ParentOWSForm.Name + ", \"" + UniqueID + "\", \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(DisplayName) + "\", \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(Value) + "\");");
			output.WriteLine("\tg_fld.fDateOnly = " + DateOnly.ToString().ToLower() + ";");
			output.WriteLine("\tg_fld.fHideDescription = " + HideDescription.ToString().ToLower() + ";");
			output.WriteLine("\tg_fld.caltype = " + (int)SPControl.GetContextWeb(Context).RegionalSettings.CalendarType + ";");
			output.WriteLine("\tg_fld.fRequired = " + Required.ToString().ToLower() + ";");
			output.WriteLine("\tg_fld.BuildUI();");
			output.WriteLine("</script>");
		}
	}
}
