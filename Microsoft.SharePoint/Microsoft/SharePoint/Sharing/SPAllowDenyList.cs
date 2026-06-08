using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E74 RID: 7796
	internal abstract class SPAllowDenyList
	{
		// Token: 0x17005D2E RID: 23854
		// (get) Token: 0x060133CD RID: 78797
		internal abstract SPAllowDenyItemType ListType { get; }

		// Token: 0x17005D2F RID: 23855
		// (get) Token: 0x060133CE RID: 78798 RVA: 0x007637FB File Offset: 0x007619FB
		internal Dictionary<Guid, List<SPAllowDenyItem>>.ValueCollection Values
		{
			get
			{
				return this.spCacheList.Values;
			}
		}

		// Token: 0x17005D30 RID: 23856
		internal List<SPAllowDenyItem> this[Guid key]
		{
			get
			{
				return this.spCacheList[key];
			}
		}

		// Token: 0x17005D31 RID: 23857
		// (get) Token: 0x060133D0 RID: 78800 RVA: 0x00763816 File Offset: 0x00761A16
		internal object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x060133D1 RID: 78801 RVA: 0x00763819 File Offset: 0x00761A19
		public bool ContainsKey(Guid siteIdGuid)
		{
			return this.spCacheList.ContainsKey(siteIdGuid);
		}

		// Token: 0x060133D2 RID: 78802 RVA: 0x00763828 File Offset: 0x00761A28
		internal SPAllowDenyList Clone()
		{
			SPAllowDenyList spallowDenyList;
			lock (this.SyncRoot)
			{
				if (this.ListType == SPAllowDenyItemType.Allow)
				{
					spallowDenyList = new SPAllowList();
				}
				else
				{
					spallowDenyList = new SPDenyList();
				}
				foreach (Guid guid in this.spCacheList.Keys)
				{
					List<SPAllowDenyItem> list = new List<SPAllowDenyItem>();
					foreach (SPAllowDenyItem spallowDenyItem in this.spCacheList[guid])
					{
						if (spallowDenyItem == null || spallowDenyItem.DomainName == null)
						{
							throw new SPException("item is null or domain name is null");
						}
						list.Add(new SPAllowDenyItem
						{
							SiteIdGuid = spallowDenyItem.SiteIdGuid,
							DomainName = string.Copy(spallowDenyItem.DomainName)
						});
					}
					spallowDenyList.Add(guid, list);
				}
			}
			return spallowDenyList;
		}

		// Token: 0x060133D3 RID: 78803 RVA: 0x00763958 File Offset: 0x00761B58
		public void Clear()
		{
			lock (this.SyncRoot)
			{
				this.spCacheList.Clear();
			}
		}

		// Token: 0x060133D4 RID: 78804 RVA: 0x007639A0 File Offset: 0x00761BA0
		public void Remove(SPAllowDenyItem allowDenyItem)
		{
			lock (this.SyncRoot)
			{
				if (allowDenyItem == null)
				{
					throw new ArgumentNullException("allowDenyItem");
				}
				if (this.spCacheList.ContainsKey(allowDenyItem.SiteIdGuid))
				{
					this.spCacheList[allowDenyItem.SiteIdGuid].Remove(allowDenyItem);
					ULS.SendTraceTag(16798754U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Removing siteId {0}, domain name: {1} from list ", new object[] { allowDenyItem.SiteIdGuid, allowDenyItem.DomainName });
				}
			}
		}

		// Token: 0x060133D5 RID: 78805 RVA: 0x00763A48 File Offset: 0x00761C48
		public void Add(SPAllowDenyItem allowDenyItem)
		{
			lock (this.SyncRoot)
			{
				if (allowDenyItem == null)
				{
					throw new ArgumentNullException("allowDenyItem");
				}
				if (string.IsNullOrWhiteSpace(allowDenyItem.DomainName))
				{
					ULS.SendTraceTag(17127439U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Ignore adding siteId {0} with empty domain name since we don't allow empty domain.", new object[] { allowDenyItem.SiteIdGuid });
					throw new SPException("Adding an empty domain name");
				}
				if (!SPAllowDenyList.IsValidDomainName(allowDenyItem.DomainName))
				{
					ULS.SendTraceTag(17410273U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Ignore adding siteId {0} with invalid domain format {1}", new object[] { allowDenyItem.SiteIdGuid, allowDenyItem.DomainName });
					throw new SPException("Formatting of this domain name is not valid.");
				}
				if (!this.spCacheList.ContainsKey(allowDenyItem.SiteIdGuid))
				{
					this.Add(allowDenyItem.SiteIdGuid, new List<SPAllowDenyItem>());
				}
				List<SPAllowDenyItem> list = this.spCacheList[allowDenyItem.SiteIdGuid];
				if (!list.Contains(allowDenyItem))
				{
					list.Add(allowDenyItem);
					ULS.SendTraceTag(16798755U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Adding siteId {0}, domain name: {1} to list ", new object[] { allowDenyItem.SiteIdGuid, allowDenyItem.DomainName });
				}
			}
		}

		// Token: 0x060133D6 RID: 78806 RVA: 0x00763BB0 File Offset: 0x00761DB0
		public bool Contains(SPAllowDenyItem allowDenyItem)
		{
			return this.spCacheList[allowDenyItem.SiteIdGuid].Contains(allowDenyItem);
		}

		// Token: 0x060133D7 RID: 78807 RVA: 0x00763BCC File Offset: 0x00761DCC
		public int Count()
		{
			int num = 0;
			foreach (List<SPAllowDenyItem> list in this.spCacheList.Values)
			{
				if (list != null)
				{
					num += list.Count;
				}
			}
			return num;
		}

		// Token: 0x060133D8 RID: 78808 RVA: 0x00763C2C File Offset: 0x00761E2C
		public List<SPAllowDenyItem> ToList()
		{
			List<SPAllowDenyItem> list = new List<SPAllowDenyItem>();
			foreach (List<SPAllowDenyItem> list2 in this.spCacheList.Values)
			{
				foreach (SPAllowDenyItem spallowDenyItem in list2)
				{
					list.Add(spallowDenyItem);
				}
			}
			return list;
		}

		// Token: 0x060133D9 RID: 78809 RVA: 0x00763CC4 File Offset: 0x00761EC4
		private string ToString(Guid siteId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (this.spCacheList != null && this.spCacheList.ContainsKey(siteId))
			{
				List<SPAllowDenyItem> list = this.spCacheList[siteId];
				if (list != null && list.Any<SPAllowDenyItem>())
				{
					bool flag = true;
					foreach (SPAllowDenyItem spallowDenyItem in list)
					{
						if (flag)
						{
							flag = false;
							stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}", new object[] { spallowDenyItem.DomainName });
						}
						else
						{
							stringBuilder.AppendFormat(CultureInfo.InvariantCulture, ", {0}", new object[] { spallowDenyItem.DomainName });
						}
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060133DA RID: 78810 RVA: 0x00763DA4 File Offset: 0x00761FA4
		public string TenantItemsToString()
		{
			return this.ToString(Guid.Empty);
		}

		// Token: 0x060133DB RID: 78811 RVA: 0x00763DB1 File Offset: 0x00761FB1
		private void Add(Guid guid, List<SPAllowDenyItem> items)
		{
			this.spCacheList.Add(guid, items);
		}

		// Token: 0x060133DC RID: 78812 RVA: 0x00763DC0 File Offset: 0x00761FC0
		private static bool IsValidDomainName(string domainName)
		{
			if (string.IsNullOrWhiteSpace(domainName))
			{
				return false;
			}
			string[] array = domainName.Split(new char[] { '.' });
			if (array.Length < 2)
			{
				return false;
			}
			int num = 0;
			int num2 = array.Length - 1;
			bool flag = false;
			if (array[num] == "*")
			{
				num++;
				flag = true;
			}
			if (array[num2] == "*")
			{
				if (flag)
				{
					return false;
				}
				num2--;
			}
			bool flag2 = SPAllowDenyList.IsIdn(domainName);
			for (int i = num; i <= num2; i++)
			{
				if (flag2)
				{
					if (!SPAllowDenyList.IsValidIdnLabel(array[i]))
					{
						return false;
					}
				}
				else if (!SPAllowDenyList.IsValidLabel(array[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060133DD RID: 78813 RVA: 0x00763E64 File Offset: 0x00762064
		private static bool IsIdn(string domainName)
		{
			char[] array = domainName.ToCharArray();
			for (int i = 0; i < domainName.Length; i++)
			{
				if (array[i] >= '\u007f')
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060133DE RID: 78814 RVA: 0x00763E93 File Offset: 0x00762093
		private static bool IsValidIdnLabel(string label)
		{
			return label.Length != 0;
		}

		// Token: 0x060133DF RID: 78815 RVA: 0x00763EA0 File Offset: 0x007620A0
		private static bool IsValidLabel(string label)
		{
			label = label.ToLower();
			return label.Length != 0 && label[0] != '-' && label[label.Length - 1] != '-' && Regex.IsMatch(label, "^[a-z0-9-]+$");
		}

		// Token: 0x0400C910 RID: 51472
		private const string DomainNamePattern = "^[a-z0-9-]+$";

		// Token: 0x0400C911 RID: 51473
		private Dictionary<Guid, List<SPAllowDenyItem>> spCacheList = new Dictionary<Guid, List<SPAllowDenyItem>>();
	}
}
