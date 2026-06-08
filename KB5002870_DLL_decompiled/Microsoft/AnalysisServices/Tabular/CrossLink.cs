using System.Linq;

namespace Microsoft.AnalysisServices.Tabular;

internal class CrossLink<TOwner, TObject> : ObjectLinkBase<TOwner, TObject> where TOwner : MetadataObject where TObject : MetadataObject
{
	private ObjectPath path;

	public override LinkType LinkType => LinkType.CrossLink;

	public override TObject Object
	{
		get
		{
			if (!IsResolved)
			{
				TryResolveByPath();
			}
			return base.Object;
		}
		set
		{
			base.Object = value;
			path = null;
		}
	}

	public override bool IsResolved
	{
		get
		{
			if (base.Object == null)
			{
				if (base.ObjectID.IsNull)
				{
					return path == null;
				}
				return false;
			}
			return true;
		}
	}

	public CrossLink(TOwner owner, string propertyName)
		: base(owner, propertyName)
	{
	}

	public void SetPath(ObjectPath path)
	{
		this.path = path;
	}

	internal override ObjectPath GetPath()
	{
		return path;
	}

	internal override ObjectPath GetPathOrNull()
	{
		return path;
	}

	public override bool TryResolveByPath()
	{
		if (path == null)
		{
			if (base.Object == null)
			{
				return false;
			}
			return false;
		}
		path.Normalize();
		MetadataObject metadataObject = null;
		if (path.Count == 0)
		{
			TOwner val = base.Owner;
			metadataObject = val.Model;
		}
		else
		{
			ObjectType topLevelCollectionObjectType = path[0].Key;
			MetadataObject metadataObject2 = base.Owner;
			metadataObject = metadataObject2;
			while (metadataObject != null && !metadataObject.GetChildrenCollections().Any((IMetadataObjectCollection coll) => coll.ItemType == topLevelCollectionObjectType))
			{
				metadataObject = metadataObject.Parent;
			}
		}
		if (metadataObject == null)
		{
			return false;
		}
		MetadataObject metadataObject3 = ObjectTreeHelper.LocateObjectByPath(path, metadataObject);
		if (metadataObject3 == null)
		{
			return false;
		}
		base.Object = (TObject)metadataObject3;
		return true;
	}

	public override void CopyFrom(ObjectLinkBase<TOwner, TObject> other, CopyContext context)
	{
		CrossLink<TOwner, TObject> crossLink = (CrossLink<TOwner, TObject>)other;
		base.CopyFrom(other, context);
		if (!crossLink.IsResolved && crossLink.path != null)
		{
			base.Object = null;
			path = crossLink.path.Clone();
		}
	}

	public override bool IsEqualTo(ObjectLinkBase<TOwner, TObject> other, CopyContext context)
	{
		CrossLink<TOwner, TObject> crossLink = (CrossLink<TOwner, TObject>)other;
		MetadataObject objA = base.Object;
		MetadataObject metadataObject = other.Object;
		if (!IsResolved && !other.IsResolved)
		{
			if (path != null && crossLink.path != null)
			{
				return path.IsEqualTo(crossLink.path);
			}
			return false;
		}
		if (IsResolved && other.IsResolved)
		{
			MetadataObject value = null;
			if (metadataObject != null && context.OriginalToCloneObjectMap.TryGetValue(metadataObject, out value))
			{
				metadataObject = (TObject)value;
			}
		}
		return object.ReferenceEquals(objA, metadataObject);
	}

	public override bool IsEqualTo(ObjectLinkBase<TOwner, TObject> other)
	{
		CrossLink<TOwner, TObject> crossLink = (CrossLink<TOwner, TObject>)other;
		if (!IsResolved && !other.IsResolved)
		{
			if (path != null && crossLink.path != null)
			{
				return path.IsEqualTo(crossLink.path);
			}
			return false;
		}
		return base.Object == other.Object;
	}

	private void BuildPath()
	{
		if (base.Object != null)
		{
			TObject val = base.Object;
			path = val.GetPath();
		}
		else
		{
			path = null;
		}
	}
}
