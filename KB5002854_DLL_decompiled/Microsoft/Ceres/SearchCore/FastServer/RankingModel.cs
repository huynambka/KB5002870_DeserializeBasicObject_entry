using System;
using System.Runtime.InteropServices;

namespace Microsoft.Ceres.SearchCore.FastServer;

[Serializable]
public class RankingModel
{
	private Guid _003Cbacking_store_003ETenantId;

	private string _003Cbacking_store_003ERankingModelXML;

	private bool _003Cbacking_store_003EIsDefault;

	public bool IsDefault
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _003Cbacking_store_003EIsDefault;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_003Cbacking_store_003EIsDefault = value;
		}
	}

	public string RankingModelXML
	{
		get
		{
			return _003Cbacking_store_003ERankingModelXML;
		}
		set
		{
			_003Cbacking_store_003ERankingModelXML = value;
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

	public RankingModel(Guid tenantId, string rankingModelXML, [MarshalAs(UnmanagedType.U1)] bool isDefault)
	{
		_003Cbacking_store_003ETenantId = tenantId;
		_003Cbacking_store_003ERankingModelXML = rankingModelXML;
		_003Cbacking_store_003EIsDefault = isDefault;
	}
}
