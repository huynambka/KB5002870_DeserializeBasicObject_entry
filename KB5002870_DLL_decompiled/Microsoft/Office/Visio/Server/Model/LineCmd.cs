namespace Microsoft.Office.Visio.Server.Model;

internal sealed class LineCmd : DrawCmd
{
	public new static readonly int MetaTypeId = MetaType.Register(typeof(LineCmd), DrawCmd.MetaTypeId, new TypeMetadata(CreateObject)).TypeId;

	public new static readonly MetaProperty XProperty = MetaProperty.Register(DrawCmd.XProperty, MetaTypeId);

	public new static readonly MetaProperty YProperty = MetaProperty.Register(DrawCmd.YProperty, MetaTypeId);

	public LineCmd()
		: base(new CompositeEntry(MetaType.FromTypeId(MetaTypeId)))
	{
	}

	internal LineCmd(Entry entry)
		: base(entry)
	{
	}

	public override TypeCode GetTypeCode()
	{
		return TypeCode.Line;
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new LineCmd(entry);
	}
}
