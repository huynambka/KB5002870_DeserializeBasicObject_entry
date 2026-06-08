namespace Microsoft.Vroom.Models.Keys;

internal class PathKey : IPathKey, IKey
{
	public string PathValue { get; private set; }

	public PathKey(string pathValue)
	{
		PathValue = pathValue;
	}
}
