namespace Microsoft.Web.Design.Server;

public interface IServerWebProjectItem
{
	string Name { get; }

	IServerWebProjectItem Parent { get; }

	string AppRelativeUrl { get; }

	string Contents { get; }
}
