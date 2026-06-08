using System;
using System.Reflection;

namespace Microsoft.SharePoint.RBSWrapper;

internal sealed class SqlRemoteBlobCollectionManager : WrappedObject
{
	private static MethodInfo m_miDelete;

	private static MethodInfo m_miGetCollectionId;

	internal int CollectionId => (int)m_miGetCollectionId.Invoke(base.InnerObject, null);

	internal static bool LoadMethods()
	{
		Type sqlRemoteBlobCollectionManagerType = SqlRemoteBlobsAssembly.SqlRemoteBlobCollectionManagerType;
		MethodInfo[] methods = sqlRemoteBlobCollectionManagerType.GetMethods(BindingFlags.Instance | BindingFlags.Public);
		MethodInfo[] array = methods;
		foreach (MethodInfo methodInfo in array)
		{
			if (WrappedObject.MatchNameAndParameters(methodInfo, "Delete", typeof(bool)) && methodInfo.ReturnType == typeof(void))
			{
				m_miDelete = methodInfo;
			}
			else if (WrappedObject.MatchNameAndParameters(methodInfo, "get_CollectionId") && methodInfo.ReturnType == typeof(int))
			{
				m_miGetCollectionId = methodInfo;
			}
		}
		return (m_miDelete != null) & (m_miGetCollectionId != null);
	}

	private SqlRemoteBlobCollectionManager(object o)
		: base(o)
	{
	}

	internal static SqlRemoteBlobCollectionManager CreateFromInnerObject(object o)
	{
		return new SqlRemoteBlobCollectionManager(o);
	}

	internal void Delete(bool deferred)
	{
		object[] parameters = new object[1] { deferred };
		m_miDelete.Invoke(base.InnerObject, parameters);
	}
}
