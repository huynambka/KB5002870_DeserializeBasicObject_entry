using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.BusinessData.Runtime;

[DataContract]
[Serializable]
public class SsoAuthenticationException : AuthenticationException
{
	private string application;

	public string TargetApplication => application;

	public SsoAuthenticationException()
	{
	}

	public SsoAuthenticationException(string message)
		: base(message)
	{
	}

	public SsoAuthenticationException(string message, Exception inner)
		: base(message, inner)
	{
	}

	public SsoAuthenticationException(string message, Exception inner, string targetApplication, Uri credentialEntryUrl)
		: base(message, inner, credentialEntryUrl)
	{
		application = targetApplication;
	}

	protected SsoAuthenticationException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		if (info != null)
		{
			application = info.GetString("application");
		}
	}

	internal override void SetHResultOfException()
	{
		base.HResult = -2147221266;
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
		info?.AddValue("application", application);
	}
}
