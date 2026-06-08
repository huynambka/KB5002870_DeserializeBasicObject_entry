using System;
using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class XForm : MetaObject
{
	private class RenderingEqualityComparerImpl : IEqualityComparer<ValueToken>
	{
		public bool Equals(ValueToken token1, ValueToken token2)
		{
			if (!(token1 is GenericValueNode valueNode))
			{
				return object.ReferenceEquals(token1, token2);
			}
			if (!(token2 is GenericValueNode valueNode2))
			{
				return false;
			}
			if (!GenericValueNode.Equals(valueNode, valueNode2, WidthProperty))
			{
				return false;
			}
			return true;
		}

		public int GetHashCode(ValueToken token)
		{
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			return token.GetHashCode();
		}
	}

	public static readonly int MetaTypeId = MetaType.Register(typeof(XForm), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty PinXProperty = MetaProperty.Register(0, "PinX", typeof(double), MetaTypeId);

	public static readonly MetaProperty PinYProperty = MetaProperty.Register(1, "PinY", typeof(double), MetaTypeId);

	public static readonly MetaProperty WidthProperty = MetaProperty.Register(2, "Width", typeof(double), MetaTypeId);

	public static readonly MetaProperty HeightProperty = MetaProperty.Register(3, "Height", typeof(double), MetaTypeId);

	public static readonly MetaProperty LocPinXProperty = MetaProperty.Register(4, "LocPinX", typeof(double), MetaTypeId);

	public static readonly MetaProperty LocPinYProperty = MetaProperty.Register(5, "LocPinY", typeof(double), MetaTypeId);

	public static readonly MetaProperty AngleProperty = MetaProperty.Register(6, "Angle", typeof(double), MetaTypeId, new PropertyMetadata(new Numeric(0.0, UnitCode.AngDFT)));

	public static readonly MetaProperty FlipXProperty = MetaProperty.Register(7, "FlipX", typeof(bool), MetaTypeId);

	public static readonly MetaProperty FlipYProperty = MetaProperty.Register(8, "FlipY", typeof(bool), MetaTypeId);

	public static readonly MetaProperty ResizeModeProperty = MetaProperty.Register(9, "ResizeMode", typeof(byte), MetaTypeId);

	internal static readonly IEqualityComparer<ValueToken> RenderingEqualityComparer = new RenderingEqualityComparerImpl();

	public double PinX
	{
		get
		{
			return GetDoubleValue(PinXProperty);
		}
		set
		{
			SetValue(PinXProperty, value);
		}
	}

	public double PinY
	{
		get
		{
			return GetDoubleValue(PinYProperty);
		}
		set
		{
			SetValue(PinYProperty, value);
		}
	}

	public double Width
	{
		get
		{
			return GetDoubleValue(WidthProperty);
		}
		set
		{
			SetValue(WidthProperty, value);
		}
	}

	public double Height
	{
		get
		{
			return GetDoubleValue(HeightProperty);
		}
		set
		{
			SetValue(HeightProperty, value);
		}
	}

	public double LocPinX
	{
		get
		{
			return GetDoubleValue(LocPinXProperty);
		}
		set
		{
			SetValue(LocPinXProperty, value);
		}
	}

	public double LocPinY
	{
		get
		{
			return GetDoubleValue(LocPinYProperty);
		}
		set
		{
			SetValue(LocPinYProperty, value);
		}
	}

	public double Angle
	{
		get
		{
			return GetDoubleValue(AngleProperty);
		}
		set
		{
			SetValue(AngleProperty, value);
		}
	}

	public bool FlipX
	{
		get
		{
			return GetBooleanValue(FlipXProperty);
		}
		set
		{
			SetValue(FlipXProperty, value);
		}
	}

	public bool FlipY
	{
		get
		{
			return GetBooleanValue(FlipYProperty);
		}
		set
		{
			SetValue(FlipYProperty, value);
		}
	}

	public byte ResizeMode
	{
		get
		{
			return GetByteValue(ResizeModeProperty);
		}
		set
		{
			SetValue(ResizeModeProperty, value);
		}
	}

	internal XForm(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new XForm(entry);
	}
}
