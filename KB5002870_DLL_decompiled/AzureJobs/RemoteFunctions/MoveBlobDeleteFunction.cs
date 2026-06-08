using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using AbsBlobStore;
using AzureJobs.Messaging;
using AzureJobs.Results;
using AzureJobs.Utilities;
using Microsoft.Azure.Storage;
using Microsoft.Azure.Storage.Blob;
using Microsoft.Azure.Storage.RetryPolicies;

namespace AzureJobs.RemoteFunctions;

[DataContract]
public class MoveBlobDeleteFunction : RemoteBlobDeleteFunction
{
	private const string _tenantMoveDeleteVersion = "1.0.0";

	[DataMember(Name = "SourceAbsLocatorId")]
	public string SourceAbsLocatorId { get; private set; }

	[DataMember(Name = "TargetAbsLocatorId")]
	public string TargetAbsLocatorId { get; private set; }

	public CloudBlobContainer SourcePrimaryDeleteContainer { get; private set; }

	public CloudBlobContainer SourceDrDeleteContainer { get; private set; }

	public CloudBlobContainer SourcePrimaryReadContainer { get; private set; }

	public CloudBlobContainer SourceDrReadContainer { get; private set; }

	public CloudBlobContainer SourcePrimaryWriteContainer { get; private set; }

	public CloudBlobContainer TargetPrimaryReadContainer { get; private set; }

	public CloudBlobContainer TargetDrReadContainer { get; private set; }

	protected override RemoteFunctionResult DefaultResult => new BlobDeleteResult(base.SiteId, base.AbsId, TargetAbsLocatorId, base.Partition, DeleteJobType.MoveBlobDelete);

	public MoveBlobDeleteFunction(Guid siteId, Guid absId, string sourceAbsLocatorId, string targetAbsLocatorId, byte partition)
		: base(siteId, absId, partition)
	{
		SourceAbsLocatorId = sourceAbsLocatorId;
		TargetAbsLocatorId = targetAbsLocatorId;
		Version = "1.0.0";
	}

	public void SetContainers(CloudBlobContainer sourcePrimaryDeleteContainer, CloudBlobContainer sourceDrDeleteContainer, CloudBlobContainer sourcePrimaryReadContainer, CloudBlobContainer sourceDrReadContainer, CloudBlobContainer sourcePrimaryWriteContainer, CloudBlobContainer targetPrimaryReadContainer, CloudBlobContainer targetDrReadContainer)
	{
		SourcePrimaryDeleteContainer = sourcePrimaryDeleteContainer;
		SourceDrDeleteContainer = sourceDrDeleteContainer;
		SourcePrimaryReadContainer = sourcePrimaryReadContainer;
		SourceDrReadContainer = sourceDrReadContainer;
		SourcePrimaryWriteContainer = sourcePrimaryWriteContainer;
		TargetPrimaryReadContainer = targetPrimaryReadContainer;
		TargetDrReadContainer = targetDrReadContainer;
	}

	public override async Task<RemoteFunctionResult> ExecuteAsync(AzureJobsRequestInfo azureJobsRequestInfo)
	{
		if (azureJobsRequestInfo == null)
		{
			azureJobsRequestInfo = new AzureJobsRequestInfo(CancellationToken.None, Guid.NewGuid());
		}
		if (SourcePrimaryDeleteContainer == null || SourceDrDeleteContainer == null || SourcePrimaryReadContainer == null || SourceDrReadContainer == null || SourcePrimaryWriteContainer == null || TargetPrimaryReadContainer == null || TargetDrReadContainer == null)
		{
			RemoteFunctionResult defaultResult = DefaultResult;
			defaultResult.Status = ExecutionStatus.Success;
			defaultResult.RequestGuid = azureJobsRequestInfo.RequestId;
			return defaultResult;
		}
		if (new AbsLocator(SourceAbsLocatorId).IsInSamePool(new AbsLocator(TargetAbsLocatorId)))
		{
			Dictionary<string, string> alertProperties = new Dictionary<string, string>();
			AppendBlobProperties(alertProperties);
			HostServices.Singleton.RaiseEscalation("AbsMoveBlobDeleteSamePool", "Source Blob Pool Same as Target", "The source of a blob move delete is in the same pool as the target delete", alertProperties, throwException: false);
			RemoteFunctionResult defaultResult2 = DefaultResult;
			defaultResult2.Status = ExecutionStatus.Failure;
			defaultResult2.RequestGuid = azureJobsRequestInfo.RequestId;
			defaultResult2.Exception = new AbsBlobDeleteException("Cannot delete when source and target blobs are in the same pool", BlobDeleteError.SamePool);
			return defaultResult2;
		}
		StringBuilder log = new StringBuilder();
		log.AppendLine(string.Format(CultureInfo.InvariantCulture, "[SiteId={0}][SourceAbsId={1}][TargetAbsLocatorId={2}][AbsLocatorId={3}][Partition={4}][IncludeContentPartition={5}][RequestId={6}]", base.SiteId, AbsBlobStore.Utils.GetShortIdForLog(base.AbsId.ToString()), SourceAbsLocatorId, TargetAbsLocatorId, base.Partition, base.IncludeContentPartition, azureJobsRequestInfo.RequestId));
		string blobName = AzureJobs.Utilities.Utils.GenerateBlobName(base.SiteId, base.AbsId);
		BlobDeleteResult result = new BlobDeleteResult(base.SiteId, base.AbsId, TargetAbsLocatorId, base.Partition, DeleteJobType.MoveBlobDelete)
		{
			RequestGuid = azureJobsRequestInfo.RequestId,
			Status = ExecutionStatus.Failure
		};
		if (new AbsLocator(SourceAbsLocatorId).IsInSamePool(new AbsLocator(TargetAbsLocatorId)))
		{
			result.Status = ExecutionStatus.Failure;
			return result;
		}
		CloudBlockBlob sourcePrimaryBlob = SourcePrimaryReadContainer.GetBlockBlobReference(blobName);
		CloudBlockBlob sourceDrBlob = SourceDrReadContainer.GetBlockBlobReference(blobName);
		CloudBlockBlob targetPrimaryBlob = TargetPrimaryReadContainer.GetBlockBlobReference(blobName);
		CloudBlockBlob targetDrBlob = TargetDrReadContainer.GetBlockBlobReference(blobName);
		try
		{
			await ((CloudBlob)sourcePrimaryBlob).FetchAttributesAsync().ConfigureAwait(continueOnCapturedContext: false);
			await ((CloudBlob)sourceDrBlob).FetchAttributesAsync().ConfigureAwait(continueOnCapturedContext: false);
			await ((CloudBlob)targetPrimaryBlob).FetchAttributesAsync().ConfigureAwait(continueOnCapturedContext: false);
			await ((CloudBlob)targetDrBlob).FetchAttributesAsync().ConfigureAwait(continueOnCapturedContext: false);
			result.SingleBlobSize = ((CloudBlob)sourcePrimaryBlob).Properties.Length;
		}
		catch (StorageException ex)
		{
			StorageException ex2 = ex;
			if (RemoteBlobDeleteFunction.IsIgnorableException(ex2))
			{
				RemoteFunctionResult defaultResult3 = DefaultResult;
				defaultResult3.Status = ExecutionStatus.Success;
				defaultResult3.RequestGuid = azureJobsRequestInfo.RequestId;
				defaultResult3.Exception = (Exception)(object)ex2;
				return defaultResult3;
			}
			throw;
		}
		if (!CheckBlobSizes(sourcePrimaryBlob, sourceDrBlob, targetPrimaryBlob, targetDrBlob))
		{
			result.Status = ExecutionStatus.Failure;
			result.Exception = new AbsBlobDeleteException("The blob lengths do not match", BlobDeleteError.SizeMismatch);
			return result;
		}
		if (!CheckBlobDates(sourcePrimaryBlob, sourceDrBlob, targetPrimaryBlob, targetDrBlob))
		{
			result.Status = ExecutionStatus.Failure;
			result.Exception = new AbsBlobDeleteException("A source blob was updated after the target", BlobDeleteError.SourceLastModifiedLater);
			return result;
		}
		if (!(await CheckBlobMD5(sourcePrimaryBlob, sourceDrBlob, targetPrimaryBlob, targetDrBlob, azureJobsRequestInfo.RequestId).ConfigureAwait(continueOnCapturedContext: false)))
		{
			result.Status = ExecutionStatus.Failure;
			result.Exception = new AbsBlobDeleteException("The blob MD5s do not match", BlobDeleteError.HashMismatch);
			return result;
		}
		return await DeleteBlob(azureJobsRequestInfo, blobName, log, SourceDrDeleteContainer, SourcePrimaryReadContainer, SourcePrimaryWriteContainer, SourcePrimaryDeleteContainer, result).ConfigureAwait(continueOnCapturedContext: false);
	}

	private bool CheckBlobSizes(CloudBlockBlob sourcePrimaryBlob, CloudBlockBlob sourceDrBlob, CloudBlockBlob targetPrimaryBlob, CloudBlockBlob targetDrBlob)
	{
		bool flag = ((CloudBlob)sourcePrimaryBlob).Properties.Length == ((CloudBlob)sourceDrBlob).Properties.Length;
		bool flag2 = ((CloudBlob)targetPrimaryBlob).Properties.Length == ((CloudBlob)targetDrBlob).Properties.Length;
		bool flag3 = ((CloudBlob)sourcePrimaryBlob).Properties.Length == ((CloudBlob)targetPrimaryBlob).Properties.Length;
		if (!flag || !flag2 || !flag3)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("SourceBlobPrimarySize", ((CloudBlob)sourcePrimaryBlob).Properties.Length.ToString(CultureInfo.InvariantCulture));
			dictionary.Add("SourceBlobDrSize", ((CloudBlob)sourceDrBlob).Properties.Length.ToString(CultureInfo.InvariantCulture));
			dictionary.Add("TargetBlobPrimarySize", ((CloudBlob)targetPrimaryBlob).Properties.Length.ToString(CultureInfo.InvariantCulture));
			dictionary.Add("TargetBlobDrSize", ((CloudBlob)targetDrBlob).Properties.Length.ToString(CultureInfo.InvariantCulture));
			Dictionary<string, string> alertProperties = dictionary;
			AppendBlobProperties(alertProperties);
			HostServices.Singleton.RaiseEscalation("AbsMoveBlobDeleteSizeMismatch", "Source Blob Sizes Different than Target", "The source of a blob move has a different size than the target blob", alertProperties, throwException: false);
			return false;
		}
		return true;
	}

	private bool CheckBlobDates(CloudBlockBlob sourcePrimaryBlob, CloudBlockBlob sourceDrBlob, CloudBlockBlob targetPrimaryBlob, CloudBlockBlob targetDrBlob)
	{
		DateTimeOffset dateTimeOffset = ((!(((CloudBlob)sourcePrimaryBlob).Properties.LastModified.Value > ((CloudBlob)sourceDrBlob).Properties.LastModified.Value)) ? ((CloudBlob)sourceDrBlob).Properties.LastModified.Value : ((CloudBlob)sourcePrimaryBlob).Properties.LastModified.Value);
		DateTimeOffset dateTimeOffset2 = ((!(((CloudBlob)targetPrimaryBlob).Properties.LastModified.Value < ((CloudBlob)targetDrBlob).Properties.LastModified.Value)) ? ((CloudBlob)targetDrBlob).Properties.LastModified.Value : ((CloudBlob)targetPrimaryBlob).Properties.LastModified.Value);
		if (dateTimeOffset >= dateTimeOffset2)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("SourceBlobPrimaryLastUpdate", ((CloudBlob)sourcePrimaryBlob).Properties.LastModified.Value.ToString("u", CultureInfo.InvariantCulture));
			dictionary.Add("SourceBlobDrLastUpdate", ((CloudBlob)sourceDrBlob).Properties.LastModified.Value.ToString("u", CultureInfo.InvariantCulture));
			dictionary.Add("TargetBlobPrimaryLastUpdate", ((CloudBlob)targetPrimaryBlob).Properties.LastModified.Value.ToString("u", CultureInfo.InvariantCulture));
			dictionary.Add("TargetBlobDrLastUpdate", ((CloudBlob)targetDrBlob).Properties.LastModified.Value.ToString("u", CultureInfo.InvariantCulture));
			Dictionary<string, string> alertProperties = dictionary;
			AppendBlobProperties(alertProperties);
			HostServices.Singleton.RaiseEscalation("AbsMoveBlobDeleteLastModified", "Source Blob Newer Than Target", "The source of a blob move has a later last modified than the target blob", alertProperties, throwException: false);
			return false;
		}
		return true;
	}

	private async Task<bool> CheckBlobMD5(CloudBlockBlob sourcePrimaryBlob, CloudBlockBlob sourceDrBlob, CloudBlockBlob targetPrimaryBlob, CloudBlockBlob targetDrBlob, Guid requestId)
	{
		string sourcePrimaryMD5 = await GetBlobMD5Async((ICloudBlob)(object)sourcePrimaryBlob, requestId).ConfigureAwait(continueOnCapturedContext: false);
		string sourceDrMD5 = await GetBlobMD5Async((ICloudBlob)(object)sourceDrBlob, requestId).ConfigureAwait(continueOnCapturedContext: false);
		string targetPrimaryMD5 = await GetBlobMD5Async((ICloudBlob)(object)targetPrimaryBlob, requestId).ConfigureAwait(continueOnCapturedContext: false);
		string targetDrMD5 = await GetBlobMD5Async((ICloudBlob)(object)targetDrBlob, requestId).ConfigureAwait(continueOnCapturedContext: false);
		bool sourceMatch = sourcePrimaryMD5.Equals(sourceDrMD5, StringComparison.OrdinalIgnoreCase);
		bool targetMatch = targetPrimaryMD5.Equals(targetDrMD5, StringComparison.OrdinalIgnoreCase);
		bool sourceTargetMatch = sourcePrimaryMD5.Equals(targetPrimaryMD5, StringComparison.OrdinalIgnoreCase);
		if (!sourceMatch || !targetMatch || !sourceTargetMatch)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("SourceBlobPrimaryMD5", sourcePrimaryMD5);
			dictionary.Add("SourceBlobDrMD5", sourceDrMD5);
			dictionary.Add("TargetBlobPrimaryMD5", targetPrimaryMD5);
			dictionary.Add("TargetBlobDrMD5", targetDrMD5);
			Dictionary<string, string> alertProperties = dictionary;
			AppendBlobProperties(alertProperties);
			HostServices.Singleton.RaiseEscalation("AbsMoveBlobDeleteMD5Mismatch", "Source Blob MD5s Different than Target", "The source of a blob move has a different MD5 than the target blob", alertProperties, throwException: false);
			return false;
		}
		return true;
	}

	private void AppendBlobProperties(Dictionary<string, string> alertProperties)
	{
		alertProperties.Add("SourceLocatorId", SourceAbsLocatorId);
		alertProperties.Add("TargetLocatorId", TargetAbsLocatorId);
		alertProperties.Add("SiteId", base.SiteId.ToString());
		alertProperties.Add("AbsId", AbsBlobStore.Utils.GetShortIdForLog(base.AbsId.ToString()));
		alertProperties.Add("Partition", base.Partition.ToString(CultureInfo.InvariantCulture));
	}

	private static async Task<string> GetBlobMD5Async(ICloudBlob blob, Guid requestId)
	{
		string contentMD5 = blob.Properties.ContentMD5;
		if (!string.IsNullOrEmpty(contentMD5))
		{
			return contentMD5;
		}
		using MemoryStream stream = new MemoryStream();
		int num = default(int);
		_ = num;
		_ = 0;
		try
		{
			BlobRequestOptions val = new BlobRequestOptions();
			val.RetryPolicy = (IRetryPolicy)new ExponentialRetry();
			OperationContext val2 = new OperationContext();
			val2.ClientRequestID = requestId.ToString();
			await blob.DownloadToStreamAsync((Stream)stream, (AccessCondition)null, val, val2).ConfigureAwait(continueOnCapturedContext: false);
			return AbsCrypto.GetMD5Hash(stream);
		}
		catch (StorageException ex)
		{
			StorageException storageEx = ex;
			if (RemoteBlobDeleteFunction.IsIgnorableException(storageEx))
			{
				return string.Empty;
			}
			throw;
		}
	}
}
