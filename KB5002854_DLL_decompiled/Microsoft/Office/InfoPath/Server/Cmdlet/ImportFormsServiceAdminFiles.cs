using System;
using System.Management.Automation;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.InfoPath.Server.Cmdlet;

[Cmdlet("Import", "SPInfoPathAdministrationFiles", SupportsShouldProcess = true)]
internal sealed class ImportFormsServiceAdminFiles : SPCmdlet
{
	private SPFormsServicePipeBind _identity;

	[Parameter(Mandatory = false)]
	public SPFormsServicePipeBind Identity
	{
		get
		{
			if (_identity == null)
			{
				_identity = new SPFormsServicePipeBind(FormsService.GetLocal());
			}
			return _identity;
		}
		set
		{
			_identity = value;
		}
	}

	[Parameter(Mandatory = true, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true, Position = 0)]
	public string Path
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["Path"];
		}
		set
		{
			((SPCmdlet)this).Fields["Path"] = value;
		}
	}

	protected override bool RequireUserMachineAdmin()
	{
		return true;
	}

	protected override void InternalValidate()
	{
		Path = FilePathUtils.ConvertToAbsoluteFileName(Path, verifyExistance: true, InfoPathResourceManager.Ids.AdminImportFileNotFound);
		if (Identity == null)
		{
			Identity = new SPFormsServicePipeBind(FormsService.GetLocal());
		}
		((SPCmdlet)this).InternalValidate();
	}

	protected override void InternalProcessRecord()
	{
		FormsService formsService = ((SPCmdletPipeBind<FormsService>)Identity).Read();
		if ((SPPersistedObject)(object)formsService != (SPPersistedObject)null)
		{
			AdminImportExport.ImportAdminObjects(formsService, Path, out var warnings, out var errors);
			if (warnings.Count > 0)
			{
				((Cmdlet)this).WriteWarning(ExportFormsServiceAdminFiles.JoinStringsWithNewlines(warnings));
			}
			if (errors.Count > 0)
			{
				((SPCmdlet)this).WriteError((Exception)new InfoPathLocalizedException(ExportFormsServiceAdminFiles.JoinStringsWithNewlines(errors)), (ErrorCategory)23, (object)this);
			}
		}
	}
}
