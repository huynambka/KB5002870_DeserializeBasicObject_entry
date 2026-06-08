using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Database.DatabaseRecovery;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database.DatabaseCopy;

internal class DatabaseCopy
{
	private const string CopyRequestURI = "{0}/services/sqlservers/servers/{1}/databases/{2}/databasecopies";

	private const string CopyXmlBody = "<ServiceResource xmlns:i=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns=\"http://schemas.microsoft.com/windowsazure\"><PartnerServer>{0}</PartnerServer><PartnerDatabase>{1}</PartnerDatabase><IsContinuous>False</IsContinuous><IsOfflineSecondary>False</IsOfflineSecondary></ServiceResource>";

	private SqlManagementCommon sqlbase;

	internal DatabaseCopy(string subscriptionId, string managementEndpoint, X509Certificate2 managementCertificate)
	{
		sqlbase = new SqlManagementCommon(subscriptionId, managementEndpoint, managementCertificate);
	}

	internal bool Start(string sourceServerName, string targetServerName, string databaseName, out string operationGuid)
	{
		operationGuid = null;
		Uri uri = new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/services/sqlservers/servers/{1}/databases/{2}/databasecopies", new object[3] { sqlbase.BaseUri, sourceServerName, databaseName }));
		ULS.SendTraceTag(7952012u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseCopy.Start: The uri for sending the web request to SQL Azure is {0}", uri);
		string text = string.Format(CultureInfo.InvariantCulture, "<ServiceResource xmlns:i=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns=\"http://schemas.microsoft.com/windowsazure\"><PartnerServer>{0}</PartnerServer><PartnerDatabase>{1}</PartnerDatabase><IsContinuous>False</IsContinuous><IsOfflineSecondary>False</IsOfflineSecondary></ServiceResource>", new object[2] { targetServerName, databaseName });
		ULS.SendTraceTag(7952013u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseCopy.Start: The body xml for sending the web request to SQL Azure is {0}", text);
		try
		{
			using HttpWebResponse httpWebResponse = sqlbase.CreateHttpRequest(uri, "POST", text);
			using Stream stream = httpWebResponse.GetResponseStream();
			using StreamReader streamReader = new StreamReader(stream);
			ULS.SendTraceTag(7952014u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseCopy.Start: The response status from SQL Azure with database state is {0}", httpWebResponse.StatusCode);
			ULS.SendTraceTag(7952015u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseCopy.Start: The request Id from SQL Azure x-ms-request-id is {0}", httpWebResponse.Headers["x-ms-request-id"]);
			string text2 = streamReader.ReadToEnd();
			ULS.SendTraceTag(7952016u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "DatabaseCopy.Start: The response from SQL Azure is {0}", text2);
			TextReader responseReader = new StringReader(text2);
			operationGuid = GetOperationGuid(responseReader);
			if (httpWebResponse.StatusCode == HttpStatusCode.Created)
			{
				return true;
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(7952017u, ULSCat.msoulscat_ACCSRV_Database, ex, "DatabaseCopy.Start: Http request threw an exception");
		}
		return false;
	}

	private static string GetOperationGuid(TextReader responseReader)
	{
		XDocument xDocument = XDocument.Load(responseReader);
		XElement xElement = xDocument.Element(XName.Get("ServiceResource", "http://schemas.microsoft.com/windowsazure"));
		if (xElement != null)
		{
			XElement xElement2 = xElement.Element(XName.Get("Name", "http://schemas.microsoft.com/windowsazure"));
			if (xElement2 != null)
			{
				return xElement2.Value;
			}
		}
		ULS.SendTraceTag(7952018u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "DatabaseCopy.GetOperationGuid: Cannot get operation Guid from response object for given request.");
		return null;
	}
}
