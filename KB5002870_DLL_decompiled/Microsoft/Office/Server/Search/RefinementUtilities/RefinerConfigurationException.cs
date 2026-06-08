using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.Office.Server.Search.RefinementUtilities;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[Serializable]
public class RefinerConfigurationException : Exception
{
	public RefinerConfigurationException()
	{
	}

	public RefinerConfigurationException(string message)
		: base(message)
	{
	}

	public RefinerConfigurationException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected RefinerConfigurationException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
