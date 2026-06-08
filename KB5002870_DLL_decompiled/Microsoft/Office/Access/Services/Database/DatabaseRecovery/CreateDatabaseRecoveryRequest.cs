using System;
using System.Globalization;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Linq;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database.DatabaseRecovery;

public class CreateDatabaseRecoveryRequest
{
	private SqlManagementCommon sqlBase;

	public X509Certificate managementcertificate { get; set; }

	public CreateDatabaseRecoveryRequest(string subscriptionID, string managementEndpoint, X509Certificate2 managementCertificate)
	{
		sqlBase = new SqlManagementCommon(subscriptionID, managementEndpoint, managementCertificate);
	}

	public XDocument CreateRecoveryRequest(string sourceServerName, string sourceDatabaseName, string targetServerName, string targetDatabaseName)
	{
		if (sourceServerName == null)
		{
			throw new ArgumentNullException("sourceServerName");
		}
		if (sourceDatabaseName == null)
		{
			throw new ArgumentNullException("sourceDatabaseName");
		}
		Uri uri = new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/services/sqlservers/servers/{1}/recoverdatabaseoperations", new object[2] { sqlBase.BaseUri, sourceServerName }));
		ULS.SendTraceTag(7630848u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Verbose, "DatabaseRecovery.CreateDatabaseRecoveryRequest: The uri for sending the web request to SQL Azure is {0}", uri);
		HttpWebResponse httpWebResponse = null;
		string text = null;
		XDocument xDocument = null;
		try
		{
			text = string.Format(CultureInfo.InvariantCulture, "<ServiceResource xmlns=\"http://schemas.microsoft.com/windowsazure\"><SourceDatabaseName>{0}</SourceDatabaseName><TargetServerName>{1}</TargetServerName><TargetDatabaseName>{2}</TargetDatabaseName></ServiceResource>", new object[3] { sourceDatabaseName, targetServerName, targetDatabaseName });
			ULS.SendTraceTag(7630849u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Verbose, "DatabaseRecovery.CreateDatabaseRecoveryRequest: The request body content for creating the database recovery request is {0}", text);
			httpWebResponse = sqlBase.CreateHttpRequest(uri, "POST", text);
			ULS.SendTraceTag(7630850u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Verbose, "DatabaseRecovery.CreateDatabaseRecoveryRequest: The response status from the create database recovery request is: {0}", httpWebResponse.StatusCode);
			xDocument = XDocument.Load(httpWebResponse.GetResponseStream());
			ULS.SendTraceTag(7630851u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Verbose, "DatabaseRecovyery.CreateDatabaseRecoveryRequest: The response body/object for create database recovery request is {0}", xDocument);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(7630852u, ULSCat.msoulscat_ACCSRV_Administration, ex);
		}
		return xDocument;
	}
}
