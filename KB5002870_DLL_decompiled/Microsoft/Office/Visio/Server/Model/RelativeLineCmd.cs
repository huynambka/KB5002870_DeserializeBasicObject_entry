namespace Microsoft.Office.Visio.Server.Model;

internal sealed class RelativeLineCmd : DrawCmd
{
	public new static readonly int MetaTypeId = MetaType.Register(typeof(RelativeLineCmd), DrawCmd.MetaTypeId, new TypeMetadata(CreateObject)).TypeId;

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

	public RelativeLineCmd()
		: base(new CompositeEntry(MetaType.FromTypeId(MetaTypeId)))
	{
	}

	internal RelativeLineCmd(Entry entry)
		: base(entry)
	{
	}

	public override TypeCode GetTypeCode()
	{
		return TypeCode.RelativeLine;
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new RelativeLineCmd(entry);
	}
}
