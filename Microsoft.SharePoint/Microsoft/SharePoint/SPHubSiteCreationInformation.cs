using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Newtonsoft.Json;

namespace Microsoft.SharePoint
{
	// Token: 0x020014B9 RID: 5305
	[ClientCallableType(Name = "HubSiteCreationInformation", ServerTypeId = "{3E543825-FBF3-483A-BE67-55A70DD9B992}", ValueObject = true, IsBeta = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPHubSiteCreationInformation
	{
		// Token: 0x170041B2 RID: 16818
		// (get) Token: 0x0600D6E2 RID: 55010 RVA: 0x0054E71D File Offset: 0x0054C91D
		// (set) Token: 0x0600D6E3 RID: 55011 RVA: 0x0054E725 File Offset: 0x0054C925
		[JsonProperty("Title")]
		[ClientCallable(IsBeta = true)]
		public string Title { get; set; }

		// Token: 0x170041B3 RID: 16819
		// (get) Token: 0x0600D6E4 RID: 55012 RVA: 0x0054E72E File Offset: 0x0054C92E
		// (set) Token: 0x0600D6E5 RID: 55013 RVA: 0x0054E736 File Offset: 0x0054C936
		[ClientCallableProperty(IsBeta = true)]
		[JsonProperty("SiteId")]
		public Guid SiteId { get; set; }

		// Token: 0x170041B4 RID: 16820
		// (get) Token: 0x0600D6E6 RID: 55014 RVA: 0x0054E73F File Offset: 0x0054C93F
		// (set) Token: 0x0600D6E7 RID: 55015 RVA: 0x0054E747 File Offset: 0x0054C947
		[JsonProperty("TenantInstanceId")]
		[ClientCallableProperty(IsBeta = true)]
		public Guid TenantInstanceId { get; set; }

		// Token: 0x170041B5 RID: 16821
		// (get) Token: 0x0600D6E8 RID: 55016 RVA: 0x0054E750 File Offset: 0x0054C950
		// (set) Token: 0x0600D6E9 RID: 55017 RVA: 0x0054E758 File Offset: 0x0054C958
		[JsonProperty("SiteUrl")]
		[ClientCallableProperty(IsBeta = true)]
		public string SiteUrl { get; set; }

		// Token: 0x170041B6 RID: 16822
		// (get) Token: 0x0600D6EA RID: 55018 RVA: 0x0054E761 File Offset: 0x0054C961
		// (set) Token: 0x0600D6EB RID: 55019 RVA: 0x0054E769 File Offset: 0x0054C969
		[JsonProperty("LogoUrl")]
		[ClientCallableProperty(IsBeta = true)]
		public string LogoUrl { get; set; }

		// Token: 0x170041B7 RID: 16823
		// (get) Token: 0x0600D6EC RID: 55020 RVA: 0x0054E772 File Offset: 0x0054C972
		// (set) Token: 0x0600D6ED RID: 55021 RVA: 0x0054E77A File Offset: 0x0054C97A
		[JsonProperty("Description")]
		[ClientCallableProperty(IsBeta = true)]
		public string Description { get; set; }

		// Token: 0x170041B8 RID: 16824
		// (get) Token: 0x0600D6EE RID: 55022 RVA: 0x0054E783 File Offset: 0x0054C983
		// (set) Token: 0x0600D6EF RID: 55023 RVA: 0x0054E78B File Offset: 0x0054C98B
		[ClientCallableProperty(IsBeta = true)]
		[JsonProperty("Targets")]
		public string Targets { get; set; }

		// Token: 0x170041B9 RID: 16825
		// (get) Token: 0x0600D6F0 RID: 55024 RVA: 0x0054E794 File Offset: 0x0054C994
		// (set) Token: 0x0600D6F1 RID: 55025 RVA: 0x0054E79C File Offset: 0x0054C99C
		[ClientCallableProperty(IsBeta = true)]
		public Guid SiteDesignId { get; set; }
	}
}
