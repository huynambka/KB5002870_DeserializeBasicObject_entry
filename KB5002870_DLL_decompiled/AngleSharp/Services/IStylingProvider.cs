using AngleSharp.Services.Styling;

namespace AngleSharp.Services;

public interface IStylingProvider
{
	IStyleEngine GetEngine(string mimeType);
}
