using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Linq;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database.DatabaseRecovery;

internal class GetRecoverableDatabases
{
	private string nameSpace = "http://schemas.microsoft.com/windowsazure";

	private SqlManagementCommon sqlBase;

	internal GetRecoverableDatabases(string subscriptionID, string managementEndpoint, X509Certificate2 managementCertificate)
	{
		sqlBase = new SqlManagementCommon(subscriptionID, managementEndpoint, managementCertificate);
	}

	public RecoverableDatabase GetRecoverableDatabase(string serverName, string databaseName)
	{
		ULS.SendTraceTag(8390293u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseRecovyery.GetRecoverableDatabase: Start. ServerName:[{0}] DatabaseName:[{1}]", serverName, databaseName);
		if (serverName == null)
		{
			throw new ArgumentNullException("serverName");
		}
		if (databaseName == null)
		{
			throw new ArgumentNullException("databaseName");
		}
		Uri uri = new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/services/sqlservers/servers/{1}/recoverabledatabases/{2}", new object[3] { sqlBase.BaseUri, serverName, databaseName }));
		ULS.SendTraceTag(7630876u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Verbose, "DatabaseRecovyery.GetRecoverableDatabase: The uri for sending the web request to SQL Azure is {0}", uri);
		RecoverableDatabase recoverableDatabase = null;
		HttpWebResponse httpWebResponse = sqlBase.CreateHttpRequest(uri, "GET");
		if (httpWebResponse != null)
		{
			ULS.SendTraceTag(7630877u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Verbose, "DatabaseRecovyery.GetRecoverableDatabase: The response status from SQL Azure with database state is {0}", httpWebResponse.StatusCode);
			if (httpWebResponse.StatusCode == HttpStatusCode.OK)
			{
				recoverableDatabase = new RecoverableDatabase();
				XDocument xDocument = XDocument.Load(httpWebResponse.GetResponseStream());
				XElement xElement = xDocument.Element(XName.Get("ServiceResource", nameSpace));
				if (xElement != null)
				{
					recoverableDatabase = DeserializeRecoverableDatabaseResponse(xElement);
				}
				ULS.SendTraceTag(7630878u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseRecovyery.GetRecoverableDatabase: The recoverable database details are {0}", recoverableDatabase);
			}
			else
			{
				ULS.SendTraceTag(8390294u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "DatabaseRecovyery.GetRecoverableDatabase: No valid response from SQL Azure. StatusCode:{0}, Uri:{1}", httpWebResponse.StatusCode, uri);
			}
			httpWebResponse.Close();
		}
		else
		{
			ULS.SendTraceTag(8390295u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "DatabaseRecovyery.GetRecoverableDatabase: No response from SQL Azure. Check logs from CreateHttpRequest. Uri:{0}", uri);
		}
		ULS.SendTraceTag(8390296u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseRecovyery.GetRecoverableDatabase: Complete. ServerName:[{0}] DatabaseName:[{1}]", serverName, databaseName);
		return recoverableDatabase;
	}

	public List<RecoverableDatabase> ListRecoverableDatabase(string serverName)
	{
		ULS.SendTraceTag(8390297u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseRecovyery.ListRecoverableDatabase: Start. ServerName:[{0}]", serverName);
		if (serverName == null)
		{
			throw new ArgumentNullException("serverName");
		}
		Uri uri = new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/services/sqlservers/servers/{1}/recoverabledatabases?contentview=generic", new object[2] { sqlBase.BaseUri, serverName }));
		ULS.SendTraceTag(7630879u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Verbose, "DatabaseRecovyery.ListRecoverableDatabase: The uri for sending the web request to SQL Azure is {0}", uri);
		List<RecoverableDatabase> list = new List<RecoverableDatabase>();
		HttpWebResponse httpWebResponse = sqlBase.CreateHttpRequest(uri, "GET");
		if (httpWebResponse != null)
		{
			ULS.SendTraceTag(7630880u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Verbose, "DatabaseRecovyery.ListRecoverableDatabase: The response status from SQL Azure with database state is {0}", httpWebResponse.StatusCode);
			if (httpWebResponse.StatusCode == HttpStatusCode.OK)
			{
				XDocument xDocument = XDocument.Load(httpWebResponse.GetResponseStream());
				XElement xElement = xDocument.Element(XName.Get("ServiceResources", nameSpace));
				if (xElement != null)
				{
					foreach (XElement item in xElement.Elements(XName.Get("ServiceResource", nameSpace)))
					{
						list.Add(DeserializeRecoverableDatabaseResponse(item));
					}
				}
			}
			else
			{
				ULS.SendTraceTag(8390298u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "DatabaseRecovyery.ListRecoverableDatabase: No valid response from SQL Azure. StatusCode:{0}, Uri:{1}", httpWebResponse.StatusCode, uri);
			}
			httpWebResponse.Close();
		}
		else
		{
			ULS.SendTraceTag(8390299u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "DatabaseRecovyery.ListRecoverableDatabase: No response from SQL Azure. Check logs from CreateHttpRequest. Uri:{0}", uri);
		}
		ULS.SendTraceTag(8390300u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseRecovyery.ListRecoverableDatabase: Complete. ServerName:[{0}]", serverName);
		return list;
	}

	private RecoverableDatabase DeserializeRecoverableDatabaseResponse(XElement serviceResourceElement)
	{
		RecoverableDatabase recoverableDatabase = new RecoverableDatabase();
		XElement xElement = serviceResourceElement.Element(XName.Get("ServerName", nameSpace));
		if (xElement != null)
		{
			string value = xElement.Value;
			recoverableDatabase.ServerName = value;
		}
		XElement xElement2 = serviceResourceElement.Element(XName.Get("LastAvailableBackupDate", nameSpace));
		if (xElement2 != null)
		{
			DateTime lastAvailableBackupDate = DateTime.Parse(xElement2.Value, CultureInfo.InvariantCulture);
			recoverableDatabase.LastAvailableBackupDate = lastAvailableBackupDate;
		}
		XElement xElement3 = serviceResourceElement.Element(XName.Get("Name", nameSpace));
		if (xElement3 != null)
		{
			string value2 = xElement3.Value;
			recoverableDatabase.Name = value2;
		}
		XElement xElement4 = serviceResourceElement.Element(XName.Get("Type", nameSpace));
		if (xElement4 != null)
		{
			string value3 = xElement4.Value;
			recoverableDatabase.DatabaseType = value3;
		}
		XElement xElement5 = serviceResourceElement.Element(XName.Get("State", nameSpace));
		if (xElement5 != null)
		{
			string value4 = xElement5.Value;
			recoverableDatabase.State = value4;
		}
		XElement xElement6 = serviceResourceElement.Element(XName.Get("Edition", nameSpace));
		if (xElement5 != null)
		{
			string value5 = xElement6.Value;
			recoverableDatabase.Edition = value5;
		}
		return recoverableDatabase;
	}
}
