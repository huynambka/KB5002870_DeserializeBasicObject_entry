using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.RemoteApp
{
	// Token: 0x0200138C RID: 5004
	[DebuggerStepThrough]
	[DataContract(Name = "RemoteAppEventProperties", Namespace = "http://schemas.microsoft.com/sharepoint/remoteapp/")]
	[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public class SPRemoteAppEventProperties
	{
		// Token: 0x0600C8C1 RID: 51393 RVA: 0x005064E5 File Offset: 0x005046E5
		internal SPRemoteAppEventProperties(Uri hostWebFullUrl, Uri appWebFullUrl, Version appVersion, Version appPreviousVersion, Guid appProductId, string appAssetId, string appContentMarket)
		{
			this.HostWebFullUrl = hostWebFullUrl;
			this.AppWebFullUrl = appWebFullUrl;
			this.Version = appVersion;
			this.PreviousVersion = appPreviousVersion;
			this.ProductId = appProductId;
			this.AssetId = appAssetId;
			this.ContentMarket = appContentMarket;
		}

		// Token: 0x17003CC6 RID: 15558
		// (get) Token: 0x0600C8C2 RID: 51394 RVA: 0x00506522 File Offset: 0x00504722
		// (set) Token: 0x0600C8C3 RID: 51395 RVA: 0x0050652A File Offset: 0x0050472A
		[DataMember]
		public Uri HostWebFullUrl { get; private set; }

		// Token: 0x17003CC7 RID: 15559
		// (get) Token: 0x0600C8C4 RID: 51396 RVA: 0x00506533 File Offset: 0x00504733
		// (set) Token: 0x0600C8C5 RID: 51397 RVA: 0x0050653B File Offset: 0x0050473B
		[DataMember]
		public Uri AppWebFullUrl { get; private set; }

		// Token: 0x17003CC8 RID: 15560
		// (get) Token: 0x0600C8C6 RID: 51398 RVA: 0x00506544 File Offset: 0x00504744
		// (set) Token: 0x0600C8C7 RID: 51399 RVA: 0x0050654C File Offset: 0x0050474C
		[DataMember]
		public Version Version { get; private set; }

		// Token: 0x17003CC9 RID: 15561
		// (get) Token: 0x0600C8C8 RID: 51400 RVA: 0x00506555 File Offset: 0x00504755
		// (set) Token: 0x0600C8C9 RID: 51401 RVA: 0x0050655D File Offset: 0x0050475D
		[DataMember]
		public Version PreviousVersion { get; private set; }

		// Token: 0x17003CCA RID: 15562
		// (get) Token: 0x0600C8CA RID: 51402 RVA: 0x00506566 File Offset: 0x00504766
		// (set) Token: 0x0600C8CB RID: 51403 RVA: 0x0050656E File Offset: 0x0050476E
		[DataMember]
		public Guid ProductId { get; private set; }

		// Token: 0x17003CCB RID: 15563
		// (get) Token: 0x0600C8CC RID: 51404 RVA: 0x00506577 File Offset: 0x00504777
		// (set) Token: 0x0600C8CD RID: 51405 RVA: 0x0050657F File Offset: 0x0050477F
		[DataMember]
		public string AssetId { get; private set; }

		// Token: 0x17003CCC RID: 15564
		// (get) Token: 0x0600C8CE RID: 51406 RVA: 0x00506588 File Offset: 0x00504788
		// (set) Token: 0x0600C8CF RID: 51407 RVA: 0x00506590 File Offset: 0x00504790
		[DataMember]
		public string ContentMarket { get; private set; }
	}
}
