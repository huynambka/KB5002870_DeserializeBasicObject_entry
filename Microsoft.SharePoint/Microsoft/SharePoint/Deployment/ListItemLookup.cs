using System;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001773 RID: 6003
	internal class ListItemLookup : DeploymentLookupField
	{
		// Token: 0x0600F8BD RID: 63677 RVA: 0x00611710 File Offset: 0x0060F910
		internal ListItemLookup(Guid webId, Guid listId, int itemId, string fieldInternalName, Guid sourceLookupListId, int sourceLookupItemId, bool isUserLookup, string userLogin)
			: base(webId, sourceLookupListId, fieldInternalName)
		{
			this.ListId = listId;
			this.ItemId = itemId;
			this.LookupItemId = sourceLookupItemId;
			this.IsUserLookup = isUserLookup;
			this.UserLogin = userLogin;
		}

		// Token: 0x17004CDD RID: 19677
		// (get) Token: 0x0600F8BE RID: 63678 RVA: 0x00611743 File Offset: 0x0060F943
		// (set) Token: 0x0600F8BF RID: 63679 RVA: 0x0061174B File Offset: 0x0060F94B
		internal Guid ListId
		{
			get
			{
				return this.m_listId;
			}
			set
			{
				this.m_listId = value;
			}
		}

		// Token: 0x17004CDE RID: 19678
		// (get) Token: 0x0600F8C0 RID: 63680 RVA: 0x00611754 File Offset: 0x0060F954
		// (set) Token: 0x0600F8C1 RID: 63681 RVA: 0x0061175C File Offset: 0x0060F95C
		internal int ItemId
		{
			get
			{
				return this.m_itemId;
			}
			set
			{
				this.m_itemId = value;
			}
		}

		// Token: 0x17004CDF RID: 19679
		// (get) Token: 0x0600F8C2 RID: 63682 RVA: 0x00611765 File Offset: 0x0060F965
		// (set) Token: 0x0600F8C3 RID: 63683 RVA: 0x0061176D File Offset: 0x0060F96D
		internal int LookupItemId
		{
			get
			{
				return this.m_sourceLookupItemId;
			}
			set
			{
				this.m_sourceLookupItemId = value;
			}
		}

		// Token: 0x17004CE0 RID: 19680
		// (get) Token: 0x0600F8C4 RID: 63684 RVA: 0x00611776 File Offset: 0x0060F976
		// (set) Token: 0x0600F8C5 RID: 63685 RVA: 0x0061177E File Offset: 0x0060F97E
		internal bool IsUserLookup
		{
			get
			{
				return this.m_isUserLookup;
			}
			set
			{
				this.m_isUserLookup = value;
			}
		}

		// Token: 0x17004CE1 RID: 19681
		// (get) Token: 0x0600F8C6 RID: 63686 RVA: 0x00611787 File Offset: 0x0060F987
		// (set) Token: 0x0600F8C7 RID: 63687 RVA: 0x0061178F File Offset: 0x0060F98F
		internal string UserLogin
		{
			get
			{
				return this.m_userLogin;
			}
			set
			{
				this.m_userLogin = value;
			}
		}

		// Token: 0x17004CE2 RID: 19682
		// (get) Token: 0x0600F8C8 RID: 63688 RVA: 0x00611798 File Offset: 0x0060F998
		// (set) Token: 0x0600F8C9 RID: 63689 RVA: 0x006117A0 File Offset: 0x0060F9A0
		internal Guid LookupDocId
		{
			get
			{
				return this.m_lookupDocId;
			}
			set
			{
				this.m_lookupDocId = value;
			}
		}

		// Token: 0x04009A56 RID: 39510
		private Guid m_listId;

		// Token: 0x04009A57 RID: 39511
		private int m_itemId;

		// Token: 0x04009A58 RID: 39512
		private int m_sourceLookupItemId;

		// Token: 0x04009A59 RID: 39513
		private bool m_isUserLookup;

		// Token: 0x04009A5A RID: 39514
		private string m_userLogin;

		// Token: 0x04009A5B RID: 39515
		private Guid m_lookupDocId;
	}
}
