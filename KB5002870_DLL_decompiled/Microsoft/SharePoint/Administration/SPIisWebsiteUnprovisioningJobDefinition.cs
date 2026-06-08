using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration;

[Guid("7F515158-1BB8-4c20-8CE7-1F72F3A4F869")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPIisWebsiteUnprovisioningJobDefinition : SPAdministrationServiceJobDefinition
{
	[Persisted]
	private string[] m_ServerComments;

	[Persisted]
	private string m_ApplicationPoolId;

	[Persisted]
	private bool m_DeleteWebSites;

	[Persisted]
	private string[] m_Vdirs;

	[Persisted]
	private Guid m_WebAppId;

	[Persisted]
	private bool m_WebAppUnprovisioning;

	public override string DisplayName => SPResource.GetString("WebApplicationUnprovisioningJobTitle", (m_ServerComments.Length > 0) ? m_ServerComments[0] : m_ApplicationPoolId.ToString());

	public override string Description => SPResource.GetString("SPIisWebsiteUnprovisioningJobDefinitionJobDescription");

	public SPIisWebsiteUnprovisioningJobDefinition()
	{
	}

	public SPIisWebsiteUnprovisioningJobDefinition(bool deleteWebSites, string[] serverComments, string applicationPoolId, string[] vdirs, Guid webAppId, bool webAppUnprovisioning)
		: base((serverComments.Length > 0) ? ("Unprovisioning " + ((serverComments[0].Length < 110) ? serverComments[0] : serverComments[0].Substring(0, 110))) : ("Unprovisioning " + applicationPoolId.ToString()), SPWebService.ContentService, null, SPJobLockType.None)
	{
		m_DeleteWebSites = deleteWebSites;
		m_ServerComments = serverComments;
		m_ApplicationPoolId = applicationPoolId;
		m_Vdirs = vdirs;
		m_WebAppId = webAppId;
		base.SkipOriginatingServer = true;
		m_WebAppUnprovisioning = webAppUnprovisioning;
	}

	public override void Execute(Guid targetInstanceId)
	{
		SPWebApplication.UnprovisionIisWebSites(m_DeleteWebSites, m_ServerComments, m_ApplicationPoolId);
		SPSolution.RetractSolutions(base.Farm, m_WebAppId, m_Vdirs, m_ServerComments, m_WebAppUnprovisioning);
	}
}
