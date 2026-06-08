using System;
using System.Data.SqlClient;
using System.Reflection;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.RBSWrapper;

internal sealed class SqlRemoteBlobContext : WrappedObject, IDisposable
{
	private class SPRemoteBlobContextActiveCounter
	{
		public int Count;
	}

	private static ConstructorInfo s_ci;

	private static MethodInfo s_miOpenBlob;

	private static MethodInfo s_miCreateNewBlob;

	private static MethodInfo s_miOpenCollection;

	private static MethodInfo s_miCreateNewCollection;

	private static MethodInfo s_miGetConnection;

	private static MethodInfo s_miCreateNewBlobNoArg;

	private static MethodInfo s_miDispose;

	private static int NumActiveContexts
	{
		get
		{
			return SPProcessContext.Current.Get<SPRemoteBlobContextActiveCounter>().Count;
		}
		set
		{
			SPProcessContext.Current.Get<SPRemoteBlobContextActiveCounter>().Count = value;
		}
	}

	internal SqlConnection Connection
	{
		get
		{
			object obj = s_miGetConnection.Invoke(base.InnerObject, null);
			return (SqlConnection)obj;
		}
	}

	internal static bool CanCreate()
	{
		SPDatabaseService local = SPDatabaseService.Local;
		if (!(local == null))
		{
			return NumActiveContexts >= local.MaximumPoolSize - 10;
		}
		return true;
	}

	internal static bool LoadMethods()
	{
		Type sqlRemoteBlobContextType = SqlRemoteBlobsAssembly.SqlRemoteBlobContextType;
		ConstructorInfo[] constructors = sqlRemoteBlobContextType.GetConstructors(BindingFlags.Instance | BindingFlags.Public);
		ConstructorInfo[] array = constructors;
		foreach (ConstructorInfo mb in array)
		{
			if (WrappedObject.MatchNameAndParameters(mb, ConstructorInfo.ConstructorName, typeof(SqlConnection)))
			{
				s_ci = mb;
			}
		}
		MethodInfo[] methods = sqlRemoteBlobContextType.GetMethods(BindingFlags.Instance | BindingFlags.Public);
		MethodInfo[] array2 = methods;
		foreach (MethodInfo methodInfo in array2)
		{
			if (WrappedObject.MatchNameAndParameters(methodInfo, "OpenBlob", typeof(byte[])) && methodInfo.ReturnType == SqlRemoteBlobsAssembly.SqlRemoteBlobType)
			{
				s_miOpenBlob = methodInfo;
			}
			else if (WrappedObject.MatchNameAndParameters(methodInfo, "CreateNewBlob", typeof(int), SqlRemoteBlobsAssembly.ConfigItemListType) && methodInfo.ReturnType == SqlRemoteBlobsAssembly.SqlRemoteBlobType)
			{
				s_miCreateNewBlob = methodInfo;
			}
			else if (WrappedObject.MatchNameAndParameters(methodInfo, "OpenCollection", typeof(int)) && methodInfo.ReturnType == SqlRemoteBlobsAssembly.SqlRemoteBlobCollectionManagerType)
			{
				s_miOpenCollection = methodInfo;
			}
			else if (WrappedObject.MatchNameAndParameters(methodInfo, "CreateNewCollection", SqlRemoteBlobsAssembly.ConfigItemListType) && methodInfo.ReturnType == SqlRemoteBlobsAssembly.SqlRemoteBlobCollectionManagerType)
			{
				s_miCreateNewCollection = methodInfo;
			}
			else if (WrappedObject.MatchNameAndParameters(methodInfo, "get_Connection") && methodInfo.ReturnType == typeof(SqlConnection))
			{
				s_miGetConnection = methodInfo;
			}
			else if (WrappedObject.MatchNameAndParameters(methodInfo, "CreateNewBlob") && methodInfo.ReturnType == SqlRemoteBlobsAssembly.SqlRemoteBlobType)
			{
				s_miCreateNewBlobNoArg = methodInfo;
			}
			else if (WrappedObject.MatchNameAndParameters(methodInfo, "Dispose") && methodInfo.ReturnType == typeof(void))
			{
				s_miDispose = methodInfo;
			}
		}
		if (s_ci != null && s_miOpenBlob != null && s_miCreateNewBlob != null && s_miOpenCollection != null && s_miCreateNewCollection != null && s_miGetConnection != null && s_miCreateNewBlobNoArg != null)
		{
			return s_miDispose != null;
		}
		return false;
	}

	internal SqlRemoteBlobContext(SqlConnection connection)
		: base(s_ci.Invoke(new object[1] { connection }))
	{
		NumActiveContexts++;
	}

	internal SqlRemoteBlob OpenBlob(byte[] blobIdOrReference)
	{
		object[] parameters = new object[1] { blobIdOrReference };
		object o = s_miOpenBlob.Invoke(base.InnerObject, parameters);
		return SqlRemoteBlob.CreateFromInnerObject(o);
	}

	internal SqlRemoteBlob CreateNewBlob(int collectionId, ConfigItemList config)
	{
		object[] parameters = new object[2] { collectionId, config.InnerObject };
		object o = s_miCreateNewBlob.Invoke(base.InnerObject, parameters);
		return SqlRemoteBlob.CreateFromInnerObject(o);
	}

	internal SqlRemoteBlobCollectionManager OpenCollection(int collectionId)
	{
		object[] parameters = new object[1] { collectionId };
		object o = s_miOpenCollection.Invoke(base.InnerObject, parameters);
		return SqlRemoteBlobCollectionManager.CreateFromInnerObject(o);
	}

	internal SqlRemoteBlobCollectionManager CreateNewCollection(ConfigItemList config)
	{
		object[] parameters = new object[1] { config.InnerObject };
		object o = s_miCreateNewCollection.Invoke(base.InnerObject, parameters);
		return SqlRemoteBlobCollectionManager.CreateFromInnerObject(o);
	}

	internal SqlRemoteBlob CreateNewBlob()
	{
		object o = s_miCreateNewBlobNoArg.Invoke(base.InnerObject, null);
		return SqlRemoteBlob.CreateFromInnerObject(o);
	}

	public void Dispose()
	{
		s_miDispose.Invoke(base.InnerObject, null);
		NumActiveContexts--;
	}
}
