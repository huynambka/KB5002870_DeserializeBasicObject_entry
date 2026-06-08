using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class FilterOperation
{
	private string m_FilterValue;

	private string m_FilterData;

	private bool m_IsFieldLookupId;

	private bool m_IsFromConnection;

	private string m_OperationType;

	private bool m_bIsFromQueryString;

	private bool m_IsMultipleFilter;

	public string FilterValue
	{
		get
		{
			return m_FilterValue;
		}
		set
		{
			m_FilterValue = value;
		}
	}

	public string FilterData
	{
		get
		{
			return m_FilterData;
		}
		set
		{
			m_FilterData = value;
		}
	}

	public bool IsFieldLookupId
	{
		get
		{
			return m_IsFieldLookupId;
		}
		set
		{
			m_IsFieldLookupId = value;
		}
	}

	internal bool IsFromConnection
	{
		get
		{
			return m_IsFromConnection;
		}
		set
		{
			m_IsFromConnection = value;
		}
	}

	internal bool IsMultipleFilter
	{
		get
		{
			return m_IsMultipleFilter;
		}
		set
		{
			m_IsMultipleFilter = value;
		}
	}

	public string OperationType
	{
		get
		{
			return m_OperationType;
		}
		set
		{
			m_OperationType = value;
		}
	}

	internal bool IsFromQueryString
	{
		get
		{
			return m_bIsFromQueryString;
		}
		set
		{
			m_bIsFromQueryString = value;
		}
	}

	internal static string EncodeAsQstring(Dictionary<string, FilterOperation> dictionary, bool bMultiOnly = false)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		int num = 1;
		foreach (string key in dictionary.Keys)
		{
			if (dictionary.TryGetValue(key, out var value) && (!bMultiOnly || value.IsMultipleFilter))
			{
				string text = "FilterField";
				string text2 = "FilterValue";
				if (value.IsMultipleFilter)
				{
					text = "FilterFields";
					text2 = "FilterValues";
				}
				stringBuilder.Append(text + num);
				stringBuilder.Append("=");
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(key));
				stringBuilder.Append("&");
				stringBuilder.Append(text2 + num);
				stringBuilder.Append("=");
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(value.FilterValue));
				stringBuilder.Append("&");
				if (value.IsFieldLookupId)
				{
					stringBuilder2.Append("FilterLookupId" + num);
					stringBuilder2.Append("=");
					stringBuilder2.Append(value.IsFieldLookupId ? 1 : 0);
					stringBuilder2.Append("&");
				}
				if (!string.IsNullOrEmpty(value.OperationType) && value.OperationType != "Eq")
				{
					stringBuilder2.Append("FilterOp" + num);
					stringBuilder2.Append("=");
					stringBuilder2.Append(value.OperationType);
					stringBuilder2.Append("&");
				}
				if (!string.IsNullOrEmpty(value.FilterData))
				{
					stringBuilder2.Append("FilterData" + num);
					stringBuilder2.Append("=");
					stringBuilder2.Append(value.FilterData);
					stringBuilder2.Append("&");
				}
				num++;
			}
		}
		if (stringBuilder.Length > 0 && stringBuilder2.Length > 0)
		{
			stringBuilder.Append(stringBuilder2);
		}
		if (stringBuilder.Length > 0 && stringBuilder[stringBuilder.Length - 1] == '&')
		{
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
		}
		return stringBuilder.ToString();
	}
}
