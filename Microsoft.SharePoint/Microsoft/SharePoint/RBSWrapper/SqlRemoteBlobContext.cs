using System;
using System.Data.SqlClient;
using System.Reflection;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.RBSWrapper
{
	// Token: 0x0200354C RID: 13644
	internal sealed class SqlRemoteBlobContext : WrappedObject, IDisposable
	{
		// Token: 0x1700A32C RID: 41772
		// (get) Token: 0x0601FC1A RID: 130074 RVA: 0x00AFFFF5 File Offset: 0x00AFE1F5
		// (set) Token: 0x0601FC1B RID: 130075 RVA: 0x00B00006 File Offset: 0x00AFE206
		private static int NumActiveContexts
		{
			get
			{
				return SPProcessContext.Current.Get<SqlRemoteBlobContext.SPRemoteBlobContextActiveCounter>().Count;
			}
			set
			{
				SPProcessContext.Current.Get<SqlRemoteBlobContext.SPRemoteBlobContextActiveCounter>().Count = value;
			}
		}

		// Token: 0x0601FC1C RID: 130076 RVA: 0x00B00018 File Offset: 0x00AFE218
		internal static bool CanCreate()
		{
			SPDatabaseService local = SPDatabaseService.Local;
			return local == null || SqlRemoteBlobContext.NumActiveContexts >= local.MaximumPoolSize - 10;
		}

		// Token: 0x0601FC1D RID: 130077 RVA: 0x00B0004C File Offset: 0x00AFE24C
		internal static bool LoadMethods()
		{
			Type sqlRemoteBlobContextType = SqlRemoteBlobsAssembly.SqlRemoteBlobContextType;
			ConstructorInfo[] constructors = sqlRemoteBlobContextType.GetConstructors(BindingFlags.Instance | BindingFlags.Public);
			foreach (ConstructorInfo constructorInfo in constructors)
			{
				if (WrappedObject.MatchNameAndParameters(constructorInfo, ConstructorInfo.ConstructorName, new Type[] { typeof(SqlConnection) }))
				{
					SqlRemoteBlobContext.s_ci = constructorInfo;
				}
			}
			MethodInfo[] methods = sqlRemoteBlobContextType.GetMethods(BindingFlags.Instance | BindingFlags.Public);
			foreach (MethodInfo methodInfo in methods)
			{
				if (WrappedObject.MatchNameAndParameters(methodInfo, "OpenBlob", new Type[] { typeof(byte[]) }) && methodInfo.ReturnType == SqlRemoteBlobsAssembly.SqlRemoteBlobType)
				{
					SqlRemoteBlobContext.s_miOpenBlob = methodInfo;
				}
				else if (WrappedObject.MatchNameAndParameters(methodInfo, "CreateNewBlob", new Type[]
				{
					typeof(int),
					SqlRemoteBlobsAssembly.ConfigItemListType
				}) && methodInfo.ReturnType == SqlRemoteBlobsAssembly.SqlRemoteBlobType)
				{
					SqlRemoteBlobContext.s_miCreateNewBlob = methodInfo;
				}
				else if (WrappedObject.MatchNameAndParameters(methodInfo, "OpenCollection", new Type[] { typeof(int) }) && methodInfo.ReturnType == SqlRemoteBlobsAssembly.SqlRemoteBlobCollectionManagerType)
				{
					SqlRemoteBlobContext.s_miOpenCollection = methodInfo;
				}
				else if (WrappedObject.MatchNameAndParameters(methodInfo, "CreateNewCollection", new Type[] { SqlRemoteBlobsAssembly.ConfigItemListType }) && methodInfo.ReturnType == SqlRemoteBlobsAssembly.SqlRemoteBlobCollectionManagerType)
				{
					SqlRemoteBlobContext.s_miCreateNewCollection = methodInfo;
				}
				else if (WrappedObject.MatchNameAndParameters(methodInfo, "get_Connection", new Type[0]) && methodInfo.ReturnType == typeof(SqlConnection))
				{
					SqlRemoteBlobContext.s_miGetConnection = methodInfo;
				}
				else if (WrappedObject.MatchNameAndParameters(methodInfo, "CreateNewBlob", new Type[0]) && methodInfo.ReturnType == SqlRemoteBlobsAssembly.SqlRemoteBlobType)
				{
					SqlRemoteBlobContext.s_miCreateNewBlobNoArg = methodInfo;
				}
				else if (WrappedObject.MatchNameAndParameters(methodInfo, "Dispose", new Type[0]) && methodInfo.ReturnType == typeof(void))
				{
					SqlRemoteBlobContext.s_miDispose = methodInfo;
				}
			}
			return SqlRemoteBlobContext.s_ci != null && SqlRemoteBlobContext.s_miOpenBlob != null && SqlRemoteBlobContext.s_miCreateNewBlob != null && SqlRemoteBlobContext.s_miOpenCollection != null && SqlRemoteBlobContext.s_miCreateNewCollection != null && SqlRemoteBlobContext.s_miGetConnection != null && SqlRemoteBlobContext.s_miCreateNewBlobNoArg != null && SqlRemoteBlobContext.s_miDispose != null;
		}

		// Token: 0x0601FC1E RID: 130078 RVA: 0x00B002F4 File Offset: 0x00AFE4F4
		internal SqlRemoteBlobContext(SqlConnection connection)
			: base(SqlRemoteBlobContext.s_ci.Invoke(new object[] { connection }))
		{
			SqlRemoteBlobContext.NumActiveContexts++;
		}

		// Token: 0x0601FC1F RID: 130079 RVA: 0x00B0032C File Offset: 0x00AFE52C
		internal SqlRemoteBlob OpenBlob(byte[] blobIdOrReference)
		{
			object[] array = new object[] { blobIdOrReference };
			object obj = SqlRemoteBlobContext.s_miOpenBlob.Invoke(base.InnerObject, array);
			return SqlRemoteBlob.CreateFromInnerObject(obj);
		}

		// Token: 0x0601FC20 RID: 130080 RVA: 0x00B00360 File Offset: 0x00AFE560
		internal SqlRemoteBlob CreateNewBlob(int collectionId, ConfigItemList config)
		{
			object[] array = new object[] { collectionId, config.InnerObject };
			object obj = SqlRemoteBlobContext.s_miCreateNewBlob.Invoke(base.InnerObject, array);
			return SqlRemoteBlob.CreateFromInnerObject(obj);
		}

		// Token: 0x0601FC21 RID: 130081 RVA: 0x00B003A0 File Offset: 0x00AFE5A0
		internal SqlRemoteBlobCollectionManager OpenCollection(int collectionId)
		{
			object[] array = new object[] { collectionId };
			object obj = SqlRemoteBlobContext.s_miOpenCollection.Invoke(base.InnerObject, array);
			return SqlRemoteBlobCollectionManager.CreateFromInnerObject(obj);
		}

		// Token: 0x0601FC22 RID: 130082 RVA: 0x00B003D8 File Offset: 0x00AFE5D8
		internal SqlRemoteBlobCollectionManager CreateNewCollection(ConfigItemList config)
		{
			object[] array = new object[] { config.InnerObject };
			object obj = SqlRemoteBlobContext.s_miCreateNewCollection.Invoke(base.InnerObject, array);
			return SqlRemoteBlobCollectionManager.CreateFromInnerObject(obj);
		}

		// Token: 0x1700A32D RID: 41773
		// (get) Token: 0x0601FC23 RID: 130083 RVA: 0x00B00410 File Offset: 0x00AFE610
		internal SqlConnection Connection
		{
			get
			{
				object obj = SqlRemoteBlobContext.s_miGetConnection.Invoke(base.InnerObject, null);
				return (SqlConnection)obj;
			}
		}

		// Token: 0x0601FC24 RID: 130084 RVA: 0x00B00438 File Offset: 0x00AFE638
		internal SqlRemoteBlob CreateNewBlob()
		{
			object obj = SqlRemoteBlobContext.s_miCreateNewBlobNoArg.Invoke(base.InnerObject, null);
			return SqlRemoteBlob.CreateFromInnerObject(obj);
		}

		// Token: 0x0601FC25 RID: 130085 RVA: 0x00B0045D File Offset: 0x00AFE65D
		public void Dispose()
		{
			SqlRemoteBlobContext.s_miDispose.Invoke(base.InnerObject, null);
			SqlRemoteBlobContext.NumActiveContexts--;
		}

		// Token: 0x04019F24 RID: 106276
		private static ConstructorInfo s_ci;

		// Token: 0x04019F25 RID: 106277
		private static MethodInfo s_miOpenBlob;

		// Token: 0x04019F26 RID: 106278
		private static MethodInfo s_miCreateNewBlob;

		// Token: 0x04019F27 RID: 106279
		private static MethodInfo s_miOpenCollection;

		// Token: 0x04019F28 RID: 106280
		private static MethodInfo s_miCreateNewCollection;

		// Token: 0x04019F29 RID: 106281
		private static MethodInfo s_miGetConnection;

		// Token: 0x04019F2A RID: 106282
		private static MethodInfo s_miCreateNewBlobNoArg;

		// Token: 0x04019F2B RID: 106283
		private static MethodInfo s_miDispose;

		// Token: 0x0200354D RID: 13645
		private class SPRemoteBlobContextActiveCounter
		{
			// Token: 0x04019F2C RID: 106284
			public int Count;
		}
	}
}
