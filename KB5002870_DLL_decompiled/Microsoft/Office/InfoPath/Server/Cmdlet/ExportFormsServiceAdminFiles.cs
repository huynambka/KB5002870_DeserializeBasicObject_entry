using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Management.Automation;
using System.Text;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.InfoPath.Server.Cmdlet;

[Cmdlet("Export", "SPInfoPathAdministrationFiles", SupportsShouldProcess = true)]
internal sealed class ExportFormsServiceAdminFiles : SPCmdlet
{
	private SPFormsServicePipeBind _identity;

	[Parameter(Mandatory = false)]
	public SPFormsServicePipeBind Identity
	{
		get
		{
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

	protected override void InternalValidate()
	{
		Path = FilePathUtils.ConvertToAbsoluteFileName(Path, verifyExistance: false, InfoPathResourceManager.Ids.AdminImportFileNotFound);
		if (File.Exists(Path))
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminExportFileExists), new object[1] { Path }));
		}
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
			AdminImportExport.ExportAdminObjects(formsService, Path, out var warnings, out var errors);
			if (warnings.Count > 0)
			{
				((Cmdlet)this).WriteWarning(JoinStringsWithNewlines(warnings));
			}
			if (errors.Count > 0)
			{
				((SPCmdlet)this).WriteError((Exception)new InfoPathLocalizedException(JoinStringsWithNewlines(errors)), (ErrorCategory)22, (object)this);
			}
		}
	}

	internal static string JoinStringsWithNewlines(List<string> errors)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string error in errors)
		{
			stringBuilder.Append('\n').Append(error);
		}
		return stringBuilder.ToString();
	}
}
