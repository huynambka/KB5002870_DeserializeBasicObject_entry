using System;
using System.Security.Permissions;
using System.Web;
using System.Web.Configuration;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileNavigation : SPMobileComponent
{
	private string m_Text = string.Empty;

	private string m_AccessKey = string.Empty;

	private string m_AccessKeySymbol = string.Empty;

	public virtual string Text
	{
		get
		{
			return m_Text;
		}
		set
		{
			m_Text = value;
		}
	}

	protected HttpCapabilitiesBase Capability => Page.Request.Browser;

	public virtual string AccessKey
	{
		get
		{
			return m_AccessKey;
		}
		set
		{
			m_AccessKey = value;
		}
	}

	public virtual string AccessKeySymbol
	{
		get
		{
			if (string.IsNullOrEmpty(m_AccessKeySymbol))
			{
				m_AccessKeySymbol = "[" + AccessKey + "]";
			}
			return m_AccessKeySymbol;
		}
		set
		{
			m_AccessKeySymbol = value;
		}
	}

	public virtual string TextWithAccessKey
	{
		get
		{
			if (!string.IsNullOrEmpty(AccessKey) && Capability != null && Capability.SupportsAccesskeyAttribute)
			{
				return AccessKeySymbol + " " + Text;
			}
			return Text;
		}
	}

	protected virtual bool DisplayNavigation => true;

	protected virtual MobileControl AddAccessKey(MobileControl navigation)
	{
		if (navigation != null && Capability != null && Capability.SupportsAccesskeyAttribute)
		{
			navigation.CustomAttributes.Add("AccessKey", AccessKey);
		}
		return navigation;
	}
}
