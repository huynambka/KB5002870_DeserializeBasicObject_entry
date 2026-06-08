using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPServiceProvisioningContext
{
	private const string DefaultApplicationPoolName = "SharePoint Web Services Default";

	private SPProcessAccount m_ApplicationProcessAccount;

	private SPIisWebServiceApplicationPool m_ApplicationPool;

	internal static SPIisWebServiceApplicationPool DefaultIisWebServiceApplicationPool
	{
		get
		{
			SPFarm local = SPFarm.Local;
			if (null == local)
			{
				return null;
			}
			return SPIisWebServiceApplicationPool.GetInstance(local, "SharePoint Web Services Default");
		}
	}

	public SPProcessAccount ApplicationProcessAccount => m_ApplicationProcessAccount;

	public SPIisWebServiceApplicationPool IisWebServiceApplicationPool => m_ApplicationPool;

	private SPServiceProvisioningContext(SPProcessAccount applicationProcessAccount, SPIisWebServiceApplicationPool applicationPool)
	{
		if (applicationProcessAccount == null)
		{
			throw new ArgumentNullException("applicationProcessAccount");
		}
		if (null == applicationPool)
		{
			throw new ArgumentNullException("applicationPool");
		}
		m_ApplicationProcessAccount = applicationProcessAccount;
		m_ApplicationPool = applicationPool;
	}

	internal static SPServiceProvisioningContext EnsureDefault()
	{
		SPFarm local = SPFarm.Local;
		if (null == local)
		{
			return null;
		}
		return EnsureContext(local.DefaultServiceAccount);
	}

	internal static SPServiceProvisioningContext EnsureContext(SPProcessAccount applicationProcessAccount, SPAdminConfigServicesJob adminConfigServicesJob)
	{
		if (null == adminConfigServicesJob)
		{
			throw new ArgumentNullException("adminConfigServicesJob");
		}
		return EnsureContext(applicationProcessAccount);
	}

	private static SPServiceProvisioningContext EnsureContext(SPProcessAccount applicationProcessAccount)
	{
		SPFarm local = SPFarm.Local;
		if (null == local)
		{
			return null;
		}
		SPIisWebServiceApplicationPool sPIisWebServiceApplicationPool = DefaultIisWebServiceApplicationPool;
		if (null == sPIisWebServiceApplicationPool)
		{
			if (applicationProcessAccount == null)
			{
				throw new ArgumentNullException("applicationProcessAccount");
			}
			sPIisWebServiceApplicationPool = SPIisWebServiceApplicationPool.Create(local, "SharePoint Web Services Default", applicationProcessAccount);
			sPIisWebServiceApplicationPool.Update(ensure: true);
		}
		return new SPServiceProvisioningContext(applicationProcessAccount, sPIisWebServiceApplicationPool);
	}
}
