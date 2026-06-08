using System;
using System.Collections;

namespace Microsoft.Office.Server.UserProfiles.Cache;

internal interface IDBCacheSearchCriteria : IDisposable
{
	Guid CorrelationID { get; }

	Guid PartitionID { get; }

	string SearchColumn { get; }

	IList SearchList { get; }
}
