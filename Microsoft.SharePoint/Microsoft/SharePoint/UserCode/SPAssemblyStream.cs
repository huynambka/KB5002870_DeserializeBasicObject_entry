using System;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F88 RID: 8072
	internal class SPAssemblyStream
	{
		// Token: 0x17006015 RID: 24597
		// (get) Token: 0x06013E82 RID: 81538 RVA: 0x007B53A4 File Offset: 0x007B35A4
		// (set) Token: 0x06013E83 RID: 81539 RVA: 0x007B53AC File Offset: 0x007B35AC
		public uint Offset
		{
			get
			{
				return this.offset;
			}
			set
			{
				this.offset = value;
			}
		}

		// Token: 0x17006016 RID: 24598
		// (get) Token: 0x06013E84 RID: 81540 RVA: 0x007B53B5 File Offset: 0x007B35B5
		// (set) Token: 0x06013E85 RID: 81541 RVA: 0x007B53BD File Offset: 0x007B35BD
		public uint Size
		{
			get
			{
				return this.size;
			}
			set
			{
				this.size = value;
			}
		}

		// Token: 0x17006017 RID: 24599
		// (get) Token: 0x06013E86 RID: 81542 RVA: 0x007B53C6 File Offset: 0x007B35C6
		// (set) Token: 0x06013E87 RID: 81543 RVA: 0x007B53CE File Offset: 0x007B35CE
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x0400D0FE RID: 53502
		private uint offset;

		// Token: 0x0400D0FF RID: 53503
		private uint size;

		// Token: 0x0400D100 RID: 53504
		private string name;
	}
}
