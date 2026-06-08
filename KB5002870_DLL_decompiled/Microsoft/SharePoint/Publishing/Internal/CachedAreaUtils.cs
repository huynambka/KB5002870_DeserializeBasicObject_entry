using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Xml;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal;

internal static class CachedAreaUtils
{
	internal const string DraftItemVisibilityColumnName = "ListProperty.DraftVersionVisibility";

	internal const string ItemLevelColumnName = "_Level";

	private const string FileRefColumnGuid = "{94f89715-e097-4e8b-ba79-ea02aa8b7adb}";

	private const string IdColumnName = "ID";

	private const string WebIdColumnName = "WebId";

	private const string ListIdColumnName = "ListId";

	private const string ScopeIdColumnName = "ScopeId";

	private const string UniqueIdColumnName = "UniqueId";

	private static readonly Guid ResourcePathKillSwitch = new Guid("43C4BA34-7092-4B5C-9C22-26DF8F508AB2");

	public static string GetAreaId(SPWeb web)
	{
		CommonUtilities.ConfirmNotNull(web, "web");
		if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(ResourcePathKillSwitch, "11/23/2016", "CachedAreaUtilsResourcePath"))
		{
			return web.ServerRelativePath.DecodedUrl.ToUpperInvariant();
		}
		return web.ServerRelativeUrl.ToUpperInvariant();
	}

	internal static SiteDataResults GetSiteData(SPWeb web, SPSiteDataQuery siteDataQuery, bool useSpQueryOnList)
	{
		if (useSpQueryOnList)
		{
			try
			{
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(siteDataQuery.Lists)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName("List");
				if (elementsByTagName.Count == 1)
				{
					XmlAttribute xmlAttribute = elementsByTagName[0].Attributes["Id"] ?? elementsByTagName[0].Attributes["ID"];
					if (xmlAttribute == null)
					{
						throw new ArgumentException();
					}
					Guid guid = new Guid(xmlAttribute.Value);
					SPList list = web.Lists[guid];
					XmlNodeList fieldsXml;
					List<XmlNode> deletedNodes;
					SPQuery sPQuery = GetSPQuery(list, siteDataQuery, out fieldsXml, out deletedNodes);
					CultureInfo currentUICulture = Thread.CurrentThread.CurrentUICulture;
					CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
					try
					{
						SPUtility.SetThreadCulture(web);
						bool partial;
						DataTable data;
						SPListItemCollection items = GetItems(web, list, sPQuery, out partial, out data);
						if (items != null)
						{
							SPUserEngagement.WriteLog("CBQ_SPListQuery", (Dictionary<string, object>)null);
							FormatDataTable(data, web, list, items, fieldsXml, deletedNodes);
							return new SiteDataResults(data, partial);
						}
					}
					finally
					{
						SPUtility.SetThreadCulture(currentCulture, currentUICulture);
					}
				}
			}
			catch (ArgumentNullException)
			{
			}
			catch (FormatException)
			{
			}
			catch (OverflowException)
			{
			}
			catch (ArgumentException)
			{
			}
		}
		SPUserEngagement.WriteLog("CBQ_NonSPListQuery", (Dictionary<string, object>)null);
		return new SiteDataResults(web.GetSiteData(siteDataQuery), isPartial: false);
	}

	private static SPQuery GetSPQuery(SPList list, SPSiteDataQuery query, out XmlNodeList fieldsXml, out List<XmlNode> deletedNodes)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		SPQuery val = new SPQuery();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml("<ViewFields>" + query.ViewFields + "</ViewFields>");
		deletedNodes = new List<XmlNode>();
		fieldsXml = xmlDocument.GetElementsByTagName("FieldRef");
		foreach (XmlNode item in fieldsXml)
		{
			XmlAttribute xmlAttribute = item.Attributes["ID"];
			if (xmlAttribute == null || string.IsNullOrEmpty(xmlAttribute.Value))
			{
				continue;
			}
			try
			{
				Guid guid = new Guid(xmlAttribute.Value);
				SPField val2 = list.Fields[guid];
				if (val2 != null)
				{
					XmlAttribute xmlAttribute2 = xmlDocument.CreateAttribute("Name");
					xmlAttribute2.Value = val2.InternalName;
					item.Attributes.SetNamedItem(xmlAttribute2);
				}
			}
			catch (ArgumentNullException)
			{
				deletedNodes.Add(item);
			}
			catch (ArgumentException)
			{
				deletedNodes.Add(item);
			}
			catch (FormatException)
			{
				deletedNodes.Add(item);
			}
			catch (OverflowException)
			{
				deletedNodes.Add(item);
			}
		}
		foreach (XmlNode deletedNode in deletedNodes)
		{
			deletedNode.ParentNode.RemoveChild(deletedNode);
		}
		val.ViewFields = xmlDocument.FirstChild.InnerXml;
		val.RowLimit = query.RowLimit;
		val.Query = query.Query;
		val.QueryThrottleMode = query.QueryThrottleMode;
		val.ViewAttributes = "Scope=\"RecursiveAll\" ";
		return val;
	}

	private static SPListItemCollection GetDataTable(SPList list, SPQuery query, out DataTable data)
	{
		SPListItemCollection items = list.GetItems(query);
		if (((SPBaseCollection)items).Count > 0)
		{
			data = items.GetDataTable();
		}
		else
		{
			data = new DataTable();
			data.Locale = CultureInfo.InvariantCulture;
		}
		return items;
	}

	private static SPListItemCollection GetItems(SPWeb web, SPList list, SPQuery query, out bool partial, out DataTable data)
	{
		SPListItemCollection items = null;
		bool isPartial = false;
		DataTable returnData = null;
		try
		{
			items = GetDataTable(list, query, out returnData);
		}
		catch (SPQueryThrottledException)
		{
			IndexedListQueryExecutionContext.ExecuteListQueryWithRetryAndFallback(web, list, query.ViewXml, (SPViewScope)2, delegate(string listCamlQuery, FieldIndexRef indexUsed, bool isPartialResults, IndexedListQueryExecutionContext context)
			{
				query.ViewXml = listCamlQuery;
				isPartial = isPartialResults;
				if (isPartialResults && indexUsed != null && indexUsed.IsNoIndex)
				{
					query.ItemIdQuery = true;
				}
				try
				{
					items = GetDataTable(list, query, out returnData);
				}
				catch (Exception result)
				{
					return result;
				}
				return (Exception)null;
			});
		}
		partial = isPartial;
		data = returnData;
		return items;
	}

	private static void FormatDataTable(DataTable data, SPWeb web, SPList list, SPListItemCollection items, XmlNodeList fieldsXml, List<XmlNode> deletedFields)
	{
		CheckColumns(data, fieldsXml, deletedFields);
		ConvertDataTableToString(data);
		ValidateDataTableRows(data, web, list, items);
	}

	private static void CheckColumns(DataTable data, XmlNodeList fieldsXml, List<XmlNode> deletedFields)
	{
		foreach (XmlNode item in fieldsXml)
		{
			XmlAttribute xmlAttribute = item.Attributes["Name"];
			XmlAttribute xmlAttribute2 = item.Attributes["ID"];
			if (xmlAttribute != null)
			{
				string value = xmlAttribute.Value;
				if (!string.IsNullOrEmpty(value) && !data.Columns.Contains(value))
				{
					data.Columns.Add(value);
				}
			}
			if (xmlAttribute2 != null && xmlAttribute != null)
			{
				string value2 = xmlAttribute2.Value;
				string value3 = xmlAttribute.Value;
				if (!string.IsNullOrEmpty(value2) && !string.IsNullOrEmpty(value3) && !data.Columns.Contains(value2) && data.Columns.Contains(value3))
				{
					data.Columns[value3].ColumnName = value2;
				}
			}
		}
		foreach (XmlNode deletedField in deletedFields)
		{
			XmlAttribute xmlAttribute3 = deletedField.Attributes["Name"];
			if (xmlAttribute3 != null)
			{
				string value4 = xmlAttribute3.Value;
				if (!string.IsNullOrEmpty(value4) && !data.Columns.Contains(value4))
				{
					data.Columns.Add(value4);
				}
			}
			XmlAttribute xmlAttribute4 = deletedField.Attributes["ID"];
			if (xmlAttribute4 != null)
			{
				string value5 = xmlAttribute4.Value;
				if (!string.IsNullOrEmpty(value5) && !data.Columns.Contains(value5))
				{
					data.Columns.Add(value5);
				}
			}
		}
	}

	private static void ConvertDataTableToString(DataTable data)
	{
		List<DataColumn> list = new List<DataColumn>();
		foreach (DataColumn column2 in data.Columns)
		{
			if (column2.DataType != typeof(string))
			{
				list.Add(column2);
			}
		}
		foreach (DataColumn item in list)
		{
			string columnName = item.ColumnName;
			string text = columnName + "-ConvertTemp";
			DataColumn column = new DataColumn(columnName, typeof(string));
			item.ColumnName = text;
			data.Columns.Add(column);
			foreach (DataRow row in data.Rows)
			{
				if (item.DataType == typeof(DateTime) && !(row[text] is DBNull))
				{
					row[columnName] = ((DateTime)row[text]).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
				}
				else
				{
					row[columnName] = row[text].ToString();
				}
			}
			data.Columns.Remove(text);
		}
	}

	private static void ValidateDataTableRows(DataTable data, SPWeb web, SPList list, SPListItemCollection items)
	{
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		string[] array = new string[5] { "ListProperty.DraftVersionVisibility", "ID", "WebId", "ListId", "{94f89715-e097-4e8b-ba79-ea02aa8b7adb}" };
		foreach (string text in array)
		{
			if (!data.Columns.Contains(text))
			{
				data.Columns.Add(text);
			}
		}
		string text2 = web.ServerRelativeUrl;
		if (!text2.EndsWith("/", StringComparison.Ordinal))
		{
			text2 += "/";
		}
		if (text2.StartsWith("/", StringComparison.Ordinal))
		{
			text2 = text2.Substring(1);
		}
		new Guid("{94f89715-e097-4e8b-ba79-ea02aa8b7adb}");
		for (int j = 0; j < ((SPBaseCollection)items).Count; j = checked(j + 1))
		{
			DataRow dataRow = data.Rows[j];
			SPListItem val = items[j];
			dataRow["WebId"] = web.ID.ToString();
			dataRow["ListId"] = list.ID.ToString();
			dataRow["ListProperty.DraftVersionVisibility"] = ((Enum)list.DraftVersionVisibility).ToString("d");
			dataRow["ID"] = ((SPItem)val)["ID"].ToString();
			dataRow["{94f89715-e097-4e8b-ba79-ea02aa8b7adb}"] = text2 + val.Url;
		}
	}
}
