using System;
using System.Globalization;
using System.Reflection;
using System.Resources;

namespace Microsoft.Office.InfoPath.Server.RepairUtilities.Resources;

public sealed class LinkReplaceResourceManager
{
	public enum Ids
	{
		IDS_Null,
		LinkReplaceCmdletPrompt,
		LinkReplaceCmdletInvalidUriSyntax,
		LinkReplaceCmdletAdminServiceNotRunning
	}

	private const string m_wzAssemblyName = "Microsoft.Office.InfoPath.Server.RepairUtilities.Intl";

	private const string m_wzAssemblyStrongName = "Microsoft.Office.InfoPath.Server.RepairUtilities.Intl, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";

	private static readonly ResourceManager m_rm;

	private static readonly string[] m_rgstrIds;

	private static readonly int m_cIds;

	public static ResourceManager ResourceManager => m_rm;

	private LinkReplaceResourceManager()
	{
	}

	static LinkReplaceResourceManager()
	{
		m_rm = null;
		m_rgstrIds = null;
		try
		{
			m_rm = new ResourceManager("Microsoft.Office.InfoPath.Server.RepairUtilities.Intl", Assembly.Load("Microsoft.Office.InfoPath.Server.RepairUtilities.Intl, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c"));
			m_rgstrIds = Enum.GetNames(typeof(Ids));
			m_cIds = m_rgstrIds.Length;
		}
		catch
		{
			m_rm = null;
			m_rgstrIds = null;
			m_cIds = 0;
		}
	}

	public static bool FInited()
	{
		if (m_rm != null)
		{
			return m_rgstrIds != null;
		}
		return false;
	}

	public static string GetString(string wzid)
	{
		string text = null;
		if (FInited() && wzid != null && wzid.Length != 0)
		{
			text = m_rm.GetString(wzid);
		}
		if (text != null)
		{
			text = text.Replace("\\n", "\n");
			text = text.Replace("\\r", "\r");
			text = text.Replace("\\t", "\t");
		}
		return text;
	}

	public static string GetString(string wzid, CultureInfo culture)
	{
		string text = null;
		if (FInited() && wzid != null && wzid.Length != 0)
		{
			text = m_rm.GetString(wzid, culture);
		}
		if (text != null)
		{
			text = text.Replace("\\n", "\n");
			text = text.Replace("\\r", "\r");
			text = text.Replace("\\t", "\t");
		}
		return text;
	}

	public static string GetString(Ids eid)
	{
		string text = null;
		if (FInited())
		{
			string text2 = WzIdsToString(eid);
			if (text2 != null && text2.Length != 0)
			{
				text = m_rm.GetString(text2);
			}
		}
		if (text != null)
		{
			text = text.Replace("\\n", "\n");
			text = text.Replace("\\r", "\r");
			text = text.Replace("\\t", "\t");
		}
		return text;
	}

	public static string GetString(Ids eid, CultureInfo culture)
	{
		string text = null;
		if (FInited())
		{
			string text2 = WzIdsToString(eid);
			if (text2 != null && text2.Length != 0)
			{
				text = m_rm.GetString(text2, culture);
			}
		}
		if (text != null)
		{
			text = text.Replace("\\n", "\n");
			text = text.Replace("\\r", "\r");
			text = text.Replace("\\t", "\t");
		}
		return text;
	}

	public static string WzIdsToString(Ids eid)
	{
		string result = null;
		if (FInited())
		{
			if (eid >= Ids.IDS_Null && (int)eid < m_cIds)
			{
				result = m_rgstrIds[(int)eid];
			}
		}
		return result;
	}
}
