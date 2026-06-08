using System;
using System.Threading;
using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Office.Server.Search.ContentProcessing.StorageComponent.Storage;

namespace Microsoft.Office.Server.Search.ContentProcessing.StorageComponent;

internal class StorageWatchDog
{
	private static readonly string componentName = typeof(StorageWatchDog).FullName;

	private INodeLocal localNode;

	private readonly FacetedDbStorageService storage;

	private readonly int minMinutesInactive;

	private readonly int maxTryCount;

	internal StorageWatchDog(INodeLocal nodeLocal, FacetedDbStorageService storageService, int minMinutesInactive, int maxTryCount)
	{
		this.minMinutesInactive = minMinutesInactive;
		this.maxTryCount = maxTryCount;
		localNode = nodeLocal;
		storage = storageService;
	}

	internal void Run()
	{
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(4745158u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, componentName + " : StorageWatchDog running clean up iteration.");
		}
		try
		{
			long[] array = storage.Ressurrect(minMinutesInactive, maxTryCount);
			if (array != null && array.Length > 0)
			{
				ULS.SendTraceTag(4825876u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)15, componentName + " : StorageWatchDog removed {0} items from the processing queue. The internal ids are [{1}]", new object[2]
				{
					array.Length,
					string.Join(",", array)
				});
			}
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception)
		{
			ULS.SendTraceTag(4825877u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, componentName + " : StorageWatchDog encountered an unexpected failure while talking to the storage layer.");
		}
	}
}
