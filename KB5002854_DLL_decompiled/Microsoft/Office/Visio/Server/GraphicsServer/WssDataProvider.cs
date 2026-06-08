using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.IO;
using System.ServiceModel;
using System.Text;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal sealed class WssDataProvider : DataProvider
{
	private const string WssListIdKey = "List";

	private const string WssViewIdKey = "View";

	private const string WssPathKey = "Database";

	private const int QueryRowLimitPerTime = 2000;

	private const char Pound = '#';

	private const char LParanth = '(';

	private const char RParanth = ')';

	private const char Underscore = '_';

	private const char LBracket = '[';

	private const char RBracket = ']';

	private const char Dot = '.';

	private const char Space = ' ';

	private const char Bang = '!';

	private const char Accent = '`';

	private object wssPath;

	private object wssListId;

	private object wssViewId;

	private StringBuilder stringBuilder = new StringBuilder();

	private XmlDocument xmlField = new XmlDocument();

	internal string WssListPath => wssPath.ToString();

	internal WssDataProvider(string providerId, DataProviderConnectionSettings connectionSettings)
		: base(providerId, connectionSettings)
	{
		base.ProviderType = (DataProviderType)5;
		string connectionString = base.ConnectionSettings.ActiveConnectionSettings.ConnectionString;
		DbConnectionStringBuilder dbConnectionStringBuilder = new DbConnectionStringBuilder(useOdbcRules: true);
		dbConnectionStringBuilder.ConnectionString = connectionString;
		dbConnectionStringBuilder.TryGetValue("Database", out wssPath);
		dbConnectionStringBuilder.TryGetValue("List", out wssListId);
		dbConnectionStringBuilder.TryGetValue("View", out wssViewId);
	}

	internal static Type ConvertSPFieldType(SPField fieldObj)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (fieldObj == null)
		{
			return null;
		}
		SPFieldType val = fieldObj.Type;
		if ((int)val == 17)
		{
			SPFieldCalculated val2 = (SPFieldCalculated)(object)((fieldObj is SPFieldCalculated) ? fieldObj : null);
			if (val2 == null)
			{
				return null;
			}
			val = val2.OutputType;
		}
		Type type = null;
		return TypeFromSPFieldType(val, fieldObj.InternalName);
	}

	internal override void ExecuteQuery()
	{
		ULS.SendTraceTag(1647601976u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering WssDataProvider.ExecuteQuery");
		Guid viewId = Guid.Empty;
		if (wssViewId != null)
		{
			viewId = new Guid(wssViewId.ToString());
		}
		DataTable dataTable = GetDataTable(wssPath.ToString(), new Guid(wssListId.ToString()), viewId);
		base.QueryResults.Tables.Add(dataTable);
		UpdateQueryState();
	}

	private static Type TypeFromSPFieldType(SPFieldType fieldType, string internalName)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Invalid comparison between Unknown and I4
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Invalid comparison between Unknown and I4
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected I4, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Invalid comparison between Unknown and I4
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected I4, but got Unknown
		if ((int)fieldType <= 21)
		{
			switch ((int)fieldType)
			{
			default:
				switch (fieldType - 19)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_00d4;
				}
				break;
			case 4:
				return typeof(DateTime);
			case 9:
			case 10:
				return typeof(double);
			case 1:
			case 5:
			case 8:
				break;
			case 0:
				goto IL_0093;
			case 14:
				return typeof(Guid);
			case 7:
				return (string.Compare(internalName, "File_x0020_Size", StringComparison.Ordinal) == 0) ? typeof(double) : typeof(string);
			case 2:
			case 3:
			case 6:
			case 11:
			case 12:
			case 13:
				goto IL_00d4;
			}
		}
		else
		{
			if ((int)fieldType == 24)
			{
				goto IL_0093;
			}
			if ((int)fieldType != 29)
			{
				goto IL_00d4;
			}
		}
		return typeof(int);
		IL_0093:
		return typeof(string);
		IL_00d4:
		return typeof(string);
	}

	private static string GetNextAvailableDisplayName(string displayName, DataColumnCollection columns)
	{
		int num = 1;
		bool flag = false;
		checked
		{
			string text;
			while (true)
			{
				text = displayName + num.ToString(CultureInfo.InvariantCulture);
				for (int i = 0; i < columns.Count; i++)
				{
					if (columns[i].Caption == text)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					break;
				}
				flag = false;
				num++;
			}
			return text;
		}
	}

	private static bool FieldIncluded(string wssFieldDisplayName, DataColumnCollection columns)
	{
		for (int i = 0; i < columns.Count; i = checked(i + 1))
		{
			if (columns[i].Caption == wssFieldDisplayName)
			{
				return true;
			}
		}
		return false;
	}

	private bool ExistInVisioDataColumns(string wssFieldDisplayName)
	{
		SortedDictionary<int, Query> sortedDictionary = base.Queries;
		using (SortedDictionary<int, Query>.ValueCollection.Enumerator enumerator = sortedDictionary.Values.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				Query current = enumerator.Current;
				Dictionary<string, Column> columns = current.Columns;
				foreach (Column value in columns.Values)
				{
					if (value.Name == wssFieldDisplayName)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private string MakeValidJetName(string displayName)
	{
		stringBuilder.Length = 0;
		if (displayName.Length > 64)
		{
			stringBuilder.Append(displayName, 0, 64);
		}
		else
		{
			stringBuilder.Append(displayName);
		}
		for (int i = 0; i < stringBuilder.Length; i = checked(i + 1))
		{
			char c = stringBuilder[i];
			if (c == '.')
			{
				stringBuilder[i] = '#';
			}
			else if (c == '[')
			{
				stringBuilder[i] = '(';
			}
			else if (c == ']')
			{
				stringBuilder[i] = ')';
			}
			else if (c < ' ' || c == '!' || c == '`')
			{
				stringBuilder[i] = '_';
			}
		}
		return stringBuilder.ToString();
	}

	private string RemoveControlChars(string value)
	{
		if (value == null || value.Length == 0)
		{
			return value;
		}
		stringBuilder.Length = 0;
		int length = value.Length;
		for (int i = 0; i < length; i = checked(i + 1))
		{
			char c = value[i];
			if ((c & 0xFFE0) == 0)
			{
				stringBuilder.Append('_');
			}
			else
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}

	private string GetDisplayName(string schemaXml)
	{
		VwaUtility.SafeLoadXml(RemoveControlChars(schemaXml), xmlField);
		XmlNode documentElement = xmlField.DocumentElement;
		return documentElement.Attributes["DisplayName"]?.Value;
	}

	private DataTable GetDataTable(string wssUrl, Guid listId, Guid viewId)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Expected O, but got Unknown
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Expected O, but got Unknown
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Invalid comparison between Unknown and I4
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Expected O, but got Unknown
		ULS.SendTraceTag(1647601977u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Entering WssDataProvider.GetDataTable");
		DataTable dataTable = null;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		try
		{
			SPSite val = new SPSite(wssUrl, SecurityUtility.GetUserTokenFromClaimsIdentity(new Uri(wssUrl)));
			try
			{
				SPWeb val2 = val.OpenWeb();
				SPList val3 = val2.Lists[listId];
				SPView val4 = null;
				if (viewId != Guid.Empty)
				{
					try
					{
						ULS.SendTraceTag(4015201u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "WssDataProvider.GetDataTable Getting the list view");
						val4 = val3.Views[new Guid(viewId.ToString())];
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1698183531u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Medium, "Unable to access WSS url {0} list {1} view {2}. Might be a Personal View.", wssUrl, listId.ToString(), viewId.ToString());
						ULSEvent.eventVsrvDataProviderConnectionFailed.Send(base.ConnectionSettings.ActiveConnectionSettings.ConnectionString, ex.ToString());
						throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)9));
					}
				}
				SPQuery val5 = new SPQuery();
				dataTable = new DataTable();
				dataTable.MinimumCapacity = 4000;
				dataTable.Locale = CultureInfo.InvariantCulture;
				if (val4 == null)
				{
					dataTable.TableName = val3.Title;
				}
				else
				{
					dataTable.TableName = val4.Title;
				}
				CamlHandler camlHandler = new CamlHandler();
				for (int i = 0; i < ((SPBaseCollection)val3.Fields).Count; i = checked(i + 1))
				{
					SPField val6 = val3.Fields[i];
					string displayName = GetDisplayName(val6.SchemaXml);
					string text = MakeValidJetName(displayName);
					if (!ExistInVisioDataColumns(text))
					{
						continue;
					}
					if (!FieldIncluded(text, dataTable.Columns))
					{
						camlHandler.AppendFieldRef(val6.InternalName);
						DataColumn dataColumn = dataTable.Columns.Add(val6.InternalName, ConvertSPFieldType(val6));
						dataColumn.Caption = text;
						continue;
					}
					string nextAvailableDisplayName = GetNextAvailableDisplayName(text, dataTable.Columns);
					if (ExistInVisioDataColumns(nextAvailableDisplayName))
					{
						camlHandler.AppendFieldRef(val6.InternalName);
						DataColumn dataColumn2 = dataTable.Columns.Add(val6.InternalName, ConvertSPFieldType(val6));
						dataColumn2.Caption = nextAvailableDisplayName;
					}
				}
				val5.ViewFields = camlHandler.ToString();
				SPListItemCollectionPosition val7 = null;
				val5.RowLimit = 2000u;
				val5.ListItemCollectionPosition = null;
				if (val4 != null)
				{
					val5.Query = val4.Query;
				}
				flag3 = val3.HasExternalDataSource;
				flag = flag3;
				SPServiceContext val8 = null;
				if (flag3)
				{
					val8 = SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, SPServiceContext.Current.SiteSubscriptionId);
					ULS.SendTraceTag(2430599u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Verbose, "Get external list service context successfully, context's SiteSubscriptionId={0}", val8.SiteSubscriptionId);
				}
				do
				{
					val5.ListItemCollectionPosition = val7;
					SPListItemCollection items = val3.GetItems(val5);
					DataTable listChunkDataTable = GetListChunkDataTable(val8, items, flag3);
					if (flag3)
					{
						SPServiceContextScope val9 = new SPServiceContextScope(val8);
						try
						{
							val7 = items.ListItemCollectionPosition;
						}
						finally
						{
							((IDisposable)val9)?.Dispose();
						}
					}
					else
					{
						val7 = items.ListItemCollectionPosition;
					}
					dataTable.BeginLoadData();
					dataTable.Load(listChunkDataTable.CreateDataReader(), LoadOption.Upsert);
					dataTable.EndLoadData();
				}
				while (val7 != null);
				flag2 = true;
				for (int j = 0; j < dataTable.Columns.Count; j = checked(j + 1))
				{
					DataColumn dataColumn3 = dataTable.Columns[j];
					if (val3.Fields.ContainsField(dataColumn3.Caption) && (int)val3.Fields.GetField(dataColumn3.Caption).Type == 11)
					{
						foreach (DataRow row in dataTable.Rows)
						{
							SPFieldUrlValue val10 = new SPFieldUrlValue(row[dataColumn3.Ordinal].ToString());
							row[dataColumn3.Ordinal] = val10.Url;
						}
					}
					dataColumn3.ColumnName = dataColumn3.Caption;
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			DataTable result = dataTable;
			dataTable = null;
			ULS.SendTraceTag(2430600u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.Medium, "Visio Services retrieves data from SharePoint list {0} successfully. the flag for list data retrieval = {1}", WssListPath, flag2);
			return result;
		}
		catch (UnauthorizedAccessException ex2)
		{
			ULSEvent.eventVsrvDataProviderConnectionFailed.Send(base.ConnectionSettings.ActiveConnectionSettings.ConnectionString, ex2.ToString());
			if (flag)
			{
				ULS.SendTraceTag(1943746u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.High, "The external content type's authentication configuration was not supported, and Visio Services can access SharePoint external list {0} used in this diagram. {1}", WssListPath, ex2.ToString());
				VisioGraphicsServiceFault val11 = VisioGraphicsService.GenerateException((FaultCode)108);
				val11.Details = GetFirstRecordsetName();
				throw new FaultException<VisioGraphicsServiceFault>(val11);
			}
			ULS.SendTraceTag(1702179382u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.High, "Visio Services was unable to connect to a SharePoint list {0} used in this diagram. {1}", WssListPath, ex2.ToString());
			throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)10));
		}
		catch (FileNotFoundException ex3)
		{
			ULS.SendTraceTag(1651077940u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.High, "The domain is incompatible between WSS list data provider site {0} and the requested diagram.", WssListPath);
			ULSEvent.eventVsrvDataProviderConnectionFailed.Send(base.ConnectionSettings.ActiveConnectionSettings.ConnectionString, ex3.ToString());
			throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)109));
		}
		catch (Exception ex4)
		{
			if (!flag2)
			{
				ULS.SendTraceTag(2430601u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.High, "Failed to retrieve the first data table from external list. Ignore this if this is VDW file. SharePoint list is {0}; exception is: {1}; exception call stack is: {2}", WssListPath, ex4.Message, ex4.StackTrace);
			}
			throw;
		}
		finally
		{
			dataTable?.Dispose();
		}
	}

	private DataTable GetListChunkDataTable(SPServiceContext externalListServiceContext, SPListItemCollection items, bool isExternalList)
	{
		//IL_0027: Expected O, but got Unknown
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected O, but got Unknown
		try
		{
			if (isExternalList)
			{
				SPServiceContextScope val = new SPServiceContextScope(externalListServiceContext);
				try
				{
					return items.GetDataTable();
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			return items.GetDataTable();
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			if (isExternalList)
			{
				ULS.SendTraceTag(1943745u, ULSCat.msoulscat_VSRV_DataConnection, ULSTraceLevel.High, "Either this is a VDW drawing with a non-supported external list or this is a VSDX drawing connecting to incorrectly configured SharePoint External List {0}: {1}", WssListPath, ((Exception)(object)ex2).Message);
				VisioGraphicsServiceFault detail = VisioGraphicsService.GenerateException((FaultCode)118);
				throw new FaultException<VisioGraphicsServiceFault>(detail);
			}
			throw;
		}
	}
}
