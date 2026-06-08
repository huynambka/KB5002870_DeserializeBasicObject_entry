namespace Microsoft.Office.Visio.Server.Model;

internal interface ITreePath
{
	int Length { get; }

	object this[int index] { get; }

	ITreePath Append(object item);
}
