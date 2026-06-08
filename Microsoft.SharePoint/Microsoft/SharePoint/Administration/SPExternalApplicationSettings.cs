using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200089B RID: 2203
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPExternalApplicationSettings : SPAutoSerializingObject
	{
		// Token: 0x17001921 RID: 6433
		// (get) Token: 0x06005A12 RID: 23058 RVA: 0x002B36E0 File Offset: 0x002B18E0
		// (set) Token: 0x06005A13 RID: 23059 RVA: 0x002B36E8 File Offset: 0x002B18E8
		internal byte[] Salt
		{
			get
			{
				return this.m_Salt;
			}
			set
			{
				this.m_Salt = value;
			}
		}

		// Token: 0x17001922 RID: 6434
		// (get) Token: 0x06005A14 RID: 23060 RVA: 0x002B36F1 File Offset: 0x002B18F1
		// (set) Token: 0x06005A15 RID: 23061 RVA: 0x002B36F9 File Offset: 0x002B18F9
		public bool Enabled
		{
			get
			{
				return this.m_enabled;
			}
			set
			{
				this.m_enabled = value;
			}
		}

		// Token: 0x17001923 RID: 6435
		// (get) Token: 0x06005A16 RID: 23062 RVA: 0x002B3702 File Offset: 0x002B1902
		// (set) Token: 0x06005A17 RID: 23063 RVA: 0x002B370A File Offset: 0x002B190A
		public TimeSpan TokenTimeout
		{
			get
			{
				return this.m_TokenTimeout;
			}
			set
			{
				this.m_TokenTimeout = value;
			}
		}

		// Token: 0x17001924 RID: 6436
		// (get) Token: 0x06005A18 RID: 23064 RVA: 0x002B3713 File Offset: 0x002B1913
		// (set) Token: 0x06005A19 RID: 23065 RVA: 0x002B371B File Offset: 0x002B191B
		public SPExternalApplicationProvider Provider
		{
			get
			{
				return this.m_Provider;
			}
			set
			{
				this.m_Provider = value;
			}
		}

		// Token: 0x17001925 RID: 6437
		// (get) Token: 0x06005A1A RID: 23066 RVA: 0x002B3724 File Offset: 0x002B1924
		// (set) Token: 0x06005A1B RID: 23067 RVA: 0x002B372C File Offset: 0x002B192C
		public int ApplicationXMLMaximum
		{
			get
			{
				return this.m_applicationXMLMaximum;
			}
			set
			{
				if (value <= 0)
				{
					throw new SPException(SPResource.GetString("ApplicationXMLMaximumValueShouldBeGreaterThanZero", new object[0]));
				}
				this.m_applicationXMLMaximum = value;
			}
		}

		// Token: 0x0400368F RID: 13967
		internal const int SaltSize = 16;

		// Token: 0x04003690 RID: 13968
		[Persisted]
		private byte[] m_Salt;

		// Token: 0x04003691 RID: 13969
		[Persisted]
		private TimeSpan m_TokenTimeout = new TimeSpan(0, 30, 0);

		// Token: 0x04003692 RID: 13970
		[Persisted]
		private SPExternalApplicationProvider m_Provider;

		// Token: 0x04003693 RID: 13971
		[Persisted]
		private bool m_enabled;

		// Token: 0x04003694 RID: 13972
		[Persisted]
		private int m_applicationXMLMaximum = 10000;
	}
}
