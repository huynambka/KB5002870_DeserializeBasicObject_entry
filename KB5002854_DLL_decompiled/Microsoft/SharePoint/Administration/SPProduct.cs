using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("D9CD6C55-D937-4103-9E2F-0A5A794FD356")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPProduct
{
	private SPProductVersions m_parent;

	private string m_product;

	private Dictionary<string, SPServerProductInfo> m_whereIAm = new Dictionary<string, SPServerProductInfo>();

	private Dictionary<string, int> m_flags = new Dictionary<string, int>();

	private Dictionary<string, SPPatchableUnitInfo> m_patchableUnits = new Dictionary<string, SPPatchableUnitInfo>();

	private Dictionary<string, List<SPPatchableUnitInfo>> m_patchableUnitNames = new Dictionary<string, List<SPPatchableUnitInfo>>();

	private List<string> m_displayNameList;

	private List<SPServerProductInfo> m_serverList;

	public string ProductName => m_product;

	public bool RequiredOnAllServers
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
			SPProductVersions parent = Parent;
			foreach (SPServerProductInfo item in parent.ServerInformation)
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

	public List<string> PatchableUnitDisplayNames
	{
		get
		{
			if (m_displayNameList != null)
			{
				return m_displayNameList;
			}
			m_displayNameList = new List<string>();
			foreach (string key in m_patchableUnitNames.Keys)
			{
				m_displayNameList.Add(key);
			}
			return m_displayNameList;
		}
	}

	internal SPProductVersions Parent => m_parent;

	internal SPProduct(SPProductVersions parent, string product)
	{
		m_parent = parent;
		m_product = product;
	}

	internal int GetFlags(Guid serverId)
	{
		return m_flags[serverId.ToString()];
	}

	internal void SetFlags(Guid serverId, int newFlags)
	{
		m_flags[serverId.ToString()] = newFlags;
	}

	internal bool InstalledOnServer(Guid serverId)
	{
		return m_whereIAm.ContainsKey(serverId.ToString());
	}

	public SPServerProductInfo.StatusType GetStatus(string serverName)
	{
		List<SPPatchableUnitInfo> requiredButMissingPatchableUnits = GetRequiredButMissingPatchableUnits(serverName);
		if (requiredButMissingPatchableUnits == null)
		{
			throw new InvalidOperationException(SPResource.GetString("ServerNotFound", serverName));
		}
		if (requiredButMissingPatchableUnits.Count != 0)
		{
			return SPServerProductInfo.StatusType.InstallRequired;
		}
		SPServerProductInfo.StatusType statusType = SPServerProductInfo.StatusType.Unknown;
		foreach (SPPatchableUnitInfo value in m_patchableUnits.Values)
		{
			SPServerProductInfo.StatusType status = value.GetStatus(serverName);
			if (status < statusType)
			{
				statusType = status;
			}
		}
		if (statusType != SPServerProductInfo.StatusType.InstallRequired)
		{
			SPServerProductInfo serverProductInfoByName = Parent.GetServerProductInfoByName(serverName);
			int flags = GetFlags(serverProductInfoByName.ServerId);
			SPServerProductInfo.StatusType statusType2 = SPServerProductInfo.StatusType.Unknown;
			if ((flags & 4) != 0)
			{
				statusType2 = SPServerProductInfo.StatusType.UpgradeRequired;
			}
			else if ((flags & 2) != 0)
			{
				foreach (SPServerProductInfo item in Parent.ServerInformation)
				{
					if (item.ServerId == serverProductInfoByName.ServerId)
					{
						continue;
					}
					if (item.InstallStatus == SPServerProductInfo.StatusType.InstallRequired)
					{
						statusType2 = SPServerProductInfo.StatusType.UpgradeBlocked;
						break;
					}
					if (InstalledOnServer(item.ServerId))
					{
						int flags2 = GetFlags(item.ServerId);
						if ((flags2 & 4) == 0 && (flags2 & 2) == 0)
						{
							statusType2 = SPServerProductInfo.StatusType.UpgradeRequired;
							break;
						}
					}
				}
				if (SPServerProductInfo.StatusType.Unknown == statusType2)
				{
					statusType2 = SPServerProductInfo.StatusType.UpgradeAvailable;
				}
			}
			if (statusType2 < statusType)
			{
				statusType = statusType2;
			}
		}
		return statusType;
	}

	private List<SPPatchableUnitInfo> GetMissingPatchableUnitsHelper(string serverName, bool getRequired)
	{
		SPProductVersions parent = Parent;
		SPServerProductInfo serverProductInfoByName = parent.GetServerProductInfoByName(serverName);
		if (serverProductInfoByName == null)
		{
			throw new InvalidOperationException(SPResource.GetString("ServerNotFound", serverName));
		}
		List<SPPatchableUnitInfo> list = new List<SPPatchableUnitInfo>();
		foreach (SPPatchableUnitInfo value in m_patchableUnits.Values)
		{
			if (value.RequiredOnAllServers == getRequired && !value.InstalledOnServer(serverProductInfoByName.ServerId))
			{
				list.Add(value);
			}
		}
		return list;
	}

	public List<SPPatchableUnitInfo> GetRequiredButMissingPatchableUnits(string serverName)
	{
		return GetMissingPatchableUnitsHelper(serverName, getRequired: true);
	}

	public List<SPPatchableUnitInfo> GetOptionalMissingPatchableUnits(string serverName)
	{
		return GetMissingPatchableUnitsHelper(serverName, getRequired: false);
	}

	public List<SPPatchInfo> GetRequiredButMissingPatches(SPServerProductInfo serverInfo)
	{
		List<SPPatchInfo> list = new List<SPPatchInfo>();
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (SPPatchableUnitInfo value in m_patchableUnits.Values)
		{
			if (!value.RequiredOnAllServers && !value.InstalledOnServer(serverInfo.ServerId))
			{
				continue;
			}
			List<SPPatchInfo> missingPatches = value.GetMissingPatches(serverInfo.ServerName);
			if (missingPatches == null || missingPatches.Count == 0)
			{
				continue;
			}
			foreach (SPPatchInfo item in missingPatches)
			{
				string uniqueId = item.UniqueId;
				if (!dictionary.ContainsKey(uniqueId))
				{
					dictionary[uniqueId] = 1;
					list.Add(item);
				}
			}
		}
		return list;
	}

	public SPPatchableUnitInfo GetPatchableUnitInfo(string unit)
	{
		if (!m_patchableUnits.ContainsKey(unit))
		{
			return null;
		}
		return m_patchableUnits[unit];
	}

	public List<SPPatchableUnitInfo> GetPatchableUnitInfoByDisplayName(string displayName)
	{
		if (!m_patchableUnitNames.ContainsKey(displayName))
		{
			return null;
		}
		return m_patchableUnitNames[displayName];
	}

	private int ProductOnlyFlags(int allFlags)
	{
		int num = 24;
		return allFlags & ~num;
	}

	internal void RegisterVersion(SPProductVersionRow row)
	{
		string key = row.ServerId.ToString();
		int num = ProductOnlyFlags(row.Flags);
		if (!m_flags.ContainsKey(key))
		{
			m_flags[key] = num;
		}
		else
		{
			m_flags[key] |= num;
		}
		SPProductVersions parent = Parent;
		if (parent != null)
		{
			parent.ProductRegistration(this);
			if (!InstalledOnServer(row.ServerId))
			{
				SPServerProductInfo serverProductInfo = parent.GetServerProductInfo(row.ServerId);
				m_whereIAm.Add(key, serverProductInfo);
			}
		}
		SPPatchableUnitInfo sPPatchableUnitInfo = GetPatchableUnitInfo(row.PatchableUnit);
		if (sPPatchableUnitInfo == null && parent != null)
		{
			foreach (SPProduct value in parent.Products.Values)
			{
				if (this != value)
				{
					sPPatchableUnitInfo = value.GetPatchableUnitInfo(row.PatchableUnit);
					if (sPPatchableUnitInfo != null)
					{
						RegisterUnitWithProduct(row, sPPatchableUnitInfo);
						break;
					}
				}
			}
		}
		if (sPPatchableUnitInfo == null)
		{
			sPPatchableUnitInfo = new SPPatchableUnitInfo(this, row.PatchableUnit);
			RegisterUnitWithProduct(row, sPPatchableUnitInfo);
		}
		sPPatchableUnitInfo.RegisterVersion(row);
	}

	private void RegisterUnitWithProduct(SPProductVersionRow row, SPPatchableUnitInfo unit)
	{
		m_patchableUnits[row.PatchableUnit] = unit;
		List<SPPatchableUnitInfo> list = GetPatchableUnitInfoByDisplayName(row.PatchableUnitName);
		if (list == null)
		{
			list = new List<SPPatchableUnitInfo>();
			m_patchableUnitNames[row.PatchableUnitName] = list;
		}
		list.Add(unit);
	}

	internal bool CheckProductInstallState(out List<SPServerProductInfo> badServers, out List<SPPatchableUnitInfo> missingButRequiredUnits, out List<SPPatchInfo> missingPatches)
	{
		badServers = null;
		missingButRequiredUnits = null;
		missingPatches = null;
		bool result = true;
		Dictionary<string, SPPatchableUnitInfo> dictionary = new Dictionary<string, SPPatchableUnitInfo>();
		Dictionary<string, SPPatchInfo> dictionary2 = new Dictionary<string, SPPatchInfo>();
		foreach (SPServerProductInfo item in Parent.ServerInformation)
		{
			List<SPPatchableUnitInfo> requiredButMissingPatchableUnits = GetRequiredButMissingPatchableUnits(item.ServerName);
			foreach (SPPatchableUnitInfo item2 in requiredButMissingPatchableUnits)
			{
				dictionary[item2.Id] = item2;
			}
			if (!InstalledOnServer(item.ServerId) && requiredButMissingPatchableUnits.Count != 0)
			{
				if (badServers == null)
				{
					badServers = new List<SPServerProductInfo>();
				}
				badServers.Add(item);
				result = false;
				continue;
			}
			List<SPPatchInfo> requiredButMissingPatches = GetRequiredButMissingPatches(item);
			foreach (SPPatchInfo item3 in requiredButMissingPatches)
			{
				dictionary2[item3.UniqueId] = item3;
			}
		}
		foreach (SPPatchableUnitInfo value in dictionary.Values)
		{
			if (missingButRequiredUnits == null)
			{
				missingButRequiredUnits = new List<SPPatchableUnitInfo>();
			}
			missingButRequiredUnits.Add(value);
		}
		foreach (SPPatchInfo value2 in dictionary2.Values)
		{
			if (missingPatches == null)
			{
				missingPatches = new List<SPPatchInfo>();
			}
			missingPatches.Add(value2);
		}
		return result;
	}

	internal string GenerateDatabaseQuery(Guid serverGuid)
	{
		string text = "";
		foreach (SPPatchableUnitInfo value in m_patchableUnits.Values)
		{
			text += value.GenerateDatabaseQuery(serverGuid);
		}
		return text;
	}
}
