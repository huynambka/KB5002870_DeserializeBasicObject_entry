using System;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.IdentityServices
{
	// Token: 0x02001B7C RID: 7036
	internal class SPSecurityTokenServiceMetadataHandler : UnsecuredLayoutsPageBase, IHttpHandler
	{
		// Token: 0x170055D6 RID: 21974
		// (get) Token: 0x0601189C RID: 71836 RVA: 0x006CE862 File Offset: 0x006CCA62
		public new bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170055D7 RID: 21975
		// (get) Token: 0x0601189D RID: 71837 RVA: 0x006CE865 File Offset: 0x006CCA65
		protected override bool AllowAnonymousAccess
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0601189E RID: 71838 RVA: 0x006CE868 File Offset: 0x006CCA68
		public new void ProcessRequest(HttpContext context)
		{
			if (context == null || context.Request == null || context.Request.QueryString == null || context.Response == null)
			{
				throw new ArgumentNullException("context");
			}
			if (SPAlternateUrl.ContextUri.Scheme.Equals(Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase))
			{
				SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
				if (!localOrThrow.AllowMetadataOverHttp)
				{
					ULS.SendTraceTag(1877083U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPSecurityTokenServiceMetadataHandler: Will deny the request for non-ssl urls. Request Url: {0}", new object[] { SPAlternateUrl.ContextUri.ToString() });
					SPUtilityInternal.Send403(context, false);
					return;
				}
			}
			SPSecurityTokenServiceMetadataHandler.MetadataType requestedMetadataType = this.GetRequestedMetadataType(context.Request.PathInfo);
			SPSecurityTokenServiceMetadataHandler.MetadataType metadataType = requestedMetadataType;
			SPSecurityTokenServiceMetadataDocument spsecurityTokenServiceMetadataDocument;
			if (metadataType == SPSecurityTokenServiceMetadataHandler.MetadataType.Root)
			{
				spsecurityTokenServiceMetadataDocument = this.GenerateRootMetadataDocument();
			}
			else
			{
				spsecurityTokenServiceMetadataDocument = this.GenerateMetadataDocument();
			}
			string text = SPSecurityTokenServiceMetadataClient.Serialize(spsecurityTokenServiceMetadataDocument);
			HttpResponse response = context.Response;
			response.ContentType = "application/json";
			response.Write(text);
			response.Flush();
		}

		// Token: 0x0601189F RID: 71839 RVA: 0x006CE950 File Offset: 0x006CCB50
		private SPSecurityTokenServiceMetadataDocument GenerateRootMetadataDocument()
		{
			SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
			SPLocalLoginProvider localLoginProvider = localOrThrow.LocalLoginProvider;
			return localLoginProvider.RootCertificateMetadataDocument;
		}

		// Token: 0x060118A0 RID: 71840 RVA: 0x006CE972 File Offset: 0x006CCB72
		private SPSecurityTokenServiceMetadataHandler.MetadataType GetRequestedMetadataType(string typeQueryParameter)
		{
			if (!string.IsNullOrWhiteSpace(typeQueryParameter) && typeQueryParameter.Equals("/rootcertificate", StringComparison.OrdinalIgnoreCase))
			{
				return SPSecurityTokenServiceMetadataHandler.MetadataType.Root;
			}
			return SPSecurityTokenServiceMetadataHandler.MetadataType.Signing;
		}

		// Token: 0x060118A1 RID: 71841 RVA: 0x006CE990 File Offset: 0x006CCB90
		private SPSecurityTokenServiceMetadataDocument GenerateMetadataDocument()
		{
			SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
			SPSecurityTokenServiceMetadataDocument globalMetadataDocument = localOrThrow.LocalLoginProvider.GlobalMetadataDocument;
			if (localOrThrow.HybridStsSelectionEnabled)
			{
				globalMetadataDocument.Issuer = localOrThrow.NameIdentifier;
			}
			else
			{
				globalMetadataDocument.Issuer = OAuth2EndpointIdentity.Create(globalMetadataDocument.Realm, globalMetadataDocument.ServiceName, null).ToString();
			}
			return globalMetadataDocument;
		}

		// Token: 0x0400B835 RID: 47157
		internal const string RootCertificateRelativePathValue = "/rootcertificate";

		// Token: 0x0400B836 RID: 47158
		internal const string MetadataPageRelativePath = "jsonmetadata.ashx";

		// Token: 0x0400B837 RID: 47159
		internal const string MetadataV1JsonRelativePath = "/_layouts/15/metadata/json/1";

		// Token: 0x0400B838 RID: 47160
		internal const string RootCertificateMetadataV1JsonRelativePath = "/_layouts/15/metadata/json/1/rootcertificate";

		// Token: 0x02001B7D RID: 7037
		internal enum MetadataType
		{
			// Token: 0x0400B83A RID: 47162
			Signing,
			// Token: 0x0400B83B RID: 47163
			Root
		}
	}
}
