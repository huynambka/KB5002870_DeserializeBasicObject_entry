using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Lifecycle
{
	// Token: 0x020006F3 RID: 1779
	internal class TenantAppRecord
	{
		// Token: 0x04002C04 RID: 11268
		public Guid Id;

		// Token: 0x04002C05 RID: 11269
		public DateTime? CreationTime;

		// Token: 0x04002C06 RID: 11270
		public bool? InError;

		// Token: 0x04002C07 RID: 11271
		public string LaunchUrl;

		// Token: 0x04002C08 RID: 11272
		public string RemoteAppUrl;

		// Token: 0x04002C09 RID: 11273
		public string OAuthId;

		// Token: 0x04002C0A RID: 11274
		public SPAppInstanceStatus Status;

		// Token: 0x04002C0B RID: 11275
		public string Title;

		// Token: 0x04002C0C RID: 11276
		public List<TenantAppCustomAction> CustomActions;

		// Token: 0x04002C0D RID: 11277
		public string TenantAppData;

		// Token: 0x04002C0E RID: 11278
		public DateTime? TenantAppDataUpdateTime;

		// Token: 0x04002C0F RID: 11279
		public Guid ProductId;

		// Token: 0x04002C10 RID: 11280
		public uint MajorVersion;

		// Token: 0x04002C11 RID: 11281
		public uint MinorVersion;

		// Token: 0x04002C12 RID: 11282
		public uint BuildVersion;

		// Token: 0x04002C13 RID: 11283
		public uint RevisionVersion;

		// Token: 0x04002C14 RID: 11284
		public string AssetId;

		// Token: 0x04002C15 RID: 11285
		public string ContentMarket;

		// Token: 0x04002C16 RID: 11286
		public uint Source;

		// Token: 0x04002C17 RID: 11287
		public uint Hash;

		// Token: 0x04002C18 RID: 11288
		public string AbsoluteIconUrl;

		// Token: 0x04002C19 RID: 11289
		public string IconFallbackUrlAbsolute;

		// Token: 0x04002C1A RID: 11290
		public string AppWebFullUrl;

		// Token: 0x04002C1B RID: 11291
		public byte[] PackageFingerprint;
	}
}
