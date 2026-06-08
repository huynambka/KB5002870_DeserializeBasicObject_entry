using System;
using System.Collections.Specialized;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.SharePoint.Utilities;

internal class SPUserCodeFlighting
{
	private bool m_ExtendUserCodeTimeOutForLongRunningOperations;

	private NameValueCollection m_flights;

	internal bool ExtendUserCodeTimeOutForLongRunningOperations => m_ExtendUserCodeTimeOutForLongRunningOperations;

	internal NameValueCollection Flights => m_flights;

	private SPUserCodeFlighting()
	{
		TryGetFlights();
	}

	internal static SPUserCodeFlighting GetFlights()
	{
		return new SPUserCodeFlighting();
	}

	private void TryGetFlights()
	{
		try
		{
			m_flights = null;
			m_ExtendUserCodeTimeOutForLongRunningOperations = DarkDeploymentUtility.IsFeatureEnabledEx(ExpFeatureId.ExtendUserCodeTimeOutForLongRunningOperations);
			if (m_ExtendUserCodeTimeOutForLongRunningOperations)
			{
				m_flights = new NameValueCollection();
				ULS.SendTraceTag(17929486u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "ExtendUserCodeTimeOutForLongRunningOperations flight is enabled.");
				m_flights.Add("ExtendUserCodeTimeOutForLongRunningOperations", "1");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17929487u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Failed to get flights. Failure will be ignored and operation will continue. Exception is {0}.", ex.ToString());
		}
	}
}
