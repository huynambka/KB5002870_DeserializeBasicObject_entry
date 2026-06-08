using System;
using System.ComponentModel;

namespace Microsoft.Office.Visio.Server.Model;

internal abstract class ValueTree
{
	private CompositeEntry rootEntry;

	private ValueTreeFlags flags;

	[Browsable(false)]
	public abstract TreeRef TreeRef { get; }

	[Browsable(false)]
	public abstract MetaType MetaType { get; }

	[Browsable(false)]
	public CompositeEntry RootEntry
	{
		get
		{
			return rootEntry;
		}
		internal set
		{
			if (value == null)
			{
				throw new ArgumentException(null, "value");
			}
			rootEntry = value;
		}
	}

	public virtual ValueNode EnsureRoot()
	{
		if (rootEntry == null)
		{
			rootEntry = new CompositeEntry(MetaType);
		}
		return rootEntry.ValueNode;
	}

	public virtual bool TryResolvePath(TreePath treePath, out PositionTreePath resolvedTreePath)
	{
		if (treePath.Length == 0)
		{
			resolvedTreePath = PositionTreePath.Empty;
			return true;
		}
		PositionTreePath positionTreePath = default(PositionTreePath);
		ref PositionTreePath reference = ref positionTreePath;
		reference = new PositionTreePath(treePath.Length);
		Action<int, Position, ValueTree, Entry> action = delegate(int index, Position position, ValueTree ownerTree, Entry entry)
		{
			positionTreePath[index] = position;
		};
		if (IterateEntries(treePath, action) == treePath.Length)
		{
			resolvedTreePath = positionTreePath;
			return true;
		}
		resolvedTreePath = PositionTreePath.Empty;
		return false;
	}

	public virtual int IterateEntries(ITreePath treePath, Action<int, Position, ValueTree, Entry> action)
	{
		return IterateEntries(this, treePath, action);
	}

	public virtual int CountEntries(ITreePath treePath, int group)
	{
		Entry entry = RetrieveEntry(this, treePath);
		if (entry != null && entry.Value is ValueNode node)
		{
			return node.GetEntryCount(group);
		}
		return 0;
	}

	public virtual Entry RetrieveEntry(ITreePath treePath, Predicate<Entry> predicate = null)
	{
		return RetrieveEntry(this, treePath, predicate);
	}

	public virtual Position ResolveName(ITreePath treePath, string name)
	{
		Entry entry = RetrieveEntry(this, treePath);
		if (entry != null && entry.Value is ValueNode valueNode && valueNode.TryResolveName(name, out var position))
		{
			return position;
		}
		return Position.Invalid;
	}

	public virtual EntryFlags TryGetValue(ITreePath treePath, out bool value)
	{
		Entry entry = RetrieveEntry(this, treePath);
		if (entry != null)
		{
			return entry.TryGetValue(out value);
		}
		value = false;
		return EntryFlags.Empty;
	}

	public virtual EntryFlags TryGetValue(ITreePath treePath, out byte value)
	{
		Entry entry = RetrieveEntry(this, treePath);
		if (entry != null)
		{
			return entry.TryGetValue(out value);
		}
		value = 0;
		return EntryFlags.Empty;
	}

	public virtual EntryFlags TryGetValue(ITreePath treePath, out short value)
	{
		Entry entry = RetrieveEntry(this, treePath);
		if (entry != null)
		{
			return entry.TryGetValue(out value);
		}
		value = 0;
		return EntryFlags.Empty;
	}

	public virtual EntryFlags TryGetValue(ITreePath treePath, out ushort value)
	{
		Entry entry = RetrieveEntry(this, treePath);
		if (entry != null)
		{
			return entry.TryGetValue(out value);
		}
		value = 0;
		return EntryFlags.Empty;
	}

	public virtual EntryFlags TryGetValue(ITreePath treePath, out int value)
	{
		Entry entry = RetrieveEntry(this, treePath);
		if (entry != null)
		{
			return entry.TryGetValue(out value);
		}
		value = 0;
		return EntryFlags.Empty;
	}

	public virtual EntryFlags TryGetValue(ITreePath treePath, out uint value)
	{
		Entry entry = RetrieveEntry(this, treePath);
		if (entry != null)
		{
			return entry.TryGetValue(out value);
		}
		value = 0u;
		return EntryFlags.Empty;
	}

	public virtual EntryFlags TryGetValue(ITreePath treePath, out double value)
	{
		Entry entry = RetrieveEntry(this, treePath);
		if (entry != null)
		{
			return entry.TryGetValue(out value);
		}
		value = 0.0;
		return EntryFlags.Empty;
	}

	public virtual EntryFlags TryGetValue(ITreePath treePath, out Color value)
	{
		Entry entry = RetrieveEntry(this, treePath);
		if (entry != null)
		{
			return entry.TryGetValue(out value);
		}
		value = Color.Empty;
		return EntryFlags.Empty;
	}

	public virtual object RetrieveValue(ITreePath treePath)
	{
		Entry entry = RetrieveEntry(this, treePath);
		if (entry != null)
		{
			return entry.Value;
		}
		return EmptyValue.Instance;
	}

	public virtual Entry RetrieveLocalEntry(ITreePath treePath, Predicate<Entry> predicate = null)
	{
		return RetrieveEntry(this, treePath);
	}

	public virtual ValueToken RetrieveValueToken(ITreePath treePath)
	{
		Entry entry = RetrieveEntry(this, treePath);
		if (entry != null)
		{
			object value = entry.Value;
			if (!Entry.IsSpecialValue(value))
			{
				return entry.ValueToken;
			}
		}
		return null;
	}

	public virtual FormulaToken RetrieveToken(ITreePath treePath)
	{
		Entry entry = RetrieveEntry(this, treePath);
		if (entry != null)
		{
			object value = entry.Value;
			if (!Entry.IsSpecialValue(value))
			{
				return entry.Token;
			}
		}
		return null;
	}

	public virtual FormulaBase RetrieveFormula(ITreePath treePath)
	{
		return RetrieveEntry(this, treePath)?.Formula;
	}

	public virtual PropertyRefCollection RetrieveDependents(ITreePath treePath)
	{
		return RetrieveEntry(this, treePath)?.Dependents;
	}

	public virtual bool InsertDependent(ITreePath treePath, PropertyRef dependent)
	{
		throw new InvalidOperationException();
	}

	public virtual bool RemoveDependent(ITreePath treePath, PropertyRef dependent)
	{
		throw new InvalidOperationException();
	}

	public virtual void SetToken(ITreePath treePath, FormulaToken token)
	{
		throw new InvalidOperationException();
	}

	public virtual void SetValue(ITreePath treePath, object value)
	{
		throw new InvalidOperationException();
	}

	public virtual void SetValue(ITreePath treePath, FormulaToken token)
	{
		throw new InvalidOperationException();
	}

	public virtual void SetFormula(ITreePath treePath, FormulaBase formula)
	{
		throw new InvalidOperationException();
	}

	internal static int IterateEntries(ValueTree instance, ITreePath treePath, Action<int, Position, ValueTree, Entry> action)
	{
		if (treePath.Length == 0)
		{
			return 0;
		}
		if (instance.RootEntry == null)
		{
			return 0;
		}
		ValueNode valueNode = instance.RootEntry.ValueNode;
		if (!valueNode.TryResolveEntryId(treePath[0], out var position))
		{
			return 0;
		}
		Entry entry = valueNode.PrimitiveGetEntry(position);
		if (entry == null)
		{
			return 0;
		}
		action(0, position, instance, entry);
		if (treePath.Length == 1)
		{
			return 1;
		}
		if (!(entry.Value is ValueNode valueNode2))
		{
			return 1;
		}
		if (!valueNode2.TryResolveEntryId(treePath[1], out position))
		{
			return 1;
		}
		entry = valueNode2.PrimitiveGetEntry(position);
		if (entry == null)
		{
			return 1;
		}
		action(1, position, instance, entry);
		if (treePath.Length == 2)
		{
			return 2;
		}
		if (!(entry.Value is ValueNode valueNode3))
		{
			return 2;
		}
		if (!valueNode3.TryResolveEntryId(treePath[2], out position))
		{
			return 2;
		}
		entry = valueNode3.PrimitiveGetEntry(position);
		if (entry == null)
		{
			return 2;
		}
		action(2, position, instance, entry);
		if (treePath.Length == 3)
		{
			return 3;
		}
		throw new ArgumentException(null, "treePath");
	}

	private static Entry RetrieveEntry(ValueTree instance, ITreePath treePath, Predicate<Entry> predicate = null)
	{
		Entry targetEntry = instance.RootEntry;
		Action<int, Position, ValueTree, Entry> action = delegate(int index, Position position, ValueTree ownerTree, Entry entry)
		{
			if (predicate == null || predicate(entry))
			{
				targetEntry = entry;
			}
		};
		if (instance.IterateEntries(treePath, action) != treePath.Length)
		{
			return null;
		}
		return targetEntry;
	}

	internal bool HasFlags(ValueTreeFlags valueTreeFlags)
	{
		return (uint)checked((byte)unchecked((int)(flags & valueTreeFlags))) == (uint)valueTreeFlags;
	}

	internal void SetFlags(ValueTreeFlags valueTreeFlags)
	{
		flags = (ValueTreeFlags)checked((byte)unchecked((int)(flags | valueTreeFlags)));
	}
}
