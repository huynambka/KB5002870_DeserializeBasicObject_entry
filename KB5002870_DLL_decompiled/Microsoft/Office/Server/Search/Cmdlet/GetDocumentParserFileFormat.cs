using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Get", "SPEnterpriseSearchFileFormat")]
public class GetDocumentParserFileFormat : SPGetCmdletBase<DocumentParserFileFormat>
{
	private SearchServiceApplication searchApplication;

	[Parameter(Mandatory = false, Position = 0)]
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

	protected override void InternalValidate()
	{
		searchApplication = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
		if (Identity != null)
		{
			base.DataObject = Identity.Read(searchApplication);
		}
	}

	protected override IEnumerable<DocumentParserFileFormat> RetrieveDataObjects()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		if (base.DataObject != null)
		{
			return (IEnumerable<DocumentParserFileFormat>)(object)new DocumentParserFileFormat[1] { base.DataObject };
		}
		DocumentParserAdmin val = new DocumentParserAdmin(searchApplication);
		return val.GetSupportedFormats();
	}
}
