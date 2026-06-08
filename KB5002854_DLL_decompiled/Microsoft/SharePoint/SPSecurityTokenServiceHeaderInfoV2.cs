using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint;

[DataContract(Name = "SecurityTokenServiceV2", Namespace = "http://schemas.microsoft.com/sharepoint/securitytokenservice")]
internal sealed class SPSecurityTokenServiceHeaderInfoV2
{
	internal const string HeaderName = "SecurityTokenServiceV2";

	internal const string HeaderNamespace = "http://schemas.microsoft.com/sharepoint/securitytokenservice";

	[DataMember(Name = "correlationId")]
	private Guid m_CorrelationId;

	[DataMember(Name = "devdashboardIsEnabled")]
	private bool m_DeveloperDashboardIsEnabled;

	public Guid CorrelationId => m_CorrelationId;

	public bool DeveloperDashboardIsEnabled => m_DeveloperDashboardIsEnabled;

	private SPSecurityTokenServiceHeaderInfoV2(Guid correlationId, bool developerDashboardIsEnabled)
	{
		m_CorrelationId = correlationId;
		m_DeveloperDashboardIsEnabled = developerDashboardIsEnabled;
	}

	internal static SPSecurityTokenServiceHeaderInfoV2 Create()
	{
		SPSecurityTokenServiceHeaderInfoV2 result;
		try
		{
			result = new SPSecurityTokenServiceHeaderInfoV2(ULS.CorrelationGet(), DeveloperDashboard.IsEnabled);
		}
		catch (Exception ex)
		{
			result = null;
			ULS.SendTraceTag(25031368u, ULSCat.msoulscat_WSS_SecurityTokenServiceCaller, ULSTraceLevel.High, "Exception while trying to create SPSecurityTokenServiceInfoHeader. Exception: '{0}'.", ex);
		}
		return result;
	}
}
