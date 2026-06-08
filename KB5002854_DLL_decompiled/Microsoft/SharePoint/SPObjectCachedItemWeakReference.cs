using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPObjectCachedItemWeakReference<T> : WeakReference where T : class
{
	private int sizeInBytes;

	public int SizeOfItemInBytes => sizeInBytes;

	public SPObjectCachedItemWeakReference(T item, int sizeofItemInBytes)
		: base(item, trackResurrection: false)
	{
		if (item == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(963262063u, ULSCat.msoulscat_WSS_ObjectCache, "target", typeof(ArgumentNullException));
		}
		Target = item;
		sizeInBytes = sizeofItemInBytes;
	}
}
