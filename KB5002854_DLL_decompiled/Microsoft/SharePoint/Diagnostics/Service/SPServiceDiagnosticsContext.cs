using System.Collections;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics.Service;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPServiceDiagnosticsContext : IExtension<OperationContext>
{
	private Hashtable m_Items = new Hashtable();

	public IDictionary Items => m_Items;

	public void ServiceDiagnosticsContext()
	{
	}

	void IExtension<OperationContext>.Attach(OperationContext owner)
	{
	}

	void IExtension<OperationContext>.Detach(OperationContext owner)
	{
	}
}
