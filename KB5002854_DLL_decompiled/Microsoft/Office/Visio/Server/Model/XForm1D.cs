namespace Microsoft.Office.Visio.Server.Model;

internal sealed class XForm1D : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(XForm1D), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty BeginXProperty = MetaProperty.Register(0, "BeginX", typeof(double), MetaTypeId);

	public static readonly MetaProperty BeginYProperty = MetaProperty.Register(1, "BeginY", typeof(double), MetaTypeId);

	public static readonly MetaProperty EndXProperty = MetaProperty.Register(2, "EndX", typeof(double), MetaTypeId);

	public static readonly MetaProperty EndYProperty = MetaProperty.Register(3, "EndY", typeof(double), MetaTypeId);

	public double BeginX
	{
		get
		{
			return GetDoubleValue(BeginXProperty);
		}
		set
		{
			SetValue(BeginXProperty, value);
		}
	}

	public double BeginY
	{
		get
		{
			return GetDoubleValue(BeginYProperty);
		}
		set
		{
			SetValue(BeginYProperty, value);
		}
	}

	public double EndX
	{
		get
		{
			return GetDoubleValue(EndXProperty);
		}
		set
		{
			SetValue(EndXProperty, value);
		}
	}

	public double EndY
	{
		get
		{
			return GetDoubleValue(EndYProperty);
		}
		set
		{
			SetValue(EndYProperty, value);
		}
	}

	internal XForm1D(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new XForm1D(entry);
	}
}
