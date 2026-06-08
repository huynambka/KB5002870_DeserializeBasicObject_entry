using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.BusinessData.Infrastructure.SecureStore;

[Serializable]
public class SecureStoreCredentialsNotFoundException : SecureStoreException
{
	private string targetApplicationId;

	private Uri credentialManagementUrl;

	public Uri CredentialManagementUrl => credentialManagementUrl;

	public string TargetApplicationId => targetApplicationId;

	public SecureStoreCredentialsNotFoundException()
	{
	}

	public SecureStoreCredentialsNotFoundException(string message)
		: base(message)
	{
	}

	public SecureStoreCredentialsNotFoundException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	public SecureStoreCredentialsNotFoundException(string message, string targetAppId, Uri url)
		: base(message)
	{
		if (targetAppId == null)
		{
			throw new ArgumentNullException("targetAppId");
		}
		targetApplicationId = targetAppId;
		credentialManagementUrl = url;
	}

	protected SecureStoreCredentialsNotFoundException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		if (info != null)
		{
			targetApplicationId = info.GetString("targetApplicationId");
			credentialManagementUrl = (Uri)info.GetValue("credentialManagementUrl", typeof(Uri));
		}
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
		if (info != null)
		{
			info.AddValue("targetApplicationId", targetApplicationId);
			info.AddValue("credentialManagementUrl", credentialManagementUrl);
		}
	}
}
