using System;
using System.IO;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

[Serializable]
internal class ProxyOperationWebRequestResult : ProxyOperationResult
{
	private Stream _adapterResponseStream;

	private byte[] _exceptionResponse;

	internal Stream AdapterResponseStream
	{
		get
		{
			return _adapterResponseStream;
		}
		set
		{
			_adapterResponseStream = value;
		}
	}

	internal byte[] ExceptionResponse
	{
		get
		{
			return _exceptionResponse;
		}
		set
		{
			_exceptionResponse = value;
		}
	}

	internal ProxyOperationWebRequestResult()
	{
	}
}
