using System.Threading;
using System.Threading.Tasks;
using AngleSharp.Dom;
using AngleSharp.Network;

namespace AngleSharp.Services.Styling;

public interface IStyleEngine
{
	string Type { get; }

	Task<IStyleSheet> ParseStylesheetAsync(IResponse response, StyleOptions options, CancellationToken cancel);
}
