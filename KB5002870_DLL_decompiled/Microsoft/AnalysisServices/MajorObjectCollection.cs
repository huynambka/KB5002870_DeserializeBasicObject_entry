using System;
using System.Collections;
using System.Runtime.InteropServices;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("28AAE99B-1831-4017-A5CA-8F122C957C29")]
public abstract class MajorObjectCollection : NamedComponentCollection
{
	protected MajorObjectCollection(IModelComponent parent)
		: base(parent)
	{
	}

	protected internal override int Add(ModelComponent item)
	{
		Server.SendCreate(base.Parent, item as IMajorObject);
		return base.Add(item);
	}

	private int Add(MajorObject item, bool silent)
	{
		if (silent)
		{
			return base.Add((ModelComponent)item);
		}
		return Add(item);
	}

	protected internal override void Insert(int index, ModelComponent item)
	{
		if (index < 0 || index > base.Count)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Collections_IndexOutOfRangeException);
		}
		Server.SendCreate(item.Parent, item as IMajorObject);
		base.Insert(index, item);
	}

	internal void CopyTo(MajorObjectCollection destination, bool forceBodyLoading)
	{
		if (destination == null)
		{
			throw new ArgumentNullException("destination");
		}
		if (destination == this)
		{
			return;
		}
		EnsureLoaded();
		Hashtable hashtable = new Hashtable(Math.Min(base.Count, destination.Count));
		IEnumerator enumerator = GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				MajorObject majorObject = (MajorObject)enumerator.Current;
				if (destination.Contains(majorObject.ID))
				{
					hashtable.Add(majorObject, destination.GetItem(majorObject.ID, throwIfNotFound: false, null));
				}
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		destination.Clear(cleanUp: false);
		IEnumerator enumerator2 = GetEnumerator();
		try
		{
			while (enumerator2.MoveNext())
			{
				MajorObject majorObject2 = (MajorObject)enumerator2.Current;
				MajorObject majorObject3 = (MajorObject)hashtable[majorObject2];
				if (majorObject3 == null)
				{
					majorObject3 = majorObject2.Clone(forceBodyLoading);
				}
				else
				{
					majorObject2.CopyTo(majorObject3, forceBodyLoading);
				}
				destination.Add(majorObject3, silent: true);
			}
		}
		finally
		{
			IDisposable disposable2 = enumerator2 as IDisposable;
			if (disposable2 != null)
			{
				disposable2.Dispose();
			}
		}
		hashtable.Clear();
	}
}
