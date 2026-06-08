namespace Microsoft.Office.Visio.Server.Model;

internal sealed class ForeignProperties : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(ForeignProperties), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty ImageOffsetXProperty = MetaProperty.Register(0, "ImgOffsetX", typeof(double), MetaTypeId);

	public static readonly MetaProperty ImageOffsetYProperty = MetaProperty.Register(1, "ImgOffsetY", typeof(double), MetaTypeId);

	public static readonly MetaProperty ImageWidthProperty = MetaProperty.Register(2, "ImgWidth", typeof(double), MetaTypeId);

	public static readonly MetaProperty ImageHeightProperty = MetaProperty.Register(3, "ImgHeight", typeof(double), MetaTypeId);

	public static readonly MetaProperty ClippingPathProperty = MetaProperty.Register(4, "ClippingPath", typeof(string), MetaTypeId);

	public double ImageOffsetX
	{
		get
		{
			return GetDoubleValue(ImageOffsetXProperty);
		}
		set
		{
			SetValue(ImageOffsetXProperty, value);
		}
	}

	public double ImageOffsetY
	{
		get
		{
			return GetDoubleValue(ImageOffsetYProperty);
		}
		set
		{
			SetValue(ImageOffsetYProperty, value);
		}
	}

	public double ImageWidth
	{
		get
		{
			return GetDoubleValue(ImageWidthProperty);
		}
		set
		{
			SetValue(ImageWidthProperty, value);
		}
	}

	public double ImageHeight
	{
		get
		{
			return GetDoubleValue(ImageHeightProperty);
		}
		set
		{
			SetValue(ImageHeightProperty, value);
		}
	}

	public string ClippingPath
	{
		get
		{
			return (string)GetValue(ClippingPathProperty);
		}
		set
		{
			SetValue(ClippingPathProperty, value);
		}
	}

	internal ForeignProperties(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new ForeignProperties(entry);
	}
}
