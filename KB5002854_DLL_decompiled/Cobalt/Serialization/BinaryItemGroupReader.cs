using Cobalt.Base.IO;

namespace Cobalt.Serialization;

public class BinaryItemGroupReader : ItemGroupReader
{
	private readonly int _itemGroupId;

	public CobaltBinaryReader BinaryReader { get; private set; }

	public long PositionEndOfGroup { get; private set; }

	public override int ItemGroupId => _itemGroupId;

	public override bool MoreItems => BinaryReader.LogicalPosition < PositionEndOfGroup;

	public BinaryItemGroupReader(CobaltBinaryReader reader, long positionEndOfAttributeGroup, int itemGroupId)
	{
		BinaryReader = reader;
		PositionEndOfGroup = positionEndOfAttributeGroup;
		_itemGroupId = itemGroupId;
	}

	public override void EnsureFinished()
	{
		checked
		{
			long num = PositionEndOfGroup - BinaryReader.LogicalPosition;
			if (num < 0)
			{
				throw new CatastrophicBugException();
			}
			if (num > 0)
			{
				BinaryReader.SeekForward((int)num);
			}
		}
	}
}
