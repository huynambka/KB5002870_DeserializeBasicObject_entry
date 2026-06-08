using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Cryptography;
using System.ServiceModel;
using Microsoft.Office.Visio.Server.Administration;
using Microsoft.Office.Visio.Server.GraphicsServer;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.Data;

internal static class DataRefreshEngine
{
	internal static bool ForceRefresh
	{
		get
		{
			string strA = ConfigurationManager.AppSettings["ForceRefresh"];
			if (string.Compare(strA, "true", StringComparison.OrdinalIgnoreCase) == 0)
			{
				return true;
			}
			return false;
		}
	}

	internal static AddonDataSource[] GetAddonDataSources(Microsoft.Office.Visio.Server.Model.Page page)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between Unknown and I4
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		DataRecordsetList dataRecordsets = page.OwnerDocument.DataRecordsets;
		List<AddonDataSource> list = new List<AddonDataSource>();
		DataProviderManager dataProviderManager = DataProviderManager.CreateDataProviderManager(page, ignoreConfigChecks: false);
		checked
		{
			for (int i = 0; i < dataRecordsets.Count; i++)
			{
				DataRecordset dataRecordset = dataRecordsets[i];
				if (!dataRecordset.DataBindingsExistForPage(page) && !dataRecordset.DataBindingsExistForBackGroundPages(page))
				{
					continue;
				}
				DataProvider dataProvider = dataProviderManager.GetDataProvider((int)dataRecordset.Connection.ID);
				if (unchecked((int)dataProvider.ProviderType) == 6)
				{
					AddonDataSource val = new AddonDataSource();
					val.Id = (int)dataRecordset.Connection.ID;
					string text = null;
					TrustedDataProvider provider = ConfigStore.CreateTrustedDataProvider(dataProvider.ProviderId, dataProvider.ProviderType, string.Empty);
					text = SecurityUtility.MatchTrustedDataProvider(provider);
					if (text == null)
					{
						throw new FaultException<VisioGraphicsServiceFault>(VisioGraphicsService.GenerateException((FaultCode)22));
					}
					DbConnectionStringBuilder dbConnectionStringBuilder = new DbConnectionStringBuilder(useOdbcRules: true);
					dbConnectionStringBuilder.ConnectionString = dataRecordset.Connection.ConnectionString;
					dbConnectionStringBuilder.Add("DataModule", text);
					val.ConnectionString = dbConnectionStringBuilder.ToString();
					val.QueryString = dataRecordset.Command;
					if (string.IsNullOrEmpty(val.QueryString))
					{
						val.QueryString = dataRecordset.Connection.Command;
					}
					val.Data = GetDataStructure(dataRecordset);
					list.Add(val);
				}
			}
			if (list.Count > 0)
			{
				return list.ToArray();
			}
			return null;
		}
	}

	public static DataMode GetPageDataMode(Microsoft.Office.Visio.Server.Model.Page page)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Invalid comparison between Unknown and I4
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		DataMode val = (DataMode)0;
		Microsoft.Office.Visio.Server.Model.Page page2 = page;
		while (page2 != null && (int)val == 0)
		{
			bool flag = true;
			foreach (DataRecordset dataRecordset in page.OwnerDocument.DataRecordsets)
			{
				DataBindingType dataBindingTypeForPage = GetDataBindingTypeForPage(page2, dataRecordset);
				if (dataBindingTypeForPage != DataBindingType.None)
				{
					val = (DataMode)4;
					if (dataBindingTypeForPage == DataBindingType.UnTrusted)
					{
						flag = false;
						break;
					}
				}
			}
			if ((int)val == 4 && flag)
			{
				val = (DataMode)2;
			}
			page2 = page2.BackgroundPage;
		}
		if (!page.IsStatic())
		{
			val = (DataMode)(val | 1);
		}
		return val;
	}

	internal static string CalculateLinkedDataHashCode(Microsoft.Office.Visio.Server.Model.Page page)
	{
		string empty = string.Empty;
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		checked
		{
			using MemoryStream memoryStream = new MemoryStream();
			for (Microsoft.Office.Visio.Server.Model.Page page2 = page; page2 != null; page2 = page2.BackgroundPage)
			{
				for (int i = 0; i < page2.Shapes.Count; i++)
				{
					Shape shape = page2.Shapes[i];
					foreach (DataItem datum in shape.Data)
					{
						if (datum.DataLinked)
						{
							binaryFormatter.Serialize(memoryStream, datum.Value);
						}
					}
				}
			}
			memoryStream.Flush();
			using SHA256 sHA = SHA256.Create();
			byte[] inArray = sHA.ComputeHash(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);
			return Convert.ToBase64String(inArray);
		}
	}

	private static DataSet GetDataStructure(DataRecordset recordset)
	{
		IEnumerator<Microsoft.Office.Visio.Server.Model.DataColumn> columns = recordset.GetColumns();
		if (columns == null || !columns.MoveNext())
		{
			throw new InvalidOperationException();
		}
		DataSet dataSet = new DataSet();
		try
		{
			dataSet.Locale = CultureInfo.InvariantCulture;
			DataTable dataTable = new DataTable();
			dataSet.Tables.Add(dataTable);
			dataTable.Locale = CultureInfo.InvariantCulture;
			System.Data.DataColumn dataColumn = null;
			do
			{
				dataColumn = new System.Data.DataColumn(columns.Current.NameID);
				dataTable.Columns.Add(dataColumn);
			}
			while (columns.MoveNext());
			DataSet result = dataSet;
			dataSet = null;
			return result;
		}
		finally
		{
			dataSet?.Dispose();
		}
	}

	private static DataBindingType GetDataBindingTypeForPage(Microsoft.Office.Visio.Server.Model.Page page, DataRecordset recordset)
	{
		if (recordset.DataBindingsExistForPage(page) || recordset.DataBindingsExistForBackGroundPages(page))
		{
			DbConnectionStringBuilder dbConnectionStringBuilder = new DbConnectionStringBuilder(useOdbcRules: true);
			dbConnectionStringBuilder.ConnectionString = recordset.Connection.ConnectionString;
			if (dbConnectionStringBuilder.TryGetValue("Provider", out var value) && ((string)value).ToUpperInvariant().Equals("WSS"))
			{
				return DataBindingType.Trusted;
			}
			return DataBindingType.UnTrusted;
		}
		return DataBindingType.None;
	}
}
