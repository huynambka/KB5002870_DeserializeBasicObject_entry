using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint
{
	// Token: 0x02001708 RID: 5896
	public sealed class SPWebUpdateParameters
	{
		// Token: 0x170049D9 RID: 18905
		// (get) Token: 0x0600F0CD RID: 61645 RVA: 0x005E3C20 File Offset: 0x005E1E20
		// (set) Token: 0x0600F0CE RID: 61646 RVA: 0x005E3C28 File Offset: 0x005E1E28
		public SPWebPropertyBagUpdateFlags PropertyBagUpdateFlags
		{
			get
			{
				return this.m_pbuFlags;
			}
			set
			{
				if (!SPFarm.Local.CurrentUserIsAdministrator())
				{
					throw new UnauthorizedAccessException();
				}
				this.m_pbuFlags = value;
			}
		}

		// Token: 0x04009683 RID: 38531
		private SPWebPropertyBagUpdateFlags m_pbuFlags;
	}
}
