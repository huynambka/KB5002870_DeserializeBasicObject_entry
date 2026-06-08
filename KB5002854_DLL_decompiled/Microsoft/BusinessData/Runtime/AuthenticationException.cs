using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.BusinessData.Runtime;

[DataContract]
[Serializable]
public class AuthenticationException : CannotConnectException
{
	private Uri creadentialUrl;

	public Uri CredentialEntryUrl => creadentialUrl;

	public AuthenticationException()
	{
	}

	public AuthenticationException(string message)
		: base(message)
	{
	}

	public AuthenticationException(string message, Exception inner)
		: base(message, inner)
	{
	}

	public AuthenticationException(string message, Exception inner, Uri credentialEntryUrl)
		: this(message, inner)
	{
		creadentialUrl = credentialEntryUrl;
	}

	protected AuthenticationException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		if (info != null)
		{
			string text = info.GetString("credentialUrl");
			creadentialUrl = ((text != null) ? new Uri(text) : null);
		}
	}

	internal override void SetHResultOfException()
	{
		base.HResult = -2147221265;
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
		info?.AddValue("credentialUrl", (creadentialUrl != null) ? creadentialUrl.ToString() : null);
	}
}
