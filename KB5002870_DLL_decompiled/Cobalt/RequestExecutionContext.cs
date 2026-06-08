using Cobalt.Base;

namespace Cobalt;

public class RequestExecutionContext
{
	public CobaltUser User { get; private set; }

	public ArrayGuid? CorrelationId { get; private set; }

	public RequestExecutionContext(CobaltUser user, ArrayGuid? correlationId)
	{
		User = user;
		CorrelationId = correlationId;
	}
}
