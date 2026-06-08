using System;

namespace Microsoft.Office.CompliancePolicy;

[Serializable]
internal class SerializableException
{
	public string ExceptionChain { get; private set; }

	public SerializableException(Exception ex)
	{
		ArgumentValidator.ThrowIfNull("ex", ex);
		ExecutionLog.GetExceptionTypeAndDetails(ex, out var _, out var _, out var chain, chainOnly: true);
		ExceptionChain = chain;
	}
}
