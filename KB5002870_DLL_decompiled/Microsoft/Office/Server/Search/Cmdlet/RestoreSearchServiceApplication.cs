using System;
using System.Globalization;
using System.IO;
using System.Management.Automation;
using System.Security;
using System.Xml;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.TopologyExport;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Restore", "SPEnterpriseSearchServiceApplication", SupportsShouldProcess = true)]
[SPCmdlet(RequireUserMachineAdmin = true)]
internal sealed class RestoreSearchServiceApplication : SPNewCmdletBase<SearchServiceApplication>
{
	private SPFarm farm;

	private SPIisWebServiceApplicationPool applicationPool;

	[Parameter(Mandatory = true, ValueFromPipeline = false, Position = 0)]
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

	[Parameter(Mandatory = true, ValueFromPipeline = false, ParameterSetName = "Config")]
	public string DatabaseServer
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["DatabaseServer"];
		}
		set
		{
			((SPCmdlet)this).Fields["DatabaseServer"] = value;
		}
	}

	[Parameter(Mandatory = true, ParameterSetName = "Config")]
	public string DatabaseName
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["DatabaseName"];
		}
		set
		{
			((SPCmdlet)this).Fields["DatabaseName"] = value;
		}
	}

	[Parameter(Mandatory = false, ParameterSetName = "Config")]
	public string DatabaseUsername { get; set; }

	[Parameter(Mandatory = false, ParameterSetName = "Config")]
	public SecureString DatabasePassword { get; set; }

	[Parameter(Mandatory = false, ParameterSetName = "Config")]
	public string FailoverDatabaseServer
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["FailoverDatabaseServer"];
		}
		set
		{
			((SPCmdlet)this).Fields["FailoverDatabaseServer"] = value;
		}
	}

	[Parameter(Mandatory = true, ParameterSetName = "Full")]
	public string TopologyFile
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["TopologyFile"];
		}
		set
		{
			((SPCmdlet)this).Fields["TopologyFile"] = value;
		}
	}

	[Parameter(Mandatory = true)]
	public SPIisWebServiceApplicationPoolPipeBind ApplicationPool
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			return (SPIisWebServiceApplicationPoolPipeBind)((SPCmdlet)this).Fields["ApplicationPool"];
		}
		set
		{
			((SPCmdlet)this).Fields["ApplicationPool"] = value;
		}
	}

	[Parameter(Mandatory = true, ParameterSetName = "Config")]
	public SearchServiceInstancePipeBind AdminSearchServiceInstance
	{
		get
		{
			return (SearchServiceInstancePipeBind)((SPCmdlet)this).Fields["AdminSearchServiceInstance"];
		}
		set
		{
			((SPCmdlet)this).Fields["AdminSearchServiceInstance"] = value;
		}
	}

	[Parameter(Mandatory = false, ParameterSetName = "Full")]
	public SwitchParameter KeepId { get; set; }

	[Parameter(Mandatory = false, ParameterSetName = "Full")]
	public SwitchParameter DeferUpgradeActions { get; set; }

	protected override void InternalValidate()
	{
		farm = DataUtility.ResolveFarm();
		applicationPool = ApplicationPool.Read();
		if ((DatabaseUsername != null && DatabasePassword == null) || (DatabaseUsername == null && DatabasePassword != null))
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)2129));
		}
	}

	protected override SearchServiceApplication CreateDataObject()
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		SearchServiceApplication val = null;
		SearchService service = SearchService.GetService(farm);
		if ((SPPersistedObject)(object)service == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)1348));
		}
		if ((SearchAdminUtils.IsSPFSKU() || SearchAdminUtils.IsMOSSSKUStandalone()) && ((SPPersistedObjectCollection<SPServiceApplication>)(object)service.SearchApplications).Count != 0)
		{
			throw new InvalidOperationException(StringResourceManager.GetStringWithCultureInfo((LocStringId)1259, CultureInfo.CurrentCulture));
		}
		if (!string.IsNullOrEmpty(TopologyFile))
		{
			SearchTopologySettings val2;
			using (TextReader input = new StreamReader(TopologyFile))
			{
				using XmlReader xmlReader = XmlReader.Create(input);
				val2 = new SearchTopologySettings(xmlReader);
			}
			string name = Name;
			SPIisWebServiceApplicationPool obj = applicationPool;
			SwitchParameter keepId = KeepId;
			bool isPresent = ((SwitchParameter)(ref keepId)).IsPresent;
			SwitchParameter deferUpgradeActions = DeferUpgradeActions;
			return service.RestoreApplication(name, val2, obj, isPresent, ((SwitchParameter)(ref deferUpgradeActions)).IsPresent);
		}
		SPDatabaseParameters val3 = SPDatabaseParameters.CreateParameters(DatabaseName, DatabaseServer, DatabaseUsername, DatabasePassword, FailoverDatabaseServer, (SPDatabaseParameterOptions)0);
		return service.RestoreApplication(Name, val3, ((SPCmdletPipeBind<SearchServiceInstance>)AdminSearchServiceInstance).Read(), applicationPool);
	}
}
