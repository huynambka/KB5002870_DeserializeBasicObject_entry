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
public class MobileProfilePropertyPhone : Panel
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
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		string valueProperty = MobileProfileProperty.GetValueProperty(Page, m_strPropName);
		if (string.IsNullOrEmpty(valueProperty))
		{
			Visible = false;
		}
		else
		{
			PhoneCall phoneCall = new PhoneCall();
			try
			{
				phoneCall.PhoneNumber = valueProperty;
			}
			catch (ArgumentException)
			{
			}
			if (!string.IsNullOrEmpty(phoneCall.PhoneNumber))
			{
				Controls.Add(phoneCall);
			}
			else
			{
				SPMobileLabel val = new SPMobileLabel();
				((TextControl)(object)val).Text = SPMobileUtility.GetEllipsisString(valueProperty, 256);
				Controls.Add((Control)(object)val);
			}
		}
		base.OnPreRender(e);
	}
}
