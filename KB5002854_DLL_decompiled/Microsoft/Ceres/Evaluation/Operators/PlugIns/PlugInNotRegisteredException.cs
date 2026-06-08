using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.Ceres.Evaluation.Operators.PlugIns;

[Serializable]
public class PlugInNotRegisteredException : Exception
{
	private readonly IList<string> regPlugIns = new List<string>();

	public IList<string> RegisteredPlugIns => regPlugIns;

	public PlugInNotRegisteredException()
	{
	}

	public PlugInNotRegisteredException(string message)
		: base(message)
	{
	}

	public PlugInNotRegisteredException(string message, IEnumerator<string> registeredPlugIns)
		: base(message)
	{
		while (registeredPlugIns.MoveNext())
		{
			regPlugIns.Add(registeredPlugIns.Current);
		}
	}

	public PlugInNotRegisteredException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected PlugInNotRegisteredException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}

	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		base.GetObjectData(info, context);
		info.AddValue("RegisteredPlugIns", RegisteredPlugIns);
	}
}
