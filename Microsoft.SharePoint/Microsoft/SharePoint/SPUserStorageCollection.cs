using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint
{
	// Token: 0x020016F0 RID: 5872
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPUserStorageCollection : ReadOnlyCollectionBase
	{
		// Token: 0x0600EF49 RID: 61257 RVA: 0x005DDE8B File Offset: 0x005DC08B
		internal SPUserStorageCollection(SPWeb web, string serverRelativeUrl)
		{
			this.m_web = web;
			this.m_serverRelativeUrl = serverRelativeUrl;
		}

		// Token: 0x17004930 RID: 18736
		// (get) Token: 0x0600EF4A RID: 61258 RVA: 0x005DDEA1 File Offset: 0x005DC0A1
		internal string ServerRelativeUrl
		{
			get
			{
				return this.m_serverRelativeUrl;
			}
		}

		// Token: 0x17004931 RID: 18737
		// (get) Token: 0x0600EF4B RID: 61259 RVA: 0x005DDEA9 File Offset: 0x005DC0A9
		internal ArrayList UserStorageObjects
		{
			get
			{
				this.EnsureUserStorageData();
				return base.InnerList;
			}
		}

		// Token: 0x17004932 RID: 18738
		// (get) Token: 0x0600EF4C RID: 61260 RVA: 0x005DDEB7 File Offset: 0x005DC0B7
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17004933 RID: 18739
		// (get) Token: 0x0600EF4D RID: 61261 RVA: 0x005DDEBA File Offset: 0x005DC0BA
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17004934 RID: 18740
		public SPUserStorage this[int index]
		{
			get
			{
				return (SPUserStorage)this.UserStorageObjects[index];
			}
		}

		// Token: 0x0600EF4F RID: 61263 RVA: 0x005DDED0 File Offset: 0x005DC0D0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public new IEnumerator GetEnumerator()
		{
			this.EnsureUserStorageData();
			return base.GetEnumerator();
		}

		// Token: 0x0600EF50 RID: 61264 RVA: 0x005DDEDE File Offset: 0x005DC0DE
		private void EnsureUserStorageData()
		{
			if (!this.m_initialized)
			{
				this.AddUserStorageInfo();
				this.m_initialized = true;
			}
		}

		// Token: 0x17004935 RID: 18741
		// (get) Token: 0x0600EF51 RID: 61265 RVA: 0x005DDEF5 File Offset: 0x005DC0F5
		public new int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				this.EnsureUserStorageData();
				return base.Count;
			}
		}

		// Token: 0x0600EF52 RID: 61266 RVA: 0x005DDF04 File Offset: 0x005DC104
		public void CopyTo(SPUserStorage[] userStorageArray, int index)
		{
			if (userStorageArray == null)
			{
				throw new ArgumentNullException();
			}
			for (int i = 0; i < this.Count; i++)
			{
				userStorageArray.SetValue(this[i], index + i);
			}
		}

		// Token: 0x0600EF53 RID: 61267 RVA: 0x005DDF3C File Offset: 0x005DC13C
		private void AddUserStorageInfo()
		{
			string text;
			string text2;
			Utility.SplitUrl(this.ServerRelativeUrl, out text, out text2);
			uint num;
			object obj;
			this.m_web.Request.GetUserStorageInfo(this.m_web.Url, text, text2, out num, out obj);
			if (obj != null)
			{
				object[,] array = (object[,])obj;
				int num2 = 0;
				while ((long)num2 < (long)((ulong)num))
				{
					SPUserStorage spuserStorage = new SPUserStorage((long)array[2, num2], (string)array[1, num2], (int)array[0, num2]);
					base.InnerList.Add(spuserStorage);
					num2++;
				}
			}
		}

		// Token: 0x040095D3 RID: 38355
		private SPWeb m_web;

		// Token: 0x040095D4 RID: 38356
		private string m_serverRelativeUrl;

		// Token: 0x040095D5 RID: 38357
		private bool m_initialized;

		// Token: 0x020016F1 RID: 5873
		private enum Fields
		{
			// Token: 0x040095D7 RID: 38359
			UserId,
			// Token: 0x040095D8 RID: 38360
			UserName,
			// Token: 0x040095D9 RID: 38361
			Length
		}
	}
}
