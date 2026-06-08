using System;
using System.IO;
using System.Reflection;

namespace Microsoft.SharePoint.RBSWrapper;

internal class SqlRemoteBlobsAssembly
{
	private static bool m_fAttemptedLoad = false;

	private static bool m_fLoadSucceeded = false;

	private static object m_lock = new object();

	private static Type m_typeConfigItemList = null;

	private static Type m_typeSqlRemoteBlobContext = null;

	private static Type m_typeSqlRemoteBlob = null;

	private static Type m_typeSqlRemoteBlobCollectionManager = null;

	internal static bool Installed
	{
		get
		{
			LoadAssembly();
			return m_fLoadSucceeded;
		}
	}

	internal static Type ConfigItemListType => m_typeConfigItemList;

	internal static Type SqlRemoteBlobContextType => m_typeSqlRemoteBlobContext;

	internal static Type SqlRemoteBlobType => m_typeSqlRemoteBlob;

	internal static Type SqlRemoteBlobCollectionManagerType => m_typeSqlRemoteBlobCollectionManager;

	internal static void LoadAssembly()
	{
		if (m_fAttemptedLoad)
		{
			return;
		}
		lock (m_lock)
		{
			if (m_fAttemptedLoad)
			{
				return;
			}
			Assembly assembly = null;
			AssemblyName assemblyRef = new AssemblyName("Microsoft.Data.SqlRemoteBlobs, Version=10.50.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91");
			try
			{
				assembly = Assembly.Load(assemblyRef);
				LoadTypes(assembly);
				m_fLoadSucceeded = LoadMethods();
			}
			catch (FileNotFoundException)
			{
			}
			finally
			{
				m_fAttemptedLoad = true;
			}
		}
	}

	internal static void LoadTypes(Assembly assembly)
	{
		m_typeConfigItemList = assembly.GetType("Microsoft.Data.SqlRemoteBlobs.ConfigItemList", throwOnError: true, ignoreCase: false);
		m_typeSqlRemoteBlobContext = assembly.GetType("Microsoft.Data.SqlRemoteBlobs.SqlRemoteBlobContext", throwOnError: true, ignoreCase: false);
		m_typeSqlRemoteBlob = assembly.GetType("Microsoft.Data.SqlRemoteBlobs.SqlRemoteBlob", throwOnError: true, ignoreCase: false);
		m_typeSqlRemoteBlobCollectionManager = assembly.GetType("Microsoft.Data.SqlRemoteBlobs.SqlRemoteBlobCollectionManager", throwOnError: true, ignoreCase: false);
	}

	internal static bool LoadMethods()
	{
		if (ConfigItemList.LoadMethods() && SqlRemoteBlobContext.LoadMethods() && SqlRemoteBlob.LoadMethods())
		{
			return SqlRemoteBlobCollectionManager.LoadMethods();
		}
		return false;
	}
}
