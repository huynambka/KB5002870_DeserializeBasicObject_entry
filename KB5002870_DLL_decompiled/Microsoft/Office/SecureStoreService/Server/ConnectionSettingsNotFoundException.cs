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
public class ConnectionSettingsNotFoundException : SecureStoreConnectionSettingsNotFoundException
{
	public ConnectionSettingsNotFoundException()
	{
	}

	public ConnectionSettingsNotFoundException(string message)
		: base(message)
	{
	}

	public ConnectionSettingsNotFoundException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected ConnectionSettingsNotFoundException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		((SecureStoreConnectionSettingsNotFoundException)this).GetObjectData(info, context);
	}

	internal FaultException<ConnectionSettingsNotFoundFault> GetFaultException()
	{
		ConnectionSettingsNotFoundFault connectionSettingsNotFoundFault = new ConnectionSettingsNotFoundFault(this);
		return new FaultException<ConnectionSettingsNotFoundFault>(connectionSettingsNotFoundFault, connectionSettingsNotFoundFault.Message);
	}
}
