using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.AdministrationOperation;

namespace Microsoft.SharePoint.Administration;

[Guid("637DC17E-7C46-4018-A313-A16CA05F8BEA")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPAppDomainBindingRemovalJobDefinition : SPAdministrationServiceJobDefinition
{
	[Persisted]
	private string m_ServerComment;

	[Persisted]
	private int m_Port;

	[Persisted]
	private bool m_IsSSL;

	public override string DisplayName => GenerateJobName(m_ServerComment);

	public override string Description => SPResource.GetString("WebApplicationRemoveBindingJobDescription");

	public SPAppDomainBindingRemovalJobDefinition()
	{
	}

	public SPAppDomainBindingRemovalJobDefinition(string serverComment, int port, bool isSSL)
		: base(GenerateJobName(serverComment), SPWebService.ContentService, null, SPJobLockType.None)
	{
		m_ServerComment = serverComment;
		m_Port = port;
		m_IsSSL = isSSL;
		base.SkipOriginatingServer = false;
	}

	public override void Execute(Guid targetInstanceId)
	{
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			SPAdministrationServiceUtilities.RemoveBindingFromIIS(m_ServerComment, m_Port, m_IsSSL);
			return;
		}
		SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
		administrationOperation.DoRemoveBindingFromIIS(m_ServerComment, m_Port, m_IsSSL);
	}

	private static string GenerateJobName(string serverComment)
	{
		return SPResource.GetString("WebApplicationRemoveBindingJobTitle", serverComment);
	}
}
