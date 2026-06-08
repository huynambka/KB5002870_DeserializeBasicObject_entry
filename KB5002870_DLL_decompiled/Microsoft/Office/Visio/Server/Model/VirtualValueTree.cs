using System;
using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Model;

internal abstract class VirtualValueTree : ValueTree
{
	public int CountLocalEntries(ITreePath treePath, int group)
	{
		return base.CountEntries(treePath, group);
	}

	public Position ResolveLocalName(ITreePath treePath, string name)
	{
		return base.ResolveName(treePath, name);
	}

	public override Entry RetrieveLocalEntry(ITreePath treePath, Predicate<Entry> predicate = null)
	{
		return base.RetrieveEntry(treePath, predicate);
	}

	public EntryFlags TryGetLocalValue(ITreePath treePath, out bool value)
	{
		return base.TryGetValue(treePath, out value);
	}

	public EntryFlags TryGetLocalValue(ITreePath treePath, out byte value)
	{
		return base.TryGetValue(treePath, out value);
	}

	public EntryFlags TryGetLocalValue(ITreePath treePath, out short value)
	{
		return base.TryGetValue(treePath, out value);
	}

	public EntryFlags TryGetLocalValue(ITreePath treePath, out ushort value)
	{
		return base.TryGetValue(treePath, out value);
	}

	public EntryFlags TryGetLocalValue(ITreePath treePath, out int value)
	{
		return base.TryGetValue(treePath, out value);
	}

	public EntryFlags TryGetLocalValue(ITreePath treePath, out uint value)
	{
		return base.TryGetValue(treePath, out value);
	}

	public EntryFlags TryGetLocalValue(ITreePath treePath, out double value)
	{
		return base.TryGetValue(treePath, out value);
	}

	public EntryFlags TryGetLocalValue(ITreePath treePath, out Color value)
	{
		return base.TryGetValue(treePath, out value);
	}

	public object RetrieveLocalValue(ITreePath treePath)
	{
		return base.RetrieveValue(treePath);
	}

	public ValueToken RetrieveLocalValueToken(ITreePath treePath)
	{
		return base.RetrieveValueToken(treePath);
	}

	public FormulaToken RetrieveLocalToken(ITreePath treePath)
	{
		return base.RetrieveToken(treePath);
	}

	public FormulaBase RetrieveLocalFormula(ITreePath treePath)
	{
		return base.RetrieveFormula(treePath);
	}

	public PropertyRefCollection RetrieveLocalDependents(ITreePath treePath)
	{
		return base.RetrieveDependents(treePath);
	}

	public void IterateLeafEntries(Action<Entry, VirtualEntry> action)
	{
		if (base.RootEntry != null)
		{
			IterateLeafEntries(base.RootEntry.ValueNode, PositionTreePath.Empty, action);
		}
	}

	public override bool TryResolvePath(TreePath treePath, out PositionTreePath resolvedTreePath)
	{
		if (base.TryResolvePath(treePath, out resolvedTreePath))
		{
			return true;
		}
		return GetPrototypeTree(treePath)?.TryResolvePath(treePath, out resolvedTreePath) ?? GetMetaTree().TryResolvePath(treePath, out resolvedTreePath);
	}

	public override int CountEntries(ITreePath treePath, int group)
	{
		VirtualValueTree prototypeTree = GetPrototypeTree(treePath);
		if (prototypeTree != null)
		{
			int val = CountLocalEntries(treePath, group);
			int val2 = prototypeTree.CountEntries(treePath, group);
			return Math.Max(val, val2);
		}
		return CountLocalEntries(treePath, group);
	}

	public override Entry RetrieveEntry(ITreePath treePath, Predicate<Entry> predicate = null)
	{
		Entry entry = RetrieveLocalEntry(treePath, predicate);
		if (entry != null)
		{
			return entry;
		}
		VirtualValueTree prototypeTree = GetPrototypeTree(treePath);
		if (prototypeTree != null)
		{
			return prototypeTree.RetrieveEntry(treePath, predicate);
		}
		return GetMetaTree().RetrieveEntry(treePath, predicate);
	}

	public override Position ResolveName(ITreePath treePath, string name)
	{
		Position position = ResolveLocalName(treePath, name);
		if (Position.IsValid(position))
		{
			return position;
		}
		return GetPrototypeTree(treePath)?.ResolveName(treePath, name) ?? Position.Invalid;
	}

	public override EntryFlags TryGetValue(ITreePath treePath, out bool value)
	{
		return TryGetValue(this, treePath, out value);
	}

	public override EntryFlags TryGetValue(ITreePath treePath, out byte value)
	{
		return TryGetValue(this, treePath, out value);
	}

	public override EntryFlags TryGetValue(ITreePath treePath, out short value)
	{
		return TryGetValue(this, treePath, out value);
	}

	public override EntryFlags TryGetValue(ITreePath treePath, out ushort value)
	{
		return TryGetValue(this, treePath, out value);
	}

	public override EntryFlags TryGetValue(ITreePath treePath, out int value)
	{
		return TryGetValue(this, treePath, out value);
	}

	public override EntryFlags TryGetValue(ITreePath treePath, out uint value)
	{
		return TryGetValue(this, treePath, out value);
	}

	public override EntryFlags TryGetValue(ITreePath treePath, out double value)
	{
		return TryGetValue(this, treePath, out value);
	}

	public override EntryFlags TryGetValue(ITreePath treePath, out Color value)
	{
		return TryGetValue(this, treePath, out value);
	}

	public override object RetrieveValue(ITreePath treePath)
	{
		return RetrieveValue(this, treePath);
	}

	public override ValueToken RetrieveValueToken(ITreePath treePath)
	{
		return RetrieveValueToken(this, treePath);
	}

	public override FormulaToken RetrieveToken(ITreePath treePath)
	{
		return RetrieveToken(this, treePath);
	}

	public override FormulaBase RetrieveFormula(ITreePath treePath)
	{
		FormulaBase formulaBase = RetrieveLocalFormula(treePath);
		if (formulaBase != null)
		{
			if (!Entry.IsEmptyFormula(formulaBase))
			{
				return formulaBase;
			}
			return null;
		}
		VirtualValueTree prototypeTree = GetPrototypeTree(treePath);
		if (prototypeTree != null)
		{
			return prototypeTree.RetrieveFormula(treePath);
		}
		return GetMetaTree().RetrieveFormula(treePath);
	}

	public override PropertyRefCollection RetrieveDependents(ITreePath treePath)
	{
		PropertyRefCollection propertyRefCollection = RetrieveLocalDependents(treePath);
		if (propertyRefCollection != null)
		{
			return propertyRefCollection;
		}
		VirtualValueTree prototypeTree = GetPrototypeTree(treePath);
		if (prototypeTree != null)
		{
			propertyRefCollection = prototypeTree.RetrieveDependents(treePath);
			if (propertyRefCollection != null)
			{
				propertyRefCollection = propertyRefCollection.Clone();
				ResolveTreeRefs(propertyRefCollection);
				return propertyRefCollection;
			}
		}
		return null;
	}

	public override void SetValue(ITreePath treePath, object value)
	{
		SetValue(treePath, value, allowChaining: true);
	}

	public void SetValue(ITreePath treePath, object value, bool allowChaining)
	{
		if (HasFlags(ValueTreeFlags.Frozen))
		{
			return;
		}
		FormulaToken formulaToken = TokenFactory.TokenFromValue(value);
		PositionTreePath resolvedTreePath;
		EntrySlot[] array = RetrieveEntryTrail(treePath, out resolvedTreePath);
		checked
		{
			EntrySlot entrySlot = array[treePath.Length - 1];
			if (!formulaToken.IsError())
			{
				formulaToken = entrySlot.Entry.OwnerProperty.DefaultToken.CoerceValueToken((ValueToken)formulaToken, new EntryContext((VObject)this, resolvedTreePath));
				if (formulaToken.TokenType == TokenType.Variant)
				{
					formulaToken = ((VariantToken)(object)formulaToken).ValueToken;
				}
			}
			if (entrySlot.Entry.Token.Equals(formulaToken) || SetValueDelegate(entrySlot, treePath, formulaToken, allowChaining))
			{
				return;
			}
			SetValue(entrySlot, resolvedTreePath, formulaToken);
			VirtualEntry source = new VirtualEntry(this, resolvedTreePath);
			Predicate<Entry> predicate = (Entry entry) => entry.Dependents != null;
			for (int num = 0; num < array.Length; num++)
			{
				EntrySlot entrySlot2 = RetrieveEntrySlot(array[num], resolvedTreePath.Trim(num + 1), predicate);
				if (!entrySlot2.IsEmpty)
				{
					PropertyRefCollection propertyRefCollection = entrySlot2.Entry.Dependents;
					if (!IsLocal(entrySlot2))
					{
						propertyRefCollection = propertyRefCollection.Clone();
						ResolveTreeRefs(propertyRefCollection);
					}
					NotifyValueChanged(source, propertyRefCollection);
				}
			}
		}
	}

	public override void SetFormula(ITreePath treePath, FormulaBase formula)
	{
		PositionTreePath resolvedTreePath;
		EntrySlot[] array = RetrieveEntryTrail(treePath, out resolvedTreePath);
		EntrySlot entrySlot = array[checked(treePath.Length - 1)];
		Predicate<Entry> predicate = (Entry entry2) => entry2.Formula != null;
		EntrySlot entrySlot2 = RetrieveEntrySlot(entrySlot, resolvedTreePath, predicate);
		FormulaBase currentFormula = ((!entrySlot2.IsEmpty) ? entrySlot2.Entry.Formula : null);
		Entry entry = ((!IsLocal(entrySlot)) ? EnsureLocalEntry(resolvedTreePath, array) : entrySlot.Entry);
		entry.Formula = formula;
		PropertyRef propertyRef = new PropertyRef(TreeRef, resolvedTreePath);
		UpdateDependents(propertyRef, currentFormula, formula);
	}

	public override bool InsertDependent(ITreePath treePath, PropertyRef dependent)
	{
		if (treePath.Length == 0)
		{
			EnsureRoot();
			return base.RootEntry.InsertDependent(dependent);
		}
		PositionTreePath resolvedTreePath;
		EntrySlot[] array = RetrieveEntryTrail(treePath, out resolvedTreePath);
		EntrySlot entrySlot = array[checked(treePath.Length - 1)];
		Predicate<Entry> predicate = (Entry entry2) => entry2.Dependents != null;
		EntrySlot entrySlot2 = RetrieveEntrySlot(entrySlot, resolvedTreePath, predicate);
		if (IsLocal(entrySlot2))
		{
			return entrySlot2.Entry.InsertDependent(dependent);
		}
		PropertyRefCollection dependents;
		if (!entrySlot2.IsEmpty)
		{
			dependents = entrySlot2.Entry.Dependents;
			if (dependents.Contains(dependent))
			{
				return false;
			}
			dependents = dependents.Clone();
			ResolveTreeRefs(dependents);
			dependents.Insert(dependent);
		}
		else
		{
			dependents = new PropertyRefCollection(dependent);
		}
		Entry entry = ((!IsLocal(entrySlot)) ? EnsureLocalEntry(resolvedTreePath, array) : entrySlot.Entry);
		entry.Dependents = dependents;
		return true;
	}

	public override bool RemoveDependent(ITreePath treePath, PropertyRef dependent)
	{
		if (treePath.Length == 0)
		{
			EnsureRoot();
			return base.RootEntry.InsertDependent(dependent);
		}
		PositionTreePath resolvedTreePath;
		EntrySlot[] array = RetrieveEntryTrail(treePath, out resolvedTreePath);
		EntrySlot entrySlot = array[checked(treePath.Length - 1)];
		Predicate<Entry> predicate = (Entry entry2) => entry2.Dependents != null;
		EntrySlot entrySlot2 = RetrieveEntrySlot(entrySlot, resolvedTreePath, predicate);
		if (IsLocal(entrySlot2))
		{
			return entrySlot2.Entry.RemoveDependent(dependent);
		}
		PropertyRefCollection dependents;
		if (!entrySlot2.IsEmpty)
		{
			dependents = entrySlot2.Entry.Dependents;
			if (!dependents.Contains(dependent))
			{
				return false;
			}
			dependents = dependents.Clone();
			ResolveTreeRefs(dependents);
			dependents.Remove(dependent);
		}
		else
		{
			dependents = new PropertyRefCollection(dependent);
		}
		Entry entry = ((!IsLocal(entrySlot)) ? EnsureLocalEntry(resolvedTreePath, array) : entrySlot.Entry);
		entry.Dependents = dependents;
		return true;
	}

	public abstract VirtualValueTree GetPrototypeTree(ITreePath treePath);

	public abstract ValueTree GetMetaTree();

	public abstract ValueToken ComputeThemedValue(ITreePath treePath);

	public abstract VirtualValueTree GetVirtualTree(TreeRef treeRef);

	public virtual bool ResolveTreeRef(ref TreeRef treeRef)
	{
		return false;
	}

	public virtual void ResolveTreeRefs(PropertyRefCollection dependents)
	{
	}

	public abstract void NotifyValueChanged(VirtualEntry source, PropertyRefCollection dependents);

	private void SetValue(EntrySlot entrySlot, ITreePath treePath, FormulaToken token)
	{
		PositionTreePath resolvedTreePath;
		EntrySlot[] entryTrail = RetrieveEntryTrail(treePath, out resolvedTreePath);
		Entry entry = ((!IsLocal(entrySlot)) ? EnsureLocalEntry(resolvedTreePath, entryTrail) : entrySlot.Entry);
		EntryContext current = EntryContext.Current;
		try
		{
			EntryContext.Current = new EntryContext((VObject)this, resolvedTreePath);
			entry.Token = token;
		}
		finally
		{
			EntryContext.Current = current;
		}
	}

	private void IterateLeafEntries(ValueNode valueNode, PositionTreePath treePath, Action<Entry, VirtualEntry> action)
	{
		int num = valueNode.PrimitiveGetEntryGroupCount();
		checked
		{
			for (int i = 0; i < num; i++)
			{
				int num2 = valueNode.PrimitiveGetEntryCount(i);
				for (int j = 0; j < num2; j++)
				{
					Position position = new Position(i, j);
					Entry entry = valueNode.PrimitiveGetEntry(position);
					if (entry == null)
					{
						continue;
					}
					object value = entry.Value;
					if (!Entry.IsMissingValue(value))
					{
						if (entry.OwnerProperty.IsSimple)
						{
							action(entry, new VirtualEntry(this, treePath.Append(position)));
						}
						else
						{
							IterateLeafEntries((ValueNode)value, treePath.Append(position), action);
						}
					}
				}
			}
		}
	}

	private static int IterateEntries(VirtualValueTree instance, ITreePath treePath, Action<int, Position, ValueTree, Entry> action)
	{
		int num = ValueTree.IterateEntries(instance, treePath, action);
		if (num == treePath.Length)
		{
			return treePath.Length;
		}
		VirtualValueTree prototypeTree = instance.GetPrototypeTree(treePath);
		if (prototypeTree != null)
		{
			return IterateEntries(prototypeTree, treePath, action);
		}
		return instance.GetMetaTree().IterateEntries(treePath, action);
	}

	private static EntrySlot RetrieveFirstEntrySlot(VirtualValueTree instance, ITreePath treePath, Predicate<Entry> predicate)
	{
		EntrySlot firstEntrySlot = EntrySlot.Empty;
		Action<int, Position, ValueTree, Entry> action = delegate(int index, Position position, ValueTree owner, Entry entry)
		{
			if (predicate == null || predicate(entry))
			{
				ref EntrySlot reference = ref firstEntrySlot;
				reference = new EntrySlot(owner, entry);
			}
		};
		if (IterateEntries(instance, treePath, action) == treePath.Length)
		{
			return firstEntrySlot;
		}
		return EntrySlot.Empty;
	}

	private static EntrySlot RetrieveNextEntrySlot(VirtualValueTree instance, ITreePath treePath, Predicate<Entry> predicate)
	{
		VirtualValueTree prototypeTree = instance.GetPrototypeTree(treePath);
		if (prototypeTree != null)
		{
			return RetrieveFirstEntrySlot(prototypeTree, treePath, predicate);
		}
		ValueTree metaTree = instance.GetMetaTree();
		Entry entry = metaTree.RetrieveEntry(treePath, predicate);
		if (entry != null)
		{
			return new EntrySlot(metaTree, entry);
		}
		return EntrySlot.Empty;
	}

	private static EntrySlot RetrieveEntrySlot(EntrySlot currentSlot, ITreePath treePath, Predicate<Entry> predicate)
	{
		if (predicate == null || predicate(currentSlot.Entry))
		{
			return currentSlot;
		}
		if (currentSlot.OwnerTree is VirtualValueTree instance)
		{
			return RetrieveNextEntrySlot(instance, treePath, predicate);
		}
		return EntrySlot.Empty;
	}

	private EntryFlags TryGetValue(VirtualValueTree originTree, ITreePath treePath, out bool value)
	{
		switch (TryGetLocalValue(treePath, out value))
		{
		case EntryFlags.Themed:
		{
			ValueToken valueToken = originTree.ComputeThemedValue(treePath);
			value = (bool)valueToken.GetTokenValue(EntryContext.Empty);
			return EntryFlags.Value;
		}
		case EntryFlags.Value:
			return EntryFlags.Value;
		default:
			throw new InvalidOperationException();
		case EntryFlags.Empty:
			return GetPrototypeTree(treePath)?.TryGetValue(originTree, treePath, out value) ?? GetMetaTree().TryGetValue(treePath, out value);
		}
	}

	private EntryFlags TryGetValue(VirtualValueTree originTree, ITreePath treePath, out byte value)
	{
		switch (TryGetLocalValue(treePath, out value))
		{
		case EntryFlags.Themed:
		{
			ValueToken valueToken = originTree.ComputeThemedValue(treePath);
			value = (byte)valueToken.GetTokenValue(EntryContext.Empty);
			return EntryFlags.Value;
		}
		case EntryFlags.Value:
			return EntryFlags.Value;
		default:
			throw new InvalidOperationException();
		case EntryFlags.Empty:
			return GetPrototypeTree(treePath)?.TryGetValue(originTree, treePath, out value) ?? GetMetaTree().TryGetValue(treePath, out value);
		}
	}

	private EntryFlags TryGetValue(VirtualValueTree originTree, ITreePath treePath, out short value)
	{
		switch (TryGetLocalValue(treePath, out value))
		{
		case EntryFlags.Themed:
		{
			ValueToken valueToken = originTree.ComputeThemedValue(treePath);
			value = (short)valueToken.GetTokenValue(EntryContext.Empty);
			return EntryFlags.Value;
		}
		case EntryFlags.Value:
			return EntryFlags.Value;
		default:
			throw new InvalidOperationException();
		case EntryFlags.Empty:
			return GetPrototypeTree(treePath)?.TryGetValue(originTree, treePath, out value) ?? GetMetaTree().TryGetValue(treePath, out value);
		}
	}

	private EntryFlags TryGetValue(VirtualValueTree originTree, ITreePath treePath, out ushort value)
	{
		switch (TryGetLocalValue(treePath, out value))
		{
		case EntryFlags.Themed:
		{
			ValueToken valueToken = originTree.ComputeThemedValue(treePath);
			value = (ushort)valueToken.GetTokenValue(EntryContext.Empty);
			return EntryFlags.Value;
		}
		case EntryFlags.Value:
			return EntryFlags.Value;
		default:
			throw new InvalidOperationException();
		case EntryFlags.Empty:
			return GetPrototypeTree(treePath)?.TryGetValue(originTree, treePath, out value) ?? GetMetaTree().TryGetValue(treePath, out value);
		}
	}

	private EntryFlags TryGetValue(VirtualValueTree originTree, ITreePath treePath, out int value)
	{
		switch (TryGetLocalValue(treePath, out value))
		{
		case EntryFlags.Themed:
		{
			ValueToken valueToken = originTree.ComputeThemedValue(treePath);
			value = (int)valueToken.GetTokenValue(EntryContext.Empty);
			return EntryFlags.Value;
		}
		case EntryFlags.Value:
			return EntryFlags.Value;
		default:
			throw new InvalidOperationException();
		case EntryFlags.Empty:
			return GetPrototypeTree(treePath)?.TryGetValue(originTree, treePath, out value) ?? GetMetaTree().TryGetValue(treePath, out value);
		}
	}

	private EntryFlags TryGetValue(VirtualValueTree originTree, ITreePath treePath, out uint value)
	{
		switch (TryGetLocalValue(treePath, out value))
		{
		case EntryFlags.Themed:
		{
			ValueToken valueToken = originTree.ComputeThemedValue(treePath);
			value = (uint)valueToken.GetTokenValue(EntryContext.Empty);
			return EntryFlags.Value;
		}
		case EntryFlags.Value:
			return EntryFlags.Value;
		default:
			throw new InvalidOperationException();
		case EntryFlags.Empty:
			return GetPrototypeTree(treePath)?.TryGetValue(originTree, treePath, out value) ?? GetMetaTree().TryGetValue(treePath, out value);
		}
	}

	private EntryFlags TryGetValue(VirtualValueTree originTree, ITreePath treePath, out double value)
	{
		switch (TryGetLocalValue(treePath, out value))
		{
		case EntryFlags.Themed:
		{
			ValueToken valueToken = originTree.ComputeThemedValue(treePath);
			value = (double)valueToken.GetTokenValue(EntryContext.Empty);
			return EntryFlags.Value;
		}
		case EntryFlags.Value:
			return EntryFlags.Value;
		default:
			throw new InvalidOperationException();
		case EntryFlags.Empty:
			return GetPrototypeTree(treePath)?.TryGetValue(originTree, treePath, out value) ?? GetMetaTree().TryGetValue(treePath, out value);
		}
	}

	private EntryFlags TryGetValue(VirtualValueTree originTree, ITreePath treePath, out Color value)
	{
		switch (TryGetLocalValue(treePath, out value))
		{
		case EntryFlags.Themed:
		{
			ValueToken valueToken = originTree.ComputeThemedValue(treePath);
			value = (Color)valueToken.GetTokenValue(EntryContext.Empty);
			return EntryFlags.Value;
		}
		case EntryFlags.Value:
			return EntryFlags.Value;
		default:
			throw new InvalidOperationException();
		case EntryFlags.Empty:
			return GetPrototypeTree(treePath)?.TryGetValue(originTree, treePath, out value) ?? GetMetaTree().TryGetValue(treePath, out value);
		}
	}

	private object RetrieveValue(VirtualValueTree originTree, ITreePath treePath)
	{
		object obj = RetrieveLocalValue(treePath);
		if (!Entry.IsEmptyValue(obj))
		{
			if (!Entry.IsThemedValue(obj))
			{
				return obj;
			}
			ValueToken valueToken = originTree.ComputeThemedValue(treePath);
			return valueToken.GetTokenValue(EntryContext.Empty);
		}
		VirtualValueTree prototypeTree = GetPrototypeTree(treePath);
		if (prototypeTree != null)
		{
			return prototypeTree.RetrieveValue(originTree, treePath);
		}
		return GetMetaTree().RetrieveValue(treePath);
	}

	private ValueToken RetrieveValueToken(VirtualValueTree originTree, ITreePath treePath)
	{
		Entry entry = RetrieveLocalEntry(treePath);
		if (entry != null)
		{
			object value = entry.Value;
			if (!Entry.IsThemedValue(value))
			{
				return entry.ValueToken;
			}
			return originTree.ComputeThemedValue(treePath);
		}
		VirtualValueTree prototypeTree = GetPrototypeTree(treePath);
		if (prototypeTree != null)
		{
			return prototypeTree.RetrieveValueToken(originTree, treePath);
		}
		return GetMetaTree().RetrieveValueToken(treePath);
	}

	private FormulaToken RetrieveToken(VirtualValueTree originTree, ITreePath treePath)
	{
		Entry entry = RetrieveLocalEntry(treePath);
		if (entry != null)
		{
			object value = entry.Value;
			if (!Entry.IsThemedValue(value))
			{
				return entry.Token;
			}
			return originTree.ComputeThemedValue(treePath);
		}
		VirtualValueTree prototypeTree = GetPrototypeTree(treePath);
		if (prototypeTree != null)
		{
			return prototypeTree.RetrieveValueToken(originTree, treePath);
		}
		return GetMetaTree().RetrieveValueToken(treePath);
	}

	private bool IsLocal(EntrySlot entrySlot)
	{
		return object.ReferenceEquals(entrySlot.OwnerTree, this);
	}

	private EntrySlot[] RetrieveEntryTrail(ITreePath treePath, out PositionTreePath resolvedTreePath)
	{
		EntrySlot[] entryTrail = new EntrySlot[treePath.Length];
		PositionTreePath positionTreePath = default(PositionTreePath);
		ref PositionTreePath reference = ref positionTreePath;
		reference = new PositionTreePath(treePath.Length);
		Action<int, Position, ValueTree, Entry> action = delegate(int index, Position position, ValueTree owner, Entry entry)
		{
			if (entryTrail[index].IsEmpty)
			{
				ref EntrySlot reference2 = ref entryTrail[index];
				reference2 = new EntrySlot(owner, entry);
				positionTreePath[index] = position;
			}
		};
		if (IterateEntries(this, treePath, action) != treePath.Length)
		{
			throw new ArgumentException(null, "treePath");
		}
		resolvedTreePath = positionTreePath;
		return entryTrail;
	}

	private Entry EnsureLocalEntry(ITreePath treePath, EntrySlot[] entryTrail)
	{
		checked
		{
			int num = treePath.Length - 1;
			ValueNode node = EnsureRoot();
			for (int i = 0; i < num; i++)
			{
				node = ((!(entryTrail[i].Entry.Value is ValueNode valueNode)) ? node.EnsureNodeById(treePath[i]) : node.EnsureNodeById(treePath[i], valueNode.GetMetaType().TypeId, valueNode.NodeName));
			}
			object entryId = treePath[num];
			node.SetValueById(entryId, entryTrail[num].Entry.ValueToken);
			return node.GetEntryById(entryId);
		}
	}

	private void UpdateDependents(PropertyRef propertyRef, FormulaBase currentFormula, FormulaBase formula)
	{
		List<PropertyRef> deleteSet = new List<PropertyRef>();
		List<PropertyRef> insertSet = new List<PropertyRef>();
		Action<PropertyRef> action = delegate(PropertyRef dependent)
		{
			deleteSet.Add(dependent);
		};
		Action<PropertyRef> action2 = delegate(PropertyRef dependent)
		{
			if (deleteSet.Contains(dependent))
			{
				deleteSet.Remove(dependent);
			}
			else
			{
				insertSet.Add(dependent);
			}
		};
		VObject vobject = this as VObject;
		currentFormula?.IteratePredecessors(action, new EntryContext(vobject));
		formula?.IteratePredecessors(action2, new EntryContext(vobject));
		foreach (PropertyRef item in deleteSet)
		{
			if (item.TreeRef.IsEmpty)
			{
				RemoveDependent(item.TreePath, new PropertyRef(TreeRef.Empty, propertyRef.TreePath));
				continue;
			}
			VirtualValueTree virtualTree = GetVirtualTree(item.TreeRef);
			virtualTree.RemoveDependent(item.TreePath, propertyRef);
		}
		foreach (PropertyRef item2 in insertSet)
		{
			if (item2.TreeRef.IsEmpty)
			{
				InsertDependent(item2.TreePath, new PropertyRef(TreeRef.Empty, propertyRef.TreePath));
				continue;
			}
			VirtualValueTree virtualTree = GetVirtualTree(item2.TreeRef);
			virtualTree.InsertDependent(item2.TreePath, propertyRef);
		}
	}

	private bool SetValueDelegate(EntrySlot entrySlot, ITreePath treePath, FormulaToken token, bool allowChaining)
	{
		Predicate<Entry> predicate = (Entry entry) => entry.Formula != null;
		entrySlot = RetrieveEntrySlot(entrySlot, treePath, predicate);
		FormulaBase formulaBase = ((!entrySlot.IsEmpty) ? entrySlot.Entry.Formula : null);
		checked
		{
			if (formulaBase != null)
			{
				FormulaType formulaType = formulaBase.FormulaType;
				VObject vobject = this as VObject;
				if ((short)(formulaType & FormulaType.Guard) != 0)
				{
					return true;
				}
				if ((short)(formulaType & FormulaType.OuterBound) != 0)
				{
					if (!allowChaining)
					{
						return false;
					}
					FormulaToken formulaToken = Numeric.FromToken((TString)(object)token, new EntryContext(vobject, (PositionTreePath)(object)treePath, ContextFlag.RefreshContext));
					if (!formulaToken.IsNumber())
					{
						return true;
					}
					BufferPosition position = FormulaBuffer.FirstTokenPosition;
					int byteCount = formulaBase.Buffer.ByteCount;
					while (position.ByteOffset < byteCount)
					{
						BufferPosition position2 = position;
						token = formulaBase.Buffer.GetTokenMoveNext(ref position);
						if (token.TokenType == TokenType.Label)
						{
							formulaBase.ReplaceTokensLeft(position2, (ISerializableToken)formulaToken);
							break;
						}
					}
					FormulaToken value = formulaBase.Evaluate(new EntryContext(vobject, (PositionTreePath)(object)treePath, ContextFlag.RefreshContext));
					SetValue(treePath, value, allowChaining: false);
					return true;
				}
				if ((short)(formulaType & FormulaType.SetAtRef) != 0)
				{
					if (!allowChaining)
					{
						return false;
					}
					SetValue(entrySlot, treePath, token);
					FormulaToken value2 = formulaBase.Evaluate(new EntryContext(vobject, (PositionTreePath)(object)treePath, ContextFlag.RefreshContext));
					SetValue(treePath, value2, allowChaining: false);
					return true;
				}
				if ((short)(formulaType & FormulaType.SetAtRefMultiArgs) != 0)
				{
					return true;
				}
				if ((short)(formulaType & FormulaType.InnerBound) != 0)
				{
					if (allowChaining)
					{
						SetFormula(treePath, null);
					}
					return false;
				}
			}
			return false;
		}
	}
}
