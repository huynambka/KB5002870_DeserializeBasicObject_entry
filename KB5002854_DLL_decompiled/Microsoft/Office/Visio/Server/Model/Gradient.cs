namespace Microsoft.Office.Visio.Server.Model;

internal sealed class Gradient : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(Gradient), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty LineGradientDirectionProperty = MetaProperty.Register(0, "LineGradientDir", typeof(byte), MetaTypeId);

	public static readonly MetaProperty LineGradientAngleProperty = MetaProperty.Register(1, "LineGradientAngle", typeof(double), MetaTypeId, new PropertyMetadata(new Numeric(0.0, UnitCode.AngDFT)));

	public static readonly MetaProperty FillGradientDirectionProperty = MetaProperty.Register(2, "FillGradientDir", typeof(byte), MetaTypeId);

	public static readonly MetaProperty FillGradientAngleProperty = MetaProperty.Register(3, "FillGradientAngle", typeof(double), MetaTypeId, new PropertyMetadata(new Numeric(0.0, UnitCode.AngDFT)));

	public static readonly MetaProperty LineGradientEnabledProperty = MetaProperty.Register(4, "LineGradientEnabled", typeof(bool), MetaTypeId);

	public static readonly MetaProperty FillGradientEnabledProperty = MetaProperty.Register(5, "FillGradientEnabled", typeof(bool), MetaTypeId);

	public static readonly MetaProperty RotateGradientWithShapeProperty = MetaProperty.Register(6, "RotateGradientWithShape", typeof(bool), MetaTypeId);

	public static readonly MetaProperty UseGroupGradientProperty = MetaProperty.Register(7, "UseGroupGradient", typeof(bool), MetaTypeId);

	public bool LineGradientEnabled
	{
		get
		{
			return GetBooleanValue(LineGradientEnabledProperty);
		}
		set
		{
			SetValue(LineGradientEnabledProperty, value);
		}
	}

	public byte LineGradientDirection
	{
		get
		{
			return GetByteValue(LineGradientDirectionProperty);
		}
		set
		{
			SetValue(LineGradientDirectionProperty, value);
		}
	}

	public double LineGradientAngle
	{
		get
		{
			return GetDoubleValue(LineGradientAngleProperty);
		}
		set
		{
			SetValue(LineGradientAngleProperty, value);
		}
	}

	public bool FillGradientEnabled
	{
		get
		{
			return GetBooleanValue(FillGradientEnabledProperty);
		}
		set
		{
			SetValue(FillGradientEnabledProperty, value);
		}
	}

	public byte FillGradientDirection
	{
		get
		{
			return GetByteValue(FillGradientDirectionProperty);
		}
		set
		{
			SetValue(FillGradientDirectionProperty, value);
		}
	}

	public double FillGradientAngle
	{
		get
		{
			return GetDoubleValue(FillGradientAngleProperty);
		}
		set
		{
			SetValue(FillGradientAngleProperty, value);
		}
	}

	public bool RotateGradientWithShape
	{
		get
		{
			return GetBooleanValue(RotateGradientWithShapeProperty);
		}
		set
		{
			SetValue(RotateGradientWithShapeProperty, value);
		}
	}

	public bool UseGroupGradient
	{
		get
		{
			return GetBooleanValue(UseGroupGradientProperty);
		}
		set
		{
			SetValue(UseGroupGradientProperty, value);
		}
	}

	private Gradient(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new Gradient(entry);
	}
}
