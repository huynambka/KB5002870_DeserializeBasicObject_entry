using System;
using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.InfoPath.Server.Cmdlet;

[Cmdlet("Get", "SPDataConnectionFile")]
internal sealed class GetDataConnectionFileCmdlet : SPGetCmdletBase<DataConnectionFile>
{
	private SPDataConnectionFilePipeBind _identity;

	[Parameter(Mandatory = false, ValueFromPipeline = true, Position = 0)]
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

	protected override bool RequireUserMachineAdmin()
	{
		return true;
	}

	protected override IEnumerable<DataConnectionFile> RetrieveDataObjects()
	{
		if (Identity != null)
		{
			base.DataObject = ((SPCmdletPipeBind<DataConnectionFile>)Identity).Read();
			if ((SPPersistedObject)(object)base.DataObject != (SPPersistedObject)null)
			{
				return new DataConnectionFile[1] { base.DataObject };
			}
			((SPCmdlet)this).WriteError((Exception)new ArgumentException(_identity.ErrorString), (ErrorCategory)5, (object)this);
			return null;
		}
		if (((SPPersistedObjectCollection<DataConnectionFile>)(object)FormsService.GetLocal().DataConnectionFiles).Count > 0)
		{
			return (IEnumerable<DataConnectionFile>)(object)FormsService.GetLocal().DataConnectionFiles;
		}
		return null;
	}
}
