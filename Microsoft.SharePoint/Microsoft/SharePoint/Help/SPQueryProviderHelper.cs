using System;
using System.Data;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Search.Query;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Help
{
	// Token: 0x02001AF0 RID: 6896
	internal class SPQueryProviderHelper
	{
		// Token: 0x060112A8 RID: 70312 RVA: 0x006A8D40 File Offset: 0x006A6F40
		internal static DataTable CreateResultsDataTable(string[] columns)
		{
			DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			SPQueryProviderHelper.AddColumnsToTable(dataTable, columns);
			SPQueryProviderHelper.AddColumnsToTable(dataTable, new string[] { "HelpAssetKey" });
			return dataTable;
		}

		// Token: 0x060112A9 RID: 70313 RVA: 0x006A8D7C File Offset: 0x006A6F7C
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

		// Token: 0x060112AA RID: 70314 RVA: 0x006A8DBC File Offset: 0x006A6FBC
		internal static void AddColumnsToTable(DataTable table, SPFieldCollection fields)
		{
			if (fields == null)
			{
				return;
			}
			foreach (object obj in fields)
			{
				SPField spfield = (SPField)obj;
				table.Columns.Add(spfield.StaticName);
			}
		}

		// Token: 0x060112AB RID: 70315 RVA: 0x006A8E20 File Offset: 0x006A7020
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

		// Token: 0x060112AC RID: 70316 RVA: 0x006A8E6C File Offset: 0x006A706C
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

		// Token: 0x060112AD RID: 70317 RVA: 0x006A8EB8 File Offset: 0x006A70B8
		internal static void AddAssetInfoToTable(SPListItem item, string[] fields, DataTable table, Guid siteId)
		{
			if (item == null)
			{
				return;
			}
			DataRow dataRow = table.NewRow();
			SPQueryProviderHelper.SetColumnsValues(item, fields, dataRow);
			SPAssetKey spassetKey = new SPAssetKey(SPQueryProviderHelper.GetUrl(item), siteId);
			dataRow["HelpAssetKey"] = spassetKey.ToString();
			table.Rows.Add(dataRow);
		}

		// Token: 0x060112AE RID: 70318 RVA: 0x006A8F04 File Offset: 0x006A7104
		internal static void AddAssetInfoToTable(SPListItem item, string[] fields, DataTable table, string targetContentType, Guid siteId)
		{
			if (item == null || string.Compare(item.ContentType.Name, targetContentType, StringComparison.OrdinalIgnoreCase) != 0)
			{
				return;
			}
			DataRow dataRow = table.NewRow();
			SPQueryProviderHelper.SetColumnsValues(item, fields, dataRow);
			SPAssetKey spassetKey = new SPAssetKey(SPQueryProviderHelper.GetUrl(item), siteId);
			dataRow["HelpAssetKey"] = spassetKey.ToString();
			table.Rows.Add(dataRow);
		}

		// Token: 0x060112AF RID: 70319 RVA: 0x006A8F64 File Offset: 0x006A7164
		internal static bool IsValid(SPFile file)
		{
			bool flag;
			try
			{
				flag = file != null && file.Exists && file.Item != null;
			}
			catch (SPException)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x060112B0 RID: 70320 RVA: 0x006A8FA4 File Offset: 0x006A71A4
		internal static bool IsValid(SPFolder folder)
		{
			bool flag;
			try
			{
				flag = folder != null && folder.Exists && folder.Item != null;
			}
			catch (SPException)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x060112B1 RID: 70321 RVA: 0x006A8FF4 File Offset: 0x006A71F4
		internal static string FilterStringForSQLInjection(string queryString)
		{
			char[] array = new char[] { '\\', '\'', '"', '&', '-' };
			int num = queryString.IndexOfAny(array);
			if (num == -1)
			{
				return queryString;
			}
			StringBuilder stringBuilder = new StringBuilder(queryString.Substring(0, num));
			for (int i = num; i < queryString.Length; i++)
			{
				int num2 = 0;
				while (num2 < array.Length && queryString[i] != array[num2])
				{
					num2++;
				}
				if (num2 == array.Length)
				{
					stringBuilder.Append(queryString[i]);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060112B2 RID: 70322 RVA: 0x006A907C File Offset: 0x006A727C
		internal static string EncodePathForSQLQuery(string path)
		{
			if (!string.IsNullOrEmpty(path))
			{
				path = path.TrimEnd(new char[] { '/' });
				path = path.Replace("'", "''");
			}
			return path;
		}

		// Token: 0x060112B3 RID: 70323 RVA: 0x006A90BC File Offset: 0x006A72BC
		internal static string GetUrl(object item)
		{
			if (item is SPListItem)
			{
				SPListItem splistItem = (SPListItem)item;
				return splistItem.Web.GetServerRelativeUrlFromUrl(splistItem.Url);
			}
			if (item is SPFolder)
			{
				SPFolder spfolder = (SPFolder)item;
				return spfolder.ParentWeb.GetServerRelativeUrlFromUrl(spfolder.Url);
			}
			if (item is SPFile)
			{
				SPFile spfile = (SPFile)item;
				return SPUrlUtility.CombineUrl(new Uri(spfile.ParentFolder.ParentWeb.Url).AbsoluteUri, spfile.Url);
			}
			if (item is SPList)
			{
				SPList splist = (SPList)item;
				return splist.ParentWeb.GetServerRelativeUrlFromUrl(splist.RootFolderUrl);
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

		// Token: 0x060112B4 RID: 70324 RVA: 0x006A918A File Offset: 0x006A738A
		internal static SPFolder GetParentFolder(SPFile file, SPFolder folder)
		{
			if (file != null)
			{
				return file.ParentFolder;
			}
			if (folder != null)
			{
				return folder.ParentFolder;
			}
			return null;
		}

		// Token: 0x060112B5 RID: 70325 RVA: 0x006A91A4 File Offset: 0x006A73A4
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

		// Token: 0x060112B6 RID: 70326 RVA: 0x006A91F0 File Offset: 0x006A73F0
		internal static string GetParentItemUrl(string inputUrl)
		{
			string text = null;
			if (string.IsNullOrEmpty(inputUrl))
			{
				return text;
			}
			inputUrl = inputUrl.Trim();
			if (inputUrl.EndsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				inputUrl = inputUrl.TrimEnd(new char[] { '/' });
			}
			if (string.IsNullOrEmpty(inputUrl))
			{
				return text;
			}
			int num = inputUrl.LastIndexOf('/');
			if (num < 1)
			{
				return text;
			}
			return inputUrl.Substring(0, num);
		}

		// Token: 0x060112B7 RID: 70327 RVA: 0x006A9258 File Offset: 0x006A7458
		internal static SPListItem GetItemHelpCollection(SPListItem item)
		{
			string url = item.ParentList.RootFolder.Url;
			string url2 = item.Url;
			string text = url2.Replace(url, string.Empty);
			if (text.StartsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				text = text.TrimStart(new char[] { '/' });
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
			string text2 = SPUrlUtility.CombineUrl(item.ParentList.RootFolderUrl, text.Substring(0, num));
			return item.ParentList.ParentWeb.GetItem(text2, false, false, false, new string[0]);
		}
	}
}
