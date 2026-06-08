using System;
using System.Globalization;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Set", "SPEnterpriseSearchFileFormatState", SupportsShouldProcess = true)]
internal sealed class SetDocumentParserFileFormatState : SPSetCmdletBase<DocumentParserFileFormatState>
{
	private SearchServiceApplication _searchApp;

	[Parameter(Mandatory = true)]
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
	public DocumentParserFileFormatStatePipeBind Identity { get; set; }

	[Parameter(Mandatory = true, Position = 1)]
	public bool Enable { get; set; }

	[Parameter(Mandatory = false, Position = 2)]
	public bool? UseIFilter { get; set; }

	protected override void InternalValidate()
	{
		if (SearchApplication == null)
		{
			throw new InvalidOperationException(StringResourceManager.GetStringWithCultureInfo((LocStringId)2056, CultureInfo.InvariantCulture));
		}
		_searchApp = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
		if (Identity != null)
		{
			base.DataObject = Identity.Read(_searchApp);
		}
		if (base.DataObject == null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override void UpdateDataObject()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		_searchApp.EnsureAdminWriteAccess();
		base.DataObject.Enabled = Enable;
		DocumentParserAdmin val = new DocumentParserAdmin(_searchApp);
		if (UseIFilter.HasValue)
		{
			if (UseIFilter.Value && base.DataObject.UseIFilter)
			{
				throw new InvalidOperationException(StringResourceManager.GetStringWithCultureInfo((LocStringId)6271, CultureInfo.InvariantCulture));
			}
			base.DataObject.UseIFilter = UseIFilter.Value;
			val.SwitchParsing(base.DataObject.Identity, base.DataObject.Enabled, base.DataObject.UseIFilter);
		}
		else
		{
			val.EnableParsing(base.DataObject.Identity, base.DataObject.Enabled);
		}
		((Cmdlet)this).WriteWarning(StringResourceManager.GetString((LocStringId)6270));
	}
}
