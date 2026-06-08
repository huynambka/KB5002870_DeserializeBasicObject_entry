using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.BusinessData.Runtime;

[DataContract]
[Serializable]
public class ConnectionPoolFullException : RuntimeException
{
	private ILobSystemInstance systeminstance;

	private int PoolSize = -1;

	public ConnectionPoolFullException()
	{
	}

	public ConnectionPoolFullException(string message)
		: base(message)
	{
	}

	public ConnectionPoolFullException(string message, Exception inner)
		: base(message, inner)
	{
	}

	public ConnectionPoolFullException(ILobSystemInstance instance, int poolsize)
	{
		systeminstance = instance;
		PoolSize = poolsize;
	}

	public ConnectionPoolFullException(int poolsize)
	{
		PoolSize = poolsize;
	}

	protected ConnectionPoolFullException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		if (info != null)
		{
			PoolSize = info.GetInt32("connectionPoolPoolSizeId");
		}
	}

	internal override void SetHResultOfException()
	{
		base.HResult = -2147221262;
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
		info?.AddValue("connectionPoolPoolSizeId", PoolSize);
	}

	public override string ToString()
	{
		if (systeminstance == null)
		{
			return string.Format(CultureInfo.CurrentCulture, "{0} PoolSize={1}", new object[2] { base.Message, PoolSize });
		}
		return string.Format(CultureInfo.CurrentCulture, "{0} System={1}(id={2}) PoolSize={3}", base.Message, systeminstance.Name, systeminstance.Id, PoolSize);
	}
}
