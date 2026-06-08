using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("New", "SPEnterpriseSearchFileFormat", SupportsShouldProcess = true)]
internal sealed class NewDocumentParserFileFormat : SPNewCmdletBase<DocumentParserFileFormat>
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

	[Parameter(Mandatory = true, Position = 0)]
	public string FormatId { get; set; }

	[Parameter(Mandatory = true, Position = 1)]
	public string FormatName { get; set; }

	[Parameter(Mandatory = true, Position = 2)]
	public string MimeType { get; set; }

	protected override void InternalValidate()
	{
		searchApplication = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
	}

	protected override DocumentParserFileFormat CreateDataObject()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		DocumentParserAdmin val = new DocumentParserAdmin(searchApplication);
		DocumentParserFileFormat result = val.AddFileFormat(FormatId, FormatName, MimeType);
		((Cmdlet)this).WriteWarning(StringResourceManager.GetString((LocStringId)6270));
		return result;
	}
}
