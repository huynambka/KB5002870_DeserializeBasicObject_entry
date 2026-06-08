using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.PowerPoint.Resources;
using Microsoft.Office.Web.Common;
using Microsoft.Office.Web.Environment.OfficeServer;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.PowerPoint.Administration;

[Guid("2C8E2339-3BB4-4C19-8021-16B4FDD34849")]
[IisWebServiceApplicationBackupBehavior]
internal sealed class PowerPointConversionServiceApplication : SPIisWebServiceApplication
{
	private const string c_CachePath = "LOCALCACHESTOREDIRECTORY";

	private const string c_CacheExpirationPeriodInMilliSeconds = "EXPIREDOCUMENTSFROMBACKENDCACHETIME";

	private const string c_WorkerProcessCount = "POWERPOINTSERVERACTIVEINSTANCECOUNT";

	private const string c_WorkerKeepAliveTimeoutInMilliSeconds = "POWERPOINTSERVERKEEPALIVETIMEOUTINMILLISECONDS";

	private const string c_WorkerTimeoutInMlliSeconds = "POWERPOINTSERVERWORKERTIMEOUTINMILLISECONDS";

	private const string c_MaximumConversionsPerWorker = "POWERPOINTSERVERRECYCLETHRESHOLD";

	[Persisted]
	private Dictionary<string, object> m_settings;

	public static PowerPointConversionServiceApplication Current => (PowerPointConversionServiceApplication)(object)SPIisWebServiceApplication.Current;

	protected override string InstallPath => SPUtility.GetCurrentGenericSetupPath("WebServices\\PowerPointConversion");

	protected override string VirtualPath => "conversion.svc";

	public override Guid ApplicationClassId => new Guid("030C2E59-1125-4043-A033-BC2555554CE4");

	public override Version ApplicationVersion => new Version("1.0.0.0");

	public override string TypeName => ResourceManager.GetString("PowerPointConversionServiceApplicationName");

	public override bool Shared
	{
		get
		{
			return false;
		}
		set
		{
			throw new NotImplementedException("PowerPointConversionServiceApplication does not support sharing");
		}
	}

	protected override string DefaultEndpointName => "fast";

	public string CachePath => (string)m_settings["LOCALCACHESTOREDIRECTORY"];

	public uint CacheExpirationPeriodInSeconds
	{
		get
		{
			return (uint)m_settings["EXPIREDOCUMENTSFROMBACKENDCACHETIME"] / 1000;
		}
		set
		{
			m_settings["EXPIREDOCUMENTSFROMBACKENDCACHETIME"] = checked(value * 1000);
		}
	}

	public uint WorkerProcessCount
	{
		get
		{
			return (uint)m_settings["POWERPOINTSERVERACTIVEINSTANCECOUNT"];
		}
		set
		{
			m_settings["POWERPOINTSERVERACTIVEINSTANCECOUNT"] = value;
		}
	}

	public uint WorkerKeepAliveTimeoutInSeconds
	{
		get
		{
			return (uint)m_settings["POWERPOINTSERVERKEEPALIVETIMEOUTINMILLISECONDS"] / 1000;
		}
		set
		{
			m_settings["POWERPOINTSERVERKEEPALIVETIMEOUTINMILLISECONDS"] = checked(value * 1000);
		}
	}

	public uint WorkerTimeoutInSeconds
	{
		get
		{
			return (uint)m_settings["POWERPOINTSERVERWORKERTIMEOUTINMILLISECONDS"] / 1000;
		}
		set
		{
			m_settings["POWERPOINTSERVERWORKERTIMEOUTINMILLISECONDS"] = checked(value * 1000);
		}
	}

	public uint MaximumConversionsPerWorker
	{
		get
		{
			return (uint)m_settings["POWERPOINTSERVERRECYCLETHRESHOLD"];
		}
		set
		{
			m_settings["POWERPOINTSERVERRECYCLETHRESHOLD"] = value;
		}
	}

	public PowerPointConversionServiceApplication()
	{
	}

	private PowerPointConversionServiceApplication(string name, PowerPointConversionService service, SPIisWebServiceApplicationPool applicationPool, string cacheBasePath)
		: base(name, (SPIisWebService)(object)service, applicationPool)
	{
		InitializeSettings(cacheBasePath);
	}

	public override void Provision()
	{
		Log.TraceTag(598976u, (LogCategory)722, Log.Level.Info, "Provisioning PowerPointConversionServiceApplication {0}", ((SPPersistedObject)this).Name);
		((SPIisWebServiceApplication)this).Provision();
		Log.TraceTag(598977u, (LogCategory)722, Log.Level.Info, "Successfully provisioned PowerPointConversionServiceApplication {0}", ((SPPersistedObject)this).Name);
	}

	public bool TryGetValue<T>(string name, out T value)
	{
		value = default(T);
		object value2 = null;
		if (m_settings.TryGetValue(name, out value2) && value2 is T)
		{
			value = (T)value2;
			return true;
		}
		return false;
	}

	public static PowerPointConversionServiceApplication CreateLocal(string name, SPIisWebServiceApplicationPool applicationPool)
	{
		PowerPointConversionService local = PowerPointConversionService.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			throw new InvalidOperationException("Local PowerPointWebService not found");
		}
		return Create(name, local, applicationPool);
	}

	public static PowerPointConversionServiceApplication Create(string name, PowerPointConversionService service, SPIisWebServiceApplicationPool applicationPool)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		if ((SPPersistedObject)(object)service == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("service");
		}
		if ((SPPersistedObject)(object)applicationPool == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("applicationPool");
		}
		Log.TraceTag(598978u, (LogCategory)722, Log.Level.Info, "Creating PowerPointConversionServiceApplication {0} in application pool {1}", name, applicationPool.Name);
		string message = null;
		if (!ValidateName(name, service, out message))
		{
			throw new ArgumentException("The specified name is not valid", "name");
		}
		string cacheBasePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Microsoft\\SharePoint\\PowerPointConversion", Guid.NewGuid().ToString());
		PowerPointConversionServiceApplication powerPointConversionServiceApplication = new PowerPointConversionServiceApplication(name, service, applicationPool, cacheBasePath);
		((SPPersistedObject)powerPointConversionServiceApplication).Update();
		((SPIisWebServiceApplication)powerPointConversionServiceApplication).AddServiceEndpoint("fast", (SPIisWebServiceBindingType)1, "fast");
		((SPIisWebServiceApplication)powerPointConversionServiceApplication).AddServiceEndpoint("secure", (SPIisWebServiceBindingType)2, "secure");
		Log.TraceTag(598979u, (LogCategory)722, Log.Level.Info, "Created PowerPointConversionServiceApplication {0} in application pool {1}", name, applicationPool.Name);
		return powerPointConversionServiceApplication;
	}

	public static bool ValidateName(string name, PowerPointConversionService service, out string message)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		if ((SPPersistedObject)(object)service == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("service");
		}
		bool result = true;
		message = null;
		if ((SPPersistedObject)(object)((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)service).Applications).GetValue<PowerPointConversionServiceApplication>(name) != (SPPersistedObject)null)
		{
			message = ResourceManager.GetString("NameIsNotUnique", name);
			result = false;
		}
		return result;
	}

	private void AddDefaultValueOfSetting(string name)
	{
		name = name.ToUpperInvariant();
		m_settings.Add(name, DefaultOfficeServerSettings.SettingsDictionary[name].Value);
	}

	private void InitializeSettings(string cachePath)
	{
		m_settings = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
		m_settings.Add("LOCALCACHESTOREDIRECTORY", cachePath);
		m_settings.Add("EXPIREDOCUMENTSFROMBACKENDCACHETIME", 600000u);
		m_settings.Add("POWERPOINTSERVERACTIVEINSTANCECOUNT", 3u);
		m_settings.Add("POWERPOINTSERVERKEEPALIVETIMEOUTINMILLISECONDS", 120000u);
		m_settings.Add("POWERPOINTSERVERWORKERTIMEOUTINMILLISECONDS", 300000u);
		m_settings.Add("POWERPOINTSERVERRECYCLETHRESHOLD", 5u);
	}
}
