using System;
using System.Reflection;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200086F RID: 2159
	internal sealed class SPAlternateStreamProvider : SPAutoSerializingObject
	{
		// Token: 0x170018C1 RID: 6337
		// (get) Token: 0x060058AB RID: 22699 RVA: 0x002ABF2C File Offset: 0x002AA12C
		public bool CanFallBack
		{
			get
			{
				return this.m_canFallBack;
			}
		}

		// Token: 0x170018C2 RID: 6338
		// (get) Token: 0x060058AC RID: 22700 RVA: 0x002ABF34 File Offset: 0x002AA134
		public byte Version
		{
			get
			{
				return this.m_version;
			}
		}

		// Token: 0x170018C3 RID: 6339
		// (get) Token: 0x060058AD RID: 22701 RVA: 0x002ABF3C File Offset: 0x002AA13C
		public string AssemblyName
		{
			get
			{
				return this.m_assemblyName;
			}
		}

		// Token: 0x170018C4 RID: 6340
		// (get) Token: 0x060058AE RID: 22702 RVA: 0x002ABF44 File Offset: 0x002AA144
		public string TypeName
		{
			get
			{
				return this.m_typeName;
			}
		}

		// Token: 0x170018C5 RID: 6341
		// (get) Token: 0x060058AF RID: 22703 RVA: 0x002ABF4C File Offset: 0x002AA14C
		public bool SupportsMultipleStreams
		{
			get
			{
				return this.m_SupportsMultipleStreams;
			}
		}

		// Token: 0x060058B0 RID: 22704 RVA: 0x002ABF54 File Offset: 0x002AA154
		public SPAlternateStreamProvider()
		{
		}

		// Token: 0x060058B1 RID: 22705 RVA: 0x002ABF5C File Offset: 0x002AA15C
		public SPAlternateStreamProvider(string assembly, string type, byte version, bool canFallBack)
			: this(assembly, type, version, canFallBack, false)
		{
		}

		// Token: 0x060058B2 RID: 22706 RVA: 0x002ABF6A File Offset: 0x002AA16A
		public SPAlternateStreamProvider(string assembly, string type, byte version, bool canFallBack, bool supportsMultipleStreams)
		{
			this.m_canFallBack = canFallBack;
			this.m_assemblyName = assembly;
			this.m_typeName = type;
			this.m_version = version;
			this.m_SupportsMultipleStreams = supportsMultipleStreams;
		}

		// Token: 0x060058B3 RID: 22707 RVA: 0x002ABFB8 File Offset: 0x002AA1B8
		internal ISPFileAlternateStreamProvider CreateInstance()
		{
			ISPFileAlternateStreamProvider ispfileAlternateStreamProvider = null;
			try
			{
				Assembly assm = null;
				SecurityContext.RunAsProcess(delegate
				{
					assm = Assembly.Load(this.m_assemblyName);
				});
				Type type = assm.GetType(this.m_typeName, true, true);
				ispfileAlternateStreamProvider = Activator.CreateInstance(type) as ISPFileAlternateStreamProvider;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4806413U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "Could not instantiate alternate stream provider[{0}.{1}] {2}", new object[] { this.m_assemblyName, this.m_typeName, ex });
			}
			return ispfileAlternateStreamProvider;
		}

		// Token: 0x040035F9 RID: 13817
		[Persisted]
		private string m_assemblyName;

		// Token: 0x040035FA RID: 13818
		[Persisted]
		private string m_typeName;

		// Token: 0x040035FB RID: 13819
		[Persisted]
		private byte m_version;

		// Token: 0x040035FC RID: 13820
		[Persisted]
		private bool m_canFallBack;

		// Token: 0x040035FD RID: 13821
		[Persisted]
		private bool m_SupportsMultipleStreams;
	}
}
