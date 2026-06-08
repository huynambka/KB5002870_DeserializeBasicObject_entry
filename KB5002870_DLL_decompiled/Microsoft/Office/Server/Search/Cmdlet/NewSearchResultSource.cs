using System;
using System.Globalization;
using System.Linq;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("New", "SPEnterpriseSearchResultSource", SupportsShouldProcess = true)]
internal sealed class NewSearchResultSource : SPNewCmdletBase<Source>
{
	private SearchServiceApplication searchApp;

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

	[Alias(new string[] { "o" })]
	[Parameter(Mandatory = true)]
	public SearchObjectOwner Owner { get; set; }

	[Parameter(Mandatory = true)]
	public string Name
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["Name"];
		}
		set
		{
			((SPCmdlet)this).Fields["Name"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public string Description
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["Description"];
		}
		set
		{
			((SPCmdlet)this).Fields["Description"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public string QueryTemplate
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["QueryTemplate"];
		}
		set
		{
			((SPCmdlet)this).Fields["QueryTemplate"] = value;
		}
	}

	[Parameter(Mandatory = true)]
	public Guid ProviderId
	{
		get
		{
			return (Guid)((SPCmdlet)this).Fields["ProviderId"];
		}
		set
		{
			((SPCmdlet)this).Fields["ProviderId"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public string RemoteUrl
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["RemoteUrl"];
		}
		set
		{
			((SPCmdlet)this).Fields["RemoteUrl"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public bool? AutoDiscover
	{
		get
		{
			return (bool?)((SPCmdlet)this).Fields["AutoDiscover"];
		}
		set
		{
			((SPCmdlet)this).Fields["AutoDiscover"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public FederationAuthType? AuthenticationType
	{
		get
		{
			return (FederationAuthType?)((SPCmdlet)this).Fields["AuthenticationType"];
		}
		set
		{
			((SPCmdlet)this).Fields["AuthenticationType"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public string UserName
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["UserName"];
		}
		set
		{
			((SPCmdlet)this).Fields["UserName"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public string Password
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["Password"];
		}
		set
		{
			((SPCmdlet)this).Fields["Password"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public string SsoId
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["SsoId"];
		}
		set
		{
			((SPCmdlet)this).Fields["SsoId"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public bool? MakeDefault
	{
		get
		{
			return (bool?)((SPCmdlet)this).Fields["MakeDefault"];
		}
		set
		{
			((SPCmdlet)this).Fields["MakeDefault"] = value;
		}
	}

	protected override void InternalValidate()
	{
		searchApp = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
		if ((SPPersistedObject)(object)searchApp == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2056));
		}
		ResultSourcePipeBind.VerifyParameters(ProviderId, AuthenticationType, Name, Description, QueryTemplate, RemoteUrl, AutoDiscover, UserName, Password, SsoId, out var warningList);
		foreach (string item in warningList.Select((string warningProperty) => string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)2126), new object[1] { warningProperty })))
		{
			((Cmdlet)this).WriteWarning(item);
		}
	}

	protected override Source CreateDataObject()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		FederationManager val = new FederationManager(searchApp);
		Source val2 = val.CreateSource(Owner);
		ResultSourcePipeBind.UpdateResultSource(val2, ProviderId, AuthenticationType, Name, Description, QueryTemplate, RemoteUrl, AutoDiscover, UserName, Password, SsoId);
		if (MakeDefault.HasValue && MakeDefault.Value)
		{
			val.UpdateDefaultSource(val2.Id, Owner);
		}
		return val2;
	}
}
