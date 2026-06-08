using System;
using System.Runtime.InteropServices;
using System.Security;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000827 RID: 2087
	[Guid("4C654D7E-6643-41F0-BBD1-678B0997C49B")]
	internal sealed class SPMasterPassphraseDeploymentJobDefinition : SPJobDefinition
	{
		// Token: 0x060055E2 RID: 21986 RVA: 0x002996F1 File Offset: 0x002978F1
		public SPMasterPassphraseDeploymentJobDefinition()
		{
		}

		// Token: 0x060055E3 RID: 21987 RVA: 0x002996F9 File Offset: 0x002978F9
		public SPMasterPassphraseDeploymentJobDefinition(SPFarm farm)
			: base("job-admin-passphrase-change", farm.TimerService, null, SPJobLockType.None)
		{
			base.Schedule = new SPOneTimeSchedule(DateTime.Now);
			base.SkipOriginatingServer = true;
		}

		// Token: 0x170017FB RID: 6139
		// (get) Token: 0x060055E4 RID: 21988 RVA: 0x00299725 File Offset: 0x00297925
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("MasterPassphraseDeploymentJobTitle", new object[0]);
			}
		}

		// Token: 0x170017FC RID: 6140
		// (get) Token: 0x060055E5 RID: 21989 RVA: 0x00299737 File Offset: 0x00297937
		public override string Description
		{
			get
			{
				return SPResource.GetString("MasterPassphraseDeploymentDescription", new object[0]);
			}
		}

		// Token: 0x170017FD RID: 6141
		// (get) Token: 0x060055E6 RID: 21990 RVA: 0x00299749 File Offset: 0x00297949
		// (set) Token: 0x060055E7 RID: 21991 RVA: 0x00299751 File Offset: 0x00297951
		public byte[] EncryptedPassphrase
		{
			get
			{
				return this.m_Passphrase;
			}
			set
			{
				this.m_Passphrase = value;
			}
		}

		// Token: 0x060055E8 RID: 21992 RVA: 0x0029975A File Offset: 0x0029795A
		protected override void Validate()
		{
			if (!(base.Schedule is SPOneTimeSchedule))
			{
				throw new SPException(SPResource.GetString("ScheduleNotAllowed", new object[0]));
			}
			base.Validate();
		}

		// Token: 0x060055E9 RID: 21993 RVA: 0x00299788 File Offset: 0x00297988
		public override void Execute(Guid targetInstanceId)
		{
			ULS.SendTraceTag(946692915U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Entered SPMasterPassphraseDeploymentJobDefinition.Execute({0})", new object[] { SPServer.Local.DisplayName });
			bool flag = false;
			SecureString secureString = null;
			try
			{
				secureString = SPCredentialManager.DecryptWithKey(this.m_Passphrase, SPCredentialManager.MasterKey);
				flag = true;
			}
			catch (Exception ex)
			{
				ULSEvent.eventWSSJobExecutionFailed.Send(base.GetType().FullName, base.Id.ToString(), ex.Message);
			}
			if (flag)
			{
				SPCredentialManager.CreateMasterKey(true, secureString, true);
			}
			ULS.SendTraceTag(946692917U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Exiting SPMasterPassphraseDeploymentJobDefinition.Execute");
		}

		// Token: 0x060055EA RID: 21994 RVA: 0x00299840 File Offset: 0x00297A40
		public override void Update()
		{
			ULS.SendTraceTag(1701261364U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Updating SPMasterPassphraseDeploymentJobDefinition. Activating credential lock at {0}.", new object[] { SPUtility.StackTraceString(ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium) });
			base.Update();
		}

		// Token: 0x060055EB RID: 21995 RVA: 0x00299880 File Offset: 0x00297A80
		public override void Delete()
		{
			ULS.SendTraceTag(1701261365U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Deleting SPMasterPassphraseDeploymentJobDefinition. Removing credential lock at {0}.", new object[] { SPUtility.StackTraceString(ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium) });
			base.Delete();
		}

		// Token: 0x04003483 RID: 13443
		internal new const string Name = "job-admin-passphrase-change";

		// Token: 0x04003484 RID: 13444
		[Persisted]
		private byte[] m_Passphrase;
	}
}
