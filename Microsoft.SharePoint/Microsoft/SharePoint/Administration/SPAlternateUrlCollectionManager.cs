using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000724 RID: 1828
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPAlternateUrlCollectionManager : SPPersistedChildCollection<SPAlternateUrlCollection>, IEnumerable<SPAlternateUrlCollection>, IEnumerable<SPAlternateUrl>, IEnumerable
	{
		// Token: 0x17001396 RID: 5014
		// (get) Token: 0x06004759 RID: 18265 RVA: 0x00231544 File Offset: 0x0022F744
		internal string Xml
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				using (StringWriter stringWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture))
				{
					XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
					xmlTextWriter.Formatting = Formatting.Indented;
					xmlTextWriter.WriteStartElement("AlternateDomains");
					xmlTextWriter.WriteRaw("\r\n");
					foreach (SPAlternateUrlCollection spalternateUrlCollection in this)
					{
						xmlTextWriter.WriteRaw(spalternateUrlCollection.GetXmlInternal(false));
						xmlTextWriter.WriteRaw("\r\n");
					}
					xmlTextWriter.WriteEndElement();
					xmlTextWriter.Close();
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x0600475A RID: 18266 RVA: 0x00231604 File Offset: 0x0022F804
		internal SPAlternateUrlCollectionManager(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x0600475B RID: 18267 RVA: 0x00231610 File Offset: 0x0022F810
		public Uri RebaseUriWithAlternateUri(Uri requestUri)
		{
			return this.RebaseUriWithAlternateUri(requestUri, null);
		}

		// Token: 0x0600475C RID: 18268 RVA: 0x00231630 File Offset: 0x0022F830
		public Uri RebaseUriWithAlternateUri(Uri requestUri, SPUrlZone? desiredZone)
		{
			if (requestUri.IsFile)
			{
				return requestUri;
			}
			Uri uri = SPAlternateUrl.Canonicalize(requestUri);
			SPAlternateUrl spalternateUrl = this.LookupAlternateUrl(uri);
			if (spalternateUrl == null)
			{
				if (requestUri.IsLoopback)
				{
					spalternateUrl = this.LookupAlternateUrl(new UriBuilder(uri)
					{
						Host = Environment.MachineName
					}.Uri);
				}
				if (spalternateUrl == null)
				{
					SPFarm spfarm = base.Parent as SPFarm;
					if (spfarm != null && desiredZone != null)
					{
						ISPSiteLookupInfo ispsiteLookupInfo = SPSiteCache.LookupHostHeaderSite(requestUri, spfarm);
						if (ispsiteLookupInfo != null)
						{
							Guid siteId = ispsiteLookupInfo.SiteId;
							if (ispsiteLookupInfo.SiteId != Guid.Empty)
							{
								Uri uri2 = null;
								if (desiredZone.Value != SPUrlZone.Default)
								{
									SPSite.VerifyMultiUrlMode();
									uri2 = SPAlternateUrl.GetHostNamedSiteUrl(ispsiteLookupInfo.SiteId, desiredZone.Value, spfarm);
								}
								if (uri2 == null)
								{
									uri2 = new Uri(SPHostHeaderSiteUri.GetSchemeString(ispsiteLookupInfo.HostHeaderSiteUriScheme) + Uri.SchemeDelimiter + ispsiteLookupInfo.Path);
								}
								return new UriBuilder(requestUri)
								{
									Host = uri2.Host,
									Port = uri2.Port,
									Scheme = uri2.Scheme
								}.Uri;
							}
						}
					}
					return requestUri;
				}
			}
			return this.RebaseUriWithAlternateUriCore(requestUri, spalternateUrl, desiredZone);
		}

		// Token: 0x0600475D RID: 18269 RVA: 0x00231778 File Offset: 0x0022F978
		internal static SPAlternateUrl HandleUnmappedRequestUrl(Uri requestUri, SPAlternateUrlCollection collection)
		{
			bool flag = SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin();
			if (Interlocked.Decrement(ref SPAlternateUrlCollectionManager.s_UnmappedURLAccesses) > 0 || flag)
			{
				string leftPart = requestUri.GetLeftPart(UriPartial.Authority);
				ULSEvent.eventAAMNotConfigured.Send(collection.GetResponseUrl(SPUrlZone.Default).IncomingUrl, leftPart, leftPart);
			}
			SPAlternateUrl spalternateUrl = new SPAlternateUrl(SPAlternateUrl.Canonicalize(requestUri), SPUrlZone.Default);
			spalternateUrl.SetCollection(collection);
			SPAlternateUrl.SetContextUri(requestUri);
			return spalternateUrl;
		}

		// Token: 0x0600475E RID: 18270 RVA: 0x002317D8 File Offset: 0x0022F9D8
		internal Uri RebaseUriWithAlternateUriCore(Uri requestUri, SPAlternateUrl alternateRequestUri, SPUrlZone? desiredZone)
		{
			if (requestUri.IsFile)
			{
				return requestUri;
			}
			if (alternateRequestUri == null)
			{
				return requestUri;
			}
			Uri uri = alternateRequestUri.Collection.GetResponseUrl((desiredZone != null) ? desiredZone.Value : alternateRequestUri.UrlZone).Uri;
			return new UriBuilder(requestUri)
			{
				Scheme = uri.Scheme,
				Host = uri.Host,
				Port = uri.Port
			}.Uri;
		}

		// Token: 0x0600475F RID: 18271 RVA: 0x00231850 File Offset: 0x0022FA50
		public SPAlternateUrl LookupAlternateUrl(Uri canonicalRequestUri)
		{
			SPVolatileCache<Uri, SPAlternateUrl> spvolatileCache = this.m_Cache;
			if (spvolatileCache == null)
			{
				spvolatileCache = new SPVolatileCache<Uri, SPAlternateUrl>("Alternate Url Lookup Cache");
				foreach (SPAlternateUrlCollection spalternateUrlCollection in this)
				{
					foreach (SPAlternateUrl spalternateUrl in spalternateUrlCollection)
					{
						spvolatileCache[spalternateUrl.Uri] = spalternateUrl;
					}
				}
				this.m_Cache = spvolatileCache;
			}
			return spvolatileCache[canonicalRequestUri];
		}

		// Token: 0x06004760 RID: 18272 RVA: 0x002318F8 File Offset: 0x0022FAF8
		public string SerializeUrlForStorage(string url)
		{
			if (string.IsNullOrEmpty(url))
			{
				return url;
			}
			int num = url.IndexOf(Uri.SchemeDelimiter);
			if (-1 == num)
			{
				return url;
			}
			num += Uri.SchemeDelimiter.Length;
			int num2 = url.IndexOf('/', num);
			Uri uri;
			if (-1 == num2)
			{
				num2 = url.Length;
				uri = new Uri(url);
			}
			else
			{
				uri = new Uri(url.Substring(0, num2 + 1));
			}
			SPAlternateUrl spalternateUrl = this.LookupAlternateUrl(uri);
			if (spalternateUrl == null)
			{
				return url;
			}
			SPAlternateUrlCollection collection = spalternateUrl.Collection;
			if (null == collection)
			{
				return url;
			}
			SPAlternateUrl responseUrl = collection.GetResponseUrl(SPUrlZone.Default);
			if (responseUrl == null)
			{
				return url;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(responseUrl.IncomingUrl);
			stringBuilder.Append(url, num2, url.Length - num2);
			return stringBuilder.ToString();
		}

		// Token: 0x06004761 RID: 18273 RVA: 0x002319BC File Offset: 0x0022FBBC
		public string DeserializeUrlFromStorage(string serializedUrl, SPUrlZone zone)
		{
			return this.DeserializeUrlFromStorage(serializedUrl, zone, true);
		}

		// Token: 0x06004762 RID: 18274 RVA: 0x002319C8 File Offset: 0x0022FBC8
		internal string DeserializeUrlFromStorage(string serializedUrl, SPUrlZone zone, bool bOriginalString)
		{
			if (!SPAlternateUrl.IsValidUrlZone(zone))
			{
				throw new ArgumentOutOfRangeException("zone");
			}
			if (string.IsNullOrEmpty(serializedUrl))
			{
				return serializedUrl;
			}
			if ('/' == serializedUrl[0] || -1 == serializedUrl.IndexOf(Uri.SchemeDelimiter))
			{
				return serializedUrl;
			}
			Uri uri = this.RebaseUriWithAlternateUri(new Uri(serializedUrl), new SPUrlZone?(zone));
			if (null == uri)
			{
				return serializedUrl;
			}
			if (!bOriginalString)
			{
				return uri.AbsoluteUri;
			}
			return uri.OriginalString;
		}

		// Token: 0x06004763 RID: 18275 RVA: 0x00231A3B File Offset: 0x0022FC3B
		internal void FlushCaches()
		{
			this.m_Cache = null;
			SPWebApplication.FlushCaches();
		}

		// Token: 0x06004764 RID: 18276 RVA: 0x00231BFC File Offset: 0x0022FDFC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		IEnumerator<SPAlternateUrl> IEnumerable<SPAlternateUrl>.GetEnumerator()
		{
			foreach (SPAlternateUrlCollection collection in this)
			{
				foreach (SPAlternateUrl url in collection)
				{
					yield return url;
				}
			}
			yield break;
		}

		// Token: 0x06004765 RID: 18277 RVA: 0x00231DC8 File Offset: 0x0022FFC8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		IEnumerator IEnumerable.GetEnumerator()
		{
			foreach (SPAlternateUrlCollection collection in this)
			{
				foreach (SPAlternateUrl url in collection)
				{
					yield return url;
				}
			}
			yield break;
		}

		// Token: 0x06004766 RID: 18278 RVA: 0x00231F10 File Offset: 0x00230110
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		IEnumerator<SPAlternateUrlCollection> IEnumerable<SPAlternateUrlCollection>.GetEnumerator()
		{
			foreach (SPAlternateUrlCollection collection in this)
			{
				yield return collection;
			}
			yield break;
		}

		// Token: 0x04002CC9 RID: 11465
		private const string SerializedUrlPrefix = "://";

		// Token: 0x04002CCA RID: 11466
		private static readonly int SerializedGuidLength = Guid.NewGuid().ToString("D").Length;

		// Token: 0x04002CCB RID: 11467
		private static readonly int SerializedUrlPathIndex = "://".Length + SPAlternateUrlCollectionManager.SerializedGuidLength;

		// Token: 0x04002CCC RID: 11468
		private SPVolatileCache<Uri, SPAlternateUrl> m_Cache;

		// Token: 0x04002CCD RID: 11469
		private static int s_UnmappedURLAccesses = 25;
	}
}
