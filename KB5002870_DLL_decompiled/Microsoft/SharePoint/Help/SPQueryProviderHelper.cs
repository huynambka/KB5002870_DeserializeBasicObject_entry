using System;
using System.Data;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Search.Query;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Help;

internal class SPQueryProviderHelper
{
	internal static DataTable CreateResultsDataTable(string[] columns)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		AddColumnsToTable(dataTable, columns);
		AddColumnsToTable(dataTable, new string[1] { "HelpAssetKey" });
		return dataTable;
	}

	internal static void AddColumnsToTable(DataTable table, string[] columns)
	{
		if (columns == null)
		{
			return;
		}
		foreach (string text in columns)
		{
			if (!table.Columns.Contains(text))
			{
				table.Columns.Add(text);
			}
		}
	}

	internal static void AddColumnsToTable(DataTable table, SPFieldCollection fields)
	{
		if (fields == null)
		{
			return;
		}
		foreach (SPField field in fields)
		{
			table.Columns.Add(field.StaticName);
		}
	}

	internal static void SetColumnsValues(SPListItem li, string[] fields, DataRow row)
	{
		if (fields == null)
		{
			return;
		}
		foreach (string text in fields)
		{
			if (li[text] != null && !(li[text] is DBNull))
			{
				row[text] = li[text];
			}
		}
	}

	internal static void SetColumnsValues(ResultTable rt, string[] columns, DataRow row)
	{
		foreach (string text in columns)
		{
			if (rt[text] != null && !(rt[text] is DBNull))
			{
				row[text] = (string)rt[text];
			}
		}
	}

	internal static void AddAssetInfoToTable(SPListItem item, string[] fields, DataTable table, Guid siteId)
	{
		if (item != null)
		{
			DataRow dataRow = table.NewRow();
			SetColumnsValues(item, fields, dataRow);
			SPAssetKey sPAssetKey = new SPAssetKey(GetUrl(item), siteId);
			dataRow["HelpAssetKey"] = sPAssetKey.ToString();
			table.Rows.Add(dataRow);
		}
	}

	internal static void AddAssetInfoToTable(SPListItem item, string[] fields, DataTable table, string targetContentType, Guid siteId)
	{
		if (item != null && string.Compare(item.ContentType.Name, targetContentType, StringComparison.OrdinalIgnoreCase) == 0)
		{
			DataRow dataRow = table.NewRow();
			SetColumnsValues(item, fields, dataRow);
			SPAssetKey sPAssetKey = new SPAssetKey(GetUrl(item), siteId);
			dataRow["HelpAssetKey"] = sPAssetKey.ToString();
			table.Rows.Add(dataRow);
		}
	}

	internal static bool IsValid(SPFile file)
	{
		try
		{
			return file != null && file.Exists && file.Item != null;
		}
		catch (SPException)
		{
			return false;
		}
	}

	internal static bool IsValid(SPFolder folder)
	{
		try
		{
			return folder != null && folder.Exists && folder.Item != null;
		}
		catch (SPException)
		{
			return false;
		}
	}

	internal static string FilterStringForSQLInjection(string queryString)
	{
		char[] array = new char[5] { '\\', '\'', '"', '&', '-' };
		int num = queryString.IndexOfAny(array);
		if (num == -1)
		{
			return queryString;
		}
		StringBuilder stringBuilder = new StringBuilder(queryString.Substring(0, num));
		for (int i = num; i < queryString.Length; i++)
		{
			int j;
			for (j = 0; j < array.Length && queryString[i] != array[j]; j++)
			{
			}
			if (j == array.Length)
			{
				stringBuilder.Append(queryString[i]);
			}
		}
		return stringBuilder.ToString();
	}

	internal static string EncodePathForSQLQuery(string path)
	{
		if (!string.IsNullOrEmpty(path))
		{
			path = path.TrimEnd('/');
			path = path.Replace("'", "''");
		}
		return path;
	}

	internal static string GetUrl(object item)
	{
		if (item is SPListItem)
		{
			SPListItem sPListItem = (SPListItem)item;
			return sPListItem.Web.GetServerRelativeUrlFromUrl(sPListItem.Url);
		}
		if (item is SPFolder)
		{
			SPFolder sPFolder = (SPFolder)item;
			return sPFolder.ParentWeb.GetServerRelativeUrlFromUrl(sPFolder.Url);
		}
		if (item is SPFile)
		{
			SPFile sPFile = (SPFile)item;
			return SPUrlUtility.CombineUrl(new Uri(sPFile.ParentFolder.ParentWeb.Url).AbsoluteUri, sPFile.Url);
		}
		if (item is SPList)
		{
			SPList sPList = (SPList)item;
			return sPList.ParentWeb.GetServerRelativeUrlFromUrl(sPList.RootFolderUrl);
		}
		if (item is SPWeb)
		{
			return ((SPWeb)item).ServerRelativeUrl;
		}
		if (item is SPSite)
		{
			return ((SPSite)item).ServerRelativeUrl;
		}
		return null;
	}

	internal static SPFolder GetParentFolder(SPFile file, SPFolder folder)
	{
		if (file != null)
		{
			return file.ParentFolder;
		}
		return folder?.ParentFolder;
	}

	internal static SPFolder GetParentFolder(SPListItem item)
	{
		if (item == null)
		{
			return null;
		}
		if (item.FileSystemObjectType == SPFileSystemObjectType.File && item.File != null)
		{
			return item.File.ParentFolder;
		}
		if (item.FileSystemObjectType == SPFileSystemObjectType.Folder && item.Folder != null)
		{
			return item.Folder.ParentFolder;
		}
		return null;
	}

	internal static string GetParentItemUrl(string inputUrl)
	{
		string result = null;
		if (string.IsNullOrEmpty(inputUrl))
		{
			return result;
		}
		inputUrl = inputUrl.Trim();
		if (inputUrl.EndsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			inputUrl = inputUrl.TrimEnd('/');
		}
		if (string.IsNullOrEmpty(inputUrl))
		{
			return result;
		}
		int num = inputUrl.LastIndexOf('/');
		if (num < 1)
		{
			return result;
		}
		return inputUrl.Substring(0, num);
	}

	internal static SPListItem GetItemHelpCollection(SPListItem item)
	{
		string url = item.ParentList.RootFolder.Url;
		string url2 = item.Url;
		string text = url2.Replace(url, string.Empty);
		if (text.StartsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			text = text.TrimStart('/');
		}
		if (string.IsNullOrEmpty(text))
		{
			return item;
		}
		int num = text.IndexOf("/", StringComparison.OrdinalIgnoreCase);
		if (num < 0)
		{
			return item;
		}
		string strUrl = SPUrlUtility.CombineUrl(item.ParentList.RootFolderUrl, text.Substring(0, num));
		return item.ParentList.ParentWeb.GetItem(strUrl, false, false, false);
	}
}
