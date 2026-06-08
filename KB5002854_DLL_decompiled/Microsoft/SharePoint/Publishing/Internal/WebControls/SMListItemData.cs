using System;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class SMListItemData : DataAdapter
{
	private const string BaseViewFields = "<FieldRef Name=\"ID\"/><FieldRef Name=\"PermMask\"/><FieldRef Name=\"Title\"/><FieldRef Name=\"FileLeafRef\"/><FieldRef Name=\"FSObjType\"/><FieldRef Name=\"Created_x0020_Date\"/><FieldRef Name=\"FileRef\"/><FieldRef Name=\"File_x0020_Type\"/><FieldRef Name=\"ContentTypeId\"/>";

	private SPWeb parentWeb;

	private SPWeb cultureWeb;

	private SMDataSource siteMgmtDataSource;

	private ObjectSerializer smtobject;

	private bool userootweb;

	private bool UseRootWebCulture
	{
		get
		{
			return userootweb;
		}
		set
		{
			userootweb = value;
		}
	}

	private SMListItemData()
	{
		UseRootWebCulture = false;
	}

	public SMListItemData(SMDataSource siteManagerDataSource)
	{
		siteMgmtDataSource = siteManagerDataSource;
		smtobject = ObjectSerializer.GetObjectSerializer(siteManagerDataSource.SiteMgmtContext);
		UseRootWebCulture = true;
	}

	public override int Fill(DataSet dataSet)
	{
		int result = 0;
		if (dataSet == null)
		{
			return result;
		}
		parentWeb = smtobject.Web;
		cultureWeb = null;
		if (UseRootWebCulture)
		{
			cultureWeb = SPControl.GetContextWeb(HttpContext.Current);
		}
		if (dataSet.Tables[siteMgmtDataSource.SiteMgmtContext] == null)
		{
			DataTable table = CreateTable(dataSet);
			result = LoadChildItems(table);
		}
		return result;
	}

	protected override void OnFillError(FillErrorEventArgs value)
	{
		base.OnFillError(value);
	}

	private DataTable CreateTable(DataSet dataSet)
	{
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		DataTable dataTable = dataSet.Tables[siteMgmtDataSource.SiteMgmtContext];
		if (dataTable != null)
		{
			return dataTable;
		}
		if (siteMgmtDataSource.ColumnDefinitions == null)
		{
			ULS.SendTraceTag(947155768u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMListItemData.CreateTable: Datasource Columndefinitions were null for context {0}", siteMgmtDataSource.SiteMgmtContext);
			throw new InvalidDataException(Resources.GetFormattedString("SmtnullDataError", "SMListItemData.CreateTable", siteMgmtDataSource.SiteMgmtContext));
		}
		dataTable = new DataTable(siteMgmtDataSource.SiteMgmtContext);
		dataTable.Locale = cultureWeb.Locale;
		foreach (string columnName in siteMgmtDataSource.ColumnDefinitions.ColumnNames)
		{
			string internalName = siteMgmtDataSource.ColumnDefinitions.GetInternalName(columnName);
			SPFieldType columnType = siteMgmtDataSource.ColumnDefinitions.GetColumnType(columnName);
			Type type = SMDataSource.MapSPFieldTypeToSystemType(columnType);
			type = Type.GetType("System.String");
			DataColumn column = new DataColumn(internalName, type);
			dataTable.Columns.Add(column);
		}
		dataSet.Tables.Add(dataTable);
		return dataTable;
	}

	private int LoadChildItems(DataTable table)
	{
		//IL_031a: Expected O, but got Unknown
		//IL_05df: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b7: Expected O, but got Unknown
		//IL_0704: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected O, but got Unknown
		//IL_07d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d9: Invalid comparison between Unknown and I4
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Expected O, but got Unknown
		//IL_08d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0519: Unknown result type (might be due to invalid IL or missing references)
		//IL_051e: Unknown result type (might be due to invalid IL or missing references)
		//IL_064c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0653: Invalid comparison between Unknown and I4
		//IL_0540: Unknown result type (might be due to invalid IL or missing references)
		//IL_0546: Invalid comparison between Unknown and I4
		//IL_0561: Unknown result type (might be due to invalid IL or missing references)
		//IL_0567: Invalid comparison between Unknown and I4
		//IL_0613: Unknown result type (might be due to invalid IL or missing references)
		//IL_0590: Unknown result type (might be due to invalid IL or missing references)
		//IL_0593: Invalid comparison between Unknown and I4
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Expected O, but got Unknown
		int result = 0;
		if (parentWeb == null)
		{
			return result;
		}
		string text = smtobject.Type;
		if (text.Equals("SPListItem"))
		{
			text = "SPList";
		}
		SPFolder val = null;
		SPList list = smtobject.List;
		if (text.Equals("SPFolder"))
		{
			val = smtobject.Folder;
		}
		SPQuery val2;
		bool flag;
		SPListItemCollection val7;
		checked
		{
			uint num = (uint)siteMgmtDataSource.PageSize;
			if (val != null)
			{
				siteMgmtDataSource.TotalRowCount = val.ItemCount;
			}
			else
			{
				siteMgmtDataSource.TotalRowCount = list.ItemCount;
			}
			val2 = new SPQuery();
			if (val != null)
			{
				val2.Folder = val;
			}
			val2.DatesInUtc = true;
			if (!string.IsNullOrEmpty(siteMgmtDataSource.SortExpression))
			{
				val2.Query = adjustSortExpression(siteMgmtDataSource.SortExpression);
				val2.RecurrenceOrderBy = true;
			}
			else if (list.IsThrottled)
			{
				val2.Query = ContentIterator.ItemEnumerationOrderByID;
			}
			if (!string.IsNullOrEmpty(siteMgmtDataSource.FilterExpression))
			{
				val2.Query += siteMgmtDataSource.FilterExpression;
			}
			val2.RowLimit = num;
			StringBuilder stringBuilder = new StringBuilder("<FieldRef Name=\"ID\"/><FieldRef Name=\"PermMask\"/><FieldRef Name=\"Title\"/><FieldRef Name=\"FileLeafRef\"/><FieldRef Name=\"FSObjType\"/><FieldRef Name=\"Created_x0020_Date\"/><FieldRef Name=\"FileRef\"/><FieldRef Name=\"File_x0020_Type\"/><FieldRef Name=\"ContentTypeId\"/>", 1024);
			string empty = string.Empty;
			foreach (string columnName in siteMgmtDataSource.ColumnDefinitions.ColumnNames)
			{
				if (columnName != "EncodedID")
				{
					empty = siteMgmtDataSource.ColumnDefinitions.GetInternalName(columnName);
					stringBuilder.Append(SiteManagerUtils.GetFieldRefXml(empty));
				}
			}
			if (list.Fields.Contains(FieldId.VariationGroupId))
			{
				stringBuilder.Append(SiteManagerUtils.GetFieldRefXml("PublishingVariationGroupID"));
			}
			val2.ViewFields = stringBuilder.ToString();
			SPListItemCollectionPosition val3 = null;
			int pageIndex = siteMgmtDataSource.PageIndex;
			try
			{
				if (pageIndex > 0)
				{
					val3 = (val2.ListItemCollectionPosition = new SPListItemCollectionPosition((string)siteMgmtDataSource.PagingInfoArray[pageIndex - 1]));
				}
			}
			catch (ArgumentOutOfRangeException ex)
			{
				ULS.SendTraceTag(930036022u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMListItemData.LoadChildItems: Encountered unknown page with index:{0}\n{1}", Convert.ToString(pageIndex, CultureInfo.InvariantCulture), ex.Message);
				val3 = (val2.ListItemCollectionPosition = FindPage(list, val2, pageIndex));
			}
			string text2 = Convert.ToString(num, CultureInfo.InvariantCulture);
			string text3 = ((val3 == null) ? string.Empty : val3.PagingInfo);
			object[] data = new object[4] { text2, siteMgmtDataSource.FilterExpression, siteMgmtDataSource.SortExpression, text3 };
			ULS.SendTraceTag(876114552u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SMListItemData.LoadChildItems: querying with page size='{0}'\nfilter='{1}'\n sort='{2}'\nPage position='{3}'", data);
			SPDocumentLibrary val6 = (SPDocumentLibrary)(object)((list is SPDocumentLibrary) ? list : null);
			flag = false;
			if (val6 != null && val6.ThumbnailsEnabled)
			{
				flag = true;
			}
			int num2 = 0;
			val7 = null;
			try
			{
				val7 = list.GetItems(val2);
				num2 = ((val7 != null) ? ((SPBaseCollection)val7).Count : 0);
			}
			catch (SPQueryThrottledException ex2)
			{
				SPQueryThrottledException ex3 = ex2;
				ULS.SendTraceTag(1714974772u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Monitorable, "List {0} in site {1} has too many items to display: {2}", list.Title, parentWeb.Url, ((Exception)(object)ex3).Message);
				return result;
			}
			if (num2 <= 0)
			{
				ULS.SendTraceTag(947288168u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SMListItemData.LoadChildItems: No results returned for query {0}", val2.Query);
				return result;
			}
			if (num2 < num)
			{
				siteMgmtDataSource.TotalRowCount = (int)num * pageIndex + num2;
			}
		}
		foreach (SPListItem item in (SPBaseCollection)val7)
		{
			SPListItem val8 = item;
			DataRow dataRow = table.NewRow();
			ObjectSerializer objectSerializer = null;
			if (val8.Folder != null && !siteMgmtDataSource.ShowListFolders)
			{
				continue;
			}
			bool flag2 = SiteManagerUtils.IsDocumentSetContentTypeId(val8.ContentTypeId);
			objectSerializer = ((val8.Folder == null || !val8.Folder.Exists || flag2) ? ObjectSerializer.GetObjectSerializer(val8) : ObjectSerializer.GetObjectSerializer(val8.Folder));
			foreach (string columnName2 in siteMgmtDataSource.ColumnDefinitions.ColumnNames)
			{
				string internalName = siteMgmtDataSource.ColumnDefinitions.GetInternalName(columnName2);
				if (internalName.Equals("EncodedID"))
				{
					dataRow[internalName] = objectSerializer.Id;
				}
				else if (internalName.Equals("TypeImage"))
				{
					dataRow[internalName] = objectSerializer.Id;
				}
				else if (internalName.Equals("TypeId"))
				{
					dataRow[internalName] = objectSerializer.Type;
				}
				else if (internalName.Equals("Category"))
				{
					dataRow[internalName] = DBNull.Value;
				}
				else if (!string.IsNullOrEmpty(internalName))
				{
					string text4 = string.Empty;
					try
					{
						SPFieldType columnType = siteMgmtDataSource.ColumnDefinitions.GetColumnType(columnName2);
						SPField field = ((SPItem)val8).Fields.GetField(internalName);
						if (((SPItem)val8)[internalName] != null)
						{
							if ((int)field.Type == 2)
							{
								text4 = field.GetValidatedString(((SPItem)val8)[internalName]);
							}
							else if ((int)field.Type == 3)
							{
								text4 = SPHttpUtility.HtmlEncode(field.GetValidatedString(((SPItem)val8)[internalName]));
							}
							else if (cultureWeb == null || (int)columnType != 4)
							{
								text4 = (((int)field.Type != 0) ? field.GetFieldValueAsHtml(((SPItem)val8)[internalName]) : SPHttpUtility.HtmlEncode(field.GetFieldValueAsHtml(((SPItem)val8)[internalName])));
							}
							else
							{
								try
								{
									DateTime dateTime = (DateTime)((SPItem)val8)[internalName];
									text4 = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(SPUtility.FormatDate(cultureWeb, dateTime, (SPDateFormat)0));
								}
								catch (InvalidCastException)
								{
									ULS.SendTraceTag(929459825u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMListItemData.LoadChildItems: Failed to cast column '{0}' from '{1}' to 'DateTime'", internalName, columnType);
								}
								finally
								{
									if (string.IsNullOrEmpty(text4))
									{
										text4 = field.GetFieldValueAsHtml(((SPItem)val8)[internalName]);
									}
								}
							}
						}
						else if ((int)field.Type == 12 && field.InternalName.Equals("URLwMenu") && objectSerializer.Type == "SPFolder")
						{
							text4 = objectSerializer.Title;
							ULS.SendTraceTag(947482167u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SMListItemData.LoadChildItems: Folder '{0}' used '{1}' as value for Url column '{2}'", objectSerializer.Id, text4, internalName);
						}
						if (field.Id == SPBuiltInFieldId.DocIcon)
						{
							text4 = objectSerializer.Id;
						}
						else if (field.Id == SPBuiltInFieldId.LinkFilename || field.Id == SPBuiltInFieldId.LinkFilenameNoMenu)
						{
							if ((int)val8.FileSystemObjectType == 0)
							{
								if (text4.LastIndexOf(".", StringComparison.Ordinal) > 0)
								{
									text4 = text4.Substring(0, text4.LastIndexOf(".", StringComparison.Ordinal));
								}
								if (objectSerializer.IsDefaultPage)
								{
									text4 += Resources.GetString("SmtMarkAsDefault");
								}
							}
						}
						else if (field.Id == FieldId.AssociatedContentType)
						{
							char[] separator = new char[1] { ',' };
							string text5 = string.Empty;
							try
							{
								if (!string.IsNullOrEmpty(text4))
								{
									text5 = text4.Split(separator)[0];
								}
							}
							catch (ArgumentException)
							{
								text5 = text4;
							}
							catch (NullReferenceException)
							{
								text5 = text4;
							}
							text4 = text5;
						}
						else if (field.Id == SPBuiltInFieldId.PreviewOnForm)
						{
							text4 = string.Empty;
							if ((int)val8.FileSystemObjectType == 0 && flag)
							{
								string serverRelativeUrl = objectSerializer.File.ServerRelativeUrl;
								checked
								{
									string text6 = serverRelativeUrl.Substring(serverRelativeUrl.LastIndexOf('/') + 1);
									serverRelativeUrl = serverRelativeUrl.Substring(0, serverRelativeUrl.LastIndexOf('/'));
									string text7 = text6.Substring(text6.LastIndexOf('.') + 1);
									text6 = text6.Substring(0, text6.LastIndexOf('.'));
									text6 = text6 + "_" + text7 + ".jpg";
									string text8 = SPHttpUtility.HtmlUrlAttributeEncode(serverRelativeUrl + "/_w/" + text6);
									string text9 = SPHttpUtility.HtmlUrlAttributeEncode(field.Title);
									text4 = "<img src='" + text8 + "' alt='" + text9 + "'/>";
								}
							}
						}
						else if (field.Id == SPBuiltInFieldId.ThumbnailOnForm)
						{
							text4 = string.Empty;
							if ((int)val8.FileSystemObjectType == 0 && flag)
							{
								string serverRelativeUrl2 = objectSerializer.File.ServerRelativeUrl;
								checked
								{
									string text10 = serverRelativeUrl2.Substring(serverRelativeUrl2.LastIndexOf('/') + 1);
									serverRelativeUrl2 = serverRelativeUrl2.Substring(0, serverRelativeUrl2.LastIndexOf('/'));
									string text11 = text10.Substring(text10.LastIndexOf('.') + 1);
									text10 = text10.Substring(0, text10.LastIndexOf('.'));
									text10 = text10 + "_" + text11 + ".jpg";
									string text12 = SPHttpUtility.HtmlUrlAttributeEncode(serverRelativeUrl2 + "/_t/" + text10);
									string text13 = SPHttpUtility.HtmlUrlAttributeEncode(field.Title);
									text4 = "<img src='" + text12 + "' alt='" + text13 + "'/>";
								}
							}
						}
					}
					catch (SPException ex7)
					{
						SPException ex8 = ex7;
						ULS.SendTraceTag(876114553u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMListItemData.LoadChildItems: Failed to retieve value for column='{0}' because '{1}'", internalName, ((Exception)(object)ex8).Message);
						text4 = Resources.GetString("SmtFailedToRetrieveValue");
					}
					catch (ArgumentException ex9)
					{
						ULS.SendTraceTag(959997233u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMListItemData.LoadChildItems: Failed to retieve value for column='{0}' because '{1}'", internalName, ex9.Message);
						text4 = Resources.GetString("SmtFailedToRetrieveValue");
					}
					dataRow[internalName] = text4;
				}
				else
				{
					dataRow[internalName] = DBNull.Value;
				}
			}
			table.Rows.Add(dataRow);
			val2.ListItemCollectionPosition = val7.ListItemCollectionPosition;
			if (checked(result++) <= siteMgmtDataSource.MaxRows || siteMgmtDataSource.MaxRows <= 0)
			{
				objectSerializer.Release();
				continue;
			}
			break;
		}
		if (val2.ListItemCollectionPosition != null)
		{
			siteMgmtDataSource.PagingInfoArray.Add(val2.ListItemCollectionPosition.PagingInfo);
		}
		return result;
	}

	internal static string adjustSortExpression(string sortExpression)
	{
		string result = sortExpression;
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(sortExpression)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlNamespaceManager nsmgr = new XmlNamespaceManager(xmlDocument.NameTable);
		XmlNode xmlNode = xmlDocument.DocumentElement.SelectSingleNode("/OrderBy/child::FieldRef[@Name='LinkFilename']", nsmgr);
		if (xmlNode == null)
		{
			xmlNode = xmlDocument.DocumentElement.SelectSingleNode("/OrderBy/child::FieldRef[@Name='DocIcon']", nsmgr);
		}
		if (xmlNode != null)
		{
			XmlElement xmlElement = xmlDocument.CreateElement("FieldRef");
			XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("Name");
			xmlAttribute.Value = "FSObjType";
			xmlElement.Attributes.Append(xmlAttribute);
			XmlAttribute xmlAttribute2 = xmlDocument.CreateAttribute("Ascending");
			if (xmlNode.Attributes["Ascending"] == null || xmlNode.Attributes["Ascending"].Value.Equals("TRUE"))
			{
				xmlAttribute2.Value = "FALSE";
			}
			else
			{
				xmlAttribute2.Value = "TRUE";
			}
			xmlElement.Attributes.Append(xmlAttribute2);
			XmlNode xmlNode2 = xmlDocument.DocumentElement.SelectSingleNode("/OrderBy");
			xmlNode2.InsertBefore(xmlElement, xmlNode);
			result = xmlDocument.OuterXml;
		}
		return result;
	}

	private SPListItemCollectionPosition FindPage(SPList list, SPQuery query, int pageidx)
	{
		SPListItemCollectionPosition val = null;
		siteMgmtDataSource.PagingInfoArray.Clear();
		query.ListItemCollectionPosition = null;
		SPListItemCollection val2 = null;
		for (int i = 0; i <= pageidx; i = checked(i + 1))
		{
			val2 = list.GetItems(query);
			if (val2.ListItemCollectionPosition != null)
			{
				val = (query.ListItemCollectionPosition = val2.ListItemCollectionPosition);
				siteMgmtDataSource.PagingInfoArray.Add(val.PagingInfo);
			}
		}
		return val;
	}
}
