using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.Deployment;

internal class MultiGeoCopyRestApiClient : RestApiClient
{
	private const string HeaderFormsBasedAuthAccepted = "X-FORMS_BASED_AUTH_ACCEPTED";

	private const string HeaderFalse = "f";

	private const string HeaderFormDigest = "X-RequestDigest";

	private const string HeaderClientRequestId = "client-request-id";

	private static readonly Guid UseRelativePathKillSwitch = new Guid("d9800646-9a0e-4bea-8859-a94139f549da");

	public Uri Host { get; set; }

	public string targetWebUrl { get; set; }

	private static ICredentials GetCredentials(string siteUrl, SPUserToken userToken = null)
	{
		SPSite sPSite = null;
		using ((userToken != null) ? (sPSite = new SPSite(siteUrl, userToken)) : (sPSite = new SPSite(siteUrl)))
		{
			return GetCredentials(sPSite);
		}
	}

	private static ICredentials GetCredentials(SPSite spSite)
	{
		ICredentials credentials = null;
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			using (new SPServiceContextScope(SPServiceContext.GetContext(spSite)))
			{
				credentials = SPOAuth2BearerCredentials.Create(SPIdentityContext.Current);
			}
		});
		return credentials;
	}

	public MultiGeoCopyRestApiClient(Uri host, Uri local, SPUserToken userToken = null, SPIdentityContext context = null)
	{
		if (host == null)
		{
			throw new ArgumentNullException("host");
		}
		Host = new Uri("https://" + host.Host);
		string siteUrl = "https://" + local.Host;
		base.Credentials = GetCredentials(siteUrl, userToken);
		base.OnExecutingWebRequest += AddAdditionalHeadersForS2SCall;
	}

	private void AddAdditionalHeadersForS2SCall(object sender, RestApiClientWebRequestEventArgs args)
	{
		args.WebRequest.Headers.Add(HttpRequestHeader.Authorization, "Bearer");
		args.WebRequest.Headers.Add("client-request-id", ULS.CorrelationGetVisibleID().ToString("D"));
		args.WebRequest.PreAuthenticate = true;
		((HttpWebRequest)args.WebRequest).UserAgent = string.Format(CultureInfo.InvariantCulture, "MultiGeoRestApiCrossFarmClient ({0})", new object[1] { SPFarm.Local.BuildVersion });
	}

	public void SendMultiGeoCopyRequest(MultiGeoCopyParameters crossFarmCopyJob)
	{
		try
		{
			Uri uri = null;
			uri = CreateApiUri("MultiGeoCopyJob");
			ULS.SendTraceTag(26071190u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Cross-Geo Log request URL: {0}", uri);
			using (Post(uri, crossFarmCopyJob))
			{
			}
		}
		catch (Exception)
		{
			throw;
		}
	}

	public HttpWebResponse SendRESTResquestGetFile(Uri filePathUri, string property = null)
	{
		Uri uri = null;
		uri = CreateGetFileUri(filePathUri.AbsolutePath, property);
		ULS.SendTraceTag(26071191u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Cross-Geo Log request URL: {0}", uri);
		return Get(uri);
	}

	public bool SendRESTResquestGetFileExists(Uri filePathUri)
	{
		Uri uri = null;
		uri = CreateGetFileUri(filePathUri.AbsolutePath, "Exists");
		ULS.SendTraceTag(26071192u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Cross-Geo Log request URL: {0}", uri);
		return GetRESTResponseValueIfExists(uri);
	}

	public bool SendRESTResquestGetFolderExists(Uri folderPathUri)
	{
		Uri uri = null;
		uri = CreateGetFolderUri(folderPathUri.AbsolutePath, "Exists");
		ULS.SendTraceTag(26071193u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Cross-Geo Log request URL: {0}", uri);
		return GetRESTResponseValueIfExists(uri);
	}

	public bool GetRESTResponseValueIfExists(Uri uri)
	{
		using HttpWebResponse httpWebResponse = Get(uri);
		using StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream());
		string text = streamReader.ReadToEnd();
		Dictionary<string, string> dictionary = JsonConvert.DeserializeObject<Dictionary<string, string>>(text);
		string value = dictionary["value"];
		return "true".Equals(value, StringComparison.InvariantCultureIgnoreCase);
	}

	public void SendRESTResquestAddFile(Uri destinationUri, string fileName)
	{
		Uri uri = null;
		uri = CreateAddFileUri(destinationUri.AbsolutePath, fileName);
		ULS.SendTraceTag(26071194u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Cross-Geo Log request URL: {0}", uri);
		using (Post(uri, "Dummy File"))
		{
		}
	}

	public void SendRESTResquestDeleteFile(Uri filePathUri)
	{
		Uri uri = null;
		uri = CreateDeleteFileUri(filePathUri.AbsolutePath);
		ULS.SendTraceTag(26071195u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Cross-Geo Log request URL: {0}", uri);
		using (Post(uri, string.Empty, "DELETE"))
		{
		}
	}

	public void SendRESTResquestRecycleFileWithEtag(Uri filePathUri, string etag)
	{
		Uri uri = null;
		if (!SPKillSwitch.IsActivated(new Guid("6995614f-feca-462e-b1d3-b6208e492567"), "12/11/2017", "RecycleFileForXGeoMove"))
		{
			uri = CreateRecycleFileUri(filePathUri.AbsolutePath, etag);
			ULS.SendTraceTag(26071196u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Cross-Geo Log request URL: {0}", uri);
			using (Post(uri, string.Empty))
			{
				return;
			}
		}
		uri = CreateDeleteFileUri(filePathUri.AbsolutePath);
		ULS.SendTraceTag(33855575u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Cross-Geo Log request URL: {0}", uri);
		using (Post(uri, string.Empty, "DELETE", postTunneling: true, etag))
		{
		}
	}

	public HttpWebResponse SendRESTResquestGetWebRelativeURL(Uri destinationUri)
	{
		Uri uri = null;
		uri = CreateGetWebUri(destinationUri.AbsoluteUri);
		ULS.SendTraceTag(26071197u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Cross-Geo Log request URL: {0}", uri);
		return Get(uri, getJSON: false);
	}

	public HttpWebResponse SendRESTResquestGetListFields(Uri webUri, Uri itemUri)
	{
		Uri uri = null;
		uri = CreateGetFieldsUri(webUri.AbsoluteUri, itemUri.AbsolutePath);
		ULS.SendTraceTag(26071198u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Cross-Geo Log request URL: {0}", uri);
		return Get(uri, getJSON: false);
	}

	public HttpWebResponse SendRESTResquestGetSite()
	{
		Uri uri = null;
		uri = CreateApiUri("");
		ULS.SendTraceTag(26071199u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Cross-Geo Log request URL: {0}", uri);
		return Get(uri);
	}

	private Uri CreateApiUri(string apiPathAndQuery)
	{
		return new Uri(Host, string.Format(CultureInfo.InvariantCulture, "_api/site/{0}", new object[1] { apiPathAndQuery }));
	}

	private Uri CreateGetFolderUri(string folderUriAbsoluatePath, string property = null)
	{
		if (!SPKillSwitch.IsActivated(UseRelativePathKillSwitch, "12/11/2017", "UseRelativePathKillSwitch"))
		{
			return new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/_api/web/GetFolderByServerRelativePath(decodedurl={1})/{2}", new object[3]
			{
				targetWebUrl,
				ODataUtility.EncodeLiteral(folderUriAbsoluatePath),
				property
			}));
		}
		return new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/_api/web/GetFolderByServerRelativeUrl('{1}')/{2}", new object[3] { targetWebUrl, folderUriAbsoluatePath, property }));
	}

	private Uri CreateGetFileUri(string fileUriAbsoluatePath, string property = null)
	{
		if (!SPKillSwitch.IsActivated(UseRelativePathKillSwitch, "12/11/2017", "UseRelativePathKillSwitch"))
		{
			return new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/_api/web/GetFileByServerRelativePath(decodedurl={1})/{2}", new object[3]
			{
				targetWebUrl,
				ODataUtility.EncodeLiteral(fileUriAbsoluatePath),
				property
			}));
		}
		return new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/_api/web/GetFileByServerRelativeUrl('{1}')/{2}", new object[3] { targetWebUrl, fileUriAbsoluatePath, property }));
	}

	private Uri CreateAddFileUri(string folderUriAbsoluatePath, string fileName)
	{
		if (!SPKillSwitch.IsActivated(UseRelativePathKillSwitch, "12/11/2017", "UseRelativePathKillSwitch"))
		{
			return new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/_api/web/GetFolderByServerRelativePath(decodedurl={1})/Files/add(url='{2}',overwrite=true)", new object[3]
			{
				targetWebUrl,
				ODataUtility.EncodeLiteral(folderUriAbsoluatePath),
				SPHttpUtility.UrlKeyValueEncode(fileName)
			}));
		}
		return new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/_api/web/GetFolderByServerRelativeUrl('{1}')/Files/add(url='{2}',overwrite=true)", new object[3] { targetWebUrl, folderUriAbsoluatePath, fileName }));
	}

	private Uri CreateDeleteFileUri(string fileUriAbsoluatePath)
	{
		if (!SPKillSwitch.IsActivated(UseRelativePathKillSwitch, "12/11/2017", "UseRelativePathKillSwitch"))
		{
			return new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/_api/web/GetFileByServerRelativePath(decodedurl={1})", new object[2]
			{
				targetWebUrl,
				ODataUtility.EncodeLiteral(fileUriAbsoluatePath)
			}));
		}
		return new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/_api/web/GetFileByServerRelativeUrl('{1}')", new object[2] { targetWebUrl, fileUriAbsoluatePath }));
	}

	private Uri CreateRecycleFileUri(string fileUriAbsoluatePath, string etagMatch)
	{
		return new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/_api/web/GetFileByServerRelativePath(decodedurl={1})/RecycleWithETag('{2}')", new object[3]
		{
			targetWebUrl,
			ODataUtility.EncodeLiteral(fileUriAbsoluatePath),
			SPHttpUtility.UrlKeyValueEncode(etagMatch)
		}));
	}

	private Uri CreateGetFieldsUri(string webUriAbsoluateUri, string listUriAbsoluatePath)
	{
		if (!SPKillSwitch.IsActivated(UseRelativePathKillSwitch, "12/11/2017", "UseRelativePathKillSwitch"))
		{
			return new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/_api/web/GetListUsingPath(decodedUrl={1})/Fields", new object[2]
			{
				webUriAbsoluateUri.TrimEnd('/'),
				ODataUtility.EncodeLiteral(listUriAbsoluatePath)
			}));
		}
		return new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/_api/web/GetList('{1}')/Fields", new object[2]
		{
			webUriAbsoluateUri.TrimEnd('/'),
			listUriAbsoluatePath
		}));
	}

	private Uri CreateGetWebUri(string destinationAbsoluateUri)
	{
		if (!SPKillSwitch.IsActivated(UseRelativePathKillSwitch, "12/11/2017", "UseRelativePathKillSwitch"))
		{
			return new Uri(Host, string.Format(CultureInfo.InvariantCulture, "_api/SP.RemoteWeb(@remoteWeb)/web?@remoteWeb={0}", new object[1] { ODataUtility.EncodeLiteral(destinationAbsoluateUri) }));
		}
		return new Uri(Host, string.Format(CultureInfo.InvariantCulture, "_api/SP.RemoteWeb(@remoteWeb)/web?@remoteWeb='{0}'", new object[1] { destinationAbsoluateUri }));
	}
}
