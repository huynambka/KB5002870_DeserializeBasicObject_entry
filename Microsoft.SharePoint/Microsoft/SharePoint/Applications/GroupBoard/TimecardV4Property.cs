using System;

namespace Microsoft.SharePoint.Applications.GroupBoard
{
	// Token: 0x020034E3 RID: 13539
	internal sealed class TimecardV4Property : IGbwListProperty
	{
		// Token: 0x0601F926 RID: 129318 RVA: 0x00AF6270 File Offset: 0x00AF4470
		public TimecardV4Property(SPList list)
		{
			this.m_list = list;
		}

		// Token: 0x1700A266 RID: 41574
		public string this[string key]
		{
			get
			{
				return (string)this.m_list.RootFolder.Properties["GbwTCSetting$" + key];
			}
			set
			{
				this.m_list.RootFolder.Properties["GbwTCSetting$" + key] = value;
			}
		}

		// Token: 0x0601F929 RID: 129321 RVA: 0x00AF62C9 File Offset: 0x00AF44C9
		public void Update()
		{
			this.m_list.RootFolder.Update();
		}

		// Token: 0x04019DFF RID: 105983
		private const string c_prefix = "GbwTCSetting$";

		// Token: 0x04019E00 RID: 105984
		private SPList m_list;
	}
}
