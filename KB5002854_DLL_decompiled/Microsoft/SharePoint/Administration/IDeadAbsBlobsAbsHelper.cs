using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration;

internal interface IDeadAbsBlobsAbsHelper
{
	bool SendAzureJobsMessage(IEnumerable<BlobRecord> deadBlobs);
}
