using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000787 RID: 1927
	[Guid("CBABD173-17C9-4a8f-9EC0-7A2A313ED8ED")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPFormDigestSettings : SPAutoSerializingObject
	{
		// Token: 0x170014A4 RID: 5284
		// (get) Token: 0x06004B1B RID: 19227 RVA: 0x0024ADC8 File Offset: 0x00248FC8
		// (set) Token: 0x06004B1C RID: 19228 RVA: 0x0024ADD0 File Offset: 0x00248FD0
		public bool Enabled
		{
			get
			{
				return this.m_Enabled;
			}
			set
			{
				if (null == this.m_ContainingObject || !this.m_ContainingObject.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				if (value)
				{
					this.m_ContainingObject.m_SkipCanaryValidation = true;
				}
				this.m_Enabled = value;
			}
		}

		// Token: 0x170014A5 RID: 5285
		// (get) Token: 0x06004B1D RID: 19229 RVA: 0x0024AE29 File Offset: 0x00249029
		// (set) Token: 0x06004B1E RID: 19230 RVA: 0x0024AE31 File Offset: 0x00249031
		public bool Expires
		{
			get
			{
				return this.m_Expires;
			}
			set
			{
				if (!this.m_ContainingObject.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_Expires = value;
			}
		}

		// Token: 0x170014A6 RID: 5286
		// (get) Token: 0x06004B1F RID: 19231 RVA: 0x0024AE62 File Offset: 0x00249062
		// (set) Token: 0x06004B20 RID: 19232 RVA: 0x0024AE71 File Offset: 0x00249071
		public TimeSpan Timeout
		{
			get
			{
				return new TimeSpan(0, this.m_Timeout, 0);
			}
			set
			{
				if (!this.m_ContainingObject.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_Timeout = Convert.ToInt32(value.TotalMinutes);
			}
		}

		// Token: 0x06004B21 RID: 19233 RVA: 0x0024AEAD File Offset: 0x002490AD
		public SPFormDigestSettings()
		{
			this.m_Enabled = true;
			this.m_Expires = true;
			this.m_Timeout = 30;
		}

		// Token: 0x04002E7B RID: 11899
		[Persisted]
		private bool m_Enabled;

		// Token: 0x04002E7C RID: 11900
		[Persisted]
		private bool m_Expires;

		// Token: 0x04002E7D RID: 11901
		[Persisted]
		private int m_Timeout;
	}
}
