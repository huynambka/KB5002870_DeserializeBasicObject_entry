using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Lifecycle;

namespace Microsoft.SharePoint
{
	// Token: 0x02001757 RID: 5975
	[ClientCallableType(ServerTypeId = "52E6BC7D-825F-45B5-9F39-7A11723319DF", Name = "TenantAppInformation", ValueObject = true)]
	public sealed class SPTenantAppInformation
	{
		// Token: 0x0600F7A0 RID: 63392 RVA: 0x0060A2E8 File Offset: 0x006084E8
		internal SPTenantAppInformation(TenantAppRecord app)
		{
			this.Id = app.Id;
			this.CreationTime = ((app.CreationTime == null) ? DateTime.MinValue : app.CreationTime.Value);
			this.LaunchUrl = app.LaunchUrl;
			this.RemoteAppUrl = app.RemoteAppUrl;
			this.AppPrincipalId = app.OAuthId;
			this.Status = app.Status;
			this.Title = app.Title;
			this.ProductId = app.ProductId;
			this.IconAbsoluteUrl = app.AbsoluteIconUrl;
			this.AppWebFullUrl = app.AppWebFullUrl;
			this.IconFallbackAbsoluteUrl = app.IconFallbackUrlAbsolute;
			this.PackageFingerprint = app.PackageFingerprint;
		}

		// Token: 0x17004C84 RID: 19588
		// (get) Token: 0x0600F7A1 RID: 63393 RVA: 0x0060A3A4 File Offset: 0x006085A4
		// (set) Token: 0x0600F7A2 RID: 63394 RVA: 0x0060A3AC File Offset: 0x006085AC
		[ClientCallableProperty(SetProperty = false)]
		public Guid Id { get; private set; }

		// Token: 0x17004C85 RID: 19589
		// (get) Token: 0x0600F7A3 RID: 63395 RVA: 0x0060A3B5 File Offset: 0x006085B5
		// (set) Token: 0x0600F7A4 RID: 63396 RVA: 0x0060A3BD File Offset: 0x006085BD
		[ClientCallableProperty(SetProperty = false)]
		public DateTime CreationTime { get; private set; }

		// Token: 0x17004C86 RID: 19590
		// (get) Token: 0x0600F7A5 RID: 63397 RVA: 0x0060A3C6 File Offset: 0x006085C6
		// (set) Token: 0x0600F7A6 RID: 63398 RVA: 0x0060A3CE File Offset: 0x006085CE
		[ClientCallableProperty(SetProperty = false)]
		public string LaunchUrl { get; private set; }

		// Token: 0x17004C87 RID: 19591
		// (get) Token: 0x0600F7A7 RID: 63399 RVA: 0x0060A3D7 File Offset: 0x006085D7
		// (set) Token: 0x0600F7A8 RID: 63400 RVA: 0x0060A3DF File Offset: 0x006085DF
		[ClientCallableProperty(SetProperty = false)]
		public string RemoteAppUrl { get; private set; }

		// Token: 0x17004C88 RID: 19592
		// (get) Token: 0x0600F7A9 RID: 63401 RVA: 0x0060A3E8 File Offset: 0x006085E8
		// (set) Token: 0x0600F7AA RID: 63402 RVA: 0x0060A3F0 File Offset: 0x006085F0
		[ClientCallableProperty(SetProperty = false)]
		public string AppPrincipalId { get; private set; }

		// Token: 0x17004C89 RID: 19593
		// (get) Token: 0x0600F7AB RID: 63403 RVA: 0x0060A3F9 File Offset: 0x006085F9
		// (set) Token: 0x0600F7AC RID: 63404 RVA: 0x0060A401 File Offset: 0x00608601
		[ClientCallableProperty(SetProperty = false)]
		public SPAppInstanceStatus Status { get; private set; }

		// Token: 0x17004C8A RID: 19594
		// (get) Token: 0x0600F7AD RID: 63405 RVA: 0x0060A40A File Offset: 0x0060860A
		// (set) Token: 0x0600F7AE RID: 63406 RVA: 0x0060A412 File Offset: 0x00608612
		[ClientCallableProperty(SetProperty = false)]
		public string Title { get; private set; }

		// Token: 0x17004C8B RID: 19595
		// (get) Token: 0x0600F7AF RID: 63407 RVA: 0x0060A41B File Offset: 0x0060861B
		// (set) Token: 0x0600F7B0 RID: 63408 RVA: 0x0060A423 File Offset: 0x00608623
		[ClientCallableProperty(SetProperty = false)]
		public Guid ProductId { get; private set; }

		// Token: 0x17004C8C RID: 19596
		// (get) Token: 0x0600F7B1 RID: 63409 RVA: 0x0060A42C File Offset: 0x0060862C
		// (set) Token: 0x0600F7B2 RID: 63410 RVA: 0x0060A434 File Offset: 0x00608634
		[ClientCallableProperty(SetProperty = false)]
		public string IconAbsoluteUrl { get; private set; }

		// Token: 0x17004C8D RID: 19597
		// (get) Token: 0x0600F7B3 RID: 63411 RVA: 0x0060A43D File Offset: 0x0060863D
		// (set) Token: 0x0600F7B4 RID: 63412 RVA: 0x0060A445 File Offset: 0x00608645
		[ClientCallableProperty(SetProperty = false)]
		public string IconFallbackAbsoluteUrl { get; private set; }

		// Token: 0x17004C8E RID: 19598
		// (get) Token: 0x0600F7B5 RID: 63413 RVA: 0x0060A44E File Offset: 0x0060864E
		// (set) Token: 0x0600F7B6 RID: 63414 RVA: 0x0060A456 File Offset: 0x00608656
		[ClientCallableProperty(SetProperty = false)]
		public string AppWebFullUrl { get; private set; }

		// Token: 0x17004C8F RID: 19599
		// (get) Token: 0x0600F7B7 RID: 63415 RVA: 0x0060A45F File Offset: 0x0060865F
		// (set) Token: 0x0600F7B8 RID: 63416 RVA: 0x0060A467 File Offset: 0x00608667
		[ClientCallableProperty(SetProperty = false)]
		public byte[] PackageFingerprint { get; private set; }
	}
}
