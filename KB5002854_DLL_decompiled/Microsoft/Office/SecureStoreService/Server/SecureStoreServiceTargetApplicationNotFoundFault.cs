using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.SecureStoreService.Server;

[DataContract]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SecureStoreServiceTargetApplicationNotFoundFault
{
	private string message;

	private string targetApplicationId;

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

	public SecureStoreServiceTargetApplicationNotFoundFault(SecureStoreServiceTargetApplicationNotFoundException exception)
	{
		if (exception == null)
		{
			throw new ArgumentNullException("exception");
		}
		message = ((Exception)(object)exception).Message;
		targetApplicationId = ((SecureStoreTargetApplicationNotFoundException)exception).TargetApplicationId;
	}

	public SecureStoreServiceTargetApplicationNotFoundFault(string message, string targetApplicationId)
	{
		this.message = message;
		this.targetApplicationId = targetApplicationId;
	}

	internal SecureStoreServiceTargetApplicationNotFoundException GetSecureStoreServiceTargetApplicationNotFoundException()
	{
		return new SecureStoreServiceTargetApplicationNotFoundException(Message, targetApplicationId);
	}
}
