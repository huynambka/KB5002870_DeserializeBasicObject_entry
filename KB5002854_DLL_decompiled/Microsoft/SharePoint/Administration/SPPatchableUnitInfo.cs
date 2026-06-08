using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("C30699BA-D633-4C0b-B515-B0FB4F43990F")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPPatchableUnitInfo
{
	private Dictionary<string, SPProduct> m_parents = new Dictionary<string, SPProduct>();

	private SPProductVersions m_root;

	private string m_unitId;

	private string m_unitName;

	private Dictionary<string, SPServerProductInfo> m_whereIAm = new Dictionary<string, SPServerProductInfo>();

	private Dictionary<string, int> m_flags = new Dictionary<string, int>();

	private SPPatchInfo m_latestPatch;

	private Dictionary<string, SPPatchInfo> m_patches = new Dictionary<string, SPPatchInfo>();

	private List<SPPatchInfo> m_patchesByVersion;

	private List<SPServerProductInfo> m_serverList;

	public string Id => m_unitId;

	public string DisplayName => m_unitName;

	internal bool RequiredOnAllServers
	{
		get
		{
			using (Dictionary<string, int>.ValueCollection.Enumerator enumerator = m_flags.Values.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					int current = enumerator.Current;
					return 0 != (current & 1);
				}
			}
			return false;
		}
	}

	public List<SPServerProductInfo> Servers
	{
		get
		{
			if (m_serverList != null)
			{
				return m_serverList;
			}
			m_serverList = new List<SPServerProductInfo>();
			foreach (SPServerProductInfo value in m_whereIAm.Values)
			{
				m_serverList.Add(value);
			}
			return m_serverList;
		}
	}

	public List<SPServerProductInfo> ServersMissingThis
	{
		get
		{
			List<SPServerProductInfo> list = null;
			SPProductVersions root = m_root;
			foreach (SPServerProductInfo item in root.ServerInformation)
			{
				if (!InstalledOnServer(item.ServerId))
				{
					if (list == null)
					{
						list = new List<SPServerProductInfo>();
					}
					list.Add(item);
				}
			}
			return list;
		}
	}

	public SPPatchInfo LatestPatch => m_latestPatch;

	public List<SPPatchInfo> Patches
	{
		get
		{
			List<SPPatchInfo> list = new List<SPPatchInfo>();
			foreach (SPPatchInfo value in m_patches.Values)
			{
				list.Add(value);
			}
			return list;
		}
	}

	public List<SPPatchInfo> PatchesByVersion
	{
		get
		{
			if (m_patchesByVersion != null)
			{
				return m_patchesByVersion;
			}
			m_patchesByVersion = new List<SPPatchInfo>();
			int num = 4;
			char[] separator = new char[1] { '.' };
			foreach (SPPatchInfo value in m_patches.Values)
			{
				string text = value.Version.ToString();
				string[] array = text.Split(separator);
				string[] array2 = array;
				foreach (string text2 in array2)
				{
					int length = text2.Length;
					if (length > num)
					{
						num = length;
					}
				}
			}
			num++;
			Dictionary<string, SPPatchInfo> dictionary = new Dictionary<string, SPPatchInfo>();
			List<string> list = new List<string>();
			foreach (SPPatchInfo value2 in m_patches.Values)
			{
				string text3 = value2.Version.ToString();
				string[] array3 = text3.Split(separator);
				string text4 = "";
				string[] array4 = array3;
				foreach (string text5 in array4)
				{
					text4 += text5.PadLeft(num, '0');
				}
				while (dictionary.ContainsKey(text4))
				{
					text4 += "x";
				}
				list.Add(text4);
				dictionary.Add(text4, value2);
			}
			list.Sort();
			foreach (string item in list)
			{
				m_patchesByVersion.Add(dictionary[item]);
			}
			return m_patchesByVersion;
		}
	}

	internal List<SPProduct> Parents
	{
		get
		{
			List<SPProduct> list = new List<SPProduct>();
			foreach (SPProduct value in m_parents.Values)
			{
				list.Add(value);
			}
			return list;
		}
	}

	internal SPProductVersions Root => m_root;

	internal SPPatchableUnitInfo(SPProduct parent, string unitId)
	{
		m_parents[parent.ProductName] = parent;
		if (parent.Parent != null)
		{
			m_root = parent.Parent;
		}
		m_unitId = unitId;
	}

	internal int GetFlags(Guid serverId)
	{
		return m_flags[serverId.ToString()];
	}

	internal bool InstalledOnServer(Guid serverId)
	{
		return m_whereIAm.ContainsKey(serverId.ToString());
	}

	public SPPatchInfo LatestPatchOnServer(Guid serverId)
	{
		SPPatchInfo sPPatchInfo = null;
		foreach (SPPatchInfo value in m_patches.Values)
		{
			if (value.InstalledOnServer(serverId))
			{
				sPPatchInfo = SPPatchInfo.LatestPatch(sPPatchInfo, value);
			}
		}
		return sPPatchInfo;
	}

	public Version BaseVersionOnServer(Guid serverId)
	{
		foreach (SPPatchInfo value in m_patches.Values)
		{
			if (value.InstalledOnServer(serverId))
			{
				int flags = value.GetFlags(serverId);
				if ((flags & 8) == 0)
				{
					return value.Version;
				}
			}
		}
		return null;
	}

	public SPServerProductInfo.StatusType GetStatus(string serverName)
	{
		List<SPPatchInfo> missingPatches = GetMissingPatches(serverName);
		if (missingPatches == null || missingPatches.Count == 0)
		{
			return SPServerProductInfo.StatusType.NoActionRequired;
		}
		return SPServerProductInfo.StatusType.InstallRequired;
	}

	public List<SPPatchInfo> GetMissingPatches(string serverName)
	{
		SPProductVersions root = m_root;
		SPServerProductInfo serverProductInfoByName = root.GetServerProductInfoByName(serverName);
		if (serverProductInfoByName == null)
		{
			throw new InvalidOperationException(SPResource.GetString("ServerNotFound", serverName));
		}
		List<SPPatchInfo> list = new List<SPPatchInfo>();
		foreach (SPPatchInfo value in m_patches.Values)
		{
			if (!value.SupersededOnAnyServer && !value.InstalledOnServer(serverProductInfoByName.ServerId) && !value.SupersededByBaseVersion(serverProductInfoByName.ServerId))
			{
				list.Add(value);
			}
		}
		return list;
	}

	public SPPatchInfo GetPatchInfo(string patch)
	{
		if (!m_patches.ContainsKey(patch))
		{
			return null;
		}
		return m_patches[patch];
	}

	private int PatchableUnitOnlyFlags(int allFlags)
	{
		int num = 30;
		return allFlags & ~num;
	}

	internal void RegisterVersion(SPProductVersionRow row)
	{
		string key = row.ServerId.ToString();
		int num = PatchableUnitOnlyFlags(row.Flags);
		if (!m_flags.ContainsKey(key))
		{
			m_flags[key] = num;
		}
		else
		{
			m_flags[key] |= num;
		}
		SPProductVersions root = m_root;
		if (root != null && !InstalledOnServer(row.ServerId))
		{
			SPServerProductInfo serverProductInfo = root.GetServerProductInfo(row.ServerId);
			m_whereIAm.Add(key, serverProductInfo);
		}
		if (string.IsNullOrEmpty(m_unitName))
		{
			m_unitName = row.PatchableUnitName;
		}
		string text = row.PatchName;
		if (string.IsNullOrEmpty(text))
		{
			text = Id + row.Version.ToString();
		}
		SPPatchInfo sPPatchInfo = GetPatchInfo(text);
		if (sPPatchInfo == null)
		{
			sPPatchInfo = new SPPatchInfo(this, row.PatchName);
			m_patches[text] = sPPatchInfo;
		}
		sPPatchInfo.RegisterVersion(row);
		m_latestPatch = SPPatchInfo.LatestPatch(m_latestPatch, sPPatchInfo);
	}

	internal string GenerateDatabaseQuery(Guid serverGuid)
	{
		string text = "";
		foreach (SPPatchInfo value in m_patches.Values)
		{
			text += value.GenerateDatabaseQuery(serverGuid);
		}
		return text;
	}
}
