using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Events;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class AdSync
{
	private IPlatformContext _context;

	private Security _security;

	private Admin _admin;

	private ServerEventManager _sem;

	private ActiveDirectoryUtility _adUtility;

	private UserSyncUtility _userSyncUtility;

	public AdSync(IPlatformContext context)
	{
		_context = context;
		_admin = new Admin(_context);
		_security = new Security(_context);
		_sem = ServerEventManager.GetServerEventManager(_context);
		_adUtility = new ActiveDirectoryUtility(_context);
		_userSyncUtility = new UserSyncUtility(_context);
	}

	public bool ExecuteERPSync(MessageContext mContext)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		_context.Error.SendTraceTag(959787385u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Verbose, "ExecuteERPSync: Project Server ERP Active Directory Synchronization is initializing (reading settings and user information from the Project Server database)");
		SPMonitoredScope val = new SPMonitoredScope("ExecuteERPSync");
		ADSyncStatus aDSyncStatus;
		try
		{
			ADSyncERPSettings3 activeDirectorySyncEnterpriseResourcePoolSettings = _admin.GetActiveDirectorySyncEnterpriseResourcePoolSettings3();
			_admin.SetActiveDirectorySyncEnterpriseResourcePoolSyncStatus(ADSyncStatus.InProgress);
			if (activeDirectorySyncEnterpriseResourcePoolSettings.ADGroupGuids.Any())
			{
				try
				{
					aDSyncStatus = SyncErp(activeDirectorySyncEnterpriseResourcePoolSettings, mContext);
					_admin.SetActiveDirectorySyncEnterpriseResourcePoolSyncStatus(aDSyncStatus);
				}
				catch (Exception ex)
				{
					_context.Error.SendEventWithExceptionTag(947480887u, ULSCat.msoulscat_PS_ADSync, PSUlsEventID.AdSyncExceptionOccurred, ULSTraceLevel.Monitorable, "ExecuteERPSync", "An exception occurred when reading resource data and synchronizing the enterprise resource pool with Active Directory.", ex);
					_admin.SetActiveDirectorySyncEnterpriseResourcePoolSyncStatus(ADSyncStatus.Failed);
					throw;
				}
			}
			else
			{
				_context.Error.SendTraceTag(2160800u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "No AD Group is present for synchronization");
				aDSyncStatus = ADSyncStatus.GroupNotFound;
				_admin.SetActiveDirectorySyncEnterpriseResourcePoolSyncStatus(ADSyncStatus.GroupNotFound);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		_context.Error.SendTraceTag(1623632u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Verbose, "ExecuteERPSync: ERP sync execution done with status={0}", aDSyncStatus);
		return aDSyncStatus == ADSyncStatus.Succeeded;
	}

	private Dictionary<Guid, string> SyncAdGroup(SyncTypeEnum syncType, Dictionary<Guid, ActiveDirectoryUser> adMembers, IEnumerable<Guid> resUids, bool reactivateInactiveUsers, out ADSyncStatus status)
	{
		status = ADSyncStatus.Failed;
		_context.Error.SendTraceTag(2422681u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "SyncAdGroup: Building initial indices");
		Dictionary<Guid, Guid> adGuidToResUidMap = _userSyncUtility.UserDataRows.Where((ResourceAuthorizationDataSet.ResourcesRow dr) => !dr.IsWRES_AD_GUIDNull() && dr.WRES_AD_GUID != Guid.Empty).ToDictionaryWithDuplicateKeyEvent((ResourceAuthorizationDataSet.ResourcesRow dr) => dr.WRES_AD_GUID, (ResourceAuthorizationDataSet.ResourcesRow dr) => dr.RES_UID, delegate(Guid guid2, Guid droppedElement, Guid existingElement)
		{
			_context.Error.SendTraceTag(2422682u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.High, "building adGuidToResUidMap - duplicate key was found and ignored: [adguid {0}, dropped resuid {1}, existing resuid {2}]", guid2, droppedElement, existingElement);
		});
		Dictionary<Guid, ResourceAuthorizationDataSet.ResourcesRow> dictionary = _userSyncUtility.UserDataRows.ToDictionaryWithDuplicateKeyEvent((ResourceAuthorizationDataSet.ResourcesRow dr) => dr.RES_UID, delegate(Guid guid2, ResourceAuthorizationDataSet.ResourcesRow droppedElement, ResourceAuthorizationDataSet.ResourcesRow existingElement)
		{
			_context.Error.SendTraceTag(2422683u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.High, "building resUidToUserMap - duplicate key was found and ignored: [resuid {0}]", guid2);
		});
		Dictionary<Guid, ResourceDataSet.ResourcesRow> dictionary2 = _userSyncUtility.ResourceDataRows.ToDictionaryWithDuplicateKeyEvent((ResourceDataSet.ResourcesRow dr) => dr.RES_UID, delegate(Guid guid2, ResourceDataSet.ResourcesRow droppedElement, ResourceDataSet.ResourcesRow existingElement)
		{
			_context.Error.SendTraceTag(2422684u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.High, "building resUidToResourceMap - duplicate key was found and ignored: [resuid {0}]", guid2);
		});
		_context.Error.SendTraceTag(2422685u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "SyncAdGroup: Building update list with AD guid matching");
		Dictionary<Guid, ActiveDirectoryUser>.KeyCollection keys = adMembers.Keys;
		Dictionary<Guid, Guid>.KeyCollection keys2 = adGuidToResUidMap.Keys;
		HashSet<Guid> adGuidsInActiveDirectoryAndProject = keys.Intersect(keys2).ToSet();
		Dictionary<Guid, Guid> dictionary3 = adGuidsInActiveDirectoryAndProject.ToDictionaryWithDuplicateKeyEvent((Guid adGuid) => adGuidToResUidMap[adGuid], delegate(Guid guid2, Guid droppedElement, Guid existingElement)
		{
			_context.Error.SendTraceTag(2422686u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.High, "building toUpdate_resUidToAdGuidMap - duplicate key was found and ignored: [resuid {0}, dropped adguid {1}, existing adguid {2}]", guid2, droppedElement, existingElement);
		});
		_context.Error.SendTraceTag(2422687u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "SyncAdGroup: Building update list with account name matching");
		Dictionary<string, Guid> accountToResUidMap = dictionary.Values.Where((ResourceAuthorizationDataSet.ResourcesRow dr) => !string.IsNullOrEmpty(dr.Field<string>("WRES_CLAIMS_ACCOUNT"))).ToDictionaryWithDuplicateKeyEvent((ResourceAuthorizationDataSet.ResourcesRow dr) => dr.Field<string>("WRES_CLAIMS_ACCOUNT").ToLowerInvariant(), (ResourceAuthorizationDataSet.ResourcesRow dr) => dr.RES_UID, delegate(string text, Guid droppedElement, Guid existingElement)
		{
			_context.Error.SendTraceTag(2422688u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.High, "building accountToResUidMap - duplicate key was found and ignored: [claimsaccount {0}, dropped resuid {1}, existing resuid {2}]", text, droppedElement, existingElement);
		});
		Dictionary<string, Guid> accountToAdGuidMap = adMembers.Values.Where((ActiveDirectoryUser mem) => !string.IsNullOrEmpty(mem.UserAccount)).ToDictionaryWithDuplicateKeyEvent((ActiveDirectoryUser mem) => ClaimsHelper.ConvertAccountFormat(mem.UserAccount).ToLowerInvariant(), (ActiveDirectoryUser mem) => mem.AdGuid, delegate(string text, Guid droppedElement, Guid existingElement)
		{
			_context.Error.SendTraceTag(2422689u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.High, "building accountToAdGuidMap - duplicate key was found and ignored: [claimsaccount {0}, dropped adguid {1}, existing adguid {2}]", text, droppedElement, existingElement);
		});
		string[] source = accountToResUidMap.Keys.Intersect(accountToAdGuidMap.Keys).ToArray();
		string[] enumerable = source.Where((string acct) => !adGuidsInActiveDirectoryAndProject.Contains(accountToAdGuidMap[acct])).ToArray();
		dictionary3.AppendDictionary(enumerable.ToDictionaryWithDuplicateKeyEvent((string acct) => accountToResUidMap[acct], (string acct) => accountToAdGuidMap[acct], delegate(Guid guid2, Guid droppedElement, Guid existingElement)
		{
			_context.Error.SendTraceTag(2422690u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.High, "building toUpdate_resUidToAdGuidMap - duplicate key was found and ignored: [resuid {0}, dropped adguid {1}, existing adguid {2}]", guid2, droppedElement, existingElement);
		}));
		_context.Error.SendTraceTag(2422691u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "SyncAdGroup: Building add list");
		Guid[] array = keys.Except(dictionary3.Values).ToArray();
		Guid[] array2 = array;
		_context.Error.SendTraceTag(2422720u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "SyncAdGroup: Processing update list with {0} entries", dictionary3.Count);
		_userSyncUtility.BeginUpdateSession();
		foreach (KeyValuePair<Guid, Guid> item in dictionary3)
		{
			Guid key = item.Key;
			Guid value = item.Value;
			try
			{
				if (_userSyncUtility.UpdateResource(ref status, dictionary[key], dictionary2[key], adMembers[value], reactivateInactiveUsers, syncType == SyncTypeEnum.ActiveDirectoryEnterpriseResourcePoolSync, syncType == SyncTypeEnum.ActiveDirectoryEnterpriseResourcePoolSync))
				{
					_context.Error.SendTraceTag(1451392u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Verbose, "Existing resource {0} was found in AD, and is different - merging results", key);
					adGuidToResUidMap[value] = key;
				}
				else
				{
					_context.Error.SendTraceTag(1590491u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Verbose, "Existing resource {0} was found in AD, and is identical - no update performed", key);
				}
			}
			catch (Exception ex)
			{
				_context.Error.SendEventWithExceptionTag(947480929u, ULSCat.msoulscat_PS_ADSync, PSUlsEventID.AdSyncExceptionOccurred, ULSTraceLevel.Monitorable, "SyncADGroup:1", string.Format(CultureInfo.InvariantCulture, "An exception occurred while determining how to modify a resource as part of Active Directory sync. RES_UID={0}", new object[1] { key }), ex);
				throw;
			}
		}
		_context.Error.SendTraceTag(2422721u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "SyncAdGroup: Processing add list with {0} entries", array2.Length);
		Guid[] array3 = array2;
		foreach (Guid guid in array3)
		{
			try
			{
				_userSyncUtility.CreateResource(out var user, ref status, (syncType == SyncTypeEnum.ActiveDirectorySecurityGroupSync) ? Microsoft.Office.Project.Server.Library.Resource.Type.PureUser : Microsoft.Office.Project.Server.Library.Resource.Type.WorkResource, adMembers[guid], markAsActive: true, syncType == SyncTypeEnum.ActiveDirectoryEnterpriseResourcePoolSync);
				_context.Error.SendTraceTag(1451400u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Verbose, "AD member {0} was NOT matched to an existing resource - creating new user {1}, {2}", guid, user.RES_UID, PIIUtility.FormatForPIIScrub(adMembers[guid].DisplayName));
				adGuidToResUidMap[guid] = user.RES_UID;
			}
			catch (Exception ex2)
			{
				_context.Error.SendEventWithExceptionTag(947480930u, ULSCat.msoulscat_PS_ADSync, PSUlsEventID.AdSyncExceptionOccurred, ULSTraceLevel.Monitorable, "SyncADGroup:3", string.Format(CultureInfo.InvariantCulture, "An exception occurred while adding active directory users to project server. The affected active directory user is {0}", new object[1] { guid }), ex2);
				throw;
			}
		}
		_context.Error.SendTraceTag(2422722u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "SyncAdGroup: Updating database");
		status = _userSyncUtility.WriteChangesToDatabase();
		_context.Error.SendTraceTag(2422724u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "SyncAdGroup: Building return set");
		ISet<Guid> failedResourceUids = new HashSet<Guid>(_userSyncUtility.FailedResourceUpdates.Keys);
		return keys.Where((Guid adGuid) => adGuidToResUidMap.ContainsKey(adGuid) && !failedResourceUids.Contains(adGuidToResUidMap[adGuid])).ToDictionaryWithDuplicateKeyEvent((Guid adGuid) => adGuidToResUidMap[adGuid], (Guid adGuid) => adMembers[adGuid].DistinguishedName, delegate(Guid guid2, string droppedElement, string existingElement)
		{
			_context.Error.SendTraceTag(2422725u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.High, "building resourcesInActiveDirectory - duplicate key was found and ignored: [resuid {0}, dropped dn {1}, existing dn {2}]", guid2, PIIUtility.FormatForPIIScrub(droppedElement), PIIUtility.FormatForPIIScrub(existingElement));
		});
	}

	private ADSyncStatus SyncErp(ADSyncERPSettings3 erpSettings, MessageContext mContext)
	{
		ADSyncStatus status = ADSyncStatus.Failed;
		string text = string.Join(",", erpSettings.ADGroupGuids);
		try
		{
			_context.Error.SendTraceTag(947480931u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Verbose, "Project Server ERP Active Directory Synchronization Starting. Active Directory groups: {0}", text);
			if (_context.Error.HasErrors)
			{
				return status;
			}
			AdSyncERPSynchronizingEventArgs e = new AdSyncERPSynchronizingEventArgs(Guid.Empty, text);
			_sem.Admin.FireAdSyncERPSynchronizing(_context, e);
			if (_context.Error.LastError == PSErrorID.GeneralActionCanceledByEventHandler || e.Cancel)
			{
				_context.Error.SendEventTag(947480933u, ULSCat.msoulscat_PS_ADSync, PSUlsEventID.AdSyncERPSyncCancelledByEvent);
				if (mContext != null)
				{
					mContext.ReturnValue = QueueProcReturnType.CancelGroup;
					mContext.AdminAction = QueueConstants.AdminAction.CanceledByEventHandler;
				}
			}
			else
			{
				Dictionary<Guid, ActiveDirectoryUser> groupMembers = _adUtility.GetGroupMembers(erpSettings.ADGroupGuids);
				if (groupMembers.Count == 0)
				{
					_context.Error.SendEventTag(947480934u, ULSCat.msoulscat_PS_ADSync, PSUlsEventID.AdSyncAdTopLevelGroupHasNoMembers, string.Empty, text);
				}
				Guid[] resUids = _userSyncUtility.UserDataRows.Select((ResourceAuthorizationDataSet.ResourcesRow dr) => dr.RES_UID).ToArray();
				Dictionary<Guid, string> resUIDToDistinguishedNameLookup = SyncAdGroup(SyncTypeEnum.ActiveDirectoryEnterpriseResourcePoolSync, groupMembers, resUids, erpSettings.AutoReactivateInactiveUsers, out status);
				AdSyncERPSynchronizedEventArgs e2 = new AdSyncERPSynchronizedEventArgs(Guid.Empty, text, resUIDToDistinguishedNameLookup);
				_sem.Admin.FireAdSyncERPSynchronized(_context, e2);
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendEventWithExceptionTag(947480935u, ULSCat.msoulscat_PS_ADSync, PSUlsEventID.AdSyncExceptionOccurred, ULSTraceLevel.Monitorable, "SyncErp", "An exception occurred while synchronizing the enterprise resource pool.", ex);
			throw;
		}
		finally
		{
			_context.Error.SendTraceTag(947480936u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Verbose, "Project Server ERP Active Directory Synchronization Ending. Active Directory groups: {0}, Status: {1}", text, status);
		}
		return status;
	}

	public bool ExecuteGroupsSync(MessageContext mContext)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		_context.Error.SendTraceTag(959787386u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Verbose, "ExecuteGroupsSync: Project Server Active Directory Group Synchronization started");
		ADSyncStatus aDSyncStatus = ADSyncStatus.Failed;
		SPMonitoredScope val = new SPMonitoredScope("ExecuteGroupsSync");
		try
		{
			try
			{
				ADSyncGroupSettings activeDirectorySyncGroupSettings = _admin.GetActiveDirectorySyncGroupSettings();
				_admin.SetActiveDirectorySyncGroupSyncStatus(ADSyncStatus.InProgress);
				_context.Error.ClearAllErrors();
				AdSyncGroupsSynchronizingEventArgs e = new AdSyncGroupsSynchronizingEventArgs();
				_sem.Admin.FireAdSyncGroupsSynchronizing(_context, e);
				if (_context.Error.LastError == PSErrorID.GeneralActionCanceledByEventHandler || e.Cancel)
				{
					_context.Error.SendEventTag(947480939u, ULSCat.msoulscat_PS_ADSync, PSUlsEventID.AdSyncSyncAllGroupsCancelledByEvent);
					if (mContext != null)
					{
						mContext.ReturnValue = QueueProcReturnType.CancelGroup;
						mContext.AdminAction = QueueConstants.AdminAction.CanceledByEventHandler;
					}
					aDSyncStatus = ADSyncStatus.Succeeded;
					return true;
				}
				List<ADSyncStatus> list = new List<ADSyncStatus>();
				SecurityGroupsDataSet securityGroupsDataSet = _security.ReadGroupSummariesAll();
				foreach (SecurityGroupsDataSet.SecurityGroupsRow securityGroup in securityGroupsDataSet.SecurityGroups)
				{
					if (!securityGroup.IsWSEC_GRP_AD_GUIDNull())
					{
						ADSyncStatus item;
						try
						{
							item = SyncGroup(securityGroup.WSEC_GRP_UID, mContext, activeDirectorySyncGroupSettings);
						}
						catch (Exception ex)
						{
							item = ADSyncStatus.Failed;
							_context.Error.SendEventWithExceptionTag(959805039u, ULSCat.msoulscat_PS_ADSync, PSUlsEventID.AdSyncExceptionOccurred, ULSTraceLevel.Monitorable, "SyncGroup", string.Format(CultureInfo.InvariantCulture, "An exception occurred while syncing a project server group with the Active Directory. Project group ID is '{0}'", new object[1] { securityGroup.WSEC_GRP_UID }), ex);
						}
						list.Add(item);
					}
				}
				AdSyncGroupsSynchronizedEventArgs e2 = new AdSyncGroupsSynchronizedEventArgs();
				_sem.Admin.FireAdSyncGroupsSynchronized(_context, e2);
				aDSyncStatus = ((list.Any() && !list.All((ADSyncStatus r) => r == ADSyncStatus.Succeeded)) ? ((!list.All((ADSyncStatus r) => r == ADSyncStatus.Failed)) ? ADSyncStatus.PartialFail : ADSyncStatus.Failed) : ADSyncStatus.Succeeded);
			}
			finally
			{
				_admin.SetActiveDirectorySyncGroupSyncStatus(aDSyncStatus);
				_context.Error.SendTraceTag(1623633u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Verbose, "ExecuteGroupsSync: Group sync execution done with status={0}", aDSyncStatus);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return aDSyncStatus == ADSyncStatus.Succeeded;
	}

	private ADSyncStatus SyncGroup(Guid pwaGroupGuid, MessageContext mContext, ADSyncGroupSettings grpSettings)
	{
		ADSyncStatus status = ADSyncStatus.Failed;
		bool flag = false;
		_context.Error.SendTraceTag(947480942u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Verbose, "Synchronization of an Active Directory Group with Project Server has started. PWA Group GUID: {0}", pwaGroupGuid);
		SecurityGroupsDataSet securityGroupsDataSet = _security.ReadGroup(pwaGroupGuid);
		ULS.ShipAssertTag(1966365u, ULSCat.msoulscat_PS_ADSync, securityGroupsDataSet != null && securityGroupsDataSet.SecurityGroups.Count == 1, "SyncGroup: Security group should exist since it was just retrieved");
		SecurityGroupsDataSet.SecurityGroupsRow securityGroupsRow = securityGroupsDataSet.SecurityGroups[0];
		string wSEC_GRP_NAME = securityGroupsRow.WSEC_GRP_NAME;
		ActiveDirectoryGroup activeDirectoryGroup = _adUtility.TryGetGroupInfoByGuid(securityGroupsRow.WSEC_GRP_AD_GUID);
		try
		{
			if (activeDirectoryGroup == null)
			{
				_context.Error.SendEventTag(947480943u, ULSCat.msoulscat_PS_ADSync, PSUlsEventID.AdSyncPWAGroupCouldNotBeResolved, securityGroupsRow.WSEC_GRP_UID, wSEC_GRP_NAME, securityGroupsRow.WSEC_GRP_AD_GUID, securityGroupsRow.IsWSEC_GRP_AD_GROUPNull() ? string.Empty : securityGroupsRow.WSEC_GRP_AD_GROUP);
				if (securityGroupsRow.WSEC_GRP_AD_GUID == Guid.Empty)
				{
					securityGroupsRow.WSEC_GRP_AD_GROUP = string.Empty;
				}
				status = ADSyncStatus.GroupNotFound;
				return status;
			}
			AdSyncGroupSynchronizingEventArgs e = new AdSyncGroupSynchronizingEventArgs(pwaGroupGuid, wSEC_GRP_NAME, activeDirectoryGroup.Guid, activeDirectoryGroup.DisplayName);
			_sem.Admin.FireAdSyncGroupSynchronizing(_context, e);
			flag = _context.Error.LastError == PSErrorID.GeneralActionCanceledByEventHandler || e.Cancel;
			if (flag)
			{
				_context.Error.SendEventTag(947480944u, ULSCat.msoulscat_PS_ADSync, PSUlsEventID.AdSyncSyncGroupCancelledByEvent, wSEC_GRP_NAME, activeDirectoryGroup.DisplayName, activeDirectoryGroup.Guid);
				if (mContext != null)
				{
					mContext.ReturnValue = QueueProcReturnType.CancelGroup;
					mContext.AdminAction = QueueConstants.AdminAction.CanceledByEventHandler;
				}
				status = ADSyncStatus.Succeeded;
				return status;
			}
			Guid[] resUids = (from dr in securityGroupsDataSet.GroupMembers.Rows.OfType<SecurityGroupsDataSet.GroupMembersRow>()
				select dr.RES_UID).ToArray();
			Dictionary<Guid, ActiveDirectoryUser> groupMembers = _adUtility.GetGroupMembers(new Guid[1] { securityGroupsRow.WSEC_GRP_AD_GUID });
			if (groupMembers.Count == 0)
			{
				_context.Error.SendEventTag(947480945u, ULSCat.msoulscat_PS_ADSync, PSUlsEventID.AdSyncAdTopLevelGroupHasNoMembers, activeDirectoryGroup.DisplayName, activeDirectoryGroup.Guid);
			}
			Dictionary<Guid, string> dictionary = SyncAdGroup(SyncTypeEnum.ActiveDirectorySecurityGroupSync, groupMembers, resUids, grpSettings.AutoReactivateInactiveUsers, out status);
			SyncProjectServerSecurityGroupMembersTableWithAD(pwaGroupGuid, wSEC_GRP_NAME, securityGroupsDataSet.GroupMembers, dictionary.Keys);
			AdSyncGroupSynchronizedEventArgs e2 = new AdSyncGroupSynchronizedEventArgs(pwaGroupGuid, wSEC_GRP_NAME, activeDirectoryGroup.Guid, activeDirectoryGroup.DisplayName, dictionary);
			_sem.Admin.FireAdSyncGroupSynchronized(_context, e2);
			return status;
		}
		finally
		{
			if (!flag)
			{
				securityGroupsRow.WSEC_GRP_AD_GROUP = ((activeDirectoryGroup != null) ? activeDirectoryGroup.DisplayName : ((securityGroupsRow.WSEC_GRP_AD_GUID == Guid.Empty) ? string.Empty : securityGroupsRow.WSEC_GRP_AD_GROUP));
				securityGroupsRow.WSEC_GRP_AD_LOG = (short)status;
				securityGroupsRow.WSEC_GRP_AD_LASTSYNC = DateTime.UtcNow;
				_security.SetGroupsInternal(securityGroupsDataSet, validate: false);
			}
			_context.Error.SendTraceTag(947480952u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Verbose, "Synchronization of an Active Directory Group with Project Server has ended. PWA Group GUID: {0}. Status: {1}", pwaGroupGuid, status);
		}
	}

	private void SyncProjectServerSecurityGroupMembersTableWithAD(Guid pwaGroupGuid, string pwaGroupName, SecurityGroupsDataSet.GroupMembersDataTable groupMembersTable, IEnumerable<Guid> newGroupMemberResUids)
	{
		_context.Error.SendTraceTag(1590492u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Verbose, "Updating the group membership of Project Server security group {0} ({1}).", pwaGroupGuid, PIIUtility.FormatForPIIScrub(pwaGroupName));
		Guid[] array = (from dr in groupMembersTable.Rows.OfType<SecurityGroupsDataSet.GroupMembersRow>()
			select dr.RES_UID).ToArray();
		Guid[] array2 = newGroupMemberResUids.Except(array).ToArray();
		Guid[] array3 = array2;
		foreach (Guid guid in array3)
		{
			_context.Error.SendTraceTag(947480949u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Verbose, "Adding resource '{0}' to group '{1}'.", guid, pwaGroupGuid);
			groupMembersTable.AddGroupMembersRow(pwaGroupGuid, guid);
		}
		Guid[] array4 = array.Except(newGroupMemberResUids).ToArray();
		Guid[] array5 = array4;
		foreach (Guid guid2 in array5)
		{
			if (guid2 == _context.ResId)
			{
				if (!KillSwitch.RemoveUserNameLoggingKillSwitch_IsActivated)
				{
					_context.Error.SendTraceTag(947480946u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Verbose, "The user '{0}' could not be removed from group '{1}' during Project Server Active Directory Synchronization because the user is currently being used to perform the synchronization process.", _context.ResId, PIIUtility.FormatForPIIScrub(pwaGroupName));
				}
				else
				{
					_context.Error.SendTraceTag(35997025u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Verbose, "The user '{0}' with name '{1}' could not be removed from group '{2}' during Project Server Active Directory Synchronization because the user is currently being used to perform the synchronization process.", _context.ResId, _context.UserName, PIIUtility.FormatForPIIScrub(pwaGroupName));
				}
			}
			_context.Error.SendTraceTag(947480947u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Verbose, "Removing resource '{0}' from group '{1}'.", guid2, pwaGroupGuid);
			SecurityGroupsDataSet.GroupMembersRow groupMembersRow = groupMembersTable.FindByRES_UIDWSEC_GRP_UID(guid2, pwaGroupGuid);
			groupMembersRow.Delete();
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Verbose))
		{
			Guid[] array6 = array.Intersect(newGroupMemberResUids).ToArray();
			Guid[] array7 = array6;
			foreach (Guid guid3 in array7)
			{
				_context.Error.SendTraceTag(947480950u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Verbose, "Resource '{0}' already exists in group '{1}', so no change.", guid3, pwaGroupGuid);
			}
		}
	}

	private void DeactivateResources(IEnumerable<Guid> resUidsToDeactivate)
	{
		Resource resource = new Resource(_context);
		foreach (IEnumerable<Guid> item in resUidsToDeactivate.Partition(10))
		{
			List<Guid> list = item.ToList();
			do
			{
				_context.Error.ClearAllErrors();
				resource.DeactivateResources(list.ToArray(), validateOnly: false);
				if (_context.Error.HasArrayErrors)
				{
					List<PSErrorInfo[]> errorInfoList;
					object[] errorArray = _context.Error.GetErrorArray("resourceGuids", out errorInfoList);
					int num = 0;
					object[] array = errorArray;
					for (int i = 0; i < array.Length; i++)
					{
						Guid guid = (Guid)array[i];
						_context.Error.SendTraceTag(6354523u, ULSCat.msoulscat_PS_ADSync, ULSTraceLevel.Medium, "AD ERP Sync: Resource {0} could not be deactivated; error {1}", guid, errorInfoList[num++][0].ErrId);
						list.Remove(guid);
					}
				}
			}
			while (_context.Error.HasArrayErrors && list.Any());
		}
	}
}
