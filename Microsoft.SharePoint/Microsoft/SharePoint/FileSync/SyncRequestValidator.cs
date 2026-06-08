using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003404 RID: 13316
	internal abstract class SyncRequestValidator : ISyncRequestValidator
	{
		// Token: 0x1700A068 RID: 41064
		// (get) Token: 0x0601F18E RID: 127374 RVA: 0x00AB362B File Offset: 0x00AB182B
		// (set) Token: 0x0601F18F RID: 127375 RVA: 0x00AB3633 File Offset: 0x00AB1833
		public HttpStatusCode StatusCode { get; set; }

		// Token: 0x1700A069 RID: 41065
		// (get) Token: 0x0601F190 RID: 127376 RVA: 0x00AB363C File Offset: 0x00AB183C
		// (set) Token: 0x0601F191 RID: 127377 RVA: 0x00AB3644 File Offset: 0x00AB1844
		public string ClientErrorCode { get; private set; }

		// Token: 0x1700A06A RID: 41066
		// (get) Token: 0x0601F192 RID: 127378 RVA: 0x00AB364D File Offset: 0x00AB184D
		// (set) Token: 0x0601F193 RID: 127379 RVA: 0x00AB3655 File Offset: 0x00AB1855
		public int MaxItemCount { get; private set; }

		// Token: 0x1700A06B RID: 41067
		// (get) Token: 0x0601F194 RID: 127380 RVA: 0x00AB365E File Offset: 0x00AB185E
		// (set) Token: 0x0601F195 RID: 127381 RVA: 0x00AB3666 File Offset: 0x00AB1866
		public int ItemDepth { get; private set; }

		// Token: 0x1700A06C RID: 41068
		// (get) Token: 0x0601F196 RID: 127382 RVA: 0x00AB366F File Offset: 0x00AB186F
		// (set) Token: 0x0601F197 RID: 127383 RVA: 0x00AB3677 File Offset: 0x00AB1877
		public int PageIndex { get; private set; }

		// Token: 0x1700A06D RID: 41069
		// (get) Token: 0x0601F198 RID: 127384 RVA: 0x00AB3680 File Offset: 0x00AB1880
		// (set) Token: 0x0601F199 RID: 127385 RVA: 0x00AB3688 File Offset: 0x00AB1888
		public int PageSize { get; private set; }

		// Token: 0x1700A06E RID: 41070
		// (get) Token: 0x0601F19A RID: 127386 RVA: 0x00AB3691 File Offset: 0x00AB1891
		// (set) Token: 0x0601F19B RID: 127387 RVA: 0x00AB3699 File Offset: 0x00AB1899
		public SyncView SyncViewType { get; private set; }

		// Token: 0x1700A06F RID: 41071
		// (get) Token: 0x0601F19C RID: 127388 RVA: 0x00AB36A2 File Offset: 0x00AB18A2
		// (set) Token: 0x0601F19D RID: 127389 RVA: 0x00AB36AA File Offset: 0x00AB18AA
		public string SyncToken { get; private set; }

		// Token: 0x1700A070 RID: 41072
		// (get) Token: 0x0601F19E RID: 127390 RVA: 0x00AB36B3 File Offset: 0x00AB18B3
		// (set) Token: 0x0601F19F RID: 127391 RVA: 0x00AB36BB File Offset: 0x00AB18BB
		public string SyncScopeID { get; private set; }

		// Token: 0x1700A071 RID: 41073
		// (get) Token: 0x0601F1A0 RID: 127392 RVA: 0x00AB36C4 File Offset: 0x00AB18C4
		// (set) Token: 0x0601F1A1 RID: 127393 RVA: 0x00AB36CC File Offset: 0x00AB18CC
		public string ResourceID { get; private set; }

		// Token: 0x1700A072 RID: 41074
		// (get) Token: 0x0601F1A2 RID: 127394 RVA: 0x00AB36D5 File Offset: 0x00AB18D5
		// (set) Token: 0x0601F1A3 RID: 127395 RVA: 0x00AB36DD File Offset: 0x00AB18DD
		public SyncChangeBatch SyncChanges { get; protected set; }

		// Token: 0x1700A073 RID: 41075
		// (get) Token: 0x0601F1A4 RID: 127396 RVA: 0x00AB36E6 File Offset: 0x00AB18E6
		// (set) Token: 0x0601F1A5 RID: 127397 RVA: 0x00AB36EE File Offset: 0x00AB18EE
		public BitsUploadInfo UploadInfo { get; protected set; }

		// Token: 0x1700A074 RID: 41076
		// (get) Token: 0x0601F1A6 RID: 127398 RVA: 0x00AB36F7 File Offset: 0x00AB18F7
		// (set) Token: 0x0601F1A7 RID: 127399 RVA: 0x00AB36FF File Offset: 0x00AB18FF
		public SyncSubscriptionCreationParameters SubscriptionCreateInfo { get; protected set; }

		// Token: 0x1700A075 RID: 41077
		// (get) Token: 0x0601F1A8 RID: 127400 RVA: 0x00AB3708 File Offset: 0x00AB1908
		// (set) Token: 0x0601F1A9 RID: 127401 RVA: 0x00AB3710 File Offset: 0x00AB1910
		public string ETagToMatch { get; protected set; }

		// Token: 0x1700A076 RID: 41078
		// (get) Token: 0x0601F1AA RID: 127402 RVA: 0x00AB3719 File Offset: 0x00AB1919
		// (set) Token: 0x0601F1AB RID: 127403 RVA: 0x00AB3721 File Offset: 0x00AB1921
		public bool IsDiffGram { get; protected set; }

		// Token: 0x0601F1AC RID: 127404 RVA: 0x00AB372C File Offset: 0x00AB192C
		public bool IsValid(SyncRequestContext requestContext)
		{
			this.StatusCode = HttpStatusCode.OK;
			this.MaxItemCount = 0;
			this.PageSize = 0;
			this.PageIndex = 0;
			string text = null;
			requestContext.QueryStrings.TryGetValue(QueryStringType.SyncToken, out text);
			this.SyncToken = text;
			this.ItemDepth = 0;
			this.UriParameters = requestContext.UriParameters;
			this.QueryParameters = requestContext.QueryStrings;
			this.SyncScopeID = SyncUtils.GetUriParameter(UriParameterType.ScopeId, this.UriParameters);
			this.ResourceID = SyncUtils.GetUriParameter(UriParameterType.ResourceId, this.UriParameters);
			this.RequestHeaders = requestContext.Headers;
			this.RequestPayload = requestContext.InputStream;
			this.SyncChanges = null;
			this.SyncViewType = SyncRequestValidator.FindSyncView(this.QueryParameters);
			this.UploadInfo = null;
			this.ErrorMessage = null;
			if (!this.IsRequestValid())
			{
				return false;
			}
			if (requestContext.PolicySettings.IsClientUpgradeThroughUserAgentNeeded(requestContext.UserAgent))
			{
				this.StatusCode = HttpStatusCode.BadRequest;
				this.ClientErrorCode = "UserAgentBanned";
				return false;
			}
			return true;
		}

		// Token: 0x0601F1AD RID: 127405 RVA: 0x00AB3828 File Offset: 0x00AB1A28
		private static SyncView FindSyncView(Dictionary<QueryStringType, string> collection)
		{
			if (!collection.ContainsKey(QueryStringType.View))
			{
				return SyncView.NotSet;
			}
			string text = collection[QueryStringType.View];
			if (string.Equals(text, "SkyDriveSync", StringComparison.OrdinalIgnoreCase))
			{
				return SyncView.SkyDriveSync;
			}
			if (string.Equals(text, "SkyDriveSyncQR5", StringComparison.OrdinalIgnoreCase))
			{
				return SyncView.SkyDriveSyncQR5;
			}
			return SyncView.NotSet;
		}

		// Token: 0x1700A077 RID: 41079
		// (get) Token: 0x0601F1AE RID: 127406 RVA: 0x00AB3869 File Offset: 0x00AB1A69
		// (set) Token: 0x0601F1AF RID: 127407 RVA: 0x00AB3871 File Offset: 0x00AB1A71
		protected Dictionary<UriParameterType, string> UriParameters { get; set; }

		// Token: 0x1700A078 RID: 41080
		// (get) Token: 0x0601F1B0 RID: 127408 RVA: 0x00AB387A File Offset: 0x00AB1A7A
		// (set) Token: 0x0601F1B1 RID: 127409 RVA: 0x00AB3882 File Offset: 0x00AB1A82
		protected Dictionary<QueryStringType, string> QueryParameters { get; set; }

		// Token: 0x1700A079 RID: 41081
		// (get) Token: 0x0601F1B2 RID: 127410 RVA: 0x00AB388B File Offset: 0x00AB1A8B
		// (set) Token: 0x0601F1B3 RID: 127411 RVA: 0x00AB3893 File Offset: 0x00AB1A93
		protected Dictionary<HeaderType, string> RequestHeaders { get; set; }

		// Token: 0x1700A07A RID: 41082
		// (get) Token: 0x0601F1B4 RID: 127412 RVA: 0x00AB389C File Offset: 0x00AB1A9C
		// (set) Token: 0x0601F1B5 RID: 127413 RVA: 0x00AB38A4 File Offset: 0x00AB1AA4
		protected Stream RequestPayload { get; set; }

		// Token: 0x1700A07B RID: 41083
		// (get) Token: 0x0601F1B6 RID: 127414 RVA: 0x00AB38AD File Offset: 0x00AB1AAD
		// (set) Token: 0x0601F1B7 RID: 127415 RVA: 0x00AB38B5 File Offset: 0x00AB1AB5
		protected KeyValuePair<string, string> ModifierIdentity { get; set; }

		// Token: 0x1700A07C RID: 41084
		// (get) Token: 0x0601F1B8 RID: 127416 RVA: 0x00AB38BE File Offset: 0x00AB1ABE
		// (set) Token: 0x0601F1B9 RID: 127417 RVA: 0x00AB38C6 File Offset: 0x00AB1AC6
		protected string ErrorMessage { get; set; }

		// Token: 0x0601F1BA RID: 127418
		protected abstract bool IsRequestValid();

		// Token: 0x0601F1BB RID: 127419 RVA: 0x00AB38CF File Offset: 0x00AB1ACF
		protected bool IsFilterChanges()
		{
			if (this.QueryParameters != null && this.QueryParameters.Count > 0 && SyncUtils.Contains(this.QueryParameters, QueryStringType.Filter, "Changes"))
			{
				return true;
			}
			this.ErrorMessage = "Invalid filter change query parameter.";
			return false;
		}

		// Token: 0x0601F1BC RID: 127420 RVA: 0x00AB3908 File Offset: 0x00AB1B08
		protected bool IsInlineBlobsFalse()
		{
			if (this.QueryParameters == null || this.QueryParameters.Count == 0 || !this.QueryParameters.ContainsKey(QueryStringType.InlineBlobs) || SyncUtils.Contains(this.QueryParameters, QueryStringType.InlineBlobs, "False"))
			{
				return true;
			}
			this.ErrorMessage = "Invalid inline blobs query parameter.";
			return false;
		}

		// Token: 0x0601F1BD RID: 127421 RVA: 0x00AB395C File Offset: 0x00AB1B5C
		protected bool IsMaxItemCount()
		{
			if (this.QueryParameters == null || this.QueryParameters.Count == 0 || !this.QueryParameters.ContainsKey(QueryStringType.MaxItemCount))
			{
				this.MaxItemCount = 200;
				return true;
			}
			string text = this.QueryParameters[QueryStringType.MaxItemCount];
			if (string.IsNullOrWhiteSpace(text))
			{
				return true;
			}
			int num = 0;
			if (!int.TryParse(text, out num) || num < 0)
			{
				this.ErrorMessage = "Invalid max item count query parameter.";
				return false;
			}
			this.MaxItemCount = num;
			return true;
		}

		// Token: 0x0601F1BE RID: 127422 RVA: 0x00AB39D8 File Offset: 0x00AB1BD8
		protected void SetSyncToken()
		{
			if (this.QueryParameters == null || this.QueryParameters.Count == 0 || !this.QueryParameters.ContainsKey(QueryStringType.SyncToken) || string.IsNullOrWhiteSpace(this.QueryParameters[QueryStringType.SyncToken]))
			{
				return;
			}
			this.SyncToken = this.QueryParameters[QueryStringType.SyncToken];
		}

		// Token: 0x0601F1BF RID: 127423 RVA: 0x00AB3A30 File Offset: 0x00AB1C30
		protected bool IsWeb3sExpandQuotaState()
		{
			if (this.QueryParameters == null || this.QueryParameters.Count < 1 || !SyncUtils.Contains(this.QueryParameters, QueryStringType.Web3sExpand, "QuotaState"))
			{
				this.ErrorMessage = "No quota state query parameter.";
				return false;
			}
			if (!this.QueryParameters.ContainsKey(QueryStringType.View) && !string.Equals(this.QueryParameters[QueryStringType.View], "SkyDriveSync"))
			{
				this.ErrorMessage = "Missing or invalid sync view query parameter.";
				return false;
			}
			return true;
		}

		// Token: 0x0601F1C0 RID: 127424 RVA: 0x00AB3AA8 File Offset: 0x00AB1CA8
		protected bool IsItemDepth()
		{
			if (this.QueryParameters == null || this.QueryParameters.Count == 0 || !this.QueryParameters.ContainsKey(QueryStringType.Depth))
			{
				return true;
			}
			string text = this.QueryParameters[QueryStringType.Depth];
			if (string.IsNullOrWhiteSpace(text))
			{
				return true;
			}
			int num = 0;
			if (!int.TryParse(text, out num))
			{
				this.ErrorMessage = "Invalid depth query parameter.";
				return false;
			}
			if (num < 0 || num > 1)
			{
				this.ErrorMessage = "Out-range depth query parameter.";
				return false;
			}
			this.ItemDepth = num;
			return true;
		}

		// Token: 0x0601F1C1 RID: 127425 RVA: 0x00AB3B28 File Offset: 0x00AB1D28
		protected void GetItemWeb3sPaging()
		{
			int num = 0;
			int num2 = 0;
			if (this.QueryParameters == null || this.QueryParameters.Count == 0 || !this.QueryParameters.ContainsKey(QueryStringType.Web3sPaging))
			{
				this.PageIndex = 0;
				this.PageSize = 200;
				return;
			}
			string text = this.QueryParameters[QueryStringType.Web3sPaging];
			if (string.IsNullOrWhiteSpace(text))
			{
				this.PageIndex = 0;
				this.PageSize = 200;
				return;
			}
			string[] array = text.Split(new char[] { ',' });
			if (!int.TryParse(array[0], out num))
			{
				return;
			}
			if (array.Length > 1 && !int.TryParse(array[1], out num2))
			{
				return;
			}
			this.PageIndex = num;
			this.PageSize = num2;
		}

		// Token: 0x0601F1C2 RID: 127426 RVA: 0x00AB3BDC File Offset: 0x00AB1DDC
		protected bool IsXSyncOptionsHierarchicalKnowledge()
		{
			if (this.RequestHeaders == null || this.RequestHeaders.Count == 0 || !this.RequestHeaders.ContainsKey(HeaderType.XSyncOptions) || SyncUtils.ContainsHeaderValue(this.RequestHeaders, HeaderType.XSyncOptions, "HierarchicalKnowledge"))
			{
				return true;
			}
			this.ErrorMessage = "Invalid XSyncOptions header.";
			return false;
		}

		// Token: 0x0601F1C3 RID: 127427 RVA: 0x00AB3C30 File Offset: 0x00AB1E30
		protected bool IsSyncRequest()
		{
			bool flag = this.IsFilterChanges();
			bool flag2 = this.IsInlineBlobsFalse();
			bool flag3 = this.IsMaxItemCount();
			if (!flag || !flag2 || !flag3)
			{
				if (string.IsNullOrEmpty(this.ErrorMessage))
				{
					ULS.SendTraceTag(5572609U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "SyncRequestValidator.IsSyncRequest: unknown validation failure. IsFilterChanges:{0}; IsInlineBlobsFalse:{1}; IsMaxItemCount: {2}", new object[] { flag, flag2, flag3 });
					this.ErrorMessage = "IsSyncRequest: validation failed for unknown parse reason";
				}
				throw new ClientSyncBadRequestException(this.ErrorMessage);
			}
			this.SetSyncToken();
			if (!this.IsXSyncOptionsHierarchicalKnowledge())
			{
				this.StatusCode = HttpStatusCode.NotAcceptable;
				return false;
			}
			this.StatusCode = HttpStatusCode.OK;
			return true;
		}

		// Token: 0x0601F1C4 RID: 127428 RVA: 0x00AB3CDF File Offset: 0x00AB1EDF
		protected bool IsContentType(string contentType)
		{
			if (SyncUtils.ContainsHeaderValue(this.RequestHeaders, HeaderType.ContentType, contentType))
			{
				return true;
			}
			this.ErrorMessage = "Missing or invalid content type.";
			return false;
		}

		// Token: 0x0601F1C5 RID: 127429 RVA: 0x00AB3D00 File Offset: 0x00AB1F00
		protected bool ContainsInvalidQueryString()
		{
			if ((this.QueryParameters.ContainsKey(QueryStringType.Filter) && !string.Equals(this.QueryParameters[QueryStringType.Filter], "Changes")) || (this.QueryParameters.ContainsKey(QueryStringType.InlineBlobs) && !string.Equals(this.QueryParameters[QueryStringType.InlineBlobs], "False")))
			{
				return true;
			}
			this.ErrorMessage = "Invalid query string.";
			return false;
		}

		// Token: 0x0601F1C6 RID: 127430 RVA: 0x00AB3D68 File Offset: 0x00AB1F68
		protected bool IsXCustomIdentityHeader()
		{
			if (this.RequestHeaders == null || !this.RequestHeaders.ContainsKey(HeaderType.XCustomIdentity) || string.IsNullOrWhiteSpace(this.RequestHeaders[HeaderType.XCustomIdentity]))
			{
				this.ErrorMessage = "Missing XCustomIdentity header.";
				return false;
			}
			string[] array = this.RequestHeaders[HeaderType.XCustomIdentity].Split(new char[] { '=' });
			if (array.Length < 2)
			{
				this.ErrorMessage = "Invalid XCustomIdentity header.";
				return false;
			}
			this.ModifierIdentity = new KeyValuePair<string, string>(array[0], array[1]);
			return true;
		}

		// Token: 0x0601F1C7 RID: 127431 RVA: 0x00AB3DF4 File Offset: 0x00AB1FF4
		protected bool IsCrudRequest(out bool isMultipart)
		{
			isMultipart = this.IsContentType("multipart/related");
			if (!isMultipart)
			{
				if (!this.IsContentType("Application/Web3s+xml") && !this.IsContentType("application/Delta"))
				{
					return false;
				}
				this.ErrorMessage = null;
			}
			this.SetSyncToken();
			return this.IsXCustomIdentityHeader() && this.RequestPayload != null;
		}
	}
}
