using System;

namespace Microsoft.Office.CompliancePolicy;

public class OperationContext : IDisposable
{
	[ThreadStatic]
	private static OperationContext current;

	private readonly string correlationId;

	public static string CorrelationId
	{
		get
		{
			if (current == null)
			{
				return null;
			}
			return current.correlationId;
		}
	}

	public OperationContext(string correlationId)
	{
		this.correlationId = correlationId;
		current = this;
	}

	public OperationContext()
		: this(Guid.NewGuid().ToString())
	{
	}

	public void Dispose()
	{
		current = null;
	}
}
