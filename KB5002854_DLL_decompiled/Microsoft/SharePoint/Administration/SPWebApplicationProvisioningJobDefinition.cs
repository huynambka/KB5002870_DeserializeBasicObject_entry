using System;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("C1F1A0FE-BEBB-4d91-9E5D-D63B2A78F7EC")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal sealed class SPWebApplicationProvisioningJobDefinition : SPAdministrationServiceJobDefinition
{
	private static SPReaderWriterLock s_ExecutionLock = new SPReaderWriterLock("Web Application Provisioning Lock");

	[Persisted]
	private Guid m_WebApplicationId;

	public override string DisplayName
	{
		get
		{
			SPWebApplication sPWebApplication = base.ConfigurationDatabase.GetObject(m_WebApplicationId) as SPWebApplication;
			return SPResource.GetString("WebApplicationProvisioningJobTitle", (sPWebApplication != null) ? sPWebApplication.Name : string.Empty);
		}
	}

	public override string Description => SPResource.GetString("SPWebApplicationProvisioningJobDefinitionJobDescription");

	public SPWebApplicationProvisioningJobDefinition()
	{
	}

	public SPWebApplicationProvisioningJobDefinition(SPWebApplication app)
		: base(GenerateJobName(app), SPWebService.ContentService, null, SPJobLockType.None)
	{
		m_WebApplicationId = app.Id;
		base.SkipOriginatingServer = true;
	}

	internal static string GenerateJobName(SPWebApplication app)
	{
		return string.Format(CultureInfo.InvariantCulture, "Provisioning {0} {1}", new object[2]
		{
			app.Id.ToString(),
			Guid.NewGuid()
		});
	}

	public override void Execute(Guid targetInstanceId)
	{
		using (s_ExecutionLock.AcquireWriterLock())
		{
			SPWebApplication sPWebApplication = (SPWebApplication)base.ConfigurationDatabase.GetObject(m_WebApplicationId);
			sPWebApplication.Provision();
		}
	}
}
