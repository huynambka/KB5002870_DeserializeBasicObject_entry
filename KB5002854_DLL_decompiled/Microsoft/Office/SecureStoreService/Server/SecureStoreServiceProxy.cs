using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.SecureStoreService.Server;

[Guid("A95A4CA4-C6A8-43A5-B9B4-6C2298A103A4")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SupportedServiceApplication("3B4573CC-A89D-458c-8AC1-3447531285CC", "1.0.0.0", typeof(SecureStoreServiceApplicationProxy))]
public sealed class SecureStoreServiceProxy : SPIisWebServiceProxy, IServiceProxyAdministration
{
	public override string TypeName => Resources.ResourceManager.GetString("SharedService_ProxyTypeName");

	public SecureStoreServiceProxy()
	{
	}

	internal SecureStoreServiceProxy(SPFarm farm)
		: this(string.Empty, farm)
	{
	}

	internal SecureStoreServiceProxy(string name, SPFarm farm)
		: base(farm)
	{
		((SPPersistedObject)this).Name = name;
	}

	public IConnectionSettingsUtility GetConnectionSettingsUtility(SPServiceContext context)
	{
		return new ConnectionSettingsUtility(context);
	}

	public ISecureStore GetSecureStore(SPServiceContext context)
	{
		return new SecureStore(context);
	}

	public ISecureStore GetSecureStore(SPServiceContext context, SecureStoreServiceApplicationProxy proxy)
	{
		return new SecureStore(context, proxy);
	}

	public SPServiceApplicationProxy CreateProxy(Type serviceApplicationProxyType, string name, Uri serviceApplicationAddress, SPServiceProvisioningContext provisioningContext)
	{
		//IL_004c: Expected O, but got Unknown
		ArgumentValidator.Validate(serviceApplicationProxyType, "serviceApplicationProxyType");
		ArgumentValidator.Validate(name, "name");
		ArgumentValidator.Validate(serviceApplicationAddress, "serviceApplicationAddress");
		if (serviceApplicationProxyType != typeof(SecureStoreServiceApplicationProxy))
		{
			throw new NotSupportedException();
		}
		SecureStoreServiceApplicationProxy secureStoreServiceApplicationProxy = new SecureStoreServiceApplicationProxy(name, this, serviceApplicationAddress, SPPartitionOptions.UnPartitioned);
		try
		{
			((SPPersistedObject)secureStoreServiceApplicationProxy).Update();
			return (SPServiceApplicationProxy)(object)secureStoreServiceApplicationProxy;
		}
		catch (SPDuplicateObjectException ex)
		{
			SPDuplicateObjectException innerException = ex;
			throw new SecureStoreServiceException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("SharedService_Error_DuplicateSecureStoreApplicationProxyName"), new object[1] { name }), (Exception)(object)innerException);
		}
	}

	public SPPersistedTypeDescription GetProxyTypeDescription(Type serviceApplicationProxyType)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		ArgumentValidator.Validate(serviceApplicationProxyType, "serviceApplicationProxyType");
		if (serviceApplicationProxyType != typeof(SecureStoreServiceApplicationProxy))
		{
			throw new NotSupportedException();
		}
		return new SPPersistedTypeDescription(Resources.ResourceManager.GetString("SharedService_ProxyTypeName"), Resources.ResourceManager.GetString("SharedService_ProxyTypeDescription"));
	}

	public Type[] GetProxyTypes()
	{
		return new Type[1] { typeof(SecureStoreServiceApplicationProxy) };
	}
}
