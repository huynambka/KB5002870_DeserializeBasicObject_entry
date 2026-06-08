using System;
using Microsoft.IdentityModel.Protocols.WSTrust;

namespace Microsoft.SharePoint
{
	// Token: 0x02001B64 RID: 7012
	internal sealed class SPRequestSecurityToken : RequestSecurityToken
	{
		// Token: 0x060116F7 RID: 71415 RVA: 0x006C8516 File Offset: 0x006C6716
		public SPRequestSecurityToken()
		{
		}

		// Token: 0x060116F8 RID: 71416 RVA: 0x006C851E File Offset: 0x006C671E
		public SPRequestSecurityToken(string requestType)
			: base(requestType)
		{
		}

		// Token: 0x17005535 RID: 21813
		// (get) Token: 0x060116F9 RID: 71417 RVA: 0x006C8527 File Offset: 0x006C6727
		public new SPRequestSecurityTokenProperties Properties
		{
			get
			{
				if (this.m_Properties == null)
				{
					this.m_Properties = new SPRequestSecurityTokenProperties(base.Properties);
				}
				return this.m_Properties;
			}
		}

		// Token: 0x0400B79D RID: 47005
		private SPRequestSecurityTokenProperties m_Properties;
	}
}
