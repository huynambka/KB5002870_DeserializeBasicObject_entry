using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("4AF0F84A-96AC-44c9-BAE2-54E28E2ADFA8")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class FSAbstractJobDefinitionBase : SPFirstAvailableServiceJobDefinition
{
	[Persisted]
	private Guid _SearchAppId;

	protected Guid SearchAppId
	{
		get
		{
			return _SearchAppId;
		}
		set
		{
			_SearchAppId = value;
		}
	}

	protected FSAbstractJobDefinitionBase()
	{
	}

	protected FSAbstractJobDefinitionBase(string name, SPService service, Guid searchAppId, SPSchedule schedule)
		: base(name, service)
	{
		SearchAppId = searchAppId;
		((SPJobDefinition)this).Schedule = schedule;
	}
}
