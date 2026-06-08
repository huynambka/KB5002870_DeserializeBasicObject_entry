using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

internal class WritableTranslationPackage : TranslationPackage
{
	internal override bool IsReadOnly => false;

	private WritableTranslationPackage()
	{
	}

	internal new static TranslationPackage Create()
	{
		return new WritableTranslationPackage();
	}

	internal override bool AddFile(XliffFile file)
	{
		CommonUtilities.ConfirmNotNull((object)file, "file");
		file.EnsureValidForExport();
		string key = TranslationPackage.GetKey(file);
		if (!base.FilesTable.ContainsKey(key))
		{
			base.FilesTable.Add(key, file);
			base.Files.Add(file);
			StoreHeaderIds(file);
			base.Dirty = true;
			return true;
		}
		return false;
	}
}
