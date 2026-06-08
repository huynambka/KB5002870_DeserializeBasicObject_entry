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
public sealed class SecureStoreServiceCredentialsNotFoundException : SecureStoreCredentialsNotFoundException
{
	public SecureStoreServiceCredentialsNotFoundException()
	{
	}

	public SecureStoreServiceCredentialsNotFoundException(string message)
		: base(message)
	{
	}

	public SecureStoreServiceCredentialsNotFoundException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	public SecureStoreServiceCredentialsNotFoundException(string message, string targetAppId, Uri url)
		: base(message, targetAppId, url)
	{
	}

	private SecureStoreServiceCredentialsNotFoundException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		((SecureStoreCredentialsNotFoundException)this).GetObjectData(info, context);
	}

	internal FaultException<SecureStoreServiceCredentialsNotFoundFault> GetFaultException()
	{
		SecureStoreServiceCredentialsNotFoundFault secureStoreServiceCredentialsNotFoundFault = new SecureStoreServiceCredentialsNotFoundFault(this);
		return new FaultException<SecureStoreServiceCredentialsNotFoundFault>(secureStoreServiceCredentialsNotFoundFault, secureStoreServiceCredentialsNotFoundFault.Message);
	}
}
