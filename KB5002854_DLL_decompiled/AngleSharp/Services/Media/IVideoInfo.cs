namespace AngleSharp.Services.Media;

public interface IVideoInfo : IMediaInfo, IResourceInfo
{
	int Width { get; }

	int Height { get; }
}
