namespace Microsoft.Office.Web.Common;

public interface IFileCollectionManager
{
	string FileCollectionTargetFolderPath { get; }

	bool IsFileCollectionEnabled { get; }

	void Init();

	bool CacheFileCollectionState(FileCollectionErrorState state, out string stateKey);

	FileCollectionResult CollectFile(FileCollectionOperationArgs args);

	void Close();
}
