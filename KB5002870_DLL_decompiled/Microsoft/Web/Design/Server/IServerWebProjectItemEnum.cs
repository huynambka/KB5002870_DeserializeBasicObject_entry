namespace Microsoft.Web.Design.Server;

public interface IServerWebProjectItemEnum
{
	int Count { get; }

	int Next(int count, out IServerWebProjectItem[] items);

	void Reset();
}
