using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.IdentityModel.OAuth2;

internal static class SPOAuth2EndpointIdentityFactory
{
	private static SPApplicationAuthenticationAllowedEndPoint[] s_AllowedEndPoints = new SPApplicationAuthenticationAllowedEndPoint[6]
	{
		new SPApplicationAuthenticationAllowedEndPoint
		{
			RelativeEndPoint = "/_vti_bin/client.svc",
			ApplicationId = "00000003-0000-0ff1-ce00-000000000000"
		},
		new SPApplicationAuthenticationAllowedEndPoint
		{
			RelativeEndPoint = "/_vti_bin/listdata.svc",
			ApplicationId = "00000003-0000-0ff1-ce00-000000000000"
		},
		new SPApplicationAuthenticationAllowedEndPoint
		{
			RelativeEndPoint = "/_vti_bin/sites.asmx",
			ApplicationId = "00000003-0000-0ff1-ce00-000000000000"
		},
		new SPApplicationAuthenticationAllowedEndPoint
		{
			RelativeEndPoint = "/_api/",
			ApplicationId = "00000003-0000-0ff1-ce00-000000000000"
		},
		new SPApplicationAuthenticationAllowedEndPoint
		{
			RelativeEndPoint = "/_vti_bin/wopi.ashx",
			ApplicationId = "wopi"
		},
		new SPApplicationAuthenticationAllowedEndPoint
		{
			RelativeEndPoint = "/_vti_bin/homeapi.ashx",
			ApplicationId = "00000003-0000-0ff1-ce00-000000000000"
		}
	};

	public static bool TryCreateForInbound(Uri endpointAddress, out OAuth2EndpointIdentity endpointIdentity)
	{
		if (null == endpointAddress)
		{
			throw new ArgumentNullException("endpointAddress");
		}
		endpointIdentity = null;
		if (TryMatchAllowedApplicationEndPoint(endpointAddress, out var endPoint))
		{
			string realm = SPAuthenticationRealmCache.Current.RefreshAuthenticationRealm(SPServiceContext.Current);
			endpointIdentity = OAuth2EndpointIdentity.Create(realm, endPoint.ApplicationId, endpointAddress);
			return true;
		}
		return false;
	}

	private static bool TryMatchAllowedApplicationEndPoint(Uri contextUri, out SPApplicationAuthenticationAllowedEndPoint endPoint)
	{
		if (null == contextUri)
		{
			throw new ArgumentNullException("contextUri");
		}
		if (!contextUri.IsAbsoluteUri)
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.InvariantCulture, "UriNotExpectedKind", UriKind.Absolute, UriKind.Relative), contextUri.ToString());
		}
		endPoint = null;
		CompareInfo compareInfo = CompareInfo.GetCompareInfo(CultureInfo.InvariantCulture.LCID);
		SPApplicationAuthenticationAllowedEndPoint[] array = s_AllowedEndPoints;
		foreach (SPApplicationAuthenticationAllowedEndPoint sPApplicationAuthenticationAllowedEndPoint in array)
		{
			if (-1 != compareInfo.IndexOf(contextUri.AbsoluteUri, sPApplicationAuthenticationAllowedEndPoint.RelativeEndPoint, CompareOptions.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(2462111u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPApplicationAuthenticationModule: IsAppAllowedEndPoint returned true because request endpoint matches:{0}", sPApplicationAuthenticationAllowedEndPoint.RelativeEndPoint);
				endPoint = sPApplicationAuthenticationAllowedEndPoint;
				return true;
			}
		}
		return false;
	}
}
