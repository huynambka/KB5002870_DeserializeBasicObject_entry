namespace Microsoft.Vroom.Wrappers;

internal interface ISPFolderCollection
{
	ISPFolder this[string path] { get; }

	ISPFolder Add(string folderName);
}
