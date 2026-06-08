using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.SecureStoreService.Server;

[DataContract]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SecureStoreServiceFault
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

	[DataMember]
	internal SecureStoreErrorCode ErrorCode { get; private set; }

	[DataMember]
	internal ExceptionDetail InnerExceptionDetail { get; private set; }

	public SecureStoreServiceFault(string message)
	{
		this.message = message;
	}

	internal SecureStoreServiceFault(SecureStoreServiceException exception)
	{
		ArgumentValidator.Validate(exception, "exception");
		message = ((Exception)(object)exception).Message;
		ErrorCode = exception.ErrorCode;
		if (((Exception)(object)exception).InnerException != null)
		{
			InnerExceptionDetail = new ExceptionDetail(((Exception)(object)exception).InnerException);
		}
	}

	internal SecureStoreServiceException GetSecureStoreServiceException()
	{
		SecureStoreServiceException ex = new SecureStoreServiceException(Message);
		ex.ErrorCode = ErrorCode;
		return ex;
	}
}
