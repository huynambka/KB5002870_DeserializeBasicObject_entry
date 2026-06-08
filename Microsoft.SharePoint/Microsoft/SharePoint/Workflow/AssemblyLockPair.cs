using System;
using System.Reflection;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024B8 RID: 9400
	internal class AssemblyLockPair
	{
		// Token: 0x06016F6D RID: 94061 RVA: 0x008C0B9D File Offset: 0x008BED9D
		public AssemblyLockPair()
		{
			this._lockObj = new object();
		}

		// Token: 0x17006DE7 RID: 28135
		// (get) Token: 0x06016F6E RID: 94062 RVA: 0x008C0BB0 File Offset: 0x008BEDB0
		// (set) Token: 0x06016F6F RID: 94063 RVA: 0x008C0BB8 File Offset: 0x008BEDB8
		public Assembly CompiledAssembly
		{
			get
			{
				return this._internalAssembly;
			}
			set
			{
				this._internalAssembly = value;
			}
		}

		// Token: 0x17006DE8 RID: 28136
		// (get) Token: 0x06016F70 RID: 94064 RVA: 0x008C0BC1 File Offset: 0x008BEDC1
		// (set) Token: 0x06016F71 RID: 94065 RVA: 0x008C0BC9 File Offset: 0x008BEDC9
		public Assembly CompiledFallbackAssembly
		{
			get
			{
				return this._internalFallbackAssembly;
			}
			set
			{
				this._internalFallbackAssembly = value;
			}
		}

		// Token: 0x17006DE9 RID: 28137
		// (get) Token: 0x06016F72 RID: 94066 RVA: 0x008C0BD2 File Offset: 0x008BEDD2
		// (set) Token: 0x06016F73 RID: 94067 RVA: 0x008C0BDA File Offset: 0x008BEDDA
		public int OwnerID { get; set; }

		// Token: 0x17006DEA RID: 28138
		// (get) Token: 0x06016F74 RID: 94068 RVA: 0x008C0BE3 File Offset: 0x008BEDE3
		public object LockObject
		{
			get
			{
				return this._lockObj;
			}
		}

		// Token: 0x0400EEF5 RID: 61173
		private Assembly _internalAssembly;

		// Token: 0x0400EEF6 RID: 61174
		private Assembly _internalFallbackAssembly;

		// Token: 0x0400EEF7 RID: 61175
		private object _lockObj;
	}
}
