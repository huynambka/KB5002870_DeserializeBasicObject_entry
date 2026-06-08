using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.SecureStoreService.Server;

[DataContract]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SecureStoreServiceCredentialsNotFoundFault
{
	private Uri credentialManagementUrl;

	private string message;

	private string targetApplicationId;

	[DataMember]
	public Uri CredentialManagementUrl
	{
		get
		{
			return credentialManagementUrl;
		}
		set
		{
			credentialManagementUrl = value;
		}
	}

	[DataMember]
	public string Message
	{
		get
		{
			return message;
		}
		set
		{
			message = value;
		}
	}

	[DataMember]
	public string TargetApplicationId
	{
		get
		{
			return targetApplicationId;
		}
		set
		{
			targetApplicationId = value;
		}
	}

	public SecureStoreServiceCredentialsNotFoundFault(SecureStoreServiceCredentialsNotFoundException exception)
	{
		if (exception == null)
		{
			throw new ArgumentNullException("exception");
		}
		message = ((Exception)(object)exception).Message;
		credentialManagementUrl = ((SecureStoreCredentialsNotFoundException)exception).CredentialManagementUrl;
		targetApplicationId = ((SecureStoreCredentialsNotFoundException)exception).TargetApplicationId;
	}

	public SecureStoreServiceCredentialsNotFoundFault(string message, string targetApplicationId, Uri url)
	{
		this.message = message;
		credentialManagementUrl = url;
		this.targetApplicationId = targetApplicationId;
	}

	internal SecureStoreServiceCredentialsNotFoundException GetSecureStoreServiceCredentialsNotFoundException()
	{
		return new SecureStoreServiceCredentialsNotFoundException(Message, targetApplicationId, credentialManagementUrl);
	}
}
