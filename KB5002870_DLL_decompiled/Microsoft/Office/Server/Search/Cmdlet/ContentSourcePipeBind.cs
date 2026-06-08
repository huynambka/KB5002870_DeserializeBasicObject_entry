using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class ContentSourcePipeBind : SPCmdletPipeBind<ContentSource>
{
	private int? id;

	private string name;

	private ContentSource pipedObject;

	public ContentSourcePipeBind(string stringValue)
	{
		try
		{
			id = Convert.ToInt32(stringValue);
		}
		catch (FormatException)
		{
			id = null;
		}
		catch (OverflowException)
		{
			id = null;
		}
		if (!id.HasValue)
		{
			name = stringValue;
		}
	}

	public ContentSourcePipeBind(ContentSource inputObject)
		: base(inputObject)
	{
	}

	protected override void Discover(ContentSource contentSource)
	{
		id = contentSource.Id;
		name = contentSource.Name;
		pipedObject = contentSource;
	}

	public override ContentSource Read()
	{
		return pipedObject;
	}

	public ContentSource Read(SearchServiceApplicationPipeBind searchAppPipeBind)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		if (pipedObject != null)
		{
			return pipedObject;
		}
		SearchServiceApplication val = null;
		if (searchAppPipeBind != null)
		{
			val = ((SPCmdletPipeBind<SearchServiceApplication>)searchAppPipeBind).Read();
		}
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2056));
		}
		Content val2 = new Content(val);
		if (id.HasValue)
		{
			return val2.ContentSources[id.Value];
		}
		return val2.ContentSources[name];
	}
}
