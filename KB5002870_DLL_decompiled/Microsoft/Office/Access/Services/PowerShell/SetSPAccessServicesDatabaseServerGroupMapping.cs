using System;
using System.Collections.Generic;
using System.Management.Automation;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.MossHost;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Access.Services.PowerShell;

[Cmdlet("Set", "SPAccessServicesDatabaseServerGroupMapping", SupportsShouldProcess = true, DefaultParameterSetName = "SetDatabaseServerGroupMappingParameter")]
internal sealed class SetSPAccessServicesDatabaseServerGroupMapping : SPSetCmdletBase<AccessServicesDatabaseServerGroup>
{
	private const string SetDatabaseServerGroupMappingParameterSetName = "SetDatabaseServerGroupMappingParameter";

	private const string ClearDatabaseServerGroupMappingParameterSetName = "ClearDatabaseServerGroupMappingParameterSetName";

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0, ParameterSetName = "ClearDatabaseServerGroupMappingParameterSetName")]
	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0, ParameterSetName = "SetDatabaseServerGroupMappingParameter")]
	public SPServiceContextPipeBind ServiceContext { get; set; }

	[Parameter(Mandatory = true, ParameterSetName = "SetDatabaseServerGroupMappingParameter")]
	[ValidateNotNullOrEmpty]
	public AccessServicesDatabaseServerGroupPipeBind DatabaseServerGroup { get; set; }

	[Parameter(Mandatory = false, ParameterSetName = "ClearDatabaseServerGroupMappingParameterSetName")]
	[Parameter(Mandatory = false, ParameterSetName = "SetDatabaseServerGroupMappingParameter")]
	public SwitchParameter CorporateCatalog { get; set; }

	[Parameter(Mandatory = false, ParameterSetName = "ClearDatabaseServerGroupMappingParameterSetName")]
	[Parameter(Mandatory = false, ParameterSetName = "SetDatabaseServerGroupMappingParameter")]
	public SwitchParameter ObjectModel { get; set; }

	[Parameter(Mandatory = false, ParameterSetName = "ClearDatabaseServerGroupMappingParameterSetName")]
	[Parameter(Mandatory = false, ParameterSetName = "SetDatabaseServerGroupMappingParameter")]
	public SwitchParameter RemoteObjectModel { get; set; }

	[Parameter(Mandatory = false, ParameterSetName = "ClearDatabaseServerGroupMappingParameterSetName")]
	[Parameter(Mandatory = false, ParameterSetName = "SetDatabaseServerGroupMappingParameter")]
	public SwitchParameter DeveloperSite { get; set; }

	[Parameter(Mandatory = false, ParameterSetName = "ClearDatabaseServerGroupMappingParameterSetName")]
	[Parameter(Mandatory = false, ParameterSetName = "SetDatabaseServerGroupMappingParameter")]
	public SwitchParameter StoreFront { get; set; }

	[Parameter(Mandatory = true, ParameterSetName = "ClearDatabaseServerGroupMappingParameterSetName")]
	public SwitchParameter ClearMapping { get; set; }

	private IEnumerable<PackageSource> PackageSources
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			List<PackageSource> list = new List<PackageSource>();
			SwitchParameter corporateCatalog = CorporateCatalog;
			if (((SwitchParameter)(ref corporateCatalog)).IsPresent)
			{
				list.Add(PackageSource.CorporateCatalog);
			}
			SwitchParameter developerSite = DeveloperSite;
			if (((SwitchParameter)(ref developerSite)).IsPresent)
			{
				list.Add(PackageSource.DeveloperSite);
			}
			SwitchParameter objectModel = ObjectModel;
			if (((SwitchParameter)(ref objectModel)).IsPresent)
			{
				list.Add(PackageSource.ObjectModel);
			}
			SwitchParameter remoteObjectModel = RemoteObjectModel;
			if (((SwitchParameter)(ref remoteObjectModel)).IsPresent)
			{
				list.Add(PackageSource.RemoteObjectModel);
			}
			SwitchParameter storeFront = StoreFront;
			if (((SwitchParameter)(ref storeFront)).IsPresent)
			{
				list.Add(PackageSource.Marketplace);
			}
			return list;
		}
	}

	protected override void UpdateDataObject()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		SPServiceContext val = ServiceContext.Resolve();
		if ((SPServiceContext)null == val)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
			return;
		}
		SPServiceContextScope val2 = new SPServiceContextScope(val);
		try
		{
			AccessServicesWebServiceApplication local = AccessServicesWebServiceApplication.Local;
			SwitchParameter clearMapping = ClearMapping;
			if (((SwitchParameter)(ref clearMapping)).IsPresent)
			{
				foreach (PackageSource packageSource in PackageSources)
				{
					local.ClearSourceDatabaseGroupMapping(packageSource);
				}
			}
			else
			{
				DatabaseServerGroup.ServiceContext = val;
				DatabaseServerGroup.AutoCreate = true;
				AccessServicesDatabaseServerGroup accessServicesDatabaseServerGroup = ((SPCmdletPipeBind<AccessServicesDatabaseServerGroup>)DatabaseServerGroup).Read();
				if (!((Cmdlet)this).ShouldProcess(accessServicesDatabaseServerGroup.GroupName))
				{
					((SPCmdlet)this).SkipProcessCurrentRecord();
					return;
				}
				foreach (PackageSource packageSource2 in PackageSources)
				{
					local.SetSourceDatabaseGroupMapping(packageSource2, accessServicesDatabaseServerGroup.DatabaseServerGroup);
				}
			}
			((SPPersistedObject)local).Update();
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}
}
