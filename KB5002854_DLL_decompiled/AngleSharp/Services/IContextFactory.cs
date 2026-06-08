using AngleSharp.Dom;

namespace AngleSharp.Services;

public interface IContextFactory
{
	IBrowsingContext Create(IConfiguration configuration, Sandboxes security);

	IBrowsingContext Create(IBrowsingContext parent, string name, Sandboxes security);

	IBrowsingContext Find(string name);
}
