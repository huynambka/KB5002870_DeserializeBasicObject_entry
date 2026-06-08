using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.IdentityModel.OAuth2
{
	// Token: 0x02001D4D RID: 7501
	internal static class SPOAuth2EndpointIdentityFactory
	{
		// Token: 0x06012902 RID: 76034 RVA: 0x0071E8D0 File Offset: 0x0071CAD0
		public static bool TryCreateForInbound(Uri endpointAddress, out OAuth2EndpointIdentity endpointIdentity)
		{
			if (null == endpointAddress)
			{
				throw new ArgumentNullException("endpointAddress");
			}
			endpointIdentity = null;
			SPApplicationAuthenticationAllowedEndPoint spapplicationAuthenticationAllowedEndPoint;
			if (SPOAuth2EndpointIdentityFactory.TryMatchAllowedApplicationEndPoint(endpointAddress, out spapplicationAuthenticationAllowedEndPoint))
			{
				string text = SPAuthenticationRealmCache.Current.RefreshAuthenticationRealm(SPServiceContext.Current);
				endpointIdentity = OAuth2EndpointIdentity.Create(text, spapplicationAuthenticationAllowedEndPoint.ApplicationId, endpointAddress);
				return true;
			}
			return false;
		}

		// Token: 0x06012903 RID: 76035 RVA: 0x0071E920 File Offset: 0x0071CB20
		private static bool TryMatchAllowedApplicationEndPoint(Uri contextUri, out SPApplicationAuthenticationAllowedEndPoint endPoint)
		{
			if (null == contextUri)
			{
				throw new ArgumentNullException("contextUri");
			}
			if (!contextUri.IsAbsoluteUri)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.InvariantCulture, "UriNotExpectedKind", new object[]
				{
					UriKind.Absolute,
					UriKind.Relative
				}), contextUri.ToString());
			}
			endPoint = null;
			CompareInfo compareInfo = CompareInfo.GetCompareInfo(CultureInfo.InvariantCulture.LCID);
			foreach (SPApplicationAuthenticationAllowedEndPoint spapplicationAuthenticationAllowedEndPoint in SPOAuth2EndpointIdentityFactory.s_AllowedEndPoints)
			{
				if (-1 != compareInfo.IndexOf(contextUri.AbsoluteUri, spapplicationAuthenticationAllowedEndPoint.RelativeEndPoint, CompareOptions.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(2462111U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "SPApplicationAuthenticationModule: IsAppAllowedEndPoint returned true because request endpoint matches:{0}", new object[] { spapplicationAuthenticationAllowedEndPoint.RelativeEndPoint });
					endPoint = spapplicationAuthenticationAllowedEndPoint;
					return true;
				}
			}
			return false;
		}

		// Token: 0x0400C39A RID: 50074
		private static SPApplicationAuthenticationAllowedEndPoint[] s_AllowedEndPoints = new SPApplicationAuthenticationAllowedEndPoint[]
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
	}
}
