using System;
using System.Globalization;
using System.Management.Automation;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.InfoPath.Server.Cmdlet;

[Cmdlet("Uninstall", "SPDataConnectionFile", SupportsShouldProcess = true)]
internal sealed class UninstallDataConnectionFileCmdlet : SPRemoveCmdletBase<DataConnectionFile>
{
	private DataConnectionFileCollection _udcCollection;

	private SPDataConnectionFilePipeBind _identity;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public SPDataConnectionFilePipeBind Identity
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

	protected override void InternalBeginProcessing()
	{
		_udcCollection = FormsService.GetLocal().DataConnectionFiles;
	}

	protected override bool RequireUserMachineAdmin()
	{
		return true;
	}

	protected override void DeleteDataObject()
	{
		base.DataObject = ((SPCmdletPipeBind<DataConnectionFile>)Identity).Read();
		if ((SPPersistedObject)(object)base.DataObject != (SPPersistedObject)null)
		{
			if (base.DataObject.HasDependants)
			{
				throw new InfoPathLocalizedException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataConnectionFileHasDependents), new object[1] { base.DataObject.DisplayName }));
			}
			_udcCollection.Remove(((SPPersistedObject)base.DataObject).Name);
		}
		else
		{
			((SPCmdlet)this).WriteError((Exception)new ArgumentException(Identity.ErrorString), (ErrorCategory)5, (object)this);
		}
	}
}
