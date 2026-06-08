using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("81090D44-D59E-4969-92CF-B16D8087C502")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPPatchInfo
{
	private SPPatchableUnitInfo m_parent;

	private string m_patch;

	private string m_displayName;

	private Guid m_patchGuid;

	private Uri m_link;

	private Version m_version;

	private bool m_supersededAnywhere;

	private string m_customData;

	private Dictionary<string, SPServerProductInfo> m_whereIAm = new Dictionary<string, SPServerProductInfo>();

	private Dictionary<string, int> m_flags = new Dictionary<string, int>();

	public string PatchName
	{
		get
		{
			if (!string.IsNullOrEmpty(m_displayName))
			{
				return m_displayName;
			}
			if (!string.IsNullOrEmpty(m_customData))
			{
				SPProductCustomData sPProductCustomData = SPProductCustomData.FromString(m_customData);
				m_displayName = sPProductCustomData.PatchDisplayName;
			}
			if (string.IsNullOrEmpty(m_displayName))
			{
				m_displayName = m_patch;
			}
			return m_displayName;
		}
	}

	public Guid PatchGuid => m_patchGuid;

	public Version Version => m_version;

	public Uri Link => m_link;

	internal SPPatchableUnitInfo Parent => m_parent;

	internal string UniqueId
	{
		get
		{
			if (Guid.Empty != m_patchGuid)
			{
				return m_patchGuid.ToString();
			}
			string text = "Unit=" + m_parent.Id;
			text = text + ",Version=" + Version.ToString();
			if (!string.IsNullOrEmpty(PatchName))
			{
				text = text + ",Name=" + PatchName;
			}
			if (null != Link)
			{
				text = text + ",Link=" + Link.ToString();
			}
			return text;
		}
	}

	internal bool SupersededOnAnyServer => m_supersededAnywhere;

	public List<SPServerProductInfo> ServersMissingThis
	{
		get
		{
			List<SPServerProductInfo> list = null;
			SPProductVersions root = m_parent.Root;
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

	internal SPPatchInfo(SPPatchableUnitInfo parent, string patch)
	{
		m_parent = parent;
		m_patch = patch;
	}

	internal bool SupersededByBaseVersion(Guid serverId)
	{
		return Version <= Parent.BaseVersionOnServer(serverId);
	}

	internal bool InstalledOnServer(Guid serverId)
	{
		return m_whereIAm.ContainsKey(serverId.ToString());
	}

	internal int GetFlags(Guid serverId)
	{
		return m_flags[serverId.ToString()];
	}

	internal void SetFlags(Guid serverId, int newFlags)
	{
		m_flags[serverId.ToString()] = newFlags;
	}

	private int PatchOnlyFlags(int allFlags)
	{
		int num = 6;
		return allFlags & ~num;
	}

	internal void RegisterVersion(SPProductVersionRow row)
	{
		string key = row.ServerId.ToString();
		int num = PatchOnlyFlags(row.Flags);
		if (!m_flags.ContainsKey(key))
		{
			m_flags[key] = num;
		}
		else
		{
			m_flags[key] |= num;
		}
		if ((num & 0x10) != 0)
		{
			m_supersededAnywhere = true;
		}
		if (!string.IsNullOrEmpty(row.PatchUrl))
		{
			m_link = new Uri(row.PatchUrl);
		}
		m_version = row.Version;
		m_customData = row.CustomData;
		try
		{
			m_patchGuid = new Guid(row.PatchName);
		}
		catch (FormatException)
		{
			m_patchGuid = Guid.Empty;
		}
		SPProductVersions root = m_parent.Root;
		if (root != null && !InstalledOnServer(row.ServerId))
		{
			SPServerProductInfo serverProductInfo = root.GetServerProductInfo(row.ServerId);
			m_whereIAm.Add(row.ServerId.ToString(), serverProductInfo);
		}
	}

	internal string GenerateDatabaseQuery(Guid serverGuid)
	{
		StringBuilder stringBuilder = new StringBuilder();
		SPPatchableUnitInfo parent = m_parent;
		foreach (SPProduct parent2 in parent.Parents)
		{
			string str = ((null == Link) ? "" : Link.ToString());
			int num;
			int flags;
			if (InstalledOnServer(serverGuid))
			{
				num = parent.GetFlags(serverGuid) | GetFlags(serverGuid);
				flags = parent2.GetFlags(serverGuid);
			}
			else
			{
				num = parent.GetFlags(Guid.Empty) | GetFlags(Guid.Empty);
				flags = parent2.GetFlags(Guid.Empty);
			}
			if ((flags & 4) != 0)
			{
				num |= 4;
			}
			if ((flags & 2) != 0)
			{
				num |= 2;
			}
			stringBuilder.Append("exec proc_RegisterProductVersion N'");
			stringBuilder.Append(serverGuid.ToString());
			stringBuilder.Append("', N'");
			stringBuilder.Append(SqlSession.QuoteString(parent2.ProductName));
			stringBuilder.Append("', N'");
			stringBuilder.Append(Version.ToString());
			stringBuilder.Append("', N'");
			stringBuilder.Append(SqlSession.QuoteString(parent.Id));
			stringBuilder.Append("', N'");
			stringBuilder.Append(SqlSession.QuoteString(parent.DisplayName));
			stringBuilder.Append("', N'");
			stringBuilder.Append(SqlSession.QuoteString(m_patch));
			stringBuilder.Append("', N'");
			stringBuilder.Append(SqlSession.QuoteString(str));
			stringBuilder.Append("', ");
			stringBuilder.Append(num.ToString(NumberFormatInfo.InvariantInfo));
			if (!string.IsNullOrEmpty(m_customData))
			{
				stringBuilder.Append(", N'");
				stringBuilder.Append(SqlSession.QuoteString(m_customData));
				stringBuilder.Append("'");
			}
			stringBuilder.Append("\n");
		}
		return stringBuilder.ToString();
	}

	internal static SPPatchInfo LatestPatch(SPPatchInfo p1, SPPatchInfo p2)
	{
		if (p1 == null)
		{
			return p2;
		}
		if (p2 == null)
		{
			return p1;
		}
		if (p1.Version < p2.Version)
		{
			return p2;
		}
		if (p2.Version < p1.Version)
		{
			return p1;
		}
		bool flag = !string.IsNullOrEmpty(p1.PatchName);
		bool flag2 = null != p1.Link;
		bool flag3 = !string.IsNullOrEmpty(p2.PatchName);
		bool flag4 = null != p2.Link;
		if (flag)
		{
			if (!flag2 && flag3 && flag4)
			{
				return p2;
			}
			return p1;
		}
		if (flag3)
		{
			return p2;
		}
		if (!flag2 && flag4)
		{
			return p2;
		}
		return p1;
	}
}
