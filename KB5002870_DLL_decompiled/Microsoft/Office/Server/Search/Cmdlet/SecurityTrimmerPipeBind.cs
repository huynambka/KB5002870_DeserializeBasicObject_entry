using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class SecurityTrimmerPipeBind : SPCmdletPipeBind<SecurityTrimmer>
{
	private int _id;

	private SecurityTrimmer _pipedObject;

	public SecurityTrimmerPipeBind(string stringId)
	{
		_id = Convert.ToInt32(stringId);
	}

	public SecurityTrimmerPipeBind(SecurityTrimmer inputObject)
		: base(inputObject)
	{
	}

	protected override void Discover(SecurityTrimmer securityTrimmer)
	{
		if (securityTrimmer != null)
		{
			_id = securityTrimmer.Id;
			_pipedObject = securityTrimmer;
		}
	}

	public override SecurityTrimmer Read()
	{
		return _pipedObject;
	}

	public SecurityTrimmer Read(SearchServiceApplicationPipeBind searchAppPipeBind)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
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
		Content content = new Content(val);
		for (int i = 0; i < val.PluggableSecurityTrimmerIds.Count; i++)
		{
			if (val.PluggableSecurityTrimmerIds[i] == _id)
			{
				return new SecurityTrimmer(content, val, i);
			}
		}
		throw new InvalidOperationException(string.Format(StringResourceManager.GetString((LocStringId)2124), _id));
	}
}
