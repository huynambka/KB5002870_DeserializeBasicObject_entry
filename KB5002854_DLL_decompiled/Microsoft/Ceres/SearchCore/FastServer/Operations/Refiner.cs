using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Microsoft.Ceres.SearchCore.FastServer.Operations;

[Serializable]
public class Refiner
{
	private byte[] _003Cbacking_store_003EQueryBuffer;

	private long _003Cbacking_store_003EGenerationId;

	private string _003Cbacking_store_003EAggrspec;

	private TimeSpan _003Cbacking_store_003ETimeout;

	private Dictionary<string, string> _003Cbacking_store_003EPerQueryFlights;

	private string _003Cbacking_store_003EDocACLs;

	private bool _003Cbacking_store_003EExpectSecurityTrimming;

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

	public Refiner(byte[] queryBuffer, long generationId, string aggrspec, TimeSpan timeout, Dictionary<string, string> perQueryFlights, string docACLs, [MarshalAs(UnmanagedType.U1)] bool expectSecurityTrimming)
	{
		_003Cbacking_store_003EQueryBuffer = queryBuffer;
		_003Cbacking_store_003EGenerationId = generationId;
		_003Cbacking_store_003EAggrspec = aggrspec;
		_003Cbacking_store_003ETimeout = timeout;
		_003Cbacking_store_003EPerQueryFlights = perQueryFlights;
		_003Cbacking_store_003EDocACLs = docACLs;
		_003Cbacking_store_003EExpectSecurityTrimming = expectSecurityTrimming;
	}
}
