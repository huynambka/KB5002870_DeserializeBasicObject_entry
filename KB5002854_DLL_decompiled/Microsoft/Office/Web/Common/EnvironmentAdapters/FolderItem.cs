namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class FolderItem
{
	private BaseDocument _baseDoc;

	public string FileName { get; private set; }

	public string Version { get; private set; }

	public bool IsFolder { get; private set; }

	public BaseDocument CheckedBaseDoc
	{
		get
		{
			if (_baseDoc == null || _baseDoc.IsChecked)
			{
				return _baseDoc;
			}
			BaseDocumentCache.Instance.CheckBaseDocument(_baseDoc, _baseDoc.PinnedUser, requiresVersion: false);
			return _baseDoc;
		}
	}

	public BaseDocument UncheckedBaseDoc => _baseDoc;

	public FolderItem(BaseDocument baseDoc, string name, string version, bool isFolder)
	{
		_baseDoc = baseDoc;
		FileName = name;
		Version = version;
		IsFolder = isFolder;
	}
}
