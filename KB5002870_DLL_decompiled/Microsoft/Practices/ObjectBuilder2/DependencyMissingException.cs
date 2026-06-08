using System;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.Practices.Unity.Properties;

namespace Microsoft.Practices.ObjectBuilder2;

[Serializable]
public class DependencyMissingException : Exception
{
	public DependencyMissingException()
	{
	}

	public DependencyMissingException(string message)
		: base(message)
	{
	}

	public DependencyMissingException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	public DependencyMissingException(object buildKey)
		: base(string.Format(CultureInfo.CurrentCulture, Resources.MissingDependency, buildKey))
	{
	}

	protected DependencyMissingException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
