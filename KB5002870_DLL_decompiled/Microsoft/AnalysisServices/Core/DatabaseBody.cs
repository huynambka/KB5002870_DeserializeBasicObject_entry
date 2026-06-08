namespace Microsoft.AnalysisServices.Core;

internal class DatabaseBody : ProcessableMajorObjectBody
{
	public long estimatedSize;

	public int language;

	public string collation;

	public bool visible = true;

	public TranslationCollection translations;

	public ReadWriteMode readWriteMode;

	public string dbStorageLocation;

	public StorageEngineUsed storageEngineUsed;

	public int compatibilityLevel = 1050;

	public long version;

	internal DatabaseBody(Database parent)
		: base(parent)
	{
		translations = new TranslationCollection(parent);
	}
}
