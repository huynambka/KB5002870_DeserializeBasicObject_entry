using System;
using System.Collections;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal class WssReader
{
	public class WSSTransferMetadata
	{
		private ArrayList wssList;

		internal ArrayList WSSLists => wssList;

		internal WSSTransferMetadata()
		{
			wssList = new ArrayList();
		}

		internal void AddWssList(WSSListMetadata wssListMetadata)
		{
			wssList.Add(wssListMetadata);
		}
	}

	public class WSSListMetadata
	{
		private ArrayList WssFieldMetadataArray;

		private int WssListType;

		private string rdbTableName;

		private string FieldUniqueIDColName;

		private string FieldIDColName;

		private DataSet WssListDataSet;

		internal int ListType => WssListType;

		internal string RDBTableName => rdbTableName;

		internal string FieldUniqueIDColumnName => FieldUniqueIDColName;

		internal string FieldIDColumnName => FieldIDColName;

		internal ArrayList Fields => WssFieldMetadataArray;

		internal DataSet WSSListDataSet => WssListDataSet;

		internal WSSListMetadata(int listType, string strRDBTableName, string strFieldUniqueIDColumnName, string strFieldIDColumnName, ReportingWSSFieldMetadataDataSet wssFieldMetadataData)
		{
			WssListType = listType;
			rdbTableName = strRDBTableName;
			FieldUniqueIDColName = strFieldUniqueIDColumnName;
			FieldIDColName = strFieldIDColumnName;
			WssFieldMetadataArray = new ArrayList();
			for (int i = 0; i < wssFieldMetadataData.WSSFieldMetadata.Count; i++)
			{
				ReportingWSSFieldMetadataDataSet.WSSFieldMetadataRow fieldRow = wssFieldMetadataData.WSSFieldMetadata[i];
				WssFieldMetadataArray.Add(new WSSFieldMetadata(WssListType, fieldRow));
			}
			WssListDataSet = BuildWSSListDataSet();
		}

		private DataSet BuildWSSListDataSet()
		{
			DataSet dataSet = new DataSet();
			dataSet.Locale = CultureInfo.InvariantCulture;
			DataTable dataTable = new DataTable(RDBTableName);
			dataTable.Locale = CultureInfo.InvariantCulture;
			dataSet.Tables.Add(dataTable);
			dataTable.Columns.Add(new DataColumn("ProjectUID", typeof(Guid), null, MappingType.Element));
			dataTable.Columns.Add(new DataColumn(FieldUniqueIDColumnName, typeof(Guid), null, MappingType.Element));
			dataTable.Columns.Add(new DataColumn(FieldIDColumnName, typeof(int), null, MappingType.Element));
			dataTable.Columns.Add(new DataColumn("IsFolder", typeof(bool), null, MappingType.Element));
			dataTable.Columns.Add(new DataColumn("ItemRelativeUrlPath", typeof(string), null, MappingType.Element));
			ArrayList fields = Fields;
			for (int i = 0; i < fields.Count; i++)
			{
				WSSFieldMetadata wSSFieldMetadata = (WSSFieldMetadata)fields[i];
				dataTable.Columns.Add(new DataColumn(wSSFieldMetadata.DBColumnName, wSSFieldMetadata.DataType, null, MappingType.Element));
			}
			dataTable.PrimaryKey = new DataColumn[2]
			{
				dataTable.Columns[0],
				dataTable.Columns[1]
			};
			return dataSet;
		}

		internal void ValidateWssListMetadata(Guid siteId, Guid projectUID, SPList splist)
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Expected I4, but got Unknown
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Expected O, but got Unknown
			int SharepointListType = (int)splist.BaseTemplate;
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				//IL_003d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0043: Unknown result type (might be due to invalid IL or missing references)
				//IL_0075: Unknown result type (might be due to invalid IL or missing references)
				//IL_0083: Unknown result type (might be due to invalid IL or missing references)
				for (int i = 0; i < WssFieldMetadataArray.Count; i++)
				{
					WSSFieldMetadata wSSFieldMetadata = (WSSFieldMetadata)WssFieldMetadataArray[i];
					try
					{
						SPField fieldByInternalName = splist.Fields.GetFieldByInternalName(wSSFieldMetadata.SPInternalName);
						wSSFieldMetadata.IsPresentOnSPList = true;
						if (wSSFieldMetadata.SPType != fieldByInternalName.Type)
						{
							throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The field: '{0}' on the list for project '{1}' should have type {2}. It was found having a different type ({3}).", wSSFieldMetadata.SPInternalName, projectUID, wSSFieldMetadata.SPType, fieldByInternalName.Type));
						}
					}
					catch (ArgumentException)
					{
						if (wSSFieldMetadata.IsOptional)
						{
							throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "[RDS] Prepare the transfer of SP list {0} for project '{1}'. Optional field {2} was missing from the SP list and was ignored.", new object[3]
							{
								SharepointListType,
								projectUID.ToString(string.Empty, CultureInfo.InvariantCulture),
								wSSFieldMetadata.SPInternalName
							}));
						}
						throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Failed to prepare the transfer of SP list {0} for project '{1}'. The field {2} was missing from the SP list and was ignored.", new object[3]
						{
							SharepointListType,
							projectUID.ToString(string.Empty, CultureInfo.InvariantCulture),
							wSSFieldMetadata.SPInternalName
						}));
					}
				}
			});
		}
	}

	public class WSSFieldMetadata
	{
		private string SharePointInternalName;

		private string DatabaseColumnName;

		private SPFieldType SharePointType;

		private SqlDbType DatabaseType;

		private Type FieldDataType;

		private bool FieldIsOptional;

		private bool FieldIsPresentOnSPList;

		private SPToSQLTypeCombination FieldTypeCombination;

		internal string SPInternalName => SharePointInternalName;

		internal SPFieldType SPType => SharePointType;

		internal Type DataType => FieldDataType;

		internal bool IsOptional => FieldIsOptional;

		internal SPToSQLTypeCombination TypeCombination => FieldTypeCombination;

		internal string DBColumnName => DatabaseColumnName;

		internal bool IsPresentOnSPList
		{
			get
			{
				return FieldIsPresentOnSPList;
			}
			set
			{
				FieldIsPresentOnSPList = value;
			}
		}

		internal WSSFieldMetadata(int sharepointListType, ReportingWSSFieldMetadataDataSet.WSSFieldMetadataRow fieldRow)
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			SharePointInternalName = fieldRow.SPInternalName;
			DatabaseColumnName = fieldRow.DBColumnName;
			SharePointType = GetSPTypeFromString(sharepointListType, SharePointInternalName, fieldRow.SPType);
			DatabaseType = GetSQLTypeFromString(sharepointListType, SharePointInternalName, fieldRow.SQLType);
			FieldIsOptional = fieldRow.IsOptional;
			FieldTypeCombination = GetSPToSQLTypeCombination(sharepointListType, SharePointInternalName, SharePointType, DatabaseType);
			FieldDataType = GetDataTypeFromSPToSQLTypeCombination(FieldTypeCombination);
		}

		private static SPFieldType GetSPTypeFromString(int sharepointListType, string strFieldName, string strSPType)
		{
			return (SPFieldType)(strSPType.ToUpperInvariant() switch
			{
				"ATTACHMENTS" => 19, 
				"BOOLEAN" => 8, 
				"CALCULATED" => 17, 
				"CHOICE" => 6, 
				"COUNTER" => 5, 
				"CURRENCY" => 10, 
				"DATETIME" => 4, 
				"GUID" => 14, 
				"INTEGER" => 1, 
				"LOOKUP" => 7, 
				"NOTE" => 3, 
				"NUMBER" => 9, 
				"TEXT" => 2, 
				"USER" => 20, 
				_ => throw new ArgumentException("Validation of WSS transfer metadata for list " + sharepointListType.ToString(CultureInfo.InvariantCulture) + " failed. Field " + strFieldName + " has a SP Type of " + strSPType + " which is not supported. Check the content of WSS transfer metadata (MSP_WSS_LIST_TRANSFER_METADATA table) on published DB"), 
			});
		}

		private static SqlDbType GetSQLTypeFromString(int sharepointListType, string strFieldName, string strSQLType)
		{
			return strSQLType.ToUpperInvariant() switch
			{
				"UNIQUEIDENTIFIER" => SqlDbType.UniqueIdentifier, 
				"BIT" => SqlDbType.Bit, 
				"NVARCHAR" => SqlDbType.NVarChar, 
				"INT" => SqlDbType.Int, 
				"DATETIME" => SqlDbType.DateTime, 
				"FLOAT" => SqlDbType.Float, 
				_ => throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Validation of WSS transfer metadata for list {0} failed. Field {1} has a SQL Type of {2} which is not supported. Check the content of WSS transfer metadata (MSP_WSS_LIST_TRANSFER_METADATA table) on published DB", new object[3] { sharepointListType, strFieldName, strSQLType })), 
			};
		}

		private static Type GetDataTypeFromSPToSQLTypeCombination(SPToSQLTypeCombination typeCombination)
		{
			switch (typeCombination)
			{
			case SPToSQLTypeCombination.AttachmentsToInt:
			case SPToSQLTypeCombination.CounterToInt:
			case SPToSQLTypeCombination.IntegerToInt:
				return typeof(int);
			case SPToSQLTypeCombination.GuidToUniqueidentifier:
				return typeof(Guid);
			case SPToSQLTypeCombination.CalculatedToFloat:
			case SPToSQLTypeCombination.CurrencyToFloat:
			case SPToSQLTypeCombination.NumberToFloat:
				return typeof(double);
			case SPToSQLTypeCombination.BooleanToBit:
				return typeof(bool);
			case SPToSQLTypeCombination.DatetimeToDatetime:
			case SPToSQLTypeCombination.DatetimeToUTC:
				return typeof(DateTime);
			case SPToSQLTypeCombination.CalculatedToNVarChar:
			case SPToSQLTypeCombination.ChoiceToNVarChar:
			case SPToSQLTypeCombination.LookupToNVarChar:
			case SPToSQLTypeCombination.TextToNVarChar:
			case SPToSQLTypeCombination.UserToNVarChar:
			case SPToSQLTypeCombination.NoteToNVarChar:
				return typeof(string);
			default:
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Cannot validate data from from SP list for type conversion of {0}", new object[1] { typeCombination }));
			}
		}

		private static SPToSQLTypeCombination GetSPToSQLTypeCombination(int sharepointListType, string strFieldName, SPFieldType sharepointType, SqlDbType sqlType)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0003: Invalid comparison between Unknown and I4
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Invalid comparison between Unknown and I4
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Invalid comparison between Unknown and I4
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Invalid comparison between Unknown and I4
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Invalid comparison between Unknown and I4
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Invalid comparison between Unknown and I4
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Invalid comparison between Unknown and I4
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Invalid comparison between Unknown and I4
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Invalid comparison between Unknown and I4
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Invalid comparison between Unknown and I4
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Invalid comparison between Unknown and I4
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Invalid comparison between Unknown and I4
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Invalid comparison between Unknown and I4
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Invalid comparison between Unknown and I4
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Invalid comparison between Unknown and I4
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			if ((int)sharepointType == 19 && sqlType == SqlDbType.Int)
			{
				return SPToSQLTypeCombination.AttachmentsToInt;
			}
			if ((int)sharepointType == 8 && sqlType == SqlDbType.Bit)
			{
				return SPToSQLTypeCombination.BooleanToBit;
			}
			if ((int)sharepointType == 17 && sqlType == SqlDbType.NVarChar)
			{
				return SPToSQLTypeCombination.CalculatedToNVarChar;
			}
			if ((int)sharepointType == 17 && sqlType == SqlDbType.Float)
			{
				return SPToSQLTypeCombination.CalculatedToFloat;
			}
			if ((int)sharepointType == 6 && sqlType == SqlDbType.NVarChar)
			{
				return SPToSQLTypeCombination.ChoiceToNVarChar;
			}
			if ((int)sharepointType == 5 && sqlType == SqlDbType.Int)
			{
				return SPToSQLTypeCombination.CounterToInt;
			}
			if ((int)sharepointType == 10 && sqlType == SqlDbType.Float)
			{
				return SPToSQLTypeCombination.CurrencyToFloat;
			}
			if ((int)sharepointType == 4 && sqlType == SqlDbType.DateTime)
			{
				if (strFieldName == "Created" || strFieldName == "Modified")
				{
					return SPToSQLTypeCombination.DatetimeToUTC;
				}
				return SPToSQLTypeCombination.DatetimeToDatetime;
			}
			if ((int)sharepointType == 14 && sqlType == SqlDbType.UniqueIdentifier)
			{
				return SPToSQLTypeCombination.GuidToUniqueidentifier;
			}
			if ((int)sharepointType == 1 && sqlType == SqlDbType.Int)
			{
				return SPToSQLTypeCombination.IntegerToInt;
			}
			if ((int)sharepointType == 7 && sqlType == SqlDbType.NVarChar)
			{
				return SPToSQLTypeCombination.LookupToNVarChar;
			}
			if ((int)sharepointType == 9 && sqlType == SqlDbType.Float)
			{
				return SPToSQLTypeCombination.NumberToFloat;
			}
			if ((int)sharepointType == 2 && sqlType == SqlDbType.NVarChar)
			{
				return SPToSQLTypeCombination.TextToNVarChar;
			}
			if ((int)sharepointType == 20 && sqlType == SqlDbType.NVarChar)
			{
				return SPToSQLTypeCombination.UserToNVarChar;
			}
			if ((int)sharepointType == 3 && sqlType == SqlDbType.NVarChar)
			{
				return SPToSQLTypeCombination.NoteToNVarChar;
			}
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Validation of WSS transfer metadata for list {0} failed. Field {1} has a SP Type of {2} and a SQL Type of {3}. This is not a supported combination. Check the content of WSS transfer metadata (MSP_WSS_LIST_TRANSFER_METADATA table) on published DB", sharepointListType, strFieldName, sharepointType, sqlType));
		}
	}

	private const int MAXNVarCharLength = 255;

	private IPlatformContext platformContext;

	private WSSTransferMetadata wssTransferMetadata;

	public IPlatformContext Context
	{
		get
		{
			return platformContext;
		}
		set
		{
			platformContext = value;
			wssTransferMetadata = GetWssTransferMetadata();
		}
	}

	public WSSTransferMetadata WssTransferMetadata => wssTransferMetadata;

	private WSSTransferMetadata GetWssTransferMetadata()
	{
		WSSTransferMetadata wSSTransferMetadata = new WSSTransferMetadata();
		ReportingWSSListMetadataDataSet sPLists = platformContext.Dal.Operational.Admin.GetSPLists();
		for (int i = 0; i < sPLists.WSSListMetadata.Count; i++)
		{
			ReportingWSSListMetadataDataSet.WSSListMetadataRow wSSListMetadataRow = sPLists.WSSListMetadata[i];
			ReportingWSSFieldMetadataDataSet wSSTransferMetadata2 = platformContext.Dal.Operational.Admin.GetWSSTransferMetadata(wSSListMetadataRow.WSSListType);
			try
			{
				WSSListMetadata wssListMetadata = new WSSListMetadata(wSSListMetadataRow.WSSListType, wSSListMetadataRow.DBTableName, wSSListMetadataRow.FieldUniqueIDColumnName, wSSListMetadataRow.FieldIDColumnName, wSSTransferMetadata2);
				wSSTransferMetadata.AddWssList(wssListMetadata);
			}
			catch (Exception ex)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Failed to determine the RDS metadata for a SP List. SP list {0}. Error: {1}", new object[2]
				{
					wSSListMetadataRow.WSSListType,
					ex.ToString()
				}));
			}
		}
		return wSSTransferMetadata;
	}

	public SPWeb GetSPWebByProjectUid(Guid projectUID)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected O, but got Unknown
		Admin admin = new Admin(platformContext);
		if (!admin.TryGetServerRootURL(projectUID, out var wssServerRootURL, out var webName))
		{
			return null;
		}
		if (string.IsNullOrEmpty(wssServerRootURL.Trim()))
		{
			return null;
		}
		if (string.IsNullOrEmpty(webName.Trim()))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "WebName returned empty for project UID: '{0}'", new object[1] { projectUID }));
		}
		SPWeb spweb = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			string text = wssServerRootURL + "/" + webName;
			SPSite val = null;
			try
			{
				val = new SPSite(text);
				if (val == null)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Fail to create a SPSite for the url: '{0}'", new object[1] { text }));
				}
				spweb = val.OpenWeb();
				if (spweb == null)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Fail to create a web for the url: '{0}', and web: {1}", new object[2] { wssServerRootURL, webName }));
				}
			}
			finally
			{
				if (val != null)
				{
					val.Close();
				}
			}
		});
		return spweb;
	}

	private static SPList GetSPList(Guid projectUID, SPWeb spweb, int listType)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		SPList val = null;
		foreach (SPList item in (SPBaseCollection)spweb.Lists)
		{
			SPList val2 = item;
			if ((int)val2.BaseTemplate == listType && ((listType == 101 && !val2.IsSiteAssetsLibrary) || listType != 101))
			{
				if (val != null)
				{
					throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Project with UID '{0}' has more then one SPLists with template type {1}. WSS transfer can be done only for projects with only one list of this type", new object[2]
					{
						projectUID,
						listType.ToString(CultureInfo.InvariantCulture)
					}));
				}
				val = val2;
			}
		}
		return val;
	}

	private static string GetViewFields(WSSListMetadata wssListMetadata)
	{
		StringBuilder stringBuilder = new StringBuilder("");
		stringBuilder.Append("<FieldRef Name='ID'/>");
		stringBuilder.Append("<FieldRef Name='UniqueId'/>");
		stringBuilder.Append("<FieldRef Name='FileRef'/>");
		stringBuilder.Append("<FieldRef Name='FSObjType'/>");
		ArrayList fields = wssListMetadata.Fields;
		for (int i = 0; i < fields.Count; i++)
		{
			WSSFieldMetadata wSSFieldMetadata = (WSSFieldMetadata)fields[i];
			if (wSSFieldMetadata.IsPresentOnSPList)
			{
				stringBuilder.Append("<FieldRef Name='" + wSSFieldMetadata.SPInternalName + "'/>");
			}
		}
		return stringBuilder.ToString();
	}

	public DataSet GetReportingProjectWSSListData(Guid projectUID, SPWeb sharepointWeb, WSSListMetadata wssList)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		CodeToRunElevated val = null;
		DataSet wssWSSListDataSet = wssList.WSSListDataSet.Clone();
		if (sharepointWeb != null)
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_004a: Unknown result type (might be due to invalid IL or missing references)
					//IL_0050: Expected O, but got Unknown
					//IL_0088: Unknown result type (might be due to invalid IL or missing references)
					//IL_008e: Expected O, but got Unknown
					//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
					//IL_00e9: Invalid comparison between Unknown and I4
					SPList sPList = GetSPList(projectUID, sharepointWeb, wssList.ListType);
					if (sPList != null)
					{
						wssList.ValidateWssListMetadata(platformContext.Site.ID, projectUID, sPList);
						SPQuery val2 = new SPQuery();
						val2.ViewAttributes = "Scope='RecursiveAll'";
						val2.ViewFields = GetViewFields(wssList);
						SPListItemCollection items = sPList.GetItems(val2);
						foreach (SPListItem item in (SPBaseCollection)items)
						{
							SPListItem val3 = item;
							DataRow dataRow = wssWSSListDataSet.Tables[0].NewRow();
							dataRow[0] = projectUID;
							dataRow[1] = val3.UniqueId;
							dataRow[2] = ((SPItem)val3).ID;
							dataRow[3] = (int)val3.FileSystemObjectType == 1;
							dataRow[4] = val3.Url;
							ArrayList fields = wssList.Fields;
							for (int i = 0; i < fields.Count; i++)
							{
								WSSFieldMetadata wSSFieldMetadata = (WSSFieldMetadata)fields[i];
								if (wSSFieldMetadata.IsPresentOnSPList)
								{
									dataRow[i + 5] = GetFieldData(wssList.ListType, val3, wSSFieldMetadata.SPInternalName, wSSFieldMetadata.TypeCombination);
								}
							}
							wssWSSListDataSet.Tables[0].Rows.Add(dataRow);
						}
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		return wssWSSListDataSet;
	}

	private static object GetFieldData(int sharepointListType, SPListItem listItem, string fieldInternalName, SPToSQLTypeCombination typeCombination)
	{
		switch (typeCombination)
		{
		case SPToSQLTypeCombination.AttachmentsToInt:
			if (listItem.Attachments == null)
			{
				return 0;
			}
			return listItem.Attachments.Count;
		case SPToSQLTypeCombination.BooleanToBit:
		case SPToSQLTypeCombination.CounterToInt:
		case SPToSQLTypeCombination.CurrencyToFloat:
		case SPToSQLTypeCombination.DatetimeToDatetime:
		case SPToSQLTypeCombination.GuidToUniqueidentifier:
		case SPToSQLTypeCombination.IntegerToInt:
		case SPToSQLTypeCombination.NumberToFloat:
		{
			object obj = ((SPItem)listItem)[fieldInternalName];
			if (obj == null)
			{
				return DBNull.Value;
			}
			return obj;
		}
		case SPToSQLTypeCombination.CalculatedToFloat:
		{
			object obj = ((SPItem)listItem)[fieldInternalName];
			if (obj == null)
			{
				return DBNull.Value;
			}
			string text = obj.ToString();
			int num = text.IndexOf(";#", StringComparison.Ordinal);
			if (num >= 0)
			{
				text = text.Substring(num + 2);
			}
			double num2;
			try
			{
				num2 = System.Convert.ToDouble(text, CultureInfo.InvariantCulture);
			}
			catch (FormatException innerException)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Error validating SP list field. Invalid format when converting the field value. SP list {0}, item UID: {1}, field value: {2}, conversion type: {3}.", sharepointListType, listItem.UniqueId, text, typeCombination), innerException);
			}
			catch (OverflowException innerException2)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Error validating SP list field. Overflow error when converting the field value. SP list {0}, item UID: {1}, field value: {2}, conversion type: {3}.", sharepointListType, listItem.UniqueId, text, typeCombination), innerException2);
			}
			if (double.IsNaN(num2))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Error validating SP list field. Not a number obtained when converting the field value. SP list {0}, item UID: {1}, field value: {2}, conversion type: {3}.", sharepointListType, listItem.UniqueId, text, typeCombination));
			}
			return num2;
		}
		case SPToSQLTypeCombination.CalculatedToNVarChar:
		case SPToSQLTypeCombination.ChoiceToNVarChar:
		case SPToSQLTypeCombination.LookupToNVarChar:
		case SPToSQLTypeCombination.TextToNVarChar:
		{
			object obj = ((SPItem)listItem)[fieldInternalName];
			if (obj == null)
			{
				return DBNull.Value;
			}
			string text = obj.ToString();
			if (text.Length > 255)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Error transfering SP list field. Field value had to be truncated. SP list {0}, item UID: {1}, field value: {2}, conversion type: {3}.", sharepointListType, listItem.UniqueId, text, typeCombination));
			}
			return text;
		}
		case SPToSQLTypeCombination.UserToNVarChar:
		{
			object obj = ((SPItem)listItem)[fieldInternalName];
			if (obj == null)
			{
				return DBNull.Value;
			}
			string text = obj.ToString();
			int num = text.IndexOf(";#", StringComparison.Ordinal);
			if (num >= 0)
			{
				text = text.Substring(num + 2);
			}
			return text;
		}
		case SPToSQLTypeCombination.NoteToNVarChar:
		{
			object obj = ((SPItem)listItem)[fieldInternalName];
			if (obj == null)
			{
				return DBNull.Value;
			}
			return obj.ToString();
		}
		case SPToSQLTypeCombination.DatetimeToUTC:
		{
			object obj = ((SPItem)listItem)[fieldInternalName];
			if (obj == null)
			{
				return DBNull.Value;
			}
			if (!SPKillSwitch.IsActivated(WSSDataTransfer.s_WssTransferDateTimeToUTCKillSwitch, "11/3/2015", "Project_WssTransferDateTimeToUTCKillSwitch") && listItem.Web != null && listItem.Web.RegionalSettings != null && listItem.Web.RegionalSettings.TimeZone != null)
			{
				return listItem.Web.RegionalSettings.TimeZone.LocalTimeToUTC((DateTime)obj);
			}
			return obj;
		}
		default:
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Cannot validate data from from SP list for type conversion of {0}", new object[1] { typeCombination }));
		}
	}
}
