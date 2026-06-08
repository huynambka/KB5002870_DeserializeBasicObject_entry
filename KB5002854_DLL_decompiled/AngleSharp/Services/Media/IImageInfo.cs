namespace AngleSharp.Services.Media;

public interface IImageInfo : IResourceInfo
{
	int Width { get; }

	int Height { get; }
}
