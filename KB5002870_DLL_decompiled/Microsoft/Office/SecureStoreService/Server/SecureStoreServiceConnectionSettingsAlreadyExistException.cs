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
public class SecureStoreServiceConnectionSettingsAlreadyExistException : SecureStoreConnectionSettingsAlreadyExistException
{
	public SecureStoreServiceConnectionSettingsAlreadyExistException()
	{
	}

	public SecureStoreServiceConnectionSettingsAlreadyExistException(string message)
		: base(message)
	{
	}

	public SecureStoreServiceConnectionSettingsAlreadyExistException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected SecureStoreServiceConnectionSettingsAlreadyExistException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		((SecureStoreConnectionSettingsAlreadyExistException)this).GetObjectData(info, context);
	}

	internal FaultException<SecureStoreServiceConnectionSettingsAlreadyExistFault> GetFaultException()
	{
		SecureStoreServiceConnectionSettingsAlreadyExistFault secureStoreServiceConnectionSettingsAlreadyExistFault = new SecureStoreServiceConnectionSettingsAlreadyExistFault(this);
		return new FaultException<SecureStoreServiceConnectionSettingsAlreadyExistFault>(secureStoreServiceConnectionSettingsAlreadyExistFault, secureStoreServiceConnectionSettingsAlreadyExistFault.Message);
	}
}
