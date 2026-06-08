using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.MicroService.Internal
{
	// Token: 0x02001D0E RID: 7438
	internal class SPMediaAnalysisRequestItem
	{
		// Token: 0x0601263C RID: 75324 RVA: 0x0070E549 File Offset: 0x0070C749
		public SPMediaAnalysisRequestItem(List<SPMediaAnalysisDataContract> dataSet, ICredentials credential)
		{
			this._dataContractList = new List<SPMediaAnalysisDataContract>(dataSet);
			this.RequestCredential = credential;
			this.ValidateParams();
		}

		// Token: 0x0601263D RID: 75325 RVA: 0x0070E56C File Offset: 0x0070C76C
		public SPMediaAnalysisRequestItem(SPMediaAnalysisDataContract data, ICredentials credential)
		{
			this._dataContractList = new List<SPMediaAnalysisDataContract> { data };
			this.RequestCredential = credential;
			this.ValidateParams();
		}

		// Token: 0x1700594E RID: 22862
		// (get) Token: 0x0601263E RID: 75326 RVA: 0x0070E5A0 File Offset: 0x0070C7A0
		public SPMediaAnalysisDataContract[] DataContractSet
		{
			get
			{
				return this._dataContractList.AsReadOnly().ToArray<SPMediaAnalysisDataContract>();
			}
		}

		// Token: 0x1700594F RID: 22863
		// (get) Token: 0x0601263F RID: 75327 RVA: 0x0070E5B2 File Offset: 0x0070C7B2
		// (set) Token: 0x06012640 RID: 75328 RVA: 0x0070E5BA File Offset: 0x0070C7BA
		public ICredentials RequestCredential { get; private set; }

		// Token: 0x06012641 RID: 75329 RVA: 0x0070E5C4 File Offset: 0x0070C7C4
		public WebRequest CreateMediaAnalysisWebRequest(bool isTimerJob = false)
		{
			string mediaBatchAnalysisUrl = MediaTAUrlGenerator.GetMediaBatchAnalysisUrl();
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			foreach (SPMediaAnalysisDataContract spmediaAnalysisDataContract in this.DataContractSet)
			{
				spmediaAnalysisDataContract.CorrelationId = ULS.CorrelationGetVisibleID();
			}
			string text = javaScriptSerializer.Serialize(this.DataContractSet);
			byte[] bytes = Encoding.UTF8.GetBytes(text);
			WebRequest webRequest = null;
			try
			{
				webRequest = MicroServiceUtilities.CreateWebRequestToMicroservice(mediaBatchAnalysisUrl, MicroServiceUtilities.RequestType.PUT, bytes, this.RequestCredential, 10000, "application/json;odata=verbose", isTimerJob);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20714708U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "SPMediaAnalysisRequestItem_CreateMediaAnalysisRequest failed: {0}", new object[] { ex.ToString() });
				throw;
			}
			return webRequest;
		}

		// Token: 0x06012642 RID: 75330 RVA: 0x0070E688 File Offset: 0x0070C888
		private void ValidateParams()
		{
			if (this.RequestCredential == null)
			{
				throw new ArgumentNullException("RequestCredential");
			}
			if (this._dataContractList.Count == 0)
			{
				throw new ArgumentException("Empty MediaAnalysisDataContractList");
			}
			if (this._dataContractList.Count > 100)
			{
				throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Maximum docs per request is {0}; the current number of docs is {1}", new object[]
				{
					100,
					this._dataContractList.Count
				}));
			}
			using (List<SPMediaAnalysisDataContract>.Enumerator enumerator = this._dataContractList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current == null)
					{
						throw new ArgumentNullException("MediaAnalysisDataContract");
					}
				}
			}
		}

		// Token: 0x0400C1DC RID: 49628
		private List<SPMediaAnalysisDataContract> _dataContractList;
	}
}
