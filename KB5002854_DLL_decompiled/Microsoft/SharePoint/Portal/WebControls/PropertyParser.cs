using System;
using System.Collections;
using System.Web;
using System.Web.Caching;
using Microsoft.Office.Server.Search;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class PropertyParser
{
	private class GroupByInfo
	{
		public Hashtable ht;

		public ArrayList al;

		public string strFirstKey;
	}

	internal string m_strGroupByNoneKey = "None";

	internal string m_csQTSpecifierPrefix => "%__";

	internal string m_csQTSpecifierSuffix => "__%";

	internal string m_csQTResourceID => "resource";

	internal string m_strNone => "None";

	internal void ParseAndProcessSortBy(string strRawSortByList, ref string strDefaultSortByKey, out Hashtable ht, out ArrayList rgSortByKeys)
	{
		char[] array = new char[1];
		ht = new Hashtable();
		if (strRawSortByList == null)
		{
			rgSortByKeys = null;
			return;
		}
		array[0] = ';';
		string[] array2 = strRawSortByList.Trim().Split(array);
		rgSortByKeys = new ArrayList(array2.Length);
		array[0] = ',';
		string[] array3 = array2;
		foreach (string text in array3)
		{
			string[] array4 = text.Split(array);
			if (array4.Length > 1)
			{
				array4[0] = RealizeResourceIDs(array4[0].Trim());
				array4[1] = array4[1].Trim();
				if (!ht.Contains(array4[0].ToString()))
				{
					ht.Add(array4[0].ToString(), array4[1].ToString());
					rgSortByKeys.Add(array4[0].ToString());
				}
			}
		}
		if (string.IsNullOrEmpty(strDefaultSortByKey) && rgSortByKeys.Count > 0)
		{
			strDefaultSortByKey = rgSortByKeys[0].ToString();
		}
		rgSortByKeys.Sort();
	}

	internal Hashtable ParseAvailableGroupBy(string GroupByList, ref string strDefaultGroupByKey, out ArrayList alGroupByKeys)
	{
		Cache cache = HttpContext.Current.Cache;
		Hashtable hashtable = (Hashtable)cache["SPSCACHE_KEY_GROUPBYLIST"];
		Hashtable hashtable2 = null;
		alGroupByKeys = null;
		string text = string.Empty;
		if (string.IsNullOrEmpty(GroupByList))
		{
			hashtable2 = new Hashtable();
			hashtable2.Add(m_strGroupByNoneKey, m_strNone + m_strNone);
			alGroupByKeys = new ArrayList(1);
			alGroupByKeys.Add(m_strGroupByNoneKey);
			return hashtable2;
		}
		if (hashtable == null)
		{
			hashtable = new Hashtable();
		}
		if (hashtable.Contains(GroupByList))
		{
			GroupByInfo groupByInfo = hashtable[GroupByList] as GroupByInfo;
			hashtable2 = groupByInfo.ht;
			alGroupByKeys = groupByInfo.al;
			text = groupByInfo.strFirstKey;
		}
		if (hashtable2 == null || alGroupByKeys == null)
		{
			char[] array = new char[1];
			bool flag = false;
			hashtable2 = new Hashtable();
			array[0] = ';';
			string[] array2 = GroupByList.Trim().Split(array);
			alGroupByKeys = new ArrayList(array2.Length);
			array[0] = ',';
			string[] array3 = array2;
			foreach (string text2 in array3)
			{
				if (text2.IndexOf(',') < 0)
				{
					continue;
				}
				string[] array4 = text2.Split(array);
				if (array4.Length <= 0)
				{
					continue;
				}
				array4[0] = RealizeResourceIDs(array4[0].Trim());
				if (array4.Length > 1)
				{
					array4[1] = array4[1].Trim();
				}
				if (array4.Length > 1 && array4[1].Length > 0)
				{
					if (!hashtable2.Contains(array4[0].ToString()))
					{
						hashtable2.Add(array4[0].ToString(), array4[1].ToString());
						alGroupByKeys.Add(array4[0].ToString());
					}
				}
				else if (!flag && !hashtable2.Contains(array4[0].ToString()))
				{
					m_strGroupByNoneKey = array4[0].ToString();
					cache["SPSCACHE_KEY_GROUPBYNONE"] = m_strGroupByNoneKey;
					hashtable2.Add(m_strGroupByNoneKey, m_strNone + m_strNone);
					flag = true;
					alGroupByKeys.Add(m_strGroupByNoneKey);
				}
			}
			GroupByInfo groupByInfo2 = new GroupByInfo();
			groupByInfo2.ht = hashtable2;
			groupByInfo2.strFirstKey = alGroupByKeys[0].ToString();
			text = groupByInfo2.strFirstKey;
			alGroupByKeys.Sort();
			groupByInfo2.al = alGroupByKeys;
			hashtable[GroupByList] = groupByInfo2;
			cache["SPSCACHE_KEY_GROUPBYLIST"] = hashtable;
		}
		if (cache["SPSCACHE_KEY_GROUPBYNONE"] != null)
		{
			m_strGroupByNoneKey = cache["SPSCACHE_KEY_GROUPBYNONE"].ToString();
		}
		if (string.IsNullOrEmpty(strDefaultGroupByKey) && alGroupByKeys.Count > 0)
		{
			strDefaultGroupByKey = text;
		}
		return hashtable2;
	}

	internal string RealizeResourceIDs(string strNeedReplace)
	{
		int num = 0;
		if (strNeedReplace == null)
		{
			return strNeedReplace;
		}
		while ((num = strNeedReplace.IndexOf(m_csQTSpecifierPrefix + m_csQTResourceID + "(", num)) >= 0)
		{
			int num2 = strNeedReplace.IndexOf(")" + m_csQTSpecifierSuffix, num);
			if (num2 >= 0)
			{
				int num3 = num + m_csQTSpecifierPrefix.Length + m_csQTResourceID.Length + "(".Length;
				string text = strNeedReplace.Substring(num3, num2 - num3);
				LocStringId lsid = (LocStringId)Enum.Parse(typeof(LocStringId), text);
				string locResourceString = GetLocResourceString(lsid);
				strNeedReplace = strNeedReplace.Replace(m_csQTSpecifierPrefix + m_csQTResourceID + "(" + text + ")" + m_csQTSpecifierSuffix, locResourceString);
				if (!string.IsNullOrEmpty(locResourceString))
				{
					num += locResourceString.Length;
				}
			}
			else
			{
				num++;
			}
		}
		return strNeedReplace;
	}

	internal string GetLocResourceString(LocStringId lsid)
	{
		return StringResourceManager.GetString(lsid);
	}

	internal string GetLocResourceString(Microsoft.Office.Server.Search.LocStringId lsid)
	{
		return Microsoft.Office.Server.Search.StringResourceManager.GetString(lsid);
	}
}
