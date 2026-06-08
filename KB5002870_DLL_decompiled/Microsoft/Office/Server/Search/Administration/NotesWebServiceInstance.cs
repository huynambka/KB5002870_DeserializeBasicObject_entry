using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Search.Server.comadmin;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.Win32;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("e2fb2964-9264-41d9-a97e-c923d8e431a5")]
[ServiceBehavior(IncludeExceptionDetailInFaults = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class NotesWebServiceInstance : SPIisWebServiceInstance
{
	public override string TypeName => StringResourceManager.GetString(LocStringId.LotusNotesConnectorWebServiceName);

	public override SPActionLink ProvisionLink => new SPActionLink(GetServiceInstanceUrl() + "&Provision=1");

	public override SPActionLink UnprovisionLink => new SPActionLink(GetServiceInstanceUrl() + "&Unprovision=1");

	public NotesWebServiceInstance()
	{
	}

	internal NotesWebServiceInstance(string name, SPServer server, NotesWebService service)
		: base(server, (SPIisWebService)(object)service)
	{
	}

	public override void Provision()
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected O, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected O, but got Unknown
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected O, but got Unknown
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Expected O, but got Unknown
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Expected O, but got Unknown
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Expected O, but got Unknown
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Expected O, but got Unknown
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Expected O, but got Unknown
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Expected O, but got Unknown
		string text = "";
		string value = "";
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("Software\\Microsoft\\Office Server\\16.0\\Search\\Setup\\ProtocolHandlers\\ExtraPaths");
			object value2 = registryKey.GetValue("0FF1CE16-001A-0000-0000-000000000000");
			if (!(value2 is string))
			{
				ULS.SendTraceTag(1684682864u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.High, "The install path for Notes connector not found in the registry. Notes web service instance NOT PROVISIONED.");
				((SPPersistedObject)this).Status = (SPObjectStatus)1;
				throw new ApplicationException("Lotus Notes Installation Directory could not be found in the search registry");
			}
			text = (string)value2;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684682865u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.High, "Exception caught in Search Notes Provisioning. Notes web service instance NOT PROVISIONED, possible reason 'ExtraPaths' regkey not found", ex.ToString());
			((SPPersistedObject)this).Status = (SPObjectStatus)1;
			((SPPersistedObject)this).Update();
			return;
		}
		try
		{
			COMAdminCatalog val = (COMAdminCatalog)new COMAdminCatalogClass();
			((ICOMAdminCatalog2)val).Connect("");
			COMAdminCatalogCollection val2 = (COMAdminCatalogCollection)((ICOMAdminCatalog2)val).GetCollection("Applications");
			((ICatalogCollection)val2).Populate();
			int count = ((ICatalogCollection)val2).Count;
			for (int i = 0; i < count; i++)
			{
				ICatalogObject val3 = (ICatalogObject)((ICatalogCollection)val2)[i];
				if ("Notes Application" == (string)val3["Name"])
				{
					return;
				}
			}
			COMAdminCatalogObject val4 = (COMAdminCatalogObject)((ICatalogCollection)val2).Add();
			((ICatalogObject)val4)["ID"] = "{e2fb2966-9264-41d9-a97e-c923d8e431a5}";
			((ICatalogObject)val4)["Name"] = "Notes Application";
			((ICatalogObject)val4)["Description"] = "Notes Web Service Application for crawling Lotus Notes";
			((ICatalogObject)val4)["Activation"] = (object)(COMAdminActivationOptions)1;
			((ICatalogObject)val4)["AccessChecksLevel"] = (object)(COMAdminAccessChecksLevelOptions)0;
			((ICatalogObject)val4)["ApplicationAccessChecksEnabled"] = true;
			((ICatalogObject)val4)["Authentication"] = (object)(COMAdminAuthenticationLevelOptions)1;
			((ICatalogObject)val4)["ImpersonationLevel"] = (object)(COMAdminImpersonationLevelOptions)3;
			((ICatalogCollection)val2).SaveChanges();
			COMAdminCatalogCollection val5 = (COMAdminCatalogCollection)((ICatalogCollection)val2).GetCollection("Roles", ((ICatalogObject)val4).Key);
			((ICatalogCollection)val5).Populate();
			COMAdminCatalogObject val6 = (COMAdminCatalogObject)((ICatalogCollection)val5).Add();
			((ICatalogObject)val6)["Name"] = "WSS_WPG";
			((ICatalogCollection)val5).SaveChanges();
			COMAdminCatalogCollection val7 = (COMAdminCatalogCollection)((ICatalogCollection)val5).GetCollection("UsersInRole", ((ICatalogObject)val6).Key);
			((ICatalogCollection)val7).Populate();
			COMAdminCatalogObject val8 = (COMAdminCatalogObject)((ICatalogCollection)val7).Add();
			((ICatalogObject)val8)["User"] = "WSS_WPG";
			((ICatalogCollection)val7).SaveChanges();
			COMAdminCatalogObject val9 = (COMAdminCatalogObject)((ICatalogCollection)val7).Add();
			((ICatalogObject)val9)["User"] = "WSS_ADMIN_WPG";
			((ICatalogCollection)val7).SaveChanges();
			string environmentVariable = Environment.GetEnvironmentVariable("PATH", EnvironmentVariableTarget.Machine);
			value = environmentVariable;
			Environment.SetEnvironmentVariable("PATH", environmentVariable + ";" + text, EnvironmentVariableTarget.Machine);
			RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey("Software\\Microsoft\\Office Server\\16.0\\Search\\Setup");
			object value3 = registryKey2.GetValue("InstallDirectory");
			if (!(value3 is string))
			{
				RemoveNotesApplication();
				if (!string.IsNullOrEmpty(value))
				{
					Environment.SetEnvironmentVariable("PATH", value, EnvironmentVariableTarget.Machine);
				}
				ULS.SendTraceTag(1684682867u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "MOSS Install Directory location could not be found in the OSS setup registry, " + text);
				throw new ApplicationException("Install Directory could not be found in the OSS setup registry");
			}
			text = (string)value3;
			ULS.SendTraceTag(1684682866u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.Verbose, "MOSS Install Directory location retrieved from OSS Setup registry entry, " + text);
			string text2 = text + "bin\\NotesWebService.dll";
			Process[] processesByName = Process.GetProcessesByName("dllhost");
			Process[] array = processesByName;
			foreach (Process process in array)
			{
				process.Kill();
			}
			((ICOMAdminCatalog2)val).InstallComponent("Notes Application", text2, "", "");
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1684682868u, ULSCat.msoulscat_SEARCH_PHNotes, ULSTraceLevel.High, "Exception caught in Search Notes Provisioning. Notes web service instance NOT PROVISIONED" + ex2.ToString());
			RemoveNotesApplication();
			if (!string.IsNullOrEmpty(value))
			{
				Environment.SetEnvironmentVariable("PATH", value, EnvironmentVariableTarget.Machine);
			}
			((SPPersistedObject)this).Status = (SPObjectStatus)1;
			((SPPersistedObject)this).Update();
			return;
		}
		((SPIisWebServiceInstance)this).Provision();
		((SPPersistedObject)this).Status = (SPObjectStatus)0;
		((SPPersistedObject)this).Update();
	}

	public override void Unprovision()
	{
		RemoveNotesApplication();
		((SPIisWebServiceInstance)this).Unprovision();
		((SPPersistedObject)this).Update();
	}

	private string GetServiceInstanceUrl()
	{
		return "Search/NotesServiceInstanceSettings.aspx?ServerId=" + ((SPPersistedObject)((SPServiceInstance)this).Server).Id.ToString();
	}

	private void RemoveNotesApplication()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		COMAdminCatalog val = (COMAdminCatalog)new COMAdminCatalogClass();
		((ICOMAdminCatalog2)val).Connect("");
		COMAdminCatalogCollection val2 = (COMAdminCatalogCollection)((ICOMAdminCatalog2)val).GetCollection("Applications");
		((ICatalogCollection)val2).Populate();
		int count = ((ICatalogCollection)val2).Count;
		for (int i = 0; i < count; i++)
		{
			ICatalogObject val3 = (ICatalogObject)((ICatalogCollection)val2)[i];
			if ("Notes Application" == (string)val3["Name"])
			{
				((ICatalogCollection)val2).Remove(i);
				((ICatalogCollection)val2).SaveChanges();
				break;
			}
		}
	}

	public override bool ShouldProvision(SPServerRole serverRole)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between I4 and Unknown
		return 4 == (int)serverRole;
	}
}
