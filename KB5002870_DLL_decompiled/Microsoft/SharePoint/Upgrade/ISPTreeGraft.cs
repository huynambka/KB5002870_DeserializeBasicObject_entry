namespace Microsoft.SharePoint.Upgrade;

internal interface ISPTreeGraft
{
	bool CanGraft { get; }

	int Count { get; }

	void Graft();
}
