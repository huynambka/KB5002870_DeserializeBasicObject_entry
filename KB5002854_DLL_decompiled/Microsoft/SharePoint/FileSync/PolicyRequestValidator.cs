using System.Net;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync;

internal class PolicyRequestValidator : SyncRequestValidator
{
	protected override bool IsRequestValid()
	{
		if (base.RequestHeaders == null || base.RequestHeaders.Count < 1 || !base.RequestHeaders.ContainsKey(HeaderType.Accept) || SyncUtils.MatchesOneHeaderValue(base.RequestHeaders, HeaderType.Accept, new string[4] { "*/*", "Application/*", "Application/Web3s+xml", "Application/Xml" }))
		{
			base.StatusCode = HttpStatusCode.OK;
			return true;
		}
		ULS.SendTraceTag(4485463u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "PolicyRequestValidator.IsRequestValid: Invalid accept header - {0}", (base.RequestHeaders != null && base.RequestHeaders.Count > 0 && base.RequestHeaders.ContainsKey(HeaderType.Accept)) ? base.RequestHeaders[HeaderType.Accept] : string.Empty);
		throw new ClientSyncNotAcceptableException("Invalid accept header");
	}
}
