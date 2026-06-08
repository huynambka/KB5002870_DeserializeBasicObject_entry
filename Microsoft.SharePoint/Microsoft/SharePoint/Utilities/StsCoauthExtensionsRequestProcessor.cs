using System;
using Cobalt;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200113F RID: 4415
	internal class StsCoauthExtensionsRequestProcessor : RequestExecutor
	{
		// Token: 0x0600B10A RID: 45322 RVA: 0x004744BD File Offset: 0x004726BD
		public override bool HandlesRequest(Request request)
		{
			return request.RequestCategory == RequestCategory.CoauthExtensions;
		}

		// Token: 0x0600B10B RID: 45323 RVA: 0x004744C8 File Offset: 0x004726C8
		protected override void OnExecuteRequest(Request request)
		{
			if (this.m_spFile == null)
			{
				request.SetCompletedWithError(new Error(ErrorValue.RequestFailedForUnknownReason, 0U));
				return;
			}
			try
			{
				AmIAloneRequest amIAloneRequest = request as AmIAloneRequest;
				if (amIAloneRequest != null)
				{
					bool flag = !CobaltUtils.IsFileCoauthoring(this.SpFile);
					amIAloneRequest.Output = new AmIAloneRequest.OutputType
					{
						AmIAlone = flag
					};
					amIAloneRequest.SetCompletedSuccessfully();
				}
				else
				{
					request.SetCompletedWithError(new Error(ErrorValue.RequestNotSupported, 0U));
				}
			}
			catch (Exception ex)
			{
				HostServices.Instance.CompleteRequestWithError(request, ex);
			}
		}

		// Token: 0x1700353B RID: 13627
		// (get) Token: 0x0600B10C RID: 45324 RVA: 0x00474554 File Offset: 0x00472754
		// (set) Token: 0x0600B10D RID: 45325 RVA: 0x0047455C File Offset: 0x0047275C
		public SPFile SpFile
		{
			get
			{
				return this.m_spFile;
			}
			set
			{
				this.m_spFile = value;
			}
		}

		// Token: 0x0400657B RID: 25979
		private SPFile m_spFile;
	}
}
