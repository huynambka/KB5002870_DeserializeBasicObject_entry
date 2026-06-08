using System;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.PowerPoint.Resources;
using Microsoft.Office.Web.Common;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.PowerPoint.Administration;

[Guid("F608D7E6-E92B-4652-AD25-0F173A48E136")]
internal sealed class PowerPointConversionService : SPIisWebService, IServiceAdministration
{
	public static PowerPointConversionService Local
	{
		get
		{
			PowerPointConversionService result = null;
			SPFarm local = SPFarm.Local;
			if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
			{
				result = local.GetObject(string.Empty, ((SPPersistedObject)local).Id, typeof(PowerPointConversionService)) as PowerPointConversionService;
			}
			return result;
		}
	}

	public override string TypeName => ResourceManager.GetString("PowerPointConversionServiceTypeName");

	public override string Description => ResourceManager.GetString("PowerPointConversionServiceDescription");

	public PowerPointConversionService()
	{
	}

	public PowerPointConversionService(SPFarm farm)
		: base(farm)
	{
	}

	public PowerPointConversionService(string name, SPFarm farm)
		: base(farm)
	{
	}

	public Type[] GetApplicationTypes()
	{
		return new Type[1] { typeof(PowerPointConversionServiceApplication) };
	}

	public SPPersistedTypeDescription GetApplicationTypeDescription(Type serviceApplicationType)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		if (serviceApplicationType != typeof(PowerPointConversionServiceApplication))
		{
			throw new NotSupportedException("The PowerPoint Conversion service only supports PowerPoint Conversion service applications");
		}
		return new SPPersistedTypeDescription(ResourceManager.GetString("PowerPointConversionServiceApplicationName"), ResourceManager.GetString("PowerPointConversionServiceApplicationDescription"));
	}

	public SPServiceApplication CreateApplication(string name, Type serviceApplicationType, SPServiceProvisioningContext provisioningContext)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		if (serviceApplicationType != typeof(PowerPointConversionServiceApplication))
		{
			throw new NotSupportedException("The PowerPoint Conversion service only supports PowerPoint Conversion service applications");
		}
		if (provisioningContext == null)
		{
			throw new ArgumentNullException("provisioningContext");
		}
		SPIisWebServiceApplicationPool iisWebServiceApplicationPool = provisioningContext.IisWebServiceApplicationPool;
		if ((SPPersistedObject)(object)iisWebServiceApplicationPool == (SPPersistedObject)null)
		{
			throw new ArgumentException("A valid application pool is required", "provisioningContext");
		}
		PowerPointConversionServiceApplication powerPointConversionServiceApplication = ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)this).Applications).GetValue<PowerPointConversionServiceApplication>(name);
		if ((SPPersistedObject)(object)powerPointConversionServiceApplication == (SPPersistedObject)null)
		{
			Log.TraceTag(598946u, (LogCategory)722, Log.Level.Info, "Creating a new PowerPointConversionServiceApplication, {0}, in application pool {1}", name, iisWebServiceApplicationPool.Name);
			powerPointConversionServiceApplication = PowerPointConversionServiceApplication.Create(name, this, iisWebServiceApplicationPool);
		}
		return (SPServiceApplication)(object)powerPointConversionServiceApplication;
	}

	public SPServiceApplicationProxy CreateProxy(string name, SPServiceApplication serviceApplication, SPServiceProvisioningContext provisioningContext)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		if ((SPPersistedObject)(object)serviceApplication == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("serviceApplication");
		}
		PowerPointConversionServiceApplication powerPointConversionServiceApplication = (PowerPointConversionServiceApplication)(object)serviceApplication;
		PowerPointConversionServiceProxy powerPointConversionServiceProxy = ((SPPersistedObject)this).Farm.GetObject(string.Empty, ((SPPersistedObject)((SPPersistedObject)this).Farm).Id, typeof(PowerPointConversionServiceProxy)) as PowerPointConversionServiceProxy;
		if ((SPPersistedObject)(object)powerPointConversionServiceProxy == (SPPersistedObject)null)
		{
			throw new InvalidOperationException("PowerPoint Conversion service proxy not found");
		}
		PowerPointConversionServiceApplicationProxy powerPointConversionServiceApplicationProxy = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)powerPointConversionServiceProxy).ApplicationProxies).GetValue<PowerPointConversionServiceApplicationProxy>(name);
		if ((SPPersistedObject)(object)powerPointConversionServiceApplicationProxy == (SPPersistedObject)null)
		{
			Log.TraceTag(598947u, (LogCategory)722, Log.Level.Info, "Creating a new PowerPointConversionServiceApplicationProxy, {0}, for application {1}", name, ((SPPersistedObject)powerPointConversionServiceApplication).Name);
			powerPointConversionServiceApplicationProxy = PowerPointConversionServiceApplicationProxy.Create(name, powerPointConversionServiceProxy, powerPointConversionServiceApplication);
		}
		return (SPServiceApplicationProxy)(object)powerPointConversionServiceApplicationProxy;
	}

	public override SPAdministrationLink GetCreateApplicationLink(Type serviceApplicationType)
	{
		if (serviceApplicationType != typeof(PowerPointConversionServiceApplication))
		{
			throw new NotSupportedException("The PowerPoint Conversion service only supports PowerPoint Conversion service applications");
		}
		return null;
	}
}
