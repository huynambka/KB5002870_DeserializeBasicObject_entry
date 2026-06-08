using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Linq;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database.DatabaseRecovery;

internal class GetListOfAllDatabases
{
	private string nameSpace = "http://schemas.microsoft.com/windowsazure";

	private SqlManagementCommon sqlBase;

	internal GetListOfAllDatabases(string subscriptionID, string managementEndpoint, X509Certificate2 managementCertificate)
	{
		sqlBase = new SqlManagementCommon(subscriptionID, managementEndpoint, managementCertificate);
	}

	public List<DatabaseDetails> ListAllDatabases(string serverName)
	{
		if (serverName == null)
		{
			throw new ArgumentNullException("serverName");
		}
		Uri uri = new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/services/sqlservers/servers/{1}/databases?contentview=generic", new object[2] { sqlBase.BaseUri, serverName }));
		ULS.SendTraceTag(7630874u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Verbose, "DatabaseRecovery.ListAllDatabases: The uri for sending the web request to SQL Azure is {0}", uri);
		HttpWebResponse httpWebResponse = sqlBase.CreateHttpRequest(uri, "GET");
		ULS.SendTraceTag(7630875u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Verbose, "DatabaseRecovyery.ListAllDatabases: The response status from SQL Azure with database state is {0}", httpWebResponse.StatusCode);
		List<DatabaseDetails> list = null;
		if (httpWebResponse.StatusCode == HttpStatusCode.OK)
		{
			XDocument xDocument = XDocument.Load(httpWebResponse.GetResponseStream());
			list = new List<DatabaseDetails>();
			XElement xElement = xDocument.Element(XName.Get("ServiceResources", nameSpace));
			if (xElement != null)
			{
				foreach (XElement item in xElement.Elements(XName.Get("ServiceResource", nameSpace)))
				{
					list.Add(DeserializeRecoverableDatabaseResponse(item));
				}
			}
		}
		httpWebResponse.Close();
		return list;
	}

	private DatabaseDetails DeserializeRecoverableDatabaseResponse(XElement serviceResourceElement)
	{
		DatabaseDetails databaseDetails = new DatabaseDetails();
		XElement xElement = serviceResourceElement.Element(XName.Get("Name", nameSpace));
		if (xElement != null)
		{
			string value = xElement.Value;
			databaseDetails.Name = value;
		}
		XElement xElement2 = serviceResourceElement.Element(XName.Get("Type", nameSpace));
		if (xElement2 != null)
		{
			string value2 = xElement2.Value;
			databaseDetails.DatabaseType = value2;
		}
		XElement xElement3 = serviceResourceElement.Element(XName.Get("State", nameSpace));
		if (xElement3 != null)
		{
			string value3 = xElement3.Value;
			databaseDetails.State = value3;
		}
		XElement xElement4 = serviceResourceElement.Element(XName.Get("Edition", nameSpace));
		if (xElement3 != null)
		{
			string value4 = xElement4.Value;
			databaseDetails.Edition = value4;
		}
		return databaseDetails;
	}
}
