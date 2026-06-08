using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MicroService
{
	// Token: 0x02001D1F RID: 7455
	[Guid("CAD4A181-3B6C-4817-B22A-E3BAB9B6BDED")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPPairedAzureRegion : SPPersistedObject
	{
		// Token: 0x060126E9 RID: 75497 RVA: 0x007139EE File Offset: 0x00711BEE
		internal SPPairedAzureRegion()
		{
		}

		// Token: 0x060126EA RID: 75498 RVA: 0x007139F6 File Offset: 0x00711BF6
		internal SPPairedAzureRegion(SPFarm parent)
			: base("PairedAzureRegions", parent)
		{
		}

		// Token: 0x17005978 RID: 22904
		// (get) Token: 0x060126EB RID: 75499 RVA: 0x00713A04 File Offset: 0x00711C04
		// (set) Token: 0x060126EC RID: 75500 RVA: 0x00713A39 File Offset: 0x00711C39
		internal string Primary
		{
			get
			{
				if (!string.IsNullOrEmpty(this._primary))
				{
					return this._primary;
				}
				if (string.IsNullOrEmpty(this.PrimaryDataCenter))
				{
					return string.Empty;
				}
				return this.LookupAzureRegion(this.PrimaryDataCenter);
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					this._primary = string.Empty;
					return;
				}
				this._primary = value;
			}
		}

		// Token: 0x17005979 RID: 22905
		// (get) Token: 0x060126ED RID: 75501 RVA: 0x00713A58 File Offset: 0x00711C58
		// (set) Token: 0x060126EE RID: 75502 RVA: 0x00713AC6 File Offset: 0x00711CC6
		internal string PrimaryDataCenter
		{
			get
			{
				if (string.IsNullOrEmpty(this._primaryDataCenter))
				{
					SPFarm local = SPFarm.Local;
					if (local == null || !local.InitializationSettings.IsEnabled)
					{
						ULS.SendTraceTag(20465367U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unable to obtain the local farm or its settings");
						return string.Empty;
					}
					this._primaryDataCenter = local.InitializationSettings.GetValue<string>("GridNetworkDataCenter");
				}
				return this._primaryDataCenter;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					this._primaryDataCenter = string.Empty;
					return;
				}
				this._primaryDataCenter = value;
			}
		}

		// Token: 0x1700597A RID: 22906
		// (get) Token: 0x060126EF RID: 75503 RVA: 0x00713AE4 File Offset: 0x00711CE4
		// (set) Token: 0x060126F0 RID: 75504 RVA: 0x00713B3A File Offset: 0x00711D3A
		internal string Secondary
		{
			get
			{
				if (!string.IsNullOrEmpty(this._secondary))
				{
					return this._secondary;
				}
				if (string.IsNullOrEmpty(this.SecondaryDataCenter))
				{
					ULS.SendTraceTag(20465368U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Both Secondary and SecondaryDataCenter are not set");
					return string.Empty;
				}
				return this.LookupAzureRegion(this.SecondaryDataCenter);
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					this._secondary = string.Empty;
					return;
				}
				this._secondary = value;
			}
		}

		// Token: 0x1700597B RID: 22907
		// (get) Token: 0x060126F1 RID: 75505 RVA: 0x00713B57 File Offset: 0x00711D57
		// (set) Token: 0x060126F2 RID: 75506 RVA: 0x00713B5F File Offset: 0x00711D5F
		internal string SecondaryDataCenter
		{
			get
			{
				return this._secondaryDataCenter;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					this._secondaryDataCenter = string.Empty;
					return;
				}
				this._secondaryDataCenter = value;
			}
		}

		// Token: 0x1700597C RID: 22908
		// (get) Token: 0x060126F3 RID: 75507 RVA: 0x00713B7C File Offset: 0x00711D7C
		// (set) Token: 0x060126F4 RID: 75508 RVA: 0x00713BE0 File Offset: 0x00711DE0
		internal bool IsGovernment
		{
			get
			{
				if (this._isGovernment == null)
				{
					SPFarm local = SPFarm.Local;
					string value = local.InitializationSettings.GetValue<string>("GridFarmLabel");
					if (value.Equals("US_2_Content", StringComparison.InvariantCultureIgnoreCase))
					{
						this._isGovernment = new bool?(true);
					}
					else
					{
						this._isGovernment = new bool?(false);
					}
				}
				return this._isGovernment.Value;
			}
			set
			{
				this._isGovernment = new bool?(value);
			}
		}

		// Token: 0x1700597D RID: 22909
		// (get) Token: 0x060126F5 RID: 75509 RVA: 0x00713BF0 File Offset: 0x00711DF0
		internal static SPPairedAzureRegion Local
		{
			get
			{
				SPFarm local = SPFarm.Local;
				if (null == local)
				{
					throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "NoFarmObject", new object[0]));
				}
				SPPairedAzureRegion sppairedAzureRegion = local.GetObject("PairedAzureRegions", local.Id, typeof(SPPairedAzureRegion)) as SPPairedAzureRegion;
				if (null == sppairedAzureRegion)
				{
					sppairedAzureRegion = new SPPairedAzureRegion(local);
					sppairedAzureRegion.Update();
				}
				return sppairedAzureRegion;
			}
		}

		// Token: 0x060126F6 RID: 75510 RVA: 0x00713C60 File Offset: 0x00711E60
		private string LookupAzureRegion(string datacenter)
		{
			string empty = string.Empty;
			if (string.IsNullOrEmpty(datacenter))
			{
				return empty;
			}
			if (this.IsGovernment)
			{
				if (!SPPairedAzureRegion.DatacenterToAzureRegionGov.TryGetValue(datacenter, out empty))
				{
					ULS.SendTraceTag(20267154U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unable to find the government azure region for primary [{0}]", new object[] { datacenter });
				}
			}
			else if (!SPPairedAzureRegion.DatacenterToAzureRegion.TryGetValue(datacenter, out empty))
			{
				ULS.SendTraceTag(20267155U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unable to find the azure region for primary [{0}]", new object[] { datacenter });
			}
			return empty;
		}

		// Token: 0x0400C293 RID: 49811
		public const string ConfigObjectName = "PairedAzureRegions";

		// Token: 0x0400C294 RID: 49812
		private const string GOVERNMENT_FARM = "US_2_Content";

		// Token: 0x0400C295 RID: 49813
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

		// Token: 0x0400C296 RID: 49814
		internal static Dictionary<string, string> DatacenterToAzureRegionGov = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
		{
			{ "DM2", "usgovtexas" },
			{ "BN1", "usgovvirginia" }
		};

		// Token: 0x0400C297 RID: 49815
		[Persisted]
		private string _primary;

		// Token: 0x0400C298 RID: 49816
		[Persisted]
		private string _primaryDataCenter;

		// Token: 0x0400C299 RID: 49817
		[Persisted]
		private string _secondary;

		// Token: 0x0400C29A RID: 49818
		[Persisted]
		private string _secondaryDataCenter;

		// Token: 0x0400C29B RID: 49819
		[Persisted]
		private bool? _isGovernment;
	}
}
