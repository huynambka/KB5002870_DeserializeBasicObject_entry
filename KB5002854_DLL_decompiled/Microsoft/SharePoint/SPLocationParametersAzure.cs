using System;

namespace Microsoft.SharePoint;

internal class SPLocationParametersAzure : SPLocationParameters
{
	internal Uri AzureContainerContentUri { get; set; }

	internal Uri AzureContainerMetadataUri { get; set; }

	internal Uri AzureQueueReportUri { get; set; }

	internal SPLocationParametersAzure()
	{
	}

	internal SPLocationParametersAzure(Uri azureContainerContentUri, Uri azureContainerMetadataUri, Uri azureQueueReportUri)
	{
		AzureContainerContentUri = azureContainerContentUri;
		AzureContainerMetadataUri = azureContainerMetadataUri;
		AzureQueueReportUri = azureQueueReportUri;
	}

	internal SPLocationParametersAzure(string azureContainerContentUri, string azureContainerMetadataUri, string azureQueueReportUri)
	{
		AzureContainerContentUri = new Uri(azureContainerContentUri);
		AzureContainerMetadataUri = new Uri(azureContainerMetadataUri);
		if (!string.IsNullOrEmpty(azureQueueReportUri))
		{
			AzureQueueReportUri = new Uri(azureQueueReportUri);
		}
	}
}
