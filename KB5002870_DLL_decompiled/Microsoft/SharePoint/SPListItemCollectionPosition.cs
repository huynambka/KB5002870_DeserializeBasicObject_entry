using System.Collections;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "ListItemCollectionPosition", ServerTypeId = "{922354eb-c56a-4d88-ad59-67496854efe1}", ValueObject = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPListItemCollectionPosition
{
	private string m_strPagingInfo;

	private ListDictionary m_pagingdict;

	[ClientCallableConstraint(FixedId = "PagingInfoRegEx", Type = ClientCallableConstraintType.RegularExpression, Value = "^$|^([-a-zA-Z0-9_\\.!~\\*'\\(\\)]{1,}[=&]{1}([-a-zA-Z0-9_\\.!~\\*'\\(\\)]|(%[A-Fa-f0-9][A-Fa-f0-9])){1,})([&=][-a-zA-Z0-9_\\.!~\\*'\\(\\)]{1,}[=&]{1}([-a-zA-Z0-9_\\.!~\\*'\\(\\)]|(%[A-Fa-f0-9][A-Fa-f0-9])){1,}){0,601}$")]
	[ClientCallable]
	public string PagingInfo
	{
		get
		{
			return m_strPagingInfo;
		}
		set
		{
			m_strPagingInfo = value;
			ExtractPagingInfo();
		}
	}

	internal ListDictionary PagingDict => m_pagingdict;

	internal SPListItemCollectionPosition()
	{
	}

	public SPListItemCollectionPosition(string strData)
	{
		m_strPagingInfo = strData;
		ExtractPagingInfo();
	}

	private void ExtractPagingInfo()
	{
		if (m_strPagingInfo == null)
		{
			return;
		}
		string[] array = m_strPagingInfo.Split(new char[2] { '=', '&' }, 1204);
		int num = array.Length;
		m_pagingdict = new ListDictionary();
		for (int i = 0; i < num - 1; i++)
		{
			string key = array[i++];
			string value = HttpUtility.UrlDecode(array[i]);
			if (!m_pagingdict.Contains(key))
			{
				m_pagingdict.Add(key, value);
			}
		}
	}

	internal string SerializePagingInfo()
	{
		string text = null;
		if (m_strPagingInfo != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (DictionaryEntry item in m_pagingdict)
			{
				stringBuilder.AppendFormat("{0}={1}&", item.Key, HttpUtility.UrlEncode(item.Value as string));
			}
			text = stringBuilder.ToString();
			if (text.Length > 0)
			{
				text = text.Substring(0, text.Length - 1);
			}
		}
		return text;
	}
}
