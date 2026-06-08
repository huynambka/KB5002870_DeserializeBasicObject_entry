using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x02001285 RID: 4741
	[ClientCallableType(Name = "AppTile", ServerTypeId = "{C84B5B09-0AB8-43F0-8A01-6A7A2EC4C7B9}")]
	internal abstract class SPAppTile : IComparable<SPAppTile>
	{
		// Token: 0x0600BBF5 RID: 48117 RVA: 0x004C3964 File Offset: 0x004C1B64
		internal SPAppTile()
		{
			this.title = string.Empty;
			this.thumbnail = string.Empty;
			this.target = string.Empty;
			this.lastModified = string.Empty;
			this.lastModifiedDate = DateTime.MinValue;
			this.assetId = string.Empty;
			this.version = string.Empty;
			this.description = string.Empty;
			this.contentMarket = string.Empty;
			this.customSettingsUrl = string.Empty;
			this.baseTemplate = SPListTemplateType.InvalidType;
			this.appPrincipalId = string.Empty;
			this.isCorpSite = false;
			this.appStatus = AppStatus.Installed;
		}

		// Token: 0x17003821 RID: 14369
		// (get) Token: 0x0600BBF6 RID: 48118
		[ClientCallable(Name = "AppType")]
		internal abstract AppType AppType { get; }

		// Token: 0x17003822 RID: 14370
		// (get) Token: 0x0600BBF7 RID: 48119 RVA: 0x004C3A05 File Offset: 0x004C1C05
		// (set) Token: 0x0600BBF8 RID: 48120 RVA: 0x004C3A0D File Offset: 0x004C1C0D
		[ClientCallableProperty(SetProperty = false)]
		internal Guid AppId
		{
			get
			{
				return this.id;
			}
			set
			{
				this.id = value;
			}
		}

		// Token: 0x17003823 RID: 14371
		// (get) Token: 0x0600BBF9 RID: 48121 RVA: 0x004C3A16 File Offset: 0x004C1C16
		// (set) Token: 0x0600BBFA RID: 48122 RVA: 0x004C3A1E File Offset: 0x004C1C1E
		[ClientCallableProperty(SetProperty = false)]
		internal SPListTemplateType BaseTemplate
		{
			get
			{
				return this.baseTemplate;
			}
			set
			{
				this.baseTemplate = value;
			}
		}

		// Token: 0x17003824 RID: 14372
		// (get) Token: 0x0600BBFB RID: 48123 RVA: 0x004C3A27 File Offset: 0x004C1C27
		// (set) Token: 0x0600BBFC RID: 48124 RVA: 0x004C3A2F File Offset: 0x004C1C2F
		[ClientCallableProperty(SetProperty = false)]
		internal string ContentMarket
		{
			get
			{
				return this.contentMarket;
			}
			set
			{
				this.contentMarket = value;
			}
		}

		// Token: 0x17003825 RID: 14373
		// (get) Token: 0x0600BBFD RID: 48125 RVA: 0x004C3A38 File Offset: 0x004C1C38
		// (set) Token: 0x0600BBFE RID: 48126 RVA: 0x004C3A40 File Offset: 0x004C1C40
		[ClientCallableProperty(SetProperty = false)]
		internal string CustomSettingsUrl
		{
			get
			{
				return this.customSettingsUrl;
			}
			set
			{
				this.customSettingsUrl = value;
			}
		}

		// Token: 0x17003826 RID: 14374
		// (get) Token: 0x0600BBFF RID: 48127 RVA: 0x004C3A49 File Offset: 0x004C1C49
		// (set) Token: 0x0600BC00 RID: 48128 RVA: 0x004C3A51 File Offset: 0x004C1C51
		[ClientCallableProperty(SetProperty = false)]
		internal SPAppSource AppSource
		{
			get
			{
				return this.appSource;
			}
			set
			{
				this.appSource = value;
			}
		}

		// Token: 0x17003827 RID: 14375
		// (get) Token: 0x0600BC01 RID: 48129 RVA: 0x004C3A5A File Offset: 0x004C1C5A
		// (set) Token: 0x0600BC02 RID: 48130 RVA: 0x004C3A62 File Offset: 0x004C1C62
		[ClientCallableProperty(SetProperty = false)]
		internal string AssetId
		{
			get
			{
				return this.assetId;
			}
			set
			{
				this.assetId = value;
			}
		}

		// Token: 0x17003828 RID: 14376
		// (get) Token: 0x0600BC03 RID: 48131 RVA: 0x004C3A6B File Offset: 0x004C1C6B
		// (set) Token: 0x0600BC04 RID: 48132 RVA: 0x004C3A73 File Offset: 0x004C1C73
		[ClientCallableProperty(SetProperty = false)]
		internal string Description
		{
			get
			{
				return this.description;
			}
			set
			{
				this.description = value;
			}
		}

		// Token: 0x17003829 RID: 14377
		// (get) Token: 0x0600BC05 RID: 48133 RVA: 0x004C3A7C File Offset: 0x004C1C7C
		// (set) Token: 0x0600BC06 RID: 48134 RVA: 0x004C3A84 File Offset: 0x004C1C84
		[ClientCallableProperty(SetProperty = false)]
		internal string Version
		{
			get
			{
				return this.version;
			}
			set
			{
				this.version = value;
			}
		}

		// Token: 0x1700382A RID: 14378
		// (get) Token: 0x0600BC07 RID: 48135 RVA: 0x004C3A8D File Offset: 0x004C1C8D
		// (set) Token: 0x0600BC08 RID: 48136 RVA: 0x004C3A95 File Offset: 0x004C1C95
		[ClientCallableProperty(SetProperty = false)]
		internal Guid ProductId
		{
			get
			{
				return this.productId;
			}
			set
			{
				this.productId = value;
			}
		}

		// Token: 0x1700382B RID: 14379
		// (get) Token: 0x0600BC09 RID: 48137 RVA: 0x004C3A9E File Offset: 0x004C1C9E
		// (set) Token: 0x0600BC0A RID: 48138 RVA: 0x004C3AA6 File Offset: 0x004C1CA6
		[ClientCallableProperty(SetProperty = false)]
		internal string Title
		{
			get
			{
				return this.title;
			}
			set
			{
				this.title = value;
			}
		}

		// Token: 0x1700382C RID: 14380
		// (get) Token: 0x0600BC0B RID: 48139 RVA: 0x004C3AAF File Offset: 0x004C1CAF
		// (set) Token: 0x0600BC0C RID: 48140 RVA: 0x004C3AB7 File Offset: 0x004C1CB7
		[ClientCallableProperty(SetProperty = false)]
		internal string Thumbnail
		{
			get
			{
				return this.thumbnail;
			}
			set
			{
				this.thumbnail = value;
			}
		}

		// Token: 0x1700382D RID: 14381
		// (get) Token: 0x0600BC0D RID: 48141 RVA: 0x004C3AC0 File Offset: 0x004C1CC0
		// (set) Token: 0x0600BC0E RID: 48142 RVA: 0x004C3AC8 File Offset: 0x004C1CC8
		[ClientCallableProperty(SetProperty = false)]
		internal string Target
		{
			get
			{
				return this.target;
			}
			set
			{
				this.target = value;
			}
		}

		// Token: 0x1700382E RID: 14382
		// (get) Token: 0x0600BC0F RID: 48143 RVA: 0x004C3AD1 File Offset: 0x004C1CD1
		// (set) Token: 0x0600BC10 RID: 48144 RVA: 0x004C3AD9 File Offset: 0x004C1CD9
		[ClientCallableProperty(SetProperty = false)]
		internal string LastModified
		{
			get
			{
				return this.lastModified;
			}
			set
			{
				this.lastModified = value;
			}
		}

		// Token: 0x1700382F RID: 14383
		// (get) Token: 0x0600BC11 RID: 48145 RVA: 0x004C3AE2 File Offset: 0x004C1CE2
		// (set) Token: 0x0600BC12 RID: 48146 RVA: 0x004C3AEA File Offset: 0x004C1CEA
		[ClientCallableProperty(SetProperty = false, IsBeta = true)]
		internal DateTime LastModifiedDate
		{
			get
			{
				return this.lastModifiedDate;
			}
			set
			{
				this.lastModifiedDate = value;
			}
		}

		// Token: 0x17003830 RID: 14384
		// (get) Token: 0x0600BC13 RID: 48147 RVA: 0x004C3AF3 File Offset: 0x004C1CF3
		// (set) Token: 0x0600BC14 RID: 48148 RVA: 0x004C3AFB File Offset: 0x004C1CFB
		[ClientCallableProperty(SetProperty = false)]
		internal int ChildCount
		{
			get
			{
				return this.childCount;
			}
			set
			{
				this.childCount = value;
			}
		}

		// Token: 0x17003831 RID: 14385
		// (get) Token: 0x0600BC15 RID: 48149 RVA: 0x004C3B04 File Offset: 0x004C1D04
		// (set) Token: 0x0600BC16 RID: 48150 RVA: 0x004C3B0C File Offset: 0x004C1D0C
		[ClientCallableProperty(SetProperty = false)]
		internal string AppPrincipalId
		{
			get
			{
				return this.appPrincipalId;
			}
			set
			{
				this.appPrincipalId = value;
			}
		}

		// Token: 0x17003832 RID: 14386
		// (get) Token: 0x0600BC17 RID: 48151 RVA: 0x004C3B15 File Offset: 0x004C1D15
		// (set) Token: 0x0600BC18 RID: 48152 RVA: 0x004C3B1D File Offset: 0x004C1D1D
		[ClientCallableProperty(SetProperty = false)]
		internal bool IsCorporateCatalogSite
		{
			get
			{
				return this.isCorpSite;
			}
			set
			{
				this.isCorpSite = value;
			}
		}

		// Token: 0x17003833 RID: 14387
		// (get) Token: 0x0600BC19 RID: 48153 RVA: 0x004C3B26 File Offset: 0x004C1D26
		// (set) Token: 0x0600BC1A RID: 48154 RVA: 0x004C3B2E File Offset: 0x004C1D2E
		[ClientCallableProperty(SetProperty = false)]
		internal AppStatus AppStatus
		{
			get
			{
				return this.appStatus;
			}
			set
			{
				this.appStatus = value;
			}
		}

		// Token: 0x17003834 RID: 14388
		// (get) Token: 0x0600BC1B RID: 48155 RVA: 0x004C3B38 File Offset: 0x004C1D38
		private short AppTileOrder
		{
			get
			{
				short num;
				switch (this.AppType)
				{
				case AppType.Doclib:
					num = 0;
					break;
				case AppType.List:
					num = 1;
					break;
				case AppType.Tenant:
				case AppType.Instance:
				case AppType.Feature:
				case AppType.CommonList:
					num = 2;
					break;
				default:
					ULS.ShipAssertTag(5269146U, ULSCat.msoulscat_WSS_General, false, "Unknown app type.", new object[0]);
					num = -1;
					break;
				}
				return num;
			}
		}

		// Token: 0x0600BC1C RID: 48156 RVA: 0x004C3B98 File Offset: 0x004C1D98
		int IComparable<SPAppTile>.CompareTo(SPAppTile other)
		{
			int num;
			if (other == null)
			{
				num = -1;
			}
			else if (this.AppTileOrder < other.AppTileOrder)
			{
				num = -1;
			}
			else if (this.AppTileOrder > other.AppTileOrder)
			{
				num = 1;
			}
			else
			{
				num = ((string.Compare(this.Title, other.Title, true, CultureInfo.CurrentUICulture) < 0) ? (-1) : 1);
			}
			return num;
		}

		// Token: 0x04006EC7 RID: 28359
		internal static readonly int InvalidChildCount = -1;

		// Token: 0x04006EC8 RID: 28360
		private string title;

		// Token: 0x04006EC9 RID: 28361
		private string thumbnail;

		// Token: 0x04006ECA RID: 28362
		private string target;

		// Token: 0x04006ECB RID: 28363
		private string lastModified;

		// Token: 0x04006ECC RID: 28364
		private DateTime lastModifiedDate;

		// Token: 0x04006ECD RID: 28365
		private int childCount;

		// Token: 0x04006ECE RID: 28366
		private Guid id;

		// Token: 0x04006ECF RID: 28367
		private Guid productId;

		// Token: 0x04006ED0 RID: 28368
		private string assetId;

		// Token: 0x04006ED1 RID: 28369
		private string version;

		// Token: 0x04006ED2 RID: 28370
		private string description;

		// Token: 0x04006ED3 RID: 28371
		private SPAppSource appSource;

		// Token: 0x04006ED4 RID: 28372
		private string contentMarket;

		// Token: 0x04006ED5 RID: 28373
		private string customSettingsUrl;

		// Token: 0x04006ED6 RID: 28374
		private SPListTemplateType baseTemplate;

		// Token: 0x04006ED7 RID: 28375
		private string appPrincipalId;

		// Token: 0x04006ED8 RID: 28376
		private bool isCorpSite;

		// Token: 0x04006ED9 RID: 28377
		private AppStatus appStatus;
	}
}
