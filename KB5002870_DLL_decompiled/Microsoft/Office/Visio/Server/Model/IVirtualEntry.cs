namespace Microsoft.Office.Visio.Server.Model;

internal interface IVirtualEntry
{
	ValueTree ValueTree { get; }

	ITreePath TreePath { get; }
}
