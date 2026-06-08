using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Xml;
using Microsoft.Office.Visio.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Visio.Server.Administration;

internal class ConfigStore
{
	private static readonly TrustedDataProvider[] DefaultTrustedDataProviders = new TrustedDataProvider[19]
	{
		CreateTrustedDataProvider("SQLOLEDB", DataProviderType.OleDb, "Microsoft SQL Server OLEDB Driver (MDAC)"),
		CreateTrustedDataProvider("SQLOLEDB.1", DataProviderType.OleDb, "Microsoft SQL Server OLEDB Driver (MDAC SQL Server 2000)"),
		CreateTrustedDataProvider("SQL Server", DataProviderType.Odbc, "Microsoft SQL Server ODBC Driver (MDAC)"),
		CreateTrustedDataProvider("SQL Server", DataProviderType.OdbcDsn, "Microsoft SQL Server ODBC DSN Driver (MDAC)"),
		CreateTrustedDataProvider("SQLOLEDB.1", DataProviderType.OdbcDsn, "Microsoft SQL Server OLEDB DSN Driver for ODBC"),
		CreateTrustedDataProvider("SQLNCLI", DataProviderType.OleDb, "Microsoft SQL Server OLEDB Driver (SNAC)"),
		CreateTrustedDataProvider("SQLNCLI.1", DataProviderType.OleDb, "Microsoft SQL Server OLEDB Driver (SNAC SQL Server 2005)"),
		CreateTrustedDataProvider("SQL Native Client", DataProviderType.Odbc, "Microsoft SQL Server ODBC Driver (SNAC)"),
		CreateTrustedDataProvider("SQL Native Client", DataProviderType.OdbcDsn, "Microsoft SQL Server ODBC DSN Driver (SNAC)"),
		CreateTrustedDataProvider("OraOLEDB.Oracle.1", DataProviderType.OleDb, "Oracle Provider for OLE DB"),
		CreateTrustedDataProvider("{Oracle in OraHome92}", DataProviderType.Odbc, "Oracle ODBC Driver for Oracle 9.2"),
		CreateTrustedDataProvider("Oracle in OraHome92", DataProviderType.OdbcDsn, "Oracle ODBC DSN Driver for Oracle 9.2"),
		CreateTrustedDataProvider("IBMDADB2", DataProviderType.OleDb, "IBM OLE DB Provider for DB2"),
		CreateTrustedDataProvider("{IBM DB2 ODBC DRIVER}", DataProviderType.Odbc, "IBM DB2 ODBC Driver"),
		CreateTrustedDataProvider("IBM DB2 ODBC DRIVER", DataProviderType.OdbcDsn, "IBM DB2 ODBC DSN Driver"),
		CreateTrustedDataProvider("MSDASQL.1", DataProviderType.Odbc, "Microsoft SQL ODBC Driver"),
		CreateTrustedDataProvider("MSDASQL.1", DataProviderType.OdbcDsn, "Microsoft SQL ODBC DSN Driver"),
		CreateTrustedDataProvider("WSSList", DataProviderType.Wss, "Microsoft SharePoint List"),
		CreateTrustedDataProvider(string.Format(CultureInfo.InvariantCulture, "Microsoft.Office.Visio.Server.EcsDataHandler, Microsoft.Office.Visio.Server, Version={0}, Culture=neutral, PublicKeyToken={1}", new object[2] { "16.0.0.0", "71e9bce111e9429c" }), DataProviderType.Addon, "Excel Web Services")
	};

	private VisioGraphicsServiceApplication serviceapp;

	private XmlDocument configDocument;

	private string configurationXml = string.Empty;

	internal ConfigStore(VisioGraphicsServiceApplication serviceApplication)
	{
		serviceapp = serviceApplication;
		ReInitialize();
	}

	internal static TrustedDataProvider CreateTrustedDataProvider(string providerId, DataProviderType providerType, string providerDescription)
	{
		TrustedDataProvider trustedDataProvider = new TrustedDataProvider();
		trustedDataProvider.DataProviderType = (int)providerType;
		trustedDataProvider.DataProviderId = providerId;
		trustedDataProvider.DataProviderTypeDescription = providerDescription;
		return trustedDataProvider;
	}

	internal static string FormatConfigurationXml(Dictionary<Guid, TrustedDataProvider> dataProviders, ServiceSettings services)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<VisioServiceSettings>");
		stringBuilder.Append("<Services>");
		stringBuilder.Append(services.Serialize());
		stringBuilder.Append("</Services>");
		stringBuilder.Append("<TrustedDataProviders>");
		foreach (Guid key in dataProviders.Keys)
		{
			TrustedDataProvider trustedDataProvider = dataProviders[key];
			stringBuilder.Append(trustedDataProvider.Serialize());
		}
		stringBuilder.Append("</TrustedDataProviders>");
		stringBuilder.Append("</VisioServiceSettings>");
		return stringBuilder.ToString();
	}

	internal static string SetDefaultConfiguration()
	{
		Dictionary<Guid, TrustedDataProvider> dictionary = new Dictionary<Guid, TrustedDataProvider>();
		ServiceSettings services = new ServiceSettings();
		TrustedDataProvider[] defaultTrustedDataProviders = DefaultTrustedDataProviders;
		foreach (TrustedDataProvider trustedDataProvider in defaultTrustedDataProviders)
		{
			dictionary.Add(trustedDataProvider.Id, trustedDataProvider);
		}
		return FormatConfigurationXml(dictionary, services);
	}

	internal void ReInitialize()
	{
		configurationXml = GetSerializedConfiguration();
		configDocument = new XmlDocument();
		VwaUtility.SafeLoadXml(configurationXml, configDocument);
	}

	internal void UpdateConfiguration(Dictionary<Guid, TrustedDataProvider> dataProviders, ServiceSettings services)
	{
		SetDeserializedConfiguration(FormatConfigurationXml(dataProviders, services));
	}

	internal Dictionary<Guid, TrustedDataProvider> GetDataProviders()
	{
		Dictionary<Guid, TrustedDataProvider> dictionary = new Dictionary<Guid, TrustedDataProvider>();
		foreach (XmlNode item in configDocument.SelectNodes("VisioServiceSettings/TrustedDataProviders/TrustedDataProvider"))
		{
			TrustedDataProvider trustedDataProvider = SettingsBase<TrustedDataProvider>.Deserialize(item.OuterXml);
			dictionary.Add(trustedDataProvider.Id, trustedDataProvider);
		}
		return dictionary;
	}

	internal ServiceSettings GetServiceSettings()
	{
		ServiceSettings result = null;
		IEnumerator enumerator = configDocument.SelectNodes("VisioServiceSettings/Services/ServiceSettings").GetEnumerator();
		try
		{
			if (enumerator.MoveNext())
			{
				XmlNode xmlNode = (XmlNode)enumerator.Current;
				result = SettingsBase<ServiceSettings>.Deserialize(xmlNode.OuterXml);
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		return result;
	}

	private string GetSerializedConfiguration()
	{
		if ((SPPersistedObject)(object)serviceapp == (SPPersistedObject)null || string.IsNullOrEmpty(serviceapp.ConfigurationXml))
		{
			throw new ArgumentException(StringResourceManager.GetString("GetVisioServiceApplicationFailed"));
		}
		return serviceapp.ConfigurationXml;
	}

	private void SetDeserializedConfiguration(string configXml)
	{
		serviceapp.ConfigurationXml = configXml;
		((SPPersistedObject)serviceapp).Update();
	}
}
