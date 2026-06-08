using System;

namespace Microsoft.Ceres.SearchCore.FastServer;

[Serializable]
public class TenantSize
{
	private Guid _003Cbacking_store_003ETenantId;

	private ulong _003Cbacking_store_003ESize;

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

	public TenantSize(Guid tenantId, ulong size)
	{
		_003Cbacking_store_003ETenantId = tenantId;
		_003Cbacking_store_003ESize = size;
	}
}
