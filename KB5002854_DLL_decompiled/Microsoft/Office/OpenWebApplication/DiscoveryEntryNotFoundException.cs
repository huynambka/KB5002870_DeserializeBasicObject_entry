using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.OpenWebApplication;

[Serializable]
internal class DiscoveryEntryNotFoundException : Exception
{
	public DiscoveryEntryNotFoundException(string message)
		: base(message)
	{
	}

	protected DiscoveryEntryNotFoundException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
