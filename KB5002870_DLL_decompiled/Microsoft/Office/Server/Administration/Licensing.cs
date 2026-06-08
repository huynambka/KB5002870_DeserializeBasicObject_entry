using System;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class Licensing
{
	[SuppressUnmanagedCodeSecurity]
	private static class NativeMethods
	{
		private const string _nativeDll = "OfficeServerSettings.dll";

		[DllImport("OfficeServerSettings.dll", CharSet = CharSet.Unicode)]
		public static extern int SetTestExpiration(long secondsToExpiration);

		[DllImport("OfficeServerSettings.dll", CharSet = CharSet.Unicode)]
		public static extern int GetExpirationTime(out long expirationTime);

		[DllImport("OfficeServerSettings.dll", CharSet = CharSet.Unicode)]
		public static extern int ConvertTrialToLicensed();
	}

	private const long LicensedExpirationFileTime = long.MaxValue;

	private const int NoErrorHResult = 0;

	private const string ConvertToLicensedVersionTaskId = "ConvertToLicensedVersion";

	private static long m_ExpirationFileTime;

	private static readonly Guid s_SPEED_ConfigDB_licensingOfficeServerServiceInstancesKillSwitch;

	internal static bool IsTrial
	{
		get
		{
			if (long.MinValue == m_ExpirationFileTime)
			{
				m_ExpirationFileTime = GetExpirationFileTimeFromRegistry();
				if (long.MinValue == m_ExpirationFileTime)
				{
					throw new LicensingException(StringResourceManager.GetString("LicenseExpirationInfoUnavailable"));
				}
			}
			if (long.MaxValue != m_ExpirationFileTime)
			{
				return true;
			}
			return false;
		}
	}

	internal static bool IsFarmTrial
	{
		get
		{
			SPFarm local = SPFarm.Local;
			if ((SPPersistedObject)null != (SPPersistedObject)(object)local)
			{
				if (!SPKillSwitch.IsActivated(s_SPEED_ConfigDB_licensingOfficeServerServiceInstancesKillSwitch, "03/12/2016", "licensingOfficeServerServiceInstancesKillSwitch"))
				{
					OfficeServerService officeServerService = null;
					foreach (SPService item in (SPPersistedObjectCollection<SPService>)(object)local.Services)
					{
						officeServerService = item as OfficeServerService;
						if ((SPPersistedObject)(object)officeServerService != (SPPersistedObject)null)
						{
							break;
						}
					}
					if ((SPPersistedObject)(object)officeServerService != (SPPersistedObject)null)
					{
						foreach (OfficeServerServiceInstance item2 in (SPPersistedObjectCollection<SPServiceInstance>)(object)((SPService)officeServerService).Instances)
						{
							SPServer server = ((SPServiceInstance)item2).Server;
							if (!((SPPersistedObject)(object)server != (SPPersistedObject)null))
							{
								continue;
							}
							try
							{
								if (!DateTime.MaxValue.Equals(ExpirationDate(server)))
								{
									return true;
								}
							}
							catch (LicensingException ex)
							{
								ULS.SendTraceTag(18379168u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.Verbose, ex.Message);
							}
						}
					}
				}
				else
				{
					foreach (SPServer item3 in (SPPersistedObjectCollection<SPServer>)(object)local.Servers)
					{
						if (!((SPPersistedObject)null != (SPPersistedObject)(object)((SPPersistedObjectCollection<SPServiceInstance>)(object)item3.ServiceInstances).GetValue<OfficeServerServiceInstance>()))
						{
							continue;
						}
						try
						{
							if (!DateTime.MaxValue.Equals(ExpirationDate(item3)))
							{
								return true;
							}
						}
						catch (LicensingException ex2)
						{
							ULS.SendTraceTag(926447928u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.Verbose, ex2.Message);
						}
					}
				}
				return false;
			}
			ULS.SendTraceTag(926447929u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "Local farm not found.");
			throw new InvalidOperationException(StringResourceManager.GetString("LocalFarmNotFound"));
		}
	}

	public static bool HasExpired
	{
		get
		{
			if (m_ExpirationFileTime == long.MaxValue)
			{
				return false;
			}
			return DateTime.UtcNow.ToFileTime() > m_ExpirationFileTime;
		}
	}

	static Licensing()
	{
		m_ExpirationFileTime = long.MinValue;
		s_SPEED_ConfigDB_licensingOfficeServerServiceInstancesKillSwitch = new Guid("fbe42050-ba35-4f60-9835-5ec8563cfc0a");
		try
		{
			ULS.SendTraceTag(1634366517u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "Initializing Licensing API. This trace forces the initialization of ULS");
			m_ExpirationFileTime = GetExpirationFileTimeFromRegistry();
		}
		catch (LicensingException ex)
		{
			ULS.SendTraceTag(926447969u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "{0}", ex.ToString());
		}
	}

	internal static DateTime ExpirationDate(SPServer server)
	{
		if ((SPPersistedObject)(object)server == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("server");
		}
		SPServiceInstanceCollection serviceInstances = server.ServiceInstances;
		OfficeServerServiceInstance officeServerServiceInstance = null;
		if (serviceInstances != null)
		{
			officeServerServiceInstance = ((SPPersistedObjectCollection<SPServiceInstance>)(object)serviceInstances).GetValue<OfficeServerServiceInstance>();
		}
		if ((SPPersistedObject)(object)officeServerServiceInstance == (SPPersistedObject)null || officeServerServiceInstance.ExpirationFileTime == long.MinValue)
		{
			throw new LicensingException(StringResourceManager.GetString("Exception_Licensing_cs0"));
		}
		long expirationFileTime = officeServerServiceInstance.ExpirationFileTime;
		DateTime minValue = DateTime.MinValue;
		if (expirationFileTime == long.MaxValue)
		{
			return DateTime.MaxValue;
		}
		return DateTime.FromFileTimeUtc(expirationFileTime);
	}

	internal static void SyncConfigurationDatabase()
	{
		try
		{
			SPServer local = SPServer.Local;
			if (!((SPPersistedObject)(object)local != (SPPersistedObject)null))
			{
				return;
			}
			ULS.SendTraceTag(913336933u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.Verbose, "Synchronize configuration database and time bomb registry key", null);
			SPServiceInstanceCollection serviceInstances = local.ServiceInstances;
			OfficeServerServiceInstance officeServerServiceInstance = null;
			if (serviceInstances != null)
			{
				officeServerServiceInstance = ((SPPersistedObjectCollection<SPServiceInstance>)(object)serviceInstances).GetValue<OfficeServerServiceInstance>();
			}
			if (!((SPPersistedObject)(object)officeServerServiceInstance != (SPPersistedObject)null))
			{
				return;
			}
			long expirationFileTimeFromRegistry = GetExpirationFileTimeFromRegistry();
			if (officeServerServiceInstance.ExpirationFileTime != long.MinValue)
			{
				long expirationFileTime = officeServerServiceInstance.ExpirationFileTime;
				if (expirationFileTime == expirationFileTimeFromRegistry)
				{
					return;
				}
			}
			officeServerServiceInstance.ExpirationFileTime = expirationFileTimeFromRegistry;
			((SPPersistedObject)officeServerServiceInstance).Update();
			ULS.SendTraceTag(913336934u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.Verbose, "Configuration database and time bomb registry key synchronized", null);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(913336935u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "Could not sync licensing information: {0}", ex.Message);
		}
	}

	internal static void ConvertTrialToLicensed()
	{
		if (IsTrial)
		{
			int num = NativeMethods.ConvertTrialToLicensed();
			if (num != 0)
			{
				throw new LicensingException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString("ServerConversionFailed"), new object[1] { num }));
			}
			RecordSqmDataPoints(trialConversion: true);
		}
		else
		{
			ULS.SendTraceTag(926447970u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "The server license is already licensed. Not converting from trial to licensed.");
		}
	}

	private static long GetExpirationFileTimeFromRegistry()
	{
		long expirationTime = 0L;
		int num = 0;
		try
		{
			using (Microsoft.Office.Server.Security.SecurityContext.RevertToSelf())
			{
				num = NativeMethods.GetExpirationTime(out expirationTime);
			}
		}
		catch (Exception innerException)
		{
			throw new LicensingException(StringResourceManager.GetString("Exception_Licensing_cs1"), innerException);
		}
		if (num != 0)
		{
			throw new LicensingException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString("Exception_Licensing_cs2"), new object[1] { num }));
		}
		return expirationTime;
	}

	private static void RecordSqmDataPoints(bool trialConversion)
	{
		uint num = 0u;
		if (trialConversion)
		{
			num |= 2;
			SQM.AddTo1WideStream(SQMDP.DATAID_SERVERTRIAL, num);
			int days = ExpirationDate(SPServer.Local).Subtract(DateTime.UtcNow).Days;
			SQM.SetDpValue(SQMDP.DATAID_SERVERTRIALCONVERSIONDATE, (uint)days);
		}
	}

	[Conditional("DEBUG")]
	internal static void SetExpiration(long secondsToExpiration)
	{
		int num = NativeMethods.SetTestExpiration(secondsToExpiration);
		if (num != 0)
		{
			throw new LicensingException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString("Exception_Licensing_cs3"), new object[1] { num }));
		}
	}
}
