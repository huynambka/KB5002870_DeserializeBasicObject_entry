using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.EndUserReportingComponents;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class SPSecurityModeLogic
{
	private enum AssociatedGroupType
	{
		Owner,
		Member,
		Visitor
	}

	private IPlatformContext _context;

	private IEnumerable<SecurityGroupsDataSet.SecurityGroupsRow> _psGroups;

	private Lazy<DataTable> _projectSiteInfo;

	private Lazy<int> _spSystemAccountId;

	private Dictionary<Guid, SPRoleType> _pwaRolesForOOBGroups = new Dictionary<Guid, SPRoleType>
	{
		{
			PSSecurityGroup.Administrators,
			(SPRoleType)5
		},
		{
			PSSecurityGroup.PortfolioViewers,
			(SPRoleType)3
		},
		{
			PSSecurityGroup.PortfolioManagers,
			(SPRoleType)4
		},
		{
			PSSecurityGroup.ProjectManagers,
			(SPRoleType)4
		},
		{
			PSSecurityGroup.ResourceManagers,
			(SPRoleType)4
		},
		{
			PSSecurityGroup.TeamLeads,
			(SPRoleType)3
		},
		{
			PSSecurityGroup.TeamMembers,
			(SPRoleType)3
		}
	};

	private HashSet<Guid> _oobGroupsWithManageSubsites = new HashSet<Guid>
	{
		PSSecurityGroup.PortfolioManagers,
		PSSecurityGroup.ProjectManagers
	};

	public Microsoft.Office.Project.Server.Library.Security.PermissionMode SecurityMode
	{
		get
		{
			return (Microsoft.Office.Project.Server.Library.Security.PermissionMode)ServerSettings.GetReadOnlySettings(_context).GetValue<int>("WADMIN_PERMISSION_MODE");
		}
		set
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected O, but got Unknown
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				_context.ResetRequestState();
				if (SecurityMode != value)
				{
					bool flag = SecurityMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.UninitializedSharePoint || SecurityMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.UninitializedProjectServer;
					_context.Error.SendTraceTag(70623u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Setting security mode to {0}, isFirstTransition = {1}", value, flag);
					if (value == Microsoft.Office.Project.Server.Library.Security.PermissionMode.SharePoint)
					{
						TransitionToSharePointSecurityMode(flag);
					}
					else
					{
						TransitionToProjectServerSecurityMode(flag);
					}
					_context.Error.SendTraceTag(70624u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Set security change is complete");
				}
			});
		}
	}

	private IEnumerable<SecurityGroupsDataSet.SecurityGroupsRow> ProjectServerGroups
	{
		get
		{
			if (_psGroups == null)
			{
				SecurityGroupsDataSet securityGroupsDataSet = new Security(_context).ReadGroupSummariesAll();
				_psGroups = securityGroupsDataSet.SecurityGroups.Rows.OfType<SecurityGroupsDataSet.SecurityGroupsRow>();
			}
			return _psGroups;
		}
	}

	public SPSecurityModeLogic(IPlatformContext context, Security security)
	{
		_context = context;
		Func<DataTable> valueFactory = () => _context.Dal.Operational.Project.ReadAllProjectWssSiteInfo().Tables[0];
		_projectSiteInfo = new Lazy<DataTable>(valueFactory);
		_spSystemAccountId = new Lazy<int>(() => ((SPMember)_context.Site.SystemAccount).ID);
	}

	private void TransitionToSharePointSecurityMode(bool isFirstTransition)
	{
		IEnumerable<string> workspacesOutsideOfPrimarySiteCollection = GetWorkspacesOutsideOfPrimarySiteCollection();
		if (workspacesOutsideOfPrimarySiteCollection.Any())
		{
			throw new InvalidOperationException("You cannot switch to SharePoint Permission mode when your Project Sites are outside of your Project Web App site.  The following project workspaces are outside of site collection " + _context.Site.Url + ": " + string.Join(", ", workspacesOutsideOfPrimarySiteCollection));
		}
		_context.Dal.RetryableTransact(delegate
		{
			LimitProjectSiteCreationLocation();
			ClearAllADGroupSyncAssociations();
			DisablePSModePermissionSync();
			new Admin(_context).SetPermissionModeInDatabase(Microsoft.Office.Project.Server.Library.Security.PermissionMode.SharePoint);
			_context.ResetRequestState();
		});
		if (!isFirstTransition)
		{
			DeletePSSecurityModeRolesForWebs();
		}
		PerformFullSync();
		SPSiteUtility.DoActionForPwaWeb(_context.Site, delegate(SPWeb web)
		{
			InitializePWASiteSecurity(web);
			InitializeBIWebSecurity(web);
		});
	}

	private void TransitionToProjectServerSecurityMode(bool isFirstTransition)
	{
		_context.Dal.RetryableTransact(delegate
		{
			if (!isFirstTransition)
			{
				_context.Dal.Operational.Security.ClearSecurityForSecurityModeTransition();
				_context.Dal.Security.InsertDefaultOOBSecurityObjs();
			}
			Admin admin = new Admin(_context);
			admin.SetPermissionModeInDatabase(Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer);
			_context.ResetRequestState();
			short enterpriseProjectTypeProjectUserSyncFlag = 10;
			_context.Dal.Operational.Workflow.SetEnterpriseProjectTypeProjectUserSyncFlag(enterpriseProjectTypeProjectUserSyncFlag);
		});
	}

	public void InitializePermissionModeInPostProvisioning()
	{
		if (SecurityMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.UninitializedProjectServer)
		{
			SecurityMode = Microsoft.Office.Project.Server.Library.Security.PermissionMode.ProjectServer;
		}
		else if (SecurityMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.UninitializedSharePoint)
		{
			SecurityMode = Microsoft.Office.Project.Server.Library.Security.PermissionMode.SharePoint;
		}
	}

	private IEnumerable<string> GetWorkspacesOutsideOfPrimarySiteCollection()
	{
		_context.Error.SendTraceTag(1667359u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "Entered GetWorkspacesOutsideOfPrimarySiteCollection");
		Project projectBO = new Project(_context);
		string[] source = (from dr in _projectSiteInfo.Value.Rows.OfType<DataRow>()
			select projectBO.GetWorkspaceUrl(dr.Field<Guid>("WSTS_SERVER_UID"), dr.Field<string>("WPROJ_STS_SUBWEB_NAME"))).ToArray();
		ILookup<Guid, string> source2 = source.ToLookup(delegate(string url)
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Expected O, but got Unknown
			_context.Error.SendTraceTag(1667360u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Parsing workspace url {0} to determine site ID", url);
			try
			{
				SPSite val = new SPSite(url);
				try
				{
					return val.ID;
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (UriFormatException ex)
			{
				_context.Error.SendTraceTag(1667361u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "Failed to parse workspace url {0}; possibly due to invalid server uid or subweb name.  Exception: {1}", url, ex);
				return Guid.Empty;
			}
		});
		return source2.Where((IGrouping<Guid, string> grp) => grp.Key != _context.Site.ID).SelectMany((IGrouping<Guid, string> grp) => grp).ToArray();
	}

	private void LimitProjectSiteCreationLocation()
	{
		Admin admin = new Admin(_context);
		WssSettingsDataSet wssSettingsDataSet = admin.ReadWssSettings();
		WssSettingsDataSet wssSettingsDataSet2 = new WssSettingsDataSet();
		wssSettingsDataSet2.WssAdmin.ImportRow(wssSettingsDataSet.WssAdmin[0]);
		WssSettingsDataSet.WssAdminRow wssAdminRow = wssSettingsDataSet2.WssAdmin[0];
		bool flag = false;
		string defaultUrl;
		if (_context.PWAWebId != Guid.Empty)
		{
			SPWeb val = _context.Site.OpenWeb(_context.PWAWebId);
			try
			{
				defaultUrl = val.ServerRelativeUrl.Trim('/');
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		else
		{
			defaultUrl = _context.Site.ServerRelativeUrl.Trim('/');
		}
		_context.Dal.Operational.Workflow.SetEnterpriseProjectTypeDefaultSiteForSharePointPermissionMode(defaultUrl, _context.Site.ID);
		if (wssAdminRow.WADMIN_WSS_RESTRICT_WORKSPACE_CREATION != 1)
		{
			wssAdminRow.WADMIN_WSS_RESTRICT_WORKSPACE_CREATION = 1;
			flag = true;
		}
		if (flag)
		{
			wssSettingsDataSet.WssAdmin.Merge(wssSettingsDataSet2.WssAdmin);
			admin.UpdateWssSettings(wssSettingsDataSet);
		}
	}

	private void ClearAllADGroupSyncAssociations()
	{
		Security security = new Security(_context);
		SecurityGroupsDataSet securityGroupsDataSet = security.ReadGroupSummariesAll();
		foreach (SecurityGroupsDataSet.SecurityGroupsRow securityGroup in securityGroupsDataSet.SecurityGroups)
		{
			if (!securityGroup.IsWSEC_GRP_AD_GUIDNull() || !securityGroup.IsWSEC_GRP_AD_GROUPNull())
			{
				securityGroup.SetWSEC_GRP_AD_GUIDNull();
				securityGroup.SetWSEC_GRP_AD_GROUPNull();
			}
		}
		if (securityGroupsDataSet.HasChanges())
		{
			securityGroupsDataSet.AcceptChanges();
			security.SetGroupsInternal(securityGroupsDataSet, validate: true);
		}
	}

	private void DisablePSModePermissionSync()
	{
		_context.Dal.Operational.Workflow.SetEnterpriseProjectTypeProjectUserSyncFlag(4);
	}

	private void SetLastSyncChangeToken(SPChangeToken changeToken)
	{
		string value = ((changeToken != (SPChangeToken)null) ? ((object)changeToken).ToString() : string.Empty);
		string value2 = DateTime.UtcNow.ToString("r");
		XDocument xDocument = new XDocument(new XElement("Root", new XAttribute("ChangeToken", value), new XAttribute("TimeStamp", value2)));
		string text = xDocument.ToString();
		_context.Error.SendTraceTag(1591056u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "SetLastSyncChangeToken: {0}", text);
		new Admin(_context).SetSPPermissionModeLastSyncTime(text);
	}

	private SPChangeToken GetLastSyncChangeToken(out TimeSpan tokenAge)
	{
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Expected O, but got Unknown
		string value = ServerSettings.GetReadOnlySettings(_context).GetValue<string>("WADMIN_SPPERMMODE_LAST_SYNC");
		_context.Error.SendTraceTag(1591057u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "GetLastSyncChangeToken: {0}", value ?? string.Empty);
		string text = null;
		string text2 = null;
		if (!string.IsNullOrEmpty(value))
		{
			try
			{
				XDocument xDocument = XDocument.Parse(value);
				XAttribute xAttribute = xDocument.Root.Attribute("ChangeToken");
				XAttribute xAttribute2 = xDocument.Root.Attribute("TimeStamp");
				if (xAttribute != null)
				{
					text = xAttribute.Value;
				}
				if (xAttribute2 != null)
				{
					text2 = xAttribute2.Value;
				}
			}
			catch (XmlException)
			{
				_context.Error.SendTraceTag(1591058u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "GetLastSyncChangeToken: failed to parse xml: {0}", value);
			}
		}
		SPChangeToken result = null;
		if (!string.IsNullOrEmpty(text))
		{
			try
			{
				result = new SPChangeToken(text);
			}
			catch (SPException)
			{
				_context.Error.SendTraceTag(1591059u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "GetLastSyncChangeToken: failed to parse serialized change token: {0}", text);
			}
		}
		if (!string.IsNullOrEmpty(text2) && DateTime.TryParse(text2, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var result2))
		{
			tokenAge = DateTime.UtcNow - result2;
		}
		else
		{
			_context.Error.SendTraceTag(1591060u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "GetLastSyncChangeToken: failed to parse serialized timestamp: {0}", text2 ?? string.Empty);
			tokenAge = TimeSpan.MaxValue;
		}
		return result;
	}

	public void InvokeSharePointPermissionModeSync(SharePointPermissionModeSyncType syncType)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("ExecuteProjectServerUserSync: syncType=" + syncType, (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			switch (syncType)
			{
			case SharePointPermissionModeSyncType.Full:
				PerformFullSync();
				break;
			case SharePointPermissionModeSyncType.Incremental:
				PerformIncrementalSync();
				break;
			case SharePointPermissionModeSyncType.AllGroups:
				SyncAllSPGroupsToProject(includeMembers: true);
				break;
			case (SharePointPermissionModeSyncType)2:
				break;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		bool flag = false;
		bool flag2 = false;
		PSErrorInfo[] allErrors = _context.Error.GetAllErrors();
		foreach (PSErrorInfo pSErrorInfo in allErrors)
		{
			switch (pSErrorInfo.ErrId)
			{
			case PSErrorID.CICOCheckedOutToOtherUser:
			case PSErrorID.CICOAlreadyCheckedOutToYou:
			case PSErrorID.CICOCheckedOutInOtherSession:
			case PSErrorID.CICOAlreadyCheckedOutInSameSession:
				flag = true;
				break;
			default:
				flag2 = true;
				break;
			}
		}
		if (flag && !flag2)
		{
			_context.Error.ClearAllErrors();
		}
	}

	private void PerformFullSync()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("PerformFullSync; site=" + _context.Site.Url, (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			SetLastSyncChangeToken(null);
			SPChangeToken currentChangeToken = _context.Site.CurrentChangeToken;
			_context.Dal.Operational.Security.ClearSecurityForSecurityModeTransition();
			_context.Dal.Security.InsertDefaultOOBSecurityObjs();
			EnsureSPGroupsForSPSecurityMode();
			SyncUserInformation(null);
			SyncAllSPGroupsToProject(includeMembers: true);
			SyncProjectSiteGroupAssociations(null);
			SetLastSyncChangeToken(currentChangeToken);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void PerformIncrementalSync()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		//IL_013f: Expected O, but got Unknown
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected O, but got Unknown
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Expected O, but got Unknown
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Expected O, but got Unknown
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Expected I4, but got Unknown
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Expected O, but got Unknown
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Expected I4, but got Unknown
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Expected O, but got Unknown
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Expected I4, but got Unknown
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Expected I4, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("PerformIncrementalSync; site=" + _context.Site.Url, (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			if (SecurityMode != Microsoft.Office.Project.Server.Library.Security.PermissionMode.SharePoint)
			{
				_context.Error.SendTraceTag(264405u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "PermissionsSync job fired but not in SharePoint security mode - ignoring");
				return;
			}
			SPChangeToken currentChangeToken = _context.Site.CurrentChangeToken;
			TimeSpan tokenAge;
			SPChangeToken lastSyncChangeToken = GetLastSyncChangeToken(out tokenAge);
			if (lastSyncChangeToken == (SPChangeToken)null)
			{
				_context.Error.SendTraceTag(264406u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "PermissionsSync: last sync change token is not present; performing full sync");
				PerformFullSync();
				return;
			}
			SPChangeQuery val2 = new SPChangeQuery(false, false);
			val2.Group = true;
			val2.User = true;
			val2.Web = true;
			val2.Add = true;
			val2.Delete = true;
			val2.Update = true;
			val2.GroupMembershipAdd = true;
			val2.GroupMembershipDelete = true;
			val2.ChangeTokenStart = lastSyncChangeToken;
			SPChangeQuery val3 = val2;
			SPPermissionSyncEventHandler sPPermissionSyncEventHandler = new SPPermissionSyncEventHandler(this, _context);
			bool flag = false;
			SPChangeCollection changes;
			do
			{
				try
				{
					changes = _context.Site.GetChanges(val3);
					if (((SPBaseCollection)changes).Count > 0)
					{
						flag = true;
					}
				}
				catch (SPException ex)
				{
					SPException ex2 = ex;
					if (ex2.ErrorCode == -2130575172)
					{
						_context.Error.SendTraceTag(264407u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.High, "PermissionsSync: last sync change token is off the end of the event log; performing full sync.  Prevent this by clearing the SharePoint event log less frequently.");
						PerformFullSync();
						return;
					}
					_context.Error.SendTraceTag(5572510u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.High, "PermissionsSync: Failure calling SPSite.GetChanges on site url={0}, siteid={1}.  Error code {2:X8}", _context.Site.Url, _context.Site.ID, ex2.ErrorCode);
					throw;
				}
				foreach (SPChange item in (SPBaseCollection)changes)
				{
					SPChange val4 = item;
					if (val4 is SPChangeUser)
					{
						SPChangeUser val5 = (SPChangeUser)val4;
						SPChangeType changeType = ((SPChange)val5).ChangeType;
						switch (changeType - 1)
						{
						case 0:
							sPPermissionSyncEventHandler.OnAddUser(val5.Id);
							break;
						case 1:
							sPPermissionSyncEventHandler.OnUpdateUser(val5.Id);
							break;
						}
					}
					else if (val4 is SPChangeGroup)
					{
						SPChangeGroup val6 = (SPChangeGroup)val4;
						SPChangeType changeType2 = ((SPChange)val6).ChangeType;
						switch (changeType2 - 1)
						{
						case 0:
							sPPermissionSyncEventHandler.OnAddGroup(val6.Id);
							continue;
						case 1:
							sPPermissionSyncEventHandler.OnUpdateGroup(val6.Id);
							continue;
						case 2:
							sPPermissionSyncEventHandler.OnDeleteGroup(val6.Id);
							continue;
						}
						switch (changeType2 - 13)
						{
						case 0:
							sPPermissionSyncEventHandler.OnMemberAddGroup(val6.Id, val6.UserId);
							break;
						case 1:
							sPPermissionSyncEventHandler.OnMemberDeleteGroup(val6.Id, val6.UserId);
							break;
						}
					}
					else if (val4 is SPChangeWeb)
					{
						SPChangeWeb val7 = (SPChangeWeb)val4;
						SPChangeType changeType3 = ((SPChange)val7).ChangeType;
						switch (changeType3 - 1)
						{
						case 0:
							sPPermissionSyncEventHandler.OnAddWeb(val7.Id);
							break;
						case 1:
							sPPermissionSyncEventHandler.OnChangeWeb(val7.Id);
							break;
						case 2:
							sPPermissionSyncEventHandler.OnDeleteWeb(val7.Id);
							break;
						}
					}
				}
				val3.ChangeTokenStart = changes.LastChangeToken;
			}
			while (((SPBaseCollection)changes).Count >= val3.FetchLimit);
			if (flag)
			{
				sPPermissionSyncEventHandler.ExecuteMinimumOperationSet();
				SetLastSyncChangeToken(changes.LastChangeToken);
			}
			else if (tokenAge > TimeSpan.FromDays(1.0))
			{
				SetLastSyncChangeToken(currentChangeToken);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal void InitializePWASiteSecurity(SPWeb web)
	{
		_context.Error.SendTraceTag(837315u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "InitializePWASiteSecurity for SPPerm mode; web={0}", web.Url);
		if (!((SPSecurableObject)web).HasUniqueRoleAssignments)
		{
			web.Update();
			((SPSecurableObject)web).BreakRoleInheritance(false);
		}
		if (SecurityMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.SharePoint)
		{
			EnsureSPGroupsForSPSecurityMode();
			SetAssociatedGroupsForPWASite(web);
			CreateRoleAssignmentsForOOBGroups(web);
		}
	}

	internal void InitializeBIWebSecurity(SPWeb web)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		SPSite val = new SPSite(_context.Site.ID, _context.UrlZone);
		try
		{
			string text = (web.IsRootWeb ? "ProjectBICenter" : (web.ServerRelativeUrl + "/ProjectBICenter"));
			SPWeb val2 = val.OpenWeb(text);
			if (val2.Exists)
			{
				_context.Error.SendTraceTag(2392450u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "InitializeBIWebSecurity for SPPerm mode; web={0}", val2.Url);
				BICenterHelper.CreateRoleAssignmentsForOOBGroupsOnBISite(_context, val2, _context.Error);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal void HandleProjectSiteFeatureActivation(SPWeb web)
	{
		_context.Error.SendTraceTag(264389u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "Entering HandleProjectSiteFeatureActivation; web={0}", web.Url);
		if (SecurityMode == Microsoft.Office.Project.Server.Library.Security.PermissionMode.SharePoint && Project.IsProjectSite(web))
		{
			SyncAllSPGroupsToProject(includeMembers: false);
			SyncProjectSiteGroupAssociations(web.ID);
		}
	}

	public void SyncUserInformation(IEnumerable<int> userIds)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("SyncUserInformation (SP Security Mode)", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			IEnumerable<SPUser> source = ((userIds != null) ? (from id in userIds
				select SharePointWrapper.GetSPUserByIdNoThrow(_context.Site.RootWeb.SiteUsers, id) into u
				where u != null
				select u) : ((IEnumerable)_context.Site.RootWeb.SiteUsers).OfType<SPUser>());
			int systemAccountId = _spSystemAccountId.Value;
			source = (from u in source
				where ((SPMember)u).ID != systemAccountId
				where u.IsIdentityClaim() && u.MatchesAuthnModeForSite(_context.Site)
				select u).ToArray();
			if (source.Any())
			{
				new ExternalUserSynchronization(_context).UpdateUsers(source.Select((SPUser u) => new SPUserWrapper(u)), promotePureUserToWorkResource: false);
				if (_context.Error.HasErrors)
				{
					_context.Error.SendTraceTag(2495049u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Errors encountered during sync. They are being cleared.  {0}", _context.Error.GetAllErrorsXmlString());
					_context.Error.ClearAllErrors();
				}
			}
			else
			{
				_context.Error.SendTraceTag(264409u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "No users to sync");
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void SyncSingleSPGroupMemberToProject(int groupId, int groupMemberId)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("SyncSingleSPGroupMemberToProject (SP Security Mode); groupId=" + groupId + ", groupMemberId=" + groupMemberId, (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			SPUser sPUserByIdNoThrow = SharePointWrapper.GetSPUserByIdNoThrow(_context.Site.RootWeb.SiteUsers, groupMemberId);
			if (sPUserByIdNoThrow == null)
			{
				_context.Error.SendTraceTag(837316u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "User id={0} passed was not found; resyncing entire group id={1}", groupMemberId, groupId);
				SyncSingleSPGroupToProject(groupId);
				return;
			}
			SPGroup sPGroupByIdNoThrow = SharePointWrapper.GetSPGroupByIdNoThrow(_context.Site.RootWeb.SiteGroups, groupId);
			if (sPGroupByIdNoThrow == null)
			{
				_context.Error.SendTraceTag(837317u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "SPGroup id={0} passed was not found; deleting associated group", groupId);
				UpdateSPGroupLinkInfo(null, new HashSet<int> { groupId }, null, null);
				return;
			}
			DataSet dataSet = _context.Dal.Operational.Security.ReadSPGroupLinkInfo(groupId, includeMembers: true);
			string encodedClaim = sPUserByIdNoThrow.ToEncodedClaim();
			SecurityDalBase.SPGroupMembersUdtRecord sPGroupMembersUdtRecord = new SecurityDalBase.SPGroupMembersUdtRecord();
			sPGroupMembersUdtRecord.WSEC_GRP_SPGROUPID = groupId;
			sPGroupMembersUdtRecord.ENCODED_CLAIM = encodedClaim;
			SecurityDalBase.SPGroupMembersUdtRecord sPGroupMembersUdtRecord2 = sPGroupMembersUdtRecord;
			SPUser sPUserByIdNoThrow2 = SharePointWrapper.GetSPUserByIdNoThrow(sPGroupByIdNoThrow.Users, ((SPMember)sPUserByIdNoThrow).ID);
			bool flag = sPUserByIdNoThrow2 != null;
			bool flag2 = dataSet.Tables["GROUP_MEMBERS"].Rows.OfType<DataRow>().Any((DataRow dr) => dr.Field<string>("ENCODED_CLAIM") == encodedClaim);
			if (flag && !flag2)
			{
				if (((SPMember)sPUserByIdNoThrow2).ID != _spSystemAccountId.Value)
				{
					_context.Error.SendTraceTag(837318u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Mirroring claim addition of {0} from SPGroup id={1}, name={2}", PIIUtility.FormatForPIIScrub(encodedClaim), groupId, PIIUtility.FormatForPIIScrub(((SPPrincipal)sPGroupByIdNoThrow).Name));
					UpdateSPGroupLinkInfo(null, null, new SecurityDalBase.SPGroupMembersUdtRecord[1] { sPGroupMembersUdtRecord2 }, null);
				}
			}
			else if (!flag && flag2)
			{
				_context.Error.SendTraceTag(837320u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Mirroring claim removal of {0} from SPGroup id={1}, name={2}", PIIUtility.FormatForPIIScrub(encodedClaim), groupId, PIIUtility.FormatForPIIScrub(((SPPrincipal)sPGroupByIdNoThrow).Name));
				UpdateSPGroupLinkInfo(null, null, null, new SecurityDalBase.SPGroupMembersUdtRecord[1] { sPGroupMembersUdtRecord2 });
			}
			else
			{
				_context.Error.SendTraceTag(837321u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "No update needed for claim {0} membership in SPGroup id={1}, name={2}", PIIUtility.FormatForPIIScrub(encodedClaim), groupId, PIIUtility.FormatForPIIScrub(((SPPrincipal)sPGroupByIdNoThrow).Name));
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void SyncSingleSPGroupToProject(int groupId)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("SyncSingleSPGroupToProject (SP Security Mode); groupId=" + groupId, (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			DataSet dataSet = _context.Dal.Operational.Security.ReadSPGroupLinkInfo(groupId, includeMembers: true);
			bool flag = dataSet.Tables["GROUPS"].Rows.OfType<DataRow>().Any();
			SecurityDalBase.SPGroupMembersUdtRecord[] psGroupMembers = (from dr in dataSet.Tables["GROUP_MEMBERS"].Rows.OfType<DataRow>()
				select new SecurityDalBase.SPGroupMembersUdtRecord
				{
					ENCODED_CLAIM = dr.Field<string>("ENCODED_CLAIM"),
					WSEC_GRP_SPGROUPID = dr.Field<int>("WSEC_GRP_SPGROUPID")
				}).ToArray();
			SPGroup sPGroupByIdNoThrow = SharePointWrapper.GetSPGroupByIdNoThrow(_context.Site.RootWeb.SiteGroups, groupId);
			if (sPGroupByIdNoThrow == null)
			{
				if (flag)
				{
					_context.Error.SendTraceTag(837322u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "SPGroup id={0} passed was not found; deleting associated PS Group", groupId);
					UpdateSPGroupLinkInfo(null, new HashSet<int> { groupId }, null, null);
				}
				return;
			}
			int systemAccountId = _spSystemAccountId.Value;
			SecurityDalBase.SPGroupMembersUdtRecord[] spGroupMembers = (from u in ((IEnumerable)sPGroupByIdNoThrow.Users).OfType<SPUser>()
				where ((SPMember)u).ID != systemAccountId
				select new SecurityDalBase.SPGroupMembersUdtRecord
				{
					ENCODED_CLAIM = u.ToEncodedClaim(),
					WSEC_GRP_SPGROUPID = groupId
				}).ToArray();
			HashSet<SecurityDalBase.SPGroupSummaryUdtRecord> hashSet = new HashSet<SecurityDalBase.SPGroupSummaryUdtRecord>();
			if (!flag)
			{
				hashSet.Add(new SecurityDalBase.SPGroupSummaryUdtRecord
				{
					WSEC_GRP_NAME = (((SPPrincipal)sPGroupByIdNoThrow).Name ?? string.Empty),
					WSEC_GRP_SPGROUPID = groupId
				});
			}
			ComputeGroupMembershipDeltas(spGroupMembers, psGroupMembers, out var membersToAdd, out var membersToRemove);
			foreach (SecurityDalBase.SPGroupSummaryUdtRecord item in hashSet)
			{
				_context.Error.SendTraceTag(837323u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Mirroring addition of SPGroup id={0}, name={1}", item.WSEC_GRP_SPGROUPID, PIIUtility.FormatForPIIScrub(item.WSEC_GRP_NAME));
			}
			foreach (SecurityDalBase.SPGroupMembersUdtRecord item2 in membersToAdd)
			{
				_context.Error.SendTraceTag(837324u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Mirroring claim addition of {0} from SPGroup id={1}, name={2}", PIIUtility.FormatForPIIScrub(item2.ENCODED_CLAIM), ((SPMember)sPGroupByIdNoThrow).ID, PIIUtility.FormatForPIIScrub(((SPPrincipal)sPGroupByIdNoThrow).Name));
			}
			foreach (SecurityDalBase.SPGroupMembersUdtRecord item3 in membersToRemove)
			{
				_context.Error.SendTraceTag(837325u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Mirroring claim removal of {0} from SPGroup id={1}, name={2}", PIIUtility.FormatForPIIScrub(item3.ENCODED_CLAIM), ((SPMember)sPGroupByIdNoThrow).ID, PIIUtility.FormatForPIIScrub(((SPPrincipal)sPGroupByIdNoThrow).Name));
			}
			UpdateSPGroupLinkInfo(hashSet, null, membersToAdd, membersToRemove);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void SyncAllSPGroupsToProject(bool includeMembers)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("SyncAllSPGroupsToProject (SP Security Mode)", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			DataSet dataSet = _context.Dal.Operational.Security.ReadSPGroupLinkInfo(null, includeMembers);
			int[] array = (from dr in dataSet.Tables["GROUPS"].Rows.OfType<DataRow>()
				select dr.Field<int>("WSEC_GRP_SPGROUPID")).ToArray();
			SecurityDalBase.SPGroupMembersUdtRecord[] psGroupMembers = null;
			if (includeMembers)
			{
				psGroupMembers = (from dr in dataSet.Tables["GROUP_MEMBERS"].Rows.OfType<DataRow>()
					select new SecurityDalBase.SPGroupMembersUdtRecord
					{
						ENCODED_CLAIM = dr.Field<string>("ENCODED_CLAIM"),
						WSEC_GRP_SPGROUPID = dr.Field<int>("WSEC_GRP_SPGROUPID")
					}).ToArray();
			}
			int[] array2 = (from g in ((IEnumerable)_context.Site.RootWeb.SiteGroups).OfType<SPGroup>()
				select ((SPMember)g).ID).ToArray();
			SecurityDalBase.SPGroupMembersUdtRecord[] spGroupMembers = null;
			if (includeMembers)
			{
				int systemAccountId = _spSystemAccountId.Value;
				spGroupMembers = ((IEnumerable)_context.Site.RootWeb.SiteGroups).OfType<SPGroup>().SelectMany((SPGroup g) => from u in ((IEnumerable)g.Users).OfType<SPUser>()
					where ((SPMember)u).ID != systemAccountId
					select new SecurityDalBase.SPGroupMembersUdtRecord
					{
						ENCODED_CLAIM = u.ToEncodedClaim(),
						WSEC_GRP_SPGROUPID = ((SPMember)g).ID
					}).ToArray();
			}
			IEnumerable<SecurityDalBase.SPGroupSummaryUdtRecord> enumerable = from id in array2.Except(array)
				select new SecurityDalBase.SPGroupSummaryUdtRecord
				{
					WSEC_GRP_NAME = (((SPPrincipal)_context.Site.RootWeb.SiteGroups.GetByID(id)).Name ?? string.Empty),
					WSEC_GRP_SPGROUPID = id
				};
			HashSet<int> hashSet = array.Except(array2).ToSet();
			IEnumerable<SecurityDalBase.SPGroupMembersUdtRecord> membersToAdd;
			IEnumerable<SecurityDalBase.SPGroupMembersUdtRecord> membersToRemove;
			if (includeMembers)
			{
				ComputeGroupMembershipDeltas(spGroupMembers, psGroupMembers, out membersToAdd, out membersToRemove);
			}
			else
			{
				membersToAdd = (membersToRemove = new SecurityDalBase.SPGroupMembersUdtRecord[0]);
			}
			foreach (SecurityDalBase.SPGroupSummaryUdtRecord item in enumerable)
			{
				_context.Error.SendTraceTag(837326u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Mirroring addition of SPGroup id={0}, name={1}", item.WSEC_GRP_SPGROUPID, PIIUtility.FormatForPIIScrub(item.WSEC_GRP_NAME));
			}
			foreach (int item2 in hashSet)
			{
				_context.Error.SendTraceTag(837327u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Mirroring removal of SPGroup id={0}", item2);
			}
			foreach (SecurityDalBase.SPGroupMembersUdtRecord item3 in membersToAdd)
			{
				_context.Error.SendTraceTag(837328u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Mirroring claim addition of {0} from SPGroup id={1}", PIIUtility.FormatForPIIScrub(item3.ENCODED_CLAIM), item3.WSEC_GRP_SPGROUPID);
			}
			foreach (SecurityDalBase.SPGroupMembersUdtRecord item4 in membersToRemove)
			{
				_context.Error.SendTraceTag(837329u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Mirroring claim removal of {0} from SPGroup id={1}", PIIUtility.FormatForPIIScrub(item4.ENCODED_CLAIM), item4.WSEC_GRP_SPGROUPID);
			}
			UpdateSPGroupLinkInfo(enumerable, hashSet, membersToAdd, membersToRemove);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void ComputeGroupMembershipDeltas(IEnumerable<SecurityDalBase.SPGroupMembersUdtRecord> spGroupMembers, IEnumerable<SecurityDalBase.SPGroupMembersUdtRecord> psGroupMembers, out IEnumerable<SecurityDalBase.SPGroupMembersUdtRecord> membersToAdd, out IEnumerable<SecurityDalBase.SPGroupMembersUdtRecord> membersToRemove)
	{
		membersToAdd = spGroupMembers.Except(psGroupMembers, SPGroupMembersEqualityComparer.Instance).ToArray();
		membersToRemove = psGroupMembers.Except(spGroupMembers, SPGroupMembersEqualityComparer.Instance).ToArray();
	}

	private void UpdateSPGroupLinkInfo(IEnumerable<SecurityDalBase.SPGroupSummaryUdtRecord> groupsToAdd, ISet<int> groupsToRemove, IEnumerable<SecurityDalBase.SPGroupMembersUdtRecord> membersToAdd, IEnumerable<SecurityDalBase.SPGroupMembersUdtRecord> membersToRemove)
	{
		if (groupsToAdd != null || groupsToRemove != null)
		{
			_psGroups = null;
		}
		if ((groupsToAdd != null && groupsToAdd.Any()) || (groupsToRemove != null && groupsToRemove.Any()) || (membersToAdd != null && membersToAdd.Any()) || (membersToRemove != null && membersToRemove.Any()))
		{
			_context.Dal.Operational.Security.UpdateSPGroupLinkInfo(groupsToAdd, groupsToRemove, membersToAdd, membersToRemove);
		}
	}

	public void SyncProjectSiteGroupAssociations(Guid? webId)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("SyncProjectSiteGroupAssociations (SP Security Mode)", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			Dictionary<Guid, SecurityDalBase.ProjectSiteSPGroupAssociationsUdtRecord> spAssociations = new Dictionary<Guid, SecurityDalBase.ProjectSiteSPGroupAssociationsUdtRecord>();
			ForEachProjectSite(delegate(SPWeb web)
			{
				spAssociations[web.ID] = new SecurityDalBase.ProjectSiteSPGroupAssociationsUdtRecord
				{
					WEB_ID = web.ID,
					OWNER_SPGROUPID = ((web.AssociatedOwnerGroup != null) ? new int?(((SPMember)web.AssociatedOwnerGroup).ID) : ((int?)null)),
					MEMBER_SPGROUPID = ((web.AssociatedMemberGroup != null) ? new int?(((SPMember)web.AssociatedMemberGroup).ID) : ((int?)null)),
					VISITOR_SPGROUPID = ((web.AssociatedVisitorGroup != null) ? new int?(((SPMember)web.AssociatedVisitorGroup).ID) : ((int?)null))
				};
			});
			bool stopCategoryLoop = false;
			int categeoryAttempts = 0;
			do
			{
				DataSet dataSet = _context.Dal.Operational.Security.ReadProjectSiteSPGroupAssociations();
				Dictionary<Guid, SecurityDalBase.ProjectSiteSPGroupAssociationsUdtRecord> psAssociations = (from dr in dataSet.Tables["GROUP_ASSOCIATIONS"].Rows.OfType<DataRow>()
					select new SecurityDalBase.ProjectSiteSPGroupAssociationsUdtRecord
					{
						WEB_ID = dr.Field<Guid>("WEB_ID"),
						OWNER_SPGROUPID = dr.Field<int?>("OWNER_SPGROUPID"),
						MEMBER_SPGROUPID = dr.Field<int?>("MEMBER_SPGROUPID"),
						VISITOR_SPGROUPID = dr.Field<int?>("VISITOR_SPGROUPID"),
						CAT_UID = dr.Field<Guid>("CAT_UID"),
						OWNER_REL_UID = dr.Field<Guid?>("OWNER_REL_UID"),
						MEMBER_REL_UID = dr.Field<Guid?>("MEMBER_REL_UID"),
						VISITOR_REL_UID = dr.Field<Guid?>("VISITOR_REL_UID")
					}).ToDictionary((SecurityDalBase.ProjectSiteSPGroupAssociationsUdtRecord record) => record.WEB_ID);
				_context.Dal.RetryableTransact(delegate
				{
					if (EnsureProjectSiteCategories(spAssociations, psAssociations))
					{
						EnsureMinimumGlobalPermissionsForAssociatedGroups(spAssociations, psAssociations);
						HandleChangesInProjectSiteAssociatedGroups(spAssociations, psAssociations);
						stopCategoryLoop = true;
					}
					else if (++categeoryAttempts == 3)
					{
						_context.Error.SendTraceTag(3003552u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Monitorable, "SyncProjectSiteGroupAssociations failed for SiteId {0}, Site {1} because EnsureProjectSiteCategories failed to create one or more categories.", _context.Site.ID, _context.Site.Url);
						stopCategoryLoop = true;
					}
					else
					{
						_context.Error.SendTraceTag(1872281u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "EnsureProjectSiteCategories indicated that a category to be created already exists --> refreshing existing associations snapshot.");
					}
				});
			}
			while (!stopCategoryLoop);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private bool EnsureProjectSiteCategories(IDictionary<Guid, SecurityDalBase.ProjectSiteSPGroupAssociationsUdtRecord> spAssociations, IDictionary<Guid, SecurityDalBase.ProjectSiteSPGroupAssociationsUdtRecord> psAssociations)
	{
		try
		{
			_context.Error.SendTraceTag(837332u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Entering EnsureProjectSiteCategories");
			Lazy<IEnumerable<SecurityCategoriesDataSet.SecurityCategoriesRow>> lazy = new Lazy<IEnumerable<SecurityCategoriesDataSet.SecurityCategoriesRow>>(() => new Security(_context).ReadCategoryListInternal().SecurityCategories.OfType<SecurityCategoriesDataSet.SecurityCategoriesRow>());
			_context.Error.SendTraceTag(24924435u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "EnsureProjectSiteCategories - after getting existingCategories.");
			IEnumerable<SecurityDalBase.ProjectSiteSPGroupAssociationsUdtRecord> enumerable = from webId in spAssociations.Keys.Except(psAssociations.Keys)
				select spAssociations[webId];
			if (enumerable.Any())
			{
				IDictionary<string, Guid> dictionary = new Dictionary<string, Guid>();
				dictionary = (KillSwitch.SupressDuplicateSecurityCategoryErrorKillSwitch_IsActivated ? lazy.Value.ToDictionary((SecurityCategoriesDataSet.SecurityCategoriesRow dr) => dr.WSEC_CAT_NAME, (SecurityCategoriesDataSet.SecurityCategoriesRow dr) => dr.WSEC_CAT_UID) : (from dr in lazy.Value
					group dr by dr.WSEC_CAT_NAME into @group
					select new
					{
						CategoryName = @group.Key,
						CategoryId = @group.First().WSEC_CAT_UID
					}).ToDictionary(dr => dr.CategoryName, dr => dr.CategoryId));
				_context.Error.SendTraceTag(24924436u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "EnsureProjectSiteCategories - after getting existingCategoryUidsByName.");
				SecurityCategoriesDataSet securityCategoriesDataSet = new SecurityCategoriesDataSet();
				foreach (SecurityDalBase.ProjectSiteSPGroupAssociationsUdtRecord item in enumerable)
				{
					Guid? projUidForProjectSite = GetProjUidForProjectSite(item.WEB_ID);
					if (!projUidForProjectSite.HasValue)
					{
						_context.Error.SendTraceTag(24924437u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Unexpected, "ProjUid from GetProjUidForProjectSite is null - record.WEB_ID:{0}", item?.WEB_ID ?? Guid.Empty);
						continue;
					}
					string text = string.Format(CultureInfo.InvariantCulture, "ProjUid={0}, WebId={1}", new object[2] { projUidForProjectSite.Value, item.WEB_ID });
					if (!dictionary.ContainsKey(text))
					{
						_context.Error.SendTraceTag(837333u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Creating a new category for Project Site webId={0} with projectUid={1}", item.WEB_ID, projUidForProjectSite.Value);
						item.CAT_UID = PSUtility.NewSequentialUid();
						securityCategoriesDataSet.SecurityCategories.AddSecurityCategoriesRow(item.CAT_UID, text, string.Empty);
						securityCategoriesDataSet.SecurityCategoryObjects.AddSecurityCategoryObjectsRow(item.CAT_UID, PSSecurityObjectType.Project, projUidForProjectSite.Value);
					}
					else
					{
						item.CAT_UID = dictionary[text];
						_context.Error.SendTraceTag(3003553u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Using an existing category (catUid={0}) for Project Site webId={1} with projectUid={2}", item.CAT_UID, item.WEB_ID, projUidForProjectSite.Value);
					}
				}
				if (securityCategoriesDataSet.SecurityCategories.Rows.Count > 0)
				{
					if (_context.Error.HasErrors)
					{
						_context.Error.SendTraceTag(2495050u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Clearing existing context errors before calling CreateCategoriesInternal.  {0}", _context.Error.GetAllErrorsXmlString());
						_context.Error.ClearAllErrors();
					}
					new Security(_context).CreateCategoriesInternal(securityCategoriesDataSet);
					if (_context.Error.HasErrors)
					{
						if (_context.Error.GetAllErrors().Any((PSErrorInfo ei) => ei.ErrId == PSErrorID.SecurityCategoryCouldNotBeCreated || ei.ErrId == PSErrorID.GeneralDuplicatedNames))
						{
							_context.Error.ClearAllErrors();
							return false;
						}
						_context.Error.SendTraceTag(2495051u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Failed to create categories, {0}", _context.Error.GetAllErrorsXmlString());
						_context.Error.ClearAllErrors();
					}
				}
			}
			SecurityDalBase.ProjectSiteSPGroupAssociationsUdtRecord[] array = (from webId in psAssociations.Keys.Except(spAssociations.Keys)
				select psAssociations[webId]).ToArray();
			if (array.Any())
			{
				HashSet<Guid> existingCategoryUidsByName = lazy.Value.ToSet((SecurityCategoriesDataSet.SecurityCategoriesRow dr) => dr.WSEC_CAT_UID);
				SecurityDalBase.ProjectSiteSPGroupAssociationsUdtRecord[] array2 = array;
				foreach (SecurityDalBase.ProjectSiteSPGroupAssociationsUdtRecord projectSiteSPGroupAssociationsUdtRecord in array2)
				{
					_context.Error.SendTraceTag(837334u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Removing the category for Project Site webId={0}", projectSiteSPGroupAssociationsUdtRecord.WEB_ID);
				}
				Guid[] array3 = (from record in array
					select record.CAT_UID into id
					where existingCategoryUidsByName.Contains(id)
					select id).ToArray();
				if (array3.Any())
				{
					if (_context.Error.HasErrors)
					{
						_context.Error.SendTraceTag(2495052u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Clearing existing context errors before calling DeleteCategoriesInternal.  {0}", _context.Error.GetAllErrorsXmlString());
						_context.Error.ClearAllErrors();
					}
					new Security(_context).DeleteCategoriesInternal(array3);
					if (_context.Error.HasErrors)
					{
						_context.Error.SendTraceTag(2495053u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Failed to delete categories, {0}", _context.Error.GetAllErrorsXmlString());
						_context.Error.ClearAllErrors();
					}
				}
			}
			return true;
		}
		finally
		{
			_context.Error.SendTraceTag(837335u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "Leaving EnsureProjectSiteCategories");
		}
	}

	private void EnsureMinimumGlobalPermissionsForAssociatedGroups(IDictionary<Guid, SecurityDalBase.ProjectSiteSPGroupAssociationsUdtRecord> spAssociations, IDictionary<Guid, SecurityDalBase.ProjectSiteSPGroupAssociationsUdtRecord> psAssociations)
	{
		_context.Error.SendTraceTag(837336u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "Entering EnsureMinimumGlobalPermissionsForAssociatedGroups");
		int[] array = (from id in spAssociations.Values.SelectMany((SecurityDalBase.ProjectSiteSPGroupAssociationsUdtRecord a) => new int?[3] { a.OWNER_SPGROUPID, a.MEMBER_SPGROUPID, a.VISITOR_SPGROUPID })
			where id.HasValue
			select id.Value).Distinct().ToArray();
		int[] array2 = (from id in psAssociations.Values.SelectMany((SecurityDalBase.ProjectSiteSPGroupAssociationsUdtRecord a) => new int?[3] { a.OWNER_SPGROUPID, a.MEMBER_SPGROUPID, a.VISITOR_SPGROUPID })
			where id.HasValue
			select id.Value).Distinct().ToArray();
		HashSet<int> hashSet = array.Except(array2).ToSet();
		HashSet<int> hashSet2 = array2.Except(array).ToSet();
		if (hashSet.Any() || hashSet2.Any())
		{
			foreach (int item in hashSet)
			{
				_context.Error.SendTraceTag(837337u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Granting minimal global permissions to web-associated group id={0}", item);
			}
			foreach (int item2 in hashSet2)
			{
				_context.Error.SendTraceTag(837338u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Revoking minimal global permissions from web-associated group id={0}", item2);
			}
			_context.Dal.Operational.Security.UpdateGlobalPermissionsForSPGroupsAssociatedWithProjectSites(hashSet, hashSet2);
		}
		_context.Error.SendTraceTag(837339u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "Leaving EnsureMinimumGlobalPermissionsForAssociatedGroups");
	}

	private void HandleChangesInProjectSiteAssociatedGroups(IDictionary<Guid, SecurityDalBase.ProjectSiteSPGroupAssociationsUdtRecord> spAssociations, IDictionary<Guid, SecurityDalBase.ProjectSiteSPGroupAssociationsUdtRecord> psAssociations)
	{
		_context.Error.SendTraceTag(837340u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "Entering HandleChangesInProjectSiteAssociatedGroups");
		SecurityDalBase.ProjectSiteSPGroupAssociationsUdtRecord[] array = (from webId in spAssociations.Keys.Except(psAssociations.Keys)
			select spAssociations[webId]).ToArray();
		HashSet<Guid> projectSitesToCheckForUpdates = spAssociations.Keys.Intersect(psAssociations.Keys).ToSet();
		SecurityDalBase.ProjectSiteSPGroupAssociationsUdtRecord[] array2 = spAssociations.Values.Where((SecurityDalBase.ProjectSiteSPGroupAssociationsUdtRecord a) => projectSitesToCheckForUpdates.Contains(a.WEB_ID)).Except(psAssociations.Values.Where((SecurityDalBase.ProjectSiteSPGroupAssociationsUdtRecord a) => projectSitesToCheckForUpdates.Contains(a.WEB_ID)), ProjectSiteSPGroupAssociationsUdtRecordEqualityComparer.Instance).ToArray();
		IEnumerable<SecurityDalBase.ProjectSiteSPGroupAssociationsUdtRecord> enumerable = array.Union(array2, ProjectSiteSPGroupAssociationsUdtRecordEqualityComparer.Instance);
		HashSet<Guid> hashSet = psAssociations.Keys.Except(spAssociations.Keys).ToSet();
		List<SecurityDalBase.SPGroupCategoryRelationUdtRecord> list = new List<SecurityDalBase.SPGroupCategoryRelationUdtRecord>();
		HashSet<Guid> hashSet2 = new HashSet<Guid>();
		SecurityDalBase.ProjectSiteSPGroupAssociationsUdtRecord[] array3 = array;
		foreach (SecurityDalBase.ProjectSiteSPGroupAssociationsUdtRecord projectSiteSPGroupAssociationsUdtRecord in array3)
		{
			ProcessSingleAssociatedGroup(list, hashSet2, projectSiteSPGroupAssociationsUdtRecord.CAT_UID, null, ref projectSiteSPGroupAssociationsUdtRecord.OWNER_REL_UID, AssociatedGroupType.Owner, null, projectSiteSPGroupAssociationsUdtRecord.OWNER_SPGROUPID);
			ProcessSingleAssociatedGroup(list, hashSet2, projectSiteSPGroupAssociationsUdtRecord.CAT_UID, null, ref projectSiteSPGroupAssociationsUdtRecord.MEMBER_REL_UID, AssociatedGroupType.Member, null, projectSiteSPGroupAssociationsUdtRecord.MEMBER_SPGROUPID);
			ProcessSingleAssociatedGroup(list, hashSet2, projectSiteSPGroupAssociationsUdtRecord.CAT_UID, null, ref projectSiteSPGroupAssociationsUdtRecord.VISITOR_REL_UID, AssociatedGroupType.Visitor, null, projectSiteSPGroupAssociationsUdtRecord.VISITOR_SPGROUPID);
		}
		SecurityDalBase.ProjectSiteSPGroupAssociationsUdtRecord[] array4 = array2;
		foreach (SecurityDalBase.ProjectSiteSPGroupAssociationsUdtRecord projectSiteSPGroupAssociationsUdtRecord2 in array4)
		{
			SecurityDalBase.ProjectSiteSPGroupAssociationsUdtRecord projectSiteSPGroupAssociationsUdtRecord3 = psAssociations[projectSiteSPGroupAssociationsUdtRecord2.WEB_ID];
			ProcessSingleAssociatedGroup(list, hashSet2, projectSiteSPGroupAssociationsUdtRecord3.CAT_UID, projectSiteSPGroupAssociationsUdtRecord3.OWNER_REL_UID, ref projectSiteSPGroupAssociationsUdtRecord2.OWNER_REL_UID, AssociatedGroupType.Owner, projectSiteSPGroupAssociationsUdtRecord3.OWNER_SPGROUPID, projectSiteSPGroupAssociationsUdtRecord2.OWNER_SPGROUPID);
			ProcessSingleAssociatedGroup(list, hashSet2, projectSiteSPGroupAssociationsUdtRecord3.CAT_UID, projectSiteSPGroupAssociationsUdtRecord3.MEMBER_REL_UID, ref projectSiteSPGroupAssociationsUdtRecord2.MEMBER_REL_UID, AssociatedGroupType.Member, projectSiteSPGroupAssociationsUdtRecord3.MEMBER_SPGROUPID, projectSiteSPGroupAssociationsUdtRecord2.MEMBER_SPGROUPID);
			ProcessSingleAssociatedGroup(list, hashSet2, projectSiteSPGroupAssociationsUdtRecord3.CAT_UID, projectSiteSPGroupAssociationsUdtRecord3.VISITOR_REL_UID, ref projectSiteSPGroupAssociationsUdtRecord2.VISITOR_REL_UID, AssociatedGroupType.Visitor, projectSiteSPGroupAssociationsUdtRecord3.VISITOR_SPGROUPID, projectSiteSPGroupAssociationsUdtRecord2.VISITOR_SPGROUPID);
		}
		foreach (Guid item in hashSet)
		{
			SecurityDalBase.ProjectSiteSPGroupAssociationsUdtRecord projectSiteSPGroupAssociationsUdtRecord4 = psAssociations[item];
			Guid? newRelationUid = null;
			ProcessSingleAssociatedGroup(list, hashSet2, projectSiteSPGroupAssociationsUdtRecord4.CAT_UID, projectSiteSPGroupAssociationsUdtRecord4.OWNER_REL_UID, ref newRelationUid, AssociatedGroupType.Owner, projectSiteSPGroupAssociationsUdtRecord4.OWNER_SPGROUPID, null);
			ProcessSingleAssociatedGroup(list, hashSet2, projectSiteSPGroupAssociationsUdtRecord4.CAT_UID, projectSiteSPGroupAssociationsUdtRecord4.MEMBER_REL_UID, ref newRelationUid, AssociatedGroupType.Member, projectSiteSPGroupAssociationsUdtRecord4.MEMBER_SPGROUPID, null);
			ProcessSingleAssociatedGroup(list, hashSet2, projectSiteSPGroupAssociationsUdtRecord4.CAT_UID, projectSiteSPGroupAssociationsUdtRecord4.VISITOR_REL_UID, ref newRelationUid, AssociatedGroupType.Visitor, projectSiteSPGroupAssociationsUdtRecord4.VISITOR_SPGROUPID, null);
		}
		if (enumerable.Any() || hashSet.Any() || list.Any() || hashSet2.Any())
		{
			_context.Error.SendTraceTag(4012250u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Logging parameters for call to UpdateProjectSiteSPGroupAssociations...");
			SecurityDalBase.ProjectSiteSPGroupAssociationsUdtRecord[] array5 = array;
			foreach (SecurityDalBase.ProjectSiteSPGroupAssociationsUdtRecord projectSiteSPGroupAssociationsUdtRecord5 in array5)
			{
				_context.Error.SendTraceTag(4012251u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "projectSitesAdded: WEB_ID {0}, CAT_UID {1}, OWNER_REL_UID {2}, OWNER_SPGROUPID {3}, MEMBER_REL_UID {4}, MEMBER_SPGROUPID {5}, VISITOR_REL_UID {6}, VISITOR_SPGROUPID {7}", projectSiteSPGroupAssociationsUdtRecord5.WEB_ID, projectSiteSPGroupAssociationsUdtRecord5.CAT_UID, projectSiteSPGroupAssociationsUdtRecord5.OWNER_REL_UID, projectSiteSPGroupAssociationsUdtRecord5.OWNER_SPGROUPID, projectSiteSPGroupAssociationsUdtRecord5.MEMBER_REL_UID, projectSiteSPGroupAssociationsUdtRecord5.MEMBER_SPGROUPID, projectSiteSPGroupAssociationsUdtRecord5.VISITOR_REL_UID, projectSiteSPGroupAssociationsUdtRecord5.VISITOR_SPGROUPID);
			}
			SecurityDalBase.ProjectSiteSPGroupAssociationsUdtRecord[] array6 = array2;
			foreach (SecurityDalBase.ProjectSiteSPGroupAssociationsUdtRecord projectSiteSPGroupAssociationsUdtRecord6 in array6)
			{
				_context.Error.SendTraceTag(4012252u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "projectSitesUpdated: WEB_ID {0}, CAT_UID {1}, OWNER_REL_UID {2}, OWNER_SPGROUPID {3}, MEMBER_REL_UID {4}, MEMBER_SPGROUPID {5}, VISITOR_REL_UID {6}, VISITOR_SPGROUPID {7}", projectSiteSPGroupAssociationsUdtRecord6.WEB_ID, projectSiteSPGroupAssociationsUdtRecord6.CAT_UID, projectSiteSPGroupAssociationsUdtRecord6.OWNER_REL_UID, projectSiteSPGroupAssociationsUdtRecord6.OWNER_SPGROUPID, projectSiteSPGroupAssociationsUdtRecord6.MEMBER_REL_UID, projectSiteSPGroupAssociationsUdtRecord6.MEMBER_SPGROUPID, projectSiteSPGroupAssociationsUdtRecord6.VISITOR_REL_UID, projectSiteSPGroupAssociationsUdtRecord6.VISITOR_SPGROUPID);
			}
			foreach (SecurityDalBase.ProjectSiteSPGroupAssociationsUdtRecord item2 in enumerable)
			{
				_context.Error.SendTraceTag(4012253u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "projectSitesAddedOrUpdated: WEB_ID {0}, CAT_UID {1}, OWNER_REL_UID {2}, OWNER_SPGROUPID {3}, MEMBER_REL_UID {4}, MEMBER_SPGROUPID {5}, VISITOR_REL_UID {6}, VISITOR_SPGROUPID {7}", item2.WEB_ID, item2.CAT_UID, item2.OWNER_REL_UID, item2.OWNER_SPGROUPID, item2.MEMBER_REL_UID, item2.MEMBER_SPGROUPID, item2.VISITOR_REL_UID, item2.VISITOR_SPGROUPID);
			}
			foreach (Guid item3 in hashSet)
			{
				_context.Error.SendTraceTag(4012254u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "projectSitesRemoved: WEB_ID {0}", item3);
			}
			foreach (SecurityDalBase.SPGroupCategoryRelationUdtRecord item4 in list)
			{
				_context.Error.SendTraceTag(4012255u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "relationsToAdd: CAT_UID {0}, REL_UID {1}, RELATION_TYPE {2}, SPGROUPID {3}", item4.CAT_UID, item4.REL_UID, item4.RELATION_TYPE, item4.SPGROUPID);
			}
			foreach (Guid item5 in hashSet2)
			{
				_context.Error.SendTraceTag(4012256u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "relationsToRemove: REL_ID {0}", item5);
			}
			_context.Dal.Operational.Security.UpdateProjectSiteSPGroupAssociations(enumerable, hashSet, list, hashSet2);
		}
		_context.Error.SendTraceTag(837341u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "Leaving HandleChangesInProjectSiteAssociatedGroups");
	}

	private void ProcessSingleAssociatedGroup(IList<SecurityDalBase.SPGroupCategoryRelationUdtRecord> relationsToAdd, ISet<Guid> relationsToRemove, Guid categoryUid, Guid? oldRelationUid, ref Guid? newRelationUid, AssociatedGroupType associatedGroupType, int? fromGroupId, int? toGroupId)
	{
		if (fromGroupId != toGroupId)
		{
			if (fromGroupId.HasValue && oldRelationUid.HasValue)
			{
				_context.Error.SendTraceTag(837342u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Removing {0} relation on group id={1}", associatedGroupType, fromGroupId.Value);
				relationsToRemove.Add(oldRelationUid.Value);
			}
			if (toGroupId.HasValue)
			{
				_context.Error.SendTraceTag(837343u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Adding {0} relation on group id={1}", associatedGroupType, toGroupId.Value);
				newRelationUid = PSUtility.NewSequentialUid();
				relationsToAdd.Add(new SecurityDalBase.SPGroupCategoryRelationUdtRecord
				{
					SPGROUPID = toGroupId.Value,
					CAT_UID = categoryUid,
					REL_UID = newRelationUid.Value,
					RELATION_TYPE = (int)associatedGroupType
				});
			}
		}
	}

	private Guid? GetProjUidForProjectSite(SPWeb web)
	{
		DataRow[] array = (from dr in _projectSiteInfo.Value.Rows.OfType<DataRow>()
			where dr.Field<string>("WPROJ_STS_SUBWEB_NAME").TrimStart('/').Equals(web.ServerRelativeUrl.TrimStart('/'), StringComparison.OrdinalIgnoreCase)
			select dr).ToArray();
		if (!array.Any())
		{
			return null;
		}
		return array[0].Field<Guid>("PROJ_UID");
	}

	private Guid? GetProjUidForProjectSite(Guid webId)
	{
		SPWeb val = _context.Site.OpenWeb(webId);
		try
		{
			return GetProjUidForProjectSite(val);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal void EnsureSPGroupsForSPSecurityMode()
	{
		//IL_061e: Expected O, but got Unknown
		//IL_073a: Expected O, but got Unknown
		_context.Error.SendTraceTag(837344u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "Entering EnsureSPGroupsForSPSecurityMode");
		CultureInfo cultureInfo = CultureInfo.GetCultureInfo(ServerSettings.GetReadOnlySettings(_context).GetValue<int>("WADMIN_DEFAULT_LANGUAGE"));
		if (_context.LanguageCulture != cultureInfo)
		{
			_context.Error.SendTraceTag(7079838u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Unexpected, "The context's language culture does not match the default language of the PWA instance, and that must be the case for group matching by name to work. {0} vs. {1}", _context.LanguageCulture.Name, cultureInfo.Name);
			throw new InvalidOperationException("Language culture mismatch");
		}
		List<Tuple<SPGroup, string>> list = new List<Tuple<SPGroup, string>>();
		List<SecurityDalBase.SPGroupLinkInfoUdtRecord> list2 = new List<SecurityDalBase.SPGroupLinkInfoUdtRecord>();
		HashSet<Guid> hashSet = new HashSet<Guid>();
		SPGroup val = null;
		SPGroupCollection siteGroups = _context.Site.RootWeb.SiteGroups;
		bool flag = false;
		Regex regex = new Regex("[ \" / \\\\ \\[ \\] : \\| < > \\+ = ; , \\? \\* ' @ ]", RegexOptions.IgnorePatternWhitespace | RegexOptions.CultureInvariant);
		foreach (SecurityGroupsDataSet.SecurityGroupsRow psOobGroupRow in ProjectServerGroups.Where((SecurityGroupsDataSet.SecurityGroupsRow dr) => PSSecurityGroup.IsDefault(dr.WSEC_GRP_UID)))
		{
			string psGroupDisplayName = psOobGroupRow.WSEC_GRP_NAME;
			string input = string.Format(_context.LanguageCulture, PSResourceManager.PSI.GetString("SPGROUP_NAME_POSTFIX", _context.LanguageCulture), new object[1] { psGroupDisplayName });
			input = regex.Replace(input, " ").Trim();
			int? spGroupId = psOobGroupRow.Field<int?>("WSEC_GRP_SPGROUPID");
			if (!spGroupId.HasValue || SharePointWrapper.GetSPGroupByIdNoThrow(siteGroups, spGroupId.Value) == null)
			{
				SPGroup sPGroupByNameNoThrow = SharePointWrapper.GetSPGroupByNameNoThrow(siteGroups, input);
				if (sPGroupByNameNoThrow != null)
				{
					ref int? reference = ref spGroupId;
					reference = ((SPMember)sPGroupByNameNoThrow).ID;
					_context.Error.SendTraceTag(837345u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Associating existing SP Group '{0}' with ID {1} to match Project Server OOB security group '{2}'; matched by name", PIIUtility.FormatForPIIScrub(input), spGroupId, PIIUtility.FormatForPIIScrub(psGroupDisplayName));
				}
				else
				{
					siteGroups.Add(input, (SPMember)(object)_context.Site.SystemAccount, (SPUser)null, psOobGroupRow.WSEC_GRP_DESC);
					ref int? reference2 = ref spGroupId;
					reference2 = ((SPMember)siteGroups[input]).ID;
					flag = true;
					_context.Error.SendTraceTag(837346u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Created SP Group '{0}' with ID {1} to match Project Server OOB security group '{2}'", PIIUtility.FormatForPIIScrub(input), spGroupId, PIIUtility.FormatForPIIScrub(psGroupDisplayName));
				}
				list2.Add(new SecurityDalBase.SPGroupLinkInfoUdtRecord
				{
					WSEC_GRP_UID = psOobGroupRow.WSEC_GRP_UID,
					WSEC_GRP_SPGROUPID = spGroupId.Value
				});
				SecurityGroupsDataSet.SecurityGroupsRow[] array = (from row in ProjectServerGroups
					where row.WSEC_GRP_UID != psOobGroupRow.WSEC_GRP_UID
					where row.WSEC_GRP_NAME == psGroupDisplayName || row.Field<int?>("WSEC_GRP_SPGROUPID") == spGroupId.Value
					select row).ToArray();
				SecurityGroupsDataSet.SecurityGroupsRow[] array2 = array;
				foreach (SecurityGroupsDataSet.SecurityGroupsRow securityGroupsRow in array2)
				{
					int? num2 = securityGroupsRow.Field<int?>("WSEC_GRP_SPGROUPID");
					_context.Error.SendTraceTag(7079839u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Monitorable, "Deleting PS group '{0}' with uid {1} and SP group id {2} because it conflicts with new/existing PS group '{3}' with SP group id {4}", PIIUtility.FormatForPIIScrub(securityGroupsRow.WSEC_GRP_NAME), securityGroupsRow.WSEC_GRP_UID, (!num2.HasValue) ? "<null>" : num2.ToInvariantString(), PIIUtility.FormatForPIIScrub(psGroupDisplayName), spGroupId.Value);
				}
				hashSet.UnionWith(from row in array
					select row.WSEC_GRP_UID into uid
					where !PSSecurityGroup.IsDefault(uid)
					select uid);
			}
			list.Add(Tuple.Create<SPGroup, string>(siteGroups.GetByID(spGroupId.Value), input));
			if (psOobGroupRow.WSEC_GRP_UID == PSSecurityGroup.Administrators)
			{
				val = siteGroups.GetByID(spGroupId.Value);
			}
		}
		if (hashSet.Any())
		{
			_context.Dal.Operational.Admin.DeleteGroups(hashSet);
			_psGroups = null;
		}
		if (list2.Any())
		{
			_context.Dal.Operational.Security.SetGroupLinksToSPGroups(list2);
			_psGroups = null;
		}
		if (val == null)
		{
			_context.Error.SendTraceTag(837347u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Monitorable, "The Project Server Administrators security group was not found in the project DB");
		}
		else
		{
			foreach (Tuple<SPGroup, string> item3 in list)
			{
				SPGroup item = item3.Item1;
				string item2 = item3.Item2;
				if (item.Owner.ID != ((SPMember)val).ID)
				{
					_context.Error.SendTraceTag(837376u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Setting owner for SPGroup '{0}' to '{1}'", PIIUtility.FormatForPIIScrub(((SPPrincipal)item).Name), PIIUtility.FormatForPIIScrub(((SPPrincipal)val).Name));
					try
					{
						item.Owner = (SPMember)(object)val;
						item.Update();
						flag = true;
					}
					catch (SPException ex)
					{
						SPException ex2 = ex;
						_context.Error.SendTraceTag(1648582u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.High, "Failed to set owner for SPGroup '{0}' to '{1}'.  Exception: {2}", PIIUtility.FormatForPIIScrub(((SPPrincipal)item).Name), PIIUtility.FormatForPIIScrub(((SPPrincipal)val).Name), ex2);
					}
					catch (SqlException ex3)
					{
						_context.Error.SendTraceTag(1648583u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.High, "Failed to set owner for SPGroup '{0}' to '{1}'.  Exception: {2}", PIIUtility.FormatForPIIScrub(((SPPrincipal)item).Name), PIIUtility.FormatForPIIScrub(((SPPrincipal)val).Name), ex3);
					}
				}
				if (!((SPPrincipal)item).Name.Equals(item2, StringComparison.Ordinal))
				{
					_context.Error.SendTraceTag(837377u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Monitorable, "Setting name for SPGroup '{0}' to '{1}'", PIIUtility.FormatForPIIScrub(((SPPrincipal)item).Name), PIIUtility.FormatForPIIScrub(item2));
					try
					{
						((SPPrincipal)item).Name = item2;
						item.Update();
						flag = true;
					}
					catch (SPException ex4)
					{
						SPException ex5 = ex4;
						_context.Error.SendTraceTag(1648584u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Unexpected, "Failed to rename SPGroup '{0}' to '{1}'.  Exception: {2}", PIIUtility.FormatForPIIScrub(((SPPrincipal)item).Name), PIIUtility.FormatForPIIScrub(item2), ex5);
					}
					catch (SqlException ex6)
					{
						_context.Error.SendTraceTag(1648585u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Unexpected, "Failed to rename SPGroup '{0}' to '{1}'.  Exception: {2}", PIIUtility.FormatForPIIScrub(((SPPrincipal)item).Name), PIIUtility.FormatForPIIScrub(item2), ex6);
					}
				}
			}
		}
		if (flag)
		{
			_context.Site.RootWeb.Update();
		}
	}

	private void DeletePSSecurityModeRolesForWebs()
	{
		SharePointSecurityHelper sharePointSecurityHelper = new SharePointSecurityHelper(_context);
		HashSet<Guid> hashSet = new HashSet<Guid>();
		foreach (SPWeb item in _context.Site.SafeEnumerateWebs())
		{
			_context.Error.SendTraceTag(264390u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "DeletePSSecurityModeRolesForWebs; web = {0}", item.Url);
			SPWeb firstUniqueRoleDefinitionWeb = item.FirstUniqueRoleDefinitionWeb;
			if (!hashSet.Contains(firstUniqueRoleDefinitionWeb.ID))
			{
				hashSet.Add(firstUniqueRoleDefinitionWeb.ID);
				sharePointSecurityHelper.DeleteRoles(item);
				item.Update();
				_context.Error.ClearAllErrors();
			}
		}
	}

	private void SetAssociatedGroupsForPWASite(SPWeb web)
	{
		_context.Error.SendTraceTag(837378u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "Entering SetAssociatedGroupsForPWASite; web={0}", web.Url);
		int? num = (from dr in ProjectServerGroups
			where dr.WSEC_GRP_UID == PSSecurityGroup.Administrators
			select dr.Field<int?>("WSEC_GRP_SPGROUPID")).FirstOrDefault();
		if (num.HasValue)
		{
			SPGroup sPGroupByIdNoThrow = SharePointWrapper.GetSPGroupByIdNoThrow(_context.Site.RootWeb.SiteGroups, num.Value);
			if (sPGroupByIdNoThrow != null)
			{
				if (web.AssociatedOwnerGroup == null || ((SPMember)web.AssociatedOwnerGroup).ID != ((SPMember)sPGroupByIdNoThrow).ID)
				{
					_context.Error.SendTraceTag(837379u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Setting the associated owners group for PWA to Project Administrators; web={0}", web.Url);
					web.AssociatedOwnerGroup = sPGroupByIdNoThrow;
				}
			}
			else
			{
				_context.Error.SendTraceTag(837380u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Monitorable, "Failed to set the associated owners group for PWA ({0}).  The registered Project Administrators SPGroup id={1} was not found.", web.Url, num.Value);
			}
		}
		else
		{
			_context.Error.SendTraceTag(837381u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Monitorable, "Failed to set the associated owners group for PWA ({0}).  The Project Administrators SPGroup was not found.", web.Url);
		}
		int? num2 = (from dr in ProjectServerGroups
			where dr.WSEC_GRP_UID == PSSecurityGroup.TeamMembers
			select dr.Field<int?>("WSEC_GRP_SPGROUPID")).FirstOrDefault();
		if (num2.HasValue)
		{
			SPGroup sPGroupByIdNoThrow2 = SharePointWrapper.GetSPGroupByIdNoThrow(_context.Site.RootWeb.SiteGroups, num2.Value);
			if (sPGroupByIdNoThrow2 != null)
			{
				if (web.AssociatedMemberGroup == null || ((SPMember)web.AssociatedMemberGroup).ID != ((SPMember)sPGroupByIdNoThrow2).ID)
				{
					_context.Error.SendTraceTag(837382u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Setting the associated members group for PWA to Project Team Members; web={0}", web.Url);
					web.AssociatedMemberGroup = sPGroupByIdNoThrow2;
				}
			}
			else
			{
				_context.Error.SendTraceTag(837383u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Monitorable, "Failed to set the associated members group for PWA ({0}).  The registered Project Team Members SPGroup id={1} was not found.", web.Url, num2.Value);
			}
		}
		else
		{
			_context.Error.SendTraceTag(837384u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Monitorable, "Failed to set the associated members group for PWA ({0}).  The Project Team Members SPGroup was not found.", web.Url);
		}
		if (web.AssociatedVisitorGroup != null)
		{
			_context.Error.SendTraceTag(837385u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Setting the associated visitors group for PWA to nothing; web={0}", web.Url);
			web.AssociatedVisitorGroup = null;
		}
		web.Update();
	}

	private void CreateRoleAssignmentsForOOBGroups(SPWeb web)
	{
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		_context.Error.SendTraceTag(837386u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "Entering CreateRoleAssignmentsForOOBGroupsOnPWASite; web={0}", web.Url);
		SPRoleDefinition orCreateManageSubsitesRoleDefinition = GetOrCreateManageSubsitesRoleDefinition(web);
		SPWeb val = _context.Site.OpenWeb(web.ID);
		try
		{
			SharePointSecurityHelper sharePointSecurityHelper = new SharePointSecurityHelper(_context);
			SPList pDPListObject = PDPUtility.GetPDPListObject(val);
			SPList workflowHistoryList = sharePointSecurityHelper.GetWorkflowHistoryList(val);
			SPList workflowTaskList = sharePointSecurityHelper.GetWorkflowTaskList(val);
			foreach (SecurityGroupsDataSet.SecurityGroupsRow item in ProjectServerGroups.Where((SecurityGroupsDataSet.SecurityGroupsRow dr) => PSSecurityGroup.IsDefault(dr.WSEC_GRP_UID)))
			{
				int? num = item.Field<int?>("WSEC_GRP_SPGROUPID");
				if (!num.HasValue)
				{
					_context.Error.SendTraceTag(1869201u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.High, "There isn't an associated SPGroup for PS OOB security group '{0}', and there should be", PIIUtility.FormatForPIIScrub(item.WSEC_GRP_NAME));
					continue;
				}
				SPGroup sPGroupByIdNoThrow = SharePointWrapper.GetSPGroupByIdNoThrow(_context.Site.RootWeb.SiteGroups, num.Value);
				if (sPGroupByIdNoThrow == null)
				{
					_context.Error.SendTraceTag(1869202u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.High, "Failed to find the associated SPGroup (id={0}) for PS OOB security group '{1}'", num.Value, PIIUtility.FormatForPIIScrub(item.WSEC_GRP_NAME));
					continue;
				}
				if (!_pwaRolesForOOBGroups.TryGetValue(item.WSEC_GRP_UID, out var value))
				{
					_context.Error.SendTraceTag(837387u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.High, "Missing entry in _pwaRolesForOOBGroups for PS OOB security group '{0}' ({1})", PIIUtility.FormatForPIIScrub(item.WSEC_GRP_NAME), item.WSEC_GRP_UID);
					continue;
				}
				SPRoleDefinition[] array = (SPRoleDefinition[])(object)new SPRoleDefinition[1] { val.RoleDefinitions.GetByType(value) };
				SPRoleDefinition[] array2 = array;
				if (_oobGroupsWithManageSubsites.Contains(item.WSEC_GRP_UID))
				{
					array2 = array2.Concat((IEnumerable<SPRoleDefinition>)(object)new SPRoleDefinition[1] { orCreateManageSubsitesRoleDefinition }).ToArray();
				}
				_context.Error.SendTraceTag(837388u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Setting role assignment {0} for group '{1}' on pwa site {2}", value, PIIUtility.FormatForPIIScrub(((SPPrincipal)sPGroupByIdNoThrow).Name), val.Url);
				SetRoleAssignmentForPrincipal((SPPrincipal)(object)sPGroupByIdNoThrow, array2, (SPSecurableObject)(object)val);
				if (pDPListObject != null)
				{
					_context.Error.SendTraceTag(1869203u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Setting role assignment {0} for group '{1}' on PDP list", value, PIIUtility.FormatForPIIScrub(((SPPrincipal)sPGroupByIdNoThrow).Name));
					SetRoleAssignmentForPrincipal((SPPrincipal)(object)sPGroupByIdNoThrow, array, (SPSecurableObject)(object)pDPListObject);
				}
				if (workflowHistoryList != null)
				{
					_context.Error.SendTraceTag(1869204u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Setting role assignment {0} for group '{1}' on Workflow History list", value, PIIUtility.FormatForPIIScrub(((SPPrincipal)sPGroupByIdNoThrow).Name));
					SetRoleAssignmentForPrincipal((SPPrincipal)(object)sPGroupByIdNoThrow, array, (SPSecurableObject)(object)workflowHistoryList);
				}
				if (workflowTaskList != null)
				{
					_context.Error.SendTraceTag(1869205u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Medium, "Setting role assignment {0} for group '{1}' on Workflow Task list", value, PIIUtility.FormatForPIIScrub(((SPPrincipal)sPGroupByIdNoThrow).Name));
					SetRoleAssignmentForPrincipal((SPPrincipal)(object)sPGroupByIdNoThrow, array, (SPSecurableObject)(object)workflowTaskList);
				}
			}
			val.Update();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private SPRoleDefinition GetOrCreateManageSubsitesRoleDefinition(SPWeb web)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Invalid comparison between Unknown and I8
		_context.Error.SendTraceTag(1869206u, ULSCat.msoulscat_PS_ProjectSecurity, ULSTraceLevel.Verbose, "Entering GetOrCreateManageSubsitesRoleDefinition; web={0}", web.Url);
		CultureInfo languageOfRoleDefinitions = new SharePointSecurityHelper(_context).GetLanguageOfRoleDefinitions(web);
		string roleName = PSResourceManager.PSI.GetString("ADMIN_WSS_PWA_MANAGESUBSITES_ROLE_NAME", languageOfRoleDefinitions);
		string description = PSResourceManager.PSI.GetString("ADMIN_WSS_PWA_MANAGESUBSITES_ROLE_DESCRIPTION", languageOfRoleDefinitions);
		SPRoleDefinition val = ((IEnumerable)web.RoleDefinitions).OfType<SPRoleDefinition>().FirstOrDefault((SPRoleDefinition rd) => rd.Name == roleName);
		if (val != null)
		{
			if ((long)val.BasePermissions != 8388608)
			{
				val.BasePermissions = (SPBasePermissions)8388608;
				val.Update();
			}
			return val;
		}
		SPRoleDefinition val2 = new SPRoleDefinition();
		val2.BasePermissions = (SPBasePermissions)8388608;
		val2.Name = roleName;
		val2.Description = description;
		SPRoleDefinition val3 = val2;
		web.FirstUniqueRoleDefinitionWeb.RoleDefinitions.Add(val3);
		web.FirstUniqueRoleDefinitionWeb.Update();
		return web.FirstUniqueRoleDefinitionWeb.RoleDefinitions[roleName];
	}

	private void SetRoleAssignmentForPrincipal(SPPrincipal principal, IEnumerable<SPRoleDefinition> roleDefs, SPSecurableObject securableObject)
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected O, but got Unknown
		if (!securableObject.HasUniqueRoleAssignments)
		{
			securableObject.BreakRoleInheritance(false);
		}
		bool flag = true;
		SPRoleAssignment val = ((IEnumerable)securableObject.RoleAssignments).OfType<SPRoleAssignment>().FirstOrDefault((SPRoleAssignment ra) => ((SPMember)ra.Member).ID == ((SPMember)principal).ID);
		if (val != null)
		{
			HashSet<int> hashSet = (from rd in ((IEnumerable)val.RoleDefinitionBindings).OfType<SPRoleDefinition>()
				select rd.Id).ToSet();
			IEnumerable<int> enumerable = roleDefs.Select((SPRoleDefinition rd) => rd.Id);
			if (!hashSet.SetEquals(enumerable))
			{
				securableObject.RoleAssignments.Remove(principal);
			}
			else
			{
				flag = false;
			}
		}
		if (!flag)
		{
			return;
		}
		SPRoleAssignment val2 = new SPRoleAssignment(principal);
		foreach (SPRoleDefinition roleDef in roleDefs)
		{
			val2.RoleDefinitionBindings.Add(roleDef);
		}
		securableObject.RoleAssignments.Add(val2);
	}

	public void ForEachProjectSite(Action<SPWeb> action)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		SPSite val = new SPSite(_context.Site.ID, SPUserToken.SystemAccount);
		try
		{
			foreach (DataRow row in _projectSiteInfo.Value.Rows)
			{
				SPWeb val2 = null;
				bool flag = false;
				try
				{
					string text = "/" + row.Field<string>("WPROJ_STS_SUBWEB_NAME").TrimStart('/');
					try
					{
						val2 = val.OpenWeb(text);
						flag = Project.IsProjectSite(val2);
					}
					catch (ArgumentException)
					{
						_context.Error.SendTraceTag(1062621u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Monitorable, "Failed to open Web that is registered in the ProjectServer database as a Project Site.  WPROJ_STS_SUBWEB_NAME={0}", PIIUtility.FormatForPIIScrub(text));
						goto end_IL_0048;
					}
					catch (FileNotFoundException)
					{
						_context.Error.SendTraceTag(264401u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Monitorable, "Failed to open Web that is registered in the ProjectServer database as a Project Site.  WPROJ_STS_SUBWEB_NAME={0}", PIIUtility.FormatForPIIScrub(text));
						goto end_IL_0048;
					}
					catch (SPException)
					{
						_context.Error.SendTraceTag(264402u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Monitorable, "Failed to open Web that is registered in the ProjectServer database as a Project Site.  WPROJ_STS_SUBWEB_NAME={0}", PIIUtility.FormatForPIIScrub(text));
						goto end_IL_0048;
					}
					if (flag)
					{
						action(val2);
						continue;
					}
					_context.Error.SendTraceTag(264403u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Monitorable, "Web is registered in the ProjectServer database as a Project Site, but its site template indicates that it is not a Project Site.  Web = {0}", val2.Url);
					end_IL_0048:;
				}
				finally
				{
					if (val2 != null)
					{
						val2.Dispose();
					}
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
