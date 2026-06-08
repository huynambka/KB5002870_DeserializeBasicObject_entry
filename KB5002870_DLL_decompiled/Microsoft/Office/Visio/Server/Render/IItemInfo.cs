namespace Microsoft.Office.Visio.Server.Render;

internal interface IItemInfo
{
	int Index { get; set; }

	string SortKey { get; set; }
}
