using AngleSharp.Attributes;

namespace AngleSharp.Dom.Media;

[DomName("MediaError")]
public interface IMediaError
{
	[DomName("code")]
	MediaErrorCode Code { get; }
}
