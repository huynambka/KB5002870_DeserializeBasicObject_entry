using System;
using System.Collections.Generic;
using System.Net;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Vroom.Providers.Substrate;

public class ExchangeCredentials : IExchangeCredentials
{
	public ICredentials GetExchangeCredentials(string scope)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		ICredentials result = null;
		SPReliabilityMonitor val = new SPReliabilityMonitor("VroomFSV2_Substrate_GetExchangeCredentials", TaggingUtilities.ReserveTag(36808219u), TaggingUtilities.ReserveTag(36808220u), TaggingUtilities.ReserveTag(36808221u), (SPLogType)0, (Dictionary<string, object>)null);
		try
		{
			SPServiceContext current = SPServiceContext.Current;
			string text = default(string);
			if (!SPAuthenticationRealmCache.Current.TryGetAuthenticationRealm(current, ref text))
			{
				text = SPAuthenticationRealmCache.Current.RefreshAuthenticationRealm(current);
			}
			SPIdentityContext current2 = SPIdentityContext.Current;
			result = (ICredentials)SPOAuth2BearerCredentials.CreateESTSCredential(current2, scope, text);
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
		}
		catch (Exception ex)
		{
			((SPReliabilityMonitorBase)val).UnexpectedFailure(ex, (Dictionary<string, object>)null);
			ULS.SendTraceTag(36808222u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Error in GetExchangeCredentials : failed to retrieve credentials :{0}", new object[1] { ex.Message });
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return result;
	}
}
