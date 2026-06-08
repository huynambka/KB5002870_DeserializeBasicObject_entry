using System;
using System.Globalization;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint
{
	// Token: 0x02001740 RID: 5952
	internal class WnsWebRequestTaskContext
	{
		// Token: 0x17004C09 RID: 19465
		// (get) Token: 0x0600F650 RID: 63056 RVA: 0x00604346 File Offset: 0x00602546
		// (set) Token: 0x0600F651 RID: 63057 RVA: 0x0060434E File Offset: 0x0060254E
		public string WnsChannel { get; set; }

		// Token: 0x17004C0A RID: 19466
		// (get) Token: 0x0600F652 RID: 63058 RVA: 0x00604357 File Offset: 0x00602557
		// (set) Token: 0x0600F653 RID: 63059 RVA: 0x0060435F File Offset: 0x0060255F
		public string SyncNotificationId { get; set; }

		// Token: 0x17004C0B RID: 19467
		// (get) Token: 0x0600F654 RID: 63060 RVA: 0x00604368 File Offset: 0x00602568
		// (set) Token: 0x0600F655 RID: 63061 RVA: 0x00604370 File Offset: 0x00602570
		public Guid DatabaseId { get; set; }

		// Token: 0x17004C0C RID: 19468
		// (get) Token: 0x0600F656 RID: 63062 RVA: 0x00604379 File Offset: 0x00602579
		// (set) Token: 0x0600F657 RID: 63063 RVA: 0x00604381 File Offset: 0x00602581
		public Guid SiteId { get; set; }

		// Token: 0x17004C0D RID: 19469
		// (get) Token: 0x0600F658 RID: 63064 RVA: 0x0060438A File Offset: 0x0060258A
		// (set) Token: 0x0600F659 RID: 63065 RVA: 0x00604392 File Offset: 0x00602592
		public Guid WebId { get; set; }

		// Token: 0x17004C0E RID: 19470
		// (get) Token: 0x0600F65A RID: 63066 RVA: 0x0060439B File Offset: 0x0060259B
		// (set) Token: 0x0600F65B RID: 63067 RVA: 0x006043A3 File Offset: 0x006025A3
		public Guid ListId { get; set; }

		// Token: 0x17004C0F RID: 19471
		// (get) Token: 0x0600F65C RID: 63068 RVA: 0x006043AC File Offset: 0x006025AC
		// (set) Token: 0x0600F65D RID: 63069 RVA: 0x006043B4 File Offset: 0x006025B4
		public Guid AlertId { get; set; }

		// Token: 0x17004C10 RID: 19472
		// (get) Token: 0x0600F65E RID: 63070 RVA: 0x006043BD File Offset: 0x006025BD
		// (set) Token: 0x0600F65F RID: 63071 RVA: 0x006043C5 File Offset: 0x006025C5
		public int UserId { get; set; }

		// Token: 0x17004C11 RID: 19473
		// (get) Token: 0x0600F660 RID: 63072 RVA: 0x006043CE File Offset: 0x006025CE
		// (set) Token: 0x0600F661 RID: 63073 RVA: 0x006043D6 File Offset: 0x006025D6
		public uint AuthFailureRetryCount { get; set; }

		// Token: 0x17004C12 RID: 19474
		// (get) Token: 0x0600F662 RID: 63074 RVA: 0x006043DF File Offset: 0x006025DF
		// (set) Token: 0x0600F663 RID: 63075 RVA: 0x006043E7 File Offset: 0x006025E7
		public uint ConnectionFailureRetryCount { get; set; }

		// Token: 0x17004C13 RID: 19475
		// (get) Token: 0x0600F664 RID: 63076 RVA: 0x006043F0 File Offset: 0x006025F0
		// (set) Token: 0x0600F665 RID: 63077 RVA: 0x006043F8 File Offset: 0x006025F8
		public uint ChannelThrottleTimeout { get; set; }

		// Token: 0x17004C14 RID: 19476
		// (get) Token: 0x0600F666 RID: 63078 RVA: 0x00604401 File Offset: 0x00602601
		// (set) Token: 0x0600F667 RID: 63079 RVA: 0x00604409 File Offset: 0x00602609
		public Guid CorrelationId { get; set; }

		// Token: 0x17004C15 RID: 19477
		// (get) Token: 0x0600F668 RID: 63080 RVA: 0x00604412 File Offset: 0x00602612
		// (set) Token: 0x0600F669 RID: 63081 RVA: 0x0060441A File Offset: 0x0060261A
		public string AccessToken { get; set; }

		// Token: 0x17004C16 RID: 19478
		// (get) Token: 0x0600F66A RID: 63082 RVA: 0x00604423 File Offset: 0x00602623
		// (set) Token: 0x0600F66B RID: 63083 RVA: 0x0060442B File Offset: 0x0060262B
		public string WebPushAppServerPublicKey { get; set; }

		// Token: 0x17004C17 RID: 19479
		// (get) Token: 0x0600F66C RID: 63084 RVA: 0x00604434 File Offset: 0x00602634
		// (set) Token: 0x0600F66D RID: 63085 RVA: 0x0060443C File Offset: 0x0060263C
		public WnsReasonCode ReasonCode { get; set; }

		// Token: 0x17004C18 RID: 19480
		// (get) Token: 0x0600F66E RID: 63086 RVA: 0x00604445 File Offset: 0x00602645
		// (set) Token: 0x0600F66F RID: 63087 RVA: 0x0060444D File Offset: 0x0060264D
		public bool Succeeded { get; set; }

		// Token: 0x0600F670 RID: 63088 RVA: 0x00604458 File Offset: 0x00602658
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "[S={0}][L={1}][A={2}][N={3}][R={4}][ARtr={5}][CRtr={6}]", new object[]
			{
				this.SiteId.ToString(),
				this.ListId.ToString(),
				this.AlertId.ToString(),
				this.SyncNotificationId ?? string.Empty,
				this.ReasonCode.ToString(),
				this.AuthFailureRetryCount,
				this.ConnectionFailureRetryCount
			});
		}

		// Token: 0x04009910 RID: 39184
		public WnsWebRequestTaskContext.OnTransientErrorDelegate TransientError;

		// Token: 0x04009911 RID: 39185
		public SPWebRequestSendResult FailedResult;

		// Token: 0x02001741 RID: 5953
		// (Invoke) Token: 0x0600F673 RID: 63091
		public delegate void OnTransientErrorDelegate(WnsWebRequestTaskContext wnr, bool isAuthError);
	}
}
