using System;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet(/*Could not decode attribute arguments.*/)]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class RemoveSearchLanguageResourcePhrase : SPRemoveCmdletBase<LanguageResourcePhrase>
{
	protected override string ConfirmationMessage => base.DataObject.Phrase;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public LanguageResourcePhrasePipeBind Identity
	{
		get
		{
			return (LanguageResourcePhrasePipeBind)((SPCmdlet)this).Fields["Identity"];
		}
		set
		{
			((SPCmdlet)this).Fields["Identity"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public SearchServiceApplicationPipeBind SearchApplication
	{
		get
		{
			return (SearchServiceApplicationPipeBind)((SPCmdlet)this).Fields["SearchApplication"];
		}
		set
		{
			((SPCmdlet)this).Fields["SearchApplication"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public LanguageResourceType? Type
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ((SPCmdlet)this).Fields["Type"];
			return (LanguageResourceType)((obj != null) ? ((int)(LanguageResourceType)obj) : 0);
		}
		set
		{
			((SPCmdlet)this).Fields["Type"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public string Language
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["Language"];
		}
		set
		{
			((SPCmdlet)this).Fields["Language"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public string Mapping
	{
		get
		{
			if (((SPCmdlet)this).Fields["Mapping"] == null)
			{
				return string.Empty;
			}
			return (string)((SPCmdlet)this).Fields["Mapping"];
		}
		set
		{
			((SPCmdlet)this).Fields["Mapping"] = value;
		}
	}

	[Alias(new string[] { "o" })]
	[Parameter(Mandatory = true)]
	public SearchObjectOwner Owner { get; set; }

	[Parameter(Mandatory = false)]
	public Guid SourceId
	{
		get
		{
			if (((SPCmdlet)this).Fields["SourceId"] == null)
			{
				return Guid.Empty;
			}
			return (Guid)((SPCmdlet)this).Fields["SourceId"];
		}
		set
		{
			((SPCmdlet)this).Fields["SourceId"] = value;
		}
	}

	protected override void InternalValidate()
	{
		base.DataObject = Identity.Read(SearchApplication, Type, Mapping, Language, Owner, SourceId);
		if (base.DataObject == null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		if (SearchApplication != null)
		{
			SearchApplication.CheckIgnored((SPCmdlet)(object)this);
		}
	}

	protected override void DeleteDataObject()
	{
		base.DataObject.Delete();
	}
}
