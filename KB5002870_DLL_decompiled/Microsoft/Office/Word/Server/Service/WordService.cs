using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.ConversionServices;
using Microsoft.Office.ConversionServices.Service;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Health;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Word.Server.Service;

[Guid("04724CFC-FD2B-4FAE-B23F-A2EB1F45B986")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class WordService : SPIisWebService, IServiceAdministration, IFormattable
{
	[Persisted]
	private bool m_healthRulesRegistered;

	public override string TypeName => ResourceHelper.GetString(LocStringId.WordServiceTypeName);

	public override string Description => ResourceHelper.GetString(LocStringId.WordServiceDescription);

	public WordService()
	{
	}

	public WordService(string name, SPFarm farm)
		: base(farm)
	{
		if ((SPPersistedObject)(object)farm != (SPPersistedObject)null)
		{
			Log.TraceTag(1832024181u, Log.Category.ServiceInit, Log.Level.Info, "Creating new service Farm '{0}'", farm);
		}
	}

	public SPServiceApplication CreateApplication(string name, Type serviceApplicationType, SPServiceProvisioningContext provisioningContext)
	{
		if (provisioningContext == null)
		{
			throw new ArgumentNullException("provisioningContext");
		}
		if (serviceApplicationType != typeof(WordServiceApplication))
		{
			throw new ArgumentException(ResourceHelper.GetString(LocStringId.ServiceAppTypeNotSupported), "serviceApplicationType");
		}
		Log.TraceTag(1832024182u, Log.Category.ServiceInit, Log.Level.Verbose, "Creating or returning service application named '{0}'", name);
		WordServiceApplication wordServiceApplication = FindApplication(name, throwIfNotFound: false);
		if ((SPPersistedObject)(object)wordServiceApplication != (SPPersistedObject)null)
		{
			Log.TraceTag(1832024183u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T} already exists", wordServiceApplication);
			return (SPServiceApplication)(object)wordServiceApplication;
		}
		SPDatabaseParameters dbParams = SPDatabaseParameters.CreateParameters(ResourceHelper.GetString(LocStringId.DefaultDatabaseName), (SPDatabaseParameterOptions)1);
		wordServiceApplication = ConversionServiceApplication.Create(name, this, dbParams, provisioningContext.IisWebServiceApplicationPool);
		if ((SPPersistedObject)(object)wordServiceApplication != (SPPersistedObject)null)
		{
			Log.TraceTag(1832024184u, Log.Category.ServiceInit, Log.Level.Info, "Creation of {0:T} succeeded", wordServiceApplication);
		}
		else
		{
			Log.TraceTag(1832024185u, Log.Category.ServiceInit, Log.Level.Error, "Failed to create service appliction '{0}'", name);
		}
		return (SPServiceApplication)(object)wordServiceApplication;
	}

	public SPServiceApplicationProxy CreateProxy(string name, SPServiceApplication serviceApplication, SPServiceProvisioningContext provisioningContext)
	{
		if ((SPPersistedObject)(object)serviceApplication == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("serviceApplication");
		}
		WordServiceApplication wordServiceApplication = serviceApplication as WordServiceApplication;
		if ((SPPersistedObject)(object)wordServiceApplication == (SPPersistedObject)null)
		{
			throw new ArgumentException(ResourceHelper.GetString(LocStringId.ServiceAppTypeNotSupported), "serviceApplication");
		}
		Log.TraceTag(1832024186u, Log.Category.ServiceInit, Log.Level.Verbose, "Creating or returning service application proxy named '{0}' for {1:T}", name, wordServiceApplication);
		WordServiceProxy wordServiceProxy = WordServiceProxy.FindServiceProxy(((SPPersistedObject)serviceApplication).Farm, throwIfNotFound: false);
		if ((SPPersistedObject)(object)wordServiceProxy == (SPPersistedObject)null)
		{
			wordServiceProxy = new WordServiceProxy(string.Empty, ((SPPersistedObject)serviceApplication).Farm);
			((SPPersistedObject)wordServiceProxy).Update();
		}
		Log.TraceTag(1832024368u, Log.Category.ServiceInit, Log.Level.Verbose, "Using {0:T}", wordServiceProxy);
		WordServiceApplicationProxy wordServiceApplicationProxy = wordServiceProxy.FindProxy(name, throwIfNotFound: false);
		if ((SPPersistedObject)(object)wordServiceApplicationProxy != (SPPersistedObject)null)
		{
			Log.TraceTag(1832024369u, Log.Category.ServiceInit, Log.Level.Info, "{0:T} already exists", wordServiceApplicationProxy);
			return (SPServiceApplicationProxy)(object)wordServiceApplicationProxy;
		}
		wordServiceApplicationProxy = ConversionServiceApplicationProxy.Create(name, wordServiceProxy, ((SPIisWebServiceApplication)wordServiceApplication).Uri);
		if ((SPPersistedObject)(object)wordServiceApplicationProxy == (SPPersistedObject)null)
		{
			Log.TraceTag(1832024370u, Log.Category.ServiceInit, Log.Level.Error, "Failed to create service application proxy '{0}'", name);
		}
		else
		{
			Log.TraceTag(1832024371u, Log.Category.ServiceInit, Log.Level.Verbose, "Creation of {0:T} succeeded", wordServiceApplicationProxy);
		}
		return (SPServiceApplicationProxy)(object)wordServiceApplicationProxy;
	}

	public SPPersistedTypeDescription GetApplicationTypeDescription(Type serviceApplicationType)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		if (serviceApplicationType != typeof(WordServiceApplication))
		{
			throw new ArgumentException(ResourceHelper.GetString(LocStringId.ServiceAppTypeNotSupported), "serviceApplicationType");
		}
		return new SPPersistedTypeDescription(ResourceHelper.GetString(LocStringId.DefaultServiceAppName), ResourceHelper.GetString(LocStringId.ServiceAppTypeDescription));
	}

	public Type[] GetApplicationTypes()
	{
		return new Type[1] { typeof(WordServiceApplication) };
	}

	public override SPAdministrationLink GetCreateApplicationLink(Type serviceApplicationType)
	{
		return Helper.GetCreateLink();
	}

	internal static WordService FindService(SPFarm farm, bool throwIfNotFound)
	{
		Log.TraceTag(1832024372u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Finding the {1}", "Service", "Service");
		string errorString;
		WordService wordService = FindServiceCore(farm, out errorString);
		if ((SPPersistedObject)(object)wordService == (SPPersistedObject)null && throwIfNotFound)
		{
			throw new InvalidOperationException(errorString);
		}
		return wordService;
	}

	internal WordServiceApplication FindApplication(string name, bool throwIfNotFound)
	{
		Log.TraceTag(1832024373u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Finding the {1}", this, "App");
		string errorString;
		WordServiceApplication wordServiceApplication = FindApplicationCore(name, out errorString);
		if ((SPPersistedObject)(object)wordServiceApplication == (SPPersistedObject)null && throwIfNotFound)
		{
			throw new InvalidOperationException(errorString);
		}
		return wordServiceApplication;
	}

	internal WordServiceApplication FindApplication(Guid id, bool throwIfNotFound)
	{
		Log.TraceTag(1832024374u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Finding the {1}", this, "App");
		string errorString;
		WordServiceApplication wordServiceApplication = FindApplicationCore(id, out errorString);
		if ((SPPersistedObject)(object)wordServiceApplication == (SPPersistedObject)null && throwIfNotFound)
		{
			throw new InvalidOperationException(errorString);
		}
		return wordServiceApplication;
	}

	internal WordServiceApplication FindApplication(Func<WordServiceApplication, bool> predicate, bool throwIfNotFound)
	{
		Log.TraceTag(1832024375u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Finding the {1}", this, "App");
		string errorString;
		WordServiceApplication wordServiceApplication = FindApplicationCore(predicate, out errorString);
		if ((SPPersistedObject)(object)wordServiceApplication == (SPPersistedObject)null && throwIfNotFound)
		{
			throw new InvalidOperationException(errorString);
		}
		return wordServiceApplication;
	}

	internal static WordService FindServiceCore(SPFarm farm, out string errorString)
	{
		WordService value = ((SPPersistedObjectCollection<SPService>)(object)farm.Services).GetValue<WordService>();
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			errorString = null;
		}
		else
		{
			errorString = ResourceHelper.FormatString(LocStringId.ServiceNotFound_Farm, farm);
		}
		return value;
	}

	internal WordServiceApplication FindApplicationCore(string name, out string errorString)
	{
		WordServiceApplication value = ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)this).Applications).GetValue<WordServiceApplication>(name);
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			errorString = null;
		}
		else
		{
			errorString = ResourceHelper.FormatString(LocStringId.ServiceAppNotFound_Name, name);
		}
		return value;
	}

	internal WordServiceApplication FindApplicationCore(Guid id, out string errorString)
	{
		WordServiceApplication value = ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)this).Applications).GetValue<WordServiceApplication>(id);
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			errorString = null;
		}
		else
		{
			errorString = ResourceHelper.FormatString(LocStringId.ServiceAppNotFound_Id, id);
		}
		return value;
	}

	internal WordServiceApplication FindApplicationCore(Func<WordServiceApplication, bool> predicate, out string errorString)
	{
		if (predicate == null)
		{
			throw new ArgumentNullException("predicate");
		}
		IEnumerable<WordServiceApplication> enumerable = ((IEnumerable)((SPService)this).Applications).OfType<WordServiceApplication>().Where(predicate);
		if (enumerable != null && enumerable.Count() == 1)
		{
			errorString = null;
			return enumerable.First();
		}
		errorString = ResourceHelper.GetString(LocStringId.ServiceAppNotFound);
		return null;
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		return this.ToFixedTraceString(format, "Service", formatProvider);
	}

	internal void RegisterHealthRules()
	{
		if (m_healthRulesRegistered)
		{
			Log.TraceTag(1832024376u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Health analysis rules already registered", this);
		}
		Log.TraceTag(1832024377u, Log.Category.ServiceInit, Log.Level.Info, "{0:T}: Registering health analysis rules", this);
		SPHealthAnalyzer.RegisterRules(Assembly.GetExecutingAssembly());
		m_healthRulesRegistered = true;
		((SPPersistedObject)this).Update();
		Log.TraceTag(1832024417u, Log.Category.ServiceInit, Log.Level.Info, "{0:T}: Health analysis rules registered", this);
	}

	internal void UnregisterHealthRules()
	{
		if (!m_healthRulesRegistered)
		{
			Log.TraceTag(1832024418u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Health analysis rules not registered", this);
			return;
		}
		if (((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)this).Applications).Count > 1)
		{
			Log.TraceTag(1832024419u, Log.Category.ServiceInit, Log.Level.Verbose, "{0:T}: Not unregistering health analysis rules because there is more than one service app in the service", this);
			return;
		}
		Log.TraceTag(1832024420u, Log.Category.ServiceInit, Log.Level.Info, "{0:T}: Unregistering health analysis rules", this);
		SPHealthAnalyzer.UnregisterRules(Assembly.GetExecutingAssembly());
		m_healthRulesRegistered = false;
		((SPPersistedObject)this).Update();
		Log.TraceTag(1832024421u, Log.Category.ServiceInit, Log.Level.Info, "{0:T}: Health analysis rules unregistered", this);
	}
}
