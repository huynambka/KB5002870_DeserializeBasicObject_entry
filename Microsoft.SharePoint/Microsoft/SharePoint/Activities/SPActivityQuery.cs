using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000270 RID: 624
	internal sealed class SPActivityQuery
	{
		// Token: 0x06001F9D RID: 8093 RVA: 0x001D4830 File Offset: 0x001D2A30
		internal SPActivityQuery()
			: this(false, false)
		{
			this.m_token = null;
			this.m_bIsAscending = false;
		}

		// Token: 0x06001F9E RID: 8094 RVA: 0x001D4848 File Offset: 0x001D2A48
		internal SPActivityQuery(int userId, SPActivityToken token)
			: this(false, false)
		{
			this.m_userId = userId;
			this.m_token = token;
		}

		// Token: 0x06001F9F RID: 8095 RVA: 0x001D4860 File Offset: 0x001D2A60
		internal SPActivityQuery(Guid docId, int userId, SPActivityToken token)
			: this(false, false)
		{
			this.m_docVersions.Add(docId, SPActivityAccessor.DefaultVersion);
			this.m_userId = userId;
			this.m_token = token;
		}

		// Token: 0x06001FA0 RID: 8096 RVA: 0x001D488C File Offset: 0x001D2A8C
		internal SPActivityQuery(List<Guid> docIds, int userId, SPActivityToken token)
			: this(false, false)
		{
			foreach (Guid guid in docIds)
			{
				this.m_docVersions.Add(guid, SPActivityAccessor.DefaultVersion);
			}
			this.m_userId = userId;
			this.m_token = token;
		}

		// Token: 0x06001FA1 RID: 8097 RVA: 0x001D48FC File Offset: 0x001D2AFC
		internal SPActivityQuery(Dictionary<Guid, int> docVersions, int userId, SPActivityToken token)
			: this(false, false)
		{
			this.m_docVersions = docVersions;
			this.m_userId = userId;
			this.m_token = token;
		}

		// Token: 0x06001FA2 RID: 8098 RVA: 0x001D491C File Offset: 0x001D2B1C
		internal SPActivityQuery(bool AllObjectTypes, bool AllActivityTypes)
		{
			if (AllObjectTypes)
			{
				this.m_objectTypeMaskSQL = SPActivityAccessor.SPActivityObjectTypeSQL.All;
			}
			else
			{
				this.m_objectTypeMaskSQL = SPActivityAccessor.SPActivityObjectTypeSQL.None;
			}
			if (AllActivityTypes)
			{
				this.m_activityTypeMaskSQLExternal = SPActivityAccessor.SPActivityTypeSQLExternal.All;
				this.m_activityTypeMaskSQLInternal = SPActivityAccessor.SPActivityTypeSQLInternal.All;
			}
			else
			{
				this.m_activityTypeMaskSQLExternal = SPActivityAccessor.SPActivityTypeSQLExternal.None;
				this.m_activityTypeMaskSQLInternal = SPActivityAccessor.SPActivityTypeSQLInternal.None;
			}
			this.m_token = null;
		}

		// Token: 0x06001FA3 RID: 8099 RVA: 0x001D49AC File Offset: 0x001D2BAC
		internal static SPActivityQuery GetFileExtendedActivityQuery(List<Guid> docIds, int userId)
		{
			if (docIds.Count > 50)
			{
				throw SPUtility.GetStandardArgumentException("FileExtendedActivitiesDocIds");
			}
			return new SPActivityQuery(docIds, userId, null)
			{
				m_forFileExtendedActivities = true
			};
		}

		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x06001FA4 RID: 8100 RVA: 0x001D49DF File Offset: 0x001D2BDF
		// (set) Token: 0x06001FA5 RID: 8101 RVA: 0x001D49E7 File Offset: 0x001D2BE7
		internal ActivityToken Token
		{
			get
			{
				return this.m_token;
			}
			set
			{
				this.m_token = value;
			}
		}

		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x06001FA6 RID: 8102 RVA: 0x001D49F0 File Offset: 0x001D2BF0
		// (set) Token: 0x06001FA7 RID: 8103 RVA: 0x001D49F8 File Offset: 0x001D2BF8
		internal Dictionary<Guid, int> DocVersions
		{
			get
			{
				return this.m_docVersions;
			}
			set
			{
				this.m_docVersions = value;
			}
		}

		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x06001FA8 RID: 8104 RVA: 0x001D4A01 File Offset: 0x001D2C01
		// (set) Token: 0x06001FA9 RID: 8105 RVA: 0x001D4A09 File Offset: 0x001D2C09
		internal int UserId
		{
			get
			{
				return this.m_userId;
			}
			set
			{
				this.m_userId = value;
			}
		}

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x06001FAA RID: 8106 RVA: 0x001D4A12 File Offset: 0x001D2C12
		// (set) Token: 0x06001FAB RID: 8107 RVA: 0x001D4A1A File Offset: 0x001D2C1A
		internal SPActivityAccessor.SPActivityObjectTypeSQL ObjectTypeMaskSQL
		{
			get
			{
				return this.m_objectTypeMaskSQL;
			}
			set
			{
				this.m_objectTypeMaskSQL = value;
			}
		}

		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x06001FAC RID: 8108 RVA: 0x001D4A23 File Offset: 0x001D2C23
		// (set) Token: 0x06001FAD RID: 8109 RVA: 0x001D4A2B File Offset: 0x001D2C2B
		internal SPActivityAccessor.SPActivityTypeSQLInternal ActivityTypeMaskSQLInternal
		{
			get
			{
				return this.m_activityTypeMaskSQLInternal;
			}
			set
			{
				this.m_activityTypeMaskSQLInternal = value;
			}
		}

		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x06001FAE RID: 8110 RVA: 0x001D4A34 File Offset: 0x001D2C34
		// (set) Token: 0x06001FAF RID: 8111 RVA: 0x001D4A3C File Offset: 0x001D2C3C
		internal SPActivityAccessor.SPActivityTypeSQLExternal ActivityTypeMaskSQLExternal
		{
			get
			{
				return this.m_activityTypeMaskSQLExternal;
			}
			set
			{
				this.m_activityTypeMaskSQLExternal = value;
			}
		}

		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x06001FB0 RID: 8112 RVA: 0x001D4A48 File Offset: 0x001D2C48
		internal long ActivityIdStart
		{
			get
			{
				if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GetActivitiesFilterSupport))
				{
					long num = SPActivityAccessor.InvalidActivityId;
					if (this.Token != null && (long)this.Token.ActivityIdStart != SPActivityAccessor.InvalidActivityId && this.m_bIsAscending)
					{
						num = (long)this.Token.ActivityIdStart;
					}
					return num;
				}
				if (this.Token == null)
				{
					return SPActivityAccessor.InvalidActivityId;
				}
				return (long)this.Token.ActivityIdStart;
			}
		}

		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x06001FB1 RID: 8113 RVA: 0x001D4ACC File Offset: 0x001D2CCC
		internal long ActivityIdEnd
		{
			get
			{
				long num = SPActivityAccessor.InvalidActivityId;
				if (this.Token != null && (long)this.Token.ActivityIdStart != SPActivityAccessor.InvalidActivityId && !this.m_bIsAscending)
				{
					num = (long)this.Token.ActivityIdStart;
				}
				return num;
			}
		}

		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x06001FB2 RID: 8114 RVA: 0x001D4B18 File Offset: 0x001D2D18
		// (set) Token: 0x06001FB3 RID: 8115 RVA: 0x001D4B9A File Offset: 0x001D2D9A
		internal DateTime ActivityTimeStart
		{
			get
			{
				if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.GetActivitiesFilterSupport))
				{
					DateTime dateTime = SPActivityAccessor.InvalidActivityTime;
					if (this.Token != null && this.Token.ActivityTimeStart != SPActivityAccessor.InvalidActivityTime && this.m_bIsAscending)
					{
						dateTime = this.Token.ActivityTimeStart;
					}
					else
					{
						dateTime = this.m_activityTimeStart;
					}
					return dateTime;
				}
				if (this.Token == null)
				{
					return SPActivityAccessor.InvalidActivityTime;
				}
				return this.Token.ActivityTimeStart;
			}
			set
			{
				this.m_activityTimeStart = value;
			}
		}

		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x06001FB4 RID: 8116 RVA: 0x001D4BA4 File Offset: 0x001D2DA4
		// (set) Token: 0x06001FB5 RID: 8117 RVA: 0x001D4BF4 File Offset: 0x001D2DF4
		internal DateTime ActivityTimeEnd
		{
			get
			{
				DateTime dateTime = SPActivityAccessor.InvalidActivityTime;
				if (this.Token != null && this.Token.ActivityTimeStart != SPActivityAccessor.InvalidActivityTime && !this.m_bIsAscending)
				{
					dateTime = this.Token.ActivityTimeStart;
				}
				else
				{
					dateTime = this.m_activityTimeEnd;
				}
				return dateTime;
			}
			set
			{
				this.m_activityTimeEnd = value;
			}
		}

		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x06001FB6 RID: 8118 RVA: 0x001D4BFD File Offset: 0x001D2DFD
		// (set) Token: 0x06001FB7 RID: 8119 RVA: 0x001D4C05 File Offset: 0x001D2E05
		internal bool IsAscending
		{
			get
			{
				return this.m_bIsAscending;
			}
			set
			{
				this.m_bIsAscending = value;
			}
		}

		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x06001FB8 RID: 8120 RVA: 0x001D4C0E File Offset: 0x001D2E0E
		// (set) Token: 0x06001FB9 RID: 8121 RVA: 0x001D4C16 File Offset: 0x001D2E16
		internal string PathLike
		{
			get
			{
				return this.m_pathLike;
			}
			set
			{
				this.m_pathLike = value;
			}
		}

		// Token: 0x170007CC RID: 1996
		// (get) Token: 0x06001FBA RID: 8122 RVA: 0x001D4C1F File Offset: 0x001D2E1F
		// (set) Token: 0x06001FBB RID: 8123 RVA: 0x001D4C27 File Offset: 0x001D2E27
		internal bool RecursiveAll
		{
			get
			{
				return this.m_bRecursiveAll;
			}
			set
			{
				this.m_bRecursiveAll = value;
			}
		}

		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x06001FBC RID: 8124 RVA: 0x001D4C30 File Offset: 0x001D2E30
		// (set) Token: 0x06001FBD RID: 8125 RVA: 0x001D4C49 File Offset: 0x001D2E49
		internal bool File
		{
			get
			{
				return this.m_objectTypeMaskSQL.HasFlag(SPActivityAccessor.SPActivityObjectTypeSQL.File);
			}
			set
			{
				if (value)
				{
					this.m_objectTypeMaskSQL |= SPActivityAccessor.SPActivityObjectTypeSQL.File;
					return;
				}
				this.m_objectTypeMaskSQL &= ~SPActivityAccessor.SPActivityObjectTypeSQL.File;
			}
		}

		// Token: 0x170007CE RID: 1998
		// (get) Token: 0x06001FBE RID: 8126 RVA: 0x001D4C6D File Offset: 0x001D2E6D
		// (set) Token: 0x06001FBF RID: 8127 RVA: 0x001D4C85 File Offset: 0x001D2E85
		internal bool Item
		{
			get
			{
				return this.m_objectTypeMaskSQL.HasFlag(SPActivityAccessor.SPActivityObjectTypeSQL.Item);
			}
			set
			{
				if (value)
				{
					this.m_objectTypeMaskSQL |= SPActivityAccessor.SPActivityObjectTypeSQL.Item;
					return;
				}
				this.m_objectTypeMaskSQL &= ~SPActivityAccessor.SPActivityObjectTypeSQL.Item;
			}
		}

		// Token: 0x170007CF RID: 1999
		// (get) Token: 0x06001FC0 RID: 8128 RVA: 0x001D4CA8 File Offset: 0x001D2EA8
		// (set) Token: 0x06001FC1 RID: 8129 RVA: 0x001D4CC1 File Offset: 0x001D2EC1
		internal bool Folder
		{
			get
			{
				return this.m_objectTypeMaskSQL.HasFlag(SPActivityAccessor.SPActivityObjectTypeSQL.Folder);
			}
			set
			{
				if (value)
				{
					this.m_objectTypeMaskSQL |= SPActivityAccessor.SPActivityObjectTypeSQL.Folder;
					return;
				}
				this.m_objectTypeMaskSQL &= ~SPActivityAccessor.SPActivityObjectTypeSQL.Folder;
			}
		}

		// Token: 0x170007D0 RID: 2000
		// (get) Token: 0x06001FC2 RID: 8130 RVA: 0x001D4CE5 File Offset: 0x001D2EE5
		// (set) Token: 0x06001FC3 RID: 8131 RVA: 0x001D4CFE File Offset: 0x001D2EFE
		internal bool InternalAdd
		{
			get
			{
				return this.m_activityTypeMaskSQLInternal.HasFlag(SPActivityAccessor.SPActivityTypeSQLInternal.Add);
			}
			set
			{
				if (value)
				{
					this.m_activityTypeMaskSQLInternal |= SPActivityAccessor.SPActivityTypeSQLInternal.Add;
					return;
				}
				this.m_activityTypeMaskSQLInternal &= ~SPActivityAccessor.SPActivityTypeSQLInternal.Add;
			}
		}

		// Token: 0x170007D1 RID: 2001
		// (get) Token: 0x06001FC4 RID: 8132 RVA: 0x001D4D23 File Offset: 0x001D2F23
		// (set) Token: 0x06001FC5 RID: 8133 RVA: 0x001D4D3C File Offset: 0x001D2F3C
		internal bool InternalDeleteChildItem
		{
			get
			{
				return this.m_activityTypeMaskSQLInternal.HasFlag(SPActivityAccessor.SPActivityTypeSQLInternal.DeleteChildItem);
			}
			set
			{
				if (value)
				{
					this.m_activityTypeMaskSQLInternal |= SPActivityAccessor.SPActivityTypeSQLInternal.DeleteChildItem;
					return;
				}
				this.m_activityTypeMaskSQLInternal &= ~SPActivityAccessor.SPActivityTypeSQLInternal.DeleteChildItem;
			}
		}

		// Token: 0x170007D2 RID: 2002
		// (get) Token: 0x06001FC6 RID: 8134 RVA: 0x001D4D61 File Offset: 0x001D2F61
		// (set) Token: 0x06001FC7 RID: 8135 RVA: 0x001D4D7A File Offset: 0x001D2F7A
		internal bool InternalRename
		{
			get
			{
				return this.m_activityTypeMaskSQLInternal.HasFlag(SPActivityAccessor.SPActivityTypeSQLInternal.Rename);
			}
			set
			{
				if (value)
				{
					this.m_activityTypeMaskSQLInternal |= SPActivityAccessor.SPActivityTypeSQLInternal.Rename;
					return;
				}
				this.m_activityTypeMaskSQLInternal &= ~SPActivityAccessor.SPActivityTypeSQLInternal.Rename;
			}
		}

		// Token: 0x170007D3 RID: 2003
		// (get) Token: 0x06001FC8 RID: 8136 RVA: 0x001D4D9F File Offset: 0x001D2F9F
		// (set) Token: 0x06001FC9 RID: 8137 RVA: 0x001D4DB8 File Offset: 0x001D2FB8
		internal bool InternalEdit
		{
			get
			{
				return this.m_activityTypeMaskSQLInternal.HasFlag(SPActivityAccessor.SPActivityTypeSQLInternal.Edit);
			}
			set
			{
				if (value)
				{
					this.m_activityTypeMaskSQLInternal |= SPActivityAccessor.SPActivityTypeSQLInternal.Edit;
					return;
				}
				this.m_activityTypeMaskSQLInternal &= ~SPActivityAccessor.SPActivityTypeSQLInternal.Edit;
			}
		}

		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x06001FCA RID: 8138 RVA: 0x001D4DDD File Offset: 0x001D2FDD
		// (set) Token: 0x06001FCB RID: 8139 RVA: 0x001D4DF7 File Offset: 0x001D2FF7
		internal bool InternalChangeVersion
		{
			get
			{
				return this.m_activityTypeMaskSQLInternal.HasFlag(SPActivityAccessor.SPActivityTypeSQLInternal.ChangeVersion);
			}
			set
			{
				if (value)
				{
					this.m_activityTypeMaskSQLInternal |= SPActivityAccessor.SPActivityTypeSQLInternal.ChangeVersion;
					return;
				}
				this.m_activityTypeMaskSQLInternal &= ~SPActivityAccessor.SPActivityTypeSQLInternal.ChangeVersion;
			}
		}

		// Token: 0x170007D5 RID: 2005
		// (get) Token: 0x06001FCC RID: 8140 RVA: 0x001D4E1D File Offset: 0x001D301D
		// (set) Token: 0x06001FCD RID: 8141 RVA: 0x001D4E3D File Offset: 0x001D303D
		internal bool AddComment
		{
			get
			{
				return this.m_activityTypeMaskSQLExternal.HasFlag(SPActivityAccessor.SPActivityTypeSQLExternal.AddComment);
			}
			set
			{
				if (value)
				{
					this.m_activityTypeMaskSQLExternal |= SPActivityAccessor.SPActivityTypeSQLExternal.AddComment;
					return;
				}
				this.m_activityTypeMaskSQLExternal &= (SPActivityAccessor.SPActivityTypeSQLExternal)9223372036854775806L;
			}
		}

		// Token: 0x170007D6 RID: 2006
		// (get) Token: 0x06001FCE RID: 8142 RVA: 0x001D4E6F File Offset: 0x001D306F
		// (set) Token: 0x06001FCF RID: 8143 RVA: 0x001D4E8F File Offset: 0x001D308F
		internal bool AddAtMention
		{
			get
			{
				return this.m_activityTypeMaskSQLExternal.HasFlag(SPActivityAccessor.SPActivityTypeSQLExternal.AddAtMention);
			}
			set
			{
				if (value)
				{
					this.m_activityTypeMaskSQLExternal |= SPActivityAccessor.SPActivityTypeSQLExternal.AddAtMention;
					return;
				}
				this.m_activityTypeMaskSQLExternal &= (SPActivityAccessor.SPActivityTypeSQLExternal)9223372036854775805L;
			}
		}

		// Token: 0x170007D7 RID: 2007
		// (get) Token: 0x06001FD0 RID: 8144 RVA: 0x001D4EC1 File Offset: 0x001D30C1
		// (set) Token: 0x06001FD1 RID: 8145 RVA: 0x001D4EF7 File Offset: 0x001D30F7
		[DefaultValue(1000)]
		internal int FetchLimit
		{
			get
			{
				if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.LimitFolderActivities) && this.IsFolderQuery)
				{
					return Math.Min(this.m_fetchLimit, 12);
				}
				return this.m_fetchLimit;
			}
			set
			{
				if (value < 0 || value > 2000)
				{
					throw SPUtility.GetStandardArgumentException("FetchLimit");
				}
				if (value == 0)
				{
					this.m_fetchLimit = 1000;
					return;
				}
				this.m_fetchLimit = value;
			}
		}

		// Token: 0x170007D8 RID: 2008
		// (get) Token: 0x06001FD2 RID: 8146 RVA: 0x001D4F26 File Offset: 0x001D3126
		internal bool IsFolderQuery
		{
			get
			{
				return this.PathLike != null;
			}
		}

		// Token: 0x170007D9 RID: 2009
		// (get) Token: 0x06001FD3 RID: 8147 RVA: 0x001D4F34 File Offset: 0x001D3134
		// (set) Token: 0x06001FD4 RID: 8148 RVA: 0x001D4F3C File Offset: 0x001D313C
		internal bool RequireSecurityTrim { get; set; }

		// Token: 0x170007DA RID: 2010
		// (get) Token: 0x06001FD5 RID: 8149 RVA: 0x001D4F45 File Offset: 0x001D3145
		// (set) Token: 0x06001FD6 RID: 8150 RVA: 0x001D4F4D File Offset: 0x001D314D
		internal bool ByPassTrimming { get; set; }

		// Token: 0x170007DB RID: 2011
		// (get) Token: 0x06001FD7 RID: 8151 RVA: 0x001D4F56 File Offset: 0x001D3156
		internal bool ForFileExtendedActivities
		{
			get
			{
				return this.m_forFileExtendedActivities;
			}
		}

		// Token: 0x04001596 RID: 5526
		private const int MaxLimitFolder = 12;

		// Token: 0x04001597 RID: 5527
		private Dictionary<Guid, int> m_docVersions = new Dictionary<Guid, int>();

		// Token: 0x04001598 RID: 5528
		private int m_userId;

		// Token: 0x04001599 RID: 5529
		private SPActivityAccessor.SPActivityTypeSQLInternal m_activityTypeMaskSQLInternal;

		// Token: 0x0400159A RID: 5530
		private SPActivityAccessor.SPActivityTypeSQLExternal m_activityTypeMaskSQLExternal;

		// Token: 0x0400159B RID: 5531
		private SPActivityAccessor.SPActivityObjectTypeSQL m_objectTypeMaskSQL;

		// Token: 0x0400159C RID: 5532
		private int m_fetchLimit = 1000;

		// Token: 0x0400159D RID: 5533
		private string m_pathLike;

		// Token: 0x0400159E RID: 5534
		private bool m_bRecursiveAll;

		// Token: 0x0400159F RID: 5535
		private DateTime m_activityTimeStart = SPActivityAccessor.InvalidActivityTime;

		// Token: 0x040015A0 RID: 5536
		private DateTime m_activityTimeEnd = SPActivityAccessor.InvalidActivityTime;

		// Token: 0x040015A1 RID: 5537
		private bool m_bIsAscending;

		// Token: 0x040015A2 RID: 5538
		private bool m_forFileExtendedActivities;

		// Token: 0x040015A3 RID: 5539
		private ActivityToken m_token;
	}
}
