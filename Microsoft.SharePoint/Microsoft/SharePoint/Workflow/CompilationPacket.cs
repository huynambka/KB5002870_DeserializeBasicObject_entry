using System;
using System.CodeDom.Compiler;
using System.Reflection;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024B7 RID: 9399
	internal class CompilationPacket : MarshalByRefObject
	{
		// Token: 0x17006DE4 RID: 28132
		// (get) Token: 0x06016F66 RID: 94054 RVA: 0x008C0B67 File Offset: 0x008BED67
		// (set) Token: 0x06016F67 RID: 94055 RVA: 0x008C0B6F File Offset: 0x008BED6F
		public Assembly CompiledAssembly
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

		// Token: 0x17006DE5 RID: 28133
		// (get) Token: 0x06016F68 RID: 94056 RVA: 0x008C0B78 File Offset: 0x008BED78
		// (set) Token: 0x06016F69 RID: 94057 RVA: 0x008C0B80 File Offset: 0x008BED80
		public CompilerErrorCollection Errors
		{
			get
			{
				return this._errors;
			}
			set
			{
				this._errors = value;
			}
		}

		// Token: 0x17006DE6 RID: 28134
		// (get) Token: 0x06016F6A RID: 94058 RVA: 0x008C0B89 File Offset: 0x008BED89
		// (set) Token: 0x06016F6B RID: 94059 RVA: 0x008C0B91 File Offset: 0x008BED91
		public string PathToAssembly
		{
			get
			{
				return this._assemblyPath;
			}
			set
			{
				this._assemblyPath = value;
			}
		}

		// Token: 0x06016F6C RID: 94060 RVA: 0x008C0B9A File Offset: 0x008BED9A
		public override object InitializeLifetimeService()
		{
			return null;
		}

		// Token: 0x0400EEF2 RID: 61170
		private Assembly _assembly;

		// Token: 0x0400EEF3 RID: 61171
		private CompilerErrorCollection _errors;

		// Token: 0x0400EEF4 RID: 61172
		private string _assemblyPath;
	}
}
