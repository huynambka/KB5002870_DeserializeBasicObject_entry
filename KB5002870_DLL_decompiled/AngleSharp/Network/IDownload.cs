using AngleSharp.Dom;

namespace AngleSharp.Network;

public interface IDownload : ICancellable<IResponse>
{
	Url Target { get; }

	INode Originator { get; }
}
