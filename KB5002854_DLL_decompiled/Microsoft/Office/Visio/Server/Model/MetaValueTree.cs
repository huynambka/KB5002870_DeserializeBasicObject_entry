using System;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class MetaValueTree : ValueTree
{
	private int metaTypeId;

	public override TreeRef TreeRef
	{
		get
		{
			throw new InvalidOperationException();
		}
	}

	public override MetaType MetaType => MetaType.FromTypeId(metaTypeId);

	internal MetaValueTree(int metaTypeId)
	{
		this.metaTypeId = metaTypeId;
	}

	public override ValueNode EnsureRoot()
	{
		throw new InvalidOperationException();
	}

	public override int IterateEntries(ITreePath treePath, Action<int, Position, ValueTree, Entry> action)
	{
		int length = treePath.Length;
		if (length == 0)
		{
			return 0;
		}
		MetaType metaType = MetaType;
		MetaProperty metaProperty = metaType.TryGetProperty(treePath[0], out var position);
		if (metaProperty != null)
		{
			action(0, position, this, metaProperty);
			metaType = MetaType.FromTypeId(metaProperty.MetaTypeId);
			if (length == 1 || metaType == null)
			{
				return 1;
			}
			metaProperty = metaType.TryGetProperty(treePath[1], out position);
			if (metaProperty != null)
			{
				action(1, position, this, metaProperty);
				metaType = MetaType.FromTypeId(metaProperty.MetaTypeId);
				if (length == 2 || metaType == null)
				{
					return 2;
				}
				metaProperty = metaType.TryGetProperty(treePath[2], out position);
				if (metaProperty != null)
				{
					action(2, position, this, metaProperty);
					if (length == 3)
					{
						return 3;
					}
					throw new ArgumentException(null, "treePath");
				}
				return 2;
			}
			return 1;
		}
		return 0;
	}
}
