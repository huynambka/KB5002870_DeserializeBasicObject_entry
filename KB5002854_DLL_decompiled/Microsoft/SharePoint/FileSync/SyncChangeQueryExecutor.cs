using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync;

internal class SyncChangeQueryExecutor : QueryExecutorBase
{
	private enum GetScopesCols
	{
		Type,
		DocLibRowId,
		DocId,
		ParentId,
		ProgId,
		TimeLastModified
	}

	private class ExtendedProperties
	{
		internal string LeafName;

		internal long Size;

		internal byte[] Hash;
	}

	private enum GetExtendedPropertiesColumns
	{
		DocId,
		LeafName,
		Size,
		Hash
	}

	private static Guid s_DisableOfficeMain3393160Fix = new Guid("4296E3F7-D540-4C81-823C-6081B9273130");

	private static bool DisableOfficeMain3393160Fix => SPKillSwitch.IsActivated(s_DisableOfficeMain3393160Fix, "10/30/2017", "DisableOfficeMain3393160Fix");

	private static void AddTombstones(SPSite site, SPChangeItem changeItem, List<SyncRecordBase> allRecords, bool isTombstoneEnumeration)
	{
		int count = allRecords.Count;
		if (!isTombstoneEnumeration || SPFileSystemObjectType.Folder != changeItem.DocsType)
		{
			allRecords.Add(SyncRecord.CreateTombstone(changeItem));
		}
		if (SPFileSystemObjectType.Folder == changeItem.DocsType)
		{
			try
			{
				List<SPChangeItem.SPChangeChildInfo> deletedChildren = changeItem.GetDeletedChildren(site, isTombstoneEnumeration);
				foreach (SPChangeItem.SPChangeChildInfo item in deletedChildren)
				{
					allRecords.Add(SyncRecord.CreateTombstone(item, isTombstoneEnumeration));
				}
			}
			catch (Exception innerException)
			{
				ULS.SendTraceTag(6054358u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncChangeQueryExecutor.GetTombstones: fetch child tombstones failed for folder deletion. ListId={0}, UniqueId={1}", changeItem.ListId, changeItem.UniqueId);
				throw new SyncUnableToProcessQueryResultsException(3021, "Could not fetch child tombstones for folder deletion", innerException);
			}
		}
		ULS.SendTraceTag(4244609u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncChangeQueryExecutor GetTombstones ListId={0}; UniqueId={1}; Total Tombstones Returned={2}", changeItem.ListId, changeItem.UniqueId, allRecords.Count - count);
	}

	public override SyncQueryResults ExecuteQuery(SPList list, ISyncQuery query, SyncRequestContext syncRequestContext)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPSyncChanges", TaggingUtilities.ReserveTag(20009689u), TaggingUtilities.ReserveTag(20009690u), TaggingUtilities.ReserveTag(20009691u));
		try
		{
			SyncQueryResults result = ExecuteQueryInternal(list, query, syncRequestContext);
			sPReliabilityMonitor.Success();
			return result;
		}
		catch (SyncUnableToProcessQueryResultsException ex)
		{
			uint resyncReasonTag = SyncUtils.GetResyncReasonTag(ex.SecurityResyncReason);
			sPReliabilityMonitor.ExpectedFailure(resyncReasonTag, ex);
			ULS.SendTraceTag(resyncReasonTag, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Resync due to {0}", ex.SecurityResyncReason);
			throw;
		}
		catch (Exception ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex2);
			throw;
		}
	}

	private SyncQueryResults ExecuteQueryInternal(SPList list, ISyncQuery query, SyncRequestContext syncRequestContext)
	{
		SyncQueryResults syncQueryResults = new SyncQueryResults();
		SyncKnowledge syncKnowledge = new SyncKnowledge();
		if (syncRequestContext != null)
		{
			string value = string.Empty;
			if (syncRequestContext.Headers.TryGetValue(HeaderType.XWNSDiagnostics, out value))
			{
				ULS.SendTraceTag(20009692u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "X-WNSDiagnostics [{0}]", value);
			}
			syncQueryResults.SyncRestrictions = syncRequestContext.SyncRestrictions.ReadOnlyFeatures;
			if (!query.SyncKnowledge.Flags.HasFlag(SyncKnowledgeFlags.RequiredColumnIsSet))
			{
				SyncRestrictions syncRestrictions = SyncRestrictions.GetSyncRestrictions(list, syncRequestContext.ClientInfo, SyncRestrictedFeatureCheckType.NonRealTime, includeException: true);
				if (syncRestrictions.Exception != null)
				{
					throw syncRestrictions.Exception;
				}
				syncQueryResults.SyncRestrictions |= syncRestrictions.ReadOnlyFeatures;
				if (syncQueryResults.SyncRestrictions.HasFlag(SyncRestrictedFeatures.RequiredColumn))
				{
					syncKnowledge.Flags |= SyncKnowledgeFlags.HasRequiredColumn;
				}
				syncKnowledge.Flags |= SyncKnowledgeFlags.RequiredColumnIsSet;
			}
			else
			{
				if (query.SyncKnowledge.Flags.HasFlag(SyncKnowledgeFlags.HasRequiredColumn))
				{
					syncQueryResults.SyncRestrictions |= SyncRestrictedFeatures.RequiredColumn;
					syncKnowledge.Flags |= SyncKnowledgeFlags.HasRequiredColumn;
				}
				syncKnowledge.Flags |= SyncKnowledgeFlags.RequiredColumnIsSet;
			}
			if (query.SyncKnowledge.Flags.HasFlag(SyncKnowledgeFlags.HasListSchemaChange))
			{
				syncKnowledge.Flags |= SyncKnowledgeFlags.HasListSchemaChange;
			}
			syncRequestContext.SyncRestrictions.ReadOnlyFeatures = syncQueryResults.SyncRestrictions;
			syncQueryResults.EmitPermissions = syncRequestContext.EmitPermissions;
			syncQueryResults.EmitIrm = syncRequestContext.EmitIrm;
			if (syncRequestContext.IrmSettings != null)
			{
				syncQueryResults.IrmState = new IrmState(list, syncRequestContext.IrmSettings);
			}
			if (syncRequestContext.EmitPermissions)
			{
				if (query.SyncKnowledge.Flags.HasFlag(SyncKnowledgeFlags.SiteReadOnlyMode) != list.ParentWeb.Site.ReadOnlyMode)
				{
					ULS.SendTraceTag(23438400u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SiteReadOnlyMode has changed Client={0} Server={1}", query.SyncKnowledge.Flags.HasFlag(SyncKnowledgeFlags.SiteReadOnlyMode), list.ParentWeb.Site.ReadOnlyMode);
					SyncUtils.ThrowResyncExceptionOrLog(SecurityResyncReason.SiteReadOnlyMode, "SiteReadOnlyMode has changed");
				}
				syncKnowledge.Flags = syncKnowledge.Flags.SetFlag(SyncKnowledgeFlags.SiteReadOnlyMode, list.ParentWeb.Site.ReadOnlyMode);
				syncKnowledge.ExternalSecurityStateToken = syncRequestContext.CurrentExternalSecurityStateToken;
				if (query.SyncKnowledge.ExternalSecurityStateToken != syncKnowledge.ExternalSecurityStateToken)
				{
					ULS.SendTraceTag(19673552u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "ExternalSecurityStateToken does not match Client={0} Server={1}", query.SyncKnowledge.ExternalSecurityStateToken, syncKnowledge.ExternalSecurityStateToken);
					SyncUtils.ThrowResyncExceptionOrLog(SecurityResyncReason.SecurityStateTokenMismatch, "External security state token does not match");
				}
			}
		}
		SPSite site = list.ParentWeb.Site;
		SPChangeQuery sPChangeQuery = null;
		if (syncRequestContext != null && query.SyncKnowledge.Flags.HasFlag(SyncKnowledgeFlags.TombstoneEnumeration))
		{
			if (syncRequestContext.EmitPermissions)
			{
				throw new InvalidOperationException("Tombstone enumeration is incompatible with permissions mode.");
			}
			if (!syncRequestContext.Web.CurrentUser.IsSiteAdmin)
			{
				throw new UnauthorizedAccessException("Non-admin user attempted deleted item enumeration.");
			}
			SPChangeQuery sPChangeQuery2 = new SPChangeQuery(AllChangeObjectTypes: false, AllChangeTypes: false);
			sPChangeQuery2.Item = true;
			sPChangeQuery2.Delete = true;
			sPChangeQuery = sPChangeQuery2;
			syncKnowledge.Flags |= SyncKnowledgeFlags.TombstoneEnumeration;
		}
		else
		{
			SPChangeQuery sPChangeQuery3 = new SPChangeQuery(AllChangeObjectTypes: false, AllChangeTypes: false);
			sPChangeQuery3.Item = true;
			sPChangeQuery3.List = true;
			sPChangeQuery3.Delete = true;
			sPChangeQuery3.Add = true;
			sPChangeQuery3.Update = true;
			sPChangeQuery3.Rename = true;
			sPChangeQuery3.Move = true;
			sPChangeQuery3.Restore = true;
			sPChangeQuery3.File = true;
			sPChangeQuery3.Folder = true;
			sPChangeQuery3.SystemUpdate = true;
			sPChangeQuery3.Dirty = true;
			sPChangeQuery3.TrackChangeTokenFromFuture = true;
			sPChangeQuery = sPChangeQuery3;
			if (!DisableOfficeMain3393160Fix && list.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary)
			{
				sPChangeQuery.RoleAssignmentAdd = true;
				sPChangeQuery.RoleAssignmentDelete = true;
			}
		}
		IPagingKnowledge pageKnowledge = query.PageKnowledge;
		pageKnowledge.AddPageKnowledgeToQuery(sPChangeQuery);
		bool supportsSyncOptimizedGetChanges = site.ContentDatabase.SupportsSyncOptimizedGetChanges;
		SPChangeCollection changes;
		try
		{
			if (syncRequestContext != null && syncRequestContext.EmitPermissions && !syncRequestContext.Web.CurrentUser.IsSiteAdmin && supportsSyncOptimizedGetChanges)
			{
				sPChangeQuery.OptimizedSyncQueryList = list;
				sPChangeQuery.IncludeSecurityChangesForRegularUser = true;
				sPChangeQuery.RoleAssignmentAdd = true;
				sPChangeQuery.RoleAssignmentDelete = true;
				sPChangeQuery.ChangeTokenStart = SPChangeToken.GetSiteTokenFromListToken(site, sPChangeQuery.ChangeTokenStart);
				if (sPChangeQuery.ChangeTokenEnd != null)
				{
					sPChangeQuery.ChangeTokenEnd = SPChangeToken.GetSiteTokenFromListToken(site, sPChangeQuery.ChangeTokenEnd);
				}
				changes = site.GetChanges(sPChangeQuery);
			}
			else
			{
				changes = list.GetChanges(sPChangeQuery);
			}
		}
		catch (SPInvalidChangeTokenException ex)
		{
			if (ex.ErrorCode == -2130575134)
			{
				throw new SyncUnableToProcessQueryResultsException(3037, ex);
			}
			throw new SyncUnableToProcessQueryResultsException(3022, ex);
		}
		catch (SPException ex2)
		{
			if (ex2.ErrorCode == -2130575173)
			{
				string text = string.Empty;
				if (pageKnowledge.ChangeToken != null)
				{
					text = pageKnowledge.ChangeToken.ToString();
				}
				ULS.SendTraceTag(5608780u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "TP_E_CHANGE_TOKEN_INCORRECT_SCOPE returned from GetChanges. SyncToken={0}", text);
				throw new SyncUnableToProcessQueryResultsException(3022, ex2);
			}
			if (ex2.ErrorCode == -2130575172)
			{
				throw new SyncUnableToProcessQueryResultsException(3022, ex2);
			}
			if (ex2.ErrorCode == -2130575134)
			{
				throw new SyncUnableToProcessQueryResultsException(3037, ex2);
			}
			throw;
		}
		SPChangeToken lastChangeToken = null;
		int changeCount = 0;
		SyncRecord syncRecord = new SyncRecord(list, initTotalSize: false);
		syncRecord.AttachToResult(syncQueryResults);
		syncQueryResults.RootRecord = syncRecord;
		ULS.SendTraceTag(4244610u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncChangeQueryExecutor Found {0} changes", changes.Count);
		int securityChangeCount = 0;
		if (changes.Count > 0 || (syncRequestContext != null && syncRequestContext.EmitPermissions))
		{
			ProcessChanges(sPChangeQuery, changes, syncQueryResults, list, query, pageKnowledge.MaxItemCount, out changeCount, out lastChangeToken, syncRequestContext, ref securityChangeCount, supportsSyncOptimizedGetChanges, syncKnowledge);
			if (lastChangeToken == null && changes.Count >= sPChangeQuery.FetchLimit)
			{
				lastChangeToken = changes.LastChangeToken;
			}
			syncQueryResults.SyncStatus = SyncStatus.Incremental;
		}
		if (changes.Count == 0 && securityChangeCount == 0)
		{
			lastChangeToken = null;
			if (pageKnowledge.IsFirstPage)
			{
				if (syncKnowledge.Flags.HasFlag(SyncKnowledgeFlags.HasListSchemaChange))
				{
					syncKnowledge.Flags &= ~SyncKnowledgeFlags.HasListSchemaChange;
					syncKnowledge.Flags |= SyncKnowledgeFlags.ParsableFileEnumeration;
					syncQueryResults.SyncStatus = SyncStatus.Incremental;
				}
				else
				{
					syncQueryResults.SyncStatus = SyncStatus.NoChanges;
				}
			}
			else
			{
				syncQueryResults.SyncStatus = SyncStatus.Incremental;
			}
			changeCount = 0;
		}
		pageKnowledge.ExtractPageKnowledgeFromResults(lastChangeToken, changeCount, changes.ActualChangeTokenEnd);
		syncQueryResults.SyncToken = new SyncToken(query.PageKnowledge, syncKnowledge);
		return syncQueryResults;
	}

	private void ProcessChanges(SPChangeQuery changeQuery, SPChangeCollection changes, SyncQueryResults result, SPList list, ISyncQuery syncQuery, int maxItemCount, out int changeCount, out SPChangeToken lastChangeToken, SyncRequestContext syncRequestContext, ref int securityChangeCount, bool useOptimizedGetChanges, SyncKnowledge newSyncKnowledge)
	{
		Dictionary<int, SyncRecord> tombstonesByCounterId = new Dictionary<int, SyncRecord>();
		ISet<int> set = new HashSet<int>();
		ISet<int> set2 = new HashSet<int>();
		SeperateAndProcessDeleteChanges(result, syncRequestContext, changes, list, maxItemCount, useOptimizedGetChanges, set, set2, newSyncKnowledge, out changeCount, out lastChangeToken, out var changesByCounterId, out var itemIds, out var allRecords);
		if (!useOptimizedGetChanges && syncRequestContext != null && syncRequestContext.EmitPermissions && !syncRequestContext.Web.CurrentUser.IsSiteAdmin)
		{
			ProcessSecurityChanges(syncRequestContext, list, changeQuery.ChangeTokenStart, lastChangeToken ?? changes.LastChangeToken, itemIds, changesByCounterId, set, set2, ref securityChangeCount);
		}
		if (set.Count > 0)
		{
			CheckGroupRoleAssignments(list, set, itemIds, tombstonesByCounterId);
		}
		if (set2.Count > 0)
		{
			CheckRoles(list, set2, itemIds, tombstonesByCounterId);
		}
		GetListItems(list, syncQuery.View, itemIds, allRecords, changesByCounterId, syncRequestContext);
		HandleMissingListItems(itemIds, changesByCounterId, tombstonesByCounterId, allRecords, syncRequestContext);
		result.EmitFlatRecords = newSyncKnowledge.Flags.HasFlag(SyncKnowledgeFlags.TombstoneEnumeration) || (changes.Count < changeQuery.FetchLimit && syncRequestContext != null && syncRequestContext.EmitFlatRecords);
		if (result.EmitFlatRecords)
		{
			ULS.SendTraceTag(24381507u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Will emit flat records.");
		}
		else if (syncRequestContext != null && syncRequestContext.EmitFlatRecords)
		{
			ULS.SendTraceTag(24381508u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Not emitting flat records due to more than one page of changes.");
		}
		if (!result.EmitFlatRecords)
		{
			IEnumerable<SyncRecordBase> missingParentRecords = GetMissingParentRecords(list, result.RootRecord, allRecords, syncQuery.View, result.EmitPermissions, syncRequestContext);
			allRecords.AddRange(missingParentRecords);
		}
		foreach (SyncRecordBase item in allRecords)
		{
			if (item is SyncRecord syncRecord)
			{
				if (syncRecord[SyncRecordField.CobaltInformation] != null)
				{
					ULS.SendTraceTag(4585167u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "SyncChangeQueryExecutor Record (resourceId={0}) is for a Bits stub file, suppressing from results", syncRecord.ResourceID);
				}
				else
				{
					syncRecord.AttachToResult(result);
				}
			}
		}
	}

	private void ProcessSecurityChanges(SyncRequestContext requestContext, SPList list, SPChangeToken changeTokenStart, SPChangeToken changeTokenEnd, HashSet<int> itemIds, Dictionary<int, SPChangeItem> changesByCounterId, ISet<int> groupIdsToCheck, ISet<int> roleIdsToCheck, ref int securityChangeCount)
	{
		SPSite site = list.ParentWeb.Site;
		SPChangeQuery sPChangeQuery = new SPChangeQuery(AllChangeObjectTypes: false, AllChangeTypes: false);
		sPChangeQuery.GroupMembershipAdd = true;
		sPChangeQuery.GroupMembershipDelete = true;
		sPChangeQuery.RoleAssignmentAdd = true;
		sPChangeQuery.RoleAssignmentDelete = true;
		sPChangeQuery.RoleDefinitionAdd = true;
		sPChangeQuery.RoleDefinitionDelete = true;
		sPChangeQuery.RoleDefinitionUpdate = true;
		sPChangeQuery.ScopeAdd = true;
		sPChangeQuery.ScopeDelete = true;
		sPChangeQuery.Delete = true;
		sPChangeQuery.Item = true;
		sPChangeQuery.List = true;
		sPChangeQuery.Web = true;
		sPChangeQuery.User = true;
		sPChangeQuery.Group = true;
		sPChangeQuery.SecurityPolicy = true;
		sPChangeQuery.IncludeInternalSecurityPolicyChanges = true;
		sPChangeQuery.IncludeSecurityChangesForRegularUser = true;
		SPChangeQuery sPChangeQuery2 = sPChangeQuery;
		sPChangeQuery2.ChangeTokenStart = SPChangeToken.GetSiteTokenFromListToken(site, changeTokenStart);
		if (changeTokenEnd != null)
		{
			sPChangeQuery2.ChangeTokenEnd = SPChangeToken.GetSiteTokenFromListToken(site, changeTokenEnd);
		}
		SPChangeCollection changes = list.ParentWeb.Site.GetChanges(sPChangeQuery2);
		if (changes.Count <= 0)
		{
			return;
		}
		securityChangeCount = changes.Count;
		foreach (SPChange item in changes)
		{
			ProcessSecurityChange(requestContext, list, item, itemIds, changesByCounterId, groupIdsToCheck, roleIdsToCheck, useOptimizedGetChanges: false);
		}
	}

	private void ProcessSecurityChange(SyncRequestContext requestContext, SPList list, SPChange change, HashSet<int> itemIds, Dictionary<int, SPChangeItem> changesByCounterId, ISet<int> groupIdsToCheck, ISet<int> roleIdsToCheck, bool useOptimizedGetChanges)
	{
		SPSite site = list.ParentWeb.Site;
		SPChangeItem sPChangeItem = null;
		SPChangeList sPChangeList = null;
		SPChangeWeb sPChangeWeb = null;
		SPChangeGroup sPChangeGroup = null;
		SPChangeUser sPChangeUser = null;
		SPChangeSecurityPolicy sPChangeSecurityPolicy = null;
		try
		{
			if (change is SPChangeItem sPChangeItem2)
			{
				if (!(sPChangeItem2.ListId != list.ID) && sPChangeItem2.ChangeType != SPChangeType.Delete)
				{
					ProcessRoleAssignmentChange(requestContext, change, itemIds, changesByCounterId);
				}
			}
			else if (change is SPChangeList sPChangeList2)
			{
				if (!(sPChangeList2.Id != list.ID) && change.ChangeType != SPChangeType.Delete)
				{
					ProcessRoleAssignmentChange(requestContext, change, itemIds, changesByCounterId);
				}
			}
			else if (change is SPChangeWeb sPChangeWeb2)
			{
				if (change.ChangeType == SPChangeType.Delete)
				{
					return;
				}
				if (sPChangeWeb2.ChangeType == SPChangeType.AssignmentAdd || sPChangeWeb2.ChangeType == SPChangeType.AssignmentDelete)
				{
					if (!list.HasUniqueRoleAssignments && !(sPChangeWeb2.Id != ((SPWeb)list.FirstUniqueAncestorSecurableObject).ID))
					{
						ProcessRoleAssignmentChange(requestContext, change, itemIds, changesByCounterId);
					}
				}
				else if ((sPChangeWeb2.ChangeType == SPChangeType.RoleAdd || sPChangeWeb2.ChangeType == SPChangeType.RoleDelete || sPChangeWeb2.ChangeType == SPChangeType.RoleUpdate) && (useOptimizedGetChanges || !(sPChangeWeb2.Id != list.ParentWeb.FirstUniqueRoleDefinitionWeb.ID)))
				{
					ProcessRoleChange(sPChangeWeb2, site, roleIdsToCheck);
				}
			}
			else if (change is SPChangeGroup groupChange)
			{
				ProcessGroupChange(requestContext, site, groupChange, groupIdsToCheck);
			}
			else if (change is SPChangeUser userChange)
			{
				ProcessUserChange(requestContext, userChange);
			}
			else if (change is SPChangeSecurityPolicy secPolChange)
			{
				ProcessSecurityPolicyChange(list, secPolChange);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19673553u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "Exception occured while processing security change with id {0}: {1}", change.ChangeNumber, ex);
			throw;
		}
	}

	private void ProcessRoleAssignmentChange(SyncRequestContext requestContext, SPChange change, HashSet<int> itemIds, Dictionary<int, SPChangeItem> changesByCounterId)
	{
		if (change.ChangeType != SPChangeType.AssignmentAdd && change.ChangeType != SPChangeType.AssignmentDelete)
		{
			return;
		}
		SPRoleChangeInfo roleChangeInfo = SPRoleChangeInfo.GetRoleChangeInfo(change);
		if ((roleChangeInfo.RoleChangeType != SPChangeCollection.SPRoleChangeType.Normal || !requestContext.GroupIdsForCurrentUser.Contains(roleChangeInfo.PrincipalId.Value)) && (roleChangeInfo.RoleChangeType == SPChangeCollection.SPRoleChangeType.Normal || roleChangeInfo.RoleChangeType.HasFlag(SPChangeCollection.SPRoleChangeType.CopyAssignment)))
		{
			return;
		}
		if (change is SPChangeItem { DocsType: SPFileSystemObjectType.File } sPChangeItem)
		{
			if (itemIds.Add(sPChangeItem.Id))
			{
				changesByCounterId[sPChangeItem.Id] = sPChangeItem;
			}
		}
		else
		{
			SyncUtils.ThrowResyncExceptionOrLog(SecurityResyncReason.RoleAssignment, "Role assignment change at Web/Folder or Invalid DocsType");
		}
	}

	private void ProcessRoleChange(SPChangeWeb change, SPSite site, ISet<int> roleIdsToCheck)
	{
		if (change.ChangeType == SPChangeType.RoleDelete)
		{
			SyncUtils.ThrowResyncExceptionOrLog(SecurityResyncReason.RoleDelete, "Role definition delete");
		}
		SPRoleChangeInfo roleChangeInfo = SPRoleChangeInfo.GetRoleChangeInfo(change);
		if (change.ChangeType == SPChangeType.RoleAdd && roleChangeInfo.RoleChangeType != SPChangeCollection.SPRoleChangeType.Normal && !roleChangeInfo.RoleChangeType.HasFlag(SPChangeCollection.SPRoleChangeType.CopyAssignment))
		{
			SyncUtils.ThrowResyncExceptionOrLog(SecurityResyncReason.RoleAdd, "New unique role definition");
		}
		if (change.ChangeType == SPChangeType.RoleUpdate)
		{
			if (site.ContentDatabase.SupportsSyncPermissionRoleChanges)
			{
				roleIdsToCheck.Add(roleChangeInfo.RoleId.Value);
			}
			else
			{
				SyncUtils.ThrowResyncExceptionOrLog(SecurityResyncReason.RoleUpdate, "Role update.");
			}
		}
	}

	private void ProcessGroupChange(SyncRequestContext requestContext, SPSite site, SPChangeGroup groupChange, ISet<int> groupIdsToCheck)
	{
		if (groupChange.ChangeType == SPChangeType.MemberAdd || groupChange.ChangeType == SPChangeType.MemberDelete)
		{
			if (!requestContext.GroupIdsForCurrentUser.Contains(groupChange.UserId))
			{
				return;
			}
			if (groupIdsToCheck.Count + 1 >= 50 || !site.ContentDatabase.SupportsSyncPermissionChanges)
			{
				SyncUtils.ThrowResyncExceptionOrLog(SecurityResyncReason.GroupLimitHit, "MaxGroupsToCheck exceeded, kill switch is active or DB is not upgraded, yet.");
			}
			groupIdsToCheck.Add(groupChange.Id);
		}
		if (groupChange.ChangeType == SPChangeType.Delete && groupChange.RequiresSiteLevelSecurityUpdate)
		{
			SyncUtils.ThrowResyncExceptionOrLog(SecurityResyncReason.GroupDelete, "Group delete");
		}
	}

	private void ProcessUserChange(SyncRequestContext requestContext, SPChangeUser userChange)
	{
		if (userChange.ChangeType == SPChangeType.Delete && requestContext.GroupIdsForCurrentUser.Contains(userChange.Id) && userChange.RequiresSiteLevelSecurityUpdate)
		{
			SyncUtils.ThrowResyncExceptionOrLog(SecurityResyncReason.UserDelete, "User delete");
		}
	}

	private void ProcessSecurityPolicyChange(SPList list, SPChangeSecurityPolicy secPolChange)
	{
		if (!secPolChange.ListId.HasValue || !(secPolChange.ListId != list.ID))
		{
			SyncUtils.ThrowResyncExceptionOrLog(SecurityResyncReason.SecurityPolicy, "Security policy change");
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345" })]
	private void CheckGroupRoleAssignments(SPList list, ISet<int> groupIdsToCheck, HashSet<int> itemIds, Dictionary<int, SyncRecord> tombstonesByCounterId)
	{
		SPSite site = list.ParentWeb.Site;
		SPStoredProceduresContent.tvpArrayOfInts GroupIds;
		using SqlCommand command = (SqlCommand)SPStoredProceduresContent.proc_SecGetScopesForGroups(site.ID, list.SecurableObjectImpl.ScopeId, list.RootFolder.Url, 50, out GroupIds);
		if (GroupIds != null)
		{
			foreach (int item in groupIdsToCheck)
			{
				GroupIds.Add(item);
			}
		}
		using SqlDataReader dr = site.SqlSession.ExecuteReader(command);
		ProcessScopeQueryResults(dr, itemIds, tombstonesByCounterId, SecurityResyncReason.GroupMemberAddDelete, "Group has role assignment at folder/web");
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345" })]
	private void CheckRoles(SPList list, ISet<int> roleIdsToCheck, HashSet<int> itemIds, Dictionary<int, SyncRecord> tombstonesByCounterId)
	{
		SPSite site = list.ParentWeb.Site;
		SPStoredProceduresContent.tvpArrayOfInts RoleIds;
		using SqlCommand command = (SqlCommand)SPStoredProceduresContent.proc_SecGetScopesForRoles(site.ID, list.SecurableObjectImpl.ScopeId, list.RootFolder.Url, 50, out RoleIds);
		if (RoleIds != null)
		{
			foreach (int item in roleIdsToCheck)
			{
				RoleIds.Add(item);
			}
		}
		using SqlDataReader dr = site.SqlSession.ExecuteReader(command);
		ProcessScopeQueryResults(dr, itemIds, tombstonesByCounterId, SecurityResyncReason.RoleUpdate, "Role is used at folder/web");
	}

	private void ProcessScopeQueryResults(SqlDataReader dr, HashSet<int> itemIds, Dictionary<int, SyncRecord> tombstonesByCounterId, SecurityResyncReason resyncReason, string resyncMessage)
	{
		int num = 0;
		while (dr.Read())
		{
			if (dr.GetByte(0) == 0)
			{
				int @int = dr.GetInt32(1);
				if (itemIds.Add(@int))
				{
					Guid guid = dr.GetGuid(2);
					Guid guid2 = dr.GetGuid(3);
					string strProgId = (dr.IsDBNull(4) ? string.Empty : dr.GetString(4));
					DateTime dateTime = dr.GetDateTime(5);
					tombstonesByCounterId[@int] = SyncRecord.CreateTombstone(SyncItemType.Document, SyncUtils.ResourceIdFromUniqueId(guid), SyncUtils.ResourceIdFromUniqueId(guid2), strProgId, Guid.Empty, dateTime, shouldSetExtendedProperties: false, null, 0L, null);
				}
			}
			else
			{
				SyncUtils.ThrowResyncExceptionOrLog(resyncReason, resyncMessage);
			}
			num++;
		}
		if (num >= 50)
		{
			SyncUtils.ThrowResyncExceptionOrLog(SecurityResyncReason.ScopeLimitHit, resyncMessage + " (limit)");
		}
	}

	private static void HandleMissingListItems(HashSet<int> itemIds, Dictionary<int, SPChangeItem> changesByCounterId, Dictionary<int, SyncRecord> tombstonesByCounterId, List<SyncRecordBase> allRecords, SyncRequestContext syncRequestContext)
	{
		foreach (int itemId in itemIds)
		{
			SyncRecord value = null;
			if (changesByCounterId.TryGetValue(itemId, out var value2))
			{
				bool flag = true;
				if (syncRequestContext != null && syncRequestContext.EmitPermissions && value2.DocsType == SPFileSystemObjectType.Folder)
				{
					flag = false;
					ULS.SendTraceTag(19923619u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Query for folder item id={0} did not return a result, skipping tombstone creation.", itemId);
				}
				if (flag)
				{
					ULS.SendTraceTag(4272352u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "Query for item id={0} did not return a result, creating ACL-implied tombstone.", itemId);
					SyncRecord item = SyncRecord.CreateTombstone(value2);
					allRecords.Add(item);
				}
			}
			else if (tombstonesByCounterId != null && tombstonesByCounterId.TryGetValue(itemId, out value))
			{
				allRecords.Add(value);
			}
			else
			{
				ULS.SendTraceTag(4585166u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "SyncChangeQueryExecutor Query for item id={0} did not return a result, and no change triggered the fetch. Dropping record from results (may result in orphan tombstones on the RootFolder)", itemId);
			}
		}
	}

	private static void GetListItems(SPList list, ISyncView queryView, HashSet<int> itemIds, List<SyncRecordBase> allRecords, Dictionary<int, SPChangeItem> changesByCounterId, SyncRequestContext syncRequestContext)
	{
		if (itemIds.Count <= 0)
		{
			return;
		}
		ULS.SendTraceTag(4244611u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncChangeQueryExecutor Fetching {0} records from list by ID", itemIds.Count);
		IChunkableQuery query = SyncQueryHelper.BuildBulkGetByIDQuery(itemIds);
		IEnumerable<SyncRecordBase> enumerable = SyncQueryHelper.ExecuteChunkedQuery(list, query, queryView, syncRequestContext);
		bool flag = syncRequestContext?.IsMacBetaClient ?? false;
		int count = allRecords.Count;
		foreach (SyncRecord item in enumerable.Cast<SyncRecord>())
		{
			if (flag)
			{
				if (item.GenerateLastCommittedRecordIfNecessary(out var lastRecord))
				{
					allRecords.Add(lastRecord);
				}
			}
			else
			{
				item.ClearOriginatorIdIfNecessary();
			}
			allRecords.Add(item);
		}
		ULS.SendTraceTag(4244612u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncChangeQueryExecutor Query returned {0} records from list by UniqueID", allRecords.Count - count);
		int num = 0;
		int num2 = (int)(2 * list.ParentWeb.Site.WebApplication.MaxItemsPerThrottledOperation);
		foreach (SyncRecordBase item2 in enumerable)
		{
			int internalID = item2.InternalID;
			if (changesByCounterId.TryGetValue(item2.InternalID, out var value) && IsChildrenEnumerationNeeded(value))
			{
				if (num >= num2)
				{
					ULS.SendTraceTag(20305184u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "Triggering full enumeration. Count: {0} Limit: {1}", num, num2);
					throw new SyncUnableToProcessQueryResultsException(3006, "Children enumeration limit exceeded");
				}
				ULS.SendTraceTag(4293785u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncChangeQueryExecutor Executing sub-query for child records of moved-in folder {0}.", item2.ResourceID);
				IChunkableQuery query2 = SyncQueryHelper.BuildGetChildrenQuery(item2.InternalPath);
				ICollection<SyncRecordBase> collection = SyncQueryHelper.ExecuteChunkedQuery(list, query2, queryView, syncRequestContext);
				allRecords.AddRange(collection);
				num += collection.Count;
			}
			itemIds.Remove(internalID);
		}
	}

	private void SeperateAndProcessDeleteChanges(SyncQueryResults result, SyncRequestContext syncRequestContext, SPChangeCollection changes, SPList list, int maxItemCount, bool useOptimizedGetChanges, ISet<int> groupIdsToCheck, ISet<int> roleIdsToCheck, SyncKnowledge newSyncKnowledge, out int changeCount, out SPChangeToken lastChangeToken, out Dictionary<int, SPChangeItem> changesByCounterId, out HashSet<int> itemIds, out List<SyncRecordBase> allRecords)
	{
		changeCount = 0;
		lastChangeToken = null;
		int num = 0;
		changesByCounterId = new Dictionary<int, SPChangeItem>();
		itemIds = new HashSet<int>();
		bool flag = false;
		bool flag2 = syncRequestContext != null && syncRequestContext.EmitPermissions && !syncRequestContext.Web.CurrentUser.IsSiteAdmin;
		Dictionary<string, ExtendedProperties> dictionary = null;
		allRecords = new List<SyncRecordBase>();
		foreach (SPChange change in changes)
		{
			if (flag2 && useOptimizedGetChanges && IsSecurityChange(change))
			{
				ProcessSecurityChange(syncRequestContext, list, change, itemIds, changesByCounterId, groupIdsToCheck, roleIdsToCheck, useOptimizedGetChanges: true);
				continue;
			}
			if (!(change is SPChangeItem sPChangeItem))
			{
				if (change is SPChangeList sPChangeList)
				{
					if (sPChangeList.SiteRestore)
					{
						throw new SyncUnableToProcessQueryResultsException(3037, "The site collection was restored from a backup.");
					}
					if (SyncUtils.EnableListSchemaVersionCheck(list))
					{
						if (sPChangeList.IsSchemaUpdate)
						{
							if (syncRequestContext == null || !syncRequestContext.EnableParsableFileEnumeration)
							{
								ULS.SendTraceTag(20796706u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "List schema was updated, triggering resync.");
								throw new SyncUnableToProcessQueryResultsException(3043);
							}
							newSyncKnowledge.Flags |= SyncKnowledgeFlags.HasListSchemaChange;
							ULS.SendTraceTag(25744789u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "List schema was updated, will trigger parsable file enumeration.");
						}
						else if (sPChangeList.IsIndexUpdateOrNoChange)
						{
							ULS.SendTraceTag(34203396u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Index update.");
						}
					}
					if (!flag && syncRequestContext != null)
					{
						SyncRestrictions syncRestrictions = SyncRestrictions.GetSyncRestrictions(list, syncRequestContext.ClientInfo, SyncRestrictedFeatureCheckType.NonRealTime, includeException: true);
						if (syncRestrictions.Exception != null)
						{
							throw syncRestrictions.Exception;
						}
						result.SyncRestrictions |= syncRestrictions.ReadOnlyFeatures;
						bool set = syncRestrictions.ReadOnlyFeatures.HasFlag(SyncRestrictedFeatures.RequiredColumn);
						result.SyncRestrictions = result.SyncRestrictions.SetFlag(SyncRestrictedFeatures.RequiredColumn, set);
						newSyncKnowledge.Flags = newSyncKnowledge.Flags.SetFlag(SyncKnowledgeFlags.HasRequiredColumn, set);
						flag = true;
					}
				}
				else
				{
					if (!(change is SPChangeFolder { ChangeType: SPChangeType.SystemUpdate } sPChangeFolder) || !(sPChangeFolder.UniqueId == list.RootFolderUniqueId) || !sPChangeFolder.Guid0.HasValue || syncRequestContext == null)
					{
						continue;
					}
					Guid guid = SyncUtils.DeviceIdFromSyncRequestHeaders(syncRequestContext);
					if (guid != Guid.Empty)
					{
						Guid value = guid;
						Guid? guid2 = sPChangeFolder.Guid0;
						if (value == guid2)
						{
							ULS.SendTraceTag(23086226u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "Request the client to do a ResetUpload Resync on device: {0}", guid.ToString());
							throw new SyncUnableToProcessQueryResultsException(4024, "ResetUpload Resync event encountered in change log.");
						}
					}
				}
				continue;
			}
			if (sPChangeItem.Id == 0 && sPChangeItem.ChangeType == SPChangeType.SystemUpdate && sPChangeItem.UniqueId == list.RootFolderUniqueId)
			{
				ULS.SendTraceTag(22951191u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "Dropping change with item id 0 for change number: {0}", sPChangeItem.ChangeNumber);
				continue;
			}
			if (flag2 && sPChangeItem.ChangeType == SPChangeType.Rename && sPChangeItem.DocsType == SPFileSystemObjectType.Folder && sPChangeItem.ScopeChange.HasValue && sPChangeItem.ScopeChange.Value)
			{
				SyncUtils.ThrowResyncExceptionOrLog(SecurityResyncReason.ScopeChange, "Folder scope changed.");
			}
			changeCount++;
			if (sPChangeItem.ChangeType == SPChangeType.Delete || sPChangeItem.ChangeType == SPChangeType.MoveAway)
			{
				bool flag3 = newSyncKnowledge.Flags.HasFlag(SyncKnowledgeFlags.TombstoneEnumeration);
				if (flag3 && sPChangeItem.DocsType == SPFileSystemObjectType.File)
				{
					if (dictionary == null)
					{
						dictionary = new Dictionary<string, ExtendedProperties>();
					}
					string key = SyncUtils.ResourceIdFromUniqueId(sPChangeItem.UniqueId);
					if (!dictionary.ContainsKey(key))
					{
						dictionary.Add(key, null);
					}
				}
				AddTombstones(list.ParentWeb.Site, sPChangeItem, allRecords, flag3);
				num++;
				if (allRecords.Count > maxItemCount || num > 5)
				{
					lastChangeToken = sPChangeItem.ChangeToken;
					break;
				}
			}
			else
			{
				SPChangeItem value2 = sPChangeItem;
				if (changesByCounterId.TryGetValue(sPChangeItem.Id, out var value3) && IsChildrenEnumerationNeeded(value3) && (sPChangeItem.ChangeType == SPChangeType.Update || sPChangeItem.ChangeType == SPChangeType.SystemUpdate || sPChangeItem.ChangeType == SPChangeType.Dirty))
				{
					value2 = value3;
				}
				changesByCounterId[sPChangeItem.Id] = value2;
				itemIds.Add(sPChangeItem.Id);
			}
		}
		if (dictionary != null)
		{
			AugmentTombstoneRecordsWithExtendedProperties(list, allRecords, dictionary);
		}
	}

	private void AugmentTombstoneRecordsWithExtendedProperties(SPList list, List<SyncRecordBase> allRecords, Dictionary<string, ExtendedProperties> itemsForExtendedPropertiesQuery)
	{
		SPStoredProceduresContent.tvpArrayOfGuids UniqueIds = null;
		SPSite site = list.ParentWeb.Site;
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetExtendedPropertiesForDeletedItems(site.ID, out UniqueIds))
		{
			foreach (string key2 in itemsForExtendedPropertiesQuery.Keys)
			{
				UniqueIds.Add(SyncUtils.UniqueIdFromResourceId(key2));
			}
			using SqlDataReader sqlDataReader = site.SqlSession.ExecuteReader(sPSqlCommand);
			while (sqlDataReader.Read())
			{
				Guid guid = sqlDataReader.GetGuid(0);
				string key = SyncUtils.ResourceIdFromUniqueId(guid);
				ExtendedProperties extendedProperties = new ExtendedProperties();
				extendedProperties.LeafName = ((!sqlDataReader.IsDBNull(1)) ? sqlDataReader.GetString(1) : string.Empty);
				extendedProperties.Size = ((!sqlDataReader.IsDBNull(2)) ? sqlDataReader.GetInt64(2) : 0);
				if (!sqlDataReader.IsDBNull(3))
				{
					long bytes = sqlDataReader.GetBytes(3, 0L, null, 0, 0);
					byte[] array = new byte[bytes];
					sqlDataReader.GetBytes(3, 0L, array, 0, (int)bytes);
					extendedProperties.Hash = SPFile.GetHashFromStreamHash(array);
				}
				itemsForExtendedPropertiesQuery[key] = extendedProperties;
			}
		}
		for (int num = allRecords.Count - 1; num >= 0; num--)
		{
			SyncRecordBase syncRecordBase = allRecords[num];
			ExtendedProperties value = null;
			if (itemsForExtendedPropertiesQuery.TryGetValue(syncRecordBase.ResourceID, out value) && value != null)
			{
				syncRecordBase.RelationshipName = SPResourcePath.FromDecodedUrl(value.LeafName);
				syncRecordBase.TotalSize = value.Size.ToString(CultureInfo.InvariantCulture);
				syncRecordBase.Hash = value.Hash;
			}
			if (syncRecordBase.ItemType == SyncItemType.Document && syncRecordBase.Hash == null)
			{
				allRecords.RemoveAt(num);
			}
		}
	}

	private static bool IsSecurityChange(SPChange change)
	{
		if (change.ChangeType != SPChangeType.AssignmentAdd && change.ChangeType != SPChangeType.AssignmentDelete && change.ChangeType != SPChangeType.MemberAdd && change.ChangeType != SPChangeType.MemberDelete && change.ChangeType != SPChangeType.RoleAdd && change.ChangeType != SPChangeType.RoleUpdate && change.ChangeType != SPChangeType.RoleDelete && (change.ChangeType != SPChangeType.Update || !(change is SPChangeSecurityPolicy)))
		{
			if (change.ChangeType == SPChangeType.Delete)
			{
				if (!(change is SPChangeUser))
				{
					return change is SPChangeGroup;
				}
				return true;
			}
			return false;
		}
		return true;
	}

	private static bool IsChildrenEnumerationNeeded(SPChangeItem change)
	{
		if (change.ChangeType == SPChangeType.MoveInto || change.ChangeType == SPChangeType.Add || change.ChangeType == SPChangeType.Restore)
		{
			return change.DocsType == SPFileSystemObjectType.Folder;
		}
		return false;
	}
}
