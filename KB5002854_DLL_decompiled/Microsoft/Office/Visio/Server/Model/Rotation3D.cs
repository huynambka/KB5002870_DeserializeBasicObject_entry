namespace Microsoft.Office.Visio.Server.Model;

internal sealed class Rotation3D : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(Rotation3D), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty RotationXAngleProperty = MetaProperty.Register(0, "RotationXAngle", typeof(double), MetaTypeId, new PropertyMetadata(new Numeric(0.0, UnitCode.AngDFT)));

	public static readonly MetaProperty RotationYAngleProperty = MetaProperty.Register(1, "RotationYAngle", typeof(double), MetaTypeId, new PropertyMetadata(new Numeric(0.0, UnitCode.AngDFT)));

	public static readonly MetaProperty RotationZAngleProperty = MetaProperty.Register(2, "RotationZAngle", typeof(double), MetaTypeId, new PropertyMetadata(new Numeric(0.0, UnitCode.AngDFT)));

	public static readonly MetaProperty RotationTypeProperty = MetaProperty.Register(3, "RotationType", typeof(byte), MetaTypeId);

	public static readonly MetaProperty PerspectiveProperty = MetaProperty.Register(4, "Perspective", typeof(double), MetaTypeId);

	public static readonly MetaProperty DistanceFromGroundProperty = MetaProperty.Register(5, "DistanceFromGround", typeof(double), MetaTypeId);

	public static readonly MetaProperty KeepTextFlatProperty = MetaProperty.Register(6, "KeepTextFlat", typeof(bool), MetaTypeId);

	public double RotationXAngle
	{
		get
		{
			return GetDoubleValue(RotationXAngleProperty);
		}
		set
		{
			SetValue(RotationXAngleProperty, value);
		}
	}

	public double RotationYAngle
	{
		get
		{
			return GetDoubleValue(RotationYAngleProperty);
		}
		set
		{
			SetValue(RotationYAngleProperty, value);
		}
	}

	public double RotationZAngle
	{
		get
		{
			return GetDoubleValue(RotationZAngleProperty);
		}
		set
		{
			SetValue(RotationZAngleProperty, value);
		}
	}

	public byte RotationType
	{
		get
		{
			return GetByteValue(RotationTypeProperty);
		}
		set
		{
			SetValue(RotationTypeProperty, value);
		}
	}

	public double Perspective
	{
		get
		{
			return GetDoubleValue(PerspectiveProperty);
		}
		set
		{
			SetValue(PerspectiveProperty, value);
		}
	}

	public double DistanceFromGround
	{
		get
		{
			return GetDoubleValue(DistanceFromGroundProperty);
		}
		set
		{
			SetValue(DistanceFromGroundProperty, value);
		}
	}

	public bool KeepTextFlat
	{
		get
		{
			return GetBooleanValue(KeepTextFlatProperty);
		}
		set
		{
			SetValue(KeepTextFlatProperty, value);
		}
	}

	private Rotation3D(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new Rotation3D(entry);
	}
}
