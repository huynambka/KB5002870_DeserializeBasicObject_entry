using System;
using System.Globalization;
using System.Net;
using System.Threading.Tasks;
using AzureJobs.Logging;
using AzureJobs.Messaging;
using Microsoft.Azure.Storage;
using Microsoft.Azure.Storage.Blob;
using Microsoft.Azure.Storage.Queue;

namespace AzureJobs;

public class AzureQueueProvisionHelper : IQueueProvisionHelper
{
	private IAzureJobsLog _azureJobsLog;

	private CloudStorageAccount _cloudStorageAccount;

	public AzureQueueProvisionHelper(IAzureJobsLog azureJobsLog, CloudStorageAccount cloudStorageAccount)
	{
		if (azureJobsLog == null)
		{
			throw new ArgumentNullException("azureJobsLog");
		}
		if (cloudStorageAccount == null)
		{
			throw new ArgumentNullException("cloudStorageAccount");
		}
		_azureJobsLog = azureJobsLog;
		_cloudStorageAccount = cloudStorageAccount;
	}

	public async Task<IMessageProvider> CreateMessageProviderAsync(string resourceName)
	{
		CloudQueue queue = null;
		CloudBlobContainer container = null;
		try
		{
			CloudQueueClient primaryQueueClient = QueueAccountExtensions.CreateCloudQueueClient(_cloudStorageAccount);
			CloudQueue primaryProvisioningQueue = primaryQueueClient.GetQueueReference(resourceName);
			try
			{
				await primaryProvisioningQueue.CreateAsync();
				_azureJobsLog.LogInformational(string.Format(CultureInfo.InvariantCulture, "[Provisioning Fully Privileged Queue] [ProviderName={0}] [AlreadyExists={1}]", new object[2] { resourceName, false }));
			}
			catch (StorageException ex)
			{
				StorageException e = ex;
				if (!IsStorageConflictException((Exception)(object)e))
				{
					throw;
				}
				_azureJobsLog.LogInformational(string.Format(CultureInfo.InvariantCulture, "[Provisioning Fully Privileged Queue] [ProviderName={0}] [AlreadyExists={1}]", new object[2] { resourceName, true }));
			}
			queue = primaryProvisioningQueue;
		}
		catch (Exception exception)
		{
			_azureJobsLog.LogCritical(string.Format(CultureInfo.InvariantCulture, "[GAPI Fully Privileged Queue Provisioning Failed] [QueueEndpoint={0}] [ResourceName={1}]", new object[2] { _cloudStorageAccount.QueueEndpoint, resourceName }));
			_azureJobsLog.LogException(exception);
		}
		try
		{
			CloudBlobClient primaryBlobClient = BlobAccountExtensions.CreateCloudBlobClient(_cloudStorageAccount);
			CloudBlobContainer primaryProvisioningContainer = primaryBlobClient.GetContainerReference(resourceName);
			try
			{
				await primaryProvisioningContainer.CreateAsync();
				_azureJobsLog.LogInformational(string.Format(CultureInfo.InvariantCulture, "[Provisioning Fully Privileged Container] [ProviderName={0}] [AlreadyExists={1}]", new object[2] { resourceName, false }));
			}
			catch (StorageException ex2)
			{
				StorageException e2 = ex2;
				if (!IsStorageConflictException((Exception)(object)e2))
				{
					throw;
				}
				_azureJobsLog.LogInformational(string.Format(CultureInfo.InvariantCulture, "[Provisioning Fully Privileged Container] [ProviderName={0}] [AlreadyExists={1}]", new object[2] { resourceName, true }));
			}
			container = primaryProvisioningContainer;
		}
		catch (Exception exception2)
		{
			_azureJobsLog.LogCritical(string.Format(CultureInfo.InvariantCulture, "[GAPI Fully Privileged Container Provisioning Failed] [BlobEndpoint={0}] [ResourceName={1}]", new object[2] { _cloudStorageAccount.BlobEndpoint, resourceName }));
			_azureJobsLog.LogException(exception2);
		}
		if (queue != null && container != null)
		{
			_azureJobsLog.LogInformational(string.Format(CultureInfo.InvariantCulture, "[GAPI Provisioning Success] [QueueUri={0}] [BlobUri={1}]", new object[2]
			{
				queue.Uri.AbsolutePath,
				container.Uri.AbsolutePath
			}));
			return new AzureMessageProvider(queue, container, new MessageProviderSettings
			{
				UseCompressionForSending = false
			});
		}
		return null;
	}

	public async Task<Uri> ProvisionQueueAndGenerateSasAsync(string resourceName, SharedAccessQueuePolicy policy)
	{
		Uri primaryQueueUri = null;
		try
		{
			CloudQueueClient primaryQueueClient = QueueAccountExtensions.CreateCloudQueueClient(_cloudStorageAccount);
			CloudQueue primaryProvisioningQueue = primaryQueueClient.GetQueueReference(resourceName);
			try
			{
				await primaryProvisioningQueue.CreateAsync();
				_azureJobsLog.LogInformational(string.Format(CultureInfo.InvariantCulture, "[Provisioning Queue] [ProviderName={0}] [AlreadyExists={1}]", new object[2] { resourceName, false }));
			}
			catch (StorageException ex)
			{
				StorageException e = ex;
				if (IsStorageConflictException((Exception)(object)e))
				{
					_azureJobsLog.LogInformational(string.Format(CultureInfo.InvariantCulture, "[Provisioning Queue] [ProviderName={0}] [AlreadyExists={1}]", new object[2] { resourceName, true }));
				}
			}
			UriBuilder builder = new UriBuilder(primaryProvisioningQueue.Uri)
			{
				Query = primaryProvisioningQueue.GetSharedAccessSignature(policy).TrimStart('?')
			};
			primaryQueueUri = builder.Uri;
		}
		catch (Exception exception)
		{
			_azureJobsLog.LogInformational(string.Format(CultureInfo.InvariantCulture, "[GAPI Queue Provisioning Failed] [QueueEndpoint={0}] [ResourceName={1}]", new object[2] { _cloudStorageAccount.QueueEndpoint, resourceName }));
			_azureJobsLog.LogException(exception);
		}
		return primaryQueueUri;
	}

	public async Task<Uri> ProvisionContainerAndGenerateSasAsync(string resourceName, SharedAccessBlobPolicy policy)
	{
		Uri primaryContainerUri = null;
		try
		{
			CloudBlobClient primaryBlobClient = BlobAccountExtensions.CreateCloudBlobClient(_cloudStorageAccount);
			CloudBlobContainer primaryProvisioningContainer = primaryBlobClient.GetContainerReference(resourceName);
			try
			{
				await primaryProvisioningContainer.CreateAsync().ConfigureAwait(continueOnCapturedContext: false);
				_azureJobsLog.LogInformational(string.Format(CultureInfo.InvariantCulture, "[Provisioning Container] [ProviderName={0}] [AlreadyExists={1}]", new object[2] { resourceName, true }));
			}
			catch (StorageException ex)
			{
				StorageException e = ex;
				if (IsStorageConflictException((Exception)(object)e))
				{
					_azureJobsLog.LogInformational(string.Format(CultureInfo.InvariantCulture, "[Provisioning Container] [ProviderName={0}] [AlreadyExists={1}]", new object[2] { resourceName, true }));
				}
			}
			UriBuilder builder = new UriBuilder(primaryProvisioningContainer.Uri)
			{
				Query = primaryProvisioningContainer.GetSharedAccessSignature(policy).TrimStart('?')
			};
			primaryContainerUri = builder.Uri;
		}
		catch (Exception exception)
		{
			_azureJobsLog.LogCritical(string.Format(CultureInfo.InvariantCulture, "[GAPI Container Provisioning Failed] [BlobEndpoint={0}] [ResourceName={1}]", new object[2] { _cloudStorageAccount.BlobEndpoint, resourceName }));
			_azureJobsLog.LogException(exception);
		}
		return primaryContainerUri;
	}

	public static bool IsStorageConflictException(Exception e)
	{
		StorageException ex = (StorageException)(object)((e is StorageException) ? e : null);
		if (ex != null && ((Exception)(object)ex).InnerException is WebException { Response: HttpWebResponse { StatusCode: HttpStatusCode.Conflict } })
		{
			return true;
		}
		return false;
	}
}
