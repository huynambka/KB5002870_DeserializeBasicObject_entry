using System;
using System.Collections;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Threading;
using System.Web;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class SMReportsData : DataAdapter
{
	private const string DefaultPage = "default.aspx";

	private const string CrossListQueryFieldResult = "FileRef";

	private const string UrlSeperator = ",";

	private SMDataSource siteMgmtDataSource;

	private SMQueryParams crossListQueryParams;

	private SPWeb webScope;

	private SPWeb cultureWeb;

	private string sourceUrls;

	private string targetId;

	private string targetUrl;

	private string failedUrls = string.Empty;

	private string successUrls;

	private string brokenLinkUrl = string.Empty;

	private string recoveryinstructions = string.Empty;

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

	public SMReportsData(SMDataSource siteManagerDataSource)
	{
		siteMgmtDataSource = siteManagerDataSource;
		crossListQueryParams = siteMgmtDataSource.QueryParams;
		UseRootWebCulture = true;
	}

	public override int Fill(DataSet dataSet)
	{
		int result = 0;
		if (dataSet == null)
		{
			return result;
		}
		if (siteMgmtDataSource.OverrideAndShowErrorReport)
		{
			result = FillErrorReport(dataSet);
		}
		else
		{
			if (crossListQueryParams == null)
			{
				return result;
			}
			if (dataSet.Tables[siteMgmtDataSource.SiteMgmtContext] == null)
			{
				DataTable table = CreateTable(dataSet);
				result = GetQueryResults(table);
			}
		}
		return result;
	}

	private DataTable CreateTable(DataSet dataSet)
	{
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		DataTable dataTable = dataSet.Tables[siteMgmtDataSource.SiteMgmtContext];
		if (dataTable != null)
		{
			return dataTable;
		}
		if (siteMgmtDataSource.ColumnDefinitions == null)
		{
			ULS.SendTraceTag(947155811u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMReportsData.CreateTable: Datasource Columndefinitions were null for context {0}", siteMgmtDataSource.SiteMgmtContext);
			throw new InvalidDataException(Resources.GetFormattedString("SmtnullDataError", "SMReportsData.CreateTable", siteMgmtDataSource.SiteMgmtContext));
		}
		dataTable = new DataTable(siteMgmtDataSource.SiteMgmtContext);
		dataTable.Locale = Thread.CurrentThread.CurrentUICulture;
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

	private int FillErrorReport(DataSet dataSet)
	{
		int result = 0;
		if (dataSet.Tables[siteMgmtDataSource.SiteMgmtContext] == null)
		{
			DataTable dataTable = CreateTable(dataSet);
			result = ((!string.IsNullOrEmpty(siteMgmtDataSource.ErrorContext)) ? LoadErrorLogResultsForUser(dataTable) : LoadMoveErrorResults(dataTable));
		}
		return result;
	}

	private int GetQueryResults(DataTable table)
	{
		//IL_0116: Expected O, but got Unknown
		//IL_020e: Expected O, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected O, but got Unknown
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Expected O, but got Unknown
		int num = 0;
		if (crossListQueryParams == null)
		{
			return num;
		}
		if (string.IsNullOrEmpty(crossListQueryParams.SmtScopeObjectId))
		{
			return num;
		}
		ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(crossListQueryParams.SmtScopeObjectId);
		if (objectSerializer.Web == null)
		{
			return num;
		}
		webScope = objectSerializer.Web;
		if (UseRootWebCulture)
		{
			cultureWeb = SPControl.GetContextWeb(HttpContext.Current);
			table.Locale = cultureWeb.Locale;
		}
		else
		{
			cultureWeb = webScope;
			table.Locale = webScope.Locale;
		}
		if (objectSerializer.Type == "SPList" || objectSerializer.Type == "SPFolder")
		{
			if (objectSerializer.List != null)
			{
				SPQuery val = new SPQuery();
				val.Query = crossListQueryParams.QueryText;
				val.ViewFields = GetViewFieldsXml();
				if (objectSerializer.Type == "SPFolder")
				{
					val.Folder = objectSerializer.Folder;
				}
				try
				{
					num = LoadQueryResults(table, objectSerializer.List, val);
				}
				catch (SPException ex)
				{
					SPException ex2 = ex;
					ULS.SendTraceTag(909259366u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMReportsData GetQueryResults - Query Execution threw SPException: {0}", ((Exception)(object)ex2).InnerException.Message);
				}
				catch (ArgumentException ex3)
				{
					ULS.SendTraceTag(909259367u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMReportsData GetQueryResults - Query Execution threw ArgumentException: {0}", ex3.Message);
				}
			}
		}
		else
		{
			SPSiteDataQuery val2 = new SPSiteDataQuery();
			val2.Lists = crossListQueryParams.ListBaseType;
			val2.Query = crossListQueryParams.QueryText;
			val2.ViewFields = crossListQueryParams.ViewFieldsXml;
			val2.Webs = (crossListQueryParams.IsRecursive ? "<Webs Scope=\"Recursive\"/>" : string.Empty);
			val2.RowLimit = crossListQueryParams.RowLimit;
			DataTable dataTable = null;
			try
			{
				dataTable = webScope.GetSiteData(val2);
				num = LoadQueryResults(table, dataTable);
			}
			catch (SPException ex4)
			{
				SPException ex5 = ex4;
				ULS.SendTraceTag(909259368u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMReportsData GetQueryResults - Query Execution threw SPException: {0}", (((Exception)(object)ex5).InnerException != null) ? ((Exception)(object)ex5).InnerException.Message : ((Exception)(object)ex5).Message);
			}
			catch (ArgumentException ex6)
			{
				ULS.SendTraceTag(909259369u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMReportsData GetQueryResults - Query Execution threw ArgumentException: {0}", ex6.Message);
			}
			catch (SqlException ex7)
			{
				ULS.SendTraceTag(947155812u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMReportsData GetQueryResults - Query Execution threw sqlException: {0}, {1}", ex7.Message, ex7.StackTrace);
			}
		}
		SQMReportsUtils.AddSqmStream(crossListQueryParams.QueryTitle, checked((uint)num));
		return num;
	}

	private static string GetViewFieldsXml()
	{
		StringBuilder stringBuilder = new StringBuilder(ContentIterator.ItemCoreViewFields, 1024);
		stringBuilder.Append(SiteManagerUtils.GetFieldRefXml("EncodedID"));
		stringBuilder.Append(SiteManagerUtils.GetFieldRefXml("TypeImage"));
		stringBuilder.Append(SiteManagerUtils.GetFieldRefXml("TypeId"));
		stringBuilder.Append(SiteManagerUtils.GetFieldRefXml("Title"));
		stringBuilder.Append(SiteManagerUtils.GetFieldRefXml("LastModified"));
		stringBuilder.Append(SiteManagerUtils.GetFieldRefXml("CreatedBy"));
		stringBuilder.Append(SiteManagerUtils.GetFieldRefXml("PublishingVariationGroupID"));
		return stringBuilder.ToString();
	}

	private int LoadQueryResults(DataTable userTable, DataTable urlTable)
	{
		int result = 0;
		string text = "#";
		if (userTable == null || urlTable == null)
		{
			return result;
		}
		if (urlTable.Rows == null)
		{
			return result;
		}
		if (webScope == null)
		{
			return result;
		}
		result = urlTable.Rows.Count;
		foreach (DataRow row in urlTable.Rows)
		{
			string text2 = row["FileRef"] as string;
			if (string.IsNullOrEmpty(text2))
			{
				continue;
			}
			string text3 = text2.Split(text.ToCharArray())[1];
			if (string.IsNullOrEmpty(text3))
			{
				continue;
			}
			string text4 = CommonUtilities.EnsureUrlStartsWithSlash(text3);
			SPWeb val = webScope;
			SPSite val2 = webScope.Site;
			if (crossListQueryParams.IsRecursive)
			{
				val = val2.OpenWeb(text4);
			}
			try
			{
				ObjectSerializer objectSerializerFromUrlSwallowExceptions = CommonUtilities.GetObjectSerializerFromUrlSwallowExceptions(text4, val);
				if (objectSerializerFromUrlSwallowExceptions == null)
				{
					continue;
				}
				DataRow dataRow2 = userTable.NewRow();
				foreach (string columnName in siteMgmtDataSource.ColumnDefinitions.ColumnNames)
				{
					string internalName = siteMgmtDataSource.ColumnDefinitions.GetInternalName(columnName);
					if (internalName.Equals("EncodedID"))
					{
						dataRow2[internalName] = objectSerializerFromUrlSwallowExceptions.Id;
					}
					else if (internalName.Equals("TypeImage"))
					{
						dataRow2[internalName] = objectSerializerFromUrlSwallowExceptions.Id;
					}
					else if (internalName.Equals("TypeId"))
					{
						dataRow2[internalName] = objectSerializerFromUrlSwallowExceptions.Type;
					}
					else if (internalName.Equals("Title"))
					{
						dataRow2[internalName] = objectSerializerFromUrlSwallowExceptions.Title;
					}
					else if (internalName.Equals("LastModified"))
					{
						string value = string.Empty;
						DateTime timeLastModified = objectSerializerFromUrlSwallowExceptions.TimeLastModified;
						if (!timeLastModified.Equals(DateTime.MinValue))
						{
							value = SPUtility.FormatDate(cultureWeb, timeLastModified, (SPDateFormat)0);
						}
						dataRow2[internalName] = value;
					}
				}
				userTable.Rows.Add(dataRow2);
			}
			catch (ArgumentException)
			{
			}
			finally
			{
				if (val != null && !val.ID.Equals(webScope.ID))
				{
					val.Close();
				}
			}
		}
		return result;
	}

	private int LoadQueryResults(DataTable userTable, SPList queryList, SPQuery query)
	{
		int numrecs = 0;
		if (userTable == null || queryList == null || query == null)
		{
			return numrecs;
		}
		if (webScope == null)
		{
			return numrecs;
		}
		ContentIterator contentIterator = new ContentIterator();
		contentIterator.ProcessListItems(queryList, query, checked(delegate(SPListItem item)
		{
			ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(item);
			DataRow dataRow = userTable.NewRow();
			foreach (string columnName in siteMgmtDataSource.ColumnDefinitions.ColumnNames)
			{
				string internalName = siteMgmtDataSource.ColumnDefinitions.GetInternalName(columnName);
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
				else if (internalName.Equals("Title"))
				{
					dataRow[internalName] = objectSerializer.Title;
				}
				else if (internalName.Equals("LastModified"))
				{
					string value = string.Empty;
					DateTime timeLastModified = objectSerializer.TimeLastModified;
					if (!timeLastModified.Equals(DateTime.MinValue))
					{
						value = SPUtility.FormatDate(cultureWeb, timeLastModified, (SPDateFormat)0);
					}
					dataRow[internalName] = value;
				}
				else if (internalName.Equals("CreatedBy"))
				{
					dataRow[internalName] = objectSerializer.CreatedBy;
				}
			}
			userTable.Rows.Add(dataRow);
			numrecs++;
		}), (SPListItem item, Exception e) => !(e is ArgumentException));
		return numrecs;
	}

	private int LoadErrorLogResultsForUser(DataTable table)
	{
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Invalid comparison between Unknown and I4
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Invalid comparison between Unknown and I4
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Invalid comparison between Unknown and I4
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Invalid comparison between Unknown and I4
		int num = 0;
		string errorContext = siteMgmtDataSource.ErrorContext;
		LongRunningOperationStatus[] array = null;
		if (!string.IsNullOrEmpty(errorContext) && errorContext.Contains("-"))
		{
			try
			{
				ArrayList arrayList = new ArrayList();
				LongRunningOperationStatus longRunningOperationStatus = LongRunningOperationStatus.GetJob(jobId: new Guid(errorContext), site: SPContext.Current.Site);
				if (longRunningOperationStatus != null)
				{
					arrayList.Add(longRunningOperationStatus);
					array = (LongRunningOperationStatus[])arrayList.ToArray(typeof(LongRunningOperationStatus));
				}
			}
			catch (ArgumentException)
			{
			}
			catch (FormatException)
			{
			}
		}
		if (array == null)
		{
			array = SiteManagerUtils.GetAllJobsForUser();
			if (array == null || array.Length <= 0)
			{
				return num;
			}
		}
		cultureWeb = SPControl.GetContextWeb(HttpContext.Current);
		table.Locale = cultureWeb.Locale;
		SPList list = null;
		if (!CommonUtilities.TryGetListByUrl(SPContext.Current.Site.RootWeb, "Long Running Operation Status", out list))
		{
			ULS.SendTraceTag(947549291u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMReportsData.LoadErrorLogResultsForUser - could not find LRO Status List:'{0}'", "Long Running Operation Status");
			throw new ArgumentNullException("Long Running Operation Status");
		}
		LongRunningOperationStatus[] array2 = array;
		foreach (LongRunningOperationStatus longRunningOperationStatus2 in array2)
		{
			SPListItem itemById = list.GetItemById(longRunningOperationStatus2.InternalId);
			DataRow dataRow = table.NewRow();
			ObjectSerializer objectSerializer = null;
			ParseSuccessData(((SPItem)itemById)["Sucesses Encountered"] as string);
			objectSerializer = ObjectSerializer.GetObjectSerializer(itemById);
			foreach (string columnName in siteMgmtDataSource.ColumnDefinitions.ColumnNames)
			{
				string internalName = siteMgmtDataSource.ColumnDefinitions.GetInternalName(columnName);
				SPFieldType columnType = siteMgmtDataSource.ColumnDefinitions.GetColumnType(columnName);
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
				else if (internalName.Equals("Target"))
				{
					dataRow[internalName] = targetUrl;
				}
				else if (internalName.Equals("ParentID"))
				{
					dataRow[internalName] = targetId;
				}
				else if (internalName.Equals("Source Urls"))
				{
					dataRow[internalName] = sourceUrls;
				}
				else if (internalName.Equals("Sucesses Encountered"))
				{
					dataRow[internalName] = recoveryinstructions;
				}
				else if (!string.IsNullOrEmpty(internalName))
				{
					string value = string.Empty;
					try
					{
						SPField field = ((SPItem)itemById).Fields.GetField(internalName);
						if (((SPItem)itemById)[internalName] != null)
						{
							value = (((int)field.Type != 2 && (int)field.Type != 3) ? field.GetFieldValueAsHtml(((SPItem)itemById)[internalName]) : field.GetValidatedString(((SPItem)itemById)[internalName]));
							if (cultureWeb != null && ((int)columnType == 4 || (int)columnType == 7))
							{
								try
								{
									DateTime dateTime = (DateTime)((SPItem)itemById)[internalName];
									value = SPUtility.FormatDate(cultureWeb, dateTime.ToUniversalTime(), (SPDateFormat)0);
								}
								catch (InvalidCastException)
								{
									ULS.SendTraceTag(947288169u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMReportsData.LoadErrorLogResultsForUser: Failed to cast column '{0}' from '{1}' to 'DateTime'", internalName, columnType);
								}
							}
						}
					}
					catch (SPException)
					{
						ULS.SendTraceTag(947288170u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMListItemData.LoadChildItems: Failed to retieve value for column='{0}'", internalName);
						value = Resources.GetString("SmtFailedToRetrieveValue");
					}
					dataRow[internalName] = value;
				}
				else
				{
					dataRow[internalName] = DBNull.Value;
				}
			}
			table.Rows.Add(dataRow);
			num = checked(num + 1);
		}
		return num;
	}

	private int LoadMoveErrorResults(DataTable userTable)
	{
		int result = 0;
		if (userTable == null)
		{
			return result;
		}
		LongRunningOperationStatus[] allDeadMoveItemsJobs = SiteManagerUtils.GetAllDeadMoveItemsJobs();
		if (allDeadMoveItemsJobs == null || allDeadMoveItemsJobs.Length <= 0)
		{
			return result;
		}
		result = allDeadMoveItemsJobs.Length;
		SPList list = null;
		if (!CommonUtilities.TryGetListByUrl(SPContext.Current.Site.RootWeb, "Long Running Operation Status", out list))
		{
			ULS.SendTraceTag(947549292u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMReportsData.LoadMoveErrorResults - could not find LRO Status List:'{0}'", "Long Running Operation Status");
			throw new ArgumentNullException("Long Running Operation Status");
		}
		LongRunningOperationStatus[] array = allDeadMoveItemsJobs;
		foreach (LongRunningOperationStatus longRunningOperationStatus in array)
		{
			SPListItem itemById = list.GetItemById(longRunningOperationStatus.InternalId);
			ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(itemById);
			string successesEncountered = longRunningOperationStatus.SuccessesEncountered;
			ParseSuccessData(successesEncountered);
			string value = string.Empty;
			string value2 = string.Empty;
			if (!string.IsNullOrEmpty(targetId))
			{
				ObjectSerializer objectSerializer2 = ObjectSerializer.GetObjectSerializer(targetId);
				if (objectSerializer2.Web != null)
				{
					value = objectSerializer2.Title;
					value2 = objectSerializer2.Url;
				}
			}
			try
			{
				DataRow dataRow = userTable.NewRow();
				foreach (string columnName in siteMgmtDataSource.ColumnDefinitions.ColumnNames)
				{
					string internalName = siteMgmtDataSource.ColumnDefinitions.GetInternalName(columnName);
					if (internalName.Equals("EncodedID"))
					{
						dataRow[internalName] = objectSerializer.Id;
					}
					else if (internalName.Equals("Job Title"))
					{
						dataRow[internalName] = "Move";
					}
					else if (internalName.Equals("Target"))
					{
						dataRow[internalName] = value;
					}
					else if (internalName.Equals("ParentID"))
					{
						dataRow[internalName] = targetId;
					}
					else if (internalName.Equals("Source Urls"))
					{
						dataRow[internalName] = sourceUrls;
					}
					else if (internalName.Equals("Target Url"))
					{
						dataRow[internalName] = value2;
					}
					else if (internalName.Equals("Successful Urls"))
					{
						dataRow[internalName] = successUrls;
					}
					else if (internalName.Equals("Failed Urls"))
					{
						dataRow[internalName] = failedUrls;
					}
					else if (internalName.Equals("Recovery"))
					{
						dataRow[internalName] = recoveryinstructions;
					}
				}
				userTable.Rows.Add(dataRow);
			}
			catch (ArgumentException)
			{
			}
		}
		return result;
	}

	private void ParseSuccessData(string xmlData)
	{
		if (string.IsNullOrEmpty(xmlData))
		{
			return;
		}
		sourceUrls = GetSuccessInfo(xmlData, "sU");
		string successInfo = GetSuccessInfo(xmlData, "iU");
		string[] array = sourceUrls.Split(",".ToCharArray());
		targetId = GetSuccessInfo(xmlData, "tI");
		targetUrl = GetSuccessInfo(xmlData, "tU");
		successUrls = GetSuccessInfo(xmlData, "mU");
		recoveryinstructions = GetSuccessInfo(xmlData, "Recovery");
		failedUrls = string.Empty;
		brokenLinkUrl = string.Empty;
		for (int i = 0; i < array.Length; i = checked(i + 1))
		{
			if (!successUrls.Contains(array[i]))
			{
				if (string.IsNullOrEmpty(brokenLinkUrl) && successInfo.Contains(array[i]))
				{
					brokenLinkUrl = array[i];
				}
				if (!string.IsNullOrEmpty(failedUrls))
				{
					failedUrls += ",";
				}
				failedUrls += array[i];
			}
		}
		if (string.IsNullOrEmpty(recoveryinstructions) && !string.IsNullOrEmpty(brokenLinkUrl))
		{
			recoveryinstructions = Resources.GetFormattedString("SmtMoveFailedInstruction1", brokenLinkUrl);
		}
	}

	private static string GetSuccessInfo(string xmlData, string tag)
	{
		StringBuilder stringBuilder = new StringBuilder();
		using StringReader input = new StringReader(xmlData);
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.ConformanceLevel = ConformanceLevel.Auto;
		xmlReaderSettings.IgnoreComments = true;
		xmlReaderSettings.IgnoreWhitespace = true;
		xmlReaderSettings.IgnoreProcessingInstructions = true;
		XmlReader xmlReader = XmlReader.Create(input, xmlReaderSettings);
		try
		{
			do
			{
				if (xmlReader.ReadToDescendant(tag) && xmlReader.NodeType == XmlNodeType.Element && xmlReader.LocalName == tag)
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(",");
					}
					stringBuilder.Append(xmlReader.ReadString());
				}
			}
			while (xmlReader.ReadToFollowing("success"));
		}
		catch (XmlException)
		{
			ULS.SendTraceTag(959736432u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "SMReportsData.GetSuccessInfo(): Malformed Xml in LRO Status data {0}", xmlData);
			return string.Empty;
		}
		return stringBuilder.ToString();
	}
}
