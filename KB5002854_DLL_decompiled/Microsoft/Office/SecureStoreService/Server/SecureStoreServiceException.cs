using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.SecureStoreService.Server;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SecureStoreServiceException : SecureStoreException
{
	internal SecureStoreErrorCode ErrorCode { get; set; }

	public SecureStoreServiceException()
	{
	}

	public SecureStoreServiceException(string message)
		: base(message)
	{
	}

	public SecureStoreServiceException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected SecureStoreServiceException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		((SecureStoreException)this).GetObjectData(info, context);
	}

	internal FaultException<SecureStoreServiceFault> GetFaultException()
	{
		SecureStoreServiceFault secureStoreServiceFault = new SecureStoreServiceFault(this);
		return new FaultException<SecureStoreServiceFault>(secureStoreServiceFault, secureStoreServiceFault.Message);
	}

	internal static Exception GetFaultException(Exception e)
	{
		if (Helper.CurrentContextProxyVersion.Major < 15)
		{
			return e;
		}
		SecureStoreServiceException ex = new SecureStoreServiceException(e.Message, e);
		ex.ErrorCode = SecureStoreErrorCode.InvalidUserInput;
		SecureStoreServiceException ex2 = ex;
		return ex2.GetFaultException();
	}

	internal static bool IsUserConfigError(Exception e)
	{
		bool result = false;
		Type type = e.GetType();
		if (type == typeof(FaultException<SecureStoreServiceFault>))
		{
			result = e is FaultException<SecureStoreServiceFault> ex && (ex.Detail.ErrorCode == SecureStoreErrorCode.AccessDenied || ex.Detail.ErrorCode == SecureStoreErrorCode.InvalidUserInput);
		}
		else if (type == typeof(FaultException<SecureStoreServiceTargetApplicationNotFoundFault>))
		{
			result = true;
		}
		else if (type == typeof(FaultException<SecureStoreServiceCredentialsNotFoundFault>))
		{
			result = true;
		}
		return result;
	}
}
