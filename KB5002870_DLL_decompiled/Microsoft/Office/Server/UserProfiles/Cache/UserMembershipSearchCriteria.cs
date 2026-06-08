using System;
using System.Collections;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.UserProfiles.Cache;

internal sealed class UserMembershipSearchCriteria : Microsoft.Office.Server.UserProfiles.Cache.IDBCacheSearchCriteria, IDisposable, IExtensibleDataObject
{
	internal const int UnlimitedResults = 0;

	public Guid CorrelationID
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public ExtensionDataObject ExtensionData
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal long LookupID
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal long MaxResults
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public Guid PartitionID
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public string SearchColumn
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public IList SearchList
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal UserMembershipSearchCriteria(string searchColumn, Guid partitionID, Guid correlationID, long lookupID, int maxResults)
	{
	}

	internal UserMembershipSearchCriteria(string searchColumn, Guid partitionID, Guid correlationID, long lookupID)
	{
	}

	public void Dispose()
	{
	}
}
