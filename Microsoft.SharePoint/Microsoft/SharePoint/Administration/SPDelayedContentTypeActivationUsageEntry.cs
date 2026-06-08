using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BBA RID: 3002
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	internal sealed class SPDelayedContentTypeActivationUsageEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x06007F06 RID: 32518 RVA: 0x0039D181 File Offset: 0x0039B381
		internal SPDelayedContentTypeActivationUsageEntry()
		{
		}

		// Token: 0x06007F07 RID: 32519 RVA: 0x0039D1B8 File Offset: 0x0039B3B8
		internal SPDelayedContentTypeActivationUsageEntry(SPKeyValuePairSerializationInfo info)
			: base(info)
		{
			info.TryGetValue<Guid>("SiteId", out this.siteId);
			info.TryGetValue<Guid>("WebId", out this.webId);
			info.TryGetValue<string>("WebTemplate", out this.webTemplate);
			info.TryGetValue<bool>("ClassType", out this.classType);
			info.TryGetValue<byte[]>("ContentTypeId", out this.contentTypeId);
			info.TryGetValue<bool>("Success", out this.success);
			info.TryGetValue<string>("ErrorMessage", out this.errorMessage);
		}

		// Token: 0x06007F08 RID: 32520 RVA: 0x0039D278 File Offset: 0x0039B478
		public SPDelayedContentTypeActivationUsageEntry(object[] data)
			: base(data)
		{
			int num = 0;
			this.siteId = (Guid)data[SPUsageEntry.CommonColumnCount + num++];
			this.webId = (Guid)data[SPUsageEntry.CommonColumnCount + num++];
			this.webTemplate = (string)data[SPUsageEntry.CommonColumnCount + num++];
			this.classType = (bool)data[SPUsageEntry.CommonColumnCount + num++];
			this.contentTypeId = (byte[])data[SPUsageEntry.CommonColumnCount + num++];
			this.success = (bool)data[SPUsageEntry.CommonColumnCount + num++];
			this.errorMessage = (string)data[SPUsageEntry.CommonColumnCount + num++];
		}

		// Token: 0x17002505 RID: 9477
		// (get) Token: 0x06007F09 RID: 32521 RVA: 0x0039D362 File Offset: 0x0039B562
		public override Type ParentType
		{
			get
			{
				return typeof(SPDelayedContentTypeActivationUsageProvider);
			}
		}

		// Token: 0x17002506 RID: 9478
		// (get) Token: 0x06007F0A RID: 32522 RVA: 0x0039D36E File Offset: 0x0039B56E
		// (set) Token: 0x06007F0B RID: 32523 RVA: 0x0039D376 File Offset: 0x0039B576
		public Guid SiteId
		{
			get
			{
				return this.siteId;
			}
			set
			{
				this.siteId = value;
			}
		}

		// Token: 0x17002507 RID: 9479
		// (get) Token: 0x06007F0C RID: 32524 RVA: 0x0039D37F File Offset: 0x0039B57F
		// (set) Token: 0x06007F0D RID: 32525 RVA: 0x0039D387 File Offset: 0x0039B587
		public Guid WebId
		{
			get
			{
				return this.webId;
			}
			set
			{
				this.siteId = value;
			}
		}

		// Token: 0x17002508 RID: 9480
		// (get) Token: 0x06007F0E RID: 32526 RVA: 0x0039D390 File Offset: 0x0039B590
		// (set) Token: 0x06007F0F RID: 32527 RVA: 0x0039D398 File Offset: 0x0039B598
		public string WebTemplate
		{
			get
			{
				return this.webTemplate;
			}
			set
			{
				if (value == null)
				{
					ULS.SendTraceTag(20518977U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The webTemplate is null.");
					throw new ArgumentNullException("value");
				}
				this.webTemplate = value;
			}
		}

		// Token: 0x17002509 RID: 9481
		// (get) Token: 0x06007F10 RID: 32528 RVA: 0x0039D3C5 File Offset: 0x0039B5C5
		// (set) Token: 0x06007F11 RID: 32529 RVA: 0x0039D3CD File Offset: 0x0039B5CD
		public bool ClassType
		{
			get
			{
				return this.classType;
			}
			set
			{
				this.classType = value;
			}
		}

		// Token: 0x1700250A RID: 9482
		// (get) Token: 0x06007F12 RID: 32530 RVA: 0x0039D3D6 File Offset: 0x0039B5D6
		// (set) Token: 0x06007F13 RID: 32531 RVA: 0x0039D3DE File Offset: 0x0039B5DE
		public byte[] ContentTypeId
		{
			get
			{
				return this.contentTypeId;
			}
			set
			{
				if (value == null)
				{
					ULS.SendTraceTag(20518978U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The ContentTypeId is null.");
					throw new ArgumentNullException("value");
				}
				this.contentTypeId = value;
			}
		}

		// Token: 0x1700250B RID: 9483
		// (get) Token: 0x06007F14 RID: 32532 RVA: 0x0039D40B File Offset: 0x0039B60B
		// (set) Token: 0x06007F15 RID: 32533 RVA: 0x0039D413 File Offset: 0x0039B613
		public bool Success
		{
			get
			{
				return this.success;
			}
			set
			{
				this.success = value;
			}
		}

		// Token: 0x1700250C RID: 9484
		// (get) Token: 0x06007F16 RID: 32534 RVA: 0x0039D41C File Offset: 0x0039B61C
		// (set) Token: 0x06007F17 RID: 32535 RVA: 0x0039D424 File Offset: 0x0039B624
		public string ErrorMessage
		{
			get
			{
				return this.errorMessage;
			}
			set
			{
				if (value == null)
				{
					ULS.SendTraceTag(20518979U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The errorMessage is null.");
					throw new ArgumentNullException("value");
				}
				this.errorMessage = value;
			}
		}

		// Token: 0x06007F18 RID: 32536 RVA: 0x0039D454 File Offset: 0x0039B654
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			info.AddValue("SiteId", this.siteId);
			info.AddValue("WebId", this.WebId);
			info.AddValue("WebTemplate", this.webTemplate);
			info.AddValue("ClassType", this.classType);
			info.AddValue("ContentTypeId", this.contentTypeId);
			info.AddValue("Success", this.success);
			info.AddValue("ErrorMessage", this.errorMessage);
		}

		// Token: 0x040047D7 RID: 18391
		private Guid siteId = Guid.Empty;

		// Token: 0x040047D8 RID: 18392
		private Guid webId = Guid.Empty;

		// Token: 0x040047D9 RID: 18393
		private string webTemplate = string.Empty;

		// Token: 0x040047DA RID: 18394
		private bool classType;

		// Token: 0x040047DB RID: 18395
		private byte[] contentTypeId;

		// Token: 0x040047DC RID: 18396
		private bool success;

		// Token: 0x040047DD RID: 18397
		private string errorMessage = string.Empty;
	}
}
