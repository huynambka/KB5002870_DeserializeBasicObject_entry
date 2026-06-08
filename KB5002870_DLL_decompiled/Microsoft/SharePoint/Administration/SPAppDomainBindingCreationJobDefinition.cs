using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.AdministrationOperation;

namespace Microsoft.SharePoint.Administration;

[Guid("A0CC67E5-E249-4f6b-BDC2-ADED1D9B808C")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPAppDomainBindingCreationJobDefinition : SPAdministrationServiceJobDefinition
{
	[Persisted]
	private string m_ServerComment;

	[Persisted]
	private int m_Port;

	[Persisted]
	private bool m_IsSSL;

	public override string DisplayName => GenerateJobName(m_ServerComment);

	public override string Description => SPResource.GetString("WebApplicationAddBindingJobDescription");

	public SPAppDomainBindingCreationJobDefinition()
	{
	}

	public SPAppDomainBindingCreationJobDefinition(string serverComment, int port, bool isSSL)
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
			SPAdministrationServiceUtilities.AddBindingInIIS(m_ServerComment, m_Port, m_IsSSL);
			return;
		}
		SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
		administrationOperation.DoAddBindingInIIS(m_ServerComment, m_Port, m_IsSSL);
	}

	private static string GenerateJobName(string serverComment)
	{
		return SPResource.GetString("WebApplicationAddBindingJobTitle", serverComment);
	}
}
