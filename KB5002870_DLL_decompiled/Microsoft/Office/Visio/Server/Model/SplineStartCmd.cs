namespace Microsoft.Office.Visio.Server.Model;

internal sealed class SplineStartCmd : DrawCmd
{
	public new static readonly int MetaTypeId = MetaType.Register(typeof(SplineStartCmd), DrawCmd.MetaTypeId, new TypeMetadata(CreateObject)).TypeId;

	public new static readonly MetaProperty XProperty = MetaProperty.Register(DrawCmd.XProperty, MetaTypeId);

	public new static readonly MetaProperty YProperty = MetaProperty.Register(DrawCmd.YProperty, MetaTypeId);

	public static readonly MetaProperty SecondSplineKnotProperty = MetaProperty.Register(DrawCmd.AProperty, MetaTypeId);

	public static readonly MetaProperty FirstSplineKnotProperty = MetaProperty.Register(DrawCmd.BProperty, MetaTypeId);

	public static readonly MetaProperty LastSplineKnotProperty = MetaProperty.Register(DrawCmd.CProperty, MetaTypeId);

	public static readonly MetaProperty SplineDegreeProperty = MetaProperty.Register(DrawCmd.DProperty, MetaTypeId);

	public double SecondSplineKnot
	{
		get
		{
			return GetDoubleValue(SecondSplineKnotProperty);
		}
		set
		{
			SetValue(SecondSplineKnotProperty, value);
		}
	}

	public double FirstSplineKnot
	{
		get
		{
			return GetDoubleValue(FirstSplineKnotProperty);
		}
		set
		{
			SetValue(FirstSplineKnotProperty, value);
		}
	}

	public double LastSplineKnot
	{
		get
		{
			return GetDoubleValue(LastSplineKnotProperty);
		}
		set
		{
			SetValue(LastSplineKnotProperty, value);
		}
	}

	public double SplineDegree
	{
		get
		{
			return GetDoubleValue(SplineDegreeProperty);
		}
		set
		{
			SetValue(SplineDegreeProperty, value);
		}
	}

	public SplineStartCmd()
		: base(new CompositeEntry(MetaType.FromTypeId(MetaTypeId)))
	{
	}

	internal SplineStartCmd(Entry entry)
		: base(entry)
	{
	}

	public override TypeCode GetTypeCode()
	{
		return TypeCode.SplineStart;
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new SplineStartCmd(entry);
	}
}
