using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPStorageMetricsItem
{
	internal enum SPItemType
	{
		Invalid = -1,
		File,
		Folder,
		Web
	}

	internal enum StorageMetricsColumns
	{
		WebID,
		ID,
		Type,
		Name,
		DisplayName,
		TotalSize,
		LastModified,
		Acl,
		AnonymousPermMask,
		DraftOwnerId,
		Level,
		ListFlags
	}

	private Guid m_Id = Guid.Empty;

	private Guid m_WebId = Guid.Empty;

	private SPItemType m_type = SPItemType.Invalid;

	private string m_url;

	private string m_displayName;

	private long? m_totalSize;

	private DateTime m_lastModified;

	private bool? m_bIsListItem;

	private int m_row;

	private SPStorageMetricsResult m_result;

	internal static Type[] StorageMetricsColumnTypes = new Type[12]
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

	internal Guid Id
	{
		get
		{
			if (m_Id == Guid.Empty)
			{
				m_Id = new Guid((byte[])m_result.Items.Rows[m_row][1]);
			}
			return m_Id;
		}
	}

	internal Guid WebId
	{
		get
		{
			if (m_WebId == Guid.Empty)
			{
				m_WebId = new Guid((byte[])m_result.Items.Rows[m_row][0]);
			}
			return m_WebId;
		}
	}

	internal SPItemType Type
	{
		get
		{
			if (m_type == SPItemType.Invalid)
			{
				m_type = (SPItemType)(byte)m_result.Items.Rows[m_row][2];
			}
			return m_type;
		}
	}

	internal string Url
	{
		get
		{
			if (m_url == null)
			{
				m_url = m_result.RootUrl;
				if (!IsParent)
				{
					if (!string.IsNullOrEmpty(m_result.RootUrl))
					{
						m_url += "/";
					}
					m_url += (string)m_result.Items.Rows[m_row][3];
				}
			}
			return m_url;
		}
	}

	internal string DisplayName
	{
		get
		{
			if (m_displayName == null)
			{
				m_displayName = (string)m_result.Items.Rows[m_row][4];
			}
			return m_displayName;
		}
	}

	internal long? TotalSize
	{
		get
		{
			if (!m_totalSize.HasValue && !DBNull.Value.Equals(m_result.Items.Rows[m_row][5]))
			{
				m_totalSize = (long)m_result.Items.Rows[m_row][5];
			}
			return m_totalSize;
		}
	}

	internal DateTime LastModified
	{
		get
		{
			if (m_lastModified.Equals(DateTime.MinValue) && !DBNull.Value.Equals(m_result.Items.Rows[m_row][6]))
			{
				m_lastModified = DateTime.SpecifyKind(SPUtility.CreateDateTimeFromSqlString((string)m_result.Items.Rows[m_row][6]), DateTimeKind.Utc);
			}
			return m_lastModified;
		}
	}

	internal bool IsListItem
	{
		get
		{
			if (!m_bIsListItem.HasValue)
			{
				m_bIsListItem = !DBNull.Value.Equals(m_result.Items.Rows[m_row][11]);
			}
			return m_bIsListItem.Value;
		}
	}

	internal bool IsParent => m_row == 0;

	internal IEnumerable<KeyValuePair<string, string>> DisplayNames
	{
		get
		{
			List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
			char[] separator = new char[1] { '/' };
			string[] array = m_result.RootUrl.Split(separator);
			string text = "";
			string value = null;
			for (int i = 0; i < array.Length; i++)
			{
				text += ((i == 0) ? array[i] : ("/" + array[i]));
				if (!m_result.DisplayNames.TryGetValue(text, out value))
				{
					value = array[i];
				}
				list.Add(new KeyValuePair<string, string>(text, value));
			}
			if (!IsParent)
			{
				list.Add(new KeyValuePair<string, string>(Url, DisplayName));
			}
			return list;
		}
	}

	internal SPStorageMetricsItem(int row, SPStorageMetricsResult res)
	{
		m_row = row;
		m_result = res;
	}
}
