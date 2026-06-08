using System;
using System.Runtime.InteropServices;
using System.Security;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("4C654D7E-6643-41F0-BBD1-678B0997C49B")]
internal sealed class SPMasterPassphraseDeploymentJobDefinition : SPJobDefinition
{
	internal new const string Name = "job-admin-passphrase-change";

	[Persisted]
	private byte[] m_Passphrase;

	public override string DisplayName => SPResource.GetString("MasterPassphraseDeploymentJobTitle");

	public override string Description => SPResource.GetString("MasterPassphraseDeploymentDescription");

	public byte[] EncryptedPassphrase
	{
		get
		{
			return m_Passphrase;
		}
		set
		{
			m_Passphrase = value;
		}
	}

	public SPMasterPassphraseDeploymentJobDefinition()
	{
	}

	public SPMasterPassphraseDeploymentJobDefinition(SPFarm farm)
		: base("job-admin-passphrase-change", farm.TimerService, null, SPJobLockType.None)
	{
		base.Schedule = new SPOneTimeSchedule(DateTime.Now);
		base.SkipOriginatingServer = true;
	}

	protected override void Validate()
	{
		if (!(base.Schedule is SPOneTimeSchedule))
		{
			throw new SPException(SPResource.GetString("ScheduleNotAllowed"));
		}
		base.Validate();
	}

	public override void Execute(Guid targetInstanceId)
	{
		ULS.SendTraceTag(946692915u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Entered SPMasterPassphraseDeploymentJobDefinition.Execute({0})", SPServer.Local.DisplayName);
		bool flag = false;
		SecureString sstrPassphrase = null;
		try
		{
			sstrPassphrase = SPCredentialManager.DecryptWithKey(m_Passphrase, SPCredentialManager.MasterKey);
			flag = true;
		}
		catch (Exception ex)
		{
			ULSEvent.eventWSSJobExecutionFailed.Send(GetType().FullName, base.Id.ToString(), ex.Message);
		}
		if (flag)
		{
			SPCredentialManager.CreateMasterKey(generateKeyIfNeeded: true, sstrPassphrase, localOnly: true);
		}
		ULS.SendTraceTag(946692917u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Exiting SPMasterPassphraseDeploymentJobDefinition.Execute");
	}

	public override void Update()
	{
		ULS.SendTraceTag(1701261364u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Updating SPMasterPassphraseDeploymentJobDefinition. Activating credential lock at {0}.", SPUtility.StackTraceString(ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium));
		base.Update();
	}

	public override void Delete()
	{
		ULS.SendTraceTag(1701261365u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Deleting SPMasterPassphraseDeploymentJobDefinition. Removing credential lock at {0}.", SPUtility.StackTraceString(ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium));
		base.Delete();
	}
}
