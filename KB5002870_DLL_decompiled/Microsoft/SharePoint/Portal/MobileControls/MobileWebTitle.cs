using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class MobileWebTitle : MobileControl
{
	private IMobileControlCreator m_controlCreator;

	private SPWeb m_web;

	private IMobileControlCreator ControlCreator
	{
		get
		{
			IMobileControlCreator obj = m_controlCreator ?? new MobileControlCreator();
			IMobileControlCreator result = obj;
			m_controlCreator = obj;
			return result;
		}
	}

	public string TitlePrefix { get; set; }

	private SPWeb Web
	{
		get
		{
			SPWeb obj = m_web ?? SPControl.GetContextWeb(Context);
			SPWeb result = obj;
			m_web = obj;
			return result;
		}
	}

	private bool IsPersonalPage
	{
		get
		{
			if (Web == null)
			{
				return false;
			}
			if (Web.WebTemplate.Equals("SPSPERS", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			return false;
		}
	}

	private bool IsProfilePage
	{
		get
		{
			if (Web == null)
			{
				return false;
			}
			if (Web.WebTemplate.Equals("SPSMSITEHOST", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			return false;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		Label label = ControlCreator.CreateLabelControl(TitlePrefix, bold: false, breakAfter: true);
		MobileControl mobileControl = null;
		string text = string.Empty;
		if (IsProfilePage || IsPersonalPage)
		{
			string ownerAccountName = MobileUtility.GetOwnerAccountName(Web, Page);
			UserProfile userProfile = ProfileLoader.GetProfileLoader().GetUserProfileManager().GetUserProfile(ownerAccountName);
			text = (string)userProfile["PreferredName"].Value;
		}
		mobileControl = ControlCreator.CreateLabelControl(text, bold: false, breakAfter: false);
		Panel child = ControlCreator.CreateFormattedControls(true, "{0}{1}", label, mobileControl);
		Controls.Add(child);
		base.Form.Title = SPHttpUtility.HtmlEncode(text);
	}
}
