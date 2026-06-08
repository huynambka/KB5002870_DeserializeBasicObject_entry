using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[Guid("60B6BCB9-030A-4776-A84B-D1620EAB5607")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPApplicationPoolUnprovisioningJobDefinition : SPAdministrationServiceJobDefinition
{
	[Persisted]
	private SPApplicationPool m_AppPool;

	public override string DisplayName => SPResource.GetString("ApplicationPoolUnprovisioningJobTitle", m_AppPool.Name);

	public override string Description => SPResource.GetString("SPApplicationPoolUnprovisioningJobDefinitionJobDescription");

	public SPApplicationPoolUnprovisioningJobDefinition()
	{
	}

	public SPApplicationPoolUnprovisioningJobDefinition(SPApplicationPool appPool)
		: base("Unprovisioning " + appPool.Name, SPWebService.ContentService, null, SPJobLockType.None)
	{
		m_AppPool = appPool;
		base.SkipOriginatingServer = true;
	}

	public override void Execute(Guid targetInstanceId)
	{
		m_AppPool.Unprovision();
	}

	public override void Delete()
	{
		base.Delete();
		m_AppPool.Delete();
	}
}
