using System;
using System.IO;
using System.Reflection;

namespace Microsoft.SharePoint.RBSWrapper;

internal sealed class SqlRemoteBlob : WrappedObject, IDisposable
{
	private static MethodInfo m_miWriteFromStream;

	private static MethodInfo m_miGetBlobId;

	private static MethodInfo m_miDispose;

	private static MethodInfo stMethodInfoWrite;

	private static MethodInfo stMethodInfoCommit;

	internal static bool LoadMethods()
	{
		Type sqlRemoteBlobType = SqlRemoteBlobsAssembly.SqlRemoteBlobType;
		MethodInfo[] methods = sqlRemoteBlobType.GetMethods(BindingFlags.Instance | BindingFlags.Public);
		MethodInfo[] array = methods;
		foreach (MethodInfo methodInfo in array)
		{
			if (WrappedObject.MatchNameAndParameters(methodInfo, "WriteFromStream", typeof(Stream)) && methodInfo.ReturnType == typeof(void))
			{
				m_miWriteFromStream = methodInfo;
			}
			else if (WrappedObject.MatchNameAndParameters(methodInfo, "GetBlobId") && methodInfo.ReturnType == typeof(byte[]))
			{
				m_miGetBlobId = methodInfo;
			}
			else if (WrappedObject.MatchNameAndParameters(methodInfo, "Dispose") && methodInfo.ReturnType == typeof(void))
			{
				m_miDispose = methodInfo;
			}
			else if (WrappedObject.MatchNameAndParameters(methodInfo, "Write", typeof(byte[]), typeof(int), typeof(int)) && methodInfo.ReturnType == typeof(void))
			{
				stMethodInfoWrite = methodInfo;
			}
			else if (WrappedObject.MatchNameAndParameters(methodInfo, "Commit") && methodInfo.ReturnType == typeof(void))
			{
				stMethodInfoCommit = methodInfo;
			}
		}
		return (m_miWriteFromStream != null) & (m_miGetBlobId != null) & (m_miDispose != null);
	}

	private SqlRemoteBlob(object o)
		: base(o)
	{
	}

	internal static SqlRemoteBlob CreateFromInnerObject(object o)
	{
		return new SqlRemoteBlob(o);
	}

	internal void WriteFromStream(Stream stream)
	{
		object[] parameters = new object[1] { stream };
		m_miWriteFromStream.Invoke(base.InnerObject, parameters);
	}

	internal byte[] GetBlobId()
	{
		return (byte[])m_miGetBlobId.Invoke(base.InnerObject, null);
	}

	internal Stream AsStream()
	{
		return (Stream)base.InnerObject;
	}

	void IDisposable.Dispose()
	{
		m_miDispose.Invoke(base.InnerObject, null);
	}

	internal void Write(byte[] buffer, int offset, int size)
	{
		object[] parameters = new object[3] { buffer, offset, size };
		stMethodInfoWrite.Invoke(base.InnerObject, parameters);
	}

	internal void Commit()
	{
		stMethodInfoCommit.Invoke(base.InnerObject, null);
	}
}
