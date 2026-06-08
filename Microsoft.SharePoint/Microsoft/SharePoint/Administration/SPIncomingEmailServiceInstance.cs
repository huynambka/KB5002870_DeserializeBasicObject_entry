using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000917 RID: 2327
	[Guid("05666005-EDD9-43C4-BC80-A26D119B2419")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPIncomingEmailServiceInstance : SPServiceInstance
	{
		// Token: 0x17001B3E RID: 6974
		// (get) Token: 0x060060C0 RID: 24768 RVA: 0x002DCE17 File Offset: 0x002DB017
		public string EffectiveDropFolder
		{
			get
			{
				if (this.EmailService.UseAutomaticSettings)
				{
					return this.ServerDropFolder;
				}
				return this.EmailService.DropFolder;
			}
		}

		// Token: 0x17001B3F RID: 6975
		// (get) Token: 0x060060C1 RID: 24769 RVA: 0x002DCE38 File Offset: 0x002DB038
		// (set) Token: 0x060060C2 RID: 24770 RVA: 0x002DCE40 File Offset: 0x002DB040
		public string ServerDropFolder
		{
			get
			{
				return this.m_ServerDropFolder;
			}
			set
			{
				this.m_ServerDropFolder = value;
			}
		}

		// Token: 0x17001B40 RID: 6976
		// (get) Token: 0x060060C3 RID: 24771 RVA: 0x002DCE49 File Offset: 0x002DB049
		private SPIncomingEmailService EmailService
		{
			get
			{
				return base.Service as SPIncomingEmailService;
			}
		}

		// Token: 0x060060C4 RID: 24772 RVA: 0x002DCE58 File Offset: 0x002DB058
		public void GetSettingsFromIis()
		{
			base.Server.RequireLocal();
			if (this.Status != SPObjectStatus.Online)
			{
				return;
			}
			SPAdministrationOperation spadministrationOperation = null;
			SPIisSmtpServer spiisSmtpServer = null;
			string text = null;
			string text2 = null;
			try
			{
				if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
				{
					spiisSmtpServer = SPIisSmtpServer.GetDefaultInstance();
				}
				else
				{
					spadministrationOperation = SPAdministrationOperationClient.AdministrationOperation;
				}
				if (spadministrationOperation != null)
				{
					spadministrationOperation.DoGetDropFolderAndFqdnFromIisSmtp(out text, out text2);
				}
				else if (spiisSmtpServer != null)
				{
					text = spiisSmtpServer.DropDirectory;
					text2 = spiisSmtpServer.FullyQualifiedDomainName;
				}
			}
			finally
			{
				if (spiisSmtpServer != null)
				{
					spiisSmtpServer.Dispose();
				}
			}
			if (text == null)
			{
				this.Status = SPObjectStatus.Disabled;
				return;
			}
			if (spadministrationOperation != null)
			{
				spadministrationOperation.DoResetAcl(text, 1, true, true);
			}
			else
			{
				SPProvisioningAssistant.ResetAcl(new DirectoryInfo(text), SPAclGroupAccessLevel.WSSWPG_ReadExecute, true);
			}
			this.m_ServerDropFolder = text;
			this.Update();
			bool flag = false;
			if (string.IsNullOrEmpty(this.EmailService.ServerAddress))
			{
				this.EmailService.ServerAddress = text2;
				flag = true;
			}
			if (!this.EmailService.UseDirectoryManagementService && string.IsNullOrEmpty(this.EmailService.ServerDisplayAddress))
			{
				this.EmailService.ServerDisplayAddress = text2;
				flag = true;
			}
			if (flag)
			{
				this.EmailService.Update();
			}
		}

		// Token: 0x060060C5 RID: 24773 RVA: 0x002DCF68 File Offset: 0x002DB168
		internal void PushSettingsToIis()
		{
			base.Server.RequireLocal();
			if (this.Status != SPObjectStatus.Online)
			{
				return;
			}
			SPAdministrationOperation spadministrationOperation = null;
			SPIisSmtpServer spiisSmtpServer = null;
			try
			{
				if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
				{
					spiisSmtpServer = SPIisSmtpServer.GetDefaultInstance();
				}
				else
				{
					spadministrationOperation = SPAdministrationOperationClient.AdministrationOperation;
				}
				bool flag = false;
				if (spadministrationOperation != null)
				{
					flag = spadministrationOperation.DoConfigureIisSmtpSecurity(this.EmailService.GetIPRestrictionList());
				}
				else if (spiisSmtpServer != null)
				{
					flag = spiisSmtpServer.ConfigureSecurity(this.EmailService.GetIPRestrictionList());
				}
				if (!flag)
				{
					this.Status = SPObjectStatus.Disabled;
				}
			}
			finally
			{
				if (spiisSmtpServer != null)
				{
					spiisSmtpServer.Dispose();
				}
			}
		}

		// Token: 0x060060C6 RID: 24774 RVA: 0x002DCFF8 File Offset: 0x002DB1F8
		internal void LogTimerJobError(string logTemplate, string exceptionMessage)
		{
			string @string = SPResource.GetString(logTemplate, new object[]
			{
				base.Server.Address,
				exceptionMessage
			});
			ULSEvent.eventULS6599.Send(@string);
		}

		// Token: 0x060060C7 RID: 24775 RVA: 0x002DD031 File Offset: 0x002DB231
		public SPIncomingEmailServiceInstance()
		{
		}

		// Token: 0x060060C8 RID: 24776 RVA: 0x002DD039 File Offset: 0x002DB239
		public SPIncomingEmailServiceInstance(string name, SPServer server, SPIncomingEmailService service)
			: base(name, server, server.ConfigurationDatabase.Farm.Services.GetValue<SPIncomingEmailService>())
		{
		}

		// Token: 0x060060C9 RID: 24777 RVA: 0x002DD058 File Offset: 0x002DB258
		public void ProcessEmail()
		{
			base.Server.RequireLocal();
			SPEmailEngine.HandleEmailDirectory(this.EffectiveDropFolder);
		}

		// Token: 0x060060CA RID: 24778 RVA: 0x002DD070 File Offset: 0x002DB270
		public override bool ShouldProvision(SPServerRole serverRole)
		{
			return SPServerRole.SingleServerFarm == serverRole || SPServerRole.Application == serverRole;
		}

		// Token: 0x040039DE RID: 14814
		[Persisted]
		private string m_ServerDropFolder;
	}
}
