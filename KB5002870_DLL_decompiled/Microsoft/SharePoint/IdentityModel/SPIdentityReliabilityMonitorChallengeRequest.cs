using System;
using System.Collections.Generic;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel;

public class SPIdentityReliabilityMonitorChallengeRequest : SPIdentityReliabilityMonitorBase
{
	protected SPIdentityReliabilityMonitorCookie m_cookie;

	protected internal SPIdentityReliabilityMonitorChallengeRequest(HttpApplication httpApplication, string pattern)
		: base("Application Authentication Pipeline", TaggingUtilities.ReserveTag(18695395u), TaggingUtilities.ReserveTag(18695424u), TaggingUtilities.ReserveTag(18695425u), TaggingUtilities.ReserveTag(18695426u), TaggingUtilities.ReserveTag(18695427u), TaggingUtilities.ReserveTag(18695428u), "SPIdentityReliabilityMonitor", ExpFeatureId.AuthZenMonitorADAL)
	{
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Expected O, but got Unknown
		if (httpApplication != null && httpApplication.Request != null && httpApplication.Request.Headers != null && httpApplication.Request.Headers[pattern] != null && m_MonitorFlight.HasValue && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(m_MonitorFlight.Value))
		{
			Dictionary<string, object> dictionary = null;
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenMonitorADALCookie))
			{
				m_cookie = new SPIdentityReliabilityMonitorCookie(httpApplication.Context);
				m_cookie.Read();
				dictionary = new Dictionary<string, object>
				{
					{ "Result", "SPIdentityReliabilityMonitorChallengeRequest" },
					{
						"ADALChallengeCorrelationId",
						m_cookie["ADALChallengeCorrelationId"]
					},
					{
						"ADALAuthenticateCorrelationId",
						m_cookie["ADALAuthenticateCorrelationId"]
					}
				};
				m_cookie = new SPIdentityReliabilityMonitorCookie(httpApplication.Context);
				m_cookie.Read();
				m_cookie.AddPropertyValue("ADALChallengeCorrelationId", ULS.CorrelationGetVisibleID().ToString());
				m_cookie.Write();
			}
			m_SPReliabilityMonitor = new SPReliabilityMonitor(m_ScenarioName, m_StartTag, m_SuccessTag, m_UnexpectedFailureTag, (SPLogType)0, dictionary);
		}
	}

	public override void UnexpectedFailure(Exception exception, Dictionary<string, object> properties = null)
	{
		if (m_cookie != null)
		{
			m_cookie.Remove();
			m_cookie = null;
		}
		base.UnexpectedFailure(exception, properties);
	}

	public override void ExpectedFailure(uint tag, string message)
	{
		if (m_cookie != null)
		{
			m_cookie.Remove();
			m_cookie = null;
		}
		base.ExpectedFailure(tag, message);
	}

	public void SuccessAndCleanup(Dictionary<string, object> messages = null)
	{
		if (m_cookie != null)
		{
			m_cookie.Remove();
			m_cookie = null;
		}
		base.Success(messages);
	}
}
