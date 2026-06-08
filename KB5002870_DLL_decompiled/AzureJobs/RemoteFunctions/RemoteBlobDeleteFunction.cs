using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using AbsBlobStore;
using AzureJobs.Logging;
using AzureJobs.Messaging;
using AzureJobs.Results;
using Microsoft.Azure.Storage;
using Microsoft.Azure.Storage.Blob;

namespace AzureJobs.RemoteFunctions;

[DataContract]
public abstract class RemoteBlobDeleteFunction : RemoteFunction
{
	private abstract class DeleteFunctionHandler
	{
		protected readonly long _singleBlobSize;

		public long ActualDeletedSize { get; protected set; }

		public DeleteFunctionHandler(long singleBlobSize)
		{
			ActualDeletedSize = 0L;
			_singleBlobSize = singleBlobSize;
		}

		public abstract Task<ExecutionStatus> ExecuteAsync();
	}

	private class MarkPrimaryDeleteDrHandler : DeleteFunctionHandler
	{
		private readonly AzureJobsRequestInfo _azureJobsRequestInfo;

		private readonly string _blobName;

		private readonly StringBuilder _log;

		private readonly CloudBlobContainer _drDeleteContainer;

		private readonly CloudBlobContainer _primaryReadContainer;

		private readonly CloudBlobContainer _primaryWriteContainer;

		public MarkPrimaryDeleteDrHandler(AzureJobsRequestInfo requestInfo, string blobName, StringBuilder log, CloudBlobContainer drDeleteContainer, CloudBlobContainer primaryReadContainer, CloudBlobContainer primaryWriteContainer, long singleBlobSize)
			: base(singleBlobSize)
		{
			_azureJobsRequestInfo = requestInfo;
			_blobName = blobName;
			_log = log;
			_drDeleteContainer = drDeleteContainer;
			_primaryReadContainer = primaryReadContainer;
			_primaryWriteContainer = primaryWriteContainer;
		}

		public override async Task<ExecutionStatus> ExecuteAsync()
		{
			if (_drDeleteContainer == null || _primaryReadContainer == null || _primaryWriteContainer == null)
			{
				_log.AppendLine("at least one container was null, ignoring this remote function");
				return ExecutionStatus.Success;
			}
			_log.AppendLine(string.Format(CultureInfo.InvariantCulture, "[DrDeleteContainer={0}][PrimaryReadContainer={1}][PrimaryWriteContainer={2}]", new object[3]
			{
				_drDeleteContainer.Uri.ForLog(),
				_primaryReadContainer.Uri.ForLog(),
				_primaryWriteContainer.Uri.ForLog()
			}));
			CloudBlockBlob primaryReadBlob = _primaryReadContainer.GetBlockBlobReference(_blobName);
			await MarkPrimaryBlob(primaryReadBlob).ConfigureAwait(continueOnCapturedContext: false);
			CloudBlockBlob drDeleteBlob = _drDeleteContainer.GetBlockBlobReference(_blobName);
			_log.Append(string.Format(CultureInfo.InvariantCulture, "[DeleteBlobUri={0}][Delete startTs={1}]", new object[2]
			{
				((CloudBlob)drDeleteBlob).Uri.ForLog(),
				DateTime.UtcNow
			}));
			try
			{
				int num = default(int);
				_ = num;
				_ = 1;
				try
				{
					await ((CloudBlob)drDeleteBlob).DeleteAsync(_azureJobsRequestInfo.CancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					base.ActualDeletedSize = _singleBlobSize;
				}
				catch (StorageException ex)
				{
					StorageException storageEx = ex;
					if (!IsIgnorableException(storageEx))
					{
						throw;
					}
				}
			}
			finally
			{
				_log.AppendLine(string.Format(CultureInfo.InvariantCulture, "[Delete endTs={0}]", new object[1] { DateTime.UtcNow }));
			}
			_log.AppendLine(string.Format(CultureInfo.InvariantCulture, "[Delete endTs={0}]", new object[1] { DateTime.UtcNow }));
			return ExecutionStatus.Success;
		}

		private async Task MarkPrimaryBlob(CloudBlockBlob readBlob)
		{
			bool isSetMetadataPreviouslyInvoked = false;
			if (string.IsNullOrEmpty(((CloudBlob)readBlob).Properties.ETag))
			{
				await ((CloudBlob)readBlob).FetchAttributesAsync().ConfigureAwait(continueOnCapturedContext: false);
			}
			if (((CloudBlob)readBlob).Metadata.TryGetValue("IncrementalDeletedDate", out var previousIncrementalDeletedDate))
			{
				isSetMetadataPreviouslyInvoked = true;
				if (!((CloudBlob)readBlob).Metadata.TryGetValue("IncrementalDeletedRequestId", out var value))
				{
					value = "not found";
				}
				_log.AppendLine(string.Format(CultureInfo.InvariantCulture, "[previous IncrementalDeletedDate={0}], [previous IncrementalDeletedRequestId={1}]", new object[2] { previousIncrementalDeletedDate, value }));
			}
			if (isSetMetadataPreviouslyInvoked)
			{
				return;
			}
			CloudBlockBlob primaryWriteBlob = _primaryWriteContainer.GetBlockBlobReference(_blobName);
			foreach (KeyValuePair<string, string> metadatum in ((CloudBlob)readBlob).Metadata)
			{
				((CloudBlob)primaryWriteBlob).Metadata[metadatum.Key] = metadatum.Value;
			}
			((CloudBlob)primaryWriteBlob).Metadata["IncrementalDeletedDate"] = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
			((CloudBlob)primaryWriteBlob).Metadata["IncrementalDeletedRequestId"] = _azureJobsRequestInfo.RequestId.ToString("D");
			_log.Append(string.Format(CultureInfo.InvariantCulture, "[WriteBlobUri={0}][SetMetadata startTs={1}]", new object[2]
			{
				((CloudBlob)primaryWriteBlob).Uri.ForLog(),
				DateTime.UtcNow
			}));
			await ((CloudBlob)primaryWriteBlob).SetMetadataAsync(_azureJobsRequestInfo.CancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			_log.AppendLine(string.Format(CultureInfo.InvariantCulture, "[SetMetadata endTs={0}]", new object[1] { DateTime.UtcNow }));
		}
	}

	private class DeletePrimaryDeleteDrHandler : DeleteFunctionHandler
	{
		private readonly AzureJobsRequestInfo _azureJobsRequestInfo;

		private readonly string _blobName;

		private readonly StringBuilder _log;

		private readonly CloudBlobContainer _primaryDeleteContainer;

		private readonly CloudBlobContainer _drDeleteContainer;

		public DeletePrimaryDeleteDrHandler(AzureJobsRequestInfo requestInfo, string blobName, StringBuilder log, CloudBlobContainer primaryDeleteContainer, CloudBlobContainer drDeleteContainer, long singleBlobSize)
			: base(singleBlobSize)
		{
			_azureJobsRequestInfo = requestInfo;
			_blobName = blobName;
			_log = log;
			_primaryDeleteContainer = primaryDeleteContainer;
			_drDeleteContainer = drDeleteContainer;
		}

		public override async Task<ExecutionStatus> ExecuteAsync()
		{
			if (_primaryDeleteContainer == null || _drDeleteContainer == null)
			{
				_log.AppendLine("at least one container was null, ignoring this remote function");
				return ExecutionStatus.Success;
			}
			_log.AppendLine(string.Format(CultureInfo.InvariantCulture, "[PrimaryDeleteContainer={0}][DrDeleteContainer={1}]", new object[2]
			{
				_primaryDeleteContainer.Uri.ForLog(),
				_drDeleteContainer.Uri.ForLog()
			}));
			CloudBlockBlob drDeleteBlob = _drDeleteContainer.GetBlockBlobReference(_blobName);
			CloudBlockBlob primaryDeleteBlob = _primaryDeleteContainer.GetBlockBlobReference(_blobName);
			_log.Append(string.Format(CultureInfo.InvariantCulture, "[DrDeleteBlobUri={0}] [Dr Delete startTs={1}]", new object[2]
			{
				((CloudBlob)drDeleteBlob).Uri.ForLog(),
				DateTime.UtcNow
			}));
			await ((CloudBlob)drDeleteBlob).DeleteAsync(_azureJobsRequestInfo.CancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			base.ActualDeletedSize = _singleBlobSize;
			_log.AppendLine(string.Format(CultureInfo.InvariantCulture, "[Dr Delete endTs={0}]", new object[1] { DateTime.UtcNow }));
			_log.Append(string.Format(CultureInfo.InvariantCulture, "[PrimaryDeleteBlobUri={0}] [Primary Delete startTs={1}]", new object[2]
			{
				((CloudBlob)primaryDeleteBlob).Uri.ForLog(),
				DateTime.UtcNow
			}));
			await ((CloudBlob)primaryDeleteBlob).DeleteAsync(_azureJobsRequestInfo.CancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			checked
			{
				base.ActualDeletedSize += _singleBlobSize;
				_log.AppendLine(string.Format(CultureInfo.InvariantCulture, "[Primary Delete endTs={0}]", new object[1] { DateTime.UtcNow }));
				return ExecutionStatus.Success;
			}
		}
	}

	internal const byte DEADBLOB_CONTENTPARTITION = 0;

	[DataMember(Name = "SiteId")]
	public Guid SiteId { get; private set; }

	[DataMember(Name = "AbsId")]
	public Guid AbsId { get; private set; }

	[DataMember(Name = "Partition")]
	public byte Partition { get; private set; }

	public bool IncludeContentPartition { get; set; }

	protected RemoteBlobDeleteFunction(Guid siteId, Guid absId, byte partition)
	{
		SiteId = siteId;
		AbsId = absId;
		Partition = partition;
	}

	protected static bool IsIgnorableException(StorageException storageEx)
	{
		if (storageEx != null && storageEx.RequestInformation != null)
		{
			if (storageEx.RequestInformation.HttpStatusCode != 404)
			{
				return storageEx.RequestInformation.HttpStatusCode == 403;
			}
			return true;
		}
		return false;
	}

	protected async Task<BlobDeleteResult> DeleteBlob(AzureJobsRequestInfo azureJobsRequestInfo, string blobName, StringBuilder log, CloudBlobContainer drDeleteContainer, CloudBlobContainer primaryReadContainer, CloudBlobContainer primaryWriteContainer, CloudBlobContainer primaryDeleteContainer, BlobDeleteResult result)
	{
		DeleteFunctionHandler deleteFunctionHandler = null;
		bool isClearTestSiteSet = false;
		if (ClientSettings != null && ClientSettings.TryGetValue("ClearTestSiteSetting", out var clearTestSettingUnparsed))
		{
			bool.TryParse(clearTestSettingUnparsed, out isClearTestSiteSet);
		}
		if (isClearTestSiteSet || (IncludeContentPartition && Partition == 0))
		{
			deleteFunctionHandler = new MarkPrimaryDeleteDrHandler(azureJobsRequestInfo, blobName, log, drDeleteContainer, primaryReadContainer, primaryWriteContainer, result.SingleBlobSize);
		}
		else if (Partition != 0)
		{
			deleteFunctionHandler = new DeletePrimaryDeleteDrHandler(azureJobsRequestInfo, blobName, log, primaryDeleteContainer, drDeleteContainer, result.SingleBlobSize);
		}
		else
		{
			log.AppendLine(string.Format(CultureInfo.InvariantCulture, "Skipping delete becuase of state: [isClearTestSiteSet={0}], [IncludeContentPartition={1}], and [IsDeadBlobContentPartition={2}]", new object[3]
			{
				isClearTestSiteSet,
				IncludeContentPartition,
				Partition == 0
			}));
		}
		try
		{
			int num = default(int);
			_ = num;
			_ = 0;
			try
			{
				if (deleteFunctionHandler != null)
				{
					result.Status = await deleteFunctionHandler.ExecuteAsync().ConfigureAwait(continueOnCapturedContext: false);
				}
				return result;
			}
			catch (StorageException ex)
			{
				if (IsIgnorableException((StorageException)(object)(result.Exception = (Exception)ex)))
				{
					result.Status = ExecutionStatus.Success;
				}
				else
				{
					result.Status = ExecutionStatus.Failure;
				}
				return result;
			}
			catch (Exception ex2)
			{
				log.AppendLine(string.Format(CultureInfo.InvariantCulture, "[ex={0}]", new object[1] { ex2 }));
				result.Status = ExecutionStatus.Failure;
				result.Exception = ex2;
				return result;
			}
		}
		finally
		{
			if (deleteFunctionHandler != null)
			{
				result.ActualDeletedSize = deleteFunctionHandler.ActualDeletedSize;
			}
			try
			{
				AzureJobsLog.LogInformational(log.ToString());
			}
			catch
			{
			}
		}
	}
}
