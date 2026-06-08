using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace AbsBlobStore;

internal interface IBlobConsistencyCheck
{
	Task<BlobConsistencyCheckResult> Check(string resultMd5, string inputContentMd5, DecryptionInfo decryptionInfo, string metricCounterId, Stream encryptedStream, Stream data, RequestInfo requestInfo, CancellationToken token, string selectionKey, BlobOperationResult outResult);
}
