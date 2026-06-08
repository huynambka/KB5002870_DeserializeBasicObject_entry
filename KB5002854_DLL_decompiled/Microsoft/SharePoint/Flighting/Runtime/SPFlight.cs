using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Text;
using Microsoft.Search.Platform.Parallax;
using Microsoft.Search.Platform.Parallax.DataLoad;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Flighting.Runtime;

[Guid("1FB13180-524D-47F5-A45F-7D05DE481A57")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPFlight : SPPersistedObject
{
	private static readonly Guid FlightContentHashComparisonKillSwitch = new Guid("71df04cb-da08-4143-b1e8-f406598ef653");

	private static readonly Guid FixConcurrencyIssueForKillSwitch = new Guid("a8dbac25-d6e5-4d2e-8d62-c5d22308761d");

	private static readonly Guid FlightIgnoreSDChangesKillSwitch = new Guid("ea98e45a-fc6b-46d1-a106-06050b780ad3");

	private static readonly Guid AutoReserveFeature_KillSwitch = new Guid("ba86e79c-ea89-4d86-a26a-b32c9fe0fcfe");

	[Persisted]
	private string configuration;

	[Persisted]
	private long m_globalVersion;

	[Persisted]
	private int flightId;

	[Persisted]
	private int flightVersion;

	[Persisted]
	private long flightGlobalVersion;

	[Persisted]
	private string featureName;

	[Persisted]
	private string featureConfiguration;

	internal static SPFlightCollection Flights
	{
		get
		{
			SPFarm local = SPFarm.Local;
			if (local == null)
			{
				throw new InvalidOperationException("Operation failed.  The local farm cannot be found.");
			}
			return new SPFlightCollection(local);
		}
	}

	internal static SPFlight FlightWithMaxVersion
	{
		get
		{
			SPFlightCollection flights = Flights;
			if (flights != null && Flights.Count() > 0)
			{
				return flights.OrderByDescending((SPFlight flight) => flight.GlobalVersion).First();
			}
			return null;
		}
	}

	public string Configuration
	{
		get
		{
			return configuration;
		}
		private set
		{
			configuration = value;
		}
	}

	public long GlobalVersion
	{
		get
		{
			return m_globalVersion;
		}
		private set
		{
			m_globalVersion = value;
		}
	}

	public DateTime LastUpdatedTime => base.LastUpdateInfo.Time;

	public int FlightId
	{
		get
		{
			return flightId;
		}
		private set
		{
			flightId = value;
		}
	}

	public int FlightVersion
	{
		get
		{
			return flightVersion;
		}
		private set
		{
			flightVersion = value;
		}
	}

	internal long FlightGlobalVersion
	{
		get
		{
			return flightGlobalVersion;
		}
		private set
		{
			flightGlobalVersion = value;
		}
	}

	internal string FeatureName
	{
		get
		{
			return featureName;
		}
		private set
		{
			featureName = value;
		}
	}

	internal string FeatureConfiguration
	{
		get
		{
			return featureConfiguration;
		}
		private set
		{
			featureConfiguration = value;
		}
	}

	public SPFlight()
	{
	}

	internal SPFlight(string name, SPPersistedObject parent, Guid id)
		: base(name, parent, id)
	{
		flightId = -1;
		flightVersion = -1;
		flightGlobalVersion = -1L;
		featureName = null;
		featureConfiguration = null;
	}

	internal static SPFlight SetFlight(string configuration, long? globalVersion = null)
	{
		return SetFlight(configuration, -1, -1, globalVersion, null);
	}

	internal static SPFlight SetFlight(string configuration, int flightId, int flightVersion, long? globalVersion = null, long? foRGlobalVersion = null)
	{
		return SetFlight(configuration, flightId, flightVersion, globalVersion, foRGlobalVersion, null, null);
	}

	internal static SPFlight SetFlight(string configuration, int flightId, int flightVersion, long? globalVersion = null, long? foRGlobalVersion = null, string featureName = null, string featureConfiguration = null)
	{
		if (string.IsNullOrWhiteSpace(configuration))
		{
			throw new InvalidOperationException("Operation failed. Configuration cannot be empty.");
		}
		SPFarm local = SPFarm.Local;
		if (local == null)
		{
			throw new InvalidOperationException("Operation failed. The local farm cannot be found.");
		}
		if ((globalVersion.HasValue && globalVersion != -1) || SPKillSwitch.IsActivated(FixConcurrencyIssueForKillSwitch, "4/25/2017", "SPEED_FixConcurrencyIssueForKillSwitch"))
		{
			return SetFlightOldHandling(configuration, flightId, flightVersion, globalVersion, foRGlobalVersion);
		}
		string flightName = GetFlightName(configuration);
		SPFlight flight = local.GetChild<SPFlight>(flightName);
		if (flight == null)
		{
			ULS.SendTraceTag(6862235u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} SPFlight object for {1} does not exist, create one", FlightHelper.GetCurrentAppDomain(), flightName);
			flight = new SPFlight(flightName, local, Guid.NewGuid());
		}
		else
		{
			ULS.SendTraceTag(22812292u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} SPFlight object for {1} already exists: globalVersion = {2}, configuration = {3}, flightId = {4}, flightVersion = {5}", FlightHelper.GetCurrentAppDomain(), flightName, flight.GlobalVersion, flight.Configuration, flight.FlightId, flight.FlightVersion);
			if (!SPKillSwitch.IsActivated(FlightIgnoreSDChangesKillSwitch, "3/1/2017", "FlightIgnoreSDChangesKillSwitch") && flight.FlightVersion > 0 && (long)flightVersion == -1)
			{
				ULS.SendTraceTag(21874774u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} SetFlight ignores updating flight {1} because you are trying to overwrite FOR flight [version {2}] with source depot changes.", FlightHelper.GetCurrentAppDomain(), flightName, flight.FlightVersion);
				return flight;
			}
			if (globalVersion.HasValue && globalVersion != -1 && globalVersion <= flight.GlobalVersion)
			{
				ULS.SendTraceTag(6862237u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, "{0} Possible Error: Try to set flight {1} to a global version ({2}) less than or equal to its current global version ({3})", FlightHelper.GetCurrentAppDomain(), flightName, globalVersion, flight.GlobalVersion);
			}
			if (flight.flightId > 0 && flightId != -1 && flightId != flight.flightId)
			{
				ULS.SendTraceTag(19148950u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} Error: The flight id ({1}) of flight {2} is not equal to the flight Id ({3}) sent.", FlightHelper.GetCurrentAppDomain(), flight.flightId, flightName, flightId);
				string message = string.Format(CultureInfo.InvariantCulture, "The flight id ({0}) of flight {1} is not equal to the flight Id ({2}) sent.", new object[3] { flight.flightId, flightName, flightId });
				throw new InvalidOperationException(message);
			}
			if (!ShouldUpdateFoRFlight(flight, flightVersion, flightName, configuration))
			{
				return flight;
			}
		}
		flight.RunWithConcurrencyRetries(delegate
		{
			long highestGlobalVersion = SPFlightGlobalVersion.GetHighestGlobalVersion();
			ULS.SendTraceTag(6862233u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} Set flight {1}: globalVersion = {2}, highestGlobalVersion = {3}, configuration = {4}", FlightHelper.GetCurrentAppDomain(), flightName, globalVersion.HasValue ? globalVersion.ToString() : "null (-1 will be used)", highestGlobalVersion, configuration);
			if (globalVersion.HasValue && globalVersion != -1 && globalVersion <= highestGlobalVersion)
			{
				ULS.SendTraceTag(6862234u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, "{0} Possible Error: Try to set flight {1} to a global version ({2}) less than or equal to the current highest global version ({3})", FlightHelper.GetCurrentAppDomain(), flightName, globalVersion, highestGlobalVersion);
			}
			if (flight.GlobalVersion <= 0)
			{
				flight.GlobalVersion = (globalVersion.HasValue ? globalVersion.Value : (-1));
			}
			else
			{
				flight.GlobalVersion = (globalVersion.HasValue ? globalVersion.Value : flight.GlobalVersion);
			}
			bool flag = false;
			bool flag2 = true;
			if (flightId != -1)
			{
				flag2 = ShouldUpdateFoRFlight(flight, flightVersion, flightName, configuration);
				if (flag2)
				{
					if (foRGlobalVersion.HasValue)
					{
						flag = true;
						if (flight.FlightGlobalVersion == foRGlobalVersion.Value)
						{
							foRGlobalVersion--;
						}
						flight.FlightGlobalVersion = foRGlobalVersion.Value;
					}
					flight.FlightId = flightId;
					flight.FlightVersion = flightVersion;
					if (!SPKillSwitch.IsActivated(AutoReserveFeature_KillSwitch, "2/22/2018", "AutoReserveFeature_KillSwitch"))
					{
						if (!string.IsNullOrEmpty(featureName) && !featureName.Equals(flight.FeatureName, StringComparison.OrdinalIgnoreCase))
						{
							flight.FeatureName = featureName;
						}
						if (!string.IsNullOrEmpty(featureConfiguration) && !featureConfiguration.Equals(flight.featureConfiguration, StringComparison.OrdinalIgnoreCase))
						{
							flight.FeatureConfiguration = featureConfiguration;
						}
					}
				}
			}
			if (flag2)
			{
				flight.Configuration = configuration;
				flight.Update();
				if (flag)
				{
					SPFlightGlobalVersion.IncrementHighestFoRGlobalVersion();
				}
			}
			if (flight.GlobalVersion > highestGlobalVersion)
			{
				SPFlightGlobalVersion.SetHighestGlobalVersion(flight.GlobalVersion);
				ULS.SendTraceTag(6862238u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} Setting flight {1} increased the highest global version from {2} to {3}", FlightHelper.GetCurrentAppDomain(), flightName, highestGlobalVersion, flight.GlobalVersion);
			}
			else
			{
				ULS.SendTraceTag(6862239u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} Setting flight {1} (globalVersion:{2}) did not increase the highest global version ({3})", FlightHelper.GetCurrentAppDomain(), flightName, flight.GlobalVersion, highestGlobalVersion);
			}
		});
		return flight;
	}

	private static SPFlight SetFlightOldHandling(string configuration, int flightId, int flightVersion, long? globalVersion = null, long? foRGlobalVersion = null)
	{
		SPFarm local = SPFarm.Local;
		string flightName = GetFlightName(configuration);
		SPFlight flight = local.GetChild<SPFlight>(flightName);
		if (flight == null)
		{
			ULS.SendTraceTag(22812293u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} SPFlight object for {1} does not exist, create one", FlightHelper.GetCurrentAppDomain(), flightName);
			flight = new SPFlight(flightName, local, Guid.NewGuid());
		}
		else
		{
			ULS.SendTraceTag(6862236u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} SPFlight object for {1} already exists: globalVersion = {2}, configuration = {3}", FlightHelper.GetCurrentAppDomain(), flightName, flight.GlobalVersion, flight.Configuration);
			if (!SPKillSwitch.IsActivated(FlightIgnoreSDChangesKillSwitch, "3/1/2017", "FlightIgnoreSDChangesKillSwitch") && flight.FlightVersion > 0 && (long)flightVersion == -1)
			{
				ULS.SendTraceTag(22812294u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} SetFlight ignores updating flight {1} because you are trying to overwrite FOR flight [version {2}] with source depot changes.", FlightHelper.GetCurrentAppDomain(), flightName, flight.FlightVersion);
				return flight;
			}
			if (globalVersion.HasValue && globalVersion != -1 && globalVersion <= flight.GlobalVersion)
			{
				ULS.SendTraceTag(22812295u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, "{0} Possible Error: Try to set flight {1} to a global version ({2}) less than or equal to its current global version ({3})", FlightHelper.GetCurrentAppDomain(), flightName, globalVersion, flight.GlobalVersion);
			}
			if (flight.flightId > 0 && flightId != -1 && flightId != flight.flightId)
			{
				ULS.SendTraceTag(22812296u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} Error: The flight id ({1}) of flight {2} is not equal to the flight Id ({3}) sent.", FlightHelper.GetCurrentAppDomain(), flight.flightId, flightName, flightId);
				string message = string.Format(CultureInfo.InvariantCulture, "The flight id ({0}) of flight {1} is not equal to the flight Id ({2}) sent.", new object[3] { flight.flightId, flightName, flightId });
				throw new InvalidOperationException(message);
			}
			if (flight.flightVersion > 0 && flightVersion != -1)
			{
				if (!SPKillSwitch.IsActivated(FlightContentHashComparisonKillSwitch, "12/21/2016", "FlightContentHashComparisonKillSwitch"))
				{
					if (flightVersion < flight.flightVersion)
					{
						ULS.SendTraceTag(21071063u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, "{0} Warning: Try to set flight Name / Id ({1} / {2})  to a flight version ({3}) less than its current flight version ({4})", FlightHelper.GetCurrentAppDomain(), flightName, flight.flightId, flightVersion, flight.flightVersion);
						return flight;
					}
					if (flightVersion == flight.flightVersion)
					{
						string text = CalculateSHA1(flight.Configuration);
						string value = CalculateSHA1(configuration);
						if (text.Equals(value))
						{
							ULS.SendTraceTag(21071064u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, "{0} Warning: Try to set flight Name / Id ({1} / {2})  to a flight version ({3}) equal to its current flight version ({4}) and their content hash are equal as well.", FlightHelper.GetCurrentAppDomain(), flightName, flight.flightId, flightVersion, flight.flightVersion);
							return flight;
						}
					}
				}
				else if (flightVersion <= flight.flightVersion)
				{
					ULS.SendTraceTag(19148951u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, "{0} Warning: Try to set flight Name / Id ({1} / {2})  to a flight version ({3}) less than or equal to its current flight version ({4})", FlightHelper.GetCurrentAppDomain(), flightName, flight.flightId, flightVersion, flight.flightVersion);
					return flight;
				}
			}
		}
		flight.RunWithConcurrencyRetries(delegate
		{
			long highestGlobalVersion = SPFlightGlobalVersion.GetHighestGlobalVersion();
			ULS.SendTraceTag(22812297u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} Set flight {1}: globalVersion = {2}, highestGlobalVersion = {3}, configuration = {4}", FlightHelper.GetCurrentAppDomain(), flightName, globalVersion.HasValue ? globalVersion.ToString() : "null (-1 will be used)", highestGlobalVersion, configuration);
			if (globalVersion.HasValue && globalVersion != -1 && globalVersion <= highestGlobalVersion)
			{
				ULS.SendTraceTag(22812298u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, "{0} Possible Error: Try to set flight {1} to a global version ({2}) less than or equal to the current highest global version ({3})", FlightHelper.GetCurrentAppDomain(), flightName, globalVersion, highestGlobalVersion);
			}
			flight.Configuration = configuration;
			if (flight.GlobalVersion <= 0)
			{
				flight.GlobalVersion = (globalVersion.HasValue ? globalVersion.Value : (-1));
			}
			else
			{
				flight.GlobalVersion = (globalVersion.HasValue ? globalVersion.Value : flight.GlobalVersion);
			}
			bool flag = false;
			if (flightId != -1)
			{
				if (foRGlobalVersion.HasValue)
				{
					flag = true;
					if (!SPKillSwitch.IsActivated(FlightContentHashComparisonKillSwitch, "12/21/2016", "FlightContentHashComparisonKillSwitch") && flight.FlightGlobalVersion == foRGlobalVersion.Value)
					{
						foRGlobalVersion--;
					}
					flight.FlightGlobalVersion = foRGlobalVersion.Value;
				}
				flight.FlightId = flightId;
				flight.FlightVersion = flightVersion;
			}
			flight.Update();
			if (flag)
			{
				SPFlightGlobalVersion.IncrementHighestFoRGlobalVersion();
			}
			if (flight.GlobalVersion > highestGlobalVersion)
			{
				SPFlightGlobalVersion.SetHighestGlobalVersion(flight.GlobalVersion);
				ULS.SendTraceTag(22812299u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} Setting flight {1} increased the highest global version from {2} to {3}", FlightHelper.GetCurrentAppDomain(), flightName, highestGlobalVersion, flight.GlobalVersion);
			}
			else
			{
				ULS.SendTraceTag(22812300u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} Setting flight {1} (globalVersion:{2}) did not increase the highest global version ({3})", FlightHelper.GetCurrentAppDomain(), flightName, flight.GlobalVersion, highestGlobalVersion);
			}
		});
		return flight;
	}

	private static bool ShouldUpdateFoRFlight(SPFlight flight, int flightVersion, string flightName, string configuration)
	{
		bool result = true;
		if (flightVersion < flight.flightVersion)
		{
			ULS.SendTraceTag(22812301u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, "{0} Warning: Try to set flight Name / Id ({1} / {2})  to a flight version ({3}) less than its current flight version ({4})", FlightHelper.GetCurrentAppDomain(), flightName, flight.flightId, flightVersion, flight.flightVersion);
			result = false;
		}
		else if (flightVersion == flight.flightVersion)
		{
			string text = CalculateSHA1(flight.Configuration);
			string value = CalculateSHA1(configuration);
			if (text.Equals(value))
			{
				ULS.SendTraceTag(22812302u, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, "{0} Warning: Try to set flight Name / Id ({1} / {2})  to a flight version ({3}) equal to its current flight version ({4}) and their content hash are equal as well.", FlightHelper.GetCurrentAppDomain(), flightName, flight.flightId, flightVersion, flight.flightVersion);
				result = false;
			}
		}
		return result;
	}

	private static string CalculateSHA1(string text)
	{
		string empty = string.Empty;
		HashAlgorithm hashAlgorithm = HashAlgorithm.Create("SHA1");
		byte[] array = hashAlgorithm.ComputeHash(Encoding.UTF8.GetBytes(text));
		if (array != null)
		{
			empty = BitConverter.ToString(array);
			return empty.Replace("-", string.Empty);
		}
		return string.Empty;
	}

	private static string GetFlightName(string configuration)
	{
		VariantObjectStoreContainer val = VariantObjectStoreContainerFactory.Default.Create();
		val.RegisterDataLoader((DataLoader)(object)new StringDataLoader("SPFlight.GetFlightName(configuration)", configuration));
		IDictionary<string, IFlight> objectsOfType = val.GetCurrentSnapshot().GetResolvedObjectProvider("SPFlight.GetFlightName(configuration)").GetObjectsOfType<IFlight>();
		if (objectsOfType.Count != 1)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Configuration file must contain one section of type IFlight (found {0})", new object[1] { objectsOfType.Count }));
		}
		IFlight value = objectsOfType.First().Value;
		FlightHelper.Validate(value);
		return value.Name;
	}

	internal static void RemoveFlight(string flightName, long? globalVersion = null)
	{
		if (globalVersion.HasValue && SPFlightGlobalVersion.GetHighestGlobalVersion() < globalVersion)
		{
			SPFlightGlobalVersion.SetHighestGlobalVersion(globalVersion.Value);
		}
		SPFlight flight = GetFlight(flightName);
		if (flight != null)
		{
			flight.Delete();
		}
	}

	internal static void RemoveFoRFlight(string flightName)
	{
		SPFlight flight = GetFlight(flightName);
		if (flight != null)
		{
			flight.Delete();
			SPFlightGlobalVersion.IncrementHighestFoRGlobalVersion();
		}
	}

	internal static SPFlight GetFlight(string flightName)
	{
		SPFarm local = SPFarm.Local;
		if (local == null)
		{
			throw new InvalidOperationException("Operation failed.  The local farm cannot be found.");
		}
		return local.GetChild<SPFlight>(flightName);
	}
}
