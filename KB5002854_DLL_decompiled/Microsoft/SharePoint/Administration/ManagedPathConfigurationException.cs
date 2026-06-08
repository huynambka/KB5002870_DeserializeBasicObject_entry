using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration;

public class ManagedPathConfigurationException : Exception
{
	public ManagedPathConfigurationException(string message)
		: base(message)
	{
	}

	protected ManagedPathConfigurationException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
