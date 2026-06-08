using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.AppManagement;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class AppManagementServiceException : Exception
{
	public AppManagementServiceException()
	{
	}

	public AppManagementServiceException(string message)
		: base(message)
	{
	}

	public AppManagementServiceException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected AppManagementServiceException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
	}

	internal FaultException<AppManagementServiceFault> GetFaultException()
	{
		AppManagementServiceFault appManagementServiceFault = new AppManagementServiceFault(this);
		return new FaultException<AppManagementServiceFault>(appManagementServiceFault, appManagementServiceFault.Message);
	}
}
