namespace Microsoft.ProjectServer;

public interface IEntityLinkable : IClientCallable
{
	EntityLinksCollection EntityLinks { get; }
}
