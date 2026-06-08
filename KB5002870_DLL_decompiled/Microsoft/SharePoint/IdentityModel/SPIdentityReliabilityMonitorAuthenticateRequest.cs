using System.Collections.Generic;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel;

public class SPIdentityReliabilityMonitorAuthenticateRequest : SPIdentityReliabilityMonitorBase
{
	protected SPIdentityReliabilityMonitorCookie m_cookie;

	protected internal SPIdentityReliabilityMonitorAuthenticateRequest(HttpApplication httpApplication, string pattern)
		: base("Application Authentication Pipeline", TaggingUtilities.ReserveTag(18695429u), TaggingUtilities.ReserveTag(18695430u), TaggingUtilities.ReserveTag(18695431u), TaggingUtilities.ReserveTag(18695432u), TaggingUtilities.ReserveTag(18695433u), TaggingUtilities.ReserveTag(18695434u), "SPIdentityReliabilityMonitor", ExpFeatureId.AuthZenMonitorADAL)
	{
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Expected O, but got Unknown
		if (httpApplication != null && httpApplication.Request != null && null != httpApplication.Request.Url && httpApplication.Request.Url.ToString().Contains(pattern) && m_MonitorFlight.HasValue && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(m_MonitorFlight.Value))
		{
			Dictionary<string, object> dictionary = null;
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenMonitorADALCookie))
			{
				m_cookie = new SPIdentityReliabilityMonitorCookie(httpApplication.Context);
				m_cookie.Read();
				dictionary = new Dictionary<string, object>
				{
					{ "Result", "SPIdentityReliabilityMonitorAuthenticateRequest" },
					{
						"ADALChallengeCorrelationId",
						m_cookie["ADALChallengeCorrelationId"]
					},
					{
						"ADALAuthenticateCorrelationId",
						m_cookie["ADALAuthenticateCorrelationId"]
					}
				};
				m_cookie.AddPropertyValue("ADALAuthenticateCorrelationId", ULS.CorrelationGetVisibleID().ToString());
				m_cookie.Write();
			}
			m_SPReliabilityMonitor = new SPReliabilityMonitor(m_ScenarioName, m_StartTag, m_SuccessTag, m_UnexpectedFailureTag, (SPLogType)0, dictionary);
		}
	}
}
