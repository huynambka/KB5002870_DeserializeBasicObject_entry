using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Client;

[Serializable]
public class ServerProxyNotFoundException : ClientServiceException
{
	public ServerProxyNotFoundException(Type type)
		: base(Resources.GetString("ClientRequestNoProxyForTypeId", type.FullName))
	{
	}

	public ServerProxyNotFoundException(Guid typeId)
		: base(Resources.GetString("ClientRequestNoProxyForTypeId", typeId.ToString("B")))
	{
	}

	public ServerProxyNotFoundException(string edmTypeName)
		: base(Resources.GetString("ClientRequestNoProxyForEdmType", edmTypeName))
	{
	}

	protected ServerProxyNotFoundException(SerializationInfo si, StreamingContext context)
		: base(si, context)
	{
	}
}
