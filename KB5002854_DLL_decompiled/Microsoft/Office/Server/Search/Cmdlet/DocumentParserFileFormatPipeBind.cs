using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class DocumentParserFileFormatPipeBind : SPCmdletPipeBind<DocumentParserFileFormat>
{
	private string formatId;

	private DocumentParserFileFormat pipedObject;

	public DocumentParserFileFormatPipeBind(string stringValue)
	{
		formatId = stringValue;
	}

	public DocumentParserFileFormatPipeBind(DocumentParserFileFormat inputObject)
		: base(inputObject)
	{
	}

	public override DocumentParserFileFormat Read()
	{
		return pipedObject;
	}

	public DocumentParserFileFormat Read(SearchServiceApplication searchApplication)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		if (pipedObject != null)
		{
			return pipedObject;
		}
		if ((SPPersistedObject)(object)searchApplication == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2056));
		}
		DocumentParserAdmin val = new DocumentParserAdmin(searchApplication);
		return val.GetFileFormat(formatId);
	}

	protected override void Discover(DocumentParserFileFormat instance)
	{
		formatId = instance.Identity;
		pipedObject = instance;
	}
}
