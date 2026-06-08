using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Office.Access.Services.Design;
using Microsoft.Office.Access.Services.OM;

namespace Microsoft.Office.Access.Services.DataServer.RequestHandler;

internal class ObjectStore : IObjectStore
{
	private class NameType : IEquatable<NameType>
	{
		private readonly string name;

		private readonly AccessObjectType type;

		public NameType(string name, AccessObjectType type)
		{
			this.name = name;
			this.type = type;
		}

		public bool Equals(NameType other)
		{
			if (other == null)
			{
				return false;
			}
			if (type == other.type)
			{
				return name.Equals(other.name, StringComparison.Ordinal);
			}
			return false;
		}

		public override bool Equals(object obj)
		{
			return Equals(obj as NameType);
		}

		public override int GetHashCode()
		{
			return name.GetHashCode() ^ type.GetHashCode();
		}
	}

	private Dictionary<int, AccessObject> objects;

	private Dictionary<int, List<AccessObject>> parentIdToObject;

	private Dictionary<NameType, AccessObject> nameTypeToObject;

	private Dictionary<int, AccessObject> ObjectsHashedByID
	{
		get
		{
			if (objects == null)
			{
				Refresh();
			}
			return objects;
		}
	}

	private Dictionary<int, List<AccessObject>> ObjectsHashedByParentID
	{
		get
		{
			if (parentIdToObject == null)
			{
				Refresh();
			}
			return parentIdToObject;
		}
	}

	private Dictionary<NameType, AccessObject> ObjectsHashedByNameType
	{
		get
		{
			if (nameTypeToObject == null)
			{
				Refresh();
			}
			return nameTypeToObject;
		}
	}

	public T GetObject<T>(int id) where T : AccessObject
	{
		ObjectsHashedByID.TryGetValue(id, out var value);
		return As<T>(value);
	}

	public IEnumerable<AccessObject> GetObjects()
	{
		return ObjectsHashedByID.Values;
	}

	public T GetObject<T>(string name, AccessObjectType type) where T : AccessObject
	{
		ObjectsHashedByNameType.TryGetValue(new NameType(name, type), out var value);
		return As<T>(value);
	}

	public IEnumerable<AccessObject> GetObjectTree(int id)
	{
		ObjectsHashedByParentID.TryGetValue(id, out var value);
		return value;
	}

	public void Create(AccessObject obj)
	{
		objects = null;
		parentIdToObject = null;
		nameTypeToObject = null;
		obj.Create();
	}

	public void Update(AccessObject obj, string newDescription, XmlNode newDefinition)
	{
		objects = null;
		parentIdToObject = null;
		nameTypeToObject = null;
		obj.Update(newDescription, newDefinition);
	}

	private void Refresh()
	{
		objects = new Dictionary<int, AccessObject>();
		parentIdToObject = new Dictionary<int, List<AccessObject>>();
		nameTypeToObject = new Dictionary<NameType, AccessObject>();
		List<AccessObject> all = AccessObjectCollection.GetAll(ContextScope.Current.Application);
		foreach (AccessObject item in all)
		{
			objects.Add(item.ID, item);
			AddToObjectsHashedByParentID(item.ID, item);
			AddToObjectsHashedByParentID(item.ParentId, item);
			nameTypeToObject.Add(new NameType(item.Name, item.ObjectType), item);
		}
	}

	private void AddToObjectsHashedByParentID(int? id, AccessObject obj)
	{
		if (id.HasValue)
		{
			int value = id.Value;
			if (!parentIdToObject.ContainsKey(value))
			{
				parentIdToObject[value] = new List<AccessObject>();
			}
			parentIdToObject[value].Add(obj);
		}
	}

	private static T As<T>(AccessObject obj) where T : AccessObject
	{
		return (T)obj;
	}
}
