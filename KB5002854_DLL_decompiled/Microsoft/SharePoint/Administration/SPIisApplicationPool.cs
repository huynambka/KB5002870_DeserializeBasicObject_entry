using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.Web.Administration;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPIisApplicationPool : SPMetabaseObject
{
	public enum SPIisApplicationPoolState
	{
		Starting = 1,
		Started,
		Stopping,
		Stopped
	}

	internal static char[] s_IllegalApplicationPoolNameCharacters = new char[17]
	{
		'\\', '/', ':', '=', '"', '|', '<', '>', '*', '?',
		']', '[', '+', ';', ',', '@', '&'
	};

	private ApplicationPool m_ApplicationPool;

	public override bool Exists
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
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

	public override string Name => m_ApplicationPool.Name;

	public PipelineMode ManagedPipelineMode
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected I4, but got Unknown
			return (PipelineMode)m_ApplicationPool.ManagedPipelineMode;
		}
		set
		{
			((ConfigurationElement)m_ApplicationPool).SetAttributeValue("ManagedPipelineMode", (object)(int)value);
		}
	}

	public bool PingingEnabled
	{
		get
		{
			return m_ApplicationPool.ProcessModel.PingingEnabled;
		}
		set
		{
			m_ApplicationPool.ProcessModel.PingingEnabled = value;
		}
	}

	public int PeriodicRestartMemory
	{
		get
		{
			return (int)m_ApplicationPool.Recycling.PeriodicRestart.Memory;
		}
		set
		{
			m_ApplicationPool.Recycling.PeriodicRestart.Memory = value;
		}
	}

	public int PeriodicRestartPrivateMemory
	{
		get
		{
			return (int)m_ApplicationPool.Recycling.PeriodicRestart.PrivateMemory;
		}
		set
		{
			m_ApplicationPool.Recycling.PeriodicRestart.PrivateMemory = value;
		}
	}

	public int RapidFailProtectionMaxCrashes
	{
		get
		{
			return (int)m_ApplicationPool.Failure.RapidFailProtectionMaxCrashes;
		}
		set
		{
			m_ApplicationPool.Failure.RapidFailProtectionMaxCrashes = value;
		}
	}

	protected override string SchemaClassName => SPConstants.IisApplicationPoolSchemaClassName;

	public IdentityType CurrentIdentityType
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected I4, but got Unknown
			return (IdentityType)m_ApplicationPool.ProcessModel.IdentityType;
		}
		set
		{
			if (value == IdentityType.LocalSystem)
			{
				throw new ArgumentException(SPResource.GetString("LocalSystemCannotBeApplicationPoolAccount"));
			}
			m_ApplicationPool.ProcessModel.IdentityType = (ProcessModelIdentityType)value;
		}
	}

	public SPIisApplicationPoolState State
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected I4, but got Unknown
			ObjectState state = m_ApplicationPool.State;
			return (int)state switch
			{
				0 => SPIisApplicationPoolState.Starting, 
				1 => SPIisApplicationPoolState.Started, 
				2 => SPIisApplicationPoolState.Stopping, 
				3 => SPIisApplicationPoolState.Stopped, 
				_ => throw new ArgumentOutOfRangeException(), 
			};
		}
	}

	public string Username
	{
		get
		{
			return m_ApplicationPool.ProcessModel.UserName;
		}
		set
		{
			m_ApplicationPool.ProcessModel.UserName = value;
		}
	}

	public SecureString Password
	{
		get
		{
			return SPSecureString.FromString(m_ApplicationPool.ProcessModel.Password);
		}
		set
		{
			m_ApplicationPool.ProcessModel.Password = SPSecureString.ToString(value);
		}
	}

	public TimeSpan IdleTimeout
	{
		set
		{
			m_ApplicationPool.ProcessModel.IdleTimeout = value;
		}
	}

	public bool LogEventOnRecycle
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Invalid comparison between Unknown and I4
			return (int)m_ApplicationPool.Recycling.LogEventOnRecycle == 255;
		}
		set
		{
			if (value)
			{
				((ConfigurationElement)m_ApplicationPool.Recycling).SetAttributeValue("LogEventOnRecycle", (object)255);
			}
			else
			{
				((ConfigurationElement)m_ApplicationPool.Recycling).SetAttributeValue("LogEventOnRecycle", (object)0);
			}
		}
	}

	public uint PeriodicRestartTime
	{
		get
		{
			return (uint)m_ApplicationPool.Recycling.PeriodicRestart.Time.TotalMinutes;
		}
		set
		{
			m_ApplicationPool.Recycling.PeriodicRestart.Time = TimeSpan.FromMinutes(value);
		}
	}

	public string PeriodicRestartSchedule
	{
		get
		{
			string result = null;
			ScheduleCollection schedule = m_ApplicationPool.Recycling.PeriodicRestart.Schedule;
			if (((ConfigurationElementCollectionBase<Schedule>)(object)schedule).Count > 0)
			{
				result = ((ConfigurationElementCollectionBase<Schedule>)(object)schedule)[0].Time.ToString("hh\\:mm");
			}
			return result;
		}
		set
		{
			ConfigurationElement childElement = ((ConfigurationElement)m_ApplicationPool).GetChildElement("recycling");
			ConfigurationElement childElement2 = childElement.GetChildElement("periodicRestart");
			ConfigurationElementCollection collection = childElement2.GetCollection("schedule");
			((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection).Clear();
			ConfigurationElement val = ((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection).CreateElement("add");
			val["value"] = TimeSpan.Parse(value);
			((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection).Add(val);
		}
	}

	public string ManagedRuntimeVersion
	{
		get
		{
			string text = null;
			return m_ApplicationPool.ManagedRuntimeVersion;
		}
		set
		{
			m_ApplicationPool.ManagedRuntimeVersion = value;
		}
	}

	public SPIisApplicationPool(string name)
		: base(new SPIisService().ApplicationPools, name)
	{
		SPUtilityInternal.ValidateString(name, s_IllegalApplicationPoolNameCharacters);
		if (base.CurrentServerManager.ApplicationPools[name] != null)
		{
			m_ApplicationPool = base.CurrentServerManager.ApplicationPools[name];
		}
		else
		{
			m_ApplicationPool = base.CurrentServerManager.ApplicationPools.Add(name);
		}
	}

	public override void Provision()
	{
		base.Provision();
		string name = m_ApplicationPool.Name;
		m_ApplicationPool = base.CurrentServerManager.ApplicationPools[name];
	}

	public void Unprovision()
	{
		ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unprovisioning the ApplicationPool, {0}", m_ApplicationPool.Name);
		try
		{
			((ConfigurationElementCollectionBase<ApplicationPool>)(object)base.CurrentServerManager.ApplicationPools).Remove(m_ApplicationPool);
			base.CurrentServerManager.CommitChanges();
			ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Successfully unprovisioned the ApplicationPool {0}", m_ApplicationPool.Name);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Unable to unprovision the ApplicationPool {0}: {1}", m_ApplicationPool.Name, ex.ToString());
		}
	}

	public static bool Recycle(string applicationPoolName)
	{
		using SPIisApplicationPool sPIisApplicationPool = new SPIisApplicationPool(applicationPoolName);
		return sPIisApplicationPool.Recycle();
	}

	public static bool Stop(string applicationPoolName)
	{
		using SPIisApplicationPool sPIisApplicationPool = new SPIisApplicationPool(applicationPoolName);
		return sPIisApplicationPool.Stop();
	}

	public static bool Start(string applicationPoolName, int waitTimeOut = 0)
	{
		using SPIisApplicationPool sPIisApplicationPool = new SPIisApplicationPool(applicationPoolName);
		return sPIisApplicationPool.Start(waitTimeOut);
	}

	public bool Recycle()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Recycling ApplicationPool {0}.", m_ApplicationPool.Name);
		bool result = false;
		try
		{
			m_ApplicationPool.Recycle();
			result = true;
			ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Successfully recycled ApplicationPool {0}.", m_ApplicationPool.Name);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unable to recycle ApplicationPool {0}: {1}", m_ApplicationPool.Name, ex.ToString());
		}
		ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Exiting Method: SPIisApplicationPool.Recycle()");
		return result;
	}

	public bool Stop(int waitTimeOut = 0)
	{
		return SynchronousStop(waitTimeOut);
	}

	internal bool SynchronousStop(int waitTimeOut)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Stopping ApplicationPool {0}.", m_ApplicationPool.Name);
		bool flag = false;
		try
		{
			m_ApplicationPool.Stop();
			flag = true;
			ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Successfully stopped ApplicationPool {0}.", m_ApplicationPool.Name);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unable to stop ApplicationPool {0}: {1}", m_ApplicationPool.Name, ex.ToString());
		}
		bool result = SynchronousWait(waitTimeOut, SPIisApplicationPoolState.Stopped);
		ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Exiting Method: SPIisApplicationPool.SynchronousStop()");
		if (flag)
		{
			return result;
		}
		return false;
	}

	private bool SynchronousWait(int waitTimeOut, SPIisApplicationPoolState targetState)
	{
		if (waitTimeOut == 0)
		{
			return true;
		}
		DateTime dateTime = DateTime.Now.AddMilliseconds(waitTimeOut);
		while (DateTime.Now < dateTime)
		{
			if (targetState == State)
			{
				return true;
			}
			Thread.Sleep(10000);
		}
		return targetState == State;
	}

	public bool Start(int waitTimeOut = 0)
	{
		return SynchronousStart(waitTimeOut);
	}

	internal bool SynchronousStart(int waitTimeOut)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Starting ApplicationPool {0}.", m_ApplicationPool.Name);
		bool flag = false;
		try
		{
			m_ApplicationPool.Start();
			flag = true;
			ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Successfully started ApplicationPool {0}.", m_ApplicationPool.Name);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unable to start ApplicationPool {0}: {1}", m_ApplicationPool.Name, ex.ToString());
		}
		bool result = SynchronousWait(waitTimeOut, SPIisApplicationPoolState.Started);
		ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Exiting Method: SPIisApplicationPool.SynchronousStart()");
		if (flag)
		{
			return result;
		}
		return false;
	}

	private static bool IsSharePointSite(string hardDrive, string ourLocation)
	{
		if (hardDrive.Contains(ourLocation))
		{
			return true;
		}
		FileInfo fileInfo = new FileInfo(hardDrive + "\\_vti_pvt\\service.cnf");
		if (!fileInfo.Exists)
		{
			return false;
		}
		string value = string.Format(CultureInfo.InvariantCulture, SPConstants.vtiMetadictFormat, new object[1] { "16" }) + ".";
		using (StreamReader streamReader = fileInfo.OpenText())
		{
			string text = "";
			while ((text = streamReader.ReadLine()) != null)
			{
				if (text.Contains(value))
				{
					return true;
				}
			}
		}
		return false;
	}

	internal static List<string> GetSharePointAppPools()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
		string rootSetupPath = SPAdministrationServiceUtilities.GetRootSetupPath("");
		Dictionary<string, bool> dictionary2 = new Dictionary<string, bool>();
		ServerManager val = new ServerManager();
		try
		{
			foreach (Site item in (ConfigurationElementCollectionBase<Site>)(object)val.Sites)
			{
				string name = item.Name;
				foreach (Application item2 in (ConfigurationElementCollectionBase<Application>)(object)item.Applications)
				{
					bool flag = false;
					foreach (VirtualDirectory item3 in (ConfigurationElementCollectionBase<VirtualDirectory>)(object)item2.VirtualDirectories)
					{
						string physicalPath = item3.PhysicalPath;
						if (IsSharePointSite(physicalPath, rootSetupPath))
						{
							dictionary2[name] = true;
							flag = true;
							break;
						}
					}
					if (flag)
					{
						break;
					}
				}
			}
			foreach (Site item4 in (ConfigurationElementCollectionBase<Site>)(object)val.Sites)
			{
				if (!dictionary2.ContainsKey(item4.Name))
				{
					continue;
				}
				foreach (Application item5 in (ConfigurationElementCollectionBase<Application>)(object)item4.Applications)
				{
					string applicationPoolName = item5.ApplicationPoolName;
					if (!dictionary.ContainsKey(applicationPoolName))
					{
						dictionary[applicationPoolName] = true;
					}
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		List<string> list = new List<string>();
		foreach (string key in dictionary.Keys)
		{
			list.Add(key);
		}
		return list;
	}

	internal static bool IsRunningSideBySideASP(string appPool)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		Version version = null;
		try
		{
			ServerManager val = new ServerManager();
			try
			{
				foreach (Site item in (ConfigurationElementCollectionBase<Site>)(object)val.Sites)
				{
					Application val2 = ((ConfigurationElementCollectionBase<Application>)(object)item.Applications)[0];
					string applicationPoolName = val2.ApplicationPoolName;
					if (SPUtilityInternal.StsCompareStrings(applicationPoolName, appPool))
					{
						ApplicationPool val3 = val.ApplicationPools[applicationPoolName];
						Version version2 = new Version(val3.ManagedRuntimeVersion);
						if (version == null)
						{
							version = version2;
						}
						else if (version != version2)
						{
							return true;
						}
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendMappedEventTag(0u, ULSEvent.eventWSS_CannotFindAspClrVersion, string.Format(CultureInfo.InvariantCulture, "Could not determine if application pool {0} uses an incompatible version of ASP. Ensure all sites associated with this application pool are using the same version. Additional information is below.\n\n{1}", new object[2] { appPool, ex.Message }));
		}
		return false;
	}

	internal static void EnableLoadUserProfile(string appPoolName)
	{
		SPIisServerManager.CommitChanges(delegate(ServerManager manager)
		{
			ApplicationPool val = manager.ApplicationPools[appPoolName];
			if (val != null)
			{
				if (!val.ProcessModel.LoadUserProfile)
				{
					ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Setting the application pool {0} to load user profile.", appPoolName);
					val.ProcessModel.LoadUserProfile = true;
					return true;
				}
				ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "The application pool {0} is already configured to load user profile.", appPoolName);
			}
			else
			{
				ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The application pool {0} could not be found. Cannot ensure the setting to load the user profile.", appPoolName);
			}
			return false;
		});
	}
}
