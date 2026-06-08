namespace Microsoft.AnalysisServices.Tabular;

internal sealed class ChildLink<TOwner, TObject> : ObjectLinkBase<TOwner, TObject> where TOwner : MetadataObject where TObject : MetadataObject, new()
{
	public override LinkType LinkType => LinkType.ChildLink;

	public override TObject Object
	{
		get
		{
			return base.Object;
		}
		set
		{
			if (value != base.Object)
			{
				if (value != null && value.Parent != null)
				{
					throw new TomException($"Object '{value}' already has a parent");
				}
				TObject val = base.Object;
				if (val != null)
				{
					ObjectChangeTracker.RegisterObjectRemoving(val, base.Owner);
				}
				if (value != null)
				{
					ObjectChangeTracker.RegisterObjectAdding(value, base.Owner);
				}
				base.Object = value;
				if (val != null)
				{
					val.Parent = null;
					TOwner lastParent = base.Owner;
					val.LastParent = lastParent;
					ObjectChangeTracker.RegisterObjectRemoved(val, base.Owner);
				}
				if (value != null)
				{
					TOwner parent = base.Owner;
					value.Parent = parent;
					ObjectChangeTracker.RegisterObjectAdded(value, base.Owner);
				}
			}
		}
	}

	public ChildLink(TOwner owner, string propertyName)
		: base(owner, propertyName)
	{
	}

	public override void CopyFrom(ObjectLinkBase<TOwner, TObject> other, CopyContext context)
	{
		CopyFrom((ChildLink<TOwner, TObject>)other, context);
	}

	public void CopyFrom(ChildLink<TOwner, TObject> other, CopyContext context)
	{
		if ((context.Flags & CopyFlags.CloningBody) == CopyFlags.CloningBody)
		{
			base.CopyFrom(other, context);
		}
		else if ((context.Flags & CopyFlags.ShallowCopy) == CopyFlags.ShallowCopy)
		{
			base.CopyFrom(other, context);
		}
		else
		{
			if ((context.Flags & CopyFlags.Incremental) == CopyFlags.Incremental && base.ObjectID == other.ObjectID && other.Object == null)
			{
				return;
			}
			if (Object == null && other.Object != null)
			{
				TObject val = other.Object;
				TObject val2 = val.CloneInternal<TObject>(context);
				Object = val2;
			}
			else if (Object != null && other.Object == null)
			{
				Object = null;
			}
			else if (Object != null && other.Object != null)
			{
				if (base.ObjectID.IsNull)
				{
					CopyObject(other.Object, context);
				}
				else if (other.ObjectID.IsNull)
				{
					TObject val3 = Object;
					val3.CopyFrom(other.Object, context);
				}
				else if (base.ObjectID == other.ObjectID || (context.Flags & CopyFlags.IgnoreIdsForChildLinks) == CopyFlags.IgnoreIdsForChildLinks)
				{
					TObject val4 = Object;
					val4.CopyFrom(other.Object, context);
				}
				else if (base.ObjectID != other.ObjectID)
				{
					TObject val5 = other.Object;
					TObject val6 = val5.CloneInternal<TObject>(context);
					Object = val6;
				}
			}
			else if (Object == null)
			{
				_ = other.Object;
			}
		}
	}

	public override bool IsEqualTo(ObjectLinkBase<TOwner, TObject> other, CopyContext context)
	{
		_ = (ChildLink<TOwner, TObject>)other;
		if ((context.Flags & CopyFlags.CloningBody) == CopyFlags.CloningBody)
		{
			return false;
		}
		if ((context.Flags & CopyFlags.ShallowCopy) == CopyFlags.ShallowCopy)
		{
			return false;
		}
		if ((context.Flags & CopyFlags.Incremental) == CopyFlags.Incremental && base.ObjectID == other.ObjectID && other.Object == null)
		{
			return true;
		}
		if (Object == null && other.Object != null)
		{
			return false;
		}
		if (Object != null && other.Object == null)
		{
			return false;
		}
		if (Object != null && other.Object != null)
		{
			if (base.ObjectID.IsNull)
			{
				return true;
			}
			if (other.ObjectID.IsNull)
			{
				return true;
			}
			if (base.ObjectID == other.ObjectID || (context.Flags & CopyFlags.IgnoreIdsForChildLinks) == CopyFlags.IgnoreIdsForChildLinks)
			{
				return true;
			}
			if (base.ObjectID != other.ObjectID)
			{
				return false;
			}
			return true;
		}
		if (Object == null && other.Object == null)
		{
			return true;
		}
		return true;
	}
}
