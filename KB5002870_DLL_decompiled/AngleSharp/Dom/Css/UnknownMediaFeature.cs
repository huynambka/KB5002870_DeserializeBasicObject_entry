using AngleSharp.Css;

namespace AngleSharp.Dom.Css;

internal sealed class UnknownMediaFeature : MediaFeature
{
	internal override IValueConverter Converter => Converters.Any;

	public UnknownMediaFeature(string name)
		: base(name)
	{
	}

	public override bool Validate(RenderDevice device)
	{
		return true;
	}
}
