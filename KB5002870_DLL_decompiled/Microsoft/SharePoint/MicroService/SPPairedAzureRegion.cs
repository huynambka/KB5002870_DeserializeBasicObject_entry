using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MicroService;

[Guid("CAD4A181-3B6C-4817-B22A-E3BAB9B6BDED")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPPairedAzureRegion : SPPersistedObject
{
	public const string ConfigObjectName = "PairedAzureRegions";

	private const string GOVERNMENT_FARM = "US_2_Content";

	internal static Dictionary<string, string> DatacenterToAzureRegion = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		{ "AM1", "westeurope" },
		{ "AM3", "westeurope" },
		{ "AMS04", "westeurope" },
		{ "AMS05", "westeurope" },
		{ "AMS06", "westeurope" },
		{ "AMS20", "westeurope" },
		{ "BJB", "chinanorth" },
		{ "BL2", "eastus" },
		{ "BL20", "eastus" },
		{ "BL6", "eastus" },
		{ "BLU", "eastus" },
		{ "BN1", "eastus2" },
		{ "BN3", "eastus2" },
		{ "BN4", "eastus2" },
		{ "BOM01", "westindia" },
		{ "CH1", "northcentralus" },
		{ "CHI20", "northcentralus" },
		{ "CHI21", "northcentralus" },
		{ "CO1", "northcentralus" },
		{ "CPK", "northcentralus" },
		{ "CPQ", "brazilsouth" },
		{ "CPQ01", "brazilsouth" },
		{ "CPQ02", "brazilsouth" },
		{ "CPX", "southcentralus" },
		{ "CWL20", "ukwest" },
		{ "DB3", "northeurope" },
		{ "DB4", "northeurope" },
		{ "DB5", "northeurope" },
		{ "DM1", "centralus" },
		{ "DM2", "centralus" },
		{ "DM3", "centralus" },
		{ "DUB06", "northeurope" },
		{ "DUB07", "northeurope" },
		{ "FRA20", "germanycentral" },
		{ "GRU", "southcentralus" },
		{ "HK2", "eastasia" },
		{ "HKG20", "eastasia" },
		{ "HKN", "eastasia" },
		{ "IDC", "westindia" },
		{ "KAW", "japaneast" },
		{ "LEJ20", "germanynortheast" },
		{ "LON20", "uksouth2" },
		{ "LON21", "uksouth" },
		{ "MAA01", "southindia" },
		{ "MEL", "australiasoutheast" },
		{ "MEL01", "australiasoutheast" },
		{ "MEL20", "australiasoutheast" },
		{ "MME20", "uknorth" },
		{ "MRS20", "francesouth" },
		{ "OSA", "japanwest" },
		{ "OSA01", "japanwest" },
		{ "OSA02", "japanwest" },
		{ "OSA20", "japanwest" },
		{ "PAR20", "francecentral" },
		{ "PUS20", "koreasouth" },
		{ "SEL20", "koreacentral" },
		{ "SG1", "southeastasia" },
		{ "SG2", "southeastasia" },
		{ "SHA", "chinaeast" },
		{ "SN1", "southcentralus" },
		{ "SN2", "southcentralus" },
		{ "SN4", "southcentralus" },
		{ "SN6", "southcentralus" },
		{ "SYD", "australiaeast" },
		{ "SYD03", "australiaeast" },
		{ "SYD23", "australiaeast" },
		{ "TYO01", "japaneast" },
		{ "TYO21", "japaneast" },
		{ "YQB20", "canadaeast" },
		{ "YTO20", "canadacentral" },
		{ "AutoINTPPE", "northcentralus" },
		{ "Bjspintop", "eastasia" },
		{ "DevBox", "eastus" },
		{ "Lab16", "northcentralus" },
		{ "LocalGrid", "northcentralus" },
		{ "Oslo", "northeurope" },
		{ "RedmondRidge", "southcentralus" },
		{ "RedmondRidgePHX", "southcentralus" }
	};

	internal static Dictionary<string, string> DatacenterToAzureRegionGov = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		{ "DM2", "usgovtexas" },
		{ "BN1", "usgovvirginia" }
	};

	[Persisted]
	private string _primary;

	[Persisted]
	private string _primaryDataCenter;

	[Persisted]
	private string _secondary;

	[Persisted]
	private string _secondaryDataCenter;

	[Persisted]
	private bool? _isGovernment;

	internal string Primary
	{
		get
		{
			if (string.IsNullOrEmpty(_primary))
			{
				if (string.IsNullOrEmpty(PrimaryDataCenter))
				{
					return string.Empty;
				}
				return LookupAzureRegion(PrimaryDataCenter);
			}
			return _primary;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				_primary = string.Empty;
			}
			else
			{
				_primary = value;
			}
		}
	}

	internal string PrimaryDataCenter
	{
		get
		{
			if (string.IsNullOrEmpty(_primaryDataCenter))
			{
				SPFarm local = SPFarm.Local;
				if (local == null || !local.InitializationSettings.IsEnabled)
				{
					ULS.SendTraceTag(20465367u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unable to obtain the local farm or its settings");
					return string.Empty;
				}
				_primaryDataCenter = local.InitializationSettings.GetValue<string>("GridNetworkDataCenter");
			}
			return _primaryDataCenter;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				_primaryDataCenter = string.Empty;
			}
			else
			{
				_primaryDataCenter = value;
			}
		}
	}

	internal string Secondary
	{
		get
		{
			if (string.IsNullOrEmpty(_secondary))
			{
				if (string.IsNullOrEmpty(SecondaryDataCenter))
				{
					ULS.SendTraceTag(20465368u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Both Secondary and SecondaryDataCenter are not set");
					return string.Empty;
				}
				return LookupAzureRegion(SecondaryDataCenter);
			}
			return _secondary;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				_secondary = string.Empty;
			}
			else
			{
				_secondary = value;
			}
		}
	}

	internal string SecondaryDataCenter
	{
		get
		{
			return _secondaryDataCenter;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				_secondaryDataCenter = string.Empty;
			}
			else
			{
				_secondaryDataCenter = value;
			}
		}
	}

	internal bool IsGovernment
	{
		get
		{
			if (!_isGovernment.HasValue)
			{
				SPFarm local = SPFarm.Local;
				string value = local.InitializationSettings.GetValue<string>("GridFarmLabel");
				if (value.Equals("US_2_Content", StringComparison.InvariantCultureIgnoreCase))
				{
					_isGovernment = true;
				}
				else
				{
					_isGovernment = false;
				}
			}
			return _isGovernment.Value;
		}
		set
		{
			_isGovernment = value;
		}
	}

	internal static SPPairedAzureRegion Local
	{
		get
		{
			SPFarm local = SPFarm.Local;
			if (null == local)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "NoFarmObject"));
			}
			SPPairedAzureRegion sPPairedAzureRegion = local.GetObject("PairedAzureRegions", local.Id, typeof(SPPairedAzureRegion)) as SPPairedAzureRegion;
			if (null == sPPairedAzureRegion)
			{
				sPPairedAzureRegion = new SPPairedAzureRegion(local);
				sPPairedAzureRegion.Update();
			}
			return sPPairedAzureRegion;
		}
	}

	internal SPPairedAzureRegion()
	{
	}

	internal SPPairedAzureRegion(SPFarm parent)
		: base("PairedAzureRegions", parent)
	{
	}

	private string LookupAzureRegion(string datacenter)
	{
		string value = string.Empty;
		if (string.IsNullOrEmpty(datacenter))
		{
			return value;
		}
		if (IsGovernment)
		{
			if (!DatacenterToAzureRegionGov.TryGetValue(datacenter, out value))
			{
				ULS.SendTraceTag(20267154u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unable to find the government azure region for primary [{0}]", datacenter);
			}
		}
		else if (!DatacenterToAzureRegion.TryGetValue(datacenter, out value))
		{
			ULS.SendTraceTag(20267155u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unable to find the azure region for primary [{0}]", datacenter);
		}
		return value;
	}
}
