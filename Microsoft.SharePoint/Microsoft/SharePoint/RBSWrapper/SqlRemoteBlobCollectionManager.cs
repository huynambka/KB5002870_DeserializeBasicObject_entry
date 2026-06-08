using System;
using System.Reflection;

namespace Microsoft.SharePoint.RBSWrapper
{
	// Token: 0x0200354B RID: 13643
	internal sealed class SqlRemoteBlobCollectionManager : WrappedObject
	{
		// Token: 0x0601FC15 RID: 130069 RVA: 0x00AFFED8 File Offset: 0x00AFE0D8
		internal static bool LoadMethods()
		{
			Type sqlRemoteBlobCollectionManagerType = SqlRemoteBlobsAssembly.SqlRemoteBlobCollectionManagerType;
			MethodInfo[] methods = sqlRemoteBlobCollectionManagerType.GetMethods(BindingFlags.Instance | BindingFlags.Public);
			foreach (MethodInfo methodInfo in methods)
			{
				if (WrappedObject.MatchNameAndParameters(methodInfo, "Delete", new Type[] { typeof(bool) }) && methodInfo.ReturnType == typeof(void))
				{
					SqlRemoteBlobCollectionManager.m_miDelete = methodInfo;
				}
				else if (WrappedObject.MatchNameAndParameters(methodInfo, "get_CollectionId", new Type[0]) && methodInfo.ReturnType == typeof(int))
				{
					SqlRemoteBlobCollectionManager.m_miGetCollectionId = methodInfo;
				}
			}
			return (SqlRemoteBlobCollectionManager.m_miDelete != null) & (SqlRemoteBlobCollectionManager.m_miGetCollectionId != null);
		}

		// Token: 0x0601FC16 RID: 130070 RVA: 0x00AFFF9B File Offset: 0x00AFE19B
		private SqlRemoteBlobCollectionManager(object o)
			: base(o)
		{
		}

		// Token: 0x0601FC17 RID: 130071 RVA: 0x00AFFFA4 File Offset: 0x00AFE1A4
		internal static SqlRemoteBlobCollectionManager CreateFromInnerObject(object o)
		{
			return new SqlRemoteBlobCollectionManager(o);
		}

		// Token: 0x0601FC18 RID: 130072 RVA: 0x00AFFFAC File Offset: 0x00AFE1AC
		internal void Delete(bool deferred)
		{
			object[] array = new object[] { deferred };
			SqlRemoteBlobCollectionManager.m_miDelete.Invoke(base.InnerObject, array);
		}

		// Token: 0x1700A32B RID: 41771
		// (get) Token: 0x0601FC19 RID: 130073 RVA: 0x00AFFFDD File Offset: 0x00AFE1DD
		internal int CollectionId
		{
			get
			{
				return (int)SqlRemoteBlobCollectionManager.m_miGetCollectionId.Invoke(base.InnerObject, null);
			}
		}

		// Token: 0x04019F22 RID: 106274
		private static MethodInfo m_miDelete;

		// Token: 0x04019F23 RID: 106275
		private static MethodInfo m_miGetCollectionId;
	}
}
