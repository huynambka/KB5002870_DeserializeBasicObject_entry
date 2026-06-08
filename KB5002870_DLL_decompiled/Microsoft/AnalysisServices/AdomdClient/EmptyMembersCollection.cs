using System;

namespace Microsoft.AnalysisServices.AdomdClient;

internal sealed class EmptyMembersCollection : IMemberCollectionInternal
{
	int IMemberCollectionInternal.Count => 0;

	bool IMemberCollectionInternal.IsSynchronized => false;

	object IMemberCollectionInternal.SyncRoot => this;

	Member IMemberCollectionInternal.this[int index]
	{
		get
		{
			throw new ArgumentOutOfRangeException("index");
		}
	}

	internal EmptyMembersCollection()
	{
	}

	Member IMemberCollectionInternal.Find(string index)
	{
		return null;
	}
}
