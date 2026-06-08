using System;
using System.Net;
using System.Web;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;

public static class AuthenticationHelperWrapper
{
	public static Func<HttpContext, ICredentials> GetSharePointAppActAsICredentialsFromHttpContextFunc { get; set; }

	public static Func<HttpContext, Uri, string> GetExchangeToExchangeAppActAsTokenFromHttpContextFunc { get; set; }

	public static Func<HttpContext, Uri> GetRootSiteUrl { get; set; }

	static AuthenticationHelperWrapper()
	{
		GetExchangeToExchangeAppActAsTokenFromHttpContextFunc = (HttpContext context, Uri uri) => (string)null;
		GetSharePointAppActAsICredentialsFromHttpContextFunc = (HttpContext context) => (ICredentials)null;
		GetRootSiteUrl = (HttpContext context) => (Uri)null;
	}
}
