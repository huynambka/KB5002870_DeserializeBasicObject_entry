using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.ConversionServices;
using Microsoft.Office.ConversionServices.Service;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.TranslationServices;

[Guid("96dedecf-e812-45cf-9073-065ea1027624")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SupportedServiceApplication("ad07fa8a-d276-4218-a962-33cad610561f", "1.0.0.0", typeof(TranslationServiceApplicationProxy))]
public sealed class TranslationServiceProxy : SPIisWebServiceProxy, IServiceProxyAdministration
{
	public override string TypeName => ResourceHelper.GetString(LocStringId.TranslationServiceProxyTypeName);

	public TranslationServiceProxy()
	{
	}

	internal TranslationServiceProxy(string name, SPFarm farm)
		: base(farm)
	{
	}

	public static TranslationServiceApplicationProxy FindProxy(SPFarm farm, string proxyName)
	{
		if ((SPPersistedObject)(object)farm == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("farm");
		}
		if (proxyName == null)
		{
			throw new ArgumentNullException("proxyName");
		}
		Log.TraceTag(4534913u, Log.Category.TimerJob, Log.Level.Info, "TSSCOM: In TranslationServiceProxy.FindProxy(farm, proxyName): farm is '{0}' and proxyName is '{1}'", farm, proxyName);
		TranslationServiceProxy value = ((SPPersistedObjectCollection<SPServiceProxy>)(object)farm.ServiceProxies).GetValue<TranslationServiceProxy>();
		Log.TraceTag(4534914u, Log.Category.TimerJob, Log.Level.Info, "TSSCOM: In TranslationServiceProxy.FindProxy(farm, proxyName): farm.ServiceProxies.GetValue() returned '{0}'", value);
		if (!((SPPersistedObject)(object)value == (SPPersistedObject)null))
		{
			return GetServiceApplicationProxyFromServiceProxyByName(value, proxyName);
		}
		return null;
	}

	public static TranslationServiceApplicationProxy FindProxy(SPFarm farm, Guid proxyId)
	{
		if ((SPPersistedObject)(object)farm == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("farm");
		}
		Log.TraceTag(4534915u, Log.Category.TimerJob, Log.Level.Info, "TSSCOM: In TranslationServiceProxy.FindProxy(farm, proxyId): farm is '{0}' and proxyId is '{1}'", farm, proxyId);
		TranslationServiceProxy value = ((SPPersistedObjectCollection<SPServiceProxy>)(object)farm.ServiceProxies).GetValue<TranslationServiceProxy>();
		Log.TraceTag(4534916u, Log.Category.TimerJob, Log.Level.Info, "TSSCOM: In TranslationServiceProxy.FindProxy(farm, proxyId): farm.ServiceProxies.GetValue() returned '{0}'", value);
		if (!((SPPersistedObject)(object)value == (SPPersistedObject)null))
		{
			return ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)value).ApplicationProxies).GetValue<TranslationServiceApplicationProxy>(proxyId);
		}
		return null;
	}

	private static TranslationServiceApplicationProxy GetServiceApplicationProxyFromServiceProxyByName(TranslationServiceProxy serviceProxy, string proxyName)
	{
		TranslationServiceApplicationProxy translationServiceApplicationProxy = null;
		if ((SPPersistedObject)(object)serviceProxy != (SPPersistedObject)null)
		{
			SPServiceApplicationProxyCollection applicationProxies = ((SPServiceProxy)serviceProxy).ApplicationProxies;
			translationServiceApplicationProxy = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)applicationProxies).GetValue<TranslationServiceApplicationProxy>(proxyName);
			if ((SPPersistedObject)(object)translationServiceApplicationProxy == (SPPersistedObject)null)
			{
				Log.TraceTag(18655393u, Log.Category.TimerJob, Log.Level.Info, "TSSCOM: Failed to find the service application proxy from the service proxy by the name '{0}'", proxyName);
				Log.TraceTag(18655394u, Log.Category.TimerJob, Log.Level.Info, "TSSCOM: The total number of the service application proxies is '{0}'", ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)applicationProxies).Count);
				using IEnumerator<SPServiceApplicationProxy> enumerator = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)applicationProxies).GetEnumerator();
				if (enumerator.MoveNext())
				{
					TranslationServiceApplicationProxy translationServiceApplicationProxy2 = (TranslationServiceApplicationProxy)(object)enumerator.Current;
					translationServiceApplicationProxy = translationServiceApplicationProxy2;
				}
			}
		}
		else
		{
			Log.TraceTag(18655395u, Log.Category.TimerJob, Log.Level.Warning, "TSSCOM: Failed to find the service application proxy from the service proxy by the name '{0}' since the service proxy is null", proxyName);
		}
		return translationServiceApplicationProxy;
	}

	public SPServiceApplicationProxy CreateProxy(Type serviceApplicationProxyType, string name, Uri serviceApplicationUri, SPServiceProvisioningContext provisioningContext)
	{
		if (serviceApplicationProxyType != typeof(TranslationServiceApplicationProxy))
		{
			throw new ArgumentException(ResourceHelper.GetString(LocStringId.ServiceAppProxyTypeNotSupported), "serviceApplicationProxyType");
		}
		if (serviceApplicationUri == null)
		{
			throw new ArgumentNullException("serviceApplicationUri");
		}
		Log.TraceTag(1360006u, Log.Category.ServiceInit, Log.Level.Verbose, "Creating or returning new service application proxy '{0}'", name);
		TranslationServiceApplicationProxy translationServiceApplicationProxy = FindProxy(SPFarm.Local, name);
		if ((SPPersistedObject)(object)translationServiceApplicationProxy != (SPPersistedObject)null)
		{
			Log.TraceTag(1360007u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T} already exists", translationServiceApplicationProxy);
			return (SPServiceApplicationProxy)(object)translationServiceApplicationProxy;
		}
		translationServiceApplicationProxy = ConversionServiceApplicationProxy.Create(name, this, serviceApplicationUri);
		if ((SPPersistedObject)(object)translationServiceApplicationProxy != (SPPersistedObject)null)
		{
			Log.TraceTag(1360008u, Log.Category.ServiceInit, Log.Level.Info, "Created {0:T}", translationServiceApplicationProxy);
		}
		else
		{
			Log.TraceTag(1360009u, Log.Category.ServiceInit, Log.Level.Error, "Failed to create service application proxy '{0}'", name);
		}
		return (SPServiceApplicationProxy)(object)translationServiceApplicationProxy;
	}

	public SPPersistedTypeDescription GetProxyTypeDescription(Type serviceApplicationProxyType)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		if (serviceApplicationProxyType != typeof(TranslationServiceApplicationProxy))
		{
			throw new ArgumentException(ResourceHelper.GetString(LocStringId.ServiceAppProxyTypeNotSupported), "serviceApplicationProxyType");
		}
		return new SPPersistedTypeDescription(ResourceHelper.GetString(LocStringId.ServiceAppProxyTypeName), ResourceHelper.GetString(LocStringId.ServiceAppProxyTypeDescription));
	}

	public Type[] GetProxyTypes()
	{
		return new Type[1] { typeof(TranslationServiceApplicationProxy) };
	}
}
