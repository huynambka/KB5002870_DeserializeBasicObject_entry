namespace Microsoft.Office.Visio.Server.Model;

internal sealed class TabFormat : MetaObject
{
	public const int MaxCount = 60;

	public static readonly int MetaTypeId = MetaType.Register(typeof(TabFormat), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty PositionProperty = MetaProperty.RegisterIndexer(0, 60, "Position", typeof(double), MetaTypeId);

	public static readonly MetaProperty AlignmentProperty = MetaProperty.RegisterIndexer(60, 60, "Alignment", typeof(byte), MetaTypeId);

	public static readonly MetaProperty LeaderProperty = MetaProperty.RegisterIndexer(120, 60, "Leader", typeof(byte), MetaTypeId);

	public int TabCount => base.ValueEntry.CountEntries(PositionProperty.Position.Group);

	internal TabFormat(Entry entry)
		: base(entry)
	{
	}

	public double GetPosition(int i)
	{
		return (double)base.ValueEntry.GetValueAtPosition(new Position(PositionProperty.Position.Group, i));
	}

	public byte GetAlignment(int i)
	{
		return (byte)base.ValueEntry.GetValueAtPosition(new Position(AlignmentProperty.Position.Group, i));
	}

	public byte GetLeader(int i)
	{
		return (byte)base.ValueEntry.GetValueAtPosition(new Position(LeaderProperty.Position.Group, i));
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new TabFormat(entry);
	}
}
