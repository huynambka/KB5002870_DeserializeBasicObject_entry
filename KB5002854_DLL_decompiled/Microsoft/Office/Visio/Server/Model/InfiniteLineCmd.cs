namespace Microsoft.Office.Visio.Server.Model;

internal sealed class InfiniteLineCmd : DrawCmd
{
	public new static readonly int MetaTypeId = MetaType.Register(typeof(InfiniteLineCmd), DrawCmd.MetaTypeId, new TypeMetadata(CreateObject)).TypeId;

	public new static readonly MetaProperty XProperty = MetaProperty.Register(DrawCmd.XProperty, MetaTypeId);

	public new static readonly MetaProperty YProperty = MetaProperty.Register(DrawCmd.YProperty, MetaTypeId);

	public static readonly MetaProperty X2Property = MetaProperty.Register(DrawCmd.AProperty, MetaTypeId);

	public static readonly MetaProperty Y2Property = MetaProperty.Register(DrawCmd.BProperty, MetaTypeId);

	public double X2
	{
		get
		{
			return GetDoubleValue(X2Property);
		}
		set
		{
			SetValue(X2Property, value);
		}
	}

	public double Y2
	{
		get
		{
			return GetDoubleValue(Y2Property);
		}
		set
		{
			SetValue(Y2Property, value);
		}
	}

	public InfiniteLineCmd()
		: base(new CompositeEntry(MetaType.FromTypeId(MetaTypeId)))
	{
	}

	internal InfiniteLineCmd(Entry entry)
		: base(entry)
	{
	}

	public override TypeCode GetTypeCode()
	{
		return TypeCode.InfiniteLine;
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new InfiniteLineCmd(entry);
	}
}
