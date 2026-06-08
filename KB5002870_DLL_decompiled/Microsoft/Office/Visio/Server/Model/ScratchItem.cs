namespace Microsoft.Office.Visio.Server.Model;

internal sealed class ScratchItem : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(ScratchItem), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty XProperty = MetaProperty.Register(0, "X", typeof(double), MetaTypeId);

	public static readonly MetaProperty YProperty = MetaProperty.Register(1, "Y", typeof(double), MetaTypeId);

	public static readonly MetaProperty AProperty = MetaProperty.Register(2, "A", typeof(object), MetaTypeId);

	public static readonly MetaProperty BProperty = MetaProperty.Register(3, "B", typeof(object), MetaTypeId);

	public static readonly MetaProperty CProperty = MetaProperty.Register(4, "C", typeof(object), MetaTypeId);

	public static readonly MetaProperty DProperty = MetaProperty.Register(5, "D", typeof(object), MetaTypeId);

	public double X
	{
		get
		{
			return GetDoubleValue(XProperty);
		}
		set
		{
			SetValue(XProperty, value);
		}
	}

	public double Y
	{
		get
		{
			return GetDoubleValue(YProperty);
		}
		set
		{
			SetValue(YProperty, value);
		}
	}

	public object A
	{
		get
		{
			return GetValue(AProperty);
		}
		set
		{
			SetValue(AProperty, value);
		}
	}

	public object B
	{
		get
		{
			return GetValue(BProperty);
		}
		set
		{
			SetValue(BProperty, value);
		}
	}

	public object C
	{
		get
		{
			return GetValue(CProperty);
		}
		set
		{
			SetValue(CProperty, value);
		}
	}

	public object D
	{
		get
		{
			return GetValue(DProperty);
		}
		set
		{
			SetValue(DProperty, value);
		}
	}

	internal ScratchItem(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new ScratchItem(entry);
	}
}
