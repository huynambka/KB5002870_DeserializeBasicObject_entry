using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Tabular;

internal class GenericLinkBasedObjectComparer<T> : IEqualityComparer<T> where T : MetadataObject
{
	private CopyContext copyContext;

	private Func<T, IObjectLink> getLink;

	private Func<T, object> getAdditionalProp;

	public GenericLinkBasedObjectComparer(CopyContext copyContext, Func<T, IObjectLink> getLink, Func<T, object> getAdditionalProp)
	{
		Utils.Verify(copyContext != null, "copyContext can't be null");
		this.copyContext = copyContext;
		this.getLink = getLink;
		this.getAdditionalProp = getAdditionalProp;
	}

	int IEqualityComparer<T>.GetHashCode(T obj)
	{
		IObjectLink objectLink = getLink(obj);
		ObjectId objectId = ((objectLink.ObjectId.IsNull && objectLink.Object != null) ? objectLink.Object.Id : objectLink.ObjectId);
		ObjectPath objectPath = ((objectLink.Object == null) ? objectLink.Path : objectLink.Object.GetPath());
		int num = ((getAdditionalProp != null) ? getAdditionalProp(obj).GetHashCode() : 0);
		if ((copyContext.Flags & CopyFlags.IncludeObjectIds) == CopyFlags.IncludeObjectIds && !objectId.IsNull)
		{
			return objectId.GetHashCode() ^ num;
		}
		return num ^ ((objectPath != null) ? ComputeHashCodeForObjectPath(objectPath) : 0);
	}

	bool IEqualityComparer<T>.Equals(T a, T b)
	{
		IObjectLink objectLink = getLink(a);
		IObjectLink objectLink2 = getLink(b);
		ObjectId objectId = ((objectLink.ObjectId.IsNull && objectLink.Object != null) ? objectLink.Object.Id : objectLink.ObjectId);
		ObjectId objectId2 = ((objectLink2.ObjectId.IsNull && objectLink2.Object != null) ? objectLink2.Object.Id : objectLink2.ObjectId);
		ObjectPath p = ((objectLink.Object == null) ? objectLink.Path : objectLink.Object.GetPath());
		ObjectPath p2 = ((objectLink2.Object == null) ? objectLink2.Path : objectLink2.Object.GetPath());
		if (getAdditionalProp != null && !getAdditionalProp(a).Equals(getAdditionalProp(b)))
		{
			return false;
		}
		if ((copyContext.Flags & CopyFlags.IncludeObjectIds) == CopyFlags.IncludeObjectIds && !objectId.IsNull && !objectId2.IsNull)
		{
			return object.Equals(objectId, objectId2);
		}
		return AreObjectPathsEqual(p, p2);
	}

	private static int ComputeHashCodeForObjectPath(ObjectPath p)
	{
		int num = 0;
		foreach (KeyValuePair<ObjectType, string> item in p)
		{
			num ^= item.Key.GetHashCode();
			num ^= ((item.Value != null) ? item.Value.GetHashCode() : 0);
		}
		return num;
	}

	private static bool AreObjectPathsEqual(ObjectPath p1, ObjectPath p2)
	{
		Utils.Verify(p1 != null && p2 != null);
		if (p1.Count != p2.Count)
		{
			return false;
		}
		for (int i = 0; i < p1.Count; i++)
		{
			if (p1[i].Key != p2[i].Key)
			{
				return false;
			}
			if (!string.Equals(p1[i].Value, p2[i].Value, StringComparison.Ordinal))
			{
				return false;
			}
		}
		return true;
	}
}
