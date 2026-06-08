using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001690 RID: 5776
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPStorageMetricsItem
	{
		// Token: 0x170047CE RID: 18382
		// (get) Token: 0x0600EACA RID: 60106 RVA: 0x005BDEBC File Offset: 0x005BC0BC
		internal Guid Id
		{
			get
			{
				if (this.m_Id == Guid.Empty)
				{
					this.m_Id = new Guid((byte[])this.m_result.Items.Rows[this.m_row][1]);
				}
				return this.m_Id;
			}
		}

		// Token: 0x170047CF RID: 18383
		// (get) Token: 0x0600EACB RID: 60107 RVA: 0x005BDF14 File Offset: 0x005BC114
		internal Guid WebId
		{
			get
			{
				if (this.m_WebId == Guid.Empty)
				{
					this.m_WebId = new Guid((byte[])this.m_result.Items.Rows[this.m_row][0]);
				}
				return this.m_WebId;
			}
		}

		// Token: 0x170047D0 RID: 18384
		// (get) Token: 0x0600EACC RID: 60108 RVA: 0x005BDF6A File Offset: 0x005BC16A
		internal SPStorageMetricsItem.SPItemType Type
		{
			get
			{
				if (this.m_type == SPStorageMetricsItem.SPItemType.Invalid)
				{
					this.m_type = (SPStorageMetricsItem.SPItemType)((byte)this.m_result.Items.Rows[this.m_row][2]);
				}
				return this.m_type;
			}
		}

		// Token: 0x170047D1 RID: 18385
		// (get) Token: 0x0600EACD RID: 60109 RVA: 0x005BDFA8 File Offset: 0x005BC1A8
		internal string Url
		{
			get
			{
				if (this.m_url == null)
				{
					this.m_url = this.m_result.RootUrl;
					if (!this.IsParent)
					{
						if (!string.IsNullOrEmpty(this.m_result.RootUrl))
						{
							this.m_url += "/";
						}
						this.m_url += (string)this.m_result.Items.Rows[this.m_row][3];
					}
				}
				return this.m_url;
			}
		}

		// Token: 0x170047D2 RID: 18386
		// (get) Token: 0x0600EACE RID: 60110 RVA: 0x005BE03B File Offset: 0x005BC23B
		internal string DisplayName
		{
			get
			{
				if (this.m_displayName == null)
				{
					this.m_displayName = (string)this.m_result.Items.Rows[this.m_row][4];
				}
				return this.m_displayName;
			}
		}

		// Token: 0x170047D3 RID: 18387
		// (get) Token: 0x0600EACF RID: 60111 RVA: 0x005BE078 File Offset: 0x005BC278
		internal long? TotalSize
		{
			get
			{
				if (this.m_totalSize == null && !DBNull.Value.Equals(this.m_result.Items.Rows[this.m_row][5]))
				{
					this.m_totalSize = new long?((long)this.m_result.Items.Rows[this.m_row][5]);
				}
				return this.m_totalSize;
			}
		}

		// Token: 0x170047D4 RID: 18388
		// (get) Token: 0x0600EAD0 RID: 60112 RVA: 0x005BE0F8 File Offset: 0x005BC2F8
		internal DateTime LastModified
		{
			get
			{
				if (this.m_lastModified.Equals(DateTime.MinValue) && !DBNull.Value.Equals(this.m_result.Items.Rows[this.m_row][6]))
				{
					this.m_lastModified = DateTime.SpecifyKind(SPUtility.CreateDateTimeFromSqlString((string)this.m_result.Items.Rows[this.m_row][6]), DateTimeKind.Utc);
				}
				return this.m_lastModified;
			}
		}

		// Token: 0x170047D5 RID: 18389
		// (get) Token: 0x0600EAD1 RID: 60113 RVA: 0x005BE184 File Offset: 0x005BC384
		internal bool IsListItem
		{
			get
			{
				if (this.m_bIsListItem == null)
				{
					this.m_bIsListItem = new bool?(!DBNull.Value.Equals(this.m_result.Items.Rows[this.m_row][11]));
				}
				return this.m_bIsListItem.Value;
			}
		}

		// Token: 0x170047D6 RID: 18390
		// (get) Token: 0x0600EAD2 RID: 60114 RVA: 0x005BE1E3 File Offset: 0x005BC3E3
		internal bool IsParent
		{
			get
			{
				return this.m_row == 0;
			}
		}

		// Token: 0x170047D7 RID: 18391
		// (get) Token: 0x0600EAD3 RID: 60115 RVA: 0x005BE1F0 File Offset: 0x005BC3F0
		internal IEnumerable<KeyValuePair<string, string>> DisplayNames
		{
			get
			{
				List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
				char[] array = new char[] { '/' };
				string[] array2 = this.m_result.RootUrl.Split(array);
				string text = "";
				string text2 = null;
				for (int i = 0; i < array2.Length; i++)
				{
					text += ((i == 0) ? array2[i] : ("/" + array2[i]));
					if (!this.m_result.DisplayNames.TryGetValue(text, out text2))
					{
						text2 = array2[i];
					}
					list.Add(new KeyValuePair<string, string>(text, text2));
				}
				if (!this.IsParent)
				{
					list.Add(new KeyValuePair<string, string>(this.Url, this.DisplayName));
				}
				return list;
			}
		}

		// Token: 0x0600EAD4 RID: 60116 RVA: 0x005BE2A9 File Offset: 0x005BC4A9
		internal SPStorageMetricsItem(int row, SPStorageMetricsResult res)
		{
			this.m_row = row;
			this.m_result = res;
		}

		// Token: 0x04009391 RID: 37777
		private Guid m_Id = Guid.Empty;

		// Token: 0x04009392 RID: 37778
		private Guid m_WebId = Guid.Empty;

		// Token: 0x04009393 RID: 37779
		private SPStorageMetricsItem.SPItemType m_type = SPStorageMetricsItem.SPItemType.Invalid;

		// Token: 0x04009394 RID: 37780
		private string m_url;

		// Token: 0x04009395 RID: 37781
		private string m_displayName;

		// Token: 0x04009396 RID: 37782
		private long? m_totalSize;

		// Token: 0x04009397 RID: 37783
		private DateTime m_lastModified;

		// Token: 0x04009398 RID: 37784
		private bool? m_bIsListItem;

		// Token: 0x04009399 RID: 37785
		private int m_row;

		// Token: 0x0400939A RID: 37786
		private SPStorageMetricsResult m_result;

		// Token: 0x0400939B RID: 37787
		internal static Type[] StorageMetricsColumnTypes = new Type[]
		{
			typeof(byte[]),
			typeof(byte[]),
			typeof(byte),
			typeof(string),
			typeof(string),
			typeof(long),
			typeof(string),
			typeof(byte[]),
			typeof(byte[]),
			typeof(int),
			typeof(byte),
			typeof(long)
		};

		// Token: 0x02001691 RID: 5777
		internal enum SPItemType
		{
			// Token: 0x0400939D RID: 37789
			Invalid = -1,
			// Token: 0x0400939E RID: 37790
			File,
			// Token: 0x0400939F RID: 37791
			Folder,
			// Token: 0x040093A0 RID: 37792
			Web
		}

		// Token: 0x02001692 RID: 5778
		internal enum StorageMetricsColumns
		{
			// Token: 0x040093A2 RID: 37794
			WebID,
			// Token: 0x040093A3 RID: 37795
			ID,
			// Token: 0x040093A4 RID: 37796
			Type,
			// Token: 0x040093A5 RID: 37797
			Name,
			// Token: 0x040093A6 RID: 37798
			DisplayName,
			// Token: 0x040093A7 RID: 37799
			TotalSize,
			// Token: 0x040093A8 RID: 37800
			LastModified,
			// Token: 0x040093A9 RID: 37801
			Acl,
			// Token: 0x040093AA RID: 37802
			AnonymousPermMask,
			// Token: 0x040093AB RID: 37803
			DraftOwnerId,
			// Token: 0x040093AC RID: 37804
			Level,
			// Token: 0x040093AD RID: 37805
			ListFlags
		}
	}
}
