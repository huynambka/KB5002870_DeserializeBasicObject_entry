using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A7C RID: 2684
	[Guid("0244D4D3-80D6-4b31-B576-9AD89C58E083")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPWebServiceInstance : SPServiceInstance
	{
		// Token: 0x17002134 RID: 8500
		// (get) Token: 0x060072BE RID: 29374 RVA: 0x0034D3DA File Offset: 0x0034B5DA
		// (set) Token: 0x060072BF RID: 29375 RVA: 0x0034D3E2 File Offset: 0x0034B5E2
		public bool DisableLocalHttpThrottling
		{
			get
			{
				return this.m_DisableLocalHttpThrottling;
			}
			set
			{
				this.m_DisableLocalHttpThrottling = value;
			}
		}

		// Token: 0x17002135 RID: 8501
		// (get) Token: 0x060072C0 RID: 29376 RVA: 0x0034D3EB File Offset: 0x0034B5EB
		public override string TypeName
		{
			get
			{
				if (this.Name == SPConstants.AdminObjectName)
				{
					return SPResource.GetString("CentralAdministrationDisplayName", new object[0]);
				}
				return SPResource.GetString("WssServiceInstanceTypeName", new object[0]);
			}
		}

		// Token: 0x17002136 RID: 8502
		// (get) Token: 0x060072C1 RID: 29377 RVA: 0x0034D420 File Offset: 0x0034B620
		public static SPWebServiceInstance LocalContent
		{
			get
			{
				SPServer local = SPServer.Local;
				if (local == null)
				{
					return null;
				}
				return local.ServiceInstances.GetValue<SPWebServiceInstance>();
			}
		}

		// Token: 0x17002137 RID: 8503
		// (get) Token: 0x060072C2 RID: 29378 RVA: 0x0034D44C File Offset: 0x0034B64C
		public static SPWebServiceInstance LocalAdministration
		{
			get
			{
				SPServer local = SPServer.Local;
				if (local == null)
				{
					return null;
				}
				return local.ServiceInstances.GetValue<SPWebServiceInstance>(SPConstants.AdminObjectName);
			}
		}

		// Token: 0x060072C3 RID: 29379 RVA: 0x0034D47A File Offset: 0x0034B67A
		public SPWebServiceInstance()
		{
		}

		// Token: 0x060072C4 RID: 29380 RVA: 0x0034D482 File Offset: 0x0034B682
		public SPWebServiceInstance(string name, SPServer server, SPWebService service)
			: base(name, server, service)
		{
		}

		// Token: 0x060072C5 RID: 29381 RVA: 0x0034D490 File Offset: 0x0034B690
		public override void Provision()
		{
			SPObjectStatus status = this.Status;
			this.Status = SPObjectStatus.Provisioning;
			this.Update();
			try
			{
				this.ConfigureMsipc();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6112155U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Error when configure MSIPC. Ignore it. Exception is: {0}", new object[] { ex.ToString() }));
			}
			try
			{
				string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath(string.Empty, 15);
				if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
				{
					SPApplicationHostConfiguration.EnsureGlobalConfiguration(versionedGenericSetupPath);
				}
				else
				{
					SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
					if (!administrationOperation.DoIisGlobalConfiguration(versionedGenericSetupPath))
					{
						throw new InvalidOperationException();
					}
				}
				foreach (SPApplicationPool spapplicationPool in (base.Service as SPWebService).ApplicationPools)
				{
					spapplicationPool.Provision();
				}
				foreach (SPWebApplication spwebApplication in (base.Service as SPWebService).WebApplications)
				{
					spwebApplication.Provision();
				}
				SPSolution.DeployGlobalWfeSolutions(base.Farm);
				base.Provision();
			}
			catch
			{
				this.Status = status;
				this.Update();
				throw;
			}
		}

		// Token: 0x060072C6 RID: 29382 RVA: 0x0034D5F8 File Offset: 0x0034B7F8
		public override void Unprovision()
		{
			this.Status = SPObjectStatus.Unprovisioning;
			this.Update();
			foreach (SPWebApplication spwebApplication in (base.Service as SPWebService).WebApplications)
			{
				spwebApplication.Unprovision();
			}
			base.Unprovision();
		}

		// Token: 0x060072C7 RID: 29383 RVA: 0x0034D664 File Offset: 0x0034B864
		public override bool ShouldProvision(SPServerRole serverRole)
		{
			return !(this.Name == SPConstants.AdminObjectName) && (SPServerRole.SingleServerFarm == serverRole || SPServerRole.Application == serverRole || SPServerRole.WebFrontEnd == serverRole || SPServerRole.Custom == serverRole);
		}

		// Token: 0x060072C8 RID: 29384 RVA: 0x0034D68C File Offset: 0x0034B88C
		private void ConfigureMsipc()
		{
			string text;
			string text2;
			int num;
			int num2;
			bool flag;
			if (SPUtility.TryGetGridInformation(SPFarm.Local, out text, out text2, out num, out num2, out flag))
			{
				bool flag2 = string.Equals(text, "DataCenter", StringComparison.OrdinalIgnoreCase) && (string.Equals(text2, "ProdBubble", StringComparison.OrdinalIgnoreCase) || string.Equals(text2, "Prod", StringComparison.OrdinalIgnoreCase));
				bool flag3 = string.Equals(text, "DataCenter", StringComparison.OrdinalIgnoreCase) && string.Equals(text2, "EDog", StringComparison.OrdinalIgnoreCase);
				if (!flag2 && !flag3)
				{
					ULS.SendTraceTag(6112157U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "No need to configure MSIPC - target environment: {0}, target environment subtype: {1} ", new object[] { text, text2 }));
					return;
				}
				string localMachineRegistryValue = Microsoft.SharePoint.Utilities.SPUtilityInternal.GetLocalMachineRegistryValue<string>("SOFTWARE\\Microsoft\\MSIPC\\CurrentVersion", "InstallLocation", "");
				if (Directory.Exists("C:\\Program Files\\Active Directory Rights Management Services Client 2.1\\"))
				{
					string text3 = Path.Combine("C:\\Program Files\\Active Directory Rights Management Services Client 2.1\\", "MsipcHostNameRedirection.dat");
					string text4 = (flag3 ? Path.Combine("C:\\Program Files\\Active Directory Rights Management Services Client 2.1\\", "MsipcHostNameRedirection.dat.edog") : Path.Combine("C:\\Program Files\\Active Directory Rights Management Services Client 2.1\\", "MsipcHostNameRedirection.dat.prod"));
					ULS.SendTraceTag(9196436U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Trying to copy {0} to {1}", new object[] { text4, text3 }));
					this.CopyFile(text4, text3);
					ULS.SendTraceTag(9196437U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Successfully copied {0} to {1}", new object[] { text4, text3 }));
				}
				else
				{
					ULS.SendTraceTag(9196438U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Skipping MSIPC installation folder: C:\\Program Files\\Active Directory Rights Management Services Client 2.1\\");
				}
				if (Directory.Exists("C:\\Program Files\\Active Directory Rights Management Services Client 2.0\\"))
				{
					string text5 = Path.Combine("C:\\Program Files\\Active Directory Rights Management Services Client 2.0\\", "msipcextension.dll");
					string text6 = (flag3 ? Path.Combine("C:\\Program Files\\Active Directory Rights Management Services Client 2.0\\", "msipcextension.dll.edog") : Path.Combine("C:\\Program Files\\Active Directory Rights Management Services Client 2.0\\", "msipcextension.dll.prod"));
					ULS.SendTraceTag(9196439U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Trying to copy {0} to {1}", new object[] { text6, text5 }));
					this.CopyFile(text6, text5);
					ULS.SendTraceTag(9196440U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Successfully copied {0} to {1}", new object[] { text6, text5 }));
				}
				else
				{
					ULS.SendTraceTag(9196441U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Skipping MSIPC installation folder: C:\\Program Files\\Active Directory Rights Management Services Client 2.0\\");
				}
				if (!string.Equals(localMachineRegistryValue, "C:\\Program Files\\Active Directory Rights Management Services Client 2.0\\", StringComparison.InvariantCultureIgnoreCase) && !string.Equals(localMachineRegistryValue, "C:\\Program Files\\Active Directory Rights Management Services Client 2.1\\", StringComparison.InvariantCultureIgnoreCase))
				{
					string text7 = Path.Combine("C:\\Program Files\\Active Directory Rights Management Services Client 2.1\\", "MsipcHostNameRedirection.dat");
					if (File.Exists(text7))
					{
						string text8 = Path.Combine(localMachineRegistryValue, "MsipcHostNameRedirection.dat");
						ULS.SendTraceTag(9196442U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Trying to copy {0} to {1}", new object[] { text7, text8 }));
						this.CopyFile(text7, text8);
						ULS.SendTraceTag(9196443U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Successfully copied {0} to {1}", new object[] { text7, text8 }));
					}
					else
					{
						ULS.SendTraceTag(9196444U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Skipping MSIPC config file: " + text7);
					}
					string text9 = Path.Combine("C:\\Program Files\\Active Directory Rights Management Services Client 2.0\\", "msipcextension.dll");
					if (File.Exists(text9))
					{
						string text10 = Path.Combine(localMachineRegistryValue, "msipcextension.dll");
						ULS.SendTraceTag(9196445U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Trying to copy {0} to {1}", new object[] { text9, text10 }));
						this.CopyFile(text9, text10);
						ULS.SendTraceTag(9196446U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Successfully copied {0} to {1}", new object[] { text9, text10 }));
						return;
					}
					ULS.SendTraceTag(9196447U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Skipping MSIPC config file: " + text9);
					return;
				}
			}
			else
			{
				ULS.SendTraceTag(6112160U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Failed to get grid information (target environment). Do not configure MSIPC.");
			}
		}

		// Token: 0x060072C9 RID: 29385 RVA: 0x0034DAB8 File Offset: 0x0034BCB8
		private void CopyFile(string sourceFilePath, string destFilePath)
		{
			if (!File.Exists(sourceFilePath))
			{
				string text = "Source file does not exist when trying to copy: " + sourceFilePath;
				ULS.SendTraceTag(6112161U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, text);
				throw new SPException(text);
			}
			if (!SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
				if (!administrationOperation.DoFileCopy(sourceFilePath, destFilePath, true))
				{
					throw new SPException(string.Format(CultureInfo.InvariantCulture, "Error occured while copying the file in the admin service: {0} to {1}", new object[] { sourceFilePath, destFilePath }));
				}
			}
			else
			{
				if (File.Exists(destFilePath))
				{
					string text2 = destFilePath + Guid.NewGuid();
					ULS.SendTraceTag(6112162U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Backup the destination file that already exists: " + text2);
					File.Copy(destFilePath, text2, true);
				}
				File.Copy(sourceFilePath, destFilePath, true);
			}
		}

		// Token: 0x04004291 RID: 17041
		[Persisted]
		private bool m_DisableLocalHttpThrottling;
	}
}
