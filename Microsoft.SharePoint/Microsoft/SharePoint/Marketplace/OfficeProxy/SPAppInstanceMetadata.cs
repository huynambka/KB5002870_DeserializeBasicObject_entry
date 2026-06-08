using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ClientSideComponent;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy
{
	// Token: 0x02001CF2 RID: 7410
	internal class SPAppInstanceMetadata : SPStorefrontData
	{
		// Token: 0x17005907 RID: 22791
		// (get) Token: 0x06012509 RID: 75017 RVA: 0x007073BB File Offset: 0x007055BB
		// (set) Token: 0x0601250A RID: 75018 RVA: 0x007073CE File Offset: 0x007055CE
		public int InstanceStatus
		{
			get
			{
				return SPStorefrontData.ToIntIfNotNullWithDefault(base.GetPropertyValue("InstanceStatus"), -1);
			}
			set
			{
				base.SetPropertyValue("InstanceStatus", value);
			}
		}

		// Token: 0x17005908 RID: 22792
		// (get) Token: 0x0601250B RID: 75019 RVA: 0x007073E1 File Offset: 0x007055E1
		// (set) Token: 0x0601250C RID: 75020 RVA: 0x007073F3 File Offset: 0x007055F3
		public Guid Id
		{
			get
			{
				return SPStorefrontData.ToGuid(base.GetPropertyValue("ID"));
			}
			set
			{
				base.SetGuidPropertyValue("ID", value);
			}
		}

		// Token: 0x17005909 RID: 22793
		// (get) Token: 0x0601250D RID: 75021 RVA: 0x00707401 File Offset: 0x00705601
		// (set) Token: 0x0601250E RID: 75022 RVA: 0x00707413 File Offset: 0x00705613
		public bool IsDownloadInvalidated
		{
			get
			{
				return SPStorefrontData.ToBool(base.GetPropertyValue("IsDownloadInvalidated"));
			}
			set
			{
				base.SetBoolPropertyValue("IsDownloadInvalidated", value);
			}
		}

		// Token: 0x1700590A RID: 22794
		// (get) Token: 0x0601250F RID: 75023 RVA: 0x00707421 File Offset: 0x00705621
		// (set) Token: 0x06012510 RID: 75024 RVA: 0x00707433 File Offset: 0x00705633
		public string AppPrincipalId
		{
			get
			{
				return SPStorefrontData.ToStringIfNotNull(base.GetPropertyValue("AppPrincipalId"));
			}
			set
			{
				base.SetPropertyValue("AppPrincipalId", value);
			}
		}

		// Token: 0x06012511 RID: 75025 RVA: 0x00707441 File Offset: 0x00705641
		public SPAppInstanceMetadata(Dictionary<string, object> appProperties)
			: base(appProperties)
		{
		}

		// Token: 0x06012512 RID: 75026 RVA: 0x0070744A File Offset: 0x0070564A
		public SPAppInstanceMetadata()
		{
		}

		// Token: 0x06012513 RID: 75027 RVA: 0x00707454 File Offset: 0x00705654
		public static SPAppInstanceMetadata Create(SPAppInstance instance)
		{
			SPAppInstanceMetadata spappInstanceMetadata;
			if (SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled())
			{
				spappInstanceMetadata = new SPAppInstanceMetadata(new Dictionary<string, object>())
				{
					InstanceStatus = (int)instance.Status,
					Id = instance.Id,
					IsDownloadInvalidated = instance.App.IsDownloadInvalidated,
					AppPrincipalId = instance.AppPrincipalId
				};
			}
			else
			{
				spappInstanceMetadata = new SPAppInstanceMetadata(new Dictionary<string, object>())
				{
					InstanceStatus = (int)instance.Status,
					Id = instance.Id,
					IsDownloadInvalidated = instance.App.IsDownloadInvalidated
				};
			}
			return spappInstanceMetadata;
		}
	}
}
