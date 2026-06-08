using System.Collections.ObjectModel;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Utilities;

internal static class KeyedCollectionHelper
{
	internal static void AddIfKeyNotContained<TKey, TItem>(TKey keyToAdd, TItem itemToAdd, KeyedCollection<TKey, TItem> target)
	{
		if (target.Contains(keyToAdd))
		{
			ULS.SendTraceTag(1701131312u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Medium, "The following key [{0}] already found in the collection of type [{1}].  Ignoring the Add operation.", (keyToAdd == null) ? "{null}" : keyToAdd.ToString(), target.GetType().Name);
		}
		else
		{
			target.Add(itemToAdd);
		}
	}
}
