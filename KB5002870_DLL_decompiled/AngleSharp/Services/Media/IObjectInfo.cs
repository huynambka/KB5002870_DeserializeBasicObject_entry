namespace AngleSharp.Services.Media;

public interface IObjectInfo : IResourceInfo
{
	int Width { get; }

	int Height { get; }
}
