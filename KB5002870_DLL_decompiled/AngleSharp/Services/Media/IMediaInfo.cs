using AngleSharp.Dom.Media;

namespace AngleSharp.Services.Media;

public interface IMediaInfo : IResourceInfo
{
	IMediaController Controller { get; }
}
