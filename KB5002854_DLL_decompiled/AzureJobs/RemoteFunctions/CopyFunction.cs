using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Threading;
using System.Threading.Tasks;
using AbsBlobStore;
using AzureJobs.Logging;
using AzureJobs.Messaging;
using AzureJobs.Results;
using Microsoft.Azure.Storage;
using Microsoft.Azure.Storage.Blob;

namespace AzureJobs.RemoteFunctions;

[DataContract]
public class CopyFunction : RemoteFunction
{
	public const string c_SourcePrimaryContainerReadUriKeyName = "sourcePrimaryContainerReadUri";

	public const string c_TargetPrimaryContainerWriteUriKeyName = "targetPrimaryContainerWriteUri";

	public const string c_TargetPrimaryContainerReadUriKeyName = "targetPrimaryContainerReadUri";

	public const string c_TargetDrContainerWriteUriKeyName = "targetDrContainerWriteUri";

	public const string c_TargetDrContainerReadUriKeyName = "targetDrContainerReadUri";

	private const string c_CopyVersion = "1.0.0";

	[DataMember]
	private readonly string m_siteId;

	[DataMember]
	private readonly string m_absId;

	private static readonly AccessCondition s_NoOverwriteCondition;

	protected override RemoteFunctionResult DefaultResult
	{
		get
		{
			TryGetEnvironmentSettings(out var _, out var _, out var targetPrimaryContainerReadUriKeyName, out var _, out var targetDrContainerReadUriKeyName);
			return new CopyResult(m_siteId, m_absId, null, null, (targetPrimaryContainerReadUriKeyName != null) ? new Uri(targetPrimaryContainerReadUriKeyName) : null, (targetDrContainerReadUriKeyName != null) ? new Uri(targetDrContainerReadUriKeyName) : null, null, null);
		}
	}

	public CopyFunction(string siteId, string absId)
	{
		m_siteId = siteId;
		m_absId = absId;
		Version = "1.0.0";
	}

	public override async Task<RemoteFunctionResult> ExecuteAsync(AzureJobsRequestInfo azureJobsRequestInfo)
	{
		if (!TryGetEnvironmentSettings(out var sourcePrimaryContainerReadUri, out var targetPrimaryContainerWriteUri, out var targetPrimaryContainerReadUri, out var targetDrContainerWriteUri, out var targetDrContainerReadUri))
		{
			throw new InvalidOperationException("Missing environment settings");
		}
		string blobName = GenerateBlobName(m_siteId, m_absId);
		CloudBlobContainer sourcePrimaryContainer = new CloudBlobContainer(new Uri(sourcePrimaryContainerReadUri));
		CloudBlobContainer targetPrimaryWriteContainer = new CloudBlobContainer(new Uri(targetPrimaryContainerWriteUri));
		CloudBlobContainer targetPrimaryReadContainer = new CloudBlobContainer(new Uri(targetPrimaryContainerReadUri));
		Uri targetPrimaryUri = ((CloudBlob)targetPrimaryWriteContainer.GetBlockBlobReference(blobName)).Uri;
		string targetPrimaryContentMD5 = await CopyBlobAsync(sourcePrimaryContainer, targetPrimaryReadContainer, targetPrimaryWriteContainer, blobName, azureJobsRequestInfo.RequestId, azureJobsRequestInfo.CancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		CloudBlobContainer sourceDrContainer = new CloudBlobContainer(new Uri(sourcePrimaryContainerReadUri));
		CloudBlobContainer targetDrWriteContainer = new CloudBlobContainer(new Uri(targetDrContainerWriteUri));
		CloudBlobContainer targetDrReadContainer = new CloudBlobContainer(new Uri(targetDrContainerReadUri));
		Uri targetDrUri = ((CloudBlob)targetDrWriteContainer.GetBlockBlobReference(blobName)).Uri;
		string targetDrContentMD5 = await CopyBlobAsync(sourceDrContainer, targetDrReadContainer, targetDrWriteContainer, blobName, azureJobsRequestInfo.RequestId, azureJobsRequestInfo.CancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		RemoteFunctionResult result = new CopyResult(m_siteId, m_absId, Utils.GetLocatorStringForUri(targetPrimaryUri), Utils.GetLocatorStringForUri(targetDrUri), targetPrimaryUri, targetDrUri, targetPrimaryContentMD5, targetDrContentMD5);
		if (targetPrimaryContentMD5 != null && targetDrContentMD5 != null)
		{
			result.Status = ExecutionStatus.Success;
		}
		else
		{
			result.Status = ExecutionStatus.Failure;
		}
		return result;
	}

	private bool TryGetEnvironmentSettings(out string sourcePrimaryContainerReadUriKeyName, out string targetPrimaryContainerWriteUriKeyName, out string targetPrimaryContainerReadUriKeyName, out string targetDrContainerWriteUriKeyName, out string targetDrContainerReadUriKeyName)
	{
		bool result = true;
		if (!EnvironmentSettings.TryGetValue("sourcePrimaryContainerReadUri", out sourcePrimaryContainerReadUriKeyName))
		{
			result = false;
		}
		if (!EnvironmentSettings.TryGetValue("targetPrimaryContainerWriteUri", out targetPrimaryContainerWriteUriKeyName))
		{
			result = false;
		}
		if (!EnvironmentSettings.TryGetValue("targetPrimaryContainerReadUri", out targetPrimaryContainerReadUriKeyName))
		{
			result = false;
		}
		if (!EnvironmentSettings.TryGetValue("targetDrContainerWriteUri", out targetDrContainerWriteUriKeyName))
		{
			result = false;
		}
		if (!EnvironmentSettings.TryGetValue("targetDrContainerReadUri", out targetDrContainerReadUriKeyName))
		{
			result = false;
		}
		return result;
	}

	public async Task<string> CopyBlobAsync(CloudBlobContainer sourceContainer, CloudBlobContainer targetReadContainer, CloudBlobContainer targetWriteContainer, string blobName, Guid requestId, CancellationToken cancellationToken)
	{
		CloudBlockBlob targetReadBlob = targetReadContainer.GetBlockBlobReference(blobName);
		CloudBlockBlob targetWriteBlob = targetWriteContainer.GetBlockBlobReference(blobName);
		CloudBlockBlob sourceBlob = sourceContainer.GetBlockBlobReference(blobName);
		using (MemoryStream memoryStream = new MemoryStream())
		{
			OperationContext val = new OperationContext();
			val.ClientRequestID = "GAPI_Copy_" + requestId;
			OperationContext operationContext = val;
			await ((CloudBlob)sourceBlob).DownloadToStreamAsync((Stream)memoryStream, (AccessCondition)null, (BlobRequestOptions)null, operationContext, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			IDictionary<string, string> sourceMetadata = ((CloudBlob)sourceBlob).Metadata;
			memoryStream.Seek(0L, SeekOrigin.Begin);
			foreach (KeyValuePair<string, string> item in sourceMetadata)
			{
				((CloudBlob)targetWriteBlob).Metadata[item.Key] = item.Value;
			}
			string targetContentMD5;
			try
			{
				await targetWriteBlob.UploadFromStreamAsync((Stream)memoryStream, s_NoOverwriteCondition, (BlobRequestOptions)null, operationContext, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				targetContentMD5 = ((CloudBlob)targetWriteBlob).Properties.ContentMD5;
			}
			catch (StorageException ex)
			{
				StorageException ex2 = ex;
				if (ex2.RequestInformation.HttpStatusCode != 409)
				{
					throw;
				}
				((CloudBlob)targetReadBlob).FetchAttributes((AccessCondition)null, (BlobRequestOptions)null, (OperationContext)null);
				targetContentMD5 = ((CloudBlob)targetReadBlob).Properties.ContentMD5;
			}
			if (targetContentMD5 == ((CloudBlob)sourceBlob).Properties.ContentMD5)
			{
				return targetContentMD5;
			}
			AzureJobsLog.LogWarning("[CopyFunction-MD5 Mismatch] [SourceBlob={0}] [TargetBlob={1}] [SourceMD5={2}] [TargetMD5={3}]", ((CloudBlob)sourceBlob).Uri, ((CloudBlob)targetWriteBlob).Uri, ((CloudBlob)sourceBlob).Properties.ContentMD5, targetContentMD5);
		}
		return null;
	}

	private static string GenerateBlobName(string siteId, string absId)
	{
		return siteId + "/" + absId;
	}

	static CopyFunction()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		AccessCondition val = new AccessCondition();
		val.IfNotModifiedSinceTime = new DateTime(2000, 1, 1);
		s_NoOverwriteCondition = val;
	}
}
