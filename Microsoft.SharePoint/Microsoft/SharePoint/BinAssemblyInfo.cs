using System;
using System.Reflection;

namespace Microsoft.SharePoint
{
	// Token: 0x0200125A RID: 4698
	[Serializable]
	internal class BinAssemblyInfo
	{
		// Token: 0x0600BA4F RID: 47695 RVA: 0x004BAA4C File Offset: 0x004B8C4C
		internal BinAssemblyInfo(string assemblyString, string assemblyFullName, string codeBase)
		{
			this._assemblyString = assemblyString;
			this._assemblyFullName = assemblyFullName;
			this._codeBase = codeBase;
		}

		// Token: 0x170037AA RID: 14250
		// (get) Token: 0x0600BA50 RID: 47696 RVA: 0x004BAA69 File Offset: 0x004B8C69
		internal string AssemblyString
		{
			get
			{
				return this._assemblyString;
			}
		}

		// Token: 0x170037AB RID: 14251
		// (get) Token: 0x0600BA51 RID: 47697 RVA: 0x004BAA71 File Offset: 0x004B8C71
		internal string AssemblyFullName
		{
			get
			{
				return this._assemblyFullName;
			}
		}

		// Token: 0x170037AC RID: 14252
		// (get) Token: 0x0600BA52 RID: 47698 RVA: 0x004BAA79 File Offset: 0x004B8C79
		internal string CodeBase
		{
			get
			{
				return this._codeBase;
			}
		}

		// Token: 0x170037AD RID: 14253
		// (get) Token: 0x0600BA53 RID: 47699 RVA: 0x004BAA81 File Offset: 0x004B8C81
		// (set) Token: 0x0600BA54 RID: 47700 RVA: 0x004BAA89 File Offset: 0x004B8C89
		internal Assembly Assembly
		{
			get
			{
				return this._assembly;
			}
			set
			{
				this._assembly = value;
			}
		}

		// Token: 0x170037AE RID: 14254
		// (get) Token: 0x0600BA55 RID: 47701 RVA: 0x004BAA92 File Offset: 0x004B8C92
		// (set) Token: 0x0600BA56 RID: 47702 RVA: 0x004BAA9A File Offset: 0x004B8C9A
		internal bool HaveAttemptedLoadingAssembly
		{
			get
			{
				return this._haveAttemptedLoadingAssembly;
			}
			set
			{
				this._haveAttemptedLoadingAssembly = value;
			}
		}

		// Token: 0x04006DD6 RID: 28118
		private string _assemblyString;

		// Token: 0x04006DD7 RID: 28119
		private string _assemblyFullName;

		// Token: 0x04006DD8 RID: 28120
		private string _codeBase;

		// Token: 0x04006DD9 RID: 28121
		[NonSerialized]
		private Assembly _assembly;

		// Token: 0x04006DDA RID: 28122
		[NonSerialized]
		private bool _haveAttemptedLoadingAssembly;
	}
}
