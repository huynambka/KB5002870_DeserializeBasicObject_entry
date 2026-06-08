using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

public sealed class SPSimpleUsageEventLogConfiguration
{
	private static volatile SPSimpleUsageEventLogConfiguration instance;

	private static object lockObject = new object();

	private Dictionary<string, Dictionary<string, SPPersistedColumnDefinition>> currentEventsSchema = new Dictionary<string, Dictionary<string, SPPersistedColumnDefinition>>();

	private Dictionary<string, SimpleUsageEventData> currentEventsSettings = new Dictionary<string, SimpleUsageEventData>();

	public static SPSimpleUsageEventLogConfiguration Instance
	{
		get
		{
			if (instance == null || instance.currentEventsSchema.Count == 0)
			{
				lock (lockObject)
				{
					if (instance == null || instance.currentEventsSchema.Count == 0)
					{
						if (instance != null && instance.currentEventsSchema.Count == 0)
						{
							ULS.SendTraceTag(3716827u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Simple Usage Event Logging Monitoring for Events refresh Dictionary: The cache needs to be refreshed");
						}
						instance = new SPSimpleUsageEventLogConfiguration();
						instance.AddLogEventSchema();
					}
				}
			}
			return instance;
		}
	}

	public IReadOnlyDictionary<string, Dictionary<string, SPPersistedColumnDefinition>> EventsSchemaDefinition => currentEventsSchema;

	internal IReadOnlyDictionary<string, SimpleUsageEventData> EventsSettings => currentEventsSettings;

	private SPSimpleUsageEventLogConfiguration()
	{
	}

	private void AddLogEventSchema()
	{
		try
		{
			string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("config\\SlapiProvider");
			string filePathName = Path.Combine(currentGenericSetupPath, "SlapiEvents.xml");
			string xsdPathName = Path.Combine(currentGenericSetupPath, "SlapiEvents.xsd");
			Dictionary<string, SimpleUsageEventData> eventData = new Dictionary<string, SimpleUsageEventData>();
			Dictionary<string, Dictionary<string, SimpleUsagePropertySetting>> dictionary = SPSimpleUsageValidate.ValidateSimpleUsageEventSchema(filePathName, xsdPathName, new Dictionary<string, List<SimpleUsagePropertySetting>>(), eventData);
			currentEventsSettings = eventData;
			foreach (string key in dictionary.Keys)
			{
				Dictionary<string, SPPersistedColumnDefinition> dictionary2 = new Dictionary<string, SPPersistedColumnDefinition>();
				Dictionary<string, SimpleUsagePropertySetting> dictionary3 = dictionary[key];
				if (dictionary3 != null && dictionary3.Count > 0)
				{
					int num = 1;
					foreach (string key2 in dictionary3.Keys)
					{
						SqlDbType sqlPropertyType = GetSqlPropertyType(dictionary3[key2].PropertyType);
						SPPersistedColumnDefinition value;
						switch (sqlPropertyType)
						{
						case SqlDbType.Binary:
						case SqlDbType.Char:
						case SqlDbType.NChar:
						case SqlDbType.NVarChar:
						case SqlDbType.VarBinary:
						case SqlDbType.VarChar:
							value = new SPPersistedColumnDefinition(key2, sqlPropertyType, 4096, num, dictionary3[key2].EnumMaxRange);
							break;
						default:
							value = new SPPersistedColumnDefinition(key2, sqlPropertyType, 0, num, dictionary3[key2].EnumMaxRange);
							break;
						}
						dictionary2.Add(key2, value);
						num++;
					}
				}
				currentEventsSchema.Add(key, dictionary2);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3716828u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Simple Usage Event Logging Error: " + ex.Message);
		}
	}

	private static SqlDbType GetSqlPropertyType(string propertyType)
	{
		if (SPSimpleUsageValidate.SupportedTypes.ContainsKey(propertyType))
		{
			return SPSimpleUsageValidate.SupportedTypes[propertyType];
		}
		return SqlDbType.VarChar;
	}
}
