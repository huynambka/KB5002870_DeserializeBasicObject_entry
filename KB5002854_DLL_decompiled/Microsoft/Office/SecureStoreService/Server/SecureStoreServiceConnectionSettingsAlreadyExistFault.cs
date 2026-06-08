using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.SecureStoreService.Server;

[DataContract]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SecureStoreServiceConnectionSettingsAlreadyExistFault
{
	private string message;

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

	public SecureStoreServiceConnectionSettingsAlreadyExistFault(string message)
	{
		this.message = message;
	}

	internal SecureStoreServiceConnectionSettingsAlreadyExistFault(SecureStoreServiceConnectionSettingsAlreadyExistException exception)
	{
		ArgumentValidator.Validate(exception, "exception");
		message = ((Exception)(object)exception).Message;
	}

	internal SecureStoreServiceConnectionSettingsAlreadyExistException GetSecureStoreServiceConnectionSettingsAlreadyExistException()
	{
		return new SecureStoreServiceConnectionSettingsAlreadyExistException(Message);
	}
}
