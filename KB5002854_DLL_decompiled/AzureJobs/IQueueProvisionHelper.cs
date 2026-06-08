using System;
using System.Threading.Tasks;
using AzureJobs.Messaging;
using Microsoft.Azure.Storage.Blob;
using Microsoft.Azure.Storage.Queue;

namespace AzureJobs;

public interface IQueueProvisionHelper
{
	Task<IMessageProvider> CreateMessageProviderAsync(string resourceName);

	Task<Uri> ProvisionQueueAndGenerateSasAsync(string resourceName, SharedAccessQueuePolicy policy);

	Task<Uri> ProvisionContainerAndGenerateSasAsync(string resourceName, SharedAccessBlobPolicy policy);
}
