using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Runtime;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IDataSystemUtility : ISystemUtility
{
	IEntityInstanceEnumerator CreateEntityInstanceDataReader(object rawAdapterEntityStream, SharedEntityState sharedEntityState);
}
