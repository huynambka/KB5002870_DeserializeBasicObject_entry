using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Text;
using Microsoft.Search.Platform.Parallax;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Flighting.Runtime
{
	// Token: 0x02001AB4 RID: 6836
	[Guid("1FB13180-524D-47F5-A45F-7D05DE481A57")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPFlight : SPPersistedObject
	{
		// Token: 0x06011127 RID: 69927 RVA: 0x0069C27A File Offset: 0x0069A47A
		public SPFlight()
		{
		}

		// Token: 0x06011128 RID: 69928 RVA: 0x0069C282 File Offset: 0x0069A482
		internal SPFlight(string name, SPPersistedObject parent, Guid id)
			: base(name, parent, id)
		{
			this.flightId = -1;
			this.flightVersion = -1;
			this.flightGlobalVersion = -1L;
			this.featureName = null;
			this.featureConfiguration = null;
		}

		// Token: 0x06011129 RID: 69929 RVA: 0x0069C2B4 File Offset: 0x0069A4B4
		internal static SPFlight SetFlight(string configuration, long? globalVersion = null)
		{
			return SPFlight.SetFlight(configuration, -1, -1, globalVersion, null);
		}

		// Token: 0x0601112A RID: 69930 RVA: 0x0069C2D3 File Offset: 0x0069A4D3
		internal static SPFlight SetFlight(string configuration, int flightId, int flightVersion, long? globalVersion = null, long? foRGlobalVersion = null)
		{
			return SPFlight.SetFlight(configuration, flightId, flightVersion, globalVersion, foRGlobalVersion, null, null);
		}

		// Token: 0x0601112B RID: 69931 RVA: 0x0069C6A4 File Offset: 0x0069A8A4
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
			if ((globalVersion != null && globalVersion != -1L) || SPKillSwitch.IsActivated(SPFlight.FixConcurrencyIssueForKillSwitch, "4/25/2017", "SPEED_FixConcurrencyIssueForKillSwitch"))
			{
				return SPFlight.SetFlightOldHandling(configuration, flightId, flightVersion, globalVersion, foRGlobalVersion);
			}
			string flightName = SPFlight.GetFlightName(configuration);
			SPFlight flight = local.GetChild<SPFlight>(flightName);
			if (flight == null)
			{
				ULS.SendTraceTag(6862235U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} SPFlight object for {1} does not exist, create one", new object[]
				{
					FlightHelper.GetCurrentAppDomain(),
					flightName
				});
				flight = new SPFlight(flightName, local, Guid.NewGuid());
			}
			else
			{
				ULS.SendTraceTag(22812292U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} SPFlight object for {1} already exists: globalVersion = {2}, configuration = {3}, flightId = {4}, flightVersion = {5}", new object[]
				{
					FlightHelper.GetCurrentAppDomain(),
					flightName,
					flight.GlobalVersion,
					flight.Configuration,
					flight.FlightId,
					flight.FlightVersion
				});
				if (!SPKillSwitch.IsActivated(SPFlight.FlightIgnoreSDChangesKillSwitch, "3/1/2017", "FlightIgnoreSDChangesKillSwitch") && flight.FlightVersion > 0 && (long)flightVersion == -1L)
				{
					ULS.SendTraceTag(21874774U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} SetFlight ignores updating flight {1} because you are trying to overwrite FOR flight [version {2}] with source depot changes.", new object[]
					{
						FlightHelper.GetCurrentAppDomain(),
						flightName,
						flight.FlightVersion
					});
					return flight;
				}
				if (globalVersion != null && globalVersion != -1L && globalVersion <= flight.GlobalVersion)
				{
					ULS.SendTraceTag(6862237U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, "{0} Possible Error: Try to set flight {1} to a global version ({2}) less than or equal to its current global version ({3})", new object[]
					{
						FlightHelper.GetCurrentAppDomain(),
						flightName,
						globalVersion,
						flight.GlobalVersion
					});
				}
				if (flight.flightId > 0 && flightId != -1 && flightId != flight.flightId)
				{
					ULS.SendTraceTag(19148950U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} Error: The flight id ({1}) of flight {2} is not equal to the flight Id ({3}) sent.", new object[]
					{
						FlightHelper.GetCurrentAppDomain(),
						flight.flightId,
						flightName,
						flightId
					});
					string text = string.Format(CultureInfo.InvariantCulture, "The flight id ({0}) of flight {1} is not equal to the flight Id ({2}) sent.", new object[] { flight.flightId, flightName, flightId });
					throw new InvalidOperationException(text);
				}
				if (!SPFlight.ShouldUpdateFoRFlight(flight, flightVersion, flightName, configuration))
				{
					return flight;
				}
			}
			flight.RunWithConcurrencyRetries(delegate
			{
				long highestGlobalVersion = SPFlightGlobalVersion.GetHighestGlobalVersion();
				ULS.SendTraceTag(6862233U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} Set flight {1}: globalVersion = {2}, highestGlobalVersion = {3}, configuration = {4}", new object[]
				{
					FlightHelper.GetCurrentAppDomain(),
					flightName,
					(globalVersion != null) ? globalVersion.ToString() : "null (-1 will be used)",
					highestGlobalVersion,
					configuration
				});
				if (globalVersion != null && globalVersion != -1L && globalVersion <= highestGlobalVersion)
				{
					ULS.SendTraceTag(6862234U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, "{0} Possible Error: Try to set flight {1} to a global version ({2}) less than or equal to the current highest global version ({3})", new object[]
					{
						FlightHelper.GetCurrentAppDomain(),
						flightName,
						globalVersion,
						highestGlobalVersion
					});
				}
				if (flight.GlobalVersion <= 0L)
				{
					flight.GlobalVersion = ((globalVersion != null) ? globalVersion.Value : (-1L));
				}
				else
				{
					flight.GlobalVersion = ((globalVersion != null) ? globalVersion.Value : flight.GlobalVersion);
				}
				bool flag = false;
				bool flag2 = true;
				if (flightId != -1)
				{
					flag2 = SPFlight.ShouldUpdateFoRFlight(flight, flightVersion, flightName, configuration);
					if (flag2)
					{
						if (foRGlobalVersion != null)
						{
							flag = true;
							if (flight.FlightGlobalVersion == foRGlobalVersion.Value)
							{
								foRGlobalVersion -= 1L;
							}
							flight.FlightGlobalVersion = foRGlobalVersion.Value;
						}
						flight.FlightId = flightId;
						flight.FlightVersion = flightVersion;
						if (!SPKillSwitch.IsActivated(SPFlight.AutoReserveFeature_KillSwitch, "2/22/2018", "AutoReserveFeature_KillSwitch"))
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
					ULS.SendTraceTag(6862238U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} Setting flight {1} increased the highest global version from {2} to {3}", new object[]
					{
						FlightHelper.GetCurrentAppDomain(),
						flightName,
						highestGlobalVersion,
						flight.GlobalVersion
					});
					return;
				}
				ULS.SendTraceTag(6862239U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} Setting flight {1} (globalVersion:{2}) did not increase the highest global version ({3})", new object[]
				{
					FlightHelper.GetCurrentAppDomain(),
					flightName,
					flight.GlobalVersion,
					highestGlobalVersion
				});
			});
			return flight;
		}

		// Token: 0x0601112C RID: 69932 RVA: 0x0069CDFC File Offset: 0x0069AFFC
		private static SPFlight SetFlightOldHandling(string configuration, int flightId, int flightVersion, long? globalVersion = null, long? foRGlobalVersion = null)
		{
			SPFarm local = SPFarm.Local;
			string flightName = SPFlight.GetFlightName(configuration);
			SPFlight flight = local.GetChild<SPFlight>(flightName);
			if (flight == null)
			{
				ULS.SendTraceTag(22812293U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} SPFlight object for {1} does not exist, create one", new object[]
				{
					FlightHelper.GetCurrentAppDomain(),
					flightName
				});
				flight = new SPFlight(flightName, local, Guid.NewGuid());
			}
			else
			{
				ULS.SendTraceTag(6862236U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} SPFlight object for {1} already exists: globalVersion = {2}, configuration = {3}", new object[]
				{
					FlightHelper.GetCurrentAppDomain(),
					flightName,
					flight.GlobalVersion,
					flight.Configuration
				});
				if (!SPKillSwitch.IsActivated(SPFlight.FlightIgnoreSDChangesKillSwitch, "3/1/2017", "FlightIgnoreSDChangesKillSwitch") && flight.FlightVersion > 0 && (long)flightVersion == -1L)
				{
					ULS.SendTraceTag(22812294U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} SetFlight ignores updating flight {1} because you are trying to overwrite FOR flight [version {2}] with source depot changes.", new object[]
					{
						FlightHelper.GetCurrentAppDomain(),
						flightName,
						flight.FlightVersion
					});
					return flight;
				}
				if (globalVersion != null && globalVersion != -1L && globalVersion <= flight.GlobalVersion)
				{
					ULS.SendTraceTag(22812295U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, "{0} Possible Error: Try to set flight {1} to a global version ({2}) less than or equal to its current global version ({3})", new object[]
					{
						FlightHelper.GetCurrentAppDomain(),
						flightName,
						globalVersion,
						flight.GlobalVersion
					});
				}
				if (flight.flightId > 0 && flightId != -1 && flightId != flight.flightId)
				{
					ULS.SendTraceTag(22812296U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} Error: The flight id ({1}) of flight {2} is not equal to the flight Id ({3}) sent.", new object[]
					{
						FlightHelper.GetCurrentAppDomain(),
						flight.flightId,
						flightName,
						flightId
					});
					string text = string.Format(CultureInfo.InvariantCulture, "The flight id ({0}) of flight {1} is not equal to the flight Id ({2}) sent.", new object[] { flight.flightId, flightName, flightId });
					throw new InvalidOperationException(text);
				}
				if (flight.flightVersion > 0 && flightVersion != -1)
				{
					if (!SPKillSwitch.IsActivated(SPFlight.FlightContentHashComparisonKillSwitch, "12/21/2016", "FlightContentHashComparisonKillSwitch"))
					{
						if (flightVersion < flight.flightVersion)
						{
							ULS.SendTraceTag(21071063U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, "{0} Warning: Try to set flight Name / Id ({1} / {2})  to a flight version ({3}) less than its current flight version ({4})", new object[]
							{
								FlightHelper.GetCurrentAppDomain(),
								flightName,
								flight.flightId,
								flightVersion,
								flight.flightVersion
							});
							return flight;
						}
						if (flightVersion == flight.flightVersion)
						{
							string text2 = SPFlight.CalculateSHA1(flight.Configuration);
							string text3 = SPFlight.CalculateSHA1(configuration);
							if (text2.Equals(text3))
							{
								ULS.SendTraceTag(21071064U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, "{0} Warning: Try to set flight Name / Id ({1} / {2})  to a flight version ({3}) equal to its current flight version ({4}) and their content hash are equal as well.", new object[]
								{
									FlightHelper.GetCurrentAppDomain(),
									flightName,
									flight.flightId,
									flightVersion,
									flight.flightVersion
								});
								return flight;
							}
						}
					}
					else if (flightVersion <= flight.flightVersion)
					{
						ULS.SendTraceTag(19148951U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, "{0} Warning: Try to set flight Name / Id ({1} / {2})  to a flight version ({3}) less than or equal to its current flight version ({4})", new object[]
						{
							FlightHelper.GetCurrentAppDomain(),
							flightName,
							flight.flightId,
							flightVersion,
							flight.flightVersion
						});
						return flight;
					}
				}
			}
			flight.RunWithConcurrencyRetries(delegate
			{
				long highestGlobalVersion = SPFlightGlobalVersion.GetHighestGlobalVersion();
				ULS.SendTraceTag(22812297U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} Set flight {1}: globalVersion = {2}, highestGlobalVersion = {3}, configuration = {4}", new object[]
				{
					FlightHelper.GetCurrentAppDomain(),
					flightName,
					(globalVersion != null) ? globalVersion.ToString() : "null (-1 will be used)",
					highestGlobalVersion,
					configuration
				});
				if (globalVersion != null && globalVersion != -1L && globalVersion <= highestGlobalVersion)
				{
					ULS.SendTraceTag(22812298U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, "{0} Possible Error: Try to set flight {1} to a global version ({2}) less than or equal to the current highest global version ({3})", new object[]
					{
						FlightHelper.GetCurrentAppDomain(),
						flightName,
						globalVersion,
						highestGlobalVersion
					});
				}
				flight.Configuration = configuration;
				if (flight.GlobalVersion <= 0L)
				{
					flight.GlobalVersion = ((globalVersion != null) ? globalVersion.Value : (-1L));
				}
				else
				{
					flight.GlobalVersion = ((globalVersion != null) ? globalVersion.Value : flight.GlobalVersion);
				}
				bool flag = false;
				if (flightId != -1)
				{
					if (foRGlobalVersion != null)
					{
						flag = true;
						if (!SPKillSwitch.IsActivated(SPFlight.FlightContentHashComparisonKillSwitch, "12/21/2016", "FlightContentHashComparisonKillSwitch") && flight.FlightGlobalVersion == foRGlobalVersion.Value)
						{
							foRGlobalVersion -= 1L;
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
					ULS.SendTraceTag(22812299U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} Setting flight {1} increased the highest global version from {2} to {3}", new object[]
					{
						FlightHelper.GetCurrentAppDomain(),
						flightName,
						highestGlobalVersion,
						flight.GlobalVersion
					});
					return;
				}
				ULS.SendTraceTag(22812300U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "{0} Setting flight {1} (globalVersion:{2}) did not increase the highest global version ({3})", new object[]
				{
					FlightHelper.GetCurrentAppDomain(),
					flightName,
					flight.GlobalVersion,
					highestGlobalVersion
				});
			});
			return flight;
		}

		// Token: 0x0601112D RID: 69933 RVA: 0x0069D368 File Offset: 0x0069B568
		private static bool ShouldUpdateFoRFlight(SPFlight flight, int flightVersion, string flightName, string configuration)
		{
			bool flag = true;
			if (flightVersion < flight.flightVersion)
			{
				ULS.SendTraceTag(22812301U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, "{0} Warning: Try to set flight Name / Id ({1} / {2})  to a flight version ({3}) less than its current flight version ({4})", new object[]
				{
					FlightHelper.GetCurrentAppDomain(),
					flightName,
					flight.flightId,
					flightVersion,
					flight.flightVersion
				});
				flag = false;
			}
			else if (flightVersion == flight.flightVersion)
			{
				string text = SPFlight.CalculateSHA1(flight.Configuration);
				string text2 = SPFlight.CalculateSHA1(configuration);
				if (text.Equals(text2))
				{
					ULS.SendTraceTag(22812302U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.High, "{0} Warning: Try to set flight Name / Id ({1} / {2})  to a flight version ({3}) equal to its current flight version ({4}) and their content hash are equal as well.", new object[]
					{
						FlightHelper.GetCurrentAppDomain(),
						flightName,
						flight.flightId,
						flightVersion,
						flight.flightVersion
					});
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x0601112E RID: 69934 RVA: 0x0069D454 File Offset: 0x0069B654
		private static string CalculateSHA1(string text)
		{
			string text2 = string.Empty;
			HashAlgorithm hashAlgorithm = HashAlgorithm.Create("SHA1");
			byte[] array = hashAlgorithm.ComputeHash(Encoding.UTF8.GetBytes(text));
			if (array != null)
			{
				text2 = BitConverter.ToString(array);
				text2 = text2.Replace("-", string.Empty);
			}
			else
			{
				text2 = string.Empty;
			}
			return text2;
		}

		// Token: 0x0601112F RID: 69935 RVA: 0x0069D4A8 File Offset: 0x0069B6A8
		private static string GetFlightName(string configuration)
		{
			VariantObjectStoreContainer variantObjectStoreContainer = VariantObjectStoreContainerFactory.Default.Create();
			variantObjectStoreContainer.RegisterDataLoader(new StringDataLoader("SPFlight.GetFlightName(configuration)", configuration));
			IDictionary<string, IFlight> objectsOfType = variantObjectStoreContainer.GetCurrentSnapshot().GetResolvedObjectProvider("SPFlight.GetFlightName(configuration)").GetObjectsOfType<IFlight>();
			if (objectsOfType.Count != 1)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Configuration file must contain one section of type IFlight (found {0})", new object[] { objectsOfType.Count }));
			}
			IFlight value = objectsOfType.First<KeyValuePair<string, IFlight>>().Value;
			FlightHelper.Validate(value);
			return value.Name;
		}

		// Token: 0x06011130 RID: 69936 RVA: 0x0069D538 File Offset: 0x0069B738
		internal static void RemoveFlight(string flightName, long? globalVersion = null)
		{
			if (globalVersion != null && SPFlightGlobalVersion.GetHighestGlobalVersion() < globalVersion)
			{
				SPFlightGlobalVersion.SetHighestGlobalVersion(globalVersion.Value);
			}
			SPFlight flight = SPFlight.GetFlight(flightName);
			if (flight != null)
			{
				flight.Delete();
			}
		}

		// Token: 0x06011131 RID: 69937 RVA: 0x0069D590 File Offset: 0x0069B790
		internal static void RemoveFoRFlight(string flightName)
		{
			SPFlight flight = SPFlight.GetFlight(flightName);
			if (flight != null)
			{
				flight.Delete();
				SPFlightGlobalVersion.IncrementHighestFoRGlobalVersion();
			}
		}

		// Token: 0x06011132 RID: 69938 RVA: 0x0069D5BC File Offset: 0x0069B7BC
		internal static SPFlight GetFlight(string flightName)
		{
			SPFarm local = SPFarm.Local;
			if (local == null)
			{
				throw new InvalidOperationException("Operation failed.  The local farm cannot be found.");
			}
			return local.GetChild<SPFlight>(flightName);
		}

		// Token: 0x170053CB RID: 21451
		// (get) Token: 0x06011133 RID: 69939 RVA: 0x0069D5EC File Offset: 0x0069B7EC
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

		// Token: 0x170053CC RID: 21452
		// (get) Token: 0x06011134 RID: 69940 RVA: 0x0069D624 File Offset: 0x0069B824
		internal static SPFlight FlightWithMaxVersion
		{
			get
			{
				SPFlightCollection flights = SPFlight.Flights;
				if (flights != null && SPFlight.Flights.Count<SPFlight>() > 0)
				{
					return flights.OrderByDescending<SPFlight, long>((SPFlight flight) => flight.GlobalVersion).First<SPFlight>();
				}
				return null;
			}
		}

		// Token: 0x170053CD RID: 21453
		// (get) Token: 0x06011135 RID: 69941 RVA: 0x0069D671 File Offset: 0x0069B871
		// (set) Token: 0x06011136 RID: 69942 RVA: 0x0069D679 File Offset: 0x0069B879
		public string Configuration
		{
			get
			{
				return this.configuration;
			}
			private set
			{
				this.configuration = value;
			}
		}

		// Token: 0x170053CE RID: 21454
		// (get) Token: 0x06011137 RID: 69943 RVA: 0x0069D682 File Offset: 0x0069B882
		// (set) Token: 0x06011138 RID: 69944 RVA: 0x0069D68A File Offset: 0x0069B88A
		public long GlobalVersion
		{
			get
			{
				return this.m_globalVersion;
			}
			private set
			{
				this.m_globalVersion = value;
			}
		}

		// Token: 0x170053CF RID: 21455
		// (get) Token: 0x06011139 RID: 69945 RVA: 0x0069D693 File Offset: 0x0069B893
		public DateTime LastUpdatedTime
		{
			get
			{
				return base.LastUpdateInfo.Time;
			}
		}

		// Token: 0x170053D0 RID: 21456
		// (get) Token: 0x0601113A RID: 69946 RVA: 0x0069D6A0 File Offset: 0x0069B8A0
		// (set) Token: 0x0601113B RID: 69947 RVA: 0x0069D6A8 File Offset: 0x0069B8A8
		public int FlightId
		{
			get
			{
				return this.flightId;
			}
			private set
			{
				this.flightId = value;
			}
		}

		// Token: 0x170053D1 RID: 21457
		// (get) Token: 0x0601113C RID: 69948 RVA: 0x0069D6B1 File Offset: 0x0069B8B1
		// (set) Token: 0x0601113D RID: 69949 RVA: 0x0069D6B9 File Offset: 0x0069B8B9
		public int FlightVersion
		{
			get
			{
				return this.flightVersion;
			}
			private set
			{
				this.flightVersion = value;
			}
		}

		// Token: 0x170053D2 RID: 21458
		// (get) Token: 0x0601113E RID: 69950 RVA: 0x0069D6C2 File Offset: 0x0069B8C2
		// (set) Token: 0x0601113F RID: 69951 RVA: 0x0069D6CA File Offset: 0x0069B8CA
		internal long FlightGlobalVersion
		{
			get
			{
				return this.flightGlobalVersion;
			}
			private set
			{
				this.flightGlobalVersion = value;
			}
		}

		// Token: 0x170053D3 RID: 21459
		// (get) Token: 0x06011140 RID: 69952 RVA: 0x0069D6D3 File Offset: 0x0069B8D3
		// (set) Token: 0x06011141 RID: 69953 RVA: 0x0069D6DB File Offset: 0x0069B8DB
		internal string FeatureName
		{
			get
			{
				return this.featureName;
			}
			private set
			{
				this.featureName = value;
			}
		}

		// Token: 0x170053D4 RID: 21460
		// (get) Token: 0x06011142 RID: 69954 RVA: 0x0069D6E4 File Offset: 0x0069B8E4
		// (set) Token: 0x06011143 RID: 69955 RVA: 0x0069D6EC File Offset: 0x0069B8EC
		internal string FeatureConfiguration
		{
			get
			{
				return this.featureConfiguration;
			}
			private set
			{
				this.featureConfiguration = value;
			}
		}

		// Token: 0x0400AEFE RID: 44798
		private static readonly Guid FlightContentHashComparisonKillSwitch = new Guid("71df04cb-da08-4143-b1e8-f406598ef653");

		// Token: 0x0400AEFF RID: 44799
		private static readonly Guid FixConcurrencyIssueForKillSwitch = new Guid("a8dbac25-d6e5-4d2e-8d62-c5d22308761d");

		// Token: 0x0400AF00 RID: 44800
		private static readonly Guid FlightIgnoreSDChangesKillSwitch = new Guid("ea98e45a-fc6b-46d1-a106-06050b780ad3");

		// Token: 0x0400AF01 RID: 44801
		private static readonly Guid AutoReserveFeature_KillSwitch = new Guid("ba86e79c-ea89-4d86-a26a-b32c9fe0fcfe");

		// Token: 0x0400AF02 RID: 44802
		[Persisted]
		private string configuration;

		// Token: 0x0400AF03 RID: 44803
		[Persisted]
		private long m_globalVersion;

		// Token: 0x0400AF04 RID: 44804
		[Persisted]
		private int flightId;

		// Token: 0x0400AF05 RID: 44805
		[Persisted]
		private int flightVersion;

		// Token: 0x0400AF06 RID: 44806
		[Persisted]
		private long flightGlobalVersion;

		// Token: 0x0400AF07 RID: 44807
		[Persisted]
		private string featureName;

		// Token: 0x0400AF08 RID: 44808
		[Persisted]
		private string featureConfiguration;
	}
}
