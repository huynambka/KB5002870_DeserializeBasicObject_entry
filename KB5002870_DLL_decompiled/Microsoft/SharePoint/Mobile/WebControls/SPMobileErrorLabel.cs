using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileErrorLabel : System.Web.UI.WebControls.Label
{
	private string m_Message;

	private Microsoft.SharePoint.Mobile.Controls.Label m_TextView;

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

	protected virtual Microsoft.SharePoint.Mobile.Controls.Label TextViewControl
	{
		get
		{
			if (m_TextView == null)
			{
				m_TextView = new Microsoft.SharePoint.Mobile.Controls.Label();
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
				text = SPResource.GetString(CultureInfo.CurrentUICulture, "SafeModeFailedInitialize");
			}
			else
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				string format = SPResource.GetString(CultureInfo.CurrentUICulture, "MobileRedirectUrlNotFoundError");
				text = string.Format(invariantCulture, format, new object[1] { sourceQueryString });
			}
		}
		TextViewControl.Text = text;
		Controls.Add(TextViewControl);
	}
}
