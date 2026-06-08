using System;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ServiceContract]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ITopologyWebServiceApplication
{
	[FaultContract(typeof(SPTopologyWebServiceApplicationFault))]
	[OperationContract]
	ReadOnlyCollection<Uri> GetEndPoints(Guid serviceId);

	[FaultContract(typeof(SPTopologyWebServiceApplicationFault))]
	[OperationContract]
	ReadOnlyCollection<SPSharedServiceApplicationInfo> EnumerateSharedServiceApplications();
}
