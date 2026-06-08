using System;
using System.Collections.Generic;
using System.Data;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public abstract class MetadataObject
{
	internal bool isDeleted;

	public ObjectId ID { get; protected set; }

	public abstract ObjectType ObjectType { get; }

	internal abstract string ClassName { get; }

	internal bool IsNew { get; set; }

	public bool IsDeleted
	{
		get
		{
			for (MetadataObject metadataObject = this; metadataObject != null; metadataObject = metadataObject.Parent)
			{
				if (metadataObject.isDeleted)
				{
					return true;
				}
			}
			return false;
		}
		internal set
		{
			isDeleted = value;
		}
	}

	internal List<RefreshType> RefreshRequests { get; private set; }

	public abstract MetadataObject Parent { get; internal set; }

	public Database Database
	{
		get
		{
			MetadataObject metadataObject = this;
			while (metadataObject != null && !(metadataObject is Model))
			{
				metadataObject = metadataObject.Parent;
			}
			if (metadataObject == null)
			{
				return null;
			}
			return ((Model)metadataObject).Database;
		}
	}

	internal abstract bool IsModified { get; }

	public abstract bool IsSystemObject { get; }

	public abstract bool IsStorageObject { get; }

	protected MetadataObject()
	{
		IsNew = true;
	}

	internal void AddRefreshRequest(RefreshType type)
	{
		if (RefreshRequests == null)
		{
			EnsureDatabaseModelOperation();
			RefreshRequests = new List<RefreshType>();
		}
		RefreshRequests.Add(type);
	}

	internal void ClearRefreshRequests()
	{
		RefreshRequests = null;
	}

	protected void EnsureDatabaseModelOperation()
	{
		Database?.EnsureModelOperation();
	}

	internal XElement FormatRefreshRequest(RefreshType refreshType, ScriptGenerationMode mode)
	{
		XElement xElement = DDLUtil.CreateRowElement();
		DDLUtil.AddObjectPathOrId(xElement, this, DDLType.Refresh, mode);
		DDLUtil.AddProperty(xElement, "RefreshType", ((long)refreshType).ToString());
		return xElement;
	}

	internal abstract void ClearChangedFlags();

	internal abstract void ShallowClearCollections();

	protected virtual void AddOOLBindingProperties(XElement row, Dictionary<string, object> propValues)
	{
		throw new OopsException("This method must be called only for some specific types");
	}

	internal XElement FormatOOLBindingRow(Dictionary<string, object> propValues)
	{
		XElement xElement = DDLUtil.CreateRowElement();
		DDLUtil.AddObjectPathOrId(xElement, this, DDLRowsetType.Bindings);
		AddOOLBindingProperties(xElement, propValues);
		return xElement;
	}

	internal void CheckIfZombie()
	{
		if (IsDeleted)
		{
			throw new InvalidOperationException($"Object with ID {ID} is deleted, it cannot be used anymore");
		}
	}

	internal abstract void FixReferences(bool postLoad, Dictionary<ObjectId, MetadataObject> objectMap, List<MetadataObject> rootObjects);

	internal abstract void Update(MetadataObject other, Dictionary<ObjectId, MetadataObject> objectMap);

	internal abstract void UpdateNew(Dictionary<ObjectId, MetadataObject> objectMap);

	internal abstract void Load(DataRow row, int[] columnMapping);

	internal abstract void ApplyImpact(DataRow row, int[] columnMapping, out ulong attributeMask);

	internal abstract MetadataObject CloneData();

	internal abstract void WalkTree(Action<MetadataObject> action);

	public abstract void Compare(MetadataObject other, CompareSchemaOpts opts);

	internal abstract void ComparePath(MetadataObject other);

	internal abstract void CollectRequests(ScriptGenerationMode mode, RequestCollection requests);
}
