namespace Microsoft.Office.Visio.Server.Model;

internal sealed class MoveCmd : DrawCmd
{
	public new static readonly int MetaTypeId = MetaType.Register(typeof(MoveCmd), DrawCmd.MetaTypeId, new TypeMetadata(CreateObject)).TypeId;

	public new static readonly MetaProperty XProperty = MetaProperty.Register(DrawCmd.XProperty, MetaTypeId);

	public new static readonly MetaProperty YProperty = MetaProperty.Register(DrawCmd.YProperty, MetaTypeId);

	public MoveCmd()
		: base(new CompositeEntry(MetaType.FromTypeId(MetaTypeId)))
	{
	}

	internal MoveCmd(Entry entry)
		: base(entry)
	{
	}

	public override TypeCode GetTypeCode()
	{
		return TypeCode.Move;
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new MoveCmd(entry);
	}
}
