using System;

namespace Microsoft.SharePoint.Applications.GroupBoard
{
	// Token: 0x020034E4 RID: 13540
	internal sealed class GbwListProperty : IGbwListProperty
	{
		// Token: 0x1700A267 RID: 41575
		// (get) Token: 0x0601F92A RID: 129322 RVA: 0x00AF62DB File Offset: 0x00AF44DB
		private SPWeb Web
		{
			get
			{
				return this.m_web;
			}
		}

		// Token: 0x0601F92B RID: 129323 RVA: 0x00AF62E4 File Offset: 0x00AF44E4
		public GbwListProperty(SPList list)
		{
			this.m_guid = list.ID.ToString("B");
			this.m_web = list.Lists.Web;
		}

		// Token: 0x1700A268 RID: 41576
		public string this[string key]
		{
			get
			{
				return this.Web.Properties["GbwTCSetting$" + this.m_guid + "$" + key];
			}
			set
			{
				this.Web.Properties["GbwTCSetting$" + this.m_guid + "$" + key] = value;
			}
		}

		// Token: 0x0601F92E RID: 129326 RVA: 0x00AF6372 File Offset: 0x00AF4572
		public void Update()
		{
			this.Web.Properties.Update();
		}

		// Token: 0x04019E01 RID: 105985
		private const string c_separator = "$";

		// Token: 0x04019E02 RID: 105986
		private const string c_prefix = "GbwTCSetting$";

		// Token: 0x04019E03 RID: 105987
		private SPWeb m_web;

		// Token: 0x04019E04 RID: 105988
		private string m_guid;
	}
}
