namespace Microsoft.Office.Visio.Server.Model;

internal sealed class RelativeMoveCmd : DrawCmd
{
	public new static readonly int MetaTypeId = MetaType.Register(typeof(RelativeMoveCmd), DrawCmd.MetaTypeId, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty RelativeXProperty = MetaProperty.Register(DrawCmd.XProperty, MetaTypeId);

	public static readonly MetaProperty RelativeYProperty = MetaProperty.Register(DrawCmd.YProperty, MetaTypeId);

	public double RelativeX
	{
		get
		{
			return (double)GetValue(RelativeXProperty);
		}
		set
		{
			SetValue(RelativeXProperty, value);
		}
	}

	public double RelativeY
	{
		get
		{
			return (double)GetValue(RelativeYProperty);
		}
		set
		{
			SetValue(RelativeYProperty, value);
		}
	}

	public RelativeMoveCmd()
		: base(new CompositeEntry(MetaType.FromTypeId(MetaTypeId)))
	{
	}

	internal RelativeMoveCmd(Entry entry)
		: base(entry)
	{
	}

	public override TypeCode GetTypeCode()
	{
		return TypeCode.RelativeMove;
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new RelativeMoveCmd(entry);
	}
}
