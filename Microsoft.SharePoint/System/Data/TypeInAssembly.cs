using System;
using System.Reflection;

namespace System.Data
{
	// Token: 0x02000022 RID: 34
	public struct TypeInAssembly
	{
		// Token: 0x0600008F RID: 143 RVA: 0x00003FD0 File Offset: 0x000021D0
		public TypeInAssembly(string typeName, AssemblyName assemblyName)
		{
			this._typeName = typeName;
			this._assemblyName = assemblyName;
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00003FE0 File Offset: 0x000021E0
		// (set) Token: 0x06000091 RID: 145 RVA: 0x00003FE8 File Offset: 0x000021E8
		public string TypeNameText
		{
			get
			{
				return this._typeName;
			}
			set
			{
				this._typeName = value;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000092 RID: 146 RVA: 0x00003FF1 File Offset: 0x000021F1
		// (set) Token: 0x06000093 RID: 147 RVA: 0x00003FF9 File Offset: 0x000021F9
		public AssemblyName AssemblyNameText
		{
			get
			{
				return this._assemblyName;
			}
			set
			{
				this._assemblyName = value;
			}
		}

		// Token: 0x0400003D RID: 61
		private string _typeName;

		// Token: 0x0400003E RID: 62
		private AssemblyName _assemblyName;
	}
}
