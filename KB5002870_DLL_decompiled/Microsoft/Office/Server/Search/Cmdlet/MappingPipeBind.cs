using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class MappingPipeBind : SPCmdletPipeBind<Mapping>
{
	private Mapping pipedObject;

	public MappingPipeBind()
	{
	}

	public MappingPipeBind(Mapping inputObject)
		: base(inputObject)
	{
	}

	protected override void Discover(Mapping mapping)
	{
		pipedObject = mapping;
	}

	public override Mapping Read()
	{
		return pipedObject;
	}

	public Mapping Read(SearchServiceApplicationPipeBind searchAppPipeBind, ManagedPropertyPipeBind managedPropertyPipeBind, CrawledPropertyPipeBind crawledPropertyPipeBind)
	{
		return Read(searchAppPipeBind, managedPropertyPipeBind, crawledPropertyPipeBind, Guid.Empty, Guid.Empty);
	}

	public Mapping Read(SearchServiceApplicationPipeBind searchAppPipeBind, ManagedPropertyPipeBind managedPropertyPipeBind, CrawledPropertyPipeBind crawledPropertyPipeBind, Guid tenant, Guid siteCollection)
	{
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
		ManagedProperty val2 = managedPropertyPipeBind.Read(searchAppPipeBind, tenant, siteCollection);
		if (val2 == null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2081));
		}
		CrawledProperty val3 = ((SPCmdletPipeBind<CrawledProperty>)crawledPropertyPipeBind).Read();
		if (val3 == null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2106));
		}
		foreach (Mapping mapping in val2.GetMappings())
		{
			if (mapping.CrawledPropset == val3.Propset && mapping.CrawledPropertyName == val3.Name && mapping.ManagedPid == val2.PID)
			{
				return mapping;
			}
		}
		return null;
	}
}
