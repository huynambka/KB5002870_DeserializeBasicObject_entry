using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.ContentProcessing;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet.PipeBind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class ContentEnrichmentConfigurationPipeBind : SPCmdletPipeBind<ContentEnrichmentConfiguration>
{
	private ContentEnrichmentConfiguration _pipedObject;

	public ContentEnrichmentConfigurationPipeBind()
	{
	}

	public ContentEnrichmentConfigurationPipeBind(ContentEnrichmentConfiguration inputObject)
		: base(inputObject)
	{
	}

	protected override void Discover(ContentEnrichmentConfiguration configuration)
	{
		_pipedObject = configuration;
	}

	public override ContentEnrichmentConfiguration Read()
	{
		return _pipedObject;
	}

	public ContentEnrichmentConfiguration Read(SearchServiceApplicationPipeBind searchAppPipeBind)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		if (_pipedObject != null)
		{
			return _pipedObject;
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
		return new ContentEnrichmentConfiguration();
	}
}
