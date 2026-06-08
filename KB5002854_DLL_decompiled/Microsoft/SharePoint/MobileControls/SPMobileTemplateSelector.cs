using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileTemplateSelector : SPMobileComponent
{
	private string m_ElementSeparator = "_";

	private string m_Prefix = string.Empty;

	private string m_Suffix = string.Empty;

	public virtual string ElementSeparator
	{
		get
		{
			return m_ElementSeparator;
		}
		set
		{
			m_ElementSeparator = value;
		}
	}

	public virtual string DefaultPrefix => "Mobile";

	public virtual string Prefix
	{
		get
		{
			if (string.IsNullOrEmpty(m_Prefix))
			{
				m_Prefix = DefaultPrefix;
			}
			return m_Prefix;
		}
		set
		{
			m_Prefix = value;
		}
	}

	public virtual string Suffix
	{
		get
		{
			if (string.IsNullOrEmpty(m_Suffix) && base.Form is SPMobileForm sPMobileForm)
			{
				m_Suffix = sPMobileForm.PageType.ToString();
			}
			return m_Suffix;
		}
		set
		{
			m_Suffix = value;
		}
	}

	public override string DefaultTemplateName => Prefix + ElementSeparator + "Default" + ElementSeparator + Suffix;
}
