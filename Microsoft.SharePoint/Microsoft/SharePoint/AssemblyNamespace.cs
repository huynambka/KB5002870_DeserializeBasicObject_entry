using System;
using System.Reflection;

namespace Microsoft.SharePoint
{
	// Token: 0x020015A0 RID: 5536
	internal class AssemblyNamespace : RegisterDirectiveSuffix
	{
		// Token: 0x0600E1E5 RID: 57829 RVA: 0x0058F1DC File Offset: 0x0058D3DC
		public AssemblyNamespace(string assemblyName, string nameSpace, bool loadAssembly)
		{
			if (!loadAssembly)
			{
				this.AssemblyName = assemblyName;
			}
			else
			{
				this.Assembly = SPAssemblyLoader.Load(assemblyName);
				if (this.Assembly.GlobalAssemblyCache)
				{
					this.AssemblyName = this.Assembly.FullName;
				}
				else
				{
					this.AssemblyName = this.Assembly.GetName().Name;
				}
			}
			this.Namespace = nameSpace;
		}

		// Token: 0x0600E1E6 RID: 57830 RVA: 0x0058F244 File Offset: 0x0058D444
		public AssemblyNamespace(Assembly assembly, string nameSpace)
		{
			this.Assembly = assembly;
			if (this.Assembly.GlobalAssemblyCache)
			{
				this.AssemblyName = this.Assembly.FullName;
			}
			else
			{
				this.AssemblyName = this.Assembly.GetName().Name;
			}
			this.Namespace = nameSpace;
		}

		// Token: 0x0600E1E7 RID: 57831 RVA: 0x0058F29B File Offset: 0x0058D49B
		public string GetTypeName(string type)
		{
			return this.Namespace + "." + type;
		}

		// Token: 0x04008DFF RID: 36351
		public readonly Assembly Assembly;

		// Token: 0x04008E00 RID: 36352
		public readonly string AssemblyName;

		// Token: 0x04008E01 RID: 36353
		public readonly string Namespace;
	}
}
