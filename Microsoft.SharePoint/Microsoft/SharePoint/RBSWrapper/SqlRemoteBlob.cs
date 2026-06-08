using System;
using System.IO;
using System.Reflection;

namespace Microsoft.SharePoint.RBSWrapper
{
	// Token: 0x0200354A RID: 13642
	internal sealed class SqlRemoteBlob : WrappedObject, IDisposable
	{
		// Token: 0x0601FC0C RID: 130060 RVA: 0x00AFFC6C File Offset: 0x00AFDE6C
		internal static bool LoadMethods()
		{
			Type sqlRemoteBlobType = SqlRemoteBlobsAssembly.SqlRemoteBlobType;
			MethodInfo[] methods = sqlRemoteBlobType.GetMethods(BindingFlags.Instance | BindingFlags.Public);
			foreach (MethodInfo methodInfo in methods)
			{
				if (WrappedObject.MatchNameAndParameters(methodInfo, "WriteFromStream", new Type[] { typeof(Stream) }) && methodInfo.ReturnType == typeof(void))
				{
					SqlRemoteBlob.m_miWriteFromStream = methodInfo;
				}
				else if (WrappedObject.MatchNameAndParameters(methodInfo, "GetBlobId", new Type[0]) && methodInfo.ReturnType == typeof(byte[]))
				{
					SqlRemoteBlob.m_miGetBlobId = methodInfo;
				}
				else if (WrappedObject.MatchNameAndParameters(methodInfo, "Dispose", new Type[0]) && methodInfo.ReturnType == typeof(void))
				{
					SqlRemoteBlob.m_miDispose = methodInfo;
				}
				else if (WrappedObject.MatchNameAndParameters(methodInfo, "Write", new Type[]
				{
					typeof(byte[]),
					typeof(int),
					typeof(int)
				}) && methodInfo.ReturnType == typeof(void))
				{
					SqlRemoteBlob.stMethodInfoWrite = methodInfo;
				}
				else if (WrappedObject.MatchNameAndParameters(methodInfo, "Commit", new Type[0]) && methodInfo.ReturnType == typeof(void))
				{
					SqlRemoteBlob.stMethodInfoCommit = methodInfo;
				}
			}
			return (SqlRemoteBlob.m_miWriteFromStream != null) & (SqlRemoteBlob.m_miGetBlobId != null) & (SqlRemoteBlob.m_miDispose != null);
		}

		// Token: 0x0601FC0D RID: 130061 RVA: 0x00AFFE0B File Offset: 0x00AFE00B
		private SqlRemoteBlob(object o)
			: base(o)
		{
		}

		// Token: 0x0601FC0E RID: 130062 RVA: 0x00AFFE14 File Offset: 0x00AFE014
		internal static SqlRemoteBlob CreateFromInnerObject(object o)
		{
			return new SqlRemoteBlob(o);
		}

		// Token: 0x0601FC0F RID: 130063 RVA: 0x00AFFE1C File Offset: 0x00AFE01C
		internal void WriteFromStream(Stream stream)
		{
			object[] array = new object[] { stream };
			SqlRemoteBlob.m_miWriteFromStream.Invoke(base.InnerObject, array);
		}

		// Token: 0x0601FC10 RID: 130064 RVA: 0x00AFFE48 File Offset: 0x00AFE048
		internal byte[] GetBlobId()
		{
			return (byte[])SqlRemoteBlob.m_miGetBlobId.Invoke(base.InnerObject, null);
		}

		// Token: 0x0601FC11 RID: 130065 RVA: 0x00AFFE60 File Offset: 0x00AFE060
		internal Stream AsStream()
		{
			return (Stream)base.InnerObject;
		}

		// Token: 0x0601FC12 RID: 130066 RVA: 0x00AFFE6D File Offset: 0x00AFE06D
		void IDisposable.Dispose()
		{
			SqlRemoteBlob.m_miDispose.Invoke(base.InnerObject, null);
		}

		// Token: 0x0601FC13 RID: 130067 RVA: 0x00AFFE84 File Offset: 0x00AFE084
		internal void Write(byte[] buffer, int offset, int size)
		{
			object[] array = new object[] { buffer, offset, size };
			SqlRemoteBlob.stMethodInfoWrite.Invoke(base.InnerObject, array);
		}

		// Token: 0x0601FC14 RID: 130068 RVA: 0x00AFFEC2 File Offset: 0x00AFE0C2
		internal void Commit()
		{
			SqlRemoteBlob.stMethodInfoCommit.Invoke(base.InnerObject, null);
		}

		// Token: 0x04019F1D RID: 106269
		private static MethodInfo m_miWriteFromStream;

		// Token: 0x04019F1E RID: 106270
		private static MethodInfo m_miGetBlobId;

		// Token: 0x04019F1F RID: 106271
		private static MethodInfo m_miDispose;

		// Token: 0x04019F20 RID: 106272
		private static MethodInfo stMethodInfoWrite;

		// Token: 0x04019F21 RID: 106273
		private static MethodInfo stMethodInfoCommit;
	}
}
