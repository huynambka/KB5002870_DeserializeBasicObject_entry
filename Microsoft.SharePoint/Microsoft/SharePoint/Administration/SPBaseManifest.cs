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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000767 RID: 1895
	internal class SPBaseManifest
	{
		// Token: 0x17001436 RID: 5174
		// (get) Token: 0x060049D4 RID: 18900 RVA: 0x00241446 File Offset: 0x0023F646
		public static bool UsingRedirectCookie
		{
			get
			{
				return SPBaseManifest.RedirectCookieUri != null;
			}
		}

		// Token: 0x17001437 RID: 5175
		// (get) Token: 0x060049D5 RID: 18901 RVA: 0x00241454 File Offset: 0x0023F654
		public static Uri RedirectCookieUri
		{
			get
			{
				Uri uri = null;
				if (SPContext.Current != null && (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DebugOnlyCookieRedirect) || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DebugOnlyCookieRedirect2)))
				{
					HttpRequest request = SPContext.Current.HttpRequestContext.Request;
					HttpCookie httpCookie = request.Cookies["srr"];
					if (httpCookie != null)
					{
						string text = (httpCookie.Value.StartsWith("http", StringComparison.OrdinalIgnoreCase) ? httpCookie.Value : (SPAlternateUrl.ContextUri.Scheme + "://" + httpCookie.Value));
						if (Uri.TryCreate(text, UriKind.Absolute, out uri))
						{
							uri = SPAlternateUrl.FixupScheme(uri, request);
						}
					}
				}
				return uri;
			}
		}

		// Token: 0x060049D6 RID: 18902 RVA: 0x00241500 File Offset: 0x0023F700
		public static SPBaseManifest GetManifest<T>(string name, out bool isLocalManifest, bool bypassCache = false) where T : SPBaseManifest
		{
			SPBaseManifest spbaseManifest = null;
			isLocalManifest = false;
			if (!string.IsNullOrEmpty(name))
			{
				name = name.ToLowerInvariant();
				string text = name + ".json";
				if (SPBaseManifest.UsingRedirectCookie)
				{
					Uri uri = new Uri(text, UriKind.Relative);
					Uri uri2 = new Uri(SPBaseManifest.RedirectCookieUri, uri);
					spbaseManifest = SPBaseManifest.LoadManifest<T>(uri2, true);
				}
				if (spbaseManifest == null)
				{
					string text2 = string.Empty;
					if (SPUtility.EnableSideBySide)
					{
						text2 = SPUtility.GetSideBySideTokenFromContext();
					}
					while (bypassCache || !SPBaseManifest.manifestCache.TryGetValue(text2 + name, out spbaseManifest))
					{
						string text3 = SPUtility.GetVersionedGenericSetupPath("template\\manifests", SPUtility.ContextCompatibilityLevel);
						if (!string.IsNullOrEmpty(text2))
						{
							text3 = Path.Combine(text3, text2);
						}
						text3 = Path.Combine(text3, text);
						try
						{
							spbaseManifest = SPBaseManifest.LoadManifest<T>(text3);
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
						SPBaseManifest.manifestCache[text2 + name] = spbaseManifest;
						break;
					}
					isLocalManifest = true;
				}
			}
			return spbaseManifest;
		}

		// Token: 0x060049D7 RID: 18903 RVA: 0x00241600 File Offset: 0x0023F800
		internal static SPBaseManifest DeserializeManifest<T>(string fileContents, string fileLocation) where T : SPBaseManifest
		{
			SPBaseManifest spbaseManifest = null;
			try
			{
				JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
				spbaseManifest = javaScriptSerializer.Deserialize<T>(fileContents);
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(19462113U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to load a manifest from '{0}' because the response could not be interpreted as JSON. Exception:{1}", new object[] { fileLocation, ex });
				throw;
			}
			catch (InvalidOperationException ex2)
			{
				ULS.SendTraceTag(19462114U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to load a manifest from '{0}' because the JSON response does not appear to be a valid Manifest object. Exception:{1}", new object[] { fileLocation, ex2 });
				throw;
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(19462115U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to load a manifest from the URI '{0}' a generic exception was caught:{1}", new object[] { fileLocation, ex3 });
				throw;
			}
			return spbaseManifest;
		}

		// Token: 0x060049D8 RID: 18904 RVA: 0x002416E0 File Offset: 0x0023F8E0
		internal static SPBaseManifest LoadManifest<T>(Uri manifestUri, bool disableCertificateValidation = false) where T : SPBaseManifest
		{
			RemoteCertificateValidationCallback remoteCertificateValidationCallback = null;
			SPBaseManifest spbaseManifest = null;
			HttpWebRequest httpWebRequest = (HttpWebRequest)SPWebRequest.SafeCreate(manifestUri, SPContext.Current, typeof(T), "static");
			if (httpWebRequest == null)
			{
				ULS.SendTraceTag(19462144U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to load a manifest from the URI '{0}' because the WebRequest could not be created.", new object[] { manifestUri });
				return null;
			}
			httpWebRequest.CachePolicy = new HttpRequestCachePolicy(HttpRequestCacheLevel.NoCacheNoStore);
			if (disableCertificateValidation && (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DebugOnlyCookieRedirect) || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DebugOnlyCookieRedirect2)))
			{
				HttpWebRequest httpWebRequest2 = httpWebRequest;
				Delegate serverCertificateValidationCallback = httpWebRequest2.ServerCertificateValidationCallback;
				if (remoteCertificateValidationCallback == null)
				{
					remoteCertificateValidationCallback = (object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) => true;
				}
				httpWebRequest2.ServerCertificateValidationCallback = (RemoteCertificateValidationCallback)Delegate.Combine(serverCertificateValidationCallback, remoteCertificateValidationCallback);
			}
			try
			{
				using (WebResponse response = httpWebRequest.GetResponse())
				{
					using (Stream responseStream = response.GetResponseStream())
					{
						using (StreamReader streamReader = new StreamReader(responseStream))
						{
							string text = streamReader.ReadToEnd();
							spbaseManifest = SPBaseManifest.DeserializeManifest<T>(text, manifestUri.ToString());
						}
					}
				}
			}
			catch (InvalidOperationException ex)
			{
				ULS.SendTraceTag(19462145U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Failed to load a manifest from the URI '{0}' because of a network error.", new object[] { manifestUri, ex });
				throw;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(19462146U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Failed to load a manifest from the URI '{0}' because a general exception was thrown, exception:{1}", new object[] { manifestUri, ex2 });
				throw;
			}
			return spbaseManifest;
		}

		// Token: 0x060049D9 RID: 18905 RVA: 0x0024188C File Offset: 0x0023FA8C
		protected static SPBaseManifest LoadManifest<T>(string fullFilePath) where T : SPBaseManifest
		{
			SPBaseManifest spbaseManifest = null;
			try
			{
				using (StreamReader streamReader = new StreamReader(fullFilePath))
				{
					string text = streamReader.ReadToEnd();
					spbaseManifest = SPBaseManifest.DeserializeManifest<T>(text, fullFilePath);
				}
			}
			catch (FileNotFoundException ex)
			{
				ULS.SendTraceTag(19462147U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to load a manifest from the file '{0}' because the file did not exist. Exception:{1}", new object[] { fullFilePath, ex });
				throw;
			}
			catch (IOException ex2)
			{
				ULS.SendTraceTag(19462148U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to load a manifest from the file '{0}' because of a general I/O error. Exception:{1}", new object[] { fullFilePath, ex2 });
				throw;
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(19462149U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to load a manifest from the file '{0}' because of a general exception:{1}", new object[] { fullFilePath, ex3 });
				throw;
			}
			return spbaseManifest;
		}

		// Token: 0x04002E05 RID: 11781
		protected const string ManifestsRelativePath = "template\\manifests";

		// Token: 0x04002E06 RID: 11782
		protected static readonly SPVolatileCache<string, SPBaseManifest> manifestCache = new SPVolatileCache<string, SPBaseManifest>("Manifest Cache");
	}
}
