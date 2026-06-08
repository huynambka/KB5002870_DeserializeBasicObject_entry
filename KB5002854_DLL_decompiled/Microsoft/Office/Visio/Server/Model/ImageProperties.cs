namespace Microsoft.Office.Visio.Server.Model;

internal sealed class ImageProperties : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(ImageProperties), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty GammaProperty = MetaProperty.Register(0, "Gamma", typeof(double), MetaTypeId);

	public static readonly MetaProperty ContrastProperty = MetaProperty.Register(1, "Contrast", typeof(double), MetaTypeId);

	public static readonly MetaProperty BrightnessProperty = MetaProperty.Register(2, "Brightness", typeof(double), MetaTypeId);

	public static readonly MetaProperty SharpenProperty = MetaProperty.Register(3, "Sharpen", typeof(double), MetaTypeId);

	public static readonly MetaProperty BlurProperty = MetaProperty.Register(4, "Blur", typeof(double), MetaTypeId);

	public static readonly MetaProperty DenoiseProperty = MetaProperty.Register(5, "Denoise", typeof(double), MetaTypeId);

	public static readonly MetaProperty TransparencyProperty = MetaProperty.Register(6, "Transparency", typeof(double), MetaTypeId);

	public double Gamma
	{
		get
		{
			return GetDoubleValue(GammaProperty);
		}
		set
		{
			SetValue(GammaProperty, value);
		}
	}

	public double Contrast
	{
		get
		{
			return GetDoubleValue(ContrastProperty);
		}
		set
		{
			SetValue(ContrastProperty, value);
		}
	}

	public double Brightness
	{
		get
		{
			return GetDoubleValue(BrightnessProperty);
		}
		set
		{
			SetValue(BrightnessProperty, value);
		}
	}

	public double Sharpen
	{
		get
		{
			return GetDoubleValue(SharpenProperty);
		}
		set
		{
			SetValue(SharpenProperty, value);
		}
	}

	public double Blur
	{
		get
		{
			return GetDoubleValue(BlurProperty);
		}
		set
		{
			SetValue(BlurProperty, value);
		}
	}

	public double Denoise
	{
		get
		{
			return GetDoubleValue(DenoiseProperty);
		}
		set
		{
			SetValue(DenoiseProperty, value);
		}
	}

	public double Transparency
	{
		get
		{
			return GetDoubleValue(TransparencyProperty);
		}
		set
		{
			SetValue(TransparencyProperty, value);
		}
	}

	internal ImageProperties(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new ImageProperties(entry);
	}
}
