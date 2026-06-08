using System;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("New", "SPEnterpriseSearchServiceApplicationProxy", SupportsShouldProcess = true, DefaultParameterSetName = "Uri")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class NewSearchServiceApplicationProxy : SPNewCmdletBase<SearchServiceApplicationProxy>
{
	private SPFarm farm;

	private Uri uri;

	[Parameter(ParameterSetName = "SSA", Mandatory = true)]
	public SearchServiceApplicationPipeBind SearchApplication { get; set; }

	[Parameter(Mandatory = false, Position = 0)]
	public string Name { get; set; }

	[Parameter(ParameterSetName = "Uri", Mandatory = true)]
	public string Uri { get; set; }

	[Parameter(Mandatory = false)]
	public SwitchParameter Partitioned { get; set; }

	[Parameter(Mandatory = false)]
	public SwitchParameter MergeWithDefaultPartition { get; set; }

	protected override void InternalValidate()
	{
		farm = DataUtility.ResolveFarm();
		string parameterSetName;
		if ((parameterSetName = ((PSCmdlet)this).ParameterSetName) != null && parameterSetName == "SSA")
		{
			uri = ((SPIisWebServiceApplication)((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read()).Uri;
		}
		else
		{
			uri = new Uri(Uri);
		}
		if (string.IsNullOrEmpty(Name))
		{
			Name = SearchAdminUtils.SuggestNewSSAProxyName();
		}
	}

	protected override SearchServiceApplicationProxy CreateDataObject()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		SearchQueryAndSiteSettingsServiceProxy value = ((SPPersistedObjectCollection<SPServiceProxy>)(object)farm.ServiceProxies).GetValue<SearchQueryAndSiteSettingsServiceProxy>();
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2048));
		}
		SwitchParameter partitioned = Partitioned;
		SPPartitionOptions sPPartitionOptions = (((SwitchParameter)(ref partitioned)).IsPresent ? SPPartitionOptions.UniquePartitionPerSubscription : SPPartitionOptions.UnPartitioned);
		SearchServiceApplicationProxy val = new SearchServiceApplicationProxy(Name, value, uri, sPPartitionOptions);
		SwitchParameter partitioned2 = Partitioned;
		if (((SwitchParameter)(ref partitioned2)).IsPresent)
		{
			SwitchParameter mergeWithDefaultPartition = MergeWithDefaultPartition;
			val.MergeWithDefaultPartition = ((SwitchParameter)(ref mergeWithDefaultPartition)).IsPresent;
		}
		((SPPersistedObject)val).Update(true);
		((SPPersistedObject)val).Provision();
		SPServiceApplicationProxyGroup val2 = SPServiceApplicationProxyGroup.Default;
		if (!val2.ContainsType(typeof(SearchServiceApplicationProxy)))
		{
			val2.Add((SPServiceApplicationProxy)(object)val);
			((SPPersistedObject)val2).Update();
		}
		return val;
	}
}
