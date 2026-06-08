using AngleSharp.Dom.Css;

namespace AngleSharp.Services.Styling;

public interface ICssStyleEngine : IStyleEngine
{
	ICssStyleSheet Default { get; }

	ICssStyleDeclaration ParseDeclaration(string source, StyleOptions options);

	IMediaList ParseMedia(string source, StyleOptions options);
}
