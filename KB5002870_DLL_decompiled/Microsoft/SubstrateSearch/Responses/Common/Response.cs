using System.Collections.Generic;

namespace Microsoft.SubstrateSearch.Responses.Common;

public abstract class Response
{
	public List<string> Logs { get; set; }

	public InstrumentationDetails Instrumentation { get; set; }

	protected Response()
	{
		Logs = new List<string>();
	}

	public bool ShouldSerializeLogs()
	{
		if (Logs != null)
		{
			return Logs.Count > 0;
		}
		return false;
	}
}
