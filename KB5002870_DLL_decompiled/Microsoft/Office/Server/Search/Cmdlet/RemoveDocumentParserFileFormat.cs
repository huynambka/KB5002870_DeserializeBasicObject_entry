using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet(/*Could not decode attribute arguments.*/)]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class RemoveDocumentParserFileFormat : SPRemoveCmdletBase<DocumentParserFileFormat>
{
	private SearchServiceApplication searchApplication;

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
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

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public DocumentParserFileFormatPipeBind Identity
	{
		get
		{
			return (DocumentParserFileFormatPipeBind)((SPCmdlet)this).Fields["Identity"];
		}
		set
		{
			((SPCmdlet)this).Fields["Identity"] = value;
		}
	}

	protected override string ConfirmationMessage => base.DataObject.Identity;

	protected override void InternalValidate()
	{
		searchApplication = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
		base.DataObject = Identity.Read(searchApplication);
		if (base.DataObject == null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override void DeleteDataObject()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		DocumentParserAdmin val = new DocumentParserAdmin(searchApplication);
		val.RemoveFileFormat(base.DataObject);
		((Cmdlet)this).WriteWarning(StringResourceManager.GetString((LocStringId)6270));
	}
}
