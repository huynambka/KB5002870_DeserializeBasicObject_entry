using System;
using System.Threading;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Query;

internal static class ImportPeopleNamesFactory
{
	private static PeopleNamesImportManager _singletonPeopleNamesImportManager;

	private static object lockObject;

	private static object LockObject
	{
		get
		{
			if (lockObject == null)
			{
				object value = new object();
				Interlocked.CompareExchange(ref lockObject, value, null);
			}
			return lockObject;
		}
	}

	public static void EnsurePeopleNamesImportJob(SearchServiceApplication searchApp, Guid dummyTenantId)
	{
		if (_singletonPeopleNamesImportManager != null || !((SPPersistedObject)(object)searchApp != (SPPersistedObject)null))
		{
			return;
		}
		lock (LockObject)
		{
			if (_singletonPeopleNamesImportManager == null)
			{
				_singletonPeopleNamesImportManager = PeopleNamesImportManager.ProvisionPeopleNamesImportManager(searchApp, dummyTenantId);
			}
		}
	}
}
