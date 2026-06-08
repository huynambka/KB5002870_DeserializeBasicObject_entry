using System;
using System.Collections.Generic;

namespace Microsoft.Ceres.SearchCore.FastServer;

[Serializable]
public class TenantStats
{
	private Guid _003Cbacking_store_003ETenantId;

	private ulong _003Cbacking_store_003ESize;

	private IList<ulong> _003Cbacking_store_003EStats;

	public IList<ulong> Stats
	{
		get
		{
			return _003Cbacking_store_003EStats;
		}
		set
		{
			_003Cbacking_store_003EStats = value;
		}
	}

	public ulong Size
	{
		get
		{
			return _003Cbacking_store_003ESize;
		}
		set
		{
			_003Cbacking_store_003ESize = value;
		}
	}

	public Guid TenantId
	{
		get
		{
			return _003Cbacking_store_003ETenantId;
		}
		set
		{
			_003Cbacking_store_003ETenantId = value;
		}
	}

	public TenantStats(Guid tenantId, ulong size, IList<ulong> stats)
	{
		_003Cbacking_store_003ETenantId = tenantId;
		_003Cbacking_store_003ESize = size;
		_003Cbacking_store_003EStats = stats;
	}
}
