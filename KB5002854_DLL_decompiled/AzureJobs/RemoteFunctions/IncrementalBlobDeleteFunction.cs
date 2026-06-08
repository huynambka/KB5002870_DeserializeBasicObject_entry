using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using AbsBlobStore;
using AzureJobs.Messaging;
using AzureJobs.Results;
using AzureJobs.Utilities;
using Microsoft.Azure.Storage.Blob;

namespace AzureJobs.RemoteFunctions;

[DataContract]
public class IncrementalBlobDeleteFunction : RemoteBlobDeleteFunction
{
	private const string c_DeleteVersion = "1.0.0";

	[DataMember(Name = "AbsLocatorId")]
	public string AbsLocatorId { get; private set; }

	[DataMember(Name = "Size")]
	public int SingleBlobSize { get; private set; }

	public CloudBlobContainer PrimaryDeleteContainer { get; set; }

	public CloudBlobContainer DrDeleteContainer { get; set; }

	public CloudBlobContainer PrimaryReadContainer { get; set; }

	public CloudBlobContainer PrimaryWriteContainer { get; set; }

	protected override RemoteFunctionResult DefaultResult => new BlobDeleteResult(base.SiteId, base.AbsId, AbsLocatorId, base.Partition, DeleteJobType.IncrementalDelete);

	public IncrementalBlobDeleteFunction(Guid siteId, Guid absId, string absLocatorId, byte partition, int size)
		: base(siteId, absId, partition)
	{
		AbsLocatorId = absLocatorId;
		SingleBlobSize = size;
		Version = "1.0.0";
	}

	public override async Task<RemoteFunctionResult> ExecuteAsync(AzureJobsRequestInfo azureJobsRequestInfo)
	{
		if (azureJobsRequestInfo == null)
		{
			azureJobsRequestInfo = new AzureJobsRequestInfo(CancellationToken.None, Guid.NewGuid());
		}
		if (PrimaryReadContainer == null || PrimaryWriteContainer == null || PrimaryDeleteContainer == null || DrDeleteContainer == null)
		{
			RemoteFunctionResult defaultResult = DefaultResult;
			defaultResult.Status = ExecutionStatus.Success;
			defaultResult.RequestGuid = azureJobsRequestInfo.RequestId;
			return defaultResult;
		}
		StringBuilder log = new StringBuilder();
		log.AppendLine(string.Format(CultureInfo.InvariantCulture, "[SiteId={0}][AbsId={1}][AbsLocatorId={2}][Partition={3}][Size={4}][IncludeContentPartition={5}][RequestId={6}]", base.SiteId, AbsBlobStore.Utils.GetShortIdForLog(base.AbsId.ToString()), AbsLocatorId, base.Partition, SingleBlobSize, base.IncludeContentPartition, azureJobsRequestInfo.RequestId));
		return await DeleteBlob(blobName: AzureJobs.Utilities.Utils.GenerateBlobName(base.SiteId, base.AbsId), result: new BlobDeleteResult(base.SiteId, base.AbsId, AbsLocatorId, base.Partition, DeleteJobType.IncrementalDelete)
		{
			RequestGuid = azureJobsRequestInfo.RequestId,
			Status = ExecutionStatus.Failure,
			SingleBlobSize = SingleBlobSize
		}, azureJobsRequestInfo: azureJobsRequestInfo, log: log, drDeleteContainer: DrDeleteContainer, primaryReadContainer: PrimaryReadContainer, primaryWriteContainer: PrimaryWriteContainer, primaryDeleteContainer: PrimaryDeleteContainer).ConfigureAwait(continueOnCapturedContext: false);
	}
}
