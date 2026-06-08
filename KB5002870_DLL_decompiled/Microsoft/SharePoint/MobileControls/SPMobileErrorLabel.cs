using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileErrorLabel : MobileControl
{
	private string m_Message;

	private TextView m_TextView;

	protected virtual string Message
	{
		get
		{
			if (string.IsNullOrEmpty(m_Message))
			{
				m_Message = SPMobileUtility.GetErrorMessage(Context);
			}
			return m_Message;
		}
	}

	protected virtual TextView TextViewControl
	{
		get
		{
			if (m_TextView == null)
			{
				m_TextView = new TextView();
			}
			return m_TextView;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		string text = Message;
		if (string.IsNullOrEmpty(text))
		{
			string sourceQueryString = SPMobileUtility.GetSourceQueryString();
			if (string.IsNullOrEmpty(sourceQueryString))
			{
				text = SPResource.GetString("SafeModeFailedInitialize");
			}
			else
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				string format = SPResource.GetString("MobileRedirectUrlNotFoundError");
				text = string.Format(invariantCulture, format, new object[1] { sourceQueryString });
			}
		}
		TextViewControl.Text = text;
		Controls.Add(TextViewControl);
	}
}
