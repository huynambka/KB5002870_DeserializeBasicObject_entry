using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003484 RID: 13444
	internal class SyncChangeQueryExecutor : QueryExecutorBase
	{
		// Token: 0x0601F5E0 RID: 128480 RVA: 0x00AC55F4 File Offset: 0x00AC37F4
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
					foreach (SPChangeItem.SPChangeChildInfo spchangeChildInfo in deletedChildren)
					{
						allRecords.Add(SyncRecord.CreateTombstone(spchangeChildInfo, isTombstoneEnumeration));
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(6054358U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncChangeQueryExecutor.GetTombstones: fetch child tombstones failed for folder deletion. ListId={0}, UniqueId={1}", new object[] { changeItem.ListId, changeItem.UniqueId });
					throw new SyncUnableToProcessQueryResultsException(3021, "Could not fetch child tombstones for folder deletion", ex);
				}
			}
			ULS.SendTraceTag(4244609U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncChangeQueryExecutor GetTombstones ListId={0}; UniqueId={1}; Total Tombstones Returned={2}", new object[]
			{
				changeItem.ListId,
				changeItem.UniqueId,
				allRecords.Count - count
			});
		}

		// Token: 0x0601F5E1 RID: 128481 RVA: 0x00AC572C File Offset: 0x00AC392C
		public override SyncQueryResults ExecuteQuery(SPList list, ISyncQuery query, SyncRequestContext syncRequestContext)
		{
			SyncQueryResults syncQueryResults2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSyncChanges", TaggingUtilities.ReserveTag(20009689U), TaggingUtilities.ReserveTag(20009690U), TaggingUtilities.ReserveTag(20009691U), SPLogType.Engagement, null))
			{
				try
				{
					SyncQueryResults syncQueryResults = this.ExecuteQueryInternal(list, query, syncRequestContext);
					spreliabilityMonitor.Success(null);
					syncQueryResults2 = syncQueryResults;
				}
				catch (SyncUnableToProcessQueryResultsException ex)
				{
					uint resyncReasonTag = SyncUtils.GetResyncReasonTag(ex.SecurityResyncReason);
					spreliabilityMonitor.ExpectedFailure(resyncReasonTag, ex, null);
					ULS.SendTraceTag(resyncReasonTag, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Resync due to {0}", new object[] { ex.SecurityResyncReason });
					throw;
				}
				catch (Exception ex2)
				{
					spreliabilityMonitor.UnexpectedFailure(ex2, null);
					throw;
				}
			}
			return syncQueryResults2;
		}

		// Token: 0x0601F5E2 RID: 128482 RVA: 0x00AC5800 File Offset: 0x00AC3A00
		private SyncQueryResults ExecuteQueryInternal(SPList list, ISyncQuery query, SyncRequestContext syncRequestContext)
		{
			SyncQueryResults syncQueryResults = new SyncQueryResults();
			SyncKnowledge syncKnowledge = new SyncKnowledge();
			if (syncRequestContext != null)
			{
				string empty = string.Empty;
				if (syncRequestContext.Headers.TryGetValue(HeaderType.XWNSDiagnostics, out empty))
				{
					ULS.SendTraceTag(20009692U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "X-WNSDiagnostics [{0}]", new object[] { empty });
				}
				syncQueryResults.SyncRestrictions = syncRequestContext.SyncRestrictions.ReadOnlyFeatures;
				if (!query.SyncKnowledge.Flags.HasFlag(SyncKnowledgeFlags.RequiredColumnIsSet))
				{
					SyncRestrictions syncRestrictions = SyncRestrictions.GetSyncRestrictions(list, syncRequestContext.ClientInfo, SyncRestrictedFeatureCheckType.NonRealTime, true);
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
						ULS.SendTraceTag(23438400U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SiteReadOnlyMode has changed Client={0} Server={1}", new object[]
						{
							query.SyncKnowledge.Flags.HasFlag(SyncKnowledgeFlags.SiteReadOnlyMode),
							list.ParentWeb.Site.ReadOnlyMode
						});
						SyncUtils.ThrowResyncExceptionOrLog(SecurityResyncReason.SiteReadOnlyMode, "SiteReadOnlyMode has changed");
					}
					syncKnowledge.Flags = syncKnowledge.Flags.SetFlag(SyncKnowledgeFlags.SiteReadOnlyMode, list.ParentWeb.Site.ReadOnlyMode);
					syncKnowledge.ExternalSecurityStateToken = syncRequestContext.CurrentExternalSecurityStateToken;
					if (query.SyncKnowledge.ExternalSecurityStateToken != syncKnowledge.ExternalSecurityStateToken)
					{
						ULS.SendTraceTag(19673552U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "ExternalSecurityStateToken does not match Client={0} Server={1}", new object[]
						{
							query.SyncKnowledge.ExternalSecurityStateToken,
							syncKnowledge.ExternalSecurityStateToken
						});
						SyncUtils.ThrowResyncExceptionOrLog(SecurityResyncReason.SecurityStateTokenMismatch, "External security state token does not match");
					}
				}
			}
			SPSite site = list.ParentWeb.Site;
			SPChangeQuery spchangeQuery = null;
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
				spchangeQuery = new SPChangeQuery(false, false)
				{
					Item = true,
					Delete = true
				};
				syncKnowledge.Flags |= SyncKnowledgeFlags.TombstoneEnumeration;
			}
			else
			{
				spchangeQuery = new SPChangeQuery(false, false)
				{
					Item = true,
					List = true,
					Delete = true,
					Add = true,
					Update = true,
					Rename = true,
					Move = true,
					Restore = true,
					File = true,
					Folder = true,
					SystemUpdate = true,
					Dirty = true,
					TrackChangeTokenFromFuture = true
				};
				if (!SyncChangeQueryExecutor.DisableOfficeMain3393160Fix && list.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary)
				{
					spchangeQuery.RoleAssignmentAdd = true;
					spchangeQuery.RoleAssignmentDelete = true;
				}
			}
			IPagingKnowledge pageKnowledge = query.PageKnowledge;
			pageKnowledge.AddPageKnowledgeToQuery(spchangeQuery);
			bool supportsSyncOptimizedGetChanges = site.ContentDatabase.SupportsSyncOptimizedGetChanges;
			SPChangeCollection spchangeCollection;
			try
			{
				if (syncRequestContext != null && syncRequestContext.EmitPermissions && !syncRequestContext.Web.CurrentUser.IsSiteAdmin && supportsSyncOptimizedGetChanges)
				{
					spchangeQuery.OptimizedSyncQueryList = list;
					spchangeQuery.IncludeSecurityChangesForRegularUser = true;
					spchangeQuery.RoleAssignmentAdd = true;
					spchangeQuery.RoleAssignmentDelete = true;
					spchangeQuery.ChangeTokenStart = SPChangeToken.GetSiteTokenFromListToken(site, spchangeQuery.ChangeTokenStart);
					if (spchangeQuery.ChangeTokenEnd != null)
					{
						spchangeQuery.ChangeTokenEnd = SPChangeToken.GetSiteTokenFromListToken(site, spchangeQuery.ChangeTokenEnd);
					}
					spchangeCollection = site.GetChanges(spchangeQuery);
				}
				else
				{
					spchangeCollection = list.GetChanges(spchangeQuery);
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
					ULS.SendTraceTag(5608780U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "TP_E_CHANGE_TOKEN_INCORRECT_SCOPE returned from GetChanges. SyncToken={0}", new object[] { text });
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
			SPChangeToken spchangeToken = null;
			int num = 0;
			SyncRecord syncRecord = new SyncRecord(list, false);
			syncRecord.AttachToResult(syncQueryResults);
			syncQueryResults.RootRecord = syncRecord;
			ULS.SendTraceTag(4244610U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncChangeQueryExecutor Found {0} changes", new object[] { spchangeCollection.Count });
			int num2 = 0;
			if (spchangeCollection.Count > 0 || (syncRequestContext != null && syncRequestContext.EmitPermissions))
			{
				this.ProcessChanges(spchangeQuery, spchangeCollection, syncQueryResults, list, query, pageKnowledge.MaxItemCount, out num, out spchangeToken, syncRequestContext, ref num2, supportsSyncOptimizedGetChanges, syncKnowledge);
				if (spchangeToken == null && (long)spchangeCollection.Count >= spchangeQuery.FetchLimit)
				{
					spchangeToken = spchangeCollection.LastChangeToken;
				}
				syncQueryResults.SyncStatus = SyncStatus.Incremental;
			}
			if (spchangeCollection.Count == 0 && num2 == 0)
			{
				spchangeToken = null;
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
				num = 0;
			}
			pageKnowledge.ExtractPageKnowledgeFromResults(spchangeToken, num, spchangeCollection.ActualChangeTokenEnd);
			syncQueryResults.SyncToken = new SyncToken(query.PageKnowledge, syncKnowledge);
			return syncQueryResults;
		}

		// Token: 0x1700A1CA RID: 41418
		// (get) Token: 0x0601F5E3 RID: 128483 RVA: 0x00AC5ED8 File Offset: 0x00AC40D8
		private static bool DisableOfficeMain3393160Fix
		{
			get
			{
				return SPKillSwitch.IsActivated(SyncChangeQueryExecutor.s_DisableOfficeMain3393160Fix, "10/30/2017", "DisableOfficeMain3393160Fix");
			}
		}

		// Token: 0x0601F5E4 RID: 128484 RVA: 0x00AC5EF0 File Offset: 0x00AC40F0
		private void ProcessChanges(SPChangeQuery changeQuery, SPChangeCollection changes, SyncQueryResults result, SPList list, ISyncQuery syncQuery, int maxItemCount, out int changeCount, out SPChangeToken lastChangeToken, SyncRequestContext syncRequestContext, ref int securityChangeCount, bool useOptimizedGetChanges, SyncKnowledge newSyncKnowledge)
		{
			Dictionary<int, SyncRecord> dictionary = new Dictionary<int, SyncRecord>();
			ISet<int> set = new HashSet<int>();
			ISet<int> set2 = new HashSet<int>();
			Dictionary<int, SPChangeItem> dictionary2;
			HashSet<int> hashSet;
			List<SyncRecordBase> list2;
			this.SeperateAndProcessDeleteChanges(result, syncRequestContext, changes, list, maxItemCount, useOptimizedGetChanges, set, set2, newSyncKnowledge, out changeCount, out lastChangeToken, out dictionary2, out hashSet, out list2);
			if (!useOptimizedGetChanges && syncRequestContext != null && syncRequestContext.EmitPermissions && !syncRequestContext.Web.CurrentUser.IsSiteAdmin)
			{
				this.ProcessSecurityChanges(syncRequestContext, list, changeQuery.ChangeTokenStart, lastChangeToken ?? changes.LastChangeToken, hashSet, dictionary2, set, set2, ref securityChangeCount);
			}
			if (set.Count > 0)
			{
				this.CheckGroupRoleAssignments(list, set, hashSet, dictionary);
			}
			if (set2.Count > 0)
			{
				this.CheckRoles(list, set2, hashSet, dictionary);
			}
			SyncChangeQueryExecutor.GetListItems(list, syncQuery.View, hashSet, list2, dictionary2, syncRequestContext);
			SyncChangeQueryExecutor.HandleMissingListItems(hashSet, dictionary2, dictionary, list2, syncRequestContext);
			result.EmitFlatRecords = newSyncKnowledge.Flags.HasFlag(SyncKnowledgeFlags.TombstoneEnumeration) || ((long)changes.Count < changeQuery.FetchLimit && syncRequestContext != null && syncRequestContext.EmitFlatRecords);
			if (result.EmitFlatRecords)
			{
				ULS.SendTraceTag(24381507U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Will emit flat records.");
			}
			else if (syncRequestContext != null && syncRequestContext.EmitFlatRecords)
			{
				ULS.SendTraceTag(24381508U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Not emitting flat records due to more than one page of changes.");
			}
			if (!result.EmitFlatRecords)
			{
				IEnumerable<SyncRecordBase> missingParentRecords = base.GetMissingParentRecords(list, result.RootRecord, list2, syncQuery.View, result.EmitPermissions, syncRequestContext);
				list2.AddRange(missingParentRecords);
			}
			foreach (SyncRecordBase syncRecordBase in list2)
			{
				SyncRecord syncRecord = syncRecordBase as SyncRecord;
				if (syncRecord != null)
				{
					if (syncRecord[SyncRecordField.CobaltInformation] != null)
					{
						ULS.SendTraceTag(4585167U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "SyncChangeQueryExecutor Record (resourceId={0}) is for a Bits stub file, suppressing from results", new object[] { syncRecord.ResourceID });
					}
					else
					{
						syncRecord.AttachToResult(result);
					}
				}
			}
		}

		// Token: 0x0601F5E5 RID: 128485 RVA: 0x00AC6100 File Offset: 0x00AC4300
		private void ProcessSecurityChanges(SyncRequestContext requestContext, SPList list, SPChangeToken changeTokenStart, SPChangeToken changeTokenEnd, HashSet<int> itemIds, Dictionary<int, SPChangeItem> changesByCounterId, ISet<int> groupIdsToCheck, ISet<int> roleIdsToCheck, ref int securityChangeCount)
		{
			SPSite site = list.ParentWeb.Site;
			SPChangeQuery spchangeQuery = new SPChangeQuery(false, false)
			{
				GroupMembershipAdd = true,
				GroupMembershipDelete = true,
				RoleAssignmentAdd = true,
				RoleAssignmentDelete = true,
				RoleDefinitionAdd = true,
				RoleDefinitionDelete = true,
				RoleDefinitionUpdate = true,
				ScopeAdd = true,
				ScopeDelete = true,
				Delete = true,
				Item = true,
				List = true,
				Web = true,
				User = true,
				Group = true,
				SecurityPolicy = true,
				IncludeInternalSecurityPolicyChanges = true,
				IncludeSecurityChangesForRegularUser = true
			};
			spchangeQuery.ChangeTokenStart = SPChangeToken.GetSiteTokenFromListToken(site, changeTokenStart);
			if (changeTokenEnd != null)
			{
				spchangeQuery.ChangeTokenEnd = SPChangeToken.GetSiteTokenFromListToken(site, changeTokenEnd);
			}
			SPChangeCollection changes = list.ParentWeb.Site.GetChanges(spchangeQuery);
			if (changes.Count > 0)
			{
				securityChangeCount = changes.Count;
				foreach (object obj in changes)
				{
					SPChange spchange = (SPChange)obj;
					this.ProcessSecurityChange(requestContext, list, spchange, itemIds, changesByCounterId, groupIdsToCheck, roleIdsToCheck, false);
				}
			}
		}

		// Token: 0x0601F5E6 RID: 128486 RVA: 0x00AC6258 File Offset: 0x00AC4458
		private void ProcessSecurityChange(SyncRequestContext requestContext, SPList list, SPChange change, HashSet<int> itemIds, Dictionary<int, SPChangeItem> changesByCounterId, ISet<int> groupIdsToCheck, ISet<int> roleIdsToCheck, bool useOptimizedGetChanges)
		{
			SPSite site = list.ParentWeb.Site;
			try
			{
				SPChangeItem spchangeItem;
				SPChangeList spchangeList;
				SPChangeWeb spchangeWeb;
				SPChangeGroup spchangeGroup;
				SPChangeUser spchangeUser;
				SPChangeSecurityPolicy spchangeSecurityPolicy;
				if ((spchangeItem = change as SPChangeItem) != null)
				{
					if (!(spchangeItem.ListId != list.ID) && spchangeItem.ChangeType != SPChangeType.Delete)
					{
						this.ProcessRoleAssignmentChange(requestContext, change, itemIds, changesByCounterId);
					}
				}
				else if ((spchangeList = change as SPChangeList) != null)
				{
					if (!(spchangeList.Id != list.ID) && change.ChangeType != SPChangeType.Delete)
					{
						this.ProcessRoleAssignmentChange(requestContext, change, itemIds, changesByCounterId);
					}
				}
				else if ((spchangeWeb = change as SPChangeWeb) != null)
				{
					if (change.ChangeType != SPChangeType.Delete)
					{
						if (spchangeWeb.ChangeType == SPChangeType.AssignmentAdd || spchangeWeb.ChangeType == SPChangeType.AssignmentDelete)
						{
							if (!list.HasUniqueRoleAssignments)
							{
								if (!(spchangeWeb.Id != ((SPWeb)list.FirstUniqueAncestorSecurableObject).ID))
								{
									this.ProcessRoleAssignmentChange(requestContext, change, itemIds, changesByCounterId);
								}
							}
						}
						else if (spchangeWeb.ChangeType == SPChangeType.RoleAdd || spchangeWeb.ChangeType == SPChangeType.RoleDelete || spchangeWeb.ChangeType == SPChangeType.RoleUpdate)
						{
							if (useOptimizedGetChanges || !(spchangeWeb.Id != list.ParentWeb.FirstUniqueRoleDefinitionWeb.ID))
							{
								this.ProcessRoleChange(spchangeWeb, site, roleIdsToCheck);
							}
						}
					}
				}
				else if ((spchangeGroup = change as SPChangeGroup) != null)
				{
					this.ProcessGroupChange(requestContext, site, spchangeGroup, groupIdsToCheck);
				}
				else if ((spchangeUser = change as SPChangeUser) != null)
				{
					this.ProcessUserChange(requestContext, spchangeUser);
				}
				else if ((spchangeSecurityPolicy = change as SPChangeSecurityPolicy) != null)
				{
					this.ProcessSecurityPolicyChange(list, spchangeSecurityPolicy);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(19673553U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "Exception occured while processing security change with id {0}: {1}", new object[] { change.ChangeNumber, ex });
				throw;
			}
		}

		// Token: 0x0601F5E7 RID: 128487 RVA: 0x00AC6450 File Offset: 0x00AC4650
		private void ProcessRoleAssignmentChange(SyncRequestContext requestContext, SPChange change, HashSet<int> itemIds, Dictionary<int, SPChangeItem> changesByCounterId)
		{
			if (change.ChangeType == SPChangeType.AssignmentAdd || change.ChangeType == SPChangeType.AssignmentDelete)
			{
				SPRoleChangeInfo roleChangeInfo = SPRoleChangeInfo.GetRoleChangeInfo(change);
				if ((roleChangeInfo.RoleChangeType == SPChangeCollection.SPRoleChangeType.Normal && requestContext.GroupIdsForCurrentUser.Contains(roleChangeInfo.PrincipalId.Value)) || (roleChangeInfo.RoleChangeType != SPChangeCollection.SPRoleChangeType.Normal && !roleChangeInfo.RoleChangeType.HasFlag(SPChangeCollection.SPRoleChangeType.CopyAssignment)))
				{
					SPChangeItem spchangeItem = change as SPChangeItem;
					if (spchangeItem != null && spchangeItem.DocsType == SPFileSystemObjectType.File)
					{
						if (itemIds.Add(spchangeItem.Id))
						{
							changesByCounterId[spchangeItem.Id] = spchangeItem;
							return;
						}
					}
					else
					{
						SyncUtils.ThrowResyncExceptionOrLog(SecurityResyncReason.RoleAssignment, "Role assignment change at Web/Folder or Invalid DocsType");
					}
				}
			}
		}

		// Token: 0x0601F5E8 RID: 128488 RVA: 0x00AC64FC File Offset: 0x00AC46FC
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
					return;
				}
				SyncUtils.ThrowResyncExceptionOrLog(SecurityResyncReason.RoleUpdate, "Role update.");
			}
		}

		// Token: 0x0601F5E9 RID: 128489 RVA: 0x00AC6594 File Offset: 0x00AC4794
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

		// Token: 0x0601F5EA RID: 128490 RVA: 0x00AC6618 File Offset: 0x00AC4818
		private void ProcessUserChange(SyncRequestContext requestContext, SPChangeUser userChange)
		{
			if (userChange.ChangeType == SPChangeType.Delete)
			{
				if (!requestContext.GroupIdsForCurrentUser.Contains(userChange.Id))
				{
					return;
				}
				if (userChange.RequiresSiteLevelSecurityUpdate)
				{
					SyncUtils.ThrowResyncExceptionOrLog(SecurityResyncReason.UserDelete, "User delete");
				}
			}
		}

		// Token: 0x0601F5EB RID: 128491 RVA: 0x00AC664C File Offset: 0x00AC484C
		private void ProcessSecurityPolicyChange(SPList list, SPChangeSecurityPolicy secPolChange)
		{
			if (secPolChange.ListId != null && secPolChange.ListId != list.ID)
			{
				return;
			}
			SyncUtils.ThrowResyncExceptionOrLog(SecurityResyncReason.SecurityPolicy, "Security policy change");
		}

		// Token: 0x0601F5EC RID: 128492 RVA: 0x00AC66A0 File Offset: 0x00AC48A0
		[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345" })]
		private void CheckGroupRoleAssignments(SPList list, ISet<int> groupIdsToCheck, HashSet<int> itemIds, Dictionary<int, SyncRecord> tombstonesByCounterId)
		{
			SPSite site = list.ParentWeb.Site;
			SPStoredProceduresContent.tvpArrayOfInts tvpArrayOfInts;
			using (SqlCommand sqlCommand = SPStoredProceduresContent.proc_SecGetScopesForGroups(new Guid?(site.ID), new Guid?(list.SecurableObjectImpl.ScopeId), list.RootFolder.Url, new int?(50), out tvpArrayOfInts))
			{
				if (tvpArrayOfInts != null)
				{
					foreach (int num in groupIdsToCheck)
					{
						tvpArrayOfInts.Add(new int?(num));
					}
				}
				using (SqlDataReader sqlDataReader = site.SqlSession.ExecuteReader(sqlCommand))
				{
					this.ProcessScopeQueryResults(sqlDataReader, itemIds, tombstonesByCounterId, SecurityResyncReason.GroupMemberAddDelete, "Group has role assignment at folder/web");
				}
			}
		}

		// Token: 0x0601F5ED RID: 128493 RVA: 0x00AC6790 File Offset: 0x00AC4990
		[SuppressPoundPercentUnsafeRef(new string[] { "c107c912-d595-4308-8b62-c898a2a31345" })]
		private void CheckRoles(SPList list, ISet<int> roleIdsToCheck, HashSet<int> itemIds, Dictionary<int, SyncRecord> tombstonesByCounterId)
		{
			SPSite site = list.ParentWeb.Site;
			SPStoredProceduresContent.tvpArrayOfInts tvpArrayOfInts;
			using (SqlCommand sqlCommand = SPStoredProceduresContent.proc_SecGetScopesForRoles(new Guid?(site.ID), new Guid?(list.SecurableObjectImpl.ScopeId), list.RootFolder.Url, new int?(50), out tvpArrayOfInts))
			{
				if (tvpArrayOfInts != null)
				{
					foreach (int num in roleIdsToCheck)
					{
						tvpArrayOfInts.Add(new int?(num));
					}
				}
				using (SqlDataReader sqlDataReader = site.SqlSession.ExecuteReader(sqlCommand))
				{
					this.ProcessScopeQueryResults(sqlDataReader, itemIds, tombstonesByCounterId, SecurityResyncReason.RoleUpdate, "Role is used at folder/web");
				}
			}
		}

		// Token: 0x0601F5EE RID: 128494 RVA: 0x00AC687C File Offset: 0x00AC4A7C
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
						string text = (dr.IsDBNull(4) ? string.Empty : dr.GetString(4));
						DateTime dateTime = dr.GetDateTime(5);
						tombstonesByCounterId[@int] = SyncRecord.CreateTombstone(SyncItemType.Document, SyncUtils.ResourceIdFromUniqueId(guid), SyncUtils.ResourceIdFromUniqueId(guid2), text, Guid.Empty, dateTime, false, null, 0L, null);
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

		// Token: 0x0601F5EF RID: 128495 RVA: 0x00AC693C File Offset: 0x00AC4B3C
		private static void HandleMissingListItems(HashSet<int> itemIds, Dictionary<int, SPChangeItem> changesByCounterId, Dictionary<int, SyncRecord> tombstonesByCounterId, List<SyncRecordBase> allRecords, SyncRequestContext syncRequestContext)
		{
			foreach (int num in itemIds)
			{
				SyncRecord syncRecord = null;
				SPChangeItem spchangeItem;
				if (changesByCounterId.TryGetValue(num, out spchangeItem))
				{
					bool flag = true;
					if (syncRequestContext != null && syncRequestContext.EmitPermissions && spchangeItem.DocsType == SPFileSystemObjectType.Folder)
					{
						flag = false;
						ULS.SendTraceTag(19923619U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Query for folder item id={0} did not return a result, skipping tombstone creation.", new object[] { num });
					}
					if (flag)
					{
						ULS.SendTraceTag(4272352U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "Query for item id={0} did not return a result, creating ACL-implied tombstone.", new object[] { num });
						SyncRecord syncRecord2 = SyncRecord.CreateTombstone(spchangeItem);
						allRecords.Add(syncRecord2);
					}
				}
				else if (tombstonesByCounterId != null && tombstonesByCounterId.TryGetValue(num, out syncRecord))
				{
					allRecords.Add(syncRecord);
				}
				else
				{
					ULS.SendTraceTag(4585166U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "SyncChangeQueryExecutor Query for item id={0} did not return a result, and no change triggered the fetch. Dropping record from results (may result in orphan tombstones on the RootFolder)", new object[] { num });
				}
			}
		}

		// Token: 0x0601F5F0 RID: 128496 RVA: 0x00AC6A60 File Offset: 0x00AC4C60
		private static void GetListItems(SPList list, ISyncView queryView, HashSet<int> itemIds, List<SyncRecordBase> allRecords, Dictionary<int, SPChangeItem> changesByCounterId, SyncRequestContext syncRequestContext)
		{
			if (itemIds.Count > 0)
			{
				ULS.SendTraceTag(4244611U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncChangeQueryExecutor Fetching {0} records from list by ID", new object[] { itemIds.Count });
				IChunkableQuery chunkableQuery = SyncQueryHelper.BuildBulkGetByIDQuery(itemIds);
				IEnumerable<SyncRecordBase> enumerable = SyncQueryHelper.ExecuteChunkedQuery(list, chunkableQuery, queryView, syncRequestContext);
				bool flag = syncRequestContext != null && syncRequestContext.IsMacBetaClient;
				int count = allRecords.Count;
				foreach (SyncRecord syncRecord in enumerable.Cast<SyncRecord>())
				{
					if (flag)
					{
						SyncRecord syncRecord2;
						if (syncRecord.GenerateLastCommittedRecordIfNecessary(out syncRecord2))
						{
							allRecords.Add(syncRecord2);
						}
					}
					else
					{
						syncRecord.ClearOriginatorIdIfNecessary();
					}
					allRecords.Add(syncRecord);
				}
				ULS.SendTraceTag(4244612U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncChangeQueryExecutor Query returned {0} records from list by UniqueID", new object[] { allRecords.Count - count });
				int num = 0;
				int num2 = (int)(2U * list.ParentWeb.Site.WebApplication.MaxItemsPerThrottledOperation);
				foreach (SyncRecordBase syncRecordBase in enumerable)
				{
					int internalID = syncRecordBase.InternalID;
					SPChangeItem spchangeItem;
					if (changesByCounterId.TryGetValue(syncRecordBase.InternalID, out spchangeItem) && SyncChangeQueryExecutor.IsChildrenEnumerationNeeded(spchangeItem))
					{
						if (num >= num2)
						{
							ULS.SendTraceTag(20305184U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "Triggering full enumeration. Count: {0} Limit: {1}", new object[] { num, num2 });
							throw new SyncUnableToProcessQueryResultsException(3006, "Children enumeration limit exceeded");
						}
						ULS.SendTraceTag(4293785U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncChangeQueryExecutor Executing sub-query for child records of moved-in folder {0}.", new object[] { syncRecordBase.ResourceID });
						IChunkableQuery chunkableQuery2 = SyncQueryHelper.BuildGetChildrenQuery(syncRecordBase.InternalPath);
						ICollection<SyncRecordBase> collection = SyncQueryHelper.ExecuteChunkedQuery(list, chunkableQuery2, queryView, syncRequestContext);
						allRecords.AddRange(collection);
						num += collection.Count;
					}
					itemIds.Remove(internalID);
				}
			}
		}

		// Token: 0x0601F5F1 RID: 128497 RVA: 0x00AC6C98 File Offset: 0x00AC4E98
		private void SeperateAndProcessDeleteChanges(SyncQueryResults result, SyncRequestContext syncRequestContext, SPChangeCollection changes, SPList list, int maxItemCount, bool useOptimizedGetChanges, ISet<int> groupIdsToCheck, ISet<int> roleIdsToCheck, SyncKnowledge newSyncKnowledge, out int changeCount, out SPChangeToken lastChangeToken, out Dictionary<int, SPChangeItem> changesByCounterId, out HashSet<int> itemIds, out List<SyncRecordBase> allRecords)
		{
			changeCount = 0;
			lastChangeToken = null;
			int num = 0;
			changesByCounterId = new Dictionary<int, SPChangeItem>();
			itemIds = new HashSet<int>();
			bool flag = false;
			bool flag2 = syncRequestContext != null && syncRequestContext.EmitPermissions && !syncRequestContext.Web.CurrentUser.IsSiteAdmin;
			Dictionary<string, SyncChangeQueryExecutor.ExtendedProperties> dictionary = null;
			allRecords = new List<SyncRecordBase>();
			foreach (object obj in changes)
			{
				SPChange spchange = (SPChange)obj;
				if (flag2 && useOptimizedGetChanges && SyncChangeQueryExecutor.IsSecurityChange(spchange))
				{
					this.ProcessSecurityChange(syncRequestContext, list, spchange, itemIds, changesByCounterId, groupIdsToCheck, roleIdsToCheck, true);
				}
				else
				{
					SPChangeItem spchangeItem = spchange as SPChangeItem;
					if (spchangeItem == null)
					{
						SPChangeList spchangeList = spchange as SPChangeList;
						if (spchangeList != null)
						{
							if (spchangeList.SiteRestore)
							{
								throw new SyncUnableToProcessQueryResultsException(3037, "The site collection was restored from a backup.");
							}
							if (SyncUtils.EnableListSchemaVersionCheck(list))
							{
								if (spchangeList.IsSchemaUpdate)
								{
									if (syncRequestContext == null || !syncRequestContext.EnableParsableFileEnumeration)
									{
										ULS.SendTraceTag(20796706U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "List schema was updated, triggering resync.");
										throw new SyncUnableToProcessQueryResultsException(3043);
									}
									newSyncKnowledge.Flags |= SyncKnowledgeFlags.HasListSchemaChange;
									ULS.SendTraceTag(25744789U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "List schema was updated, will trigger parsable file enumeration.");
								}
								else if (spchangeList.IsIndexUpdateOrNoChange)
								{
									ULS.SendTraceTag(34203396U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Index update.");
								}
							}
							if (!flag && syncRequestContext != null)
							{
								SyncRestrictions syncRestrictions = SyncRestrictions.GetSyncRestrictions(list, syncRequestContext.ClientInfo, SyncRestrictedFeatureCheckType.NonRealTime, true);
								if (syncRestrictions.Exception != null)
								{
									throw syncRestrictions.Exception;
								}
								result.SyncRestrictions |= syncRestrictions.ReadOnlyFeatures;
								bool flag3 = syncRestrictions.ReadOnlyFeatures.HasFlag(SyncRestrictedFeatures.RequiredColumn);
								result.SyncRestrictions = result.SyncRestrictions.SetFlag(SyncRestrictedFeatures.RequiredColumn, flag3);
								newSyncKnowledge.Flags = newSyncKnowledge.Flags.SetFlag(SyncKnowledgeFlags.HasRequiredColumn, flag3);
								flag = true;
							}
						}
						else
						{
							SPChangeFolder spchangeFolder = spchange as SPChangeFolder;
							if (spchangeFolder != null && spchangeFolder.ChangeType == SPChangeType.SystemUpdate && spchangeFolder.UniqueId == list.RootFolderUniqueId && spchangeFolder.Guid0 != null && syncRequestContext != null)
							{
								Guid guid = SyncUtils.DeviceIdFromSyncRequestHeaders(syncRequestContext);
								if (guid != Guid.Empty && guid == spchangeFolder.Guid0)
								{
									ULS.SendTraceTag(23086226U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "Request the client to do a ResetUpload Resync on device: {0}", new object[] { guid.ToString() });
									throw new SyncUnableToProcessQueryResultsException(4024, "ResetUpload Resync event encountered in change log.");
								}
							}
						}
					}
					else if (spchangeItem.Id == 0 && spchangeItem.ChangeType == SPChangeType.SystemUpdate && spchangeItem.UniqueId == list.RootFolderUniqueId)
					{
						ULS.SendTraceTag(22951191U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "Dropping change with item id 0 for change number: {0}", new object[] { spchangeItem.ChangeNumber });
					}
					else
					{
						if (flag2 && spchangeItem.ChangeType == SPChangeType.Rename && spchangeItem.DocsType == SPFileSystemObjectType.Folder && spchangeItem.ScopeChange != null && spchangeItem.ScopeChange.Value)
						{
							SyncUtils.ThrowResyncExceptionOrLog(SecurityResyncReason.ScopeChange, "Folder scope changed.");
						}
						changeCount++;
						if (spchangeItem.ChangeType == SPChangeType.Delete || spchangeItem.ChangeType == SPChangeType.MoveAway)
						{
							bool flag4 = newSyncKnowledge.Flags.HasFlag(SyncKnowledgeFlags.TombstoneEnumeration);
							if (flag4 && spchangeItem.DocsType == SPFileSystemObjectType.File)
							{
								if (dictionary == null)
								{
									dictionary = new Dictionary<string, SyncChangeQueryExecutor.ExtendedProperties>();
								}
								string text = SyncUtils.ResourceIdFromUniqueId(spchangeItem.UniqueId);
								if (!dictionary.ContainsKey(text))
								{
									dictionary.Add(text, null);
								}
							}
							SyncChangeQueryExecutor.AddTombstones(list.ParentWeb.Site, spchangeItem, allRecords, flag4);
							num++;
							if (allRecords.Count > maxItemCount || num > 5)
							{
								lastChangeToken = spchangeItem.ChangeToken;
								break;
							}
						}
						else
						{
							SPChangeItem spchangeItem2 = spchangeItem;
							SPChangeItem spchangeItem3;
							if (changesByCounterId.TryGetValue(spchangeItem.Id, out spchangeItem3) && SyncChangeQueryExecutor.IsChildrenEnumerationNeeded(spchangeItem3) && (spchangeItem.ChangeType == SPChangeType.Update || spchangeItem.ChangeType == SPChangeType.SystemUpdate || spchangeItem.ChangeType == SPChangeType.Dirty))
							{
								spchangeItem2 = spchangeItem3;
							}
							changesByCounterId[spchangeItem.Id] = spchangeItem2;
							itemIds.Add(spchangeItem.Id);
						}
					}
				}
			}
			if (dictionary != null)
			{
				this.AugmentTombstoneRecordsWithExtendedProperties(list, allRecords, dictionary);
			}
		}

		// Token: 0x0601F5F2 RID: 128498 RVA: 0x00AC7154 File Offset: 0x00AC5354
		private void AugmentTombstoneRecordsWithExtendedProperties(SPList list, List<SyncRecordBase> allRecords, Dictionary<string, SyncChangeQueryExecutor.ExtendedProperties> itemsForExtendedPropertiesQuery)
		{
			SPStoredProceduresContent.tvpArrayOfGuids tvpArrayOfGuids = null;
			SPSite site = list.ParentWeb.Site;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetExtendedPropertiesForDeletedItems(new Guid?(site.ID), out tvpArrayOfGuids))
			{
				foreach (string text in itemsForExtendedPropertiesQuery.Keys)
				{
					tvpArrayOfGuids.Add(SyncUtils.UniqueIdFromResourceId(text));
				}
				using (SqlDataReader sqlDataReader = site.SqlSession.ExecuteReader(spsqlCommand))
				{
					while (sqlDataReader.Read())
					{
						Guid guid = sqlDataReader.GetGuid(0);
						string text2 = SyncUtils.ResourceIdFromUniqueId(guid);
						SyncChangeQueryExecutor.ExtendedProperties extendedProperties = new SyncChangeQueryExecutor.ExtendedProperties();
						extendedProperties.LeafName = ((!sqlDataReader.IsDBNull(1)) ? sqlDataReader.GetString(1) : string.Empty);
						extendedProperties.Size = ((!sqlDataReader.IsDBNull(2)) ? sqlDataReader.GetInt64(2) : 0L);
						if (!sqlDataReader.IsDBNull(3))
						{
							long bytes = sqlDataReader.GetBytes(3, 0L, null, 0, 0);
							byte[] array = new byte[bytes];
							sqlDataReader.GetBytes(3, 0L, array, 0, (int)bytes);
							extendedProperties.Hash = SPFile.GetHashFromStreamHash(array);
						}
						itemsForExtendedPropertiesQuery[text2] = extendedProperties;
					}
				}
			}
			for (int i = allRecords.Count - 1; i >= 0; i--)
			{
				SyncRecordBase syncRecordBase = allRecords[i];
				SyncChangeQueryExecutor.ExtendedProperties extendedProperties2 = null;
				if (itemsForExtendedPropertiesQuery.TryGetValue(syncRecordBase.ResourceID, out extendedProperties2) && extendedProperties2 != null)
				{
					syncRecordBase.RelationshipName = SPResourcePath.FromDecodedUrl(extendedProperties2.LeafName);
					syncRecordBase.TotalSize = extendedProperties2.Size.ToString(CultureInfo.InvariantCulture);
					syncRecordBase.Hash = extendedProperties2.Hash;
				}
				if (syncRecordBase.ItemType == SyncItemType.Document && syncRecordBase.Hash == null)
				{
					allRecords.RemoveAt(i);
				}
			}
		}

		// Token: 0x0601F5F3 RID: 128499 RVA: 0x00AC737C File Offset: 0x00AC557C
		private static bool IsSecurityChange(SPChange change)
		{
			return change.ChangeType == SPChangeType.AssignmentAdd || change.ChangeType == SPChangeType.AssignmentDelete || change.ChangeType == SPChangeType.MemberAdd || change.ChangeType == SPChangeType.MemberDelete || change.ChangeType == SPChangeType.RoleAdd || change.ChangeType == SPChangeType.RoleUpdate || change.ChangeType == SPChangeType.RoleDelete || (change.ChangeType == SPChangeType.Update && change is SPChangeSecurityPolicy) || (change.ChangeType == SPChangeType.Delete && (change is SPChangeUser || change is SPChangeGroup));
		}

		// Token: 0x0601F5F4 RID: 128500 RVA: 0x00AC73FF File Offset: 0x00AC55FF
		private static bool IsChildrenEnumerationNeeded(SPChangeItem change)
		{
			return (change.ChangeType == SPChangeType.MoveInto || change.ChangeType == SPChangeType.Add || change.ChangeType == SPChangeType.Restore) && change.DocsType == SPFileSystemObjectType.Folder;
		}

		// Token: 0x04019C42 RID: 105538
		private static Guid s_DisableOfficeMain3393160Fix = new Guid("4296E3F7-D540-4C81-823C-6081B9273130");

		// Token: 0x02003485 RID: 13445
		private enum GetScopesCols
		{
			// Token: 0x04019C44 RID: 105540
			Type,
			// Token: 0x04019C45 RID: 105541
			DocLibRowId,
			// Token: 0x04019C46 RID: 105542
			DocId,
			// Token: 0x04019C47 RID: 105543
			ParentId,
			// Token: 0x04019C48 RID: 105544
			ProgId,
			// Token: 0x04019C49 RID: 105545
			TimeLastModified
		}

		// Token: 0x02003486 RID: 13446
		private class ExtendedProperties
		{
			// Token: 0x04019C4A RID: 105546
			internal string LeafName;

			// Token: 0x04019C4B RID: 105547
			internal long Size;

			// Token: 0x04019C4C RID: 105548
			internal byte[] Hash;
		}

		// Token: 0x02003487 RID: 13447
		private enum GetExtendedPropertiesColumns
		{
			// Token: 0x04019C4E RID: 105550
			DocId,
			// Token: 0x04019C4F RID: 105551
			LeafName,
			// Token: 0x04019C50 RID: 105552
			Size,
			// Token: 0x04019C51 RID: 105553
			Hash
		}
	}
}
