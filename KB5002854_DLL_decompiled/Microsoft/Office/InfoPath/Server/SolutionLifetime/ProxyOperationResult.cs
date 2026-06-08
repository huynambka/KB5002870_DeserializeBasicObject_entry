using System;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

[Serializable]
internal class ProxyOperationResult
{
	private Exception _exception;

	internal Exception LocalException
	{
		get
		{
			return _exception;
		}
		set
		{
			_exception = value;
		}
	}

	internal ProxyOperationResult()
	{
	}
}
