using System;
using System.Collections;
using System.Linq;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Set", "SPEnterpriseSearchPrimaryHostController", SupportsShouldProcess = true)]
internal sealed class SetPrimaryHostController : SPSetCmdletBase<SearchRuntimeService>
{
	private SearchServiceInstance searchServiceInstanceObject;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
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
	public SwitchParameter Force
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			return (SwitchParameter)((SPCmdlet)this).Fields["Force"];
		}
		set
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			((SPCmdlet)this).Fields["Force"] = value;
		}
	}

	protected override void InternalValidate()
	{
		SPFarm val = DataUtility.ResolveFarm();
		base.DataObject = SearchRuntimeService.GetService(val);
		searchServiceInstanceObject = ((SPCmdletPipeBind<SearchServiceInstance>)SearchServiceInstance).Read();
		if ((SPPersistedObject)(object)base.DataObject == (SPPersistedObject)null || (SPPersistedObject)(object)searchServiceInstanceObject == (SPPersistedObject)null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override void UpdateDataObject()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((SPPersistedObject)searchServiceInstanceObject).Status != 0)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)1632));
		}
		if (ValidateRepositoryLatestAvailable())
		{
			base.DataObject.PrimaryHostURL = $"net.tcp://{((SPServiceInstance)searchServiceInstanceObject).Server.Address}/ceres/hostcontroller/nettcp";
			((SPPersistedObject)base.DataObject).Update();
		}
	}

	private bool ValidateRepositoryLatestAvailable()
	{
		long num = ((IEnumerable)((SPService)base.DataObject).Instances).OfType<SearchRuntimeServiceInstance>().Max((SearchRuntimeServiceInstance instance) => instance.RepositoryVersion);
		long repositoryVersion = ((SPPersistedObjectCollection<SPServiceInstance>)(object)((SPServiceInstance)searchServiceInstanceObject).Server.ServiceInstances).GetValue<SearchRuntimeServiceInstance>().RepositoryVersion;
		if (num > repositoryVersion)
		{
			return ConfirmShouldProcess(string.Format(StringResourceManager.GetString((LocStringId)1364), ((SPPersistedObject)((SPServiceInstance)searchServiceInstanceObject).Server).Name));
		}
		if (base.DataObject.PrimaryRepositoryVersion > repositoryVersion)
		{
			return ConfirmShouldProcess(StringResourceManager.GetString((LocStringId)1365));
		}
		return true;
	}

	private bool ConfirmShouldProcess(string message)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (((Cmdlet)this).ShouldProcess(((SPPersistedObject)((SPServiceInstance)searchServiceInstanceObject).Server).Name))
		{
			if (((SPCmdlet)this).Fields["Force"] != null)
			{
				SwitchParameter force = Force;
				if (((SwitchParameter)(ref force)).IsPresent)
				{
					return true;
				}
			}
			return ((Cmdlet)this).ShouldContinue(message, StringResourceManager.GetString((LocStringId)1366));
		}
		return true;
	}
}
