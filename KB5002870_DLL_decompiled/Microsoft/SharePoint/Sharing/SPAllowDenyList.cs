using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Sharing;

internal abstract class SPAllowDenyList
{
	private const string DomainNamePattern = "^[a-z0-9-]+$";

	private Dictionary<Guid, List<SPAllowDenyItem>> spCacheList = new Dictionary<Guid, List<SPAllowDenyItem>>();

	internal abstract SPAllowDenyItemType ListType { get; }

	internal Dictionary<Guid, List<SPAllowDenyItem>>.ValueCollection Values => spCacheList.Values;

	internal List<SPAllowDenyItem> this[Guid key] => spCacheList[key];

	internal object SyncRoot => this;

	public bool ContainsKey(Guid siteIdGuid)
	{
		return spCacheList.ContainsKey(siteIdGuid);
	}

	internal SPAllowDenyList Clone()
	{
		lock (SyncRoot)
		{
			SPAllowDenyList sPAllowDenyList = ((ListType != SPAllowDenyItemType.Allow) ? ((SPAllowDenyList)new SPDenyList()) : ((SPAllowDenyList)new SPAllowList()));
			foreach (Guid key in spCacheList.Keys)
			{
				List<SPAllowDenyItem> list = new List<SPAllowDenyItem>();
				foreach (SPAllowDenyItem item in spCacheList[key])
				{
					if (item == null || item.DomainName == null)
					{
						throw new SPException("item is null or domain name is null");
					}
					list.Add(new SPAllowDenyItem
					{
						SiteIdGuid = item.SiteIdGuid,
						DomainName = string.Copy(item.DomainName)
					});
				}
				sPAllowDenyList.Add(key, list);
			}
			return sPAllowDenyList;
		}
	}

	public void Clear()
	{
		lock (SyncRoot)
		{
			spCacheList.Clear();
		}
	}

	public void Remove(SPAllowDenyItem allowDenyItem)
	{
		lock (SyncRoot)
		{
			if (allowDenyItem == null)
			{
				throw new ArgumentNullException("allowDenyItem");
			}
			if (spCacheList.ContainsKey(allowDenyItem.SiteIdGuid))
			{
				spCacheList[allowDenyItem.SiteIdGuid].Remove(allowDenyItem);
				ULS.SendTraceTag(16798754u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Removing siteId {0}, domain name: {1} from list ", allowDenyItem.SiteIdGuid, allowDenyItem.DomainName);
			}
		}
	}

	public void Add(SPAllowDenyItem allowDenyItem)
	{
		lock (SyncRoot)
		{
			if (allowDenyItem == null)
			{
				throw new ArgumentNullException("allowDenyItem");
			}
			if (string.IsNullOrWhiteSpace(allowDenyItem.DomainName))
			{
				ULS.SendTraceTag(17127439u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Ignore adding siteId {0} with empty domain name since we don't allow empty domain.", allowDenyItem.SiteIdGuid);
				throw new SPException("Adding an empty domain name");
			}
			if (!IsValidDomainName(allowDenyItem.DomainName))
			{
				ULS.SendTraceTag(17410273u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "Ignore adding siteId {0} with invalid domain format {1}", allowDenyItem.SiteIdGuid, allowDenyItem.DomainName);
				throw new SPException("Formatting of this domain name is not valid.");
			}
			if (!spCacheList.ContainsKey(allowDenyItem.SiteIdGuid))
			{
				Add(allowDenyItem.SiteIdGuid, new List<SPAllowDenyItem>());
			}
			List<SPAllowDenyItem> list = spCacheList[allowDenyItem.SiteIdGuid];
			if (!list.Contains(allowDenyItem))
			{
				list.Add(allowDenyItem);
				ULS.SendTraceTag(16798755u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Verbose, "Adding siteId {0}, domain name: {1} to list ", allowDenyItem.SiteIdGuid, allowDenyItem.DomainName);
			}
		}
	}

	public bool Contains(SPAllowDenyItem allowDenyItem)
	{
		return spCacheList[allowDenyItem.SiteIdGuid].Contains(allowDenyItem);
	}

	public int Count()
	{
		int num = 0;
		foreach (List<SPAllowDenyItem> value in spCacheList.Values)
		{
			if (value != null)
			{
				num += value.Count;
			}
		}
		return num;
	}

	public List<SPAllowDenyItem> ToList()
	{
		List<SPAllowDenyItem> list = new List<SPAllowDenyItem>();
		foreach (List<SPAllowDenyItem> value in spCacheList.Values)
		{
			foreach (SPAllowDenyItem item in value)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private string ToString(Guid siteId)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (spCacheList != null && spCacheList.ContainsKey(siteId))
		{
			List<SPAllowDenyItem> list = spCacheList[siteId];
			if (list != null && list.Any())
			{
				bool flag = true;
				foreach (SPAllowDenyItem item in list)
				{
					if (flag)
					{
						flag = false;
						stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}", new object[1] { item.DomainName });
					}
					else
					{
						stringBuilder.AppendFormat(CultureInfo.InvariantCulture, ", {0}", new object[1] { item.DomainName });
					}
				}
			}
		}
		return stringBuilder.ToString();
	}

	public string TenantItemsToString()
	{
		return ToString(Guid.Empty);
	}

	private void Add(Guid guid, List<SPAllowDenyItem> items)
	{
		spCacheList.Add(guid, items);
	}

	private static bool IsValidDomainName(string domainName)
	{
		if (string.IsNullOrWhiteSpace(domainName))
		{
			return false;
		}
		string[] array = domainName.Split('.');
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
		bool flag2 = IsIdn(domainName);
		for (int i = num; i <= num2; i++)
		{
			if (flag2)
			{
				if (!IsValidIdnLabel(array[i]))
				{
					return false;
				}
			}
			else if (!IsValidLabel(array[i]))
			{
				return false;
			}
		}
		return true;
	}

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

	private static bool IsValidIdnLabel(string label)
	{
		if (label.Length == 0)
		{
			return false;
		}
		return true;
	}

	private static bool IsValidLabel(string label)
	{
		label = label.ToLower();
		if (label.Length == 0)
		{
			return false;
		}
		if (label[0] == '-' || label[label.Length - 1] == '-')
		{
			return false;
		}
		return Regex.IsMatch(label, "^[a-z0-9-]+$");
	}
}
