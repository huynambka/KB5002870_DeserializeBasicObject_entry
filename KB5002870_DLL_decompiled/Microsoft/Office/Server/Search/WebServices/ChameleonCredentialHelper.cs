using System;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.WebServices;

public class ChameleonCredentialHelper
{
	public static void AddCredentials(WebRequest webrequest, Guid realm, bool addSPContextHeaders = true)
	{
		ULS.SendTraceTag(34996446u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Chameleon: Adding credentials to webrequest");
		realm.ToString();
		if (addSPContextHeaders)
		{
			AddSPContextHeaders(webrequest, realm);
		}
	}

	public static void AddSPContextHeaders(WebRequest webrequest, Guid realm)
	{
		if (SPServiceContext.Current != (SPServiceContext)null)
		{
			webrequest.Headers.Add("X-SP-SubscriptionId", SPServiceContext.Current.SiteSubscriptionId.Id.ToString());
		}
		webrequest.Headers.Add("X-SP-TokenType", "EVO");
		if (SPContext.Current != null)
		{
			webrequest.Headers.Add("X-SP-WebId", SPContext.Current.Web.ID.ToString());
			webrequest.Headers.Add("X-SP-SiteId", SPContext.Current.Site.ID.ToString());
		}
		webrequest.Headers.Add("X-SP-ClientMachine", Environment.MachineName);
	}

	public static string GetHeader(HttpRequestHeaders requestHeaders, string headerName)
	{
		try
		{
			return requestHeaders.GetValues(headerName).FirstOrDefault();
		}
		catch (Exception)
		{
			ULS.SendTraceTag(36230691u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Chameleon: Could not find or parse header [{0}]. Returning empty string", headerName);
			return string.Empty;
		}
	}

	public static Guid GetGuidHeader(HttpRequestHeaders requestHeaders, string headerName)
	{
		string header = GetHeader(requestHeaders, headerName);
		try
		{
			return Guid.Parse(header);
		}
		catch (Exception)
		{
			ULS.SendTraceTag(34996450u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Chameleon: Could not find or parse header [{0}] with value [{1}]", headerName, header);
			return Guid.Empty;
		}
	}
}
