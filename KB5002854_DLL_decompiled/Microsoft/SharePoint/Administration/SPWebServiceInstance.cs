using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("0244D4D3-80D6-4b31-B576-9AD89C58E083")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPWebServiceInstance : SPServiceInstance
{
	[Persisted]
	private bool m_DisableLocalHttpThrottling;

	public bool DisableLocalHttpThrottling
	{
		get
		{
			return m_DisableLocalHttpThrottling;
		}
		set
		{
			m_DisableLocalHttpThrottling = value;
		}
	}

	public override string TypeName
	{
		get
		{
			if (Name == SPConstants.AdminObjectName)
			{
				return SPResource.GetString("CentralAdministrationDisplayName");
			}
			return SPResource.GetString("WssServiceInstanceTypeName");
		}
	}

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

	public SPWebServiceInstance()
	{
	}

	public SPWebServiceInstance(string name, SPServer server, SPWebService service)
		: base(name, server, service)
	{
	}

	public override void Provision()
	{
		SPObjectStatus status = Status;
		Status = SPObjectStatus.Provisioning;
		Update();
		try
		{
			ConfigureMsipc();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6112155u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Error when configure MSIPC. Ignore it. Exception is: {0}", new object[1] { ex.ToString() }));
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
			foreach (SPApplicationPool applicationPool in (base.Service as SPWebService).ApplicationPools)
			{
				applicationPool.Provision();
			}
			foreach (SPWebApplication webApplication in (base.Service as SPWebService).WebApplications)
			{
				webApplication.Provision();
			}
			SPSolution.DeployGlobalWfeSolutions(base.Farm);
			base.Provision();
		}
		catch
		{
			Status = status;
			Update();
			throw;
		}
	}

	public override void Unprovision()
	{
		Status = SPObjectStatus.Unprovisioning;
		Update();
		foreach (SPWebApplication webApplication in (base.Service as SPWebService).WebApplications)
		{
			webApplication.Unprovision();
		}
		base.Unprovision();
	}

	public override bool ShouldProvision(SPServerRole serverRole)
	{
		if (Name == SPConstants.AdminObjectName)
		{
			return false;
		}
		if (SPServerRole.SingleServerFarm != serverRole && SPServerRole.Application != serverRole && SPServerRole.WebFrontEnd != serverRole)
		{
			return SPServerRole.Custom == serverRole;
		}
		return true;
	}

	private void ConfigureMsipc()
	{
		if (SPUtility.TryGetGridInformation(SPFarm.Local, out var environmentType, out var environmentSubtype, out var _, out var _, out var _))
		{
			bool flag = string.Equals(environmentType, "DataCenter", StringComparison.OrdinalIgnoreCase) && (string.Equals(environmentSubtype, "ProdBubble", StringComparison.OrdinalIgnoreCase) || string.Equals(environmentSubtype, "Prod", StringComparison.OrdinalIgnoreCase));
			bool flag2 = string.Equals(environmentType, "DataCenter", StringComparison.OrdinalIgnoreCase) && string.Equals(environmentSubtype, "EDog", StringComparison.OrdinalIgnoreCase);
			if (!flag && !flag2)
			{
				ULS.SendTraceTag(6112157u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "No need to configure MSIPC - target environment: {0}, target environment subtype: {1} ", new object[2] { environmentType, environmentSubtype }));
				return;
			}
			string localMachineRegistryValue = SPUtilityInternal.GetLocalMachineRegistryValue("SOFTWARE\\Microsoft\\MSIPC\\CurrentVersion", "InstallLocation", "");
			if (Directory.Exists("C:\\Program Files\\Active Directory Rights Management Services Client 2.1\\"))
			{
				string text = Path.Combine("C:\\Program Files\\Active Directory Rights Management Services Client 2.1\\", "MsipcHostNameRedirection.dat");
				string text2 = (flag2 ? Path.Combine("C:\\Program Files\\Active Directory Rights Management Services Client 2.1\\", "MsipcHostNameRedirection.dat.edog") : Path.Combine("C:\\Program Files\\Active Directory Rights Management Services Client 2.1\\", "MsipcHostNameRedirection.dat.prod"));
				ULS.SendTraceTag(9196436u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Trying to copy {0} to {1}", new object[2] { text2, text }));
				CopyFile(text2, text);
				ULS.SendTraceTag(9196437u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Successfully copied {0} to {1}", new object[2] { text2, text }));
			}
			else
			{
				ULS.SendTraceTag(9196438u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Skipping MSIPC installation folder: C:\\Program Files\\Active Directory Rights Management Services Client 2.1\\");
			}
			if (Directory.Exists("C:\\Program Files\\Active Directory Rights Management Services Client 2.0\\"))
			{
				string text3 = Path.Combine("C:\\Program Files\\Active Directory Rights Management Services Client 2.0\\", "msipcextension.dll");
				string text4 = (flag2 ? Path.Combine("C:\\Program Files\\Active Directory Rights Management Services Client 2.0\\", "msipcextension.dll.edog") : Path.Combine("C:\\Program Files\\Active Directory Rights Management Services Client 2.0\\", "msipcextension.dll.prod"));
				ULS.SendTraceTag(9196439u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Trying to copy {0} to {1}", new object[2] { text4, text3 }));
				CopyFile(text4, text3);
				ULS.SendTraceTag(9196440u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Successfully copied {0} to {1}", new object[2] { text4, text3 }));
			}
			else
			{
				ULS.SendTraceTag(9196441u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Skipping MSIPC installation folder: C:\\Program Files\\Active Directory Rights Management Services Client 2.0\\");
			}
			if (!string.Equals(localMachineRegistryValue, "C:\\Program Files\\Active Directory Rights Management Services Client 2.0\\", StringComparison.InvariantCultureIgnoreCase) && !string.Equals(localMachineRegistryValue, "C:\\Program Files\\Active Directory Rights Management Services Client 2.1\\", StringComparison.InvariantCultureIgnoreCase))
			{
				string text5 = Path.Combine("C:\\Program Files\\Active Directory Rights Management Services Client 2.1\\", "MsipcHostNameRedirection.dat");
				if (File.Exists(text5))
				{
					string text6 = Path.Combine(localMachineRegistryValue, "MsipcHostNameRedirection.dat");
					ULS.SendTraceTag(9196442u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Trying to copy {0} to {1}", new object[2] { text5, text6 }));
					CopyFile(text5, text6);
					ULS.SendTraceTag(9196443u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Successfully copied {0} to {1}", new object[2] { text5, text6 }));
				}
				else
				{
					ULS.SendTraceTag(9196444u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Skipping MSIPC config file: " + text5);
				}
				string text7 = Path.Combine("C:\\Program Files\\Active Directory Rights Management Services Client 2.0\\", "msipcextension.dll");
				if (File.Exists(text7))
				{
					string text8 = Path.Combine(localMachineRegistryValue, "msipcextension.dll");
					ULS.SendTraceTag(9196445u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Trying to copy {0} to {1}", new object[2] { text7, text8 }));
					CopyFile(text7, text8);
					ULS.SendTraceTag(9196446u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Successfully copied {0} to {1}", new object[2] { text7, text8 }));
				}
				else
				{
					ULS.SendTraceTag(9196447u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Skipping MSIPC config file: " + text7);
				}
			}
		}
		else
		{
			ULS.SendTraceTag(6112160u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Failed to get grid information (target environment). Do not configure MSIPC.");
		}
	}

	private void CopyFile(string sourceFilePath, string destFilePath)
	{
		if (!File.Exists(sourceFilePath))
		{
			string text = "Source file does not exist when trying to copy: " + sourceFilePath;
			ULS.SendTraceTag(6112161u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, text);
			throw new SPException(text);
		}
		if (!SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			if (!administrationOperation.DoFileCopy(sourceFilePath, destFilePath, true))
			{
				throw new SPException(string.Format(CultureInfo.InvariantCulture, "Error occured while copying the file in the admin service: {0} to {1}", new object[2] { sourceFilePath, destFilePath }));
			}
		}
		else
		{
			if (File.Exists(destFilePath))
			{
				string text2 = destFilePath + Guid.NewGuid();
				ULS.SendTraceTag(6112162u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Backup the destination file that already exists: " + text2);
				File.Copy(destFilePath, text2, overwrite: true);
			}
			File.Copy(sourceFilePath, destFilePath, overwrite: true);
		}
	}
}
