using System;

namespace Microsoft.SharePoint
{
	// Token: 0x0200166B RID: 5739
	internal class SPLocationParametersAzure : SPLocationParameters
	{
		// Token: 0x0600E8F6 RID: 59638 RVA: 0x005B2093 File Offset: 0x005B0293
		internal SPLocationParametersAzure()
		{
		}

		// Token: 0x0600E8F7 RID: 59639 RVA: 0x005B209B File Offset: 0x005B029B
		internal SPLocationParametersAzure(Uri azureContainerContentUri, Uri azureContainerMetadataUri, Uri azureQueueReportUri)
		{
			this.AzureContainerContentUri = azureContainerContentUri;
			this.AzureContainerMetadataUri = azureContainerMetadataUri;
			this.AzureQueueReportUri = azureQueueReportUri;
		}

		// Token: 0x0600E8F8 RID: 59640 RVA: 0x005B20B8 File Offset: 0x005B02B8
		internal SPLocationParametersAzure(string azureContainerContentUri, string azureContainerMetadataUri, string azureQueueReportUri)
		{
			this.AzureContainerContentUri = new Uri(azureContainerContentUri);
			this.AzureContainerMetadataUri = new Uri(azureContainerMetadataUri);
			if (!string.IsNullOrEmpty(azureQueueReportUri))
			{
				this.AzureQueueReportUri = new Uri(azureQueueReportUri);
			}
		}

		// Token: 0x1700472C RID: 18220
		// (get) Token: 0x0600E8F9 RID: 59641 RVA: 0x005B20EC File Offset: 0x005B02EC
		// (set) Token: 0x0600E8FA RID: 59642 RVA: 0x005B20F4 File Offset: 0x005B02F4
		internal Uri AzureContainerContentUri { get; set; }

		// Token: 0x1700472D RID: 18221
		// (get) Token: 0x0600E8FB RID: 59643 RVA: 0x005B20FD File Offset: 0x005B02FD
		// (set) Token: 0x0600E8FC RID: 59644 RVA: 0x005B2105 File Offset: 0x005B0305
		internal Uri AzureContainerMetadataUri { get; set; }

		// Token: 0x1700472E RID: 18222
		// (get) Token: 0x0600E8FD RID: 59645 RVA: 0x005B210E File Offset: 0x005B030E
		// (set) Token: 0x0600E8FE RID: 59646 RVA: 0x005B2116 File Offset: 0x005B0316
		internal Uri AzureQueueReportUri { get; set; }
	}
}
