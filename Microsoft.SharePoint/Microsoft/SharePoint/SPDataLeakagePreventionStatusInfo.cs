using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001339 RID: 4921
	[ClientCallableType(ServerTypeId = "{3D7F9E23-8100-41F1-96A8-D272093463F8}")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPDataLeakagePreventionStatusInfo
	{
		// Token: 0x17003B5E RID: 15198
		// (get) Token: 0x0600C500 RID: 50432 RVA: 0x004F7B17 File Offset: 0x004F5D17
		// (set) Token: 0x0600C501 RID: 50433 RVA: 0x004F7B1F File Offset: 0x004F5D1F
		[ClientCallableProperty(SetProperty = false)]
		public bool ExternalSharingTipsEnabled { get; internal set; }

		// Token: 0x17003B5F RID: 15199
		// (get) Token: 0x0600C502 RID: 50434 RVA: 0x004F7B28 File Offset: 0x004F5D28
		// (set) Token: 0x0600C503 RID: 50435 RVA: 0x004F7B30 File Offset: 0x004F5D30
		[ClientCallableProperty(SetProperty = false)]
		public string ExternalSharingTipsLearnMoreUrl { get; internal set; }

		// Token: 0x17003B60 RID: 15200
		// (get) Token: 0x0600C504 RID: 50436 RVA: 0x004F7B39 File Offset: 0x004F5D39
		// (set) Token: 0x0600C505 RID: 50437 RVA: 0x004F7B41 File Offset: 0x004F5D41
		[ClientCallableProperty(SetProperty = false)]
		public bool ContainsConfidentialInfo { get; internal set; }

		// Token: 0x17003B61 RID: 15201
		// (get) Token: 0x0600C506 RID: 50438 RVA: 0x004F7B4A File Offset: 0x004F5D4A
		// (set) Token: 0x0600C507 RID: 50439 RVA: 0x004F7B52 File Offset: 0x004F5D52
		[ClientCallableProperty(SetProperty = false)]
		public string ContainsConfidentialInfoLearnMoreUrl { get; internal set; }
	}
}
