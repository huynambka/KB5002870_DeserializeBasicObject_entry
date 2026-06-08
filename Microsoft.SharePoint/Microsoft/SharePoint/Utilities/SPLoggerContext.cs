using System;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Threading;
using Cil;
using Cil.SharepointOnline;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020AF RID: 8367
	internal class SPLoggerContext : SharePointLoggerContext
	{
		// Token: 0x1700626E RID: 25198
		// (get) Token: 0x060148A4 RID: 84132 RVA: 0x007F3ECD File Offset: 0x007F20CD
		// (set) Token: 0x060148A5 RID: 84133 RVA: 0x007F3ED5 File Offset: 0x007F20D5
		[LoggingField(SchemaName = "svc_farmType", FieldType = FieldType.Dimension, MdmName = "__FarmType")]
		public string FarmType { get; private set; }

		// Token: 0x1700626F RID: 25199
		// (get) Token: 0x060148A6 RID: 84134 RVA: 0x007F3EDE File Offset: 0x007F20DE
		public Guid ContextCorrelationId
		{
			get
			{
				return ULS.CorrelationGetVisibleID();
			}
		}

		// Token: 0x17006270 RID: 25200
		// (get) Token: 0x060148A7 RID: 84135 RVA: 0x007F3EE5 File Offset: 0x007F20E5
		// (set) Token: 0x060148A8 RID: 84136 RVA: 0x007F3EED File Offset: 0x007F20ED
		[LoggingField(SchemaName = "spMajorBuildNumber", FieldType = FieldType.Dimension)]
		public string SPMajorBuildNumber { get; private set; }

		// Token: 0x17006271 RID: 25201
		// (get) Token: 0x060148A9 RID: 84137 RVA: 0x007F3EF6 File Offset: 0x007F20F6
		// (set) Token: 0x060148AA RID: 84138 RVA: 0x007F3EFE File Offset: 0x007F20FE
		[LoggingField(SchemaName = "spFullBuildNumber")]
		public string SPFullBuildNumber { get; private set; }

		// Token: 0x060148AB RID: 84139 RVA: 0x007F3F10 File Offset: 0x007F2110
		public SPLoggerContext()
		{
			this.assemblyProductVersion = string.Empty;
			this.Refresh();
			this.contextRefreshTimer = new Timer(delegate(object _)
			{
				this.Refresh();
			}, null, 60000, 60000);
		}

		// Token: 0x060148AC RID: 84140 RVA: 0x007F3F60 File Offset: 0x007F2160
		private void RetrieveContext()
		{
			string text;
			if (!this.TryGetFromRegistry("MONITORING_ISRECOVERY", out text) && !this.TryGetFromEnvironmentVariable("MONITORING_ISRECOVERY", out text))
			{
				text = "Unknown";
			}
			this.FarmType = text;
			if (!SPKillSwitch.IsActivated(SPLoggerContext.RetrieveAssemblyProductVersionKillSwitch, "3/21/2018", "MI6 SPLoggerContext Assembly Version"))
			{
				if (string.IsNullOrEmpty(this.assemblyProductVersion))
				{
					this.assemblyProductVersion = this.GetAssemblyProductVersion();
				}
			}
			else
			{
				this.assemblyProductVersion = string.Empty;
			}
			if (!SPKillSwitch.IsActivated(SPLoggerContext.RetrieveSPOVersionKillSwitch, "3/21/2018", "MI6 SPLoggerContext SPOVersion"))
			{
				this.PopulateBuildNumber();
				return;
			}
			this.SPFullBuildNumber = string.Empty;
			this.SPMajorBuildNumber = string.Empty;
		}

		// Token: 0x060148AD RID: 84141 RVA: 0x007F4008 File Offset: 0x007F2208
		private void PopulateBuildNumber()
		{
			try
			{
				string empty;
				if (!this.TryGetFromRegistry("SPOVersion", out empty) && !this.TryGetFromEnvironmentVariable("SPOVersion", out empty))
				{
					empty = string.Empty;
				}
				string text;
				DateTime dateTime;
				this.ParseSpoVersion(empty, out text, out dateTime);
				if (string.IsNullOrEmpty(text))
				{
					this.SPFullBuildNumber = "Unknown";
					this.SPMajorBuildNumber = "Unknown";
				}
				else if ((DateTime.Now - dateTime).Days > 30)
				{
					if (DateTime.MinValue == dateTime)
					{
						this.SPMajorBuildNumber = "Unknown";
					}
					else
					{
						this.SPMajorBuildNumber = "Stale";
					}
					this.SPFullBuildNumber = text;
				}
				else
				{
					this.SPFullBuildNumber = text;
					this.SPMajorBuildNumber = this.ExtractMajorVersionFromBuildNumber(text);
				}
				if (!string.IsNullOrEmpty(this.assemblyProductVersion) && !this.CheckMajorMinorMatch())
				{
					SPLogger.LogEvent(new SPAssemblyVersionMetricEvent(this.assemblyProductVersion), SPLogLevel.Information, "PopulateBuildNumber", "d:\\dbs\\el\\zlt\\dev\\otools\\inc\\sts\\stsom\\utilities\\SPLogger.cs", 302);
				}
			}
			catch (Exception ex)
			{
				SPLogger.SendHighTraceTag(TaggingUtilities.ReserveTag(36734212U), "Exception thrown while retrieving build number information: {0}", new object[] { ex });
			}
		}

		// Token: 0x060148AE RID: 84142 RVA: 0x007F412C File Offset: 0x007F232C
		private bool CheckMajorMinorMatch()
		{
			if (!string.IsNullOrEmpty(this.SPFullBuildNumber) && !string.IsNullOrEmpty(this.assemblyProductVersion))
			{
				string[] array = this.SPFullBuildNumber.Split(new char[] { '.' });
				string[] array2 = this.assemblyProductVersion.Split(new char[] { '.' });
				if (array.Length == array2.Length && array.Length == 4)
				{
					return array[2] == array2[2] && array[3] == array2[3];
				}
			}
			return false;
		}

		// Token: 0x060148AF RID: 84143 RVA: 0x007F41B0 File Offset: 0x007F23B0
		private void Refresh()
		{
			if (!SPKillSwitch.IsActivated(SPLoggerContext.RefreshTimerKillSwitch, "2/1/2018", "MI6 SPLoggerContext Refresh"))
			{
				try
				{
					SPLogger.SendHighTraceTag(TaggingUtilities.ReserveTag(22423071U), "Capturing SPLogger Context", new object[0]);
					this.RetrieveContext();
					SPLogger.SendHighTraceTag(TaggingUtilities.ReserveTag(22423072U), "Captured SPLogger Context: {0}", new object[] { this });
				}
				catch (Exception ex)
				{
					SPLogger.SendHighTraceTag(TaggingUtilities.ReserveTag(22423073U), "Exception thrown while refreshing SPLogger's context: {0}", new object[] { ex });
				}
			}
		}

		// Token: 0x060148B0 RID: 84144 RVA: 0x007F4248 File Offset: 0x007F2448
		private bool TryGetFromRegistry(string registryName, out string retrievedValue)
		{
			retrievedValue = null;
			try
			{
				using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("Software\\AzureMA"))
				{
					if (registryKey != null)
					{
						string text = registryKey.GetValue(registryName) as string;
						if (text != null)
						{
							retrievedValue = text;
							return true;
						}
					}
				}
			}
			catch (Exception ex)
			{
				SPLogger.SendHighTraceTag(TaggingUtilities.ReserveTag(36734213U), "Exception thrown while retrieving from registry: {0}", new object[] { ex });
				return false;
			}
			return false;
		}

		// Token: 0x060148B1 RID: 84145 RVA: 0x007F42D8 File Offset: 0x007F24D8
		private bool TryGetFromEnvironmentVariable(string variableName, out string retrievedValue)
		{
			retrievedValue = null;
			try
			{
				retrievedValue = global::System.Environment.GetEnvironmentVariable(variableName, EnvironmentVariableTarget.Machine);
			}
			catch (Exception ex)
			{
				SPLogger.SendHighTraceTag(TaggingUtilities.ReserveTag(36734214U), "Exception thrown while retrieving environment variable: {0}", new object[] { ex });
				return false;
			}
			return retrievedValue != null;
		}

		// Token: 0x060148B2 RID: 84146 RVA: 0x007F4334 File Offset: 0x007F2534
		private void ParseSpoVersion(string spoVersion, out string buildNumber, out DateTime date)
		{
			buildNumber = string.Empty;
			date = DateTime.MinValue;
			if (string.IsNullOrEmpty(spoVersion))
			{
				return;
			}
			string[] array = spoVersion.Split(new char[] { ',' });
			if (array.Length != 2)
			{
				return;
			}
			buildNumber = array[0];
			DateTime.TryParse(array[1], CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
		}

		// Token: 0x060148B3 RID: 84147 RVA: 0x007F438C File Offset: 0x007F258C
		private string ExtractMajorVersionFromBuildNumber(string fullBuildNumber)
		{
			if (!string.IsNullOrEmpty(fullBuildNumber))
			{
				string[] array = fullBuildNumber.Split(new char[] { '.' });
				if (array.Length == 4)
				{
					return array[2];
				}
			}
			return string.Empty;
		}

		// Token: 0x060148B4 RID: 84148 RVA: 0x007F43C4 File Offset: 0x007F25C4
		private string GetAssemblyProductVersion()
		{
			string text = "Unknown";
			try
			{
				Assembly executingAssembly = Assembly.GetExecutingAssembly();
				FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(executingAssembly.Location);
				text = versionInfo.ProductVersion;
			}
			catch (Exception ex)
			{
				SPLogger.SendHighTraceTag(TaggingUtilities.ReserveTag(36734215U), "Exception thrown while retrieving Assembly Product Version: {0}", new object[] { ex });
			}
			return text;
		}

		// Token: 0x060148B5 RID: 84149 RVA: 0x007F442C File Offset: 0x007F262C
		public override string ToString()
		{
			return string.Format("{{ FarmType = \"{0}\", CorrelationId = \"{1}\", SPFullBuildNumber = \"{2}\" }}", this.FarmType, this.ContextCorrelationId, this.SPFullBuildNumber);
		}

		// Token: 0x0400D6A9 RID: 54953
		private const int ContextRefreshPeriod = 60000;

		// Token: 0x0400D6AA RID: 54954
		private const string AzureMARegistryKey = "Software\\AzureMA";

		// Token: 0x0400D6AB RID: 54955
		private const string FarmTypeRegistryKey = "MONITORING_ISRECOVERY";

		// Token: 0x0400D6AC RID: 54956
		private const string FarmTypeEnvironmentVariable = "MONITORING_ISRECOVERY";

		// Token: 0x0400D6AD RID: 54957
		private const string SpoVersionRegistryKey = "SPOVersion";

		// Token: 0x0400D6AE RID: 54958
		private const string SpoVersionEnvironmentvariable = "SPOVersion";

		// Token: 0x0400D6AF RID: 54959
		private const string UnknownFarmType = "Unknown";

		// Token: 0x0400D6B0 RID: 54960
		private const string UnknownBuildNumber = "Unknown";

		// Token: 0x0400D6B1 RID: 54961
		private const string StaleBuildNumber = "Stale";

		// Token: 0x0400D6B2 RID: 54962
		private const int BuildMaxAgeDays = 30;

		// Token: 0x0400D6B3 RID: 54963
		private string assemblyProductVersion;

		// Token: 0x0400D6B4 RID: 54964
		private Timer contextRefreshTimer;

		// Token: 0x0400D6B5 RID: 54965
		private static readonly Guid RefreshTimerKillSwitch = new Guid("4efcffe9-1f97-49a9-8a8f-7f61b53dbd9e");

		// Token: 0x0400D6B6 RID: 54966
		private static readonly Guid RetrieveAssemblyProductVersionKillSwitch = new Guid("5a19510d-7d9f-4a76-b38a-46c282135168");

		// Token: 0x0400D6B7 RID: 54967
		private static readonly Guid RetrieveSPOVersionKillSwitch = new Guid("0d59cd4e-7d3c-49a5-9fa1-7d979c4a807c");
	}
}
