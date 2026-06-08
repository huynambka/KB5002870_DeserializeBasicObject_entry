using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class CommunitySettingsPage : LayoutsPageBase
{
	protected InputFormSection AutoApprovalSection;

	protected InputFormSection ReportAbuseSection;

	protected CheckBox CheckEnableAutoApproval;

	protected CheckBox CheckEnableReportAbuse;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)1073741824;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		((Control)(object)this).Page.ViewStateUserKey = null;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected O, but got Unknown
		((LayoutsPageBase)this).OnLoad(e);
		SPWeb web = SPContext.Current.Web;
		DateTimeControl val = (DateTimeControl)FindNestedControl("establishedDate", ((Control)(object)this).Page);
		CommunityUtils.SetDateTimeControlSettings(SPContext.Current, val);
		if (((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		DateTime selectedDate = web.Created;
		if (web.AllProperties[CommunitiesConstants.CommunityEstablishedDateKey] != null)
		{
			selectedDate = (DateTime)web.AllProperties[CommunitiesConstants.CommunityEstablishedDateKey];
			selectedDate = web.RegionalSettings.TimeZone.UTCToLocalTime(selectedDate);
		}
		val.SelectedDate = selectedDate;
		if (web.IsRootWeb)
		{
			((Control)(object)AutoApprovalSection).Visible = true;
			CheckEnableAutoApproval.Checked = CommunityUtils.IsAutoApprovalEnabled(web);
			if (web.AssociatedVisitorGroup != null)
			{
				FormattedString val2 = (FormattedString)FindNestedControl("AutoApprovalDesc", ((Control)(object)this).Page);
				val2.EncodeMethod = (SPEncodeMethod)0;
				val2.FormatText = SPEncode.NoEncode(string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString((LocStringId)8188), new object[2]
				{
					"<a href=\"" + SPUtility.GetWebLayoutsFolder(((UnsecuredLayoutsPageBase)this).Web) + "people.aspx?MembershipGroupId=" + ((SPMember)web.AssociatedVisitorGroup).ID + "\">",
					"</a>"
				}));
			}
		}
		if (web.Features[CommunitiesConstants.AbuseReportsList_FeatureId] != null)
		{
			((Control)(object)ReportAbuseSection).Visible = true;
			CheckEnableReportAbuse.Checked = CommunityUtils.IsReportAbuseEnabled(web);
		}
	}

	private Control FindNestedControl(string id, Control parentControl)
	{
		if (parentControl.ID == id)
		{
			return parentControl;
		}
		foreach (Control control2 in parentControl.Controls)
		{
			Control control = FindNestedControl(id, control2);
			if (control != null)
			{
				return control;
			}
		}
		return null;
	}

	protected void BtnSave_Click(object sender, EventArgs e)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		DateTimeControl ctrl = (DateTimeControl)FindNestedControl("establishedDate", ((Control)(object)this).Page);
		SPWeb web = SPContext.Current.Web;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			SPSite val = new SPSite(web.Site.ID);
			try
			{
				SPWeb val2 = val.OpenWeb(web.ID);
				try
				{
					val2.AllowUnsafeUpdates = true;
					val2.AllProperties[CommunitiesConstants.CommunityEstablishedDateKey] = val2.RegionalSettings.TimeZone.LocalTimeToUTC(ctrl.SelectedDate);
					if (val2.IsRootWeb && CheckEnableAutoApproval.Enabled)
					{
						val2.AllProperties[CommunitiesConstants.CommunityEnableAutoApprovalKey] = CheckEnableAutoApproval.Checked.ToString();
					}
					if (val2.Features[CommunitiesConstants.AbuseReportsList_FeatureId] != null && CheckEnableReportAbuse.Checked != CommunityUtils.IsReportAbuseEnabled(val2))
					{
						val2.AllProperties[CommunitiesConstants.CommunityEnableReportAbuseKey] = CheckEnableReportAbuse.Checked.ToString();
						FunctionalityEnablers.EnableDisableAbuseReports(val2, CheckEnableReportAbuse.Checked);
					}
					val2.Update();
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		Redirect();
	}

	protected void BtnCancel_Click(object sender, EventArgs e)
	{
		Redirect();
	}

	private static void Redirect()
	{
		SPUtility.Redirect("settings.aspx", (SPRedirectFlags)21, HttpContext.Current);
	}
}
