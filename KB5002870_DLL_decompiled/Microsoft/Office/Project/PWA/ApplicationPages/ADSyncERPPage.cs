using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class ADSyncERPPage : PJWebPage
{
	protected enum ReturnLocation
	{
		Undefined = -1,
		Admin,
		ResourceCenter,
		OutOfBound
	}

	private const int ADSyncPickerLimit = 5;

	protected Label _status;

	protected CheckBox _autoReactivate;

	protected PWAButton _saveAndUpdateBtn;

	protected PWAButton _saveBtn;

	protected ClientPeoplePicker _adERPSyncEditor;

	protected TextConverter _tc;

	protected ReturnLocation _returnLocation;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.ADSyncERP;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		AddClientIDReferences();
		InitControls();
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("shell.js"), false);
		LogUserEngagement("ADSyncERP");
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(_status);
		AddClientIDReference(_autoReactivate);
		AddClientIDReference(_saveAndUpdateBtn);
		AddClientIDReference(_saveBtn);
	}

	private void InitControls()
	{
		if (!((Page)(object)this).IsPostBack)
		{
			_tc = new TextConverter(base.PjContext);
			ADSyncERPSettings3 activeDirectorySyncEnterpriseResourcePoolSettings = base.PjContext.PSI.AdminWebService.GetActiveDirectorySyncEnterpriseResourcePoolSettings3();
			_status.Text = SPHttpUtility.HtmlEncode(ReadStatusText(activeDirectorySyncEnterpriseResourcePoolSettings.Status, PJUtility.ConvertUtcToLocal(activeDirectorySyncEnterpriseResourcePoolSettings.LastUpdateTime)));
			_autoReactivate.Checked = activeDirectorySyncEnterpriseResourcePoolSettings.AutoReactivateInactiveUsers;
			if (activeDirectorySyncEnterpriseResourcePoolSettings.ADGroupGuids.Any())
			{
				ActiveDirectoryGroup[] array = base.PjContext.PSI.PWAWebService.AdminResolveActiveDirectoryGroups(null, activeDirectorySyncEnterpriseResourcePoolSettings.ADGroupGuids.ToArray());
				if (array != null)
				{
					IEnumerable<string> source = from info in array
						where info != null
						select SPClaimProviderManager.Local.DecodeClaim(info.EncodedClaim).Value;
					string text = (source.Any() ? source.Aggregate((string working, string next) => working + ";" + next) : string.Empty);
					PJUtility.SendTraceTag(5771915u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "ADSyncERP picker InitialUserAccounts: {0}", PIIUtility.FormatForPIIScrub(text));
					_adERPSyncEditor.InitialUserAccounts = text;
				}
			}
		}
		string text2 = ((Page)(object)this).Request["returnLocation"];
		if (!string.IsNullOrEmpty(text2))
		{
			short result = -1;
			short.TryParse(text2, out result);
			if (result > -1 && result < 2)
			{
				_returnLocation = (ReturnLocation)result;
			}
		}
		_saveBtn.Click += SaveButtonClick;
		_saveAndUpdateBtn.Click += SaveAndUpdateClick;
	}

	protected void SaveButtonClick(object sender, CommandEventArgs e)
	{
		if (_adERPSyncEditor.ResolvedEntities.Count != _adERPSyncEditor.AllEntities.Count)
		{
			AddPageError(PJUtility.GetLocalizedString("ADMIN_PEOPLE_PICKER_UNRESOLVED"));
			return;
		}
		if (_adERPSyncEditor.ResolvedEntities.Count > 5)
		{
			AddPageError(PJUtility.GetLocalizedString("ADMIN_ADSYNCERP_SYNC_RESOLVED_NO_MORE_THAN_LIMIT", 5));
			return;
		}
		base.PjContext.TryPSITag(1419146u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			if (TryGetSyncSettings(out var settings))
			{
				psi.AdminWebService.SetActiveDirectorySyncEnterpriseResourcePoolSettings3(settings);
				base.CallbackScript.Add(new RedirectPWAPageAction(GetReturnPage())
				{
					IsWebpartPage = !_returnLocation.Equals(ReturnLocation.Admin)
				});
			}
			else
			{
				AddPageError(PJUtility.GetLocalizedString("ADMIN_PEOPLE_PICKER_UNRESOLVED"));
			}
		}, delegate(PSI psi, PSClientError err)
		{
			AddPageError(err);
		}, () => false);
	}

	protected void SaveAndUpdateClick(object sender, CommandEventArgs e)
	{
		if (_adERPSyncEditor.ResolvedEntities.Count != _adERPSyncEditor.AllEntities.Count)
		{
			AddPageError(PJUtility.GetLocalizedString("ADMIN_PEOPLE_PICKER_UNRESOLVED"));
			return;
		}
		if (_adERPSyncEditor.ResolvedEntities.Count > 5)
		{
			AddPageError(PJUtility.GetLocalizedString("ADMIN_ADSYNCERP_SYNC_RESOLVED_NO_MORE_THAN_LIMIT", 5));
			return;
		}
		base.PjContext.TryPSITag(1419147u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			if (TryGetSyncSettings(out var settings))
			{
				psi.AdminWebService.SetActiveDirectorySyncEnterpriseResourcePoolSettings3(settings);
				psi.AdminWebService.QueueADSyncJob(PSUtility.NewSequentialUid(), erpSync: true, groupSync: false);
				base.CallbackScript.Add(new RedirectPWAPageAction(GetReturnPage())
				{
					IsWebpartPage = !_returnLocation.Equals(ReturnLocation.Admin)
				});
			}
			else
			{
				AddPageError(PJUtility.GetLocalizedString("ADMIN_PEOPLE_PICKER_UNRESOLVED"));
			}
		}, delegate(PSI psi, PSClientError err)
		{
			AddPageError(err);
		}, () => false);
	}

	private bool TryGetSyncSettings(out ADSyncERPSettings3 settings)
	{
		settings = base.PjContext.PSI.AdminWebService.GetActiveDirectorySyncEnterpriseResourcePoolSettings3();
		Guid[] aDGroupGuids = null;
		bool flag = _adERPSyncEditor.ResolvedEntities.Count > 0;
		if (flag)
		{
			string[] array = (from pe in _adERPSyncEditor.ResolvedEntities.OfType<PickerEntity>()
				select pe.Key).ToArray();
			PJUtility.SendTraceTag(5771916u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "ADSyncERP picker ResolvedEntities: {0}", PIIUtility.FormatForPIIScrub(string.Join(";", array)));
			ActiveDirectoryGroup[] array2 = base.PjContext.PSI.PWAWebService.AdminResolveActiveDirectoryGroups(array, null);
			if (array2 != null)
			{
				if (array2.Any((ActiveDirectoryGroup info) => info == null))
				{
					settings = null;
					return false;
				}
				if (array2.Length > 0)
				{
					aDGroupGuids = (from info in array2
						where info != null
						select info.Guid).ToArray();
				}
			}
		}
		settings.ADGroupGuids = aDGroupGuids;
		settings.ScheduledUpdates = flag;
		settings.AutoReactivateInactiveUsers = _autoReactivate.Checked;
		return true;
	}

	private string ReadStatusText(ADSyncStatus status, DateTime startTime)
	{
		string result = "";
		switch (status)
		{
		case ADSyncStatus.Succeeded:
			result = PJUtility.FormatString(GetLocalizedString("ADMIN_ADSYNCERP_SYNC_SUCCESS"), base.PjTextConverter.Date.ToString(startTime, DateFormatType.ShortDate), base.PjTextConverter.Date.ToString(startTime, DateFormatType.ShortTime));
			break;
		case ADSyncStatus.InProgress:
			result = PJUtility.FormatString(GetLocalizedString("ADMIN_ADSYNCERP_INPROGRESS"), base.PjTextConverter.Date.ToString(startTime, DateFormatType.ShortDate), base.PjTextConverter.Date.ToString(startTime, DateFormatType.ShortTime));
			break;
		case ADSyncStatus.NeverRun:
			result = GetLocalizedString("ADMIN_ADSYNCERP_NEVER_RUN");
			break;
		case ADSyncStatus.Failed:
			result = GetLocalizedString("ADMIN_ADSYNCERP_FAILED");
			break;
		case ADSyncStatus.PartialFail:
			result = PJUtility.FormatString(GetLocalizedString("ADMIN_ADSYNCERP_PARTIAL_FAIL"), base.PjTextConverter.Date.ToString(startTime, DateFormatType.ShortDate), base.PjTextConverter.Date.ToString(startTime, DateFormatType.ShortTime));
			break;
		case ADSyncStatus.GroupNotFound:
			result = GetLocalizedString("ADMIN_ADSYNCERP_GROUP_NOT_FOUND");
			break;
		}
		return result;
	}

	private string GetReturnPage()
	{
		if (!_returnLocation.Equals(ReturnLocation.ResourceCenter))
		{
			return "Admin/admin.aspx";
		}
		return "Resources.aspx";
	}
}
