using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.UserProfiles.Cache;

internal sealed class MemberGroupSearchCriteria : Microsoft.Office.Server.UserProfiles.Cache.IDBCacheSearchCriteria, IDisposable, IExtensibleDataObject
{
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

	internal List<long> GroupIDList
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

	internal Guid Source
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal List<string> SourceReferenceList
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal MemberGroupSearchCriteria(List<long> groupIDList, Guid partitionID, Guid correlationID)
	{
	}

	internal MemberGroupSearchCriteria(Guid source, List<string> sourceReferenceList, Guid partitionID, Guid correlationID)
	{
	}

	public void Dispose()
	{
	}
}
