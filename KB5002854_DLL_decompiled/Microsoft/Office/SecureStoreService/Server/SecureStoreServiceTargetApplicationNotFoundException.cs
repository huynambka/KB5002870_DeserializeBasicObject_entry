using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.SecureStoreService.Server;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SecureStoreServiceTargetApplicationNotFoundException : SecureStoreTargetApplicationNotFoundException
{
	public SecureStoreServiceTargetApplicationNotFoundException()
	{
	}

	public SecureStoreServiceTargetApplicationNotFoundException(string message)
		: base(message)
	{
	}

	public SecureStoreServiceTargetApplicationNotFoundException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	private SecureStoreServiceTargetApplicationNotFoundException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	public SecureStoreServiceTargetApplicationNotFoundException(string message, string targetAppId)
		: base(message, targetAppId)
	{
	}

	internal FaultException<SecureStoreServiceTargetApplicationNotFoundFault> GetFaultException()
	{
		SecureStoreServiceTargetApplicationNotFoundFault secureStoreServiceTargetApplicationNotFoundFault = new SecureStoreServiceTargetApplicationNotFoundFault(this);
		return new FaultException<SecureStoreServiceTargetApplicationNotFoundFault>(secureStoreServiceTargetApplicationNotFoundFault, secureStoreServiceTargetApplicationNotFoundFault.Message);
	}
}
