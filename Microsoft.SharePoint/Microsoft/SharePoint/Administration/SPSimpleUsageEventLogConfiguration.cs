using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BA0 RID: 2976
	public sealed class SPSimpleUsageEventLogConfiguration
	{
		// Token: 0x06007E45 RID: 32325 RVA: 0x00398A24 File Offset: 0x00396C24
		private SPSimpleUsageEventLogConfiguration()
		{
		}

		// Token: 0x170024CB RID: 9419
		// (get) Token: 0x06007E46 RID: 32326 RVA: 0x00398A44 File Offset: 0x00396C44
		public static SPSimpleUsageEventLogConfiguration Instance
		{
			get
			{
				if (SPSimpleUsageEventLogConfiguration.instance == null || SPSimpleUsageEventLogConfiguration.instance.currentEventsSchema.Count == 0)
				{
					lock (SPSimpleUsageEventLogConfiguration.lockObject)
					{
						if (SPSimpleUsageEventLogConfiguration.instance == null || SPSimpleUsageEventLogConfiguration.instance.currentEventsSchema.Count == 0)
						{
							if (SPSimpleUsageEventLogConfiguration.instance != null && SPSimpleUsageEventLogConfiguration.instance.currentEventsSchema.Count == 0)
							{
								ULS.SendTraceTag(3716827U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Simple Usage Event Logging Monitoring for Events refresh Dictionary: The cache needs to be refreshed");
							}
							SPSimpleUsageEventLogConfiguration.instance = new SPSimpleUsageEventLogConfiguration();
							SPSimpleUsageEventLogConfiguration.instance.AddLogEventSchema();
						}
					}
				}
				return SPSimpleUsageEventLogConfiguration.instance;
			}
		}

		// Token: 0x170024CC RID: 9420
		// (get) Token: 0x06007E47 RID: 32327 RVA: 0x00398B0C File Offset: 0x00396D0C
		public IReadOnlyDictionary<string, Dictionary<string, SPPersistedColumnDefinition>> EventsSchemaDefinition
		{
			get
			{
				return this.currentEventsSchema;
			}
		}

		// Token: 0x170024CD RID: 9421
		// (get) Token: 0x06007E48 RID: 32328 RVA: 0x00398B14 File Offset: 0x00396D14
		internal IReadOnlyDictionary<string, SimpleUsageEventData> EventsSettings
		{
			get
			{
				return this.currentEventsSettings;
			}
		}

		// Token: 0x06007E49 RID: 32329 RVA: 0x00398B1C File Offset: 0x00396D1C
		private void AddLogEventSchema()
		{
			try
			{
				string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("config\\SlapiProvider");
				string text = Path.Combine(currentGenericSetupPath, "SlapiEvents.xml");
				string text2 = Path.Combine(currentGenericSetupPath, "SlapiEvents.xsd");
				Dictionary<string, SimpleUsageEventData> dictionary = new Dictionary<string, SimpleUsageEventData>();
				Dictionary<string, Dictionary<string, SimpleUsagePropertySetting>> dictionary2 = SPSimpleUsageValidate.ValidateSimpleUsageEventSchema(text, text2, new Dictionary<string, List<SimpleUsagePropertySetting>>(), dictionary);
				this.currentEventsSettings = dictionary;
				foreach (string text3 in dictionary2.Keys)
				{
					Dictionary<string, SPPersistedColumnDefinition> dictionary3 = new Dictionary<string, SPPersistedColumnDefinition>();
					Dictionary<string, SimpleUsagePropertySetting> dictionary4 = dictionary2[text3];
					if (dictionary4 != null && dictionary4.Count > 0)
					{
						int num = 1;
						foreach (string text4 in dictionary4.Keys)
						{
							SqlDbType sqlPropertyType = SPSimpleUsageEventLogConfiguration.GetSqlPropertyType(dictionary4[text4].PropertyType);
							SqlDbType sqlDbType = sqlPropertyType;
							switch (sqlDbType)
							{
							case SqlDbType.Binary:
							case SqlDbType.Char:
								goto IL_00F8;
							case SqlDbType.Bit:
								goto IL_011A;
							default:
								switch (sqlDbType)
								{
								case SqlDbType.NChar:
								case SqlDbType.NVarChar:
									goto IL_00F8;
								case SqlDbType.NText:
									goto IL_011A;
								default:
									switch (sqlDbType)
									{
									case SqlDbType.VarBinary:
									case SqlDbType.VarChar:
										goto IL_00F8;
									default:
										goto IL_011A;
									}
									break;
								}
								break;
							}
							IL_0136:
							SPPersistedColumnDefinition sppersistedColumnDefinition;
							dictionary3.Add(text4, sppersistedColumnDefinition);
							num++;
							continue;
							IL_00F8:
							sppersistedColumnDefinition = new SPPersistedColumnDefinition(text4, sqlPropertyType, 4096, num, dictionary4[text4].EnumMaxRange);
							goto IL_0136;
							IL_011A:
							sppersistedColumnDefinition = new SPPersistedColumnDefinition(text4, sqlPropertyType, 0, num, dictionary4[text4].EnumMaxRange);
							goto IL_0136;
						}
					}
					this.currentEventsSchema.Add(text3, dictionary3);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(3716828U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Simple Usage Event Logging Error: " + ex.Message);
			}
		}

		// Token: 0x06007E4A RID: 32330 RVA: 0x00398D2C File Offset: 0x00396F2C
		private static SqlDbType GetSqlPropertyType(string propertyType)
		{
			if (SPSimpleUsageValidate.SupportedTypes.ContainsKey(propertyType))
			{
				return SPSimpleUsageValidate.SupportedTypes[propertyType];
			}
			return SqlDbType.VarChar;
		}

		// Token: 0x0400470B RID: 18187
		private static volatile SPSimpleUsageEventLogConfiguration instance;

		// Token: 0x0400470C RID: 18188
		private static object lockObject = new object();

		// Token: 0x0400470D RID: 18189
		private Dictionary<string, Dictionary<string, SPPersistedColumnDefinition>> currentEventsSchema = new Dictionary<string, Dictionary<string, SPPersistedColumnDefinition>>();

		// Token: 0x0400470E RID: 18190
		private Dictionary<string, SimpleUsageEventData> currentEventsSettings = new Dictionary<string, SimpleUsageEventData>();
	}
}
