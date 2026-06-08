using System;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Cmdlet;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.PowerShell.cmdlets.OSS.PipeBind;

public class TenantSchemaPipeBind : SPCmdletPipeBind<Schema>
{
	private Schema pipedObject;

	private Guid tenantId;

	public TenantSchemaPipeBind(string stringValue)
	{
		try
		{
			pipedObject = null;
			tenantId = new Guid(stringValue);
		}
		catch (ArgumentNullException)
		{
			SPCmdletLog.LogError("Tenant identifier not specified.");
		}
		catch (FormatException)
		{
			SPCmdletLog.LogError("Not a valid tenant identifier.");
		}
		if (tenantId == Guid.Empty)
		{
			throw new InvalidOperationException("No tenant specified.");
		}
	}

	public TenantSchemaPipeBind(Schema inputObject)
		: base(inputObject)
	{
	}

	public override Schema Read()
	{
		return pipedObject;
	}

	protected override void Discover(Schema instance)
	{
		pipedObject = instance;
	}

	public Schema Read(SearchServiceApplicationPipeBind searchAppPipeBind, Guid siteCollection)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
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
			SPCmdletLog.LogError("Search application not specified.");
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2056));
		}
		return new Schema(val, tenantId, siteCollection);
	}
}
