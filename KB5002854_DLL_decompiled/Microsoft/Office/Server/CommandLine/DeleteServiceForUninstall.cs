using System;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.Win32;

namespace Microsoft.Office.Server.CommandLine;

internal class DeleteServiceForUninstall : CommandBase
{
	private const string ServicesRegistrykey = "SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS\\Services";

	public override string HelpMessage => "-servicetype <assembly qualified name of the service>\r\n        [-servicename]\r\n        [-force]";

	public override void MakeDefaultParameters()
	{
		base.Parameters.Add("servicetype", new Parameter("servicetype", new Field(null, required: true)));
		base.Parameters.Add("servicename", new Parameter("servicename", new Field(null, required: false)));
		base.Parameters.Add("force", new Parameter("force", new Field(null, required: false)));
	}

	public override void Execute()
	{
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Invalid comparison between Unknown and I4
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Invalid comparison between Unknown and I4
		ULS.SendTraceTag(959998053u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "Executing delete service command");
		m_Outcome = Result.Error;
		string value = base.Parameters["servicename"].GetValue(0);
		string value2 = base.Parameters["servicetype"].GetValue(0);
		bool flag = base.Parameters["force"].GetValue() != null;
		try
		{
			SPFarm local = SPFarm.Local;
			if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
			{
				throw new InvalidOperationException(StringResourceManager.GetString("LocalFarmNotFound"));
			}
			SPServer local2 = SPServer.Local;
			if ((SPPersistedObject)(object)local2 == (SPPersistedObject)null)
			{
				throw new InvalidOperationException(StringResourceManager.GetString("LocalServerNotFound"));
			}
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS\\Services"))
			{
				if (registryKey == null)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString("RegistryKeyNotFound"), new object[1] { "SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS\\Services" }));
				}
				string[] subKeyNames = registryKey.GetSubKeyNames();
				bool flag2 = false;
				string[] array = subKeyNames;
				foreach (string text in array)
				{
					if (text.Equals(value2, StringComparison.OrdinalIgnoreCase))
					{
						flag2 = true;
						ULS.SendTraceTag(959998054u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "Service {0} was found under the Services registry key", value2);
						break;
					}
				}
				if (!flag2)
				{
					throw new InvalidOperationException(StringResourceManager.GetString("ServiceNotDeletable"));
				}
				SPServiceCollection services = local.Services;
				SPService val = null;
				foreach (SPService item in (SPPersistedObjectCollection<SPService>)(object)services)
				{
					string fullName = ((object)item).GetType().FullName;
					string name = ((SPPersistedObject)item).Name;
					if (fullName.Equals(value2, StringComparison.OrdinalIgnoreCase) && (string.IsNullOrEmpty(name) || (!string.IsNullOrEmpty(value) && name.Equals(value, StringComparison.OrdinalIgnoreCase))))
					{
						ULS.SendTraceTag(959998055u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "Service {0} was found in the farm", value2);
						val = item;
						break;
					}
				}
				if (!((SPPersistedObject)(object)val != (SPPersistedObject)null))
				{
					throw new InvalidOperationException(StringResourceManager.GetString("ServiceNotInstalled"));
				}
				SPServiceInstanceDependencyCollection instances = val.Instances;
				bool flag3 = true;
				foreach (SPServiceInstance item2 in (SPPersistedObjectCollection<SPServiceInstance>)(object)instances)
				{
					if ((int)((SPPersistedObject)item2).Status != 2 && (int)((SPPersistedObject)item2).Status != 1)
					{
						flag3 = false;
					}
				}
				if (flag3)
				{
					ULS.SendTraceTag(959998056u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "Service {0} has been unprovisioned. All instances for service {1} will be removed.", value2);
				}
				if (flag)
				{
					ULS.SendTraceTag(959998057u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "User chose the force option. All instances for service {0} will be removed.", value2);
				}
				if (!flag3 && !flag)
				{
					throw new InvalidOperationException(StringResourceManager.GetString("ServiceNotUnprovisioned"));
				}
				ULS.SendTraceTag(959998058u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "Removing all instances for service {0} from the config DB.", value2);
				foreach (SPServiceInstance item3 in (SPPersistedObjectCollection<SPServiceInstance>)(object)instances)
				{
					ULS.SendTraceTag(959998059u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "Removing service instance {0} (Id {1}).", ((SPPersistedObject)item3).Name, ((SPPersistedObject)item3).Id);
					((SPPersistedChildCollection<SPServiceInstance>)(object)local2.ServiceInstances).Remove(((SPPersistedObject)item3).Id);
				}
				ULS.SendTraceTag(959998060u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "Removing service {0} from the farm.", value2);
				((SPPersistedChildCollection<SPService>)(object)services).Remove(((SPPersistedObject)val).Id);
			}
			m_Outcome = Result.Success;
		}
		catch (Exception ex)
		{
			m_OutputBuilder.Append(ex.Message);
		}
		ULS.SendTraceTag(959998061u, ULSCat.msoulscat_OSRV_SetupUpgrade, ULSTraceLevel.High, "Done executing delete service command");
	}
}
