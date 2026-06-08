using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("05666005-EDD9-43C4-BC80-A26D119B2419")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPIncomingEmailServiceInstance : SPServiceInstance
{
	[Persisted]
	private string m_ServerDropFolder;

	public string EffectiveDropFolder
	{
		get
		{
			if (EmailService.UseAutomaticSettings)
			{
				return ServerDropFolder;
			}
			return EmailService.DropFolder;
		}
	}

	public string ServerDropFolder
	{
		get
		{
			return m_ServerDropFolder;
		}
		set
		{
			m_ServerDropFolder = value;
		}
	}

	private SPIncomingEmailService EmailService => base.Service as SPIncomingEmailService;

	public void GetSettingsFromIis()
	{
		base.Server.RequireLocal();
		if (Status != SPObjectStatus.Online)
		{
			return;
		}
		SPAdministrationOperation val = null;
		SPIisSmtpServer sPIisSmtpServer = null;
		string text = null;
		string text2 = null;
		try
		{
			if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				sPIisSmtpServer = SPIisSmtpServer.GetDefaultInstance();
			}
			else
			{
				val = SPAdministrationOperationClient.AdministrationOperation;
			}
			if (val != null)
			{
				val.DoGetDropFolderAndFqdnFromIisSmtp(ref text, ref text2);
			}
			else if (sPIisSmtpServer != null)
			{
				text = sPIisSmtpServer.DropDirectory;
				text2 = sPIisSmtpServer.FullyQualifiedDomainName;
			}
		}
		finally
		{
			sPIisSmtpServer?.Dispose();
		}
		if (text == null)
		{
			Status = SPObjectStatus.Disabled;
			return;
		}
		if (val != null)
		{
			val.DoResetAcl(text, 1, true, true);
		}
		else
		{
			SPProvisioningAssistant.ResetAcl(new DirectoryInfo(text), SPAclGroupAccessLevel.WSSWPG_ReadExecute, append: true);
		}
		m_ServerDropFolder = text;
		Update();
		bool flag = false;
		if (string.IsNullOrEmpty(EmailService.ServerAddress))
		{
			EmailService.ServerAddress = text2;
			flag = true;
		}
		if (!EmailService.UseDirectoryManagementService && string.IsNullOrEmpty(EmailService.ServerDisplayAddress))
		{
			EmailService.ServerDisplayAddress = text2;
			flag = true;
		}
		if (flag)
		{
			EmailService.Update();
		}
	}

	internal void PushSettingsToIis()
	{
		base.Server.RequireLocal();
		if (Status != SPObjectStatus.Online)
		{
			return;
		}
		SPAdministrationOperation val = null;
		SPIisSmtpServer sPIisSmtpServer = null;
		try
		{
			if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				sPIisSmtpServer = SPIisSmtpServer.GetDefaultInstance();
			}
			else
			{
				val = SPAdministrationOperationClient.AdministrationOperation;
			}
			bool flag = false;
			if (val != null)
			{
				flag = val.DoConfigureIisSmtpSecurity(EmailService.GetIPRestrictionList());
			}
			else if (sPIisSmtpServer != null)
			{
				flag = sPIisSmtpServer.ConfigureSecurity(EmailService.GetIPRestrictionList());
			}
			if (!flag)
			{
				Status = SPObjectStatus.Disabled;
			}
		}
		finally
		{
			sPIisSmtpServer?.Dispose();
		}
	}

	internal void LogTimerJobError(string logTemplate, string exceptionMessage)
	{
		string @string = SPResource.GetString(logTemplate, base.Server.Address, exceptionMessage);
		ULSEvent.eventULS6599.Send(@string);
	}

	public SPIncomingEmailServiceInstance()
	{
	}

	public SPIncomingEmailServiceInstance(string name, SPServer server, SPIncomingEmailService service)
		: base(name, server, server.ConfigurationDatabase.Farm.Services.GetValue<SPIncomingEmailService>())
	{
	}

	public void ProcessEmail()
	{
		base.Server.RequireLocal();
		SPEmailEngine.HandleEmailDirectory(EffectiveDropFolder);
	}

	public override bool ShouldProvision(SPServerRole serverRole)
	{
		if (SPServerRole.SingleServerFarm != serverRole)
		{
			return SPServerRole.Application == serverRole;
		}
		return true;
	}
}
