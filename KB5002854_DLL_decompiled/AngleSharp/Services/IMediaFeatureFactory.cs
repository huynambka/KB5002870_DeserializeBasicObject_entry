using AngleSharp.Dom.Css;

namespace AngleSharp.Services;

internal interface IMediaFeatureFactory
{
	MediaFeature Create(string name);
}
