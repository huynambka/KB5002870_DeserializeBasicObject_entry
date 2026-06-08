using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

[DataContract]
internal sealed class SPSecurityTokenServiceWSFederationMetadataDocument : SPSecurityTokenServiceMetadataDocument
{
	private const string ContextIdTemplateWildCard = "*";

	public override string CreateIssuerOrIssuerTemplate()
	{
		string text = base.Issuer;
		if (string.IsNullOrWhiteSpace(text))
		{
			ULS.SendTraceTag(4478216u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Issuer name is empty for Trusted Access Provider '{0}'. Defaulting to ServiceName@* wildcard format. This doesn't indicate a problem if the document belongs to a trust broker", base.Name);
			if (string.IsNullOrWhiteSpace(base.ServiceName))
			{
				ULS.SendTraceTag(4478217u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPTrustedAccessProvider: ServiceName in metadata document is empty for Trusted Access Provider '{0}'", base.Name);
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "ServiceNameIsNotAvailableInMetadataDocument"));
			}
			text = base.ServiceName + "*";
		}
		return text;
	}

	internal override SPSecurityTokenServiceMetadataDocument Clone()
	{
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		string input = javaScriptSerializer.Serialize(this);
		SPSecurityTokenServiceMetadataDocument sPSecurityTokenServiceMetadataDocument = javaScriptSerializer.Deserialize<SPSecurityTokenServiceWSFederationMetadataDocument>(input);
		if (sPSecurityTokenServiceMetadataDocument == null)
		{
			throw new InvalidOperationException();
		}
		return sPSecurityTokenServiceMetadataDocument;
	}
}
