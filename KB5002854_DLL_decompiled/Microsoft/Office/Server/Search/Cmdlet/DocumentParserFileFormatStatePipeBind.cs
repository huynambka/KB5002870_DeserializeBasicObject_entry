using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class DocumentParserFileFormatStatePipeBind : SPCmdletPipeBind<DocumentParserFileFormatState>
{
	private string formatId;

	private DocumentParserFileFormatState pipedObject;

	public DocumentParserFileFormatStatePipeBind(string stringValue)
	{
		formatId = stringValue;
	}

	public DocumentParserFileFormatStatePipeBind(DocumentParserFileFormatState inputObject)
		: base(inputObject)
	{
	}

	public override DocumentParserFileFormatState Read()
	{
		return pipedObject;
	}

	public DocumentParserFileFormatState Read(SearchServiceApplication searchApplication)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		if (pipedObject != null)
		{
			return pipedObject;
		}
		if ((SPPersistedObject)(object)searchApplication == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2056));
		}
		DocumentParserAdmin val = new DocumentParserAdmin(searchApplication);
		DocumentParserFileFormat fileFormat = val.GetFileFormat(formatId);
		DocumentParserFileFormatState val2 = new DocumentParserFileFormatState();
		val2.Identity = formatId;
		val2.Enabled = fileFormat.Enabled;
		val2.UseIFilter = fileFormat.UseIFilter;
		return val2;
	}

	protected override void Discover(DocumentParserFileFormatState instance)
	{
		formatId = instance.Identity;
		pipedObject = instance;
	}
}
