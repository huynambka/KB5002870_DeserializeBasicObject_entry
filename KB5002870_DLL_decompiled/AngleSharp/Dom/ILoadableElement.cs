using AngleSharp.Attributes;
using AngleSharp.Network;

namespace AngleSharp.Dom;

[DomNoInterfaceObject]
public interface ILoadableElement
{
	IDownload CurrentDownload { get; }
}
