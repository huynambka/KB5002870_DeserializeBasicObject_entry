using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Microsoft.Ceres.SearchCore.FastServer.Operations;

[Serializable]
public class Query
{
	private byte[] _003Cbacking_store_003EQueryBuffer;

	private long _003Cbacking_store_003EGenerationId;

	private long _003Cbacking_store_003EMaxNumHitsToReturn;

	private long _003Cbacking_store_003EOffsetInResultSet;

	private bool _003Cbacking_store_003EEnableRankLog;

	private string _003Cbacking_store_003ERankingModel;

	private string _003Cbacking_store_003EAggrspec;

	private string _003Cbacking_store_003ESortspec;

	private string _003Cbacking_store_003EDefaultIndex;

	private bool _003Cbacking_store_003ESkiplistEnabled;

	private bool _003Cbacking_store_003EPrecalcEnabled;

	private Dictionary<string, string> _003Cbacking_store_003EPerQueryFlights;

	private TimeSpan _003Cbacking_store_003ETimeout;

	private string _003Cbacking_store_003EDocACLs;

	private bool _003Cbacking_store_003EExpectSecurityTrimming;

	private byte[] _003Cbacking_store_003EFilterQueryBuffer;

	private string _003Cbacking_store_003EDynamicContextLists;

	public string DynamicContextLists
	{
		get
		{
			return _003Cbacking_store_003EDynamicContextLists;
		}
		set
		{
			_003Cbacking_store_003EDynamicContextLists = value;
		}
	}

	public byte[] FilterQueryBuffer
	{
		get
		{
			return _003Cbacking_store_003EFilterQueryBuffer;
		}
		set
		{
			_003Cbacking_store_003EFilterQueryBuffer = value;
		}
	}

	public bool ExpectSecurityTrimming
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _003Cbacking_store_003EExpectSecurityTrimming;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_003Cbacking_store_003EExpectSecurityTrimming = value;
		}
	}

	public string DocACLs
	{
		get
		{
			return _003Cbacking_store_003EDocACLs;
		}
		set
		{
			_003Cbacking_store_003EDocACLs = value;
		}
	}

	public TimeSpan Timeout
	{
		get
		{
			return _003Cbacking_store_003ETimeout;
		}
		set
		{
			_003Cbacking_store_003ETimeout = value;
		}
	}

	public Dictionary<string, string> PerQueryFlights
	{
		get
		{
			return _003Cbacking_store_003EPerQueryFlights;
		}
		set
		{
			_003Cbacking_store_003EPerQueryFlights = value;
		}
	}

	public bool PrecalcEnabled
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _003Cbacking_store_003EPrecalcEnabled;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_003Cbacking_store_003EPrecalcEnabled = value;
		}
	}

	public bool SkiplistEnabled
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _003Cbacking_store_003ESkiplistEnabled;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_003Cbacking_store_003ESkiplistEnabled = value;
		}
	}

	public string DefaultIndex
	{
		get
		{
			return _003Cbacking_store_003EDefaultIndex;
		}
		set
		{
			_003Cbacking_store_003EDefaultIndex = value;
		}
	}

	public string Sortspec
	{
		get
		{
			return _003Cbacking_store_003ESortspec;
		}
		set
		{
			_003Cbacking_store_003ESortspec = value;
		}
	}

	public string Aggrspec
	{
		get
		{
			return _003Cbacking_store_003EAggrspec;
		}
		set
		{
			_003Cbacking_store_003EAggrspec = value;
		}
	}

	public string RankingModel
	{
		get
		{
			return _003Cbacking_store_003ERankingModel;
		}
		set
		{
			_003Cbacking_store_003ERankingModel = value;
		}
	}

	public bool EnableRankLog
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _003Cbacking_store_003EEnableRankLog;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_003Cbacking_store_003EEnableRankLog = value;
		}
	}

	public long OffsetInResultSet
	{
		get
		{
			return _003Cbacking_store_003EOffsetInResultSet;
		}
		set
		{
			_003Cbacking_store_003EOffsetInResultSet = value;
		}
	}

	public long MaxNumHitsToReturn
	{
		get
		{
			return _003Cbacking_store_003EMaxNumHitsToReturn;
		}
		set
		{
			_003Cbacking_store_003EMaxNumHitsToReturn = value;
		}
	}

	public long GenerationId
	{
		get
		{
			return _003Cbacking_store_003EGenerationId;
		}
		set
		{
			_003Cbacking_store_003EGenerationId = value;
		}
	}

	public byte[] QueryBuffer
	{
		get
		{
			return _003Cbacking_store_003EQueryBuffer;
		}
		set
		{
			_003Cbacking_store_003EQueryBuffer = value;
		}
	}

	public Query(byte[] queryBuffer, long generationId, long maxNumHitsToReturn, long offsetInResultSet, [MarshalAs(UnmanagedType.U1)] bool enableRankLog, string rankingModel, string aggrspec, string sortspec, string defaultIndex, [MarshalAs(UnmanagedType.U1)] bool skiplistEnabled, [MarshalAs(UnmanagedType.U1)] bool precalcEnabled, Dictionary<string, string> perQueryFlights, TimeSpan timeout, string docACLs, [MarshalAs(UnmanagedType.U1)] bool expectSecurityTrimming, byte[] filterQueryBuffer, string dynamicContextLists)
	{
		_003Cbacking_store_003EQueryBuffer = queryBuffer;
		_003Cbacking_store_003EGenerationId = generationId;
		_003Cbacking_store_003EMaxNumHitsToReturn = maxNumHitsToReturn;
		_003Cbacking_store_003EOffsetInResultSet = offsetInResultSet;
		_003Cbacking_store_003EEnableRankLog = enableRankLog;
		_003Cbacking_store_003ERankingModel = rankingModel;
		_003Cbacking_store_003EAggrspec = aggrspec;
		_003Cbacking_store_003ESortspec = sortspec;
		_003Cbacking_store_003EDefaultIndex = defaultIndex;
		_003Cbacking_store_003ESkiplistEnabled = skiplistEnabled;
		_003Cbacking_store_003EPrecalcEnabled = precalcEnabled;
		_003Cbacking_store_003EPerQueryFlights = perQueryFlights;
		_003Cbacking_store_003ETimeout = timeout;
		_003Cbacking_store_003EDocACLs = docACLs;
		_003Cbacking_store_003EExpectSecurityTrimming = expectSecurityTrimming;
		_003Cbacking_store_003EFilterQueryBuffer = filterQueryBuffer;
		_003Cbacking_store_003EDynamicContextLists = dynamicContextLists;
	}
}
