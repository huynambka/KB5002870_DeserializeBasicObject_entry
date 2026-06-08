using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.MobileControls;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class MobileProfilePropertyEMail : SPMobileLink
{
	private string m_strPropName;

	public string PropertyName
	{
		get
		{
			return m_strPropName;
		}
		set
		{
			m_strPropName = value;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		((MobileControl)this).OnPreRender(e);
		string valueProperty = MobileProfileProperty.GetValueProperty(((Control)(object)this).Page, m_strPropName);
		if (string.IsNullOrEmpty(valueProperty))
		{
			((Control)(object)this).Visible = false;
			return;
		}
		((TextControl)this).Text = SPMobileUtility.GetEllipsisString(valueProperty, 256);
		((Link)this).NavigateUrl = SPHttpUtility.UrlPathEncode("mailto:" + valueProperty, true, true);
	}
}
