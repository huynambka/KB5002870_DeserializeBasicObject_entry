using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.Owin;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Vroom.Application.Logging;
using Microsoft.Vroom.Exceptions;
using Microsoft.Vroom.Extensions;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Helpers;

internal static class MultiGeoHelper
{
	private static readonly Guid MultiGeoKillswitch = new Guid("C568B72B-9C6E-4BEB-AE56-237604062102");

	internal static Func<SPSite> Open(Func<SPSite> func, Guid siteId)
	{
		return delegate
		{
			IFeatureHelper featureHelper = Selma.Get<IFeatureHelper>();
			if (featureHelper.IsKilled(MultiGeoKillswitch, "3/7/2018", "MultiGeoKillswitch"))
			{
				return func();
			}
			ITracer tracer = Selma.Get<ITracer>();
			IOwinRequest request = Selma.Get<IOwinRequest>();
			SPSite val = null;
			try
			{
				val = func();
			}
			catch (FileNotFoundException)
			{
				throw;
			}
			return RedirectIfSiteMoved(val, request, tracer);
		};
	}

	internal static Func<SPSite> Open(Func<SPSite> func, Uri siteUrl, bool redirectIfHostMismatch = false, bool validateHostnameForRedirect = false)
	{
		return Open(func, siteUrl.AbsoluteUri, redirectIfHostMismatch, validateHostnameForRedirect);
	}

	internal static Func<SPSite> Open(Func<SPSite> func, string siteUrl, bool redirectIfHostMismatch = false, bool validateHostnameForRedirect = false)
	{
		return delegate
		{
			IFeatureHelper featureHelper = Selma.Get<IFeatureHelper>();
			if (featureHelper.IsKilled(MultiGeoKillswitch, "3/7/2018", "MultiGeoKillswitch"))
			{
				return func();
			}
			ITracer val = Selma.Get<ITracer>();
			IOwinRequest val2 = Selma.Get<IOwinRequest>();
			if (redirectIfHostMismatch)
			{
				Uri uri = new Uri(siteUrl);
				bool flag = false;
				string host = val2.Uri.Host;
				if (!uri.Host.Equals(host, StringComparison.OrdinalIgnoreCase))
				{
					val.Report("Site Url being opened is on different host than current request").ID(TaggingUtilities.ReserveTag(36508189u));
					throw GetSiteMovedException(uri, val2, val).ID<PermanentRedirectVroomException>(TaggingUtilities.ReserveTag(36508191u));
				}
			}
			SPSite site = func();
			return RedirectIfSiteMoved(site, val2, val);
		};
	}

	private static SPSite RedirectIfSiteMoved(SPSite site, IOwinRequest request, ITracer tracer)
	{
		return site;
	}

	private static PermanentRedirectVroomException GetSiteMovedException(Uri redirectUri, IOwinRequest request, ITracer tracer)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		Uri contextUri = Selma.Get<ISPAlternateUrl>().ContextUri;
		redirectUri = GenerateSiteRedirectUri(redirectUri, contextUri, tracer);
		PermanentRedirectVroomException ex = new PermanentRedirectVroomException(redirectUri);
		if (((IDictionary<string, string[]>)request.Headers).TryGetValue("X-AGS-RouteKey", out string[] value))
		{
			string text = value[0];
			if (text != null)
			{
				ex.AddHeader("X-AGSRESP-TransparentRedirect", "true", false);
				ex.AddHeader("X-AGSRESP-RouteKey", text, false);
				ex.AddHeader("X-AGSRESP-RouteKeyApplicationEndpointList", redirectUri.Host, false);
			}
		}
		return ex;
	}

	private static Uri GenerateSiteRedirectUri(Uri newSiteUri, Uri currentRequestUri, ITracer tracer)
	{
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected O, but got Unknown
		string absolutePath = currentRequestUri.AbsolutePath;
		int num = absolutePath.IndexOf("/_api/v2.", StringComparison.OrdinalIgnoreCase);
		if (num >= 0)
		{
			UriBuilder uriBuilder;
			if (num > 0)
			{
				tracer.Report("GenerateSiteRedirectUri: sitepath specified and will be included in redirected URI").ID(TaggingUtilities.ReserveTag(36508194u));
				uriBuilder = new UriBuilder(newSiteUri);
			}
			else
			{
				tracer.Report("GenerateSiteRedirectUri: sitepath not specified and will be removed from redirected URI").ID(TaggingUtilities.ReserveTag(36508195u));
				UriBuilder uriBuilder2 = new UriBuilder();
				uriBuilder2.Scheme = newSiteUri.Scheme;
				uriBuilder2.Host = newSiteUri.Host;
				uriBuilder = uriBuilder2;
			}
			if (!uriBuilder.Path.EndsWith("/"))
			{
				uriBuilder.Path += '/';
			}
			string text = absolutePath.Substring(num + 1);
			uriBuilder.Path += text;
			string query = currentRequestUri.Query;
			if (!string.IsNullOrEmpty(query))
			{
				uriBuilder.Query = query.Substring(1);
			}
			return uriBuilder.Uri;
		}
		ULS.SendTraceTag(36508224u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "GenerateSiteRedirectUri called on non-vroom path");
		throw ExceptionExtensions.ID<GeneralVroomException>(new GeneralVroomException((ErrorType)1, "GenerateSiteRedirectUri called on non-vroom path"), TaggingUtilities.ReserveTag(36508225u));
	}
}
