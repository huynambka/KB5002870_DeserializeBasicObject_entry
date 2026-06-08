using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[Guid("8014CC84-8772-4681-BE1A-6A70DD4D7D95")]
internal sealed class SPCertificateStoreDeploymentJobDefinition : SPAdministrationServiceJobDefinition
{
	[Persisted]
	private SPCertificateStore m_CertStore;

	public override string DisplayName => SPResource.GetString("CertificateStoreDeploymentJobTitle", m_CertStore.DisplayName);

	public SPCertificateStoreDeploymentJobDefinition()
	{
	}

	public SPCertificateStoreDeploymentJobDefinition(SPCertificateStore certStore)
		: base(NameFromParams(certStore), certStore.Farm.TimerService, null, SPJobLockType.None)
	{
		m_CertStore = certStore;
		base.SkipOriginatingServer = true;
		base.Schedule = new SPOneTimeSchedule(DateTime.Now);
	}

	public static string NameFromParams(SPCertificateStore certStore)
	{
		return "job-certstore-deploy" + certStore.Name;
	}

	public override void Update()
	{
		SPTimerService timerService = base.Farm.TimerService;
		if (null != timerService && !base.WasCreated)
		{
			SPCertificateStoreDeploymentJobDefinition value = timerService.JobDefinitions.GetValue<SPCertificateStoreDeploymentJobDefinition>(NameFromParams(m_CertStore));
			if (null != value)
			{
				value.Delete();
			}
		}
		base.Update();
	}

	public override void Execute(Guid targetInstanceId)
	{
		m_CertStore.Provision();
	}
}
