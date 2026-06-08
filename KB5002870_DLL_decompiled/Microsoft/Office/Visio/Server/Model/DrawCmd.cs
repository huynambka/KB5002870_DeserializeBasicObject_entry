using System;

namespace Microsoft.Office.Visio.Server.Model;

internal abstract class DrawCmd : MetaObject
{
	internal enum TypeCode
	{
		Move = 0,
		Line = 1,
		Arc = 2,
		InfiniteLine = 3,
		Ellipse = 4,
		EllipticalArc = 5,
		SplineStart = 6,
		SplineKnot = 7,
		PolyLine = 8,
		Nurbs = 9,
		RelativeCubicBezier = 10,
		RelativeQuadraticBezier = 11,
		RelativeMove = 12,
		RelativeLine = 13,
		RelativeEllipticalArc = 14,
		Unknown = 99
	}

	public static readonly int MetaTypeId = MetaType.Register(typeof(DrawCmd), -1).TypeId;

	internal static readonly MetaProperty XProperty = MetaProperty.Register(0, "X", typeof(double), MetaTypeId);

	internal static readonly MetaProperty YProperty = MetaProperty.Register(1, "Y", typeof(double), MetaTypeId);

	internal static readonly MetaProperty AProperty = MetaProperty.Register(2, "A", typeof(double), MetaTypeId);

	internal static readonly MetaProperty BProperty = MetaProperty.Register(3, "B", typeof(double), MetaTypeId);

	internal static readonly MetaProperty CProperty = MetaProperty.Register(4, "C", typeof(double), MetaTypeId);

	internal static readonly MetaProperty DProperty = MetaProperty.Register(5, "D", typeof(double), MetaTypeId);

	internal static readonly MetaProperty EProperty = MetaProperty.Register(6, "E", typeof(object), MetaTypeId);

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

	public bool IsRelative
	{
		get
		{
			switch (GetTypeCode())
			{
			case TypeCode.RelativeCubicBezier:
			case TypeCode.RelativeQuadraticBezier:
			case TypeCode.RelativeMove:
			case TypeCode.RelativeLine:
			case TypeCode.RelativeEllipticalArc:
				return true;
			default:
				return false;
			}
		}
	}

	internal DrawCmd(Entry entry)
		: base(entry)
	{
	}

	public virtual TypeCode GetTypeCode()
	{
		throw new InvalidOperationException();
	}
}
