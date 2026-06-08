using System;
using System.Management.Automation;
using Microsoft.Office.Visio.Server.Administration;
using Microsoft.Office.Visio.Server.Internal.Resources;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Visio.Server.Cmdlet;

[Cmdlet("Set", "SPVisioExternalData")]
internal sealed class SetSPVisioExternalData : SPSetCmdletBase<ExternalDataWrapper>
{
	private string unattendedServiceAccountApplicationID;

	[Parameter(Mandatory = true, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true)]
	[ValidateNotNullOrEmpty]
	public SPVisioServiceApplicationPipeBind VisioServiceApplication { get; set; }

	[Parameter(Mandatory = true)]
	[ValidateNotNullOrEmpty]
	public string UnattendedServiceAccountApplicationID
	{
		get
		{
			return unattendedServiceAccountApplicationID;
		}
		set
		{
			unattendedServiceAccountApplicationID = value;
		}
	}

	private static Exception VisioServiceApplicationNotFound => new ArgumentException(StringResourceManager.GetString("GetVisioServiceApplicationFailed"));

	protected override void InternalValidate()
	{
		if ((SPPersistedObject)(object)((SPCmdletPipeBind<VisioGraphicsServiceApplication>)VisioServiceApplication).Read() == (SPPersistedObject)null)
		{
			((SPCmdlet)this).ThrowTerminatingError(VisioServiceApplicationNotFound, (ErrorCategory)5, (object)VisioServiceApplication);
		}
	}

	protected override void UpdateDataObject()
	{
		VisioGraphicsServiceApplication visioGraphicsServiceApplication = ((SPCmdletPipeBind<VisioGraphicsServiceApplication>)VisioServiceApplication).Read();
		ConfigurationManager configurationManager = VisioServerContext.Get(((SPPersistedObject)visioGraphicsServiceApplication).Name).ConfigurationManager;
		configurationManager.ServiceSettings.DefaultSecureStoreTargetApplicationId = UnattendedServiceAccountApplicationID;
		configurationManager.SaveConfiguration();
	}
}
