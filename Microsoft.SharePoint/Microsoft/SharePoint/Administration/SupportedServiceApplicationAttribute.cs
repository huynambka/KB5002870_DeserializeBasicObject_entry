using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B80 RID: 2944
	[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SupportedServiceApplicationAttribute : Attribute
	{
		// Token: 0x06007D1A RID: 32026 RVA: 0x003948BC File Offset: 0x00392ABC
		public SupportedServiceApplicationAttribute(string classId, string minimumVersion, Type proxyType)
		{
			this.m_ClassId = new Guid(classId);
			this.m_MinimumVersion = new Version(minimumVersion);
			this.m_ProxyType = proxyType;
		}

		// Token: 0x17002462 RID: 9314
		// (get) Token: 0x06007D1B RID: 32027 RVA: 0x003948E3 File Offset: 0x00392AE3
		public Guid ClassId
		{
			get
			{
				return this.m_ClassId;
			}
		}

		// Token: 0x17002463 RID: 9315
		// (get) Token: 0x06007D1C RID: 32028 RVA: 0x003948EB File Offset: 0x00392AEB
		public Version MinimumVersion
		{
			get
			{
				return this.m_MinimumVersion;
			}
		}

		// Token: 0x17002464 RID: 9316
		// (get) Token: 0x06007D1D RID: 32029 RVA: 0x003948F3 File Offset: 0x00392AF3
		public Type ProxyType
		{
			get
			{
				return this.m_ProxyType;
			}
		}

		// Token: 0x04004664 RID: 18020
		private Guid m_ClassId;

		// Token: 0x04004665 RID: 18021
		private Version m_MinimumVersion;

		// Token: 0x04004666 RID: 18022
		private Type m_ProxyType;
	}
}
