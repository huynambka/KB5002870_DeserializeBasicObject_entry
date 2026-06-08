using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.BusinessData.Runtime;

[DataContract]
[Serializable]
public class PartialCreateException : RuntimeException
{
	private Identity identity;

	public Identity Identity => identity;

	public PartialCreateException()
	{
	}

	public PartialCreateException(string message)
		: base(message)
	{
	}

	public PartialCreateException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected PartialCreateException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		if (info != null)
		{
			string text = info.GetString("identity");
			if (!string.IsNullOrEmpty(text))
			{
				identity = Identity.Deserialize(text);
			}
		}
	}

	internal override void SetHResultOfException()
	{
		base.HResult = -2147221268;
	}

	public PartialCreateException(string message, Exception inner, Identity identity)
		: base(message, inner)
	{
		this.identity = identity;
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
		if (info != null)
		{
			if (Identity != null)
			{
				info.AddValue("identity", Identity.Serialize());
			}
			else
			{
				info.AddValue("identity", null);
			}
		}
	}
}
