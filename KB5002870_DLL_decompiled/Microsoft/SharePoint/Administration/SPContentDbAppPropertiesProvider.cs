using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Administration.AppDeployment;
using Microsoft.SharePoint.Administration.DatabaseProvider;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal class SPContentDbAppPropertiesProvider
{
	private static readonly string DatabaseAppPropertiesQuery = string.Format(CultureInfo.InvariantCulture, "SELECT\r\n                appDM.AppInstallationId AS {0},\r\n                appDM.DatabaseName      AS {1},\r\n                appDM.ReferenceId       AS {2},\r\n                appDM.AppSource         AS {3},\r\n                appI.SiteSubscriptionId AS {4},\r\n                webs.WebTemplate        AS {5},\r\n                webs.FullUrl            AS {6},\r\n                webs.Id                 AS {7},\r\n                appDM.LastAccessedDate  AS {8},\r\n                appDM.StorageState      AS {9},\r\n                appI.Status             AS {10},\r\n                appI.CreationTime       AS {11},\r\n                appI.InError            AS {12},\r\n                appDM.SiteId            AS {13},\r\n                sites.HostHeader        AS {14},\r\n                appIPr.Value            AS {15}\r\n              FROM  AppDatabaseMetadata AS appDM\r\n              LEFT OUTER JOIN AppInstallations as appI WITH (NOLOCK) ON appI.SiteId = appDM.SiteId AND appI.Id = appDM.AppInstallationId\r\n              LEFT OUTER JOIN AllSites as sites WITH (NOLOCK, INDEX=Sites_Id, FORCESEEK) ON sites.Id = appDM.SiteId\r\n              LEFT OUTER JOIN AllWebs as webs WITH (NOLOCK, INDEX=Webs_AppInstanceId, FORCESEEK) ON webs.SiteId = appDM.SiteId AND webs.AppInstanceId = appDM.AppInstallationId\r\n              LEFT OUTER JOIN AppInstallationProperty as appIPr WITH (NOLOCK) ON appIPr.SiteId = appDM.SiteId AND appIPr.InstallationId = appDM.AppInstallationId\r\n              WHERE appIPr.ValueKey = 'ContainerWebName'", "InstanceId", "DatabaseId", "ServerId", "PackageSource", "SubscriptionId", "AppTemplateId", "Url", "WebId", "LastAccessedDate", "StorageState", "Status", "CreationTime", "InError", "SiteId", "HostHeader", "AppTitle");

	private static readonly string Access14AppPropertiesQuery = string.Format(CultureInfo.InvariantCulture, "SELECT\r\n               sites.SubscriptionId    AS {0},\r\n               webs.WebTemplate        AS {1},\r\n               webs.FullUrl            AS {2},\r\n               webs.Id                 AS {3}\r\n              FROM  AllWebs AS webs\r\n              CROSS APPLY TVF_AllSites_Id(webs.SiteId) AS sites\r\n              WHERE webs.WebTemplate = 2764", "SubscriptionId", "AppTemplateId", "Url", "WebId");

	private Dictionary<string, string> serverNames;

	private IDatabaseProvider databaseProvider;

	public SPContentDbAppPropertiesProvider()
	{
		serverNames = new Dictionary<string, string>();
		databaseProvider = DatabaseProviderFactory.Create(null);
	}

	public IEnumerable<IDictionary<string, object>> GetAppProperties(SPContentDatabase contentDb)
	{
		return QueryAppProperties(contentDb, DatabaseAppPropertiesQuery).Union(QueryAppProperties(contentDb, Access14AppPropertiesQuery));
	}

	private IEnumerable<IDictionary<string, object>> QueryAppProperties(SPContentDatabase contentDb, string query)
	{
		using SqlCommand command = new SqlCommand(query);
		using SqlDataReader dataReader = contentDb.SqlSession.ExecuteReader(command);
		if (!dataReader.HasRows)
		{
			yield break;
		}
		while (dataReader.Read())
		{
			Dictionary<string, object> values = new Dictionary<string, object>();
			for (int i = 0; i < dataReader.FieldCount; i++)
			{
				string name = dataReader.GetName(i);
				object value = dataReader.GetValue(i);
				AddPropertyValue(values, name, value);
			}
			yield return values;
		}
	}

	private void AddPropertyValue(Dictionary<string, object> values, string propertyName, object value)
	{
		ULS.SendTraceTag(5903941u, ULSCatBase.msoulscat_Unknown, ULSTraceLevel.Verbose, "SPContentDbAppPropertiesProvider.AddPropertyValue: propertyName='{0}'; value='{1}'", propertyName, value);
		if (value == null || Convert.IsDBNull(value))
		{
			values.Add(propertyName, value);
			return;
		}
		switch (propertyName)
		{
		case "ServerId":
			values.Add(propertyName, value.ToString());
			values.Add("ServerName", GetServerName(value.ToString()));
			break;
		case "SubscriptionId":
			values.Add(propertyName, (value is Guid guid) ? guid.ToByteArray() : value);
			break;
		case "StorageState":
			values.Add(propertyName, ((SPAppDatabaseStorageState)value).ToString());
			break;
		case "Status":
			values.Add(propertyName, ((SPAppInstanceStatus)(byte)value).ToString());
			break;
		default:
			values.Add(propertyName, value);
			break;
		}
	}

	private string GetServerName(string referenceId)
	{
		string value = null;
		if (!serverNames.TryGetValue(referenceId, out value))
		{
			value = databaseProvider.GetServerName(new Guid(referenceId));
			serverNames.Add(referenceId, value);
		}
		return value;
	}
}
