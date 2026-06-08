using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Internal.Activities;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000248 RID: 584
	internal sealed class SPActivityCollection : SPBaseCollection
	{
		// Token: 0x06001E67 RID: 7783 RVA: 0x001CF7DC File Offset: 0x001CD9DC
		public SPActivityCollection(SPFile file, SPActivityQuery query, string viewFields = null)
		{
			this.m_file = file;
			this.m_web = file.Web;
			this.m_listId = file.DocumentLibraryId;
			this.m_itemId = ((file.Item == null) ? 0 : file.Item.ID);
			this.m_viewFieldsItem = viewFields;
			this.m_scope = SPActivityCollection.ActivityQueryScope.Item;
			this.BuildCollection(query);
		}

		// Token: 0x06001E68 RID: 7784 RVA: 0x001CF874 File Offset: 0x001CDA74
		public SPActivityCollection(SPListItem item, SPActivityQuery query, string viewFields = null)
		{
			this.m_listItem = item;
			this.m_web = item.Web;
			this.m_listId = item.ParentList.ID;
			this.m_itemId = item.ID;
			this.m_viewFieldsItem = viewFields;
			if (!this.m_dictListItem.ContainsKey(item.UniqueId))
			{
				this.m_dictListItem.Add(item.UniqueId, item);
			}
			this.m_scope = SPActivityCollection.ActivityQueryScope.Item;
			if (!SPKillSwitch.IsActivated(SPActivityCollection.DocVersionsQueryKillSwitch_Id, "12/19/2017", "DocVersionsQueryKillSwitch"))
			{
				query.DocVersions = new Dictionary<Guid, int>();
				query.DocVersions.Add(item.UniqueId, SPActivityAccessor.DefaultVersion);
			}
			this.BuildCollection(query);
		}

		// Token: 0x06001E69 RID: 7785 RVA: 0x001CF95C File Offset: 0x001CDB5C
		public SPActivityCollection(SPFolder folder, SPActivityQuery query, string viewFields = null)
		{
			this.m_folder = folder;
			this.m_web = folder.ParentWeb;
			this.m_listId = folder.ParentListId;
			this.m_itemId = ((folder.Item != null) ? folder.Item.ID : 0);
			this.m_viewFieldsItem = viewFields;
			this.m_itemUniqueId = ((folder.Item != null) ? folder.Item.UniqueId : Guid.Empty);
			this.m_scope = SPActivityCollection.ActivityQueryScope.Folder;
			this.BuildCollection(query);
		}

		// Token: 0x06001E6A RID: 7786 RVA: 0x001CFA14 File Offset: 0x001CDC14
		public SPActivityCollection(SPList list, SPActivityQuery query, string viewFields = null, SPActivityCollection.ActivityQueryScope scope = SPActivityCollection.ActivityQueryScope.List, bool badgingOnly = false)
		{
			this.m_list = list;
			this.m_web = list.ParentWeb;
			this.m_listId = list.ID;
			this.m_viewFieldsItem = viewFields;
			this.m_scope = scope;
			this.m_badgingOnly = badgingOnly;
			this.BuildCollection(query);
		}

		// Token: 0x06001E6B RID: 7787 RVA: 0x001CFA98 File Offset: 0x001CDC98
		public SPActivityCollection(SPWeb web, SPActivityQuery query, string viewFields = null)
		{
			this.m_web = web;
			this.m_viewFieldsItem = viewFields;
			this.m_scope = SPActivityCollection.ActivityQueryScope.Web;
			this.BuildCollection(query);
		}

		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x06001E6C RID: 7788 RVA: 0x001CFAFA File Offset: 0x001CDCFA
		// (set) Token: 0x06001E6D RID: 7789 RVA: 0x001CFB02 File Offset: 0x001CDD02
		internal SPActivityQuery Query
		{
			get
			{
				return this.m_query;
			}
			set
			{
				this.m_query = value;
			}
		}

		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x06001E6E RID: 7790 RVA: 0x001CFB0B File Offset: 0x001CDD0B
		// (set) Token: 0x06001E6F RID: 7791 RVA: 0x001CFB13 File Offset: 0x001CDD13
		internal SPWeb Web
		{
			get
			{
				return this.m_web;
			}
			set
			{
				this.m_web = value;
			}
		}

		// Token: 0x17000752 RID: 1874
		public SPActivity this[int index]
		{
			get
			{
				this.InitCollection();
				if (index < 0 || index >= this.Count)
				{
					throw new ArgumentOutOfRangeException();
				}
				return this.m_rows[index];
			}
		}

		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x06001E71 RID: 7793 RVA: 0x001CFB43 File Offset: 0x001CDD43
		public override int Count
		{
			get
			{
				this.InitCollection();
				return this.m_rows.Count;
			}
		}

		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x06001E72 RID: 7794 RVA: 0x001CFB56 File Offset: 0x001CDD56
		public List<SPActivity> Rows
		{
			get
			{
				return this.m_rows;
			}
		}

		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x06001E73 RID: 7795 RVA: 0x001CFB5E File Offset: 0x001CDD5E
		internal override bool IsDirty
		{
			get
			{
				return this.m_fIsDirty;
			}
		}

		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x06001E74 RID: 7796 RVA: 0x001CFB66 File Offset: 0x001CDD66
		internal SPActivityToken LastActivityToken
		{
			get
			{
				return this.m_lastActivityToken;
			}
		}

		// Token: 0x17000757 RID: 1879
		// (get) Token: 0x06001E75 RID: 7797 RVA: 0x001CFB6E File Offset: 0x001CDD6E
		internal Dictionary<Guid, SPListItem> DictListItems
		{
			get
			{
				return this.m_dictListItem;
			}
		}

		// Token: 0x17000758 RID: 1880
		// (get) Token: 0x06001E76 RID: 7798 RVA: 0x001CFB76 File Offset: 0x001CDD76
		internal SPActivityCollection.ActivityQueryScope Scope
		{
			get
			{
				return this.m_scope;
			}
		}

		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x06001E77 RID: 7799 RVA: 0x001CFB7E File Offset: 0x001CDD7E
		internal ActivityResourceOutputLevel ResourceOutputLevel
		{
			get
			{
				return SPActivityCollection.OutputLevelFromScope(this.Scope);
			}
		}

		// Token: 0x06001E78 RID: 7800 RVA: 0x001CFB8B File Offset: 0x001CDD8B
		internal override object ItemAtIndex(int rowIndex)
		{
			return this[rowIndex];
		}

		// Token: 0x06001E79 RID: 7801 RVA: 0x001CFB94 File Offset: 0x001CDD94
		internal override void Undirty()
		{
			this.InitCollection();
		}

		// Token: 0x06001E7A RID: 7802 RVA: 0x001CFB9C File Offset: 0x001CDD9C
		internal void BuildCollection(SPActivityQuery query)
		{
			if (query == null)
			{
				throw new ArgumentNullException("query");
			}
			this.Query = query;
			this.InitCollection();
		}

		// Token: 0x06001E7B RID: 7803 RVA: 0x001CFBD4 File Offset: 0x001CDDD4
		internal void Remove(Guid uniqueId)
		{
			if (this.m_rows != null)
			{
				this.m_rows.RemoveAll((SPActivity _) => _.UniqueId == uniqueId);
			}
		}

		// Token: 0x06001E7C RID: 7804 RVA: 0x001CFC15 File Offset: 0x001CDE15
		internal void RemoveAt(int index)
		{
			if (this.m_rows != null)
			{
				this.m_rows.RemoveAt(index);
			}
		}

		// Token: 0x06001E7D RID: 7805 RVA: 0x001CFC2C File Offset: 0x001CDE2C
		internal static ActivityResourceOutputLevel OutputLevelFromScope(SPActivityCollection.ActivityQueryScope scope)
		{
			switch (scope)
			{
			case SPActivityCollection.ActivityQueryScope.Item:
				return ActivityResourceOutputLevel.Hide;
			case SPActivityCollection.ActivityQueryScope.Folder:
				return ActivityResourceOutputLevel.InList;
			case SPActivityCollection.ActivityQueryScope.List:
				return ActivityResourceOutputLevel.InList;
			case SPActivityCollection.ActivityQueryScope.Web:
				return ActivityResourceOutputLevel.Web;
			case SPActivityCollection.ActivityQueryScope.BadgeQuery:
				return ActivityResourceOutputLevel.Hide;
			default:
				ULS.SendTraceTag(23967384U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unknown scope");
				return ActivityResourceOutputLevel.Hide;
			}
		}

		// Token: 0x06001E7E RID: 7806 RVA: 0x001CFC78 File Offset: 0x001CDE78
		private void InitCollection()
		{
			if (!this.m_fIsDirty)
			{
				return;
			}
			if (this.Query.ForFileExtendedActivities)
			{
				this.DBFetchAndProcessFileExtendedActivities();
				this.FilterFileExtendedActivities();
				this.m_fIsDirty = false;
				return;
			}
			int fetchLimit = this.Query.FetchLimit;
			bool flag = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.LimitFolderActivities) && this.Query.IsFolderQuery;
			int num = ((this.m_query.RequireSecurityTrim && fetchLimit > 10) ? (10 * fetchLimit / 100) : 1);
			int num2 = this.Query.FetchLimit + num;
			if (num2 > 2000)
			{
				this.Query.FetchLimit = 2000;
			}
			else
			{
				this.Query.FetchLimit = num2;
			}
			int num3 = 0;
			int num4;
			SPActivityToken spactivityToken;
			SPActivityToken spactivityToken2;
			while (this.DBFetchAndProcess(out num4, out spactivityToken, out spactivityToken2) == 0 && num4 > 0 && num3 < 3 && !flag)
			{
				num3++;
				this.Query.Token = spactivityToken;
			}
			int count = this.m_rows.Count;
			if (count > fetchLimit)
			{
				this.m_lastActivityToken = this.m_rows[fetchLimit - 1].Token;
				this.m_rows.RemoveRange(fetchLimit, count - fetchLimit);
			}
			else if (num4 == this.Query.FetchLimit)
			{
				this.m_lastActivityToken = spactivityToken;
			}
			else if (this.m_lastActivityToken == null && spactivityToken2 != null)
			{
				this.m_lastActivityToken = spactivityToken2;
			}
			if (flag)
			{
				this.m_lastActivityToken = null;
			}
			this.m_fIsDirty = false;
		}

		// Token: 0x06001E7F RID: 7807 RVA: 0x001CFDE4 File Offset: 0x001CDFE4
		private int DBFetchAndProcess(out int preTrimCount, out SPActivityToken nextRoundToken, out SPActivityToken scanLimitToken)
		{
			SPActivityAccessor spactivityAccessor = new SPActivityAccessor(this.m_web, this.m_listId, this.m_itemId, this.Query);
			this.m_rows = spactivityAccessor.GetActivities();
			nextRoundToken = null;
			scanLimitToken = spactivityAccessor.ScanLimitToken;
			preTrimCount = this.m_rows.Count;
			if (preTrimCount > 0)
			{
				nextRoundToken = this.m_rows[preTrimCount - 1].Token;
			}
			if (this.m_query.RequireSecurityTrim)
			{
				this.ProcessActivities();
			}
			if (this.m_rows.Count == 0)
			{
				this.m_dictListItem.Clear();
			}
			return this.m_rows.Count;
		}

		// Token: 0x06001E80 RID: 7808 RVA: 0x001CFE84 File Offset: 0x001CE084
		private int DBFetchAndProcessFileExtendedActivities()
		{
			if (!this.Query.ForFileExtendedActivities)
			{
				throw new InvalidOperationException("The Query is not for File Extended activities");
			}
			SPActivityAccessor spactivityAccessor = new SPActivityAccessor(this.m_list, this.Query);
			this.m_rows = spactivityAccessor.GetFileExtendedActivities();
			if (this.m_query.RequireSecurityTrim)
			{
				this.ProcessActivities();
			}
			if (this.m_rows.Count == 0)
			{
				this.m_dictListItem.Clear();
			}
			return this.m_rows.Count;
		}

		// Token: 0x06001E81 RID: 7809 RVA: 0x001CFF4C File Offset: 0x001CE14C
		private void FilterFileExtendedActivities()
		{
			if (!this.m_badgingOnly)
			{
				return;
			}
			List<Guid> list = this.m_rows.Select<SPActivity, Guid>((SPActivity x) => x.UniqueId).Distinct<Guid>().ToList<Guid>();
			List<SPActivity> list2 = new List<SPActivity>();
			using (List<Guid>.Enumerator enumerator = list.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Guid itemUniqueId = enumerator.Current;
					IEnumerable<SPActivity> enumerable = this.m_rows.Where<SPActivity>((SPActivity a) => a.UniqueId == itemUniqueId);
					IEnumerable<SPActivity> enumerable2 = enumerable.Where<SPActivity>((SPActivity a) => a.ActivityTypes.Contains(SPActivityType.AddAtMention));
					if (enumerable2.Any<SPActivity>())
					{
						list2.AddRange(enumerable2.ToList<SPActivity>());
					}
					else
					{
						enumerable2 = enumerable.Where<SPActivity>((SPActivity a) => a.ActivityTypes.Contains(SPActivityType.AddComment));
						if (enumerable2.Any<SPActivity>())
						{
							list2.AddRange(enumerable2.ToList<SPActivity>());
						}
						else
						{
							enumerable2 = enumerable.Where<SPActivity>((SPActivity a) => a.ActivityTypes.Contains(SPActivityType.Edit));
							if (enumerable2.Any<SPActivity>())
							{
								list2.AddRange(enumerable2.ToList<SPActivity>());
							}
						}
					}
				}
			}
			this.m_rows = list2;
		}

		// Token: 0x06001E82 RID: 7810 RVA: 0x001D00C0 File Offset: 0x001CE2C0
		private void ProcessActivities()
		{
			IListItemsProcessor listItemsProcessor = CompMgrRoot.CreateInstance("Microsoft.SharePoint.Internal.Activities.ChangeItemsProcessor") as IListItemsProcessor;
			if (this.m_scope == SPActivityCollection.ActivityQueryScope.Web)
			{
				this.m_web.Lists.IncludeRootFolder = true;
				this.m_web.Lists.Undirty();
			}
			foreach (SPActivity spactivity in this.m_rows)
			{
				SPActivityAccessor.SPActivityObjectTypeSQL objectType = (SPActivityAccessor.SPActivityObjectTypeSQL)spactivity.ObjectType;
				if ((objectType.HasFlag(SPActivityAccessor.SPActivityObjectTypeSQL.Item) || objectType.HasFlag(SPActivityAccessor.SPActivityObjectTypeSQL.Folder)) && spactivity.ItemId != null)
				{
					SPList splist = this.m_list;
					if (this.m_scope != SPActivityCollection.ActivityQueryScope.List)
					{
						try
						{
							splist = this.m_web.Lists[spactivity.ListId];
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(21762578U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPActivityCollection:Failed to get SPList", new object[] { ex });
						}
					}
					if (splist != null)
					{
						SPDocumentLibrary spdocumentLibrary = splist as SPDocumentLibrary;
						if (this.m_scope != SPActivityCollection.ActivityQueryScope.Web || (!splist.Hidden && !splist.NoCrawl && !splist.RootFolderPath.DecodedUrl.Equals(this.m_web.SiteAssetsLibraryUrl) && (spdocumentLibrary == null || !spdocumentLibrary.IsCatalog)))
						{
							listItemsProcessor.AddToListItemDicts(new SPActivityCollection.SPActivityListItemRaw(spactivity));
						}
					}
				}
			}
			listItemsProcessor.ProcessListItems(this.m_web, new Action<Dictionary<string, bool>>(this.TrimActivityItems), this.m_dictListItem, this.m_viewFieldsItem);
		}

		// Token: 0x06001E83 RID: 7811 RVA: 0x001D0288 File Offset: 0x001CE488
		private void TrimActivityItems(Dictionary<string, bool> trimmedItemUniqueIds)
		{
			if (!SPKillSwitch.IsActivated(SPActivityCollection.ByPassTrimmingKillSwitch_Id, "02/19/2019", "ByPassTrimmingKillSwitch") && this.m_query.ByPassTrimming && this.DoesCurrentUserHaveMorePrivilege())
			{
				return;
			}
			int count = this.m_rows.Count;
			string text = ((!string.IsNullOrEmpty(this.m_query.PathLike)) ? (this.m_query.PathLike + '/') : null);
			for (int i = count - 1; i >= 0; i--)
			{
				SPActivity spactivity = this.m_rows[i];
				SPActivityAccessor.SPActivityObjectTypeSQL objectType = (SPActivityAccessor.SPActivityObjectTypeSQL)spactivity.ObjectType;
				if (objectType.HasFlag(SPActivityAccessor.SPActivityObjectTypeSQL.Folder) && (spactivity.ActivityTypesList.Contains(SPActivityType.MoveAwayChild) || spactivity.ActivityTypesList.Contains(SPActivityType.DeleteChildItem)) && spactivity.ItemId == null)
				{
					SPList splist = null;
					try
					{
						this.m_web.Lists.ListsForCurrentUser = true;
						splist = this.m_web.Lists[spactivity.ListId];
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(23457821U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "User has no permission to access the list", new object[] { ex });
					}
					if (splist == null)
					{
						this.m_rows.RemoveAt(i);
					}
				}
				else if (objectType.HasFlag(SPActivityAccessor.SPActivityObjectTypeSQL.Item) || objectType.HasFlag(SPActivityAccessor.SPActivityObjectTypeSQL.Folder))
				{
					Guid uniqueId = spactivity.UniqueId;
					string text2 = string.Format("{0},{1}", spactivity.ListId, spactivity.UniqueId);
					if (!this.m_processedItems.Contains(uniqueId))
					{
						if (!trimmedItemUniqueIds.ContainsKey(text2) || trimmedItemUniqueIds[text2])
						{
							this.m_rows.RemoveAt(i);
							goto IL_02E7;
						}
						this.m_processedItems.Add(uniqueId);
					}
					SPListItem splistItem = this.m_dictListItem[uniqueId];
					if (this.m_scope == SPActivityCollection.ActivityQueryScope.Folder && this.m_query.RecursiveAll)
					{
						string serverRelativeUrl = ActivityUtils.GetServerRelativeUrl(splistItem.Web, splistItem.Url);
						if (this.m_itemUniqueId != uniqueId && !string.IsNullOrEmpty(text) && !serverRelativeUrl.StartsWith(text))
						{
							this.m_rows.RemoveAt(i);
							goto IL_02E7;
						}
					}
					bool flag = spactivity.UIVersionVal != SPActivityAccessor.InvalidUIVersion && spactivity.UIVersionVal % SPListItem.MAX_MINORVERSION != 0;
					DraftVisibilityType draftVersionVisibility = splistItem.ParentList.DraftVersionVisibility;
					if (flag && draftVersionVisibility != DraftVisibilityType.Reader)
					{
						string text3 = splistItem["PermMask"].ToString().Remove(0, 2);
						SPBasePermissions spbasePermissions = (SPBasePermissions)ulong.Parse(text3, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
						if ((SPBasePermissions.ApproveItems & spbasePermissions) != SPBasePermissions.ApproveItems && !this.CurrentUserIsActivityAuthor(spactivity) && ((draftVersionVisibility == DraftVisibilityType.Approver && (SPBasePermissions.ApproveItems & spbasePermissions) != SPBasePermissions.ApproveItems) || (draftVersionVisibility == DraftVisibilityType.Author && (SPBasePermissions.EditListItems & spbasePermissions) != SPBasePermissions.EditListItems)))
						{
							this.m_rows.RemoveAt(i);
						}
					}
				}
				IL_02E7:;
			}
		}

		// Token: 0x06001E84 RID: 7812 RVA: 0x001D0598 File Offset: 0x001CE798
		private bool CurrentUserIsActivityAuthor(SPActivity activity)
		{
			return this.Web.CurrentUser != null && !this.Web.CurrentUser.IsShareByLinkGuestUser && activity.Actor.UserId == this.Web.CurrentUser.ID;
		}

		// Token: 0x06001E85 RID: 7813 RVA: 0x001D05D8 File Offset: 0x001CE7D8
		private bool DoesCurrentUserHaveMorePrivilege()
		{
			bool flag = false;
			if (this.Web != null)
			{
				SPUser currentUser = this.Web.CurrentUser;
				if (currentUser != null && (currentUser.IsSiteAdmin || currentUser.IsSiteAuditor))
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x04001502 RID: 5378
		private SPWeb m_web;

		// Token: 0x04001503 RID: 5379
		private SPList m_list;

		// Token: 0x04001504 RID: 5380
		private SPFile m_file;

		// Token: 0x04001505 RID: 5381
		private SPListItem m_listItem;

		// Token: 0x04001506 RID: 5382
		private SPFolder m_folder;

		// Token: 0x04001507 RID: 5383
		private Guid m_listId;

		// Token: 0x04001508 RID: 5384
		private int m_itemId;

		// Token: 0x04001509 RID: 5385
		private Dictionary<Guid, int> m_docVersions = new Dictionary<Guid, int>();

		// Token: 0x0400150A RID: 5386
		private SPActivityQuery m_query;

		// Token: 0x0400150B RID: 5387
		private bool m_badgingOnly;

		// Token: 0x0400150C RID: 5388
		private List<SPActivity> m_rows;

		// Token: 0x0400150D RID: 5389
		private bool m_fIsDirty = true;

		// Token: 0x0400150E RID: 5390
		private Dictionary<Guid, SPListItem> m_dictListItem = new Dictionary<Guid, SPListItem>();

		// Token: 0x0400150F RID: 5391
		private List<Guid> m_processedItems = new List<Guid>();

		// Token: 0x04001510 RID: 5392
		private SPActivityToken m_lastActivityToken;

		// Token: 0x04001511 RID: 5393
		private SPActivityCollection.ActivityQueryScope m_scope;

		// Token: 0x04001512 RID: 5394
		private string m_viewFieldsItem;

		// Token: 0x04001513 RID: 5395
		private Guid m_itemUniqueId = Guid.Empty;

		// Token: 0x04001514 RID: 5396
		private static readonly Guid DocVersionsQueryKillSwitch_Id = new Guid("C4F145FD-B5CD-44A2-BE57-FD1AE5A14D77");

		// Token: 0x04001515 RID: 5397
		private static readonly Guid ByPassTrimmingKillSwitch_Id = new Guid("79A83B8E-7A81-46F4-A7FB-8DE082FD4E1C");

		// Token: 0x02000249 RID: 585
		internal enum ActivityQueryScope
		{
			// Token: 0x0400151B RID: 5403
			Item,
			// Token: 0x0400151C RID: 5404
			Folder,
			// Token: 0x0400151D RID: 5405
			List,
			// Token: 0x0400151E RID: 5406
			Web,
			// Token: 0x0400151F RID: 5407
			BadgeQuery
		}

		// Token: 0x0200024B RID: 587
		internal class SPActivityListItemRaw : IListItemRaw
		{
			// Token: 0x06001E8E RID: 7822 RVA: 0x001D0634 File Offset: 0x001CE834
			public SPActivityListItemRaw(SPActivity activity)
			{
				object obj = activity.ItemId;
				object obj2 = activity.UniqueId;
				object obj3 = activity.ListId;
				if (activity.ItemId != null && !(activity.UniqueId is DBNull) && !(activity.ListId is DBNull))
				{
					this.m_itemId = (int)obj;
					this.m_uniqueId = (Guid)obj2;
					this.m_listId = (Guid)obj3;
				}
			}

			// Token: 0x1700075D RID: 1885
			// (get) Token: 0x06001E8F RID: 7823 RVA: 0x001D06E0 File Offset: 0x001CE8E0
			public int itemId
			{
				get
				{
					return this.m_itemId;
				}
			}

			// Token: 0x1700075E RID: 1886
			// (get) Token: 0x06001E90 RID: 7824 RVA: 0x001D06E8 File Offset: 0x001CE8E8
			public Guid uniqueId
			{
				get
				{
					return this.m_uniqueId;
				}
			}

			// Token: 0x1700075F RID: 1887
			// (get) Token: 0x06001E91 RID: 7825 RVA: 0x001D06F0 File Offset: 0x001CE8F0
			public Guid listId
			{
				get
				{
					return this.m_listId;
				}
			}

			// Token: 0x04001520 RID: 5408
			private int m_itemId = -1;

			// Token: 0x04001521 RID: 5409
			private Guid m_uniqueId = Guid.Empty;

			// Token: 0x04001522 RID: 5410
			private Guid m_listId = Guid.Empty;
		}
	}
}
