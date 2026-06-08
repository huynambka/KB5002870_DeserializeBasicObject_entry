using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.MicroService
{
	// Token: 0x02001D14 RID: 7444
	[DataContract]
	[ClientCallableType(ServerTypeId = "{F2E085ED-37B2-475C-A839-1E0535161589}", ValueObject = true)]
	internal class MicroServiceWorkItemProperties
	{
		// Token: 0x17005965 RID: 22885
		// (get) Token: 0x06012689 RID: 75401 RVA: 0x007111F6 File Offset: 0x0070F3F6
		// (set) Token: 0x0601268A RID: 75402 RVA: 0x007111FE File Offset: 0x0070F3FE
		[ClientCallable]
		[DataMember(Name = "microserviceName")]
		internal string MicroServiceName { get; set; }

		// Token: 0x17005966 RID: 22886
		// (get) Token: 0x0601268B RID: 75403 RVA: 0x00711207 File Offset: 0x0070F407
		// (set) Token: 0x0601268C RID: 75404 RVA: 0x0071120F File Offset: 0x0070F40F
		[ClientCallable]
		[DataMember(Name = "requestType")]
		internal MicroServiceUtilities.RequestType RequestType { get; set; }

		// Token: 0x17005967 RID: 22887
		// (get) Token: 0x0601268D RID: 75405 RVA: 0x00711218 File Offset: 0x0070F418
		// (set) Token: 0x0601268E RID: 75406 RVA: 0x00711220 File Offset: 0x0070F420
		[DataMember(Name = "apiPath")]
		[ClientCallable]
		internal string ApiPath { get; set; }

		// Token: 0x17005968 RID: 22888
		// (get) Token: 0x0601268F RID: 75407 RVA: 0x00711229 File Offset: 0x0070F429
		// (set) Token: 0x06012690 RID: 75408 RVA: 0x00711231 File Offset: 0x0070F431
		[ClientCallable]
		[DataMember(Name = "httpHeaders")]
		internal Dictionary<string, string> HttpHeaders { get; set; }

		// Token: 0x17005969 RID: 22889
		// (get) Token: 0x06012691 RID: 75409 RVA: 0x0071123A File Offset: 0x0070F43A
		// (set) Token: 0x06012692 RID: 75410 RVA: 0x00711242 File Offset: 0x0070F442
		[ClientCallable]
		[DataMember(Name = "customProperties")]
		internal Dictionary<string, object> CustomProperties { get; set; }

		// Token: 0x1700596A RID: 22890
		// (get) Token: 0x06012693 RID: 75411 RVA: 0x0071124B File Offset: 0x0070F44B
		// (set) Token: 0x06012694 RID: 75412 RVA: 0x00711253 File Offset: 0x0070F453
		[DataMember(Name = "siteUrl")]
		internal string SiteUrl { get; set; }

		// Token: 0x1700596B RID: 22891
		// (get) Token: 0x06012695 RID: 75413 RVA: 0x0071125C File Offset: 0x0070F45C
		// (set) Token: 0x06012696 RID: 75414 RVA: 0x00711264 File Offset: 0x0070F464
		[DataMember(Name = "siteSubscriptionId")]
		internal Guid SiteSubscriptionId { get; set; }

		// Token: 0x1700596C RID: 22892
		// (get) Token: 0x06012697 RID: 75415 RVA: 0x0071126D File Offset: 0x0070F46D
		// (set) Token: 0x06012698 RID: 75416 RVA: 0x00711275 File Offset: 0x0070F475
		[DataMember(Name = "executionCount")]
		internal int ExecutionCount { get; set; }

		// Token: 0x06012699 RID: 75417 RVA: 0x0071127E File Offset: 0x0070F47E
		public MicroServiceWorkItemProperties()
		{
		}

		// Token: 0x0601269A RID: 75418 RVA: 0x00711288 File Offset: 0x0070F488
		[ClientCallable]
		public MicroServiceWorkItemProperties(string microServiceName, MicroServiceUtilities.RequestType requestType, string apiPath, Dictionary<string, string> httpHeaders, Dictionary<string, object> customProperties = null)
		{
			if (string.IsNullOrEmpty(microServiceName))
			{
				throw new ArgumentNullException("microserviceName");
			}
			if (string.IsNullOrEmpty(apiPath))
			{
				throw new ArgumentNullException("apiPath");
			}
			if (httpHeaders == null)
			{
				httpHeaders = new Dictionary<string, string>();
			}
			this.MicroServiceName = microServiceName;
			this.RequestType = requestType;
			this.ApiPath = apiPath;
			this.HttpHeaders = httpHeaders;
			this.CustomProperties = customProperties;
			this.ExecutionCount = 0;
		}
	}
}
