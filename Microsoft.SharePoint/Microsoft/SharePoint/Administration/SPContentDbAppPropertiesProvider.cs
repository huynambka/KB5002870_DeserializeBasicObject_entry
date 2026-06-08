using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Administration.AppDeployment;
using Microsoft.SharePoint.Administration.DatabaseProvider;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200069F RID: 1695
	internal class SPContentDbAppPropertiesProvider
	{
		// Token: 0x060042D7 RID: 17111 RVA: 0x00212090 File Offset: 0x00210290
		public SPContentDbAppPropertiesProvider()
		{
			this.serverNames = new Dictionary<string, string>();
			this.databaseProvider = DatabaseProviderFactory.Create(null);
		}

		// Token: 0x060042D8 RID: 17112 RVA: 0x002120AF File Offset: 0x002102AF
		public IEnumerable<IDictionary<string, object>> GetAppProperties(SPContentDatabase contentDb)
		{
			return this.QueryAppProperties(contentDb, SPContentDbAppPropertiesProvider.DatabaseAppPropertiesQuery).Union<IDictionary<string, object>>(this.QueryAppProperties(contentDb, SPContentDbAppPropertiesProvider.Access14AppPropertiesQuery));
		}

		// Token: 0x060042D9 RID: 17113 RVA: 0x00212344 File Offset: 0x00210544
		private IEnumerable<IDictionary<string, object>> QueryAppProperties(SPContentDatabase contentDb, string query)
		{
			using (SqlCommand command = new SqlCommand(query))
			{
				using (SqlDataReader dataReader = contentDb.SqlSession.ExecuteReader(command))
				{
					if (dataReader.HasRows)
					{
						while (dataReader.Read())
						{
							Dictionary<string, object> values = new Dictionary<string, object>();
							for (int i = 0; i < dataReader.FieldCount; i++)
							{
								string name = dataReader.GetName(i);
								object value = dataReader.GetValue(i);
								this.AddPropertyValue(values, name, value);
							}
							yield return values;
						}
					}
				}
			}
			yield break;
		}

		// Token: 0x060042DA RID: 17114 RVA: 0x00212370 File Offset: 0x00210570
		private void AddPropertyValue(Dictionary<string, object> values, string propertyName, object value)
		{
			ULS.SendTraceTag(5903941U, ULSCatBase.msoulscat_Unknown, ULSTraceLevel.Verbose, "SPContentDbAppPropertiesProvider.AddPropertyValue: propertyName='{0}'; value='{1}'", new object[] { propertyName, value });
			if (value == null || Convert.IsDBNull(value))
			{
				values.Add(propertyName, value);
				return;
			}
			if (propertyName != null)
			{
				if (propertyName == "ServerId")
				{
					values.Add(propertyName, value.ToString());
					values.Add("ServerName", this.GetServerName(value.ToString()));
					return;
				}
				if (propertyName == "SubscriptionId")
				{
					values.Add(propertyName, (value is Guid) ? ((Guid)value).ToByteArray() : value);
					return;
				}
				if (propertyName == "StorageState")
				{
					values.Add(propertyName, ((SPAppDatabaseStorageState)value).ToString());
					return;
				}
				if (propertyName == "Status")
				{
					values.Add(propertyName, ((SPAppInstanceStatus)((byte)value)).ToString());
					return;
				}
			}
			values.Add(propertyName, value);
		}

		// Token: 0x060042DB RID: 17115 RVA: 0x00212474 File Offset: 0x00210674
		private string GetServerName(string referenceId)
		{
			string text = null;
			if (!this.serverNames.TryGetValue(referenceId, out text))
			{
				text = this.databaseProvider.GetServerName(new Guid(referenceId));
				this.serverNames.Add(referenceId, text);
			}
			return text;
		}

		// Token: 0x04002AAC RID: 10924
		private static readonly string DatabaseAppPropertiesQuery = string.Format(CultureInfo.InvariantCulture, "SELECT\r\n                appDM.AppInstallationId AS {0},\r\n                appDM.DatabaseName      AS {1},\r\n                appDM.ReferenceId       AS {2},\r\n                appDM.AppSource         AS {3},\r\n                appI.SiteSubscriptionId AS {4},\r\n                webs.WebTemplate        AS {5},\r\n                webs.FullUrl            AS {6},\r\n                webs.Id                 AS {7},\r\n                appDM.LastAccessedDate  AS {8},\r\n                appDM.StorageState      AS {9},\r\n                appI.Status             AS {10},\r\n                appI.CreationTime       AS {11},\r\n                appI.InError            AS {12},\r\n                appDM.SiteId            AS {13},\r\n                sites.HostHeader        AS {14},\r\n                appIPr.Value            AS {15}\r\n              FROM  AppDatabaseMetadata AS appDM\r\n              LEFT OUTER JOIN AppInstallations as appI WITH (NOLOCK) ON appI.SiteId = appDM.SiteId AND appI.Id = appDM.AppInstallationId\r\n              LEFT OUTER JOIN AllSites as sites WITH (NOLOCK, INDEX=Sites_Id, FORCESEEK) ON sites.Id = appDM.SiteId\r\n              LEFT OUTER JOIN AllWebs as webs WITH (NOLOCK, INDEX=Webs_AppInstanceId, FORCESEEK) ON webs.SiteId = appDM.SiteId AND webs.AppInstanceId = appDM.AppInstallationId\r\n              LEFT OUTER JOIN AppInstallationProperty as appIPr WITH (NOLOCK) ON appIPr.SiteId = appDM.SiteId AND appIPr.InstallationId = appDM.AppInstallationId\r\n              WHERE appIPr.ValueKey = 'ContainerWebName'", new object[]
		{
			"InstanceId", "DatabaseId", "ServerId", "PackageSource", "SubscriptionId", "AppTemplateId", "Url", "WebId", "LastAccessedDate", "StorageState",
			"Status", "CreationTime", "InError", "SiteId", "HostHeader", "AppTitle"
		});

		// Token: 0x04002AAD RID: 10925
		private static readonly string Access14AppPropertiesQuery = string.Format(CultureInfo.InvariantCulture, "SELECT\r\n               sites.SubscriptionId    AS {0},\r\n               webs.WebTemplate        AS {1},\r\n               webs.FullUrl            AS {2},\r\n               webs.Id                 AS {3}\r\n              FROM  AllWebs AS webs\r\n              CROSS APPLY TVF_AllSites_Id(webs.SiteId) AS sites\r\n              WHERE webs.WebTemplate = 2764", new object[] { "SubscriptionId", "AppTemplateId", "Url", "WebId" });

		// Token: 0x04002AAE RID: 10926
		private Dictionary<string, string> serverNames;

		// Token: 0x04002AAF RID: 10927
		private IDatabaseProvider databaseProvider;
	}
}
