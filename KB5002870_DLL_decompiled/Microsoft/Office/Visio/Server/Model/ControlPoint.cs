namespace Microsoft.Office.Visio.Server.Model;

internal sealed class ControlPoint : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(ControlPoint), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty XProperty = MetaProperty.Register(0, "X", typeof(double), MetaTypeId);

	public static readonly MetaProperty YProperty = MetaProperty.Register(1, "Y", typeof(double), MetaTypeId);

	public static readonly MetaProperty XDynamicsProperty = MetaProperty.Register(2, "XDyn", typeof(double), MetaTypeId);

	public static readonly MetaProperty YDynamicsProperty = MetaProperty.Register(3, "YDyn", typeof(double), MetaTypeId);

	public static readonly MetaProperty XContraintProperty = MetaProperty.Register(4, "XCon", typeof(byte), MetaTypeId);

	public static readonly MetaProperty YContraintProperty = MetaProperty.Register(5, "YCon", typeof(byte), MetaTypeId);

	public static readonly MetaProperty CanGlueProperty = MetaProperty.Register(6, "CanGlue", typeof(bool), MetaTypeId);

	public static readonly MetaProperty ToolTipProperty = MetaProperty.Register(8, "Prompt", typeof(string), MetaTypeId);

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

	public double XDynamics
	{
		get
		{
			return GetDoubleValue(XDynamicsProperty);
		}
		set
		{
			SetValue(XDynamicsProperty, value);
		}
	}

	public double YDynamics
	{
		get
		{
			return GetDoubleValue(YDynamicsProperty);
		}
		set
		{
			SetValue(YDynamicsProperty, value);
		}
	}

	public byte XContraint
	{
		get
		{
			return GetByteValue(XContraintProperty);
		}
		set
		{
			SetValue(XContraintProperty, value);
		}
	}

	public byte YContraint
	{
		get
		{
			return GetByteValue(YContraintProperty);
		}
		set
		{
			SetValue(YContraintProperty, value);
		}
	}

	public bool CanGlue
	{
		get
		{
			return GetBooleanValue(CanGlueProperty);
		}
		set
		{
			SetValue(CanGlueProperty, value);
		}
	}

	public string ToolTip
	{
		get
		{
			return (string)GetValue(ToolTipProperty);
		}
		set
		{
			SetValue(ToolTipProperty, value);
		}
	}

	private ControlPoint(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new ControlPoint(entry);
	}
}
