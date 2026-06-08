using System;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02000B27 RID: 2855
	[ServiceContract]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public interface ITopologyWebServiceApplication
	{
		// Token: 0x06007A54 RID: 31316
		[OperationContract]
		[FaultContract(typeof(SPTopologyWebServiceApplicationFault))]
		ReadOnlyCollection<Uri> GetEndPoints(Guid serviceId);

		// Token: 0x06007A55 RID: 31317
		[FaultContract(typeof(SPTopologyWebServiceApplicationFault))]
		[OperationContract]
		ReadOnlyCollection<SPSharedServiceApplicationInfo> EnumerateSharedServiceApplications();
	}
}
