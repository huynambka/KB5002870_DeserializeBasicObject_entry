using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

[DataContract]
internal class SPSecurityTokenServiceMetadataDocument
{
	private const string ContextIdTemplateWildCard = "@*";

	public Uri AuthorizationUri { get; set; }

	public Uri EndSessionUri { get; set; }

	public Uri TokenUri { get; set; }

	[DataMember(Name = "serviceName", EmitDefaultValue = false)]
	public string ServiceName { get; set; }

	[DataMember(Name = "name", EmitDefaultValue = false)]
	public string Name { get; set; }

	[DataMember(Name = "realm", EmitDefaultValue = false)]
	public string Realm { get; set; }

	[DataMember(Name = "issuer", EmitDefaultValue = false)]
	public string Issuer { get; set; }

	[DataMember(Name = "endpoints", EmitDefaultValue = false)]
	public List<SPSecurityTokenServiceMetadataEndpoint> Endpoints { get; set; }

	[DataMember(Name = "keys", EmitDefaultValue = false)]
	public List<SPSecurityTokenServiceMetadataKey> Keys { get; set; }

	internal virtual SPSecurityTokenServiceMetadataDocument Clone()
	{
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		string input = javaScriptSerializer.Serialize(this);
		SPSecurityTokenServiceMetadataDocument sPSecurityTokenServiceMetadataDocument = javaScriptSerializer.Deserialize<SPSecurityTokenServiceMetadataDocument>(input);
		if (sPSecurityTokenServiceMetadataDocument == null)
		{
			throw new InvalidOperationException();
		}
		return sPSecurityTokenServiceMetadataDocument;
	}

	public virtual string CreateIssuerOrIssuerTemplate()
	{
		string text = Issuer;
		if (string.IsNullOrWhiteSpace(text))
		{
			ULS.SendTraceTag(4478214u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Issuer name is empty for Trusted Access Provider '{0}'. Defaulting to ServiceName@* wildcard format. This doesn't indicate a problem if the document belongs to a trust broker", Name);
			if (string.IsNullOrWhiteSpace(ServiceName))
			{
				ULS.SendTraceTag(4478215u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPTrustedAccessProvider: ServiceName in metadata document is empty for Trusted Access Provider '{0}'", Name);
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "ServiceNameIsNotAvailableInMetadataDocument"));
			}
			text = ServiceName + "@*";
		}
		return text;
	}

	public bool IsValid()
	{
		bool result = true;
		if (Keys == null)
		{
			result = false;
		}
		else if (Keys.Count == 0)
		{
			result = false;
		}
		else if (string.IsNullOrWhiteSpace(Issuer) && string.IsNullOrWhiteSpace(ServiceName))
		{
			result = false;
		}
		return result;
	}
}
