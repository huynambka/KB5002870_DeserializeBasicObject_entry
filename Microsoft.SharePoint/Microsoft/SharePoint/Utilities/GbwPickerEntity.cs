using System;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02003512 RID: 13586
	internal class GbwPickerEntity : PickerEntity
	{
		// Token: 0x0601FA24 RID: 129572 RVA: 0x00AF9564 File Offset: 0x00AF7764
		public GbwPickerEntity()
		{
			base.IsResolved = false;
		}

		// Token: 0x0601FA25 RID: 129573 RVA: 0x00AF957C File Offset: 0x00AF777C
		public GbwPickerEntity(SPWeb web, int ID)
		{
			this.m_web = web;
			this.m_id = ID;
			SPUser user = this.GetUser(web, ID);
			if (user != null)
			{
				base.Description = user.Notes;
				base.DisplayText = ((this.Item["JobTitle"] == null) ? user.Name : (user.Name + " " + (string)this.Item["JobTitle"]));
				base.IsResolved = true;
				base.Key = user.LoginName;
				this.Id = user.ID;
				this.Type = GbwPickerEntityTypes.SPUser;
				return;
			}
			throw new ArgumentException();
		}

		// Token: 0x0601FA26 RID: 129574 RVA: 0x00AF962D File Offset: 0x00AF782D
		public GbwPickerEntity(string text, string desc, int ID, string key, GbwPickerEntityTypes type, bool resolved)
		{
			base.Description = desc;
			base.DisplayText = text;
			base.IsResolved = resolved;
			base.Key = key;
			this.Id = ID;
			this.Type = type;
		}

		// Token: 0x1700A2D9 RID: 41689
		// (get) Token: 0x0601FA27 RID: 129575 RVA: 0x00AF9669 File Offset: 0x00AF7869
		// (set) Token: 0x0601FA28 RID: 129576 RVA: 0x00AF9696 File Offset: 0x00AF7896
		public int Id
		{
			get
			{
				if (base.EntityData.ContainsKey(this.KeyId))
				{
					return (int)base.EntityData[this.KeyId];
				}
				return -1;
			}
			set
			{
				base.EntityData[this.KeyId] = value;
			}
		}

		// Token: 0x1700A2DA RID: 41690
		// (get) Token: 0x0601FA29 RID: 129577 RVA: 0x00AF96AF File Offset: 0x00AF78AF
		// (set) Token: 0x0601FA2A RID: 129578 RVA: 0x00AF96DC File Offset: 0x00AF78DC
		public GbwPickerEntityTypes Type
		{
			get
			{
				if (base.EntityData.ContainsKey(this.KeyType))
				{
					return (GbwPickerEntityTypes)base.EntityData[this.KeyType];
				}
				return GbwPickerEntityTypes.Invalid;
			}
			set
			{
				base.EntityData[this.KeyType] = value;
			}
		}

		// Token: 0x1700A2DB RID: 41691
		// (get) Token: 0x0601FA2B RID: 129579 RVA: 0x00AF96F5 File Offset: 0x00AF78F5
		public string KeyId
		{
			get
			{
				return "__EG_ID__";
			}
		}

		// Token: 0x1700A2DC RID: 41692
		// (get) Token: 0x0601FA2C RID: 129580 RVA: 0x00AF96FC File Offset: 0x00AF78FC
		public string KeyType
		{
			get
			{
				return "__EG_Type__";
			}
		}

		// Token: 0x1700A2DD RID: 41693
		// (get) Token: 0x0601FA2D RID: 129581 RVA: 0x00AF9704 File Offset: 0x00AF7904
		private SPListItem Item
		{
			get
			{
				if (this.m_web == null || this.m_id < 1)
				{
					return null;
				}
				SPList siteUserInfoList = this.m_web.SiteUserInfoList;
				return siteUserInfoList.GetItemById(this.m_id);
			}
		}

		// Token: 0x0601FA2E RID: 129582 RVA: 0x00AF9740 File Offset: 0x00AF7940
		protected SPUser GetUser(SPWeb web, int ID)
		{
			SPUser spuser = null;
			try
			{
				if (web == null)
				{
					throw new ArgumentNullException();
				}
				SPUserCollection siteUsers = web.SiteUsers;
				spuser = siteUsers.GetByID(ID);
			}
			catch (SPException)
			{
			}
			return spuser;
		}

		// Token: 0x04019E3D RID: 106045
		private SPWeb m_web;

		// Token: 0x04019E3E RID: 106046
		private int m_id = -1;
	}
}
