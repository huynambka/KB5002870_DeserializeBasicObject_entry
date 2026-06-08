using System;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet(/*Could not decode attribute arguments.*/)]
[Obsolete("Search Query Keywords are obsolete, use Query Rules instead")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class RemoveSearchQueryKeyword : SPRemoveCmdletBase<Keyword>
{
	protected override string ConfirmationMessage => base.DataObject.Term;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public KeywordPipeBind Identity
	{
		get
		{
			return (KeywordPipeBind)((SPCmdlet)this).Fields["Identity"];
		}
		set
		{
			((SPCmdlet)this).Fields["Identity"] = value;
		}
	}

	[Parameter(Mandatory = true)]
	public SPSitePipeBind Site
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			return (SPSitePipeBind)((SPCmdlet)this).Fields["Site"];
		}
		set
		{
			((SPCmdlet)this).Fields["Site"] = value;
		}
	}

	protected override void InternalValidate()
	{
		base.DataObject = Identity.Read(Site);
		if (base.DataObject == null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override void DeleteDataObject()
	{
		base.DataObject.Delete();
	}
}
