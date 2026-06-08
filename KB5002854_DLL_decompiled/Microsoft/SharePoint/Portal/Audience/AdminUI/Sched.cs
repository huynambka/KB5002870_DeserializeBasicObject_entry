using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Audience;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.UserProfiles.AdminUI;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Portal.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.Audience.AdminUI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class Sched : ProfileAdminPage
{
	private const string strStartCompilation = "StartComp";

	private const string strAudienceName = "AudienceName";

	protected PageLevelError PageLevelError1;

	protected InputForm InputForm1;

	protected InputFormButtonAtBottom btnOK;

	protected InputFormButtonAtBottom btnCancel;

	protected SPSJobScheduler AudienceCompileScheduler;

	protected ArrayList PageLevelErrorText = new ArrayList();

	private bool fIsFirstLoad;

	private bool fStartCompilation
	{
		get
		{
			return (bool)((Control)(object)this).ViewState["StartComp"];
		}
		set
		{
			((Control)(object)this).ViewState["StartComp"] = value;
		}
	}

	private string AudienceName
	{
		get
		{
			if (((Control)(object)this).ViewState["AudienceName"] != null)
			{
				return ((Control)(object)this).ViewState["AudienceName"].ToString();
			}
			return null;
		}
		set
		{
			((Control)(object)this).ViewState["AudienceName"] = value;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		try
		{
			InitializeComponent();
			base.OnInit(e);
		}
		catch (Microsoft.SharePoint.Portal.WebControls.UIException ex)
		{
			PageLevelErrorText.Add(ex.Message);
		}
		catch (SchedulerException)
		{
			PageLevelErrorText.Add(StringResourceManager.GetString((LocStringId)3692));
		}
		catch (UnauthorizedAccessException)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)3573;
		}
		catch (Exception ex4)
		{
			PageLevelErrorText.Add(StringResourceManager.GetString((LocStringId)2824));
			ULS.SendTraceTag(929593451u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "AudienceScheduleUI.OnInit()", ex4);
		}
	}

	private void InitializeComponent()
	{
		try
		{
			using (ServerApplication.BeginSecurityContext())
			{
				AudienceCompileScheduler.Job = ProfileAdminPage.CurrentApplication.GetJob<AudienceCompilationJob>();
			}
		}
		catch (Exception)
		{
			throw;
		}
		btnOK.Click += ButtonOK_Click;
		btnCancel.Click += ButtonCancel_Click;
	}

	protected override object LoadPageStateFromPersistenceMedium()
	{
		object result;
		try
		{
			result = ((Page)(object)this).LoadPageStateFromPersistenceMedium();
		}
		catch (Exception)
		{
			result = null;
			fIsFirstLoad = true;
		}
		return result;
	}

	protected override void OnLoad(EventArgs e)
	{
		if (fIsFirstLoad || !((Control)(object)this).Page.IsPostBack)
		{
			string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "__PAGEACTION__", (SPRequestParameterSource)1);
			fStartCompilation = value != null && string.Equals(value, "START");
			AudienceCompileScheduler.FirstLoad = true;
			string value2 = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "__AudienceName__", (SPRequestParameterSource)1);
			if (!string.IsNullOrEmpty(value2))
			{
				AudienceName = value2;
			}
		}
		((LayoutsPageBase)this).OnLoad(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		bool flag = false;
		try
		{
			if ((fIsFirstLoad || !((Control)(object)this).Page.IsPostBack) && fStartCompilation)
			{
				flag = true;
				_ = DateTime.Now;
				if (string.IsNullOrEmpty(AudienceName))
				{
					AudienceCompileScheduler.Run();
				}
				else
				{
					string[] array = (string[])Array.CreateInstance(typeof(string), 4);
					array[0] = ((SPPersistedObject)ProfileAdminPage.CurrentApplication).Id.ToString();
					array[1] = "1";
					array[2] = "1";
					array[3] = AudienceName;
					AudienceJob.RunAudienceJob(array);
				}
			}
		}
		catch (Microsoft.SharePoint.Portal.WebControls.UIException ex)
		{
			PageLevelErrorText.Add(ex.Message);
		}
		catch (SchedulerException)
		{
			PageLevelErrorText.Add(StringResourceManager.GetString((LocStringId)3692));
		}
		catch (UnauthorizedAccessException)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)3573;
		}
		catch (Exception ex4)
		{
			PageLevelErrorText.Add(StringResourceManager.GetString((LocStringId)2824));
			ULS.SendTraceTag(929593452u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "AudienceScheduleUI.OnPreRender(): {0}.", ex4);
		}
		foreach (string item in PageLevelErrorText)
		{
			PageLevelError1.ErrorText = item;
		}
		if (flag)
		{
			if (PageLevelErrorText.Count > 0)
			{
				AdminUIGlobal.Redirect((Page)(object)this, HttpEncodingUtility.UrlPathEncode("Audience_Main.aspx") + "?" + SPHttpUtility.UrlKeyValueEncode("ErrorText", (string)PageLevelErrorText[0]));
			}
			else
			{
				SPUtility.Redirect(PageInfo.GetUrlReferer(), (SPRedirectFlags)64, HttpContext.Current);
			}
		}
		base.OnPreRender(e);
	}

	private void ButtonOK_Click(object sender, EventArgs e)
	{
		string valueCheckType = SPRequestParameterUtility.GetValueCheckType<Guid>(HttpContext.Current.Request, "ApplicationID");
		try
		{
			SPUtility.ValidateFormDigest();
			if (((Control)(object)this).Page.IsValid)
			{
				AudienceCompileScheduler.Save();
				if (fStartCompilation)
				{
					AudienceCompileScheduler.Run();
				}
				AdminUIGlobal.Redirect((Page)(object)this, HttpEncodingUtility.UrlPathEncode("ManageUserProfileServiceApplication.aspx?") + SPHttpUtility.UrlKeyValueEncode("ApplicationID", valueCheckType));
			}
			else
			{
				PageLevelErrorText.Add(StringResourceManager.GetString((LocStringId)3562));
			}
		}
		catch (Microsoft.SharePoint.Portal.WebControls.UIException ex)
		{
			PageLevelErrorText.Add(ex.Message);
		}
		catch (SchedulerException)
		{
			PageLevelErrorText.Add(StringResourceManager.GetString((LocStringId)3692));
		}
		catch (UnauthorizedAccessException)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)3573;
		}
		catch (Exception ex4)
		{
			PageLevelErrorText.Add(StringResourceManager.GetString((LocStringId)2824));
			ULS.SendTraceTag(929593453u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "AudienceScheduleUI.ButtonOK_Click(): {0}.", ex4);
		}
	}

	private void ButtonCancel_Click(object sender, EventArgs e)
	{
		string valueCheckType = SPRequestParameterUtility.GetValueCheckType<Guid>(HttpContext.Current.Request, "ApplicationID");
		AdminUIGlobal.Redirect((Page)(object)this, HttpEncodingUtility.UrlPathEncode("ManageUserProfileServiceApplication.aspx?") + SPHttpUtility.UrlKeyValueEncode("ApplicationID", valueCheckType));
	}
}
