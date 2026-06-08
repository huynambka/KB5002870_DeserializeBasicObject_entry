using System.Threading;
using System.Threading.Tasks;
using AngleSharp.Network;
using AngleSharp.Services.Media;

namespace AngleSharp.Services;

public interface IResourceService<TResource> where TResource : IResourceInfo
{
	bool SupportsType(string mimeType);

	Task<TResource> CreateAsync(IResponse response, CancellationToken cancel);
}
