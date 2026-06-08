using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000987 RID: 2439
	[Guid("8F252F81-E991-4A30-8AA9-1E69397B62AD")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPProductVersionJobDefinition : SPJobDefinition
	{
		// Token: 0x17001C92 RID: 7314
		// (get) Token: 0x060064E1 RID: 25825 RVA: 0x002F82E0 File Offset: 0x002F64E0
		// (set) Token: 0x060064E2 RID: 25826 RVA: 0x002F83D8 File Offset: 0x002F65D8
		public static bool NeedToCreateJob
		{
			get
			{
				try
				{
					using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS"))
					{
						if (registryKey == null)
						{
							ULS.SendTraceTag(960051317U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Error opening reg key SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS");
							return false;
						}
						object value = registryKey.GetValue(SPProductVersionJobDefinition.NeedCreateRegName);
						if (value == null)
						{
							ULS.SendTraceTag(960051318U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, SPProductVersionJobDefinition.NeedCreateRegName + " not found");
							return false;
						}
						ULS.SendTraceTag(960051319U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, SPProductVersionJobDefinition.NeedCreateRegName + " found: " + value.ToString());
						return value.ToString() != "0";
					}
				}
				catch (SecurityException ex)
				{
					ULS.SendTraceTag(960051320U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Error checking product version job " + ex.Message);
				}
				return false;
			}
			set
			{
				try
				{
					using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS", true))
					{
						if (registryKey == null)
						{
							ULS.SendTraceTag(960051321U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Error opening reg key SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS");
						}
						else
						{
							registryKey.SetValue(SPProductVersionJobDefinition.NeedCreateRegName, value ? "1" : "0");
						}
					}
				}
				catch (SecurityException ex)
				{
					ULS.SendTraceTag(960051322U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "Error setting NeedToCreateJob " + ex.Message);
				}
			}
		}

		// Token: 0x060064E3 RID: 25827 RVA: 0x002F847C File Offset: 0x002F667C
		public SPProductVersionJobDefinition()
		{
		}

		// Token: 0x060064E4 RID: 25828 RVA: 0x002F8484 File Offset: 0x002F6684
		internal SPProductVersionJobDefinition(SPFarm farm, SPServer server)
			: base(SPProductVersionJobDefinition.StartupName + server.Id.ToString(), farm.TimerService, server, SPJobLockType.None)
		{
			base.Schedule = new SPOneTimeSchedule(DateTime.Now);
		}

		// Token: 0x060064E5 RID: 25829 RVA: 0x002F84CD File Offset: 0x002F66CD
		internal SPProductVersionJobDefinition(SPFarm farm)
			: base(SPProductVersionJobDefinition.RegularName, farm.TimerService, null, SPJobLockType.None)
		{
			base.Schedule = SPSchedule.FromString("daily between 00:51:00 and 00:53:00");
		}

		// Token: 0x17001C93 RID: 7315
		// (get) Token: 0x060064E6 RID: 25830 RVA: 0x002F84F4 File Offset: 0x002F66F4
		public override string DisplayName
		{
			get
			{
				if (base.Server == null)
				{
					return SPResource.GetString("RegularProductVersionJobTitle", new object[0]);
				}
				return SPResource.GetString("StartupProductVersionJobTitle", new object[] { base.Server.Address });
			}
		}

		// Token: 0x17001C94 RID: 7316
		// (get) Token: 0x060064E7 RID: 25831 RVA: 0x002F8540 File Offset: 0x002F6740
		public override string Description
		{
			get
			{
				return SPResource.GetString("ProductVersionJobDescription", new object[0]);
			}
		}

		// Token: 0x060064E8 RID: 25832 RVA: 0x002F8554 File Offset: 0x002F6754
		public override void Execute(Guid targetInstanceId)
		{
			if (this.Name != SPProductVersionJobDefinition.RegularName)
			{
				SPAdministrationMutex spadministrationMutex = new SPAdministrationMutex("_MSIExecute");
				ULS.SendTraceTag(1718956082U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Waiting for Installer to finish before checking patches.");
				using (spadministrationMutex.Acquire())
				{
				}
				ULS.SendTraceTag(1718956083U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Finished waiting for Installer; now check patches.");
			}
			Guid id = SPServer.Local.Id;
			SPServerProductInfo.UpdateProductInfoInDatabase(id);
		}

		// Token: 0x060064E9 RID: 25833 RVA: 0x002F85E0 File Offset: 0x002F67E0
		public override void Delete()
		{
			base.Delete();
			if (null != base.Server)
			{
				SPProductVersionJobDefinition.NeedToCreateJob = false;
			}
		}

		// Token: 0x04003C1D RID: 15389
		internal static readonly string RegularName = "job-admin-product-version";

		// Token: 0x04003C1E RID: 15390
		internal static readonly string StartupName = "startup-job-admin-product-version";

		// Token: 0x04003C1F RID: 15391
		private static readonly string NeedCreateRegName = "CreateProductVersionJob";
	}
}
