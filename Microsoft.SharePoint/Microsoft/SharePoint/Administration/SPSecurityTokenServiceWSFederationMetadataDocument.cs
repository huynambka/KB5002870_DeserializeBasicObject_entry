using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020003AB RID: 939
	[DataContract]
	internal sealed class SPSecurityTokenServiceWSFederationMetadataDocument : SPSecurityTokenServiceMetadataDocument
	{
		// Token: 0x06002D16 RID: 11542 RVA: 0x001F23C4 File Offset: 0x001F05C4
		public override string CreateIssuerOrIssuerTemplate()
		{
			string text = base.Issuer;
			if (string.IsNullOrWhiteSpace(text))
			{
				ULS.SendTraceTag(4478216U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "SPTrustedAccessProvider: Issuer name is empty for Trusted Access Provider '{0}'. Defaulting to ServiceName@* wildcard format. This doesn't indicate a problem if the document belongs to a trust broker", new object[] { base.Name });
				if (string.IsNullOrWhiteSpace(base.ServiceName))
				{
					ULS.SendTraceTag(4478217U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "SPTrustedAccessProvider: ServiceName in metadata document is empty for Trusted Access Provider '{0}'", new object[] { base.Name });
					throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "ServiceNameIsNotAvailableInMetadataDocument", new object[0]));
				}
				text = base.ServiceName + "*";
			}
			return text;
		}

		// Token: 0x06002D17 RID: 11543 RVA: 0x001F246C File Offset: 0x001F066C
		internal override SPSecurityTokenServiceMetadataDocument Clone()
		{
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			string text = javaScriptSerializer.Serialize(this);
			SPSecurityTokenServiceMetadataDocument spsecurityTokenServiceMetadataDocument = javaScriptSerializer.Deserialize<SPSecurityTokenServiceWSFederationMetadataDocument>(text);
			if (spsecurityTokenServiceMetadataDocument == null)
			{
				throw new InvalidOperationException();
			}
			return spsecurityTokenServiceMetadataDocument;
		}

		// Token: 0x040020A6 RID: 8358
		private const string ContextIdTemplateWildCard = "*";
	}
}
