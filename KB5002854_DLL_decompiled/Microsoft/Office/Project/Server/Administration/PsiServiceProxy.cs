using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.Server.Administration;

[Guid("47D8ADB6-AC49-4997-9DF7-7AEA3293FF92")]
[SupportedServiceApplication("5548BADA-C9C8-4F7E-8708-8E347154E16A", "1.0.0.0", typeof(PsiServiceApplicationProxy))]
public sealed class PsiServiceProxy : SPIisWebServiceProxy, IServiceProxyAdministration
{
	public static string GetDefaultProxyName(string serviceAppName)
	{
		return PrjAdminResourceManager.GetLocalizedString("PsiServiceAppProxy_defaultproxyname", serviceAppName);
	}

	public PsiServiceProxy()
	{
	}

	internal PsiServiceProxy(SPFarm farm)
		: base(farm)
	{
	}

	internal PsiServiceProxy(string name, SPFarm farm)
		: base(farm)
	{
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public Type[] GetProxyTypes()
	{
		return new Type[1] { typeof(PsiServiceApplicationProxy) };
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public SPPersistedTypeDescription GetProxyTypeDescription(Type serviceApplicationProxyType)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		return new SPPersistedTypeDescription(PrjAdminResourceManager.GetLocalizedString("PsiServiceAppProxy_TypeName"), PrjAdminResourceManager.GetLocalizedString("PsiServiceAppProxy_TypeDescription"));
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public SPServiceApplicationProxy CreateProxy(Type serviceApplicationProxyType, string name, Uri serviceApplicationUri, SPServiceProvisioningContext provisioningContext)
	{
		if (serviceApplicationProxyType != typeof(PsiServiceApplicationProxy))
		{
			throw new NotSupportedException();
		}
		PsiServiceProxy psiServiceProxy = (PsiServiceProxy)(object)((SPPersistedObject)this).Farm.GetObject(string.Empty, ((SPPersistedObject)((SPPersistedObject)this).Farm).Id, typeof(PsiServiceProxy));
		if ((SPPersistedObject)null == (SPPersistedObject)(object)psiServiceProxy)
		{
			psiServiceProxy = new PsiServiceProxy(((SPPersistedObject)this).Farm);
			((SPPersistedObject)psiServiceProxy).Update(true);
		}
		PsiServiceApplicationProxy psiServiceApplicationProxy = null;
		psiServiceApplicationProxy = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)psiServiceProxy).ApplicationProxies).GetValue<PsiServiceApplicationProxy>(name);
		if ((SPPersistedObject)(object)psiServiceApplicationProxy == (SPPersistedObject)null)
		{
			psiServiceApplicationProxy = new PsiServiceApplicationProxy(name, this, serviceApplicationUri);
		}
		else
		{
			ULS.SendTraceTag(1634153584u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "{0} service application proxy already exists. Not creating new one.", name);
		}
		return (SPServiceApplicationProxy)(object)psiServiceApplicationProxy;
	}

	internal PsiServiceApplicationProxy GetProxyById(Guid id)
	{
		return ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)this).ApplicationProxies).GetValue<PsiServiceApplicationProxy>(id);
	}

	internal PsiServiceApplicationProxy GetProxyByName(string name)
	{
		return ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)this).ApplicationProxies).GetValue<PsiServiceApplicationProxy>(name);
	}
}
