using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Internal.Activities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020012DF RID: 4831
	[SubsetCallableType]
	[ClientCallableType(Name = "ChangeCollection", ServerTypeId = "{2ba7a459-eeda-42d0-90e2-fad3487ad0d3}", CollectionChildItemType = typeof(SPChange), SampleUrl = "{apiroot}/web/getchanges({changequery})")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPChangeCollection : SPBaseCollection
	{
		// Token: 0x0600BE8C RID: 48780 RVA: 0x004D13CC File Offset: 0x004CF5CC
		internal SPChangeCollection(SPSite site, SPChangeQuery query)
		{
			this.m_site = site;
			this.m_scope = SPChangeCollection.CollectionScope.Site;
			this.ConstructChangeCollection(query);
		}

		// Token: 0x0600BE8D RID: 48781 RVA: 0x004D1440 File Offset: 0x004CF640
		internal SPChangeCollection(SPWeb web, SPChangeQuery query, bool listItemTrimmed = false)
		{
			this.m_web = web;
			this.m_site = web.Site;
			this.m_scope = SPChangeCollection.CollectionScope.Web;
			this.m_listItemTrimmed = listItemTrimmed;
			this.ConstructChangeCollection(query);
		}

		// Token: 0x0600BE8E RID: 48782 RVA: 0x004D14C4 File Offset: 0x004CF6C4
		internal SPChangeCollection(SPList list, SPChangeQuery query)
		{
			this.m_listID = list.ID;
			this.m_list = list;
			this.m_web = list.ParentWeb;
			this.m_site = this.m_web.Site;
			this.m_scope = SPChangeCollection.CollectionScope.List;
			this.ConstructChangeCollection(query);
		}

		// Token: 0x0600BE8F RID: 48783 RVA: 0x004D1560 File Offset: 0x004CF760
		internal SPChangeCollection(SPSite site, Guid listID, SPChangeQuery query)
		{
			this.m_listID = listID;
			this.m_site = site;
			this.m_scope = SPChangeCollection.CollectionScope.List;
			this.ConstructChangeCollection(query);
		}

		// Token: 0x0600BE90 RID: 48784 RVA: 0x004D15D8 File Offset: 0x004CF7D8
		internal SPChangeCollection(SPContentDatabase db, SPChangeQuery query)
		{
			this.m_db = db;
			this.m_scope = SPChangeCollection.CollectionScope.ContentDB;
			this.ConstructChangeCollection(query);
		}

		// Token: 0x1700392D RID: 14637
		// (get) Token: 0x0600BE91 RID: 48785 RVA: 0x004D1649 File Offset: 0x004CF849
		internal SPChangeToken ActualChangeTokenEnd
		{
			get
			{
				return this.m_actualChangeTokenEnd;
			}
		}

		// Token: 0x1700392E RID: 14638
		// (get) Token: 0x0600BE92 RID: 48786 RVA: 0x004D1651 File Offset: 0x004CF851
		internal override bool IsDirty
		{
			get
			{
				return this.m_fIsDirty;
			}
		}

		// Token: 0x1700392F RID: 14639
		// (get) Token: 0x0600BE93 RID: 48787 RVA: 0x004D1659 File Offset: 0x004CF859
		internal SPChangeCollection.CollectionScope Scope
		{
			get
			{
				return this.m_scope;
			}
		}

		// Token: 0x17003930 RID: 14640
		// (get) Token: 0x0600BE94 RID: 48788 RVA: 0x004D1664 File Offset: 0x004CF864
		internal Guid ScopeId
		{
			get
			{
				switch (this.m_scope)
				{
				case SPChangeCollection.CollectionScope.ContentDB:
					return this.m_db.Id;
				case SPChangeCollection.CollectionScope.Site:
					return this.m_site.ID;
				case SPChangeCollection.CollectionScope.Web:
					return this.m_web.ID;
				case SPChangeCollection.CollectionScope.List:
					return this.m_listID;
				default:
					return Guid.Empty;
				}
			}
		}

		// Token: 0x17003931 RID: 14641
		// (get) Token: 0x0600BE95 RID: 48789 RVA: 0x004D16C0 File Offset: 0x004CF8C0
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				this.InitChangeCollection();
				return this.m_count;
			}
		}

		// Token: 0x17003932 RID: 14642
		// (get) Token: 0x0600BE96 RID: 48790 RVA: 0x004D16CE File Offset: 0x004CF8CE
		// (set) Token: 0x0600BE97 RID: 48791 RVA: 0x004D16D6 File Offset: 0x004CF8D6
		internal bool RequireSecurityTrim
		{
			get
			{
				return this.m_bSecurityTrimmed;
			}
			set
			{
				this.m_bSecurityTrimmed = value;
			}
		}

		// Token: 0x17003933 RID: 14643
		// (get) Token: 0x0600BE98 RID: 48792 RVA: 0x004D16DF File Offset: 0x004CF8DF
		public SPChangeToken LastChangeToken
		{
			get
			{
				if (this.Count == 0)
				{
					return null;
				}
				return this[this.Count - 1].ChangeToken;
			}
		}

		// Token: 0x17003934 RID: 14644
		// (get) Token: 0x0600BE99 RID: 48793 RVA: 0x004D16FE File Offset: 0x004CF8FE
		internal DateTime ChangesReadTime
		{
			get
			{
				return this.m_changesReadTime;
			}
		}

		// Token: 0x17003935 RID: 14645
		// (get) Token: 0x0600BE9A RID: 48794 RVA: 0x004D1706 File Offset: 0x004CF906
		internal SPWeb Web
		{
			get
			{
				return this.m_web;
			}
		}

		// Token: 0x17003936 RID: 14646
		// (get) Token: 0x0600BE9B RID: 48795 RVA: 0x004D1710 File Offset: 0x004CF910
		internal SPList List
		{
			get
			{
				if (this.m_list == null && this.m_web != null && this.m_listID != Guid.Empty)
				{
					this.m_list = this.m_web.Lists[this.m_listID];
				}
				return this.m_list;
			}
		}

		// Token: 0x17003937 RID: 14647
		// (get) Token: 0x0600BE9C RID: 48796 RVA: 0x004D1761 File Offset: 0x004CF961
		internal SPListItem ListItem
		{
			get
			{
				return this.m_listItem;
			}
		}

		// Token: 0x17003938 RID: 14648
		// (get) Token: 0x0600BE9D RID: 48797 RVA: 0x004D1769 File Offset: 0x004CF969
		public bool IncludesBeginning
		{
			get
			{
				return this.Scope == SPChangeCollection.CollectionScope.ContentDB && this.Count > 0 && this.m_firstChangeInDatabase != null && this[0].ChangeToken == this.m_firstChangeInDatabase;
			}
		}

		// Token: 0x17003939 RID: 14649
		// (get) Token: 0x0600BE9E RID: 48798 RVA: 0x004D17A3 File Offset: 0x004CF9A3
		internal bool IncludeUserInfo
		{
			get
			{
				return this.RequireSecurityTrim || this.m_includeUserInfo;
			}
		}

		// Token: 0x0600BE9F RID: 48799 RVA: 0x004D17B8 File Offset: 0x004CF9B8
		private void ConstructChangeCollection(SPChangeQuery query)
		{
			if (query == null)
			{
				throw new ArgumentNullException("query");
			}
			if (query.LatestFirst && this.m_scope != SPChangeCollection.CollectionScope.List && this.m_scope != SPChangeCollection.CollectionScope.Web)
			{
				ULS.SendTraceTag(18391388U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPChangeQuery with latestFirst flag not supported on scope {1}", new object[] { this.m_scope.ToString(CultureInfo.InvariantCulture) });
				throw new NotSupportedException();
			}
			if (query.RequireSecurityTrim && this.m_scope != SPChangeCollection.CollectionScope.List && this.m_scope != SPChangeCollection.CollectionScope.Web)
			{
				ULS.SendTraceTag(18391389U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPChangeQuery with RequireSecurityTrim flag not supported on scope {1}", new object[] { this.m_scope.ToString(CultureInfo.InvariantCulture) });
				throw new NotSupportedException();
			}
			this.m_changeToken = query.ChangeTokenStart;
			this.m_changeTokenEnd = query.ChangeTokenEnd;
			this.m_fetchLimit = query.FetchLimit;
			this.m_itemId = query.ItemId;
			this.m_listItem = query.ListItem;
			this.m_pathLike = query.PathLike;
			this.m_bLatestFirst = query.LatestFirst;
			this.m_bRecursiveAll = query.RecursiveAll;
			this.m_bTrackChangeTokenFromFuture = query.TrackChangeTokenFromFuture;
			this.m_bRequireTrimming = query.RequireSecurityTrim;
			this.m_includeUserInfo = query.IncludeUserInfo;
			this.m_readOnlyIntent = query.ReadOnlyIntent;
			this.ValidateChangeToken(this.m_changeToken);
			this.ValidateChangeToken(this.m_changeTokenEnd);
			this.m_objectTypeMask = query.m_objectTypeMask;
			this.m_changeTypeMaskSQL = query.m_changeTypeMaskSQL;
			this.m_ignoreStartTokenNotFoundError = query.IgnoreStartTokenNotFoundError;
			if ((this.m_objectTypeMask & 2432) != 0)
			{
				if (this.m_scope == SPChangeCollection.CollectionScope.Site)
				{
					if (!query.IncludeSecurityChangesForRegularUser && !SPUtility.IsUserSiteAdmin(this.m_site) && !SPUtility.IsCurrentUserPolicySiteAuditor(this.m_site.WebApplication, this.m_site.Zone))
					{
						this.m_objectTypeMask &= -2433;
					}
				}
				else if (this.m_scope != SPChangeCollection.CollectionScope.ContentDB && !this.m_web.UserIsSiteAdmin)
				{
					this.m_objectTypeMask &= -2433;
				}
			}
			if (!query.IncludeInternalSecurityPolicyChanges)
			{
				this.m_objectTypeMask &= -16385;
			}
			if (query.OptimizedSyncQueryList != null)
			{
				this.m_optimizedSyncQueryList = query.OptimizedSyncQueryList;
				this.m_web = query.OptimizedSyncQueryList.ParentWeb;
				this.m_listID = query.OptimizedSyncQueryList.ID;
			}
			this.InitChangeCollection();
		}

		// Token: 0x0600BEA0 RID: 48800 RVA: 0x004D1A28 File Offset: 0x004CFC28
		private void ValidateChangeToken(SPChangeToken changeToken)
		{
			if (!(changeToken != null) || (changeToken.Scope == this.Scope && !(changeToken.ScopeId != this.ScopeId)))
			{
				return;
			}
			if (this.Scope != SPChangeCollection.CollectionScope.ContentDB && this.m_site != null && changeToken.Scope == SPChangeCollection.CollectionScope.ContentDB && changeToken.ScopeId == this.m_site.ContentDatabaseId)
			{
				return;
			}
			throw new SPException(SPResource.GetString("ChangeTokenIncorrectScope", new object[0]), -2130575173);
		}

		// Token: 0x0600BEA1 RID: 48801 RVA: 0x004D1AAC File Offset: 0x004CFCAC
		private int GetChanges(SPContentDatabase database, long maxCount = 0L)
		{
			SqlSession sqlSession;
			if (this.m_readOnlyIntent)
			{
				sqlSession = database.ReadOnlyIntentSqlSession;
			}
			else
			{
				sqlSession = database.SqlSession;
			}
			IListItemsProcessor listItemsProcessor = null;
			if (!database.SupportsItemLevelChangeLogQuery && (!string.IsNullOrEmpty(this.m_pathLike) || this.m_itemId > 0))
			{
				throw new NotSupportedException();
			}
			bool flag = this.m_bRequireTrimming && ((this.m_scope == SPChangeCollection.CollectionScope.List && !string.IsNullOrEmpty(this.m_pathLike)) || this.m_scope == SPChangeCollection.CollectionScope.Web);
			this.m_bSecurityTrimmed = flag;
			if (flag)
			{
				listItemsProcessor = CompMgrRoot.CreateInstance("Microsoft.SharePoint.Internal.Activities.ChangeItemsProcessor") as IListItemsProcessor;
			}
			using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyNoPermissionCheck, new SPNoCheckSecurableObject()))
			{
				Guid? guid = ((this.m_site == null) ? null : new Guid?(this.m_site.ID));
				Guid? guid2 = ((this.m_web == null) ? null : new Guid?(this.m_web.ID));
				Guid? guid3 = ((this.m_listID == Guid.Empty) ? null : new Guid?(this.m_listID));
				DateTime? dateTime = ((this.m_changeToken == null) ? null : ((this.m_changeToken.ChangeTime == SPChangeToken.InvalidChangeTime) ? null : new DateTime?(this.m_changeToken.ChangeTime)));
				long? num = ((this.m_changeToken == null) ? null : ((this.m_changeToken.ChangeNumber == SPChangeToken.InvalidChangeNumber) ? null : new long?(this.m_changeToken.ChangeNumber)));
				DateTime? dateTime2 = ((this.m_changeTokenEnd == null) ? null : ((this.m_changeTokenEnd.ChangeTime == SPChangeToken.InvalidChangeTime) ? null : new DateTime?(this.m_changeTokenEnd.ChangeTime)));
				long? num2 = ((this.m_changeTokenEnd == null) ? null : ((this.m_changeTokenEnd.ChangeNumber == SPChangeToken.InvalidChangeNumber) ? null : new long?(this.m_changeTokenEnd.ChangeNumber)));
				int? num3 = new int?(this.m_objectTypeMask);
				int? num4 = new int?(this.m_changeTypeMaskSQL);
				bool? flag2 = new bool?(this.m_ignoreStartTokenNotFoundError || (this.m_bTrackChangeTokenFromFuture && database.SupportsReturningActualChangeNumber));
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetChanges(guid, guid2, guid3, dateTime, num, dateTime2, num2, num3, num4, new long?(this.m_fetchLimit), flag2, (this.m_itemId <= 0) ? null : new int?(this.m_itemId), this.m_pathLike, new bool?(flag), new bool?(this.m_bLatestFirst), new bool?(false), new bool?(this.m_bRecursiveAll), new bool?(true), new bool?(this.m_optimizedSyncQueryList != null), new bool?(this.m_optimizedSyncQueryList != null && this.m_optimizedSyncQueryList.HasUniqueRoleAssignments), (this.m_optimizedSyncQueryList != null) ? new Guid?(this.m_optimizedSyncQueryList.SecurableObjectImpl.ScopeId) : null, new bool?(this.IncludeUserInfo)))
				{
					SqlParameterCollection parameters = spsqlCommand.Parameters;
					SPContentDatabase spcontentDatabase = ((this.m_db != null) ? this.m_db : ((this.m_site != null) ? this.m_site.ContentDatabase : null));
					if (!spcontentDatabase.SupportsGetListWnsSubscriptions && parameters.Contains("@ClearLastWnsMessageSentTime"))
					{
						parameters.RemoveAt("@ClearLastWnsMessageSentTime");
					}
					if (!spcontentDatabase.SupportsReturningActualChangeNumber && parameters.Contains("@bFixTokenValidation"))
					{
						parameters.RemoveAt("@bFixTokenValidation");
					}
					if (!spcontentDatabase.SupportsItemLevelChangeLogQuery)
					{
						if (parameters.Contains("@ItemId"))
						{
							parameters.RemoveAt("@ItemId");
						}
						if (parameters.Contains("@PathLike"))
						{
							parameters.RemoveAt("@PathLike");
						}
						if (parameters.Contains("@bReturnAcl"))
						{
							parameters.RemoveAt("@bReturnAcl");
						}
						if (parameters.Contains("@bLatestFirst"))
						{
							parameters.RemoveAt("@bLatestFirst");
						}
						this.m_bOutOfChanges = true;
					}
					else if (string.IsNullOrEmpty(this.m_pathLike) && parameters.Contains("@PathLike"))
					{
						parameters.RemoveAt("@PathLike");
					}
					if (!spcontentDatabase.SupportsChangeLogRecursiveAll && parameters.Contains("@bRecursiveAll"))
					{
						parameters.RemoveAt("@bRecursiveAll");
					}
					if (!spcontentDatabase.SupportsSyncOptimizedGetChanges)
					{
						if (parameters.Contains("@bSyncQuery"))
						{
							parameters.RemoveAt("@bSyncQuery");
						}
						if (parameters.Contains("@bListHasUniquePermissions"))
						{
							parameters.RemoveAt("@bListHasUniquePermissions");
						}
						if (parameters.Contains("@ListScopeId"))
						{
							parameters.RemoveAt("@ListScopeId");
						}
					}
					if (!spcontentDatabase.SupportsEventModifiedById && parameters.Contains("@bIncludeUserInfo"))
					{
						parameters.RemoveAt("@bIncludeUserInfo");
					}
					using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand, true))
					{
						if (sqlDataReader.Read())
						{
							DateTime dateTime3 = sqlDataReader.GetDateTime(0);
							long @int = sqlDataReader.GetInt64(1);
							if (this.m_rows == null)
							{
								this.m_changesReadTime = sqlDataReader.GetDateTime(2);
							}
							if (database.SupportsReturnActualChangeTokenForChanges && !sqlDataReader.IsDBNull(3) && !sqlDataReader.IsDBNull(4))
							{
								long int2 = sqlDataReader.GetInt64(3);
								DateTime dateTime4 = sqlDataReader.GetDateTime(4);
								this.m_actualChangeTokenEnd = new SPChangeToken(1, this.Scope, this.ScopeId, int2, dateTime4);
							}
							long num5 = -1L;
							if (database.SupportsReturningActualChangeNumber && !sqlDataReader.IsDBNull(5))
							{
								num5 = sqlDataReader.GetInt64(5);
							}
							if (!this.m_ignoreStartTokenNotFoundError && this.m_changeToken != null && ((this.m_changeToken.ChangeTime < dateTime3 && this.m_changeToken.ChangeTime != SPChangeToken.InvalidChangeTime) || (this.m_changeToken.ChangeNumber + 1L < @int && this.m_changeToken.ChangeNumber != SPChangeToken.InvalidChangeNumber)))
							{
								ULS.SendTraceTag(17306259U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ChangeToken is too early. ChangeTime={0}, ChangeNumber={1}, ChangeTimeFirst={2}, ChangeNumberFirst={3}", new object[]
								{
									this.m_changeToken.ChangeTime,
									this.m_changeToken.ChangeNumber,
									dateTime3,
									@int
								});
								throw new SPInvalidChangeTokenException(SPResource.GetString("ChangeTokenTooEarly", new object[0]), -2130575172, @int);
							}
							if (this.m_bTrackChangeTokenFromFuture && num5 != -1L && !this.m_ignoreStartTokenNotFoundError && this.m_changeToken != null && this.m_changeToken.ChangeNumber > num5 && this.m_changeToken.ChangeNumber != SPChangeToken.InvalidChangeNumber)
							{
								ULS.SendTraceTag(17306260U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ChangeToken is from the future. ChangeTime={0}, ChangeNumber={1}, ChangeNumberActual={2}", new object[]
								{
									this.m_changeToken.ChangeTime,
									this.m_changeToken.ChangeNumber,
									num5
								});
								throw new SPInvalidChangeTokenException(SPResource.GetString("ChangeTokenFromFuture", new object[0]), -2130575134, @int);
							}
							this.m_firstChangeInDatabase = new SPChangeToken(1, SPChangeCollection.CollectionScope.ContentDB, Guid.Empty, @int, dateTime3);
						}
						else
						{
							ULS.SendTraceTag(4257684U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ChangeToken [{0}] was not found or no changes are in the database. {1}", new object[]
							{
								(this.m_changeToken != null) ? this.m_changeToken.ToString() : "(NULL)",
								new StackTrace(1)
							});
							if (!this.m_ignoreStartTokenNotFoundError)
							{
								throw new SPException(SPResource.GetString("ChangeTokenTooEarly", new object[0]), -2130575172);
							}
						}
						if (this.m_rows == null)
						{
							this.m_rows = new ArrayList();
						}
						int num6 = 0;
						if (sqlDataReader.NextResult())
						{
							bool flag3 = false;
							while (sqlDataReader.Read())
							{
								object[] array = new object[sqlDataReader.FieldCount];
								this.m_row = array;
								sqlDataReader.GetValues(array);
								if (!flag || !this.SecurityTrimmed(array))
								{
									this.m_rows.Add(array);
									num6++;
									if (listItemsProcessor != null && flag && (int)array[(int)((UIntPtr)12)] == 1)
									{
										listItemsProcessor.AddToListItemIdsDict(new SPChangeCollection.SPChangeListItemRaw(array));
									}
									if (maxCount > 0L && (long)num6 >= maxCount)
									{
										break;
									}
								}
								else
								{
									flag3 = true;
								}
							}
							if (!flag3)
							{
								this.m_bOutOfChanges = true;
							}
						}
						else
						{
							this.m_bOutOfChanges = true;
						}
					}
				}
			}
			if (listItemsProcessor != null && flag)
			{
				listItemsProcessor.ProcessListItems(this.m_web, this.m_dictExtendedItemProperties, new Action<Dictionary<Guid, bool>>(this.TrimChangeItems));
			}
			if (this.m_rows != null)
			{
				return this.m_rows.Count;
			}
			return -1;
		}

		// Token: 0x0600BEA2 RID: 48802 RVA: 0x004D23E8 File Offset: 0x004D05E8
		[SuppressPoundPercentUnsafeRef(new string[] { "db2a2444-c301-4d70-a6df-38e7ac709538" })]
		private bool SecurityTrimmed(object[] row)
		{
			SPContentDatabase spcontentDatabase = ((this.m_db != null) ? this.m_db : ((this.m_site != null) ? this.m_site.ContentDatabase : null));
			if (!spcontentDatabase.SupportsItemLevelChangeLogQuery || this.m_web == null)
			{
				return true;
			}
			SPList splist = this.List;
			if (splist == null)
			{
				object obj = row[(int)((UIntPtr)4)];
				Guid guid = ((obj is Guid) ? ((Guid)obj) : Guid.Empty);
				if (guid != Guid.Empty)
				{
					this.m_web.Lists.IncludeRootFolder = true;
					this.m_web.Lists.Undirty();
					splist = this.m_web.Lists.GetListById(guid, false);
				}
			}
			if (splist == null)
			{
				return true;
			}
			object obj2 = row[(int)((UIntPtr)22)];
			if (obj2 == null || obj2 is DBNull)
			{
				return (int)row[(int)((UIntPtr)12)] != 2;
			}
			SPBasePermissions spbasePermissions = SPBasePermissions.OpenItems;
			if (splist.DraftVersionVisibility == DraftVisibilityType.Author)
			{
				spbasePermissions |= SPBasePermissions.EditListItems;
			}
			else if (splist.DraftVersionVisibility == DraftVisibilityType.Approver)
			{
				spbasePermissions |= SPBasePermissions.ApproveItems;
			}
			SPDocumentLibrary spdocumentLibrary = splist as SPDocumentLibrary;
			if (splist.IsPrivate || (spdocumentLibrary != null && spdocumentLibrary.IsCatalog))
			{
				spbasePermissions |= SPBasePermissions.ManageLists | SPBasePermissions.AddAndCustomizePages;
			}
			if (splist.Hidden || splist.NoCrawl || splist.RootFolderUrl.Equals(this.m_web.SiteAssetsLibraryUrl) || (spdocumentLibrary != null && spdocumentLibrary.IsCatalog))
			{
				return true;
			}
			if (splist.ReadSecurity != 1)
			{
				spbasePermissions |= SPBasePermissions.CancelCheckout;
			}
			SPBasePermissions effectiveRightsForAcl = this.m_web.Site.GetEffectiveRightsForAcl(new SPReusableAcl(0UL, obj2), this.m_web);
			return (effectiveRightsForAcl & spbasePermissions) != spbasePermissions;
		}

		// Token: 0x0600BEA3 RID: 48803 RVA: 0x004D258C File Offset: 0x004D078C
		internal void InitChangeCollection()
		{
			if (!this.m_fIsDirty)
			{
				return;
			}
			switch (this.m_scope)
			{
			case SPChangeCollection.CollectionScope.ContentDB:
				this.m_count = this.GetChanges(this.m_db, 0L);
				break;
			case SPChangeCollection.CollectionScope.Site:
				if (!SPUtility.IsCurrentUserPolicySiteAuditor(this.m_site))
				{
					bool readLocked = this.m_site.ReadLocked;
				}
				this.m_count = this.GetChanges(this.m_site.ContentDatabase, 0L);
				break;
			case SPChangeCollection.CollectionScope.Web:
			{
				string serverRelativeUrl = this.m_web.ServerRelativeUrl;
				this.m_count = this.GetChanges(this.m_site.ContentDatabase, 0L);
				break;
			}
			case SPChangeCollection.CollectionScope.List:
				this.m_count = 0;
				while ((long)this.m_count < this.m_fetchLimit)
				{
					if (this.m_bOutOfChanges)
					{
						break;
					}
					if (this.m_row != null)
					{
						this.m_changeToken = new SPChange(this, this.m_row).ChangeToken;
						this.m_row = null;
					}
					this.m_count = this.GetChanges(this.m_site.ContentDatabase, this.m_fetchLimit - (long)this.m_count);
				}
				break;
			default:
				this.m_count = -1;
				break;
			}
			this.m_fIsDirty = false;
		}

		// Token: 0x0600BEA4 RID: 48804 RVA: 0x004D26B6 File Offset: 0x004D08B6
		internal override object ItemAtIndex(int rowIndex)
		{
			return this[rowIndex];
		}

		// Token: 0x1700393A RID: 14650
		public SPChange this[int iIndex]
		{
			get
			{
				this.InitChangeCollection();
				if (iIndex < 0 || iIndex >= this.Count)
				{
					throw new ArgumentOutOfRangeException();
				}
				object[] array = (object[])this.m_rows[iIndex];
				int num = (int)array[(int)((UIntPtr)12)];
				if (num <= 256)
				{
					if (num <= 16)
					{
						switch (num)
						{
						case 1:
							return new SPChangeItem(this, this.m_rows, iIndex);
						case 2:
							return new SPChangeList(this, this.m_rows, iIndex);
						case 3:
							break;
						case 4:
							return new SPChangeWeb(this, this.m_rows, iIndex);
						default:
							if (num == 8)
							{
								return new SPChangeSite(this, this.m_rows, iIndex);
							}
							if (num == 16)
							{
								if (array[(int)((UIntPtr)5)] != DBNull.Value)
								{
									return new SPChangeItem(this, this.m_rows, iIndex);
								}
								return new SPChangeFile(this, this.m_rows, iIndex);
							}
							break;
						}
					}
					else if (num <= 64)
					{
						if (num == 32)
						{
							return new SPChangeFolder(this, this.m_rows, iIndex);
						}
						if (num == 64)
						{
							return new SPChangeAlert(this, this.m_rows, iIndex);
						}
					}
					else
					{
						if (num == 128)
						{
							return new SPChangeUser(this, this.m_rows, iIndex);
						}
						if (num == 256)
						{
							return new SPChangeGroup(this, this.m_rows, iIndex);
						}
					}
				}
				else if (num <= 2048)
				{
					if (num == 512)
					{
						return new SPChangeContentType(this, this.m_rows, iIndex);
					}
					if (num == 1024)
					{
						return new SPChangeField(this, this.m_rows, iIndex);
					}
					if (num == 2048)
					{
						return new SPChangeSecurityPolicy(this, this.m_rows, iIndex);
					}
				}
				else if (num <= 8192)
				{
					if (num == 4096)
					{
						return new SPChangeView(this, this.m_rows, iIndex);
					}
					if (num == 8192)
					{
						return new SPChangeFileFragment(this, this.m_rows, iIndex);
					}
				}
				else
				{
					if (num == 16384)
					{
						return new SPChangeSecurityPolicy(this, this.m_rows, iIndex);
					}
					if (num == 32768)
					{
						return new SPChangeDeletedSite(this, this.m_rows, iIndex);
					}
				}
				return new SPChange(this, this.m_rows, iIndex);
			}
		}

		// Token: 0x0600BEA6 RID: 48806 RVA: 0x004D28E3 File Offset: 0x004D0AE3
		internal override void Undirty()
		{
			this.InitChangeCollection();
		}

		// Token: 0x0600BEA7 RID: 48807 RVA: 0x004D28EB File Offset: 0x004D0AEB
		internal string GetListItemTitle(Guid uniqueId)
		{
			if (this.m_dictExtendedItemProperties.ContainsKey(uniqueId))
			{
				return this.m_dictExtendedItemProperties[uniqueId].Title;
			}
			return string.Empty;
		}

		// Token: 0x0600BEA8 RID: 48808 RVA: 0x004D2912 File Offset: 0x004D0B12
		internal SPContentTypeId GetListItemContentTypeId(Guid uniqueId)
		{
			if (this.m_dictExtendedItemProperties.ContainsKey(uniqueId))
			{
				return this.m_dictExtendedItemProperties[uniqueId].ContentTypeId;
			}
			return SPContentTypeId.Empty;
		}

		// Token: 0x0600BEA9 RID: 48809 RVA: 0x004D2939 File Offset: 0x004D0B39
		internal string GetListItemFileType(Guid uniqueId)
		{
			if (this.m_dictExtendedItemProperties.ContainsKey(uniqueId))
			{
				return this.m_dictExtendedItemProperties[uniqueId].FileType;
			}
			return string.Empty;
		}

		// Token: 0x0600BEAA RID: 48810 RVA: 0x004D2960 File Offset: 0x004D0B60
		internal SPFileSystemObjectType GetFileSystemObjectType(Guid uniqueId)
		{
			if (this.m_dictExtendedItemProperties.ContainsKey(uniqueId))
			{
				return this.m_dictExtendedItemProperties[uniqueId].FileSystemObjectType;
			}
			return SPFileSystemObjectType.Invalid;
		}

		// Token: 0x0600BEAB RID: 48811 RVA: 0x004D2983 File Offset: 0x004D0B83
		internal void AddExtendedItemProperties(Guid uniqueId, ExtendedItemProperties extItemProperties)
		{
			this.m_dictExtendedItemProperties.Add(uniqueId, extItemProperties);
		}

		// Token: 0x0600BEAC RID: 48812 RVA: 0x004D2994 File Offset: 0x004D0B94
		internal void TrimChangeItems(List<Guid> trimmedItemUniqueIds)
		{
			int count = this.m_count;
			for (int i = count - 1; i >= 0; i--)
			{
				object[] array = (object[])this.m_rows[i];
				if ((int)array[(int)((UIntPtr)12)] == 1 || (int)array[(int)((UIntPtr)12)] == 16)
				{
					Guid guid = (Guid)array[(int)((UIntPtr)6)];
					if (!trimmedItemUniqueIds.Contains(guid))
					{
						this.m_rows.RemoveAt(i);
						this.m_count--;
					}
				}
			}
		}

		// Token: 0x0600BEAD RID: 48813 RVA: 0x004D2A10 File Offset: 0x004D0C10
		private void TrimChangeItems(Dictionary<Guid, bool> trimmedItemUniqueIds)
		{
			int count = this.m_rows.Count;
			for (int i = count - 1; i >= 0; i--)
			{
				object[] array = (object[])this.m_rows[i];
				if ((int)array[(int)((UIntPtr)12)] == 1)
				{
					Guid guid = (Guid)array[(int)((UIntPtr)6)];
					if (!this.m_processedItems.Contains(guid))
					{
						if (!trimmedItemUniqueIds.ContainsKey(guid) || trimmedItemUniqueIds[guid])
						{
							this.m_rows.RemoveAt(i);
						}
						else
						{
							this.m_processedItems.Add(guid);
						}
					}
				}
			}
			ULS.SendTraceTag(20805640U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Items count before trimming is {0}, after trimming is {1}.", new object[]
			{
				count,
				this.m_rows.Count
			});
		}

		// Token: 0x0400701E RID: 28702
		private const int c_objectTypeMaskSecurity = 2432;

		// Token: 0x0400701F RID: 28703
		[Obsolete("Use SPChangeQuery.FetchLimit instead, or continue fetching until 0 changes are returned.")]
		public const int CountLimit = 1000;

		// Token: 0x04007020 RID: 28704
		internal const int InternalCountLimit = 1000;

		// Token: 0x04007021 RID: 28705
		internal const long MaxLimit = 2000L;

		// Token: 0x04007022 RID: 28706
		private SPContentDatabase m_db;

		// Token: 0x04007023 RID: 28707
		private SPSite m_site;

		// Token: 0x04007024 RID: 28708
		private SPWeb m_web;

		// Token: 0x04007025 RID: 28709
		private Guid m_listID = Guid.Empty;

		// Token: 0x04007026 RID: 28710
		private SPList m_list;

		// Token: 0x04007027 RID: 28711
		private SPChangeCollection.CollectionScope m_scope;

		// Token: 0x04007028 RID: 28712
		private SPChangeToken m_changeToken;

		// Token: 0x04007029 RID: 28713
		private SPChangeToken m_changeTokenEnd;

		// Token: 0x0400702A RID: 28714
		private SPChangeToken m_actualChangeTokenEnd;

		// Token: 0x0400702B RID: 28715
		private bool m_fIsDirty = true;

		// Token: 0x0400702C RID: 28716
		private int m_count;

		// Token: 0x0400702D RID: 28717
		private bool m_bOutOfChanges;

		// Token: 0x0400702E RID: 28718
		private bool m_bSecurityTrimmed;

		// Token: 0x0400702F RID: 28719
		private ArrayList m_rows;

		// Token: 0x04007030 RID: 28720
		private object[] m_row;

		// Token: 0x04007031 RID: 28721
		private int m_objectTypeMask = 65535;

		// Token: 0x04007032 RID: 28722
		private int m_changeTypeMaskSQL = -4096;

		// Token: 0x04007033 RID: 28723
		private long m_fetchLimit;

		// Token: 0x04007034 RID: 28724
		private SPChangeToken m_firstChangeInDatabase;

		// Token: 0x04007035 RID: 28725
		private bool m_ignoreStartTokenNotFoundError;

		// Token: 0x04007036 RID: 28726
		private DateTime m_changesReadTime = DateTime.MinValue;

		// Token: 0x04007037 RID: 28727
		private int m_itemId;

		// Token: 0x04007038 RID: 28728
		private SPListItem m_listItem;

		// Token: 0x04007039 RID: 28729
		private string m_pathLike;

		// Token: 0x0400703A RID: 28730
		private bool m_bLatestFirst;

		// Token: 0x0400703B RID: 28731
		private bool m_bRequireTrimming;

		// Token: 0x0400703C RID: 28732
		private bool m_bRecursiveAll;

		// Token: 0x0400703D RID: 28733
		private bool m_bTrackChangeTokenFromFuture;

		// Token: 0x0400703E RID: 28734
		private Dictionary<Guid, ExtendedItemProperties> m_dictExtendedItemProperties = new Dictionary<Guid, ExtendedItemProperties>();

		// Token: 0x0400703F RID: 28735
		private SPList m_optimizedSyncQueryList;

		// Token: 0x04007040 RID: 28736
		private bool m_listItemTrimmed;

		// Token: 0x04007041 RID: 28737
		private List<Guid> m_processedItems = new List<Guid>();

		// Token: 0x04007042 RID: 28738
		private bool m_includeUserInfo;

		// Token: 0x04007043 RID: 28739
		private bool m_readOnlyIntent;

		// Token: 0x020012E0 RID: 4832
		public enum CollectionScope
		{
			// Token: 0x04007045 RID: 28741
			ContentDB,
			// Token: 0x04007046 RID: 28742
			Site,
			// Token: 0x04007047 RID: 28743
			Web,
			// Token: 0x04007048 RID: 28744
			List
		}

		// Token: 0x020012E1 RID: 4833
		internal enum ChangeFields
		{
			// Token: 0x0400704A RID: 28746
			ChangeTime,
			// Token: 0x0400704B RID: 28747
			ChangeNumber,
			// Token: 0x0400704C RID: 28748
			SiteId,
			// Token: 0x0400704D RID: 28749
			WebId,
			// Token: 0x0400704E RID: 28750
			ListId,
			// Token: 0x0400704F RID: 28751
			ItemId,
			// Token: 0x04007050 RID: 28752
			DocId,
			// Token: 0x04007051 RID: 28753
			Guid0,
			// Token: 0x04007052 RID: 28754
			Int0,
			// Token: 0x04007053 RID: 28755
			ContentTypeId,
			// Token: 0x04007054 RID: 28756
			FullUrl,
			// Token: 0x04007055 RID: 28757
			ChangeType,
			// Token: 0x04007056 RID: 28758
			ObjectType,
			// Token: 0x04007057 RID: 28759
			LastModifiedTime,
			// Token: 0x04007058 RID: 28760
			Int1,
			// Token: 0x04007059 RID: 28761
			DocClientId,
			// Token: 0x0400705A RID: 28762
			Guid1,
			// Token: 0x0400705B RID: 28763
			TinyInt0,
			// Token: 0x0400705C RID: 28764
			ModifiedBy,
			// Token: 0x0400705D RID: 28765
			CorrelationId,
			// Token: 0x0400705E RID: 28766
			Text0,
			// Token: 0x0400705F RID: 28767
			OriginatorId,
			// Token: 0x04007060 RID: 28768
			Acl,
			// Token: 0x04007061 RID: 28769
			EditorEmailHint,
			// Token: 0x04007062 RID: 28770
			EditorLoginName,
			// Token: 0x04007063 RID: 28771
			ItemName,
			// Token: 0x04007064 RID: 28772
			Int2,
			// Token: 0x04007065 RID: 28773
			ModifiedById
		}

		// Token: 0x020012E2 RID: 4834
		[Flags]
		internal enum SPChangeObjectType
		{
			// Token: 0x04007067 RID: 28775
			Item = 1,
			// Token: 0x04007068 RID: 28776
			List = 2,
			// Token: 0x04007069 RID: 28777
			Web = 4,
			// Token: 0x0400706A RID: 28778
			Site = 8,
			// Token: 0x0400706B RID: 28779
			File = 16,
			// Token: 0x0400706C RID: 28780
			Folder = 32,
			// Token: 0x0400706D RID: 28781
			Alert = 64,
			// Token: 0x0400706E RID: 28782
			User = 128,
			// Token: 0x0400706F RID: 28783
			Group = 256,
			// Token: 0x04007070 RID: 28784
			ContentType = 512,
			// Token: 0x04007071 RID: 28785
			Field = 1024,
			// Token: 0x04007072 RID: 28786
			SecurityPolicy = 2048,
			// Token: 0x04007073 RID: 28787
			View = 4096,
			// Token: 0x04007074 RID: 28788
			FileFragment = 8192,
			// Token: 0x04007075 RID: 28789
			SecurityPolicyInternal = 16384,
			// Token: 0x04007076 RID: 28790
			DeletedSite = 32768,
			// Token: 0x04007077 RID: 28791
			All = 65535
		}

		// Token: 0x020012E3 RID: 4835
		[Flags]
		internal enum SPChangeTypeSQL
		{
			// Token: 0x04007079 RID: 28793
			Add = 4096,
			// Token: 0x0400707A RID: 28794
			Modify = 8192,
			// Token: 0x0400707B RID: 28795
			Delete = 16384,
			// Token: 0x0400707C RID: 28796
			Rename = 32768,
			// Token: 0x0400707D RID: 28797
			MoveInto = 65536,
			// Token: 0x0400707E RID: 28798
			Restore = 131072,
			// Token: 0x0400707F RID: 28799
			RoleAdd = 262144,
			// Token: 0x04007080 RID: 28800
			AssignmentAdd = 524288,
			// Token: 0x04007081 RID: 28801
			SystemModify = 1048576,
			// Token: 0x04007082 RID: 28802
			MemberAdd = 2097152,
			// Token: 0x04007083 RID: 28803
			MemberDelete = 4194304,
			// Token: 0x04007084 RID: 28804
			RoleDelete = 8388608,
			// Token: 0x04007085 RID: 28805
			RoleUpdate = 16777216,
			// Token: 0x04007086 RID: 28806
			AssignmentDelete = 33554432,
			// Token: 0x04007087 RID: 28807
			MoveAway = 67108864,
			// Token: 0x04007088 RID: 28808
			Moves = 67174400,
			// Token: 0x04007089 RID: 28809
			Navigation = 134217728,
			// Token: 0x0400708A RID: 28810
			ScopeAdd = 786432,
			// Token: 0x0400708B RID: 28811
			ScopeDelete = 41943040,
			// Token: 0x0400708C RID: 28812
			ListContentTypeAdd = 268435456,
			// Token: 0x0400708D RID: 28813
			ListContentTypeDelete = 536870912,
			// Token: 0x0400708E RID: 28814
			Dirty = 1073741824,
			// Token: 0x0400708F RID: 28815
			Activity = -2147483648,
			// Token: 0x04007090 RID: 28816
			All = -4096
		}

		// Token: 0x020012E4 RID: 4836
		[Flags]
		internal enum SPRoleChangeType
		{
			// Token: 0x04007092 RID: 28818
			Normal = 0,
			// Token: 0x04007093 RID: 28819
			ReInherit = 1,
			// Token: 0x04007094 RID: 28820
			UniqueRoleDefinition = 2,
			// Token: 0x04007095 RID: 28821
			UniqueAssignment = 4,
			// Token: 0x04007096 RID: 28822
			CopyRoleDefinition = 8,
			// Token: 0x04007097 RID: 28823
			CopyAssignment = 16
		}

		// Token: 0x020012E5 RID: 4837
		internal class SPChangeListItemRaw : IListItemRaw
		{
			// Token: 0x0600BEAE RID: 48814 RVA: 0x004D2AD8 File Offset: 0x004D0CD8
			public SPChangeListItemRaw(object[] row)
			{
				object obj = row[(int)((UIntPtr)5)];
				object obj2 = row[(int)((UIntPtr)6)];
				object obj3 = row[(int)((UIntPtr)4)];
				if (!(obj is DBNull) && !(obj2 is DBNull) && !(obj3 is DBNull))
				{
					this.m_itemId = (int)obj;
					this.m_uniqueId = (Guid)obj2;
					this.m_listId = (Guid)obj3;
				}
			}

			// Token: 0x1700393B RID: 14651
			// (get) Token: 0x0600BEAF RID: 48815 RVA: 0x004D2B53 File Offset: 0x004D0D53
			public int itemId
			{
				get
				{
					return this.m_itemId;
				}
			}

			// Token: 0x1700393C RID: 14652
			// (get) Token: 0x0600BEB0 RID: 48816 RVA: 0x004D2B5B File Offset: 0x004D0D5B
			public Guid uniqueId
			{
				get
				{
					return this.m_uniqueId;
				}
			}

			// Token: 0x1700393D RID: 14653
			// (get) Token: 0x0600BEB1 RID: 48817 RVA: 0x004D2B63 File Offset: 0x004D0D63
			public Guid listId
			{
				get
				{
					return this.m_listId;
				}
			}

			// Token: 0x04007098 RID: 28824
			private int m_itemId = -1;

			// Token: 0x04007099 RID: 28825
			private Guid m_uniqueId = Guid.Empty;

			// Token: 0x0400709A RID: 28826
			private Guid m_listId = Guid.Empty;
		}
	}
}
