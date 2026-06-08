using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdServer;

internal class PXMGDOMCollection : ReadOnlyCollectionBase
{
	protected virtual void Finalize()
	{
		try
		{
			Dispose(fDestruction: true);
		}
		catch
		{
			//try-fault
			base.Finalize();
			throw;
		}
		base.Finalize();
	}

	internal object GetItem(string name)
	{
		if (name == null)
		{
			throw new ArgumentException();
		}
		IEnumerator enumerator = base.InnerList.GetEnumerator();
		if (enumerator == null)
		{
			throw new ArgumentException();
		}
		if (enumerator.MoveNext())
		{
			do
			{
				IMetadataObject metadataObject = enumerator.Current as IMetadataObject;
				if (0 == string.Compare(metadataObject.Name, name, StringComparison.OrdinalIgnoreCase))
				{
					return enumerator.Current as object;
				}
			}
			while (enumerator.MoveNext());
		}
		return null;
	}

	internal object GetItem(int index)
	{
		return base.InnerList[index];
	}

	internal object GetItemIgnoreCase(string name)
	{
		if (name == null)
		{
			throw new ArgumentException();
		}
		IEnumerator enumerator = base.InnerList.GetEnumerator();
		if (enumerator == null)
		{
			throw new ArgumentException();
		}
		if (enumerator.MoveNext())
		{
			do
			{
				IMetadataObject metadataObject = enumerator.Current as IMetadataObject;
				if (0 == string.Compare(metadataObject.Name, name, StringComparison.OrdinalIgnoreCase))
				{
					return enumerator.Current as object;
				}
			}
			while (enumerator.MoveNext());
		}
		return null;
	}

	internal object GetItemByUniqueName(string name)
	{
		if (name == null)
		{
			throw new ArgumentException();
		}
		IEnumerator enumerator = base.InnerList.GetEnumerator();
		if (enumerator == null)
		{
			throw new ArgumentException();
		}
		if (enumerator.MoveNext())
		{
			do
			{
				IMetadataObject metadataObject = enumerator.Current as IMetadataObject;
				if (0 == string.Compare(metadataObject.UniqueName, name, StringComparison.OrdinalIgnoreCase))
				{
					return enumerator.Current as object;
				}
			}
			while (enumerator.MoveNext());
		}
		return null;
	}

	internal int GetCount(string name)
	{
		return base.InnerList.Count;
	}

	internal ArrayList GetInnerList()
	{
		return base.InnerList;
	}

	internal PXMGDOMCollection()
	{
	}

	internal virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool fDestruction)
	{
		if (!fDestruction)
		{
			GC.SuppressFinalize(this);
		}
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
