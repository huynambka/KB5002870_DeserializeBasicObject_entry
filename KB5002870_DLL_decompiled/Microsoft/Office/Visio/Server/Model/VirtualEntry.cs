using System;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class VirtualEntry : Entry, IVirtualEntry
{
	private readonly ValueTree valueTree;

	private readonly ITreePath treePath;

	public ValueTree ValueTree => valueTree;

	public ITreePath TreePath => treePath;

	public Entry Entry => valueTree.RetrieveEntry(treePath);

	public override MetaProperty OwnerProperty
	{
		get
		{
			throw new InvalidOperationException();
		}
	}

	public override FormulaToken Token
	{
		get
		{
			return valueTree.RetrieveToken(treePath);
		}
		set
		{
			valueTree.SetToken(treePath, value);
		}
	}

	public override ValueToken ValueToken => valueTree.RetrieveValueToken(treePath);

	public override object Value
	{
		get
		{
			return valueTree.RetrieveValue(treePath);
		}
		set
		{
			valueTree.SetValue(treePath, value);
		}
	}

	public override FormulaBase Formula
	{
		get
		{
			return valueTree.RetrieveFormula(treePath);
		}
		set
		{
			valueTree.SetFormula(treePath, value);
		}
	}

	public override ErrorCode ErrorCode
	{
		get
		{
			throw new InvalidOperationException();
		}
		set
		{
			throw new InvalidOperationException();
		}
	}

	public override PropertyRefCollection Dependents
	{
		get
		{
			return valueTree.RetrieveDependents(treePath);
		}
		internal set
		{
			throw new InvalidOperationException();
		}
	}

	internal VirtualEntry(ValueTree valueTree, ITreePath treePath)
	{
		this.valueTree = valueTree;
		this.treePath = treePath;
	}

	public override EntryFlags TryGetValue(out bool value)
	{
		return valueTree.TryGetValue(treePath, out value);
	}

	public override EntryFlags TryGetValue(out byte value)
	{
		return valueTree.TryGetValue(treePath, out value);
	}

	public override EntryFlags TryGetValue(out short value)
	{
		return valueTree.TryGetValue(treePath, out value);
	}

	public override EntryFlags TryGetValue(out ushort value)
	{
		return valueTree.TryGetValue(treePath, out value);
	}

	public override EntryFlags TryGetValue(out int value)
	{
		return valueTree.TryGetValue(treePath, out value);
	}

	public override EntryFlags TryGetValue(out uint value)
	{
		return valueTree.TryGetValue(treePath, out value);
	}

	public override EntryFlags TryGetValue(out double value)
	{
		return valueTree.TryGetValue(treePath, out value);
	}

	public override EntryFlags TryGetValue(out Color value)
	{
		return valueTree.TryGetValue(treePath, out value);
	}

	public override bool InsertDependent(PropertyRef dependent)
	{
		return valueTree.InsertDependent(treePath, dependent);
	}

	public override bool RemoveDependent(PropertyRef dependent)
	{
		return valueTree.RemoveDependent(treePath, dependent);
	}

	public override Entry Clone()
	{
		throw new InvalidOperationException();
	}

	public override Position ResolveName(string nameToResolve)
	{
		return valueTree.ResolveName(treePath, nameToResolve);
	}

	public override int CountEntries(int group)
	{
		return valueTree.CountEntries(treePath, group);
	}

	public override Entry GetEntryAtPosition(Position entryPosition)
	{
		ITreePath treePath = this.treePath.Append(entryPosition);
		return new VirtualEntry(valueTree, treePath);
	}

	public override Entry GetEntryByName(string entryName)
	{
		Position position = ResolveName(entryName);
		if (Position.IsValid(position))
		{
			ITreePath treePath = this.treePath.Append(position);
			return new VirtualEntry(valueTree, treePath);
		}
		return null;
	}

	public override EntryFlags TryGetValueAtPosition(Position valuePosition, out bool value)
	{
		return valueTree.TryGetValue(treePath.Append(valuePosition), out value);
	}

	public override EntryFlags TryGetValueAtPosition(Position valuePosition, out byte value)
	{
		return valueTree.TryGetValue(treePath.Append(valuePosition), out value);
	}

	public override EntryFlags TryGetValueAtPosition(Position valuePosition, out short value)
	{
		return valueTree.TryGetValue(treePath.Append(valuePosition), out value);
	}

	public override EntryFlags TryGetValueAtPosition(Position valuePosition, out ushort value)
	{
		return valueTree.TryGetValue(treePath.Append(valuePosition), out value);
	}

	public override EntryFlags TryGetValueAtPosition(Position valuePosition, out int value)
	{
		return valueTree.TryGetValue(treePath.Append(valuePosition), out value);
	}

	public override EntryFlags TryGetValueAtPosition(Position valuePosition, out uint value)
	{
		return valueTree.TryGetValue(treePath.Append(valuePosition), out value);
	}

	public override EntryFlags TryGetValueAtPosition(Position valuePosition, out double value)
	{
		return valueTree.TryGetValue(treePath.Append(valuePosition), out value);
	}

	public override EntryFlags TryGetValueAtPosition(Position valuePosition, out Color value)
	{
		return valueTree.TryGetValue(treePath.Append(valuePosition), out value);
	}

	public override object GetValueAtPosition(Position valuePosition)
	{
		ITreePath treePath = this.treePath.Append(valuePosition);
		return valueTree.RetrieveValue(treePath);
	}

	public override void SetValueAtPosition(Position valuePosition, object value)
	{
		ITreePath treePath = this.treePath.Append(valuePosition);
		valueTree.SetValue(treePath, value);
	}
}
