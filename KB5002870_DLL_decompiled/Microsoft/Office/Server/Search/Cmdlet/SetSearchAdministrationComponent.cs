using System;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Set", "SPEnterpriseSearchAdministrationComponent", SupportsShouldProcess = true)]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class SetSearchAdministrationComponent : SPSetCmdletBase<AdminComponent>
{
	[Parameter(Mandatory = false, ValueFromPipeline = true, Position = 0)]
	public AdminComponentPipeBind Identity
	{
		get
		{
			return (AdminComponentPipeBind)((SPCmdlet)this).Fields["Identity"];
		}
		set
		{
			((SPCmdlet)this).Fields["Identity"] = value;
		}
	}

	[Parameter(Mandatory = false)]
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

	[Parameter(Mandatory = false)]
	public string StoragePath
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["StoragePath"];
		}
		set
		{
			((SPCmdlet)this).Fields["StoragePath"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public SearchServiceInstancePipeBind SearchServiceInstance
	{
		get
		{
			return (SearchServiceInstancePipeBind)((SPCmdlet)this).Fields["SearchServiceInstance"];
		}
		set
		{
			((SPCmdlet)this).Fields["SearchServiceInstance"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public SwitchParameter Force { get; set; }

	protected override void InternalValidate()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		if (Identity != null)
		{
			base.DataObject = Identity.Read(SearchApplication);
		}
		else if (SearchApplication != null)
		{
			SearchServiceApplication val = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
			if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
			{
				base.DataObject = val.AdminComponent;
			}
		}
		if (SearchServiceInstance != null)
		{
			SearchServiceInstance val2 = ((SPCmdletPipeBind<SearchServiceInstance>)SearchServiceInstance).Read();
			SPServerRole role = ((SPServiceInstance)val2).Server.Role;
			if (!SearchAdminUtils.IsSupportedSearchServerRole(role))
			{
				throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)4164));
			}
		}
		if (base.DataObject == null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		if (SearchApplication != null)
		{
			SearchApplication.CheckIgnored((SPCmdlet)(object)this);
		}
	}

	protected override void UpdateDataObject()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		if (SearchServiceInstance == null && StoragePath == null)
		{
			return;
		}
		SearchServiceInstance val = null;
		if (SearchServiceInstance != null)
		{
			val = ((SPCmdletPipeBind<SearchServiceInstance>)SearchServiceInstance).Read();
			if ((int)((SPPersistedObject)val).Status != 0)
			{
				throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)1632));
			}
		}
		else
		{
			val = ((SearchComponent)base.DataObject).Server;
		}
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2094));
		}
		string text = StoragePath;
		if (string.IsNullOrEmpty(text))
		{
			text = val.DefaultIndexLocation;
		}
		SwitchParameter force = Force;
		if (((SwitchParameter)(ref force)).IsPresent)
		{
			((SearchComponent)base.DataObject).SearchApplication.SettingsSearchApi.ReportAdminComponentState((string)null, Guid.Empty, (string)null, true);
		}
		base.DataObject.RequestMove(val, text);
	}
}
