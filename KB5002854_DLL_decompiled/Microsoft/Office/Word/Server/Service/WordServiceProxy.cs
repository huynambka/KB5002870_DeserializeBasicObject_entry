using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.ConversionServices;
using Microsoft.Office.ConversionServices.Service;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Word.Server.Service;

[Guid("C089088D-9820-4D03-83EF-12C77CEEBC7D")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SupportedServiceApplication("A6F8A2FD-E074-4D54-A5AB-70CD9791B22D", "1.0.0.0", typeof(WordServiceApplicationProxy))]
public sealed class WordServiceProxy : SPIisWebServiceProxy, IServiceProxyAdministration, IFormattable
{
	public override string TypeName => ResourceHelper.GetString(LocStringId.WordServiceProxyTypeName);

	public WordServiceProxy()
	{
	}

	internal WordServiceProxy(string name, SPFarm farm)
		: base(farm)
	{
		Log.TraceTag(1832024426u, Log.Category.ServiceInit, Log.Level.Info, "Creating new service proxy on Farm '{0}'", ((SPPersistedObject)farm).Name);
	}

	public SPServiceApplicationProxy CreateProxy(Type serviceApplicationProxyType, string name, Uri serviceApplicationUri, SPServiceProvisioningContext provisioningContext)
	{
		if (serviceApplicationProxyType != typeof(WordServiceApplicationProxy))
		{
			throw new ArgumentException(ResourceHelper.GetString(LocStringId.ServiceAppProxyTypeNotSupported), "serviceApplicationProxyType");
		}
		if (serviceApplicationUri == null)
		{
			throw new ArgumentNullException("serviceApplicationUri");
		}
		Log.TraceTag(1832024427u, Log.Category.ServiceInit, Log.Level.Verbose, "Creating or returning new service application proxy '{0}'", name);
		WordServiceApplicationProxy wordServiceApplicationProxy = FindProxy(name, throwIfNotFound: false);
		if ((SPPersistedObject)(object)wordServiceApplicationProxy != (SPPersistedObject)null)
		{
			Log.TraceTag(1832024428u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T} already exists", wordServiceApplicationProxy);
			return (SPServiceApplicationProxy)(object)wordServiceApplicationProxy;
		}
		wordServiceApplicationProxy = ConversionServiceApplicationProxy.Create(name, this, serviceApplicationUri);
		if ((SPPersistedObject)(object)wordServiceApplicationProxy != (SPPersistedObject)null)
		{
			Log.TraceTag(1832024429u, Log.Category.ServiceInit, Log.Level.Info, "Created {0:T}", wordServiceApplicationProxy);
		}
		else
		{
			Log.TraceTag(1832024430u, Log.Category.ServiceInit, Log.Level.Error, "Failed to create service application proxy '{0}'", name);
		}
		return (SPServiceApplicationProxy)(object)wordServiceApplicationProxy;
	}

	public SPPersistedTypeDescription GetProxyTypeDescription(Type serviceApplicationProxyType)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		if (serviceApplicationProxyType != typeof(WordServiceApplicationProxy))
		{
			throw new ArgumentException(ResourceHelper.GetString(LocStringId.ServiceAppProxyTypeNotSupported), "serviceApplicationProxyType");
		}
		return new SPPersistedTypeDescription(ResourceHelper.GetString(LocStringId.ServiceAppProxyTypeName), ResourceHelper.GetString(LocStringId.ServiceAppProxyTypeDescription));
	}

	public Type[] GetProxyTypes()
	{
		return new Type[1] { typeof(WordServiceApplicationProxy) };
	}

	internal static WordServiceProxy FindServiceProxy(SPFarm farm, bool throwIfNotFound)
	{
		Log.TraceTag(1832024431u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Finding the {1}", "Proxy", "Proxy");
		string errorString;
		WordServiceProxy wordServiceProxy = FindServiceProxyCore(farm, out errorString);
		if ((SPPersistedObject)(object)wordServiceProxy == (SPPersistedObject)null && throwIfNotFound)
		{
			throw new InvalidOperationException(errorString);
		}
		return wordServiceProxy;
	}

	internal WordServiceApplicationProxy FindProxy(string name, bool throwIfNotFound)
	{
		Log.TraceTag(1832024432u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Finding the {1}", this, "Proxy");
		string errorString;
		WordServiceApplicationProxy wordServiceApplicationProxy = FindProxyCore(name, out errorString);
		if ((SPPersistedObject)(object)wordServiceApplicationProxy == (SPPersistedObject)null && throwIfNotFound)
		{
			throw new InvalidOperationException(errorString);
		}
		return wordServiceApplicationProxy;
	}

	internal WordServiceApplicationProxy FindProxy(Guid id, bool throwIfNotFound)
	{
		Log.TraceTag(1832024433u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Finding the {1}", this, "Proxy");
		string errorString;
		WordServiceApplicationProxy wordServiceApplicationProxy = FindProxyCore(id, out errorString);
		if ((SPPersistedObject)(object)wordServiceApplicationProxy == (SPPersistedObject)null && throwIfNotFound)
		{
			throw new InvalidOperationException(errorString);
		}
		return wordServiceApplicationProxy;
	}

	internal static WordServiceProxy FindServiceProxyCore(SPFarm farm, out string errorString)
	{
		WordServiceProxy value = ((SPPersistedObjectCollection<SPServiceProxy>)(object)farm.ServiceProxies).GetValue<WordServiceProxy>();
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			errorString = null;
		}
		else
		{
			errorString = ResourceHelper.FormatString(LocStringId.ServiceProxyNotFound_Farm, farm);
		}
		return value;
	}

	internal WordServiceApplicationProxy FindProxyCore(string name, out string errorString)
	{
		WordServiceApplicationProxy value = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)this).ApplicationProxies).GetValue<WordServiceApplicationProxy>(name);
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			errorString = null;
		}
		else
		{
			errorString = ResourceHelper.FormatString(LocStringId.ServiceAppProxyNotFound_Name, name);
		}
		return value;
	}

	internal WordServiceApplicationProxy FindProxyCore(Guid id, out string errorString)
	{
		WordServiceApplicationProxy value = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)this).ApplicationProxies).GetValue<WordServiceApplicationProxy>(id);
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			errorString = null;
		}
		else
		{
			errorString = ResourceHelper.FormatString(LocStringId.ServiceAppProxyNotFound_Id, id);
		}
		return value;
	}

	public override SPAdministrationLink GetCreateProxyLink(Type serviceApplicationProxyType)
	{
		return null;
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		return this.ToFixedTraceString(format, "Proxy", formatProvider);
	}
}
