using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Microsoft.AnalysisServices.Tabular.DataRefresh;

namespace Microsoft.AnalysisServices.Tabular;

public abstract class MetadataObject : ITxObject
{
	public abstract ObjectType ObjectType { get; }

	public virtual MetadataObject Parent { get; internal set; }

	internal MetadataObject LastParent
	{
		get
		{
			return _Body.LastParent;
		}
		set
		{
			_Body.LastParent = value;
		}
	}

	internal abstract ObjectId ParentId { get; }

	public Model Model => FindTopmost<Model>();

	internal TxManager TxManager => Model?.TxManager;

	public bool IsRemoved
	{
		get
		{
			return _Body.IsRemoved;
		}
		set
		{
			_Body.IsRemoved = value;
		}
	}

	internal RefreshTypeMask RequestedRefreshMask => _Body.RequestedRefreshMask;

	internal IEnumerable<Partition> MergePartitionSources => _Body.MergePartitionSources;

	internal ICollection<OverrideCollection> Overrides => _Body.Overrides;

	internal int CompatLevelRequirement
	{
		get
		{
			if (_Body.CompatLevelRequirement == -2)
			{
				ObtainCompatLevelRequirment();
			}
			return _Body.CompatLevelRequirement;
		}
	}

	internal string CompatLevelRequestingPath
	{
		get
		{
			if (_Body.CompatLevelRequirement == -2)
			{
				ObtainCompatLevelRequirment();
			}
			return _Body.CompatLevelRequestingPath;
		}
	}

	internal ObjectId Id
	{
		get
		{
			return _Body.Id;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(_Body.Id, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "Id", typeof(ObjectId), _Body.Id, value);
				ObjectId id = _Body.Id;
				_Body.Id = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "Id", typeof(ObjectId), id, value);
			}
		}
	}

	internal IMetadataObjectCollection ParentCollection
	{
		get
		{
			if (Parent != null)
			{
				return GetParentCollection(Parent);
			}
			return null;
		}
	}

	internal abstract IMetadataObjectBody _Body { get; set; }

	ITxObjectBody ITxObject.Body
	{
		get
		{
			return _Body;
		}
		set
		{
			_Body = (IMetadataObjectBody)value;
		}
	}

	internal static bool CheckCompatLevelSupport(Model model, int compatLevel)
	{
		if (model == null || model.Database == null)
		{
			return true;
		}
		return ((ModelComponent)model.Database).GetCompatibilityLevel() >= compatLevel;
	}

	internal static void UpdateMetadataObjectParent<TOwner, TObject>(ParentLink<TOwner, TObject> link, TObject parent) where TOwner : MetadataObject where TObject : MetadataObject
	{
		if (link.Object != null)
		{
			TOwner owner = link.Owner;
			int compatLevelRequirement = owner.CompatLevelRequirement;
			TObject val = link.Object;
			if (compatLevelRequirement == val.CompatLevelRequirement)
			{
				TObject val2 = link.Object;
				val2.ResetCompatLevelRequirement();
			}
		}
		link.Object = parent;
		if (parent != null)
		{
			TOwner owner2 = link.Owner;
			int compatLevelRequirement2 = owner2.CompatLevelRequirement;
			string formattedObjectPath = parent.GetFormattedObjectPath();
			TOwner owner3 = link.Owner;
			string requestingPath = $"[{formattedObjectPath}].{owner3.CompatLevelRequestingPath}";
			parent.SetCompatLevelRequirement(compatLevelRequirement2, requestingPath);
		}
	}

	internal Stack<string> ValidateCompatLevelRequirement(int compatLevelRequest, string requestingPath)
	{
		Stack<string> stack = new Stack<string>();
		stack.Push(requestingPath);
		if (!ValidateCompatLevelRequirementImpl(compatLevelRequest, stack, out var supportedCompatLevel))
		{
			throw new InvalidOperationException(TomSR.Exception_CompatLevelIsNotSupported(supportedCompatLevel.ToString(), compatLevelRequest.ToString(), stack.Pop()));
		}
		return stack;
	}

	internal void SetCompatLevelRequirement(int compatLevel, Stack<string> requestingPaths)
	{
		if (compatLevel <= CompatLevelRequirement)
		{
			return;
		}
		if (ObjectType == ObjectType.Model)
		{
			if (((Model)this).Database != null && ((ModelComponent)((Model)this).Database).GetCompatibilityLevel() < compatLevel)
			{
				throw Utils.CreateOopsException("The compatibility level is violating the associated db level; validation should have caought it before hand");
			}
		}
		else if (Parent != null)
		{
			Parent.SetCompatLevelRequirement(compatLevel, requestingPaths);
		}
		_Body.UpdateCompatLevelRequirement(compatLevel, requestingPaths.Pop());
	}

	internal void SetCompatLevelRequirement(int compatLevel, string requestingPath)
	{
		if (compatLevel <= CompatLevelRequirement)
		{
			return;
		}
		if (ObjectType == ObjectType.Model)
		{
			if (((Model)this).Database != null && ((ModelComponent)((Model)this).Database).GetCompatibilityLevel() < compatLevel)
			{
				throw Utils.CreateOopsException("The compatibility level is violating the associated db level; validation should have caought it before hand");
			}
		}
		else if (Parent != null)
		{
			Parent.SetCompatLevelRequirement(compatLevel, $"[{Parent.GetFormattedObjectPath()}].{requestingPath}");
		}
		_Body.UpdateCompatLevelRequirement(compatLevel, requestingPath);
	}

	internal void ResetCompatLevelRequirement()
	{
		if (_Body.CompatLevelRequirement != -2)
		{
			_Body.UpdateCompatLevelRequirement(-2, string.Empty);
			if (Parent != null)
			{
				Parent.ResetCompatLevelRequirement();
			}
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected virtual int GetCompatLevelRequirementByMembers(out string requestingPath)
	{
		requestingPath = string.Empty;
		return -1;
	}

	private void ObtainCompatLevelRequirment()
	{
		string requestingPath;
		int num = GetCompatLevelRequirementByMembers(out requestingPath);
		foreach (MetadataObject child in GetChildren())
		{
			int compatLevelRequirement = child.CompatLevelRequirement;
			if (compatLevelRequirement > num)
			{
				num = compatLevelRequirement;
				requestingPath = child.CompatLevelRequestingPath;
			}
		}
		_Body.UpdateCompatLevelRequirement(num, requestingPath);
	}

	private bool ValidateCompatLevelRequirementImpl(int compatLevelRequest, Stack<string> requestingPaths, out int supportedCompatLevel)
	{
		if (compatLevelRequest > CompatLevelRequirement)
		{
			if (ObjectType == ObjectType.Model)
			{
				if (((Model)this).Database != null)
				{
					supportedCompatLevel = ((ModelComponent)((Model)this).Database).GetCompatibilityLevel();
					return compatLevelRequest <= supportedCompatLevel;
				}
			}
			else if (Parent != null)
			{
				string item = $"[{Parent.GetFormattedObjectPath()}].{requestingPaths.Peek()}";
				requestingPaths.Push(item);
				if (!Parent.ValidateCompatLevelRequirementImpl(compatLevelRequest, requestingPaths, out supportedCompatLevel))
				{
					return false;
				}
			}
		}
		supportedCompatLevel = -2;
		return true;
	}

	internal abstract IMetadataObjectCollection GetParentCollection(MetadataObject parent);

	internal abstract string GetFormattedObjectPath();

	internal abstract ITxObjectBody CreateBody();

	internal abstract MetadataObject CreateObjectOfSameType();

	internal virtual IEnumerable<CustomizedPropertyName> GetCustomizedPropertyNames()
	{
		yield break;
	}

	internal virtual void OnAfterBodyReverted()
	{
	}

	internal abstract void ResolveLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve);

	internal abstract void ResolveCrossLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve);

	internal string GetCustomizedPropertyName(string originalPropertyName)
	{
		foreach (CustomizedPropertyName customizedPropertyName in GetCustomizedPropertyNames())
		{
			if (customizedPropertyName.OriginalName == originalPropertyName)
			{
				return customizedPropertyName.CustomName;
			}
		}
		return originalPropertyName;
	}

	internal T FindTopmost<T>() where T : MetadataObject
	{
		T result = null;
		for (MetadataObject metadataObject = this; metadataObject != null; metadataObject = metadataObject.Parent)
		{
			if (metadataObject is T)
			{
				result = (T)metadataObject;
			}
		}
		return result;
	}

	internal void MarkAsRemoved()
	{
		_Body.IsRemoved = true;
	}

	internal void MarkForMergePartitions(IEnumerable<Partition> sources)
	{
		_Body.MergePartitionSources = sources;
	}

	internal void MarkForRefresh(RefreshType refreshType, ICollection<OverrideCollection> overrides = null)
	{
		_Body.RefreshRequested = true;
		RefreshTypeMask requestedRefreshMask = _Body.RequestedRefreshMask;
		requestedRefreshMask |= Utils.ConvertRefreshTypeToMask(refreshType);
		_Body.RequestedRefreshMask = requestedRefreshMask;
		_Body.Overrides = overrides;
	}

	internal ObjectPath GetPath()
	{
		List<MetadataObject> list = new List<MetadataObject>();
		MetadataObject metadataObject = this;
		while (metadataObject != null && metadataObject.ObjectType != ObjectType.Model)
		{
			list.Add(metadataObject);
			metadataObject = metadataObject.Parent;
		}
		list.Reverse();
		ObjectPath objectPath = new ObjectPath();
		foreach (MetadataObject item in list)
		{
			objectPath.Add(new KeyValuePair<ObjectType, string>(item.ObjectType, (item as NamedMetadataObject)?.Name));
		}
		return objectPath;
	}

	internal IEnumerable<MetadataObject> GetChildren()
	{
		foreach (IMetadataObjectCollection collection in GetChildrenCollections())
		{
			foreach (MetadataObject @object in collection.GetObjects())
			{
				yield return @object;
			}
		}
		foreach (MetadataObject directChild in GetDirectChildren())
		{
			yield return directChild;
		}
	}

	internal IEnumerable<MetadataObject> GetDirectChildren()
	{
		foreach (IObjectLink childLink in GetChildLinks())
		{
			if (childLink.Object != null)
			{
				yield return childLink.Object;
			}
		}
	}

	internal abstract IEnumerable<IMetadataObjectCollection> GetChildrenCollections();

	internal abstract IEnumerable<IObjectLink> GetLinks();

	internal IEnumerable<IObjectLink> GetChildLinks()
	{
		return from link in GetLinks()
			where link.LinkType == LinkType.ChildLink
			select link;
	}

	internal virtual bool TryResolveCrossLinksByPath()
	{
		bool result = true;
		foreach (IObjectLink item in from link in GetLinks()
			where link.LinkType == LinkType.CrossLink && !link.IsResolved
			select link)
		{
			if (!item.TryResolveByPath())
			{
				result = false;
			}
		}
		return result;
	}

	internal IEnumerable<MetadataObject> GetAllDescendants()
	{
		foreach (MetadataObject child in GetChildren())
		{
			yield return child;
			foreach (MetadataObject allDescendant in child.GetAllDescendants())
			{
				yield return allDescendant;
			}
		}
	}

	internal IEnumerable<MetadataObject> GetSelfAndAllDescendants()
	{
		yield return this;
		foreach (MetadataObject allDescendant in GetAllDescendants())
		{
			yield return allDescendant;
		}
	}

	internal IEnumerable<MetadataObject> GetAncestors()
	{
		for (MetadataObject ancestorObj = Parent; ancestorObj != null; ancestorObj = ancestorObj.Parent)
		{
			yield return ancestorObj;
		}
	}

	internal IEnumerable<MetadataObject> GetSelfAndAncestors()
	{
		yield return this;
		foreach (MetadataObject ancestor in GetAncestors())
		{
			yield return ancestor;
		}
	}

	internal virtual void WriteAllBodyProperties(IPropertyWriter writer, WriteOptions writeOptions, int dbCompatibilityLevel)
	{
	}

	internal virtual void ReadAllBodyProperties(IPropertyReader reader)
	{
		if (reader.TryReadProperty<ObjectId>("ID", out var propValue))
		{
			Id = propValue;
		}
	}

	internal static void WriteObjectId(IPropertyWriter writer, string propNamePrefix, MetadataObject obj, WriteOptions writeOptions = WriteOptions.Default)
	{
		if (obj == null)
		{
			writer.WriteProperty(propNamePrefix, PropertyHelper.ConvertStringToXml(ObjectId.Null.ToString()));
		}
		else if (obj.Id == ObjectId.Model)
		{
			writer.WriteProperty(propNamePrefix, PropertyHelper.ConvertStringToXml(obj.Id.ToString()));
		}
		else if (!obj.Id.IsNull && (writeOptions & WriteOptions.ForceWriteObjectPath) != WriteOptions.ForceWriteObjectPath)
		{
			writer.WriteProperty(propNamePrefix, PropertyHelper.ConvertStringToXml(obj.Id.ToString()));
		}
		else
		{
			obj.WriteObjectPath(writer, propNamePrefix);
		}
	}

	internal void WriteObjectPath(IPropertyWriter writer, string prefix)
	{
		ObjectPath path = GetPath();
		foreach (KeyValuePair<ObjectType, string> item in path)
		{
			ObjectType key = item.Key;
			string value = item.Value;
			if (!string.IsNullOrEmpty(value))
			{
				writer.WriteProperty($"{prefix}.{key.ToString()}", PropertyHelper.ConvertStringToXml(value));
			}
		}
	}

	internal virtual void CopyFrom(MetadataObject other, CopyContext context)
	{
		context.OriginalToCloneObjectMap[other] = this;
		context.CopiedObjects.Add(this);
		if ((context.Flags & CopyFlags.IncludeObjectIds) == CopyFlags.IncludeObjectIds)
		{
			Id = other.Id;
		}
	}

	internal void CopyFrom(MetadataObject other, CopyFlags flags)
	{
		CopyContext copyContext = new CopyContext(flags | CopyFlags.DontResolveCrossLinks);
		CopyFrom(other, copyContext);
		if ((flags & CopyFlags.DontResolveCrossLinks) != CopyFlags.DontResolveCrossLinks)
		{
			TryResolveCrossLinksAfterSubtreeCopy(copyContext);
		}
	}

	internal T CloneInternal<T>() where T : MetadataObject
	{
		CopyContext copyContext = new CopyContext(CopyFlags.Normal);
		T result = CloneInternal<T>(copyContext);
		result.Parent = null;
		result.TryResolveCrossLinksAfterSubtreeCopy(copyContext);
		return result;
	}

	internal T CloneInternal<T>(CopyContext context) where T : MetadataObject
	{
		T result = (T)CreateObjectOfSameType();
		result.CopyFrom(this, context);
		return result;
	}

	ITxObjectBody ITxObject.CreateBody()
	{
		return CreateBody();
	}

	void ITxObject.NotifyBodyReverted()
	{
		OnAfterBodyReverted();
	}

	public ValidationResult Validate()
	{
		return ValidationUtil.ValidateObject(this, throwOnError: false);
	}

	internal bool TryResolveAllCrossLinksInTreeByObjectPath()
	{
		bool result = true;
		foreach (MetadataObject selfAndAllDescendant in GetSelfAndAllDescendants())
		{
			if (!selfAndAllDescendant.TryResolveCrossLinksByPath())
			{
				result = false;
			}
		}
		return result;
	}

	internal void TryResolveCrossLinksAfterSubtreeCopy(CopyContext copyContext)
	{
		foreach (MetadataObject copiedObject in copyContext.CopiedObjects)
		{
			copiedObject.TryResolveCrossLinksAfterCopy(copyContext);
		}
	}

	internal virtual void TryResolveCrossLinksAfterCopy(CopyContext copyContext)
	{
		foreach (IObjectLink item in from link in GetLinks()
			where link.LinkType == LinkType.CrossLink
			select link)
		{
			if (item.Object == null)
			{
				if (!item.IsResolved)
				{
					item.TryResolveByPath();
				}
			}
			else if (copyContext.OriginalToCloneObjectMap.ContainsKey(item.Object))
			{
				item.Object = copyContext.OriginalToCloneObjectMap[item.Object];
			}
			else if ((copyContext.Flags & CopyFlags.UserCopy) == CopyFlags.UserCopy)
			{
				item.TryResolveByPath();
			}
		}
	}

	internal bool ContainsUnresolvedCrossLinks()
	{
		return GetSelfAndAllDescendants().SelectMany((MetadataObject obj) => from link in obj.GetLinks()
			where link.LinkType == LinkType.CrossLink && !link.IsResolved
			select link).Any();
	}

	internal virtual void ReconstructIndirectNameCrossLinksPaths()
	{
	}

	internal virtual IEnumerable<MetadataObject> GetNameLinkedObjects(string objectName = null)
	{
		yield break;
	}
}
