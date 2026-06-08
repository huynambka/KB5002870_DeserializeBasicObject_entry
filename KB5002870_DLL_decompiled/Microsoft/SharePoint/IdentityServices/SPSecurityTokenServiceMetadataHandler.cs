using System;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.IdentityServices;

internal class SPSecurityTokenServiceMetadataHandler : UnsecuredLayoutsPageBase, IHttpHandler
{
	internal enum MetadataType
	{
		Signing,
		Root
	}

	internal const string RootCertificateRelativePathValue = "/rootcertificate";

	internal const string MetadataPageRelativePath = "jsonmetadata.ashx";

	internal const string MetadataV1JsonRelativePath = "/_layouts/15/metadata/json/1";

	internal const string RootCertificateMetadataV1JsonRelativePath = "/_layouts/15/metadata/json/1/rootcertificate";

	public new bool IsReusable => false;

	protected override bool AllowAnonymousAccess => true;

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
				ULS.SendTraceTag(1877083u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Verbose, "SPSecurityTokenServiceMetadataHandler: Will deny the request for non-ssl urls. Request Url: {0}", SPAlternateUrl.ContextUri.ToString());
				SPUtilityInternal.Send403(context);
				return;
			}
		}
		MetadataType requestedMetadataType = GetRequestedMetadataType(context.Request.PathInfo);
		MetadataType metadataType = requestedMetadataType;
		SPSecurityTokenServiceMetadataDocument metadataDocument = ((metadataType != MetadataType.Root) ? GenerateMetadataDocument() : GenerateRootMetadataDocument());
		string s = SPSecurityTokenServiceMetadataClient.Serialize(metadataDocument);
		HttpResponse response = context.Response;
		response.ContentType = "application/json";
		response.Write(s);
		response.Flush();
	}

	private SPSecurityTokenServiceMetadataDocument GenerateRootMetadataDocument()
	{
		SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
		SPLocalLoginProvider localLoginProvider = localOrThrow.LocalLoginProvider;
		return localLoginProvider.RootCertificateMetadataDocument;
	}

	private MetadataType GetRequestedMetadataType(string typeQueryParameter)
	{
		if (!string.IsNullOrWhiteSpace(typeQueryParameter) && typeQueryParameter.Equals("/rootcertificate", StringComparison.OrdinalIgnoreCase))
		{
			return MetadataType.Root;
		}
		return MetadataType.Signing;
	}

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
}
