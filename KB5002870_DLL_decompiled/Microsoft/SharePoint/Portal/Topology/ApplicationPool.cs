using System;
using System.Globalization;
using Microsoft.Office.Server.Utilities.Win32;
using Microsoft.Web.Administration;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
internal class ApplicationPool
{
	internal const string DefaultPortalAppPoolName = "MSSharePointPortalAppPool";

	private const string IdentityTypeProperty = "IdentityType";

	private const string UserNameProperty = "UserName";

	private const string PasswordProperty = "Password";

	private const string AutoStartProperty = "AutoStart";

	private const string IdleTimeoutProperty = "IdleTimeout";

	private const string PeriodicRestartTimeProperty = "Time";

	private const string RecyclingElement = "recycling";

	private const string PeriodicRestartElement = "periodicRestart";

	private const string PeriodicRestartScheduleProperty = "schedule";

	private const string PeriodicRestartPrivateMemoryProperty = "PrivateMemory";

	private const string LogEventOnRecycleProperty = "LogEventOnRecycle";

	private const int MD_APP_POOL_RECYCLE_MEMORY = 8;

	private const int MD_APP_POOL_RECYCLE_ISAPI_UNHEALTHY = 16;

	private const int MD_APP_POOL_RECYCLE_ON_DEMAND = 32;

	private const int MD_APP_POOL_RECYCLE_PRIVATE_MEMORY = 128;

	private ServerManager m_ServerManager;

	private ApplicationPool m_ApplicationPool;

	private string applicationPoolName;

	internal bool Exists
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Expected O, but got Unknown
			bool flag = false;
			ServerManager val = new ServerManager();
			try
			{
				return m_ApplicationPool != null && val.ApplicationPools[m_ApplicationPool.Name] != null;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	internal ApplicationPoolIdentityType IdentityType
	{
		get
		{
			ApplicationPoolIdentityType result = ApplicationPoolIdentityType.Undefined;
			IdentityType = (ApplicationPoolIdentityType)((ConfigurationElement)m_ApplicationPool.ProcessModel).GetAttributeValue("IdentityType");
			return result;
		}
		set
		{
			if (!Enum.IsDefined(typeof(ApplicationPoolIdentityType), value))
			{
				throw new ArgumentOutOfRangeException("value");
			}
			if (ApplicationPoolIdentityType.Undefined != value)
			{
				((ConfigurationElement)m_ApplicationPool.ProcessModel).SetAttributeValue("IdentityType", (object)(int)value);
				if (ApplicationPoolIdentityType.Configurable != value)
				{
					((ConfigurationElement)m_ApplicationPool.ProcessModel).SetAttributeValue("UserName", (object)string.Empty);
					((ConfigurationElement)m_ApplicationPool.ProcessModel).SetAttributeValue("Password", (object)string.Empty);
				}
			}
			else
			{
				((ConfigurationElement)m_ApplicationPool.ProcessModel).SetAttributeValue("IdentityType", (object)0);
				((ConfigurationElement)m_ApplicationPool.ProcessModel).SetAttributeValue("UserName", (object)string.Empty);
				((ConfigurationElement)m_ApplicationPool.ProcessModel).SetAttributeValue("Password", (object)string.Empty);
			}
		}
	}

	internal string UserName
	{
		get
		{
			string text = null;
			return (ApplicationPoolIdentityType)((ConfigurationElement)m_ApplicationPool.ProcessModel).GetAttributeValue("IdentityType") switch
			{
				ApplicationPoolIdentityType.LocalSystem => AdvApi.LookupAccountByWellKnownSidType(AdvApi.WELL_KNOWN_SID_TYPE.WinLocalSystemSid), 
				ApplicationPoolIdentityType.LocalService => AdvApi.LookupAccountByWellKnownSidType(AdvApi.WELL_KNOWN_SID_TYPE.WinLocalServiceSid), 
				ApplicationPoolIdentityType.NetworkService => AdvApi.LookupAccountByWellKnownSidType(AdvApi.WELL_KNOWN_SID_TYPE.WinNetworkServiceSid), 
				ApplicationPoolIdentityType.Configurable => (string)((ConfigurationElement)m_ApplicationPool.ProcessModel).GetAttributeValue("UserName"), 
				_ => null, 
			};
		}
		set
		{
			if (value != null)
			{
				((ConfigurationElement)m_ApplicationPool.ProcessModel).SetAttributeValue("IdentityType", (object)ApplicationPoolIdentityType.Configurable);
				((ConfigurationElement)m_ApplicationPool.ProcessModel).SetAttributeValue("UserName", (object)value);
			}
			else
			{
				((ConfigurationElement)m_ApplicationPool.ProcessModel).SetAttributeValue("UserName", (object)string.Empty);
			}
		}
	}

	internal string Password
	{
		get
		{
			string text = null;
			return (string)((ConfigurationElement)m_ApplicationPool.ProcessModel).GetAttributeValue("Password");
		}
		set
		{
			if (value != null)
			{
				((ConfigurationElement)m_ApplicationPool.ProcessModel).SetAttributeValue("Password", (object)value);
			}
			else
			{
				((ConfigurationElement)m_ApplicationPool.ProcessModel).SetAttributeValue("Password", (object)string.Empty);
			}
		}
	}

	internal bool AutoStart
	{
		set
		{
			((ConfigurationElement)m_ApplicationPool).SetAttributeValue("AutoStart", (object)value);
		}
	}

	internal TimeSpan IdleTimeout
	{
		set
		{
			((ConfigurationElement)m_ApplicationPool.ProcessModel).SetAttributeValue("IdleTimeout", (object)value);
		}
	}

	internal TimeSpan PeriodicRestartTime
	{
		set
		{
			((ConfigurationElement)m_ApplicationPool.Recycling.PeriodicRestart).SetAttributeValue("Time", (object)value);
		}
	}

	internal DateTime PeriodicRestartSchedule
	{
		set
		{
			if (DateTime.MinValue != value)
			{
				ConfigurationElement childElement = ((ConfigurationElement)m_ApplicationPool).GetChildElement("recycling");
				ConfigurationElement childElement2 = childElement.GetChildElement("periodicRestart");
				ConfigurationElementCollection collection = childElement2.GetCollection("schedule");
				((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection).Clear();
				ConfigurationElement val = ((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection).CreateElement("add");
				val["value"] = TimeSpan.Parse(value.ToString("HH:mm", DateTimeFormatInfo.InvariantInfo));
				((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection).Add(val);
			}
			else
			{
				((ConfigurationElement)m_ApplicationPool.Recycling.PeriodicRestart).SetAttributeValue("schedule", (object)string.Empty);
			}
		}
	}

	internal int PeriodicRestartPrivateMemory
	{
		set
		{
			if (value < 0)
			{
				((ConfigurationElement)m_ApplicationPool.Recycling.PeriodicRestart).SetAttributeValue("PrivateMemory", (object)0);
			}
			else
			{
				((ConfigurationElement)m_ApplicationPool.Recycling.PeriodicRestart).SetAttributeValue("PrivateMemory", (object)value);
			}
		}
	}

	internal string Name => m_ApplicationPool.Name;

	internal ApplicationPool(string name)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		m_ServerManager = new ServerManager();
		m_ApplicationPool = m_ServerManager.ApplicationPools[name];
		applicationPoolName = name;
	}

	internal void Create(ApplicationPoolIdentityType identityType)
	{
		Create(identityType, null, null);
	}

	internal void Create(string userName, string password)
	{
		Create(ApplicationPoolIdentityType.Configurable, userName, password);
	}

	internal void Create(ApplicationPoolIdentityType identityType, string userName, string password)
	{
		if (ApplicationPoolIdentityType.Undefined == identityType)
		{
			throw new ArgumentOutOfRangeException("identityType");
		}
		if (ApplicationPoolIdentityType.Configurable == identityType)
		{
			if (userName == null)
			{
				throw new ArgumentNullException("userName");
			}
			if (password == null)
			{
				throw new ArgumentNullException("password");
			}
		}
		m_ApplicationPool = m_ServerManager.ApplicationPools.Add(applicationPoolName);
		((ConfigurationElement)m_ApplicationPool.ProcessModel).SetAttributeValue("IdentityType", (object)(int)identityType);
		if (userName != null && password != null)
		{
			((ConfigurationElement)m_ApplicationPool.ProcessModel).SetAttributeValue("UserName", (object)userName);
			((ConfigurationElement)m_ApplicationPool.ProcessModel).SetAttributeValue("Password", (object)password);
		}
		IdleTimeout = TimeSpan.Zero;
		PeriodicRestartTime = TimeSpan.Zero;
		Random random = new Random();
		int minutes = random.Next(60);
		PeriodicRestartSchedule = DateTime.Today.Add(new TimeSpan(1, minutes, 0));
		PeriodicRestartPrivateMemory = 819200;
		((ConfigurationElement)m_ApplicationPool.Recycling).SetAttributeValue("LogEventOnRecycle", (object)184);
		m_ServerManager.CommitChanges();
		m_ApplicationPool = m_ServerManager.ApplicationPools[applicationPoolName];
	}

	internal void Dispose()
	{
		m_ServerManager.Dispose();
	}

	internal void CommitChanges()
	{
		m_ServerManager.CommitChanges();
		m_ApplicationPool = m_ServerManager.ApplicationPools[applicationPoolName];
	}
}
