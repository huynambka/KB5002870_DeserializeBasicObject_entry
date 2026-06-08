namespace Microsoft.Office.Visio.Server.Model;

internal sealed class AlignmentSettings : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(AlignmentSettings), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty AlignLeftProperty = MetaProperty.Register(0, "AlignLeft", typeof(double), MetaTypeId);

	public static readonly MetaProperty AlignCenterProperty = MetaProperty.Register(1, "AlignCenter", typeof(double), MetaTypeId);

	public static readonly MetaProperty AlignRightProperty = MetaProperty.Register(2, "AlignRight", typeof(double), MetaTypeId);

	public static readonly MetaProperty AlignTopProperty = MetaProperty.Register(3, "AlignTop", typeof(double), MetaTypeId);

	public static readonly MetaProperty AlignMiddleProperty = MetaProperty.Register(4, "AlignMiddle", typeof(double), MetaTypeId);

	public static readonly MetaProperty AlignBottomProperty = MetaProperty.Register(5, "AlignBottom", typeof(double), MetaTypeId);

	public double AlignLeft
	{
		get
		{
			return GetDoubleValue(AlignLeftProperty);
		}
		set
		{
			SetValue(AlignLeftProperty, value);
		}
	}

	public double AlignCenter
	{
		get
		{
			return GetDoubleValue(AlignCenterProperty);
		}
		set
		{
			SetValue(AlignCenterProperty, value);
		}
	}

	public double AlignRight
	{
		get
		{
			return GetDoubleValue(AlignRightProperty);
		}
		set
		{
			SetValue(AlignRightProperty, value);
		}
	}

	public double AlignTop
	{
		get
		{
			return GetDoubleValue(AlignTopProperty);
		}
		set
		{
			SetValue(AlignTopProperty, value);
		}
	}

	public double AlignMiddle
	{
		get
		{
			return GetDoubleValue(AlignMiddleProperty);
		}
		set
		{
			SetValue(AlignMiddleProperty, value);
		}
	}

	public double AlignBottom
	{
		get
		{
			return GetDoubleValue(AlignBottomProperty);
		}
		set
		{
			SetValue(AlignBottomProperty, value);
		}
	}

	internal AlignmentSettings(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new AlignmentSettings(entry);
	}
}
