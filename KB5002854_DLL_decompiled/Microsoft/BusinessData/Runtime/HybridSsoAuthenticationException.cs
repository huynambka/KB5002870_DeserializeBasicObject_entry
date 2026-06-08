using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.BusinessData.Runtime;

[DataContract]
[Serializable]
public class HybridSsoAuthenticationException : AuthenticationException
{
	public HybridSsoAuthenticationException()
	{
	}

	public HybridSsoAuthenticationException(string message)
		: base(message)
	{
	}

	public HybridSsoAuthenticationException(string message, Exception inner)
		: base(message, inner)
	{
	}

	public HybridSsoAuthenticationException(string message, Exception inner, Uri credentialEntryUrl)
		: base(message, inner, credentialEntryUrl)
	{
	}

	protected HybridSsoAuthenticationException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	internal override void SetHResultOfException()
	{
		base.HResult = -2147221250;
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
	}
}
