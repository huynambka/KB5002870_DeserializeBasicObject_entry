using System;
using System.IO;
using System.Net;
using System.Net.Cache;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Web;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPBaseManifest
{
	protected const string ManifestsRelativePath = "template\\manifests";

	protected static readonly SPVolatileCache<string, SPBaseManifest> manifestCache = new SPVolatileCache<string, SPBaseManifest>("Manifest Cache");

	public static bool UsingRedirectCookie => RedirectCookieUri != null;

	public static Uri RedirectCookieUri
	{
		get
		{
			Uri result = null;
			if (SPContext.Current != null && (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DebugOnlyCookieRedirect) || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DebugOnlyCookieRedirect2)))
			{
				HttpRequest request = SPContext.Current.HttpRequestContext.Request;
				HttpCookie httpCookie = request.Cookies["srr"];
				if (httpCookie != null)
				{
					string uriString = (httpCookie.Value.StartsWith("http", StringComparison.OrdinalIgnoreCase) ? httpCookie.Value : (SPAlternateUrl.ContextUri.Scheme + "://" + httpCookie.Value));
					if (Uri.TryCreate(uriString, UriKind.Absolute, out result))
					{
						result = SPAlternateUrl.FixupScheme(result, request);
					}
				}
			}
			return result;
		}
	}

	public static SPBaseManifest GetManifest<T>(string name, out bool isLocalManifest, bool bypassCache = false) where T : SPBaseManifest
	{
		SPBaseManifest retval = null;
		isLocalManifest = false;
		if (!string.IsNullOrEmpty(name))
		{
			name = name.ToLowerInvariant();
			string text = name + ".json";
			if (UsingRedirectCookie)
			{
				Uri relativeUri = new Uri(text, UriKind.Relative);
				Uri manifestUri = new Uri(RedirectCookieUri, relativeUri);
				retval = LoadManifest<T>(manifestUri, disableCertificateValidation: true);
			}
			if (retval == null)
			{
				string text2 = string.Empty;
				if (SPUtility.EnableSideBySide)
				{
					text2 = SPUtility.GetSideBySideTokenFromContext();
				}
				while (bypassCache || !manifestCache.TryGetValue(text2 + name, out retval))
				{
					string path = SPUtility.GetVersionedGenericSetupPath("template\\manifests", SPUtility.ContextCompatibilityLevel);
					if (!string.IsNullOrEmpty(text2))
					{
						path = Path.Combine(path, text2);
					}
					path = Path.Combine(path, text);
					try
					{
						retval = LoadManifest<T>(path);
					}
					catch
					{
						if (!string.IsNullOrEmpty(text2))
						{
							text2 = string.Empty;
							continue;
						}
						throw;
					}
					manifestCache[text2 + name] = retval;
					break;
				}
				isLocalManifest = true;
			}
		}
		return retval;
	}

	internal static SPBaseManifest DeserializeManifest<T>(string fileContents, string fileLocation) where T : SPBaseManifest
	{
		SPBaseManifest sPBaseManifest = null;
		try
		{
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			return javaScriptSerializer.Deserialize<T>(fileContents);
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(19462113u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to load a manifest from '{0}' because the response could not be interpreted as JSON. Exception:{1}", fileLocation, ex);
			throw;
		}
		catch (InvalidOperationException ex2)
		{
			ULS.SendTraceTag(19462114u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to load a manifest from '{0}' because the JSON response does not appear to be a valid Manifest object. Exception:{1}", fileLocation, ex2);
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(19462115u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to load a manifest from the URI '{0}' a generic exception was caught:{1}", fileLocation, ex3);
			throw;
		}
	}

	internal static SPBaseManifest LoadManifest<T>(Uri manifestUri, bool disableCertificateValidation = false) where T : SPBaseManifest
	{
		SPBaseManifest sPBaseManifest = null;
		HttpWebRequest httpWebRequest = (HttpWebRequest)SPWebRequest.SafeCreate(manifestUri, SPContext.Current, typeof(T), "static");
		if (httpWebRequest == null)
		{
			ULS.SendTraceTag(19462144u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to load a manifest from the URI '{0}' because the WebRequest could not be created.", manifestUri);
			return null;
		}
		httpWebRequest.CachePolicy = new HttpRequestCachePolicy(HttpRequestCacheLevel.NoCacheNoStore);
		if (disableCertificateValidation && (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DebugOnlyCookieRedirect) || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DebugOnlyCookieRedirect2)))
		{
			httpWebRequest.ServerCertificateValidationCallback = (RemoteCertificateValidationCallback)Delegate.Combine(httpWebRequest.ServerCertificateValidationCallback, (RemoteCertificateValidationCallback)((object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) => true));
		}
		try
		{
			using WebResponse webResponse = httpWebRequest.GetResponse();
			using Stream stream = webResponse.GetResponseStream();
			using StreamReader streamReader = new StreamReader(stream);
			string fileContents = streamReader.ReadToEnd();
			return DeserializeManifest<T>(fileContents, manifestUri.ToString());
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendTraceTag(19462145u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Failed to load a manifest from the URI '{0}' because of a network error.", manifestUri, ex);
			throw;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(19462146u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Failed to load a manifest from the URI '{0}' because a general exception was thrown, exception:{1}", manifestUri, ex2);
			throw;
		}
	}

	protected static SPBaseManifest LoadManifest<T>(string fullFilePath) where T : SPBaseManifest
	{
		SPBaseManifest sPBaseManifest = null;
		try
		{
			using StreamReader streamReader = new StreamReader(fullFilePath);
			string fileContents = streamReader.ReadToEnd();
			return DeserializeManifest<T>(fileContents, fullFilePath);
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(19462147u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to load a manifest from the file '{0}' because the file did not exist. Exception:{1}", fullFilePath, ex);
			throw;
		}
		catch (IOException ex2)
		{
			ULS.SendTraceTag(19462148u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to load a manifest from the file '{0}' because of a general I/O error. Exception:{1}", fullFilePath, ex2);
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(19462149u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to load a manifest from the file '{0}' because of a general exception:{1}", fullFilePath, ex3);
			throw;
		}
	}
}
