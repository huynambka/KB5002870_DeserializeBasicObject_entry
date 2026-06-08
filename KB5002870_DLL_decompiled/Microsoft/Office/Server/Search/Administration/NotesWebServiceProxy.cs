using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("e2fb2965-9264-41d9-a97e-c923d8e431a5")]
[ServiceBehavior(IncludeExceptionDetailInFaults = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SupportedServiceApplication("e2fb2961-9264-41d9-a97e-c923d8e431a5", "1.0.0.0", typeof(NotesWebApplicationProxy))]
public sealed class NotesWebServiceProxy : SPIisWebServiceProxy, IServiceProxyAdministration
{
	public NotesWebServiceProxy()
	{
	}

	internal NotesWebServiceProxy(string name, SPFarm farm)
		: base(farm)
	{
	}

	public Type[] GetProxyTypes()
	{
		return new Type[1] { typeof(NotesWebApplicationProxy) };
	}

	public SPPersistedTypeDescription GetProxyTypeDescription(Type serviceApplicationProxyType)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		return new SPPersistedTypeDescription(StringResourceManager.GetString(LocStringId.LotusNotesConnectorWebServiceProxyName), StringResourceManager.GetString(LocStringId.LotusNotesConnectorWebServiceProxyDescription));
	}

	public SPServiceApplicationProxy CreateProxy(Type serviceApplicationProxyType, string name, Uri serviceApplicationUri, SPServiceProvisioningContext provisioningContext)
	{
		if (serviceApplicationProxyType != typeof(NotesWebApplicationProxy))
		{
			throw new NotSupportedException();
		}
		return (SPServiceApplicationProxy)(object)new NotesWebApplicationProxy(name, this, serviceApplicationUri);
	}
}
