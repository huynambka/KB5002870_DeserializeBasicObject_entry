using System;
using System.Management.Automation;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.InfoPath.Server.Cmdlet;

[Cmdlet("Set", "SPDataConnectionFile", SupportsShouldProcess = true)]
internal sealed class SetDataConnectionFileCmdlet : SPSetCmdletBase<DataConnectionFile>
{
	private SPDataConnectionFilePipeBind _identity;

	private string _displayName;

	private string _description;

	private string _category;

	private string _webAccessible;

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

	[Parameter(Mandatory = false)]
	[ValidateLength(0, 255)]
	public string DisplayName
	{
		get
		{
			return _displayName;
		}
		set
		{
			_displayName = value;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateLength(0, 255)]
	public string Description
	{
		get
		{
			return _description;
		}
		set
		{
			_description = value;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateLength(0, 255)]
	public string Category
	{
		get
		{
			return _category;
		}
		set
		{
			_category = value;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateSet(new string[] { "true", "false" })]
	public string WebAccessible
	{
		get
		{
			return _webAccessible;
		}
		set
		{
			_webAccessible = value;
		}
	}

	protected override void UpdateDataObject()
	{
		base.DataObject = ((SPCmdletPipeBind<DataConnectionFile>)Identity).Read();
		if ((SPPersistedObject)(object)base.DataObject != (SPPersistedObject)null)
		{
			if (DisplayName != null)
			{
				base.DataObject.DisplayName = DisplayName;
			}
			if (Description != null)
			{
				base.DataObject.Description = Description;
			}
			if (Category != null)
			{
				base.DataObject.Category = Category;
			}
			if (WebAccessible != null)
			{
				base.DataObject.WebAccessible = Convert.ToBoolean(WebAccessible);
			}
			((SPPersistedObject)base.DataObject).Update();
		}
		else
		{
			((SPCmdlet)this).WriteError((Exception)new ArgumentException(Identity.ErrorString), (ErrorCategory)5, (object)this);
		}
	}

	protected override bool RequireUserMachineAdmin()
	{
		return true;
	}
}
