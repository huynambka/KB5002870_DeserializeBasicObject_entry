using System;
using System.Net;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003406 RID: 13318
	internal class PolicyRequestValidator : SyncRequestValidator
	{
		// Token: 0x0601F1CB RID: 127435 RVA: 0x00AB3E8C File Offset: 0x00AB208C
		protected override bool IsRequestValid()
		{
			if (base.RequestHeaders == null || base.RequestHeaders.Count < 1 || !base.RequestHeaders.ContainsKey(HeaderType.Accept) || SyncUtils.MatchesOneHeaderValue(base.RequestHeaders, HeaderType.Accept, new string[] { "*/*", "Application/*", "Application/Web3s+xml", "Application/Xml" }))
			{
				base.StatusCode = HttpStatusCode.OK;
				return true;
			}
			ULS.SendTraceTag(4485463U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "PolicyRequestValidator.IsRequestValid: Invalid accept header - {0}", new object[] { (base.RequestHeaders != null && base.RequestHeaders.Count > 0 && base.RequestHeaders.ContainsKey(HeaderType.Accept)) ? base.RequestHeaders[HeaderType.Accept] : string.Empty });
			throw new ClientSyncNotAcceptableException("Invalid accept header");
		}
	}
}
