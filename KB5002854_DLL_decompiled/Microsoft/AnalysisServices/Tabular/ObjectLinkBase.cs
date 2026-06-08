using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Tabular;

internal abstract class ObjectLinkBase<TOwner, TObject> : IObjectLink where TOwner : MetadataObject where TObject : MetadataObject
{
	private TOwner owner;

	private string propertyName;

	private TObject obj;

	private ObjectId id;

	public abstract LinkType LinkType { get; }

	public virtual bool IsResolved
	{
		get
		{
			if (!id.IsNull)
			{
				return Object != null;
			}
			return true;
		}
	}

	public TOwner Owner => owner;

	public string PropertyName => propertyName;

	public bool IsNull => ObjectID.IsNull;

	public ObjectId ObjectID
	{
		get
		{
			return id;
		}
		set
		{
			if (id != value)
			{
				id = value;
				if (obj != null)
				{
					obj = null;
				}
			}
		}
	}

	public virtual TObject Object
	{
		get
		{
			return obj;
		}
		set
		{
			obj = value;
			if (value != null)
			{
				id = value.Id;
			}
			else
			{
				id = ObjectId.Null;
			}
		}
	}

	MetadataObject IObjectLink.Owner => owner;

	string IObjectLink.PropertyName => PropertyName;

	MetadataObject IObjectLink.Object
	{
		get
		{
			return Object;
		}
		set
		{
			Object = (TObject)value;
		}
	}

	ObjectId IObjectLink.ObjectId
	{
		get
		{
			return ObjectID;
		}
		set
		{
			ObjectID = value;
		}
	}

	LinkType IObjectLink.LinkType => LinkType;

	bool IObjectLink.IsResolved => IsResolved;

	ObjectPath IObjectLink.Path => GetPath();

	public ObjectLinkBase(TOwner owner, string propertyName)
	{
		this.owner = owner;
		this.propertyName = propertyName;
	}

	public void CopyObject(MetadataObject other, CopyContext context)
	{
		if (id != other.Id)
		{
			id = other.Id;
		}
		obj.CopyFrom(other, context);
	}

	public virtual void ResolveById(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
		if (id.IsNull)
		{
			obj = null;
			return;
		}
		objectMap.TryGetValue(id, out var value);
		if (value == null)
		{
			if (!throwIfCantResolve)
			{
				return;
			}
			throw Utils.CreateOopsException("Could not resolve link to object with Id '{0}'", id);
		}
		if (!(value is TObject))
		{
			throw Utils.CreateOopsException("Got an object of type {0}, expected {1}", value.GetType().Name, typeof(TObject).Name);
		}
		obj = (TObject)value;
	}

	public virtual void CopyFrom(ObjectLinkBase<TOwner, TObject> other, CopyContext context)
	{
		if ((context.Flags & CopyFlags.ShallowCopy) == CopyFlags.ShallowCopy)
		{
			id = other.id;
			return;
		}
		obj = other.obj;
		id = other.id;
	}

	public void CompareWith(ObjectLinkBase<TOwner, TObject> other, string linkPropertyName, PropertyFlags extraPropFlags, CompareContext context)
	{
		if (!IsEqualTo(other))
		{
			context.RegisterPropertyChange(owner, linkPropertyName, typeof(TObject), PropertyFlags.DdlAndUser | extraPropFlags, other.obj, other.GetPathOrNull(), obj, GetPathOrNull());
		}
	}

	public void CompareWith(ObjectLinkBase<TOwner, TObject> other, string linkDdlPropertyName, string linkUserPropertyName, PropertyFlags extraPropFlags, CompareContext context)
	{
		if (!IsEqualTo(other))
		{
			if (!string.IsNullOrEmpty(linkDdlPropertyName))
			{
				context.RegisterPropertyChange(owner, linkDdlPropertyName, typeof(TObject), PropertyFlags.Ddl | extraPropFlags, other.obj, other.GetPathOrNull(), obj, GetPathOrNull());
			}
			if (!string.IsNullOrEmpty(linkUserPropertyName))
			{
				context.RegisterPropertyChange(owner, linkUserPropertyName, typeof(TObject), PropertyFlags.User | extraPropFlags, other.obj, other.GetPathOrNull(), obj, GetPathOrNull());
			}
		}
	}

	public abstract bool IsEqualTo(ObjectLinkBase<TOwner, TObject> other, CopyContext context);

	public virtual bool IsEqualTo(ObjectLinkBase<TOwner, TObject> other)
	{
		return obj == other.obj;
	}

	public virtual bool TryResolveByPath()
	{
		throw Utils.CreateOopsException("Only CrossLinks can be resolved by path");
	}

	internal virtual ObjectPath GetPath()
	{
		throw Utils.CreateOopsException("Only CrossLinks have object path");
	}

	internal virtual ObjectPath GetPathOrNull()
	{
		return null;
	}

	void IObjectLink.ResolveById(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
		ResolveById(objectMap, throwIfCantResolve);
	}

	bool IObjectLink.TryResolveByPath()
	{
		return TryResolveByPath();
	}
}
