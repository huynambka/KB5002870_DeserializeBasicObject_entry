using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033F5 RID: 13301
	internal class PolicyRequestProcessor : SyncRequestProcessorBase
	{
		// Token: 0x1700A049 RID: 41033
		// (get) Token: 0x0601F13B RID: 127291 RVA: 0x00AB26E7 File Offset: 0x00AB08E7
		public override RequestType RequestType
		{
			get
			{
				return RequestType.Policy;
			}
		}

		// Token: 0x0601F13C RID: 127292 RVA: 0x00AB26EC File Offset: 0x00AB08EC
		protected override SyncResponseContext ProcessSyncRequest()
		{
			ISyncResponseBuilder<SyncPolicy> syncResponseBuilder = new PolicyResponseBuilder();
			SyncPolicy policy = base.DataRetriever.GetPolicy();
			if (policy == null)
			{
				throw new ClientSyncInternalServerErrorException("policy data is null");
			}
			policy.UserAgentType = base.RequestContext.UserAgentType;
			policy.UserAgentVersion = base.RequestContext.UserAgentVersion;
			return syncResponseBuilder.BuildResponse(policy);
		}

		// Token: 0x0601F13D RID: 127293 RVA: 0x00AB2742 File Offset: 0x00AB0942
		protected override ISyncRequestValidator GetRequestValidator()
		{
			return new PolicyRequestValidator();
		}
	}
}
