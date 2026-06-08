using System.Threading;
using System.Threading.Tasks;

namespace AngleSharp.Network;

public interface IRequester
{
	bool SupportsProtocol(string protocol);

	Task<IResponse> RequestAsync(IRequest request, CancellationToken cancel);
}
