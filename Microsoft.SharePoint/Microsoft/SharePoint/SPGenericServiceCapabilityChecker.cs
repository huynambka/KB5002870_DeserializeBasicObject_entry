using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001D00 RID: 7424
	internal class SPGenericServiceCapabilityChecker : SPCapabilityChecker
	{
		// Token: 0x060125D3 RID: 75219 RVA: 0x0070C408 File Offset: 0x0070A608
		internal SPGenericServiceCapabilityChecker(Guid svcCapabilityID, string svcCapabilityName, string svcProxyType, string licenseID)
		{
			this.capabilityID = svcCapabilityID;
			this.capabilityName = svcCapabilityName;
			this.userLicenseEntityID = licenseID;
			this.serviceProxyType = svcProxyType;
		}

		// Token: 0x17005937 RID: 22839
		// (get) Token: 0x060125D4 RID: 75220 RVA: 0x0070C464 File Offset: 0x0070A664
		public override Guid CapabilityID
		{
			get
			{
				return this.capabilityID;
			}
		}

		// Token: 0x17005938 RID: 22840
		// (get) Token: 0x060125D5 RID: 75221 RVA: 0x0070C46C File Offset: 0x0070A66C
		internal string CapabilityName
		{
			get
			{
				if (this.capabilityName.StartsWith("$Resources", StringComparison.Ordinal))
				{
					return SPUtility.GetLocalizedString(this.capabilityName, null, (uint)CultureInfo.CurrentUICulture.LCID);
				}
				return this.capabilityName;
			}
		}

		// Token: 0x060125D6 RID: 75222 RVA: 0x0070C4A0 File Offset: 0x0070A6A0
		public override IEnumerable<string> GetMissingServiceDependencyNames(SPWeb hostWeb)
		{
			SPServiceApplicationProxyGroup serviceApplicationProxyGroup = hostWeb.Site.WebApplication.ServiceApplicationProxyGroup;
			List<string> list = new List<string>();
			if (serviceApplicationProxyGroup != null)
			{
				foreach (SPServiceApplicationProxy spserviceApplicationProxy in serviceApplicationProxyGroup.Proxies)
				{
					string text = spserviceApplicationProxy.GetType().ToString();
					if (string.Equals(text, this.serviceProxyType, StringComparison.Ordinal))
					{
						return list;
					}
				}
			}
			list.Add(this.CapabilityName);
			return list;
		}

		// Token: 0x060125D7 RID: 75223 RVA: 0x0070C53C File Offset: 0x0070A73C
		public override IEnumerable<string> CheckUsageRightForCurrentUser(SPWeb hostWeb)
		{
			List<string> list = new List<string>();
			if (!string.IsNullOrWhiteSpace(this.userLicenseEntityID) && !hostWeb.Site.WebApplication.IsUserLicensedForEntity(this.userLicenseEntityID))
			{
				list.Add(this.CapabilityName);
			}
			return list;
		}

		// Token: 0x0400C1AC RID: 49580
		private Guid capabilityID = Guid.Empty;

		// Token: 0x0400C1AD RID: 49581
		private string capabilityName = string.Empty;

		// Token: 0x0400C1AE RID: 49582
		private string serviceProxyType = string.Empty;

		// Token: 0x0400C1AF RID: 49583
		private string userLicenseEntityID = string.Empty;
	}
}
