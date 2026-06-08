using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web.UI;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Internal.UI;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.UserProfiles.ADImport;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.UserProfiles.AdminUI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class SetImport : ProfileAdminPage
{
	[Flags]
	private enum CommitStatus
	{
		Source = 1,
		Account = 2,
		Incremental = 4,
		FullSchedule = 0x100,
		IncrementalSchedule = 0x200
	}

	protected PageLevelError PageLevelError1;

	protected InputFormButtonAtBottom btnOK;

	protected InputFormButtonAtBottom btnCancel;

	protected SPSJobScheduler FullImportScheduler;

	private CommitStatus Commited;

	protected override void OnInit(EventArgs e)
	{
		Commited = (CommitStatus)0;
		InitializeComponent();
		base.OnInit(e);
	}

	protected override bool CheckForExternalProfileSynchronization()
	{
		return true;
	}

	protected override bool CheckForSyncServiceRunning()
	{
		return !ProfileAdminPage.CurrentApplicationProxy.NoILMUsed;
	}

	private void InitializeComponent()
	{
		try
		{
			_InitSchedulerControl();
			btnOK.Click += ButtonOK_Click;
			btnCancel.Click += ButtonCancel_Click;
		}
		catch (NoJobServerException)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)3571;
			btnOK.Visible = false;
		}
		catch (UnauthorizedAccessException)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)3573;
		}
		catch (SchedulerException)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)3692;
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(929593705u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "SetImport.InitializeComponent(): {0}.", ex4);
			PageLevelError1.ErrorText = StringResourceManager.GetString((LocStringId)3561);
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		try
		{
			if (!((Control)(object)this).Page.IsPostBack)
			{
				_LoadDataSource();
			}
		}
		catch (NoJobServerException)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)3571;
			btnOK.Visible = false;
		}
		catch (UnauthorizedAccessException)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)3573;
		}
		catch (SchedulerException)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)3692;
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(929593706u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "SetImport.OnLoad(): {0}.", ex4);
			PageLevelError1.ErrorText = StringResourceManager.GetString((LocStringId)3561);
		}
		((LayoutsPageBase)this).OnLoad(e);
	}

	private void ButtonOK_Click(object sender, EventArgs e)
	{
		//IL_00d9: Expected O, but got Unknown
		try
		{
			if (((Control)(object)this).Page.IsValid)
			{
				SearchAdminPageBase.SearchAdminCanaryValidate(true, true);
				_CommitSchedule();
			}
			else
			{
				PageLevelError1.ErrorTextLocId = (LocStringId)3562;
			}
		}
		catch (UnauthorizedAccessException)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)3573;
		}
		catch (NoJobServerException)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)3571;
		}
		catch (ImportInProgressException)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)3564;
		}
		catch (SchedulerException)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)3692;
		}
		catch (DSServerDownException)
		{
			PageLevelError1.ErrorText = StringResourceManager.GetString((LocStringId)3567);
			return;
		}
		catch (DSAccessDeniedException)
		{
			PageLevelError1.ErrorText = StringResourceManager.GetString((LocStringId)3565);
			return;
		}
		catch (AccountNotValidatedException)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)3562;
		}
		catch (ThreadAbortException)
		{
			return;
		}
		catch (InvalidAccountException ex9)
		{
			InvalidAccountException ex10 = ex9;
			PageLevelError1.ErrorText = ((Exception)(object)ex10).Message;
		}
		catch (Exception ex11)
		{
			ULS.SendTraceTag(929593707u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "SetImport.ButtonOK_Click(): {0}.", ex11);
			PageLevelError1.ErrorTextLocId = (LocStringId)3695;
		}
		if (PageLevelError1.ErrorText != null && PageLevelError1.ErrorText.Length > 0)
		{
			if (Commited == (CommitStatus)0)
			{
				PageLevelError1.ErrorTextLocId = (LocStringId)3690;
				return;
			}
			PageLevelError1.ErrorText = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)3691), new object[1] { _getPartialCommitedDescription() });
		}
	}

	private void ButtonCancel_Click(object sender, EventArgs e)
	{
		ProfileAdminPage.RedirectToManageUserProfileServiceApplicationPage();
	}

	private string _getPartialCommitedDescription()
	{
		StringBuilder stringBuilder = new StringBuilder(40);
		int num = 0;
		checked
		{
			if ((Commited & CommitStatus.FullSchedule) > (CommitStatus)0)
			{
				num++;
				stringBuilder.Append(_getPartialCommitedItemDescription(num, (LocStringId)3676));
			}
			if ((Commited & CommitStatus.IncrementalSchedule) > (CommitStatus)0)
			{
				num++;
				stringBuilder.Append(_getPartialCommitedItemDescription(num, (LocStringId)3678));
			}
			return stringBuilder.ToString();
		}
	}

	private string _getPartialCommitedItemDescription(int n, LocStringId lcidItemDesc)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		return "(" + n.ToString(NumberFormatInfo.CurrentInfo) + ") " + StringResourceManager.GetString(lcidItemDesc) + " ";
	}

	private void _InitSchedulerControl()
	{
		try
		{
			using (ServerApplication.BeginSecurityContext())
			{
				if (!ProfileAdminPage.CurrentApplicationProxy.NoILMUsed)
				{
					FullImportScheduler.Job = ProfileAdminPage.CurrentApplication.GetJob<UserProfileImportJob>();
				}
				else
				{
					FullImportScheduler.Job = ProfileAdminPage.CurrentApplication.GetJob<UserProfileADImportJob>();
				}
			}
		}
		catch (Exception)
		{
			throw;
		}
	}

	private void _LoadDataSource()
	{
	}

	private void _CommitSchedule()
	{
		FullImportScheduler.Save();
		Commited |= CommitStatus.FullSchedule;
	}
}
