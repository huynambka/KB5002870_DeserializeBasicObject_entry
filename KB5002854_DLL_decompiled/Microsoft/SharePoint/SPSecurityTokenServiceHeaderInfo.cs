using System;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

[DataContract(Name = "SecurityTokenService", Namespace = "http://schemas.microsoft.com/sharepoint/securitytokenservice")]
internal sealed class SPSecurityTokenServiceHeaderInfo
{
	internal const string HeaderName = "SecurityTokenService";

	internal const string HeaderNamespace = "http://schemas.microsoft.com/sharepoint/securitytokenservice";

	[DataMember(Name = "correlationId")]
	private Guid m_CorrelationId;

	public Guid CorrelationId => m_CorrelationId;

	private SPSecurityTokenServiceHeaderInfo(Guid correlationId)
	{
		m_CorrelationId = correlationId;
	}

	internal static SPSecurityTokenServiceHeaderInfo Create()
	{
		SPSecurityTokenServiceHeaderInfo result;
		try
		{
			result = new SPSecurityTokenServiceHeaderInfo(ULS.CorrelationGet());
		}
		catch (Exception ex)
		{
			result = null;
			ULS.SendTraceTag(1050081u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "Exception while trying ULS.CorrelationGet() in the SPSecurityTokenServiceInfoHeader Create: {0}", ex);
		}
		return result;
	}
}
