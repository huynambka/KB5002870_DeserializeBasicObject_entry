using System;
using System.IO;
using System.Reflection;

namespace Microsoft.SharePoint.RBSWrapper
{
	// Token: 0x0200354E RID: 13646
	internal class SqlRemoteBlobsAssembly
	{
		// Token: 0x0601FC27 RID: 130087 RVA: 0x00B00488 File Offset: 0x00AFE688
		internal static void LoadAssembly()
		{
			if (!SqlRemoteBlobsAssembly.m_fAttemptedLoad)
			{
				lock (SqlRemoteBlobsAssembly.m_lock)
				{
					if (!SqlRemoteBlobsAssembly.m_fAttemptedLoad)
					{
						AssemblyName assemblyName = new AssemblyName("Microsoft.Data.SqlRemoteBlobs, Version=10.50.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91");
						try
						{
							Assembly assembly = Assembly.Load(assemblyName);
							SqlRemoteBlobsAssembly.LoadTypes(assembly);
							SqlRemoteBlobsAssembly.m_fLoadSucceeded = SqlRemoteBlobsAssembly.LoadMethods();
						}
						catch (FileNotFoundException)
						{
						}
						finally
						{
							SqlRemoteBlobsAssembly.m_fAttemptedLoad = true;
						}
					}
				}
			}
		}

		// Token: 0x0601FC28 RID: 130088 RVA: 0x00B0051C File Offset: 0x00AFE71C
		internal static void LoadTypes(Assembly assembly)
		{
			SqlRemoteBlobsAssembly.m_typeConfigItemList = assembly.GetType("Microsoft.Data.SqlRemoteBlobs.ConfigItemList", true, false);
			SqlRemoteBlobsAssembly.m_typeSqlRemoteBlobContext = assembly.GetType("Microsoft.Data.SqlRemoteBlobs.SqlRemoteBlobContext", true, false);
			SqlRemoteBlobsAssembly.m_typeSqlRemoteBlob = assembly.GetType("Microsoft.Data.SqlRemoteBlobs.SqlRemoteBlob", true, false);
			SqlRemoteBlobsAssembly.m_typeSqlRemoteBlobCollectionManager = assembly.GetType("Microsoft.Data.SqlRemoteBlobs.SqlRemoteBlobCollectionManager", true, false);
		}

		// Token: 0x0601FC29 RID: 130089 RVA: 0x00B00571 File Offset: 0x00AFE771
		internal static bool LoadMethods()
		{
			return ConfigItemList.LoadMethods() && SqlRemoteBlobContext.LoadMethods() && SqlRemoteBlob.LoadMethods() && SqlRemoteBlobCollectionManager.LoadMethods();
		}

		// Token: 0x1700A32E RID: 41774
		// (get) Token: 0x0601FC2A RID: 130090 RVA: 0x00B0058F File Offset: 0x00AFE78F
		internal static bool Installed
		{
			get
			{
				SqlRemoteBlobsAssembly.LoadAssembly();
				return SqlRemoteBlobsAssembly.m_fLoadSucceeded;
			}
		}

		// Token: 0x1700A32F RID: 41775
		// (get) Token: 0x0601FC2B RID: 130091 RVA: 0x00B0059B File Offset: 0x00AFE79B
		internal static Type ConfigItemListType
		{
			get
			{
				return SqlRemoteBlobsAssembly.m_typeConfigItemList;
			}
		}

		// Token: 0x1700A330 RID: 41776
		// (get) Token: 0x0601FC2C RID: 130092 RVA: 0x00B005A2 File Offset: 0x00AFE7A2
		internal static Type SqlRemoteBlobContextType
		{
			get
			{
				return SqlRemoteBlobsAssembly.m_typeSqlRemoteBlobContext;
			}
		}

		// Token: 0x1700A331 RID: 41777
		// (get) Token: 0x0601FC2D RID: 130093 RVA: 0x00B005A9 File Offset: 0x00AFE7A9
		internal static Type SqlRemoteBlobType
		{
			get
			{
				return SqlRemoteBlobsAssembly.m_typeSqlRemoteBlob;
			}
		}

		// Token: 0x1700A332 RID: 41778
		// (get) Token: 0x0601FC2E RID: 130094 RVA: 0x00B005B0 File Offset: 0x00AFE7B0
		internal static Type SqlRemoteBlobCollectionManagerType
		{
			get
			{
				return SqlRemoteBlobsAssembly.m_typeSqlRemoteBlobCollectionManager;
			}
		}

		// Token: 0x04019F2D RID: 106285
		private static bool m_fAttemptedLoad = false;

		// Token: 0x04019F2E RID: 106286
		private static bool m_fLoadSucceeded = false;

		// Token: 0x04019F2F RID: 106287
		private static object m_lock = new object();

		// Token: 0x04019F30 RID: 106288
		private static Type m_typeConfigItemList = null;

		// Token: 0x04019F31 RID: 106289
		private static Type m_typeSqlRemoteBlobContext = null;

		// Token: 0x04019F32 RID: 106290
		private static Type m_typeSqlRemoteBlob = null;

		// Token: 0x04019F33 RID: 106291
		private static Type m_typeSqlRemoteBlobCollectionManager = null;
	}
}
