using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

internal class ReadOnlyTranslationPackage : TranslationPackage
{
	private List<XliffFile> discardedFiles;

	internal override bool IsReadOnly => true;

	internal override ReadOnlyCollection<XliffFile> DiscardedFiles => new ReadOnlyCollection<XliffFile>(discardedFiles);

	private ReadOnlyTranslationPackage()
	{
		discardedFiles = new List<XliffFile>();
	}

	internal new static TranslationPackage ReadFrom(Stream stream, string startingKey)
	{
		CommonUtilities.ConfirmNotNull((object)stream, "stream");
		XliffReader.EnsureSchemaCompliance(stream);
		stream.Seek(0L, SeekOrigin.Begin);
		ReadOnlyTranslationPackage readOnlyTranslationPackage = new ReadOnlyTranslationPackage();
		bool flag = string.IsNullOrEmpty(startingKey);
		using (XliffReader xliffReader = new XliffReader(stream))
		{
			XliffFile xliffFile = xliffReader.ReadFile();
			while (!flag && xliffFile != null)
			{
				string key = TranslationPackage.GetKey(xliffFile);
				if (key == startingKey)
				{
					flag = true;
				}
				xliffFile = xliffReader.ReadFile();
			}
			while (xliffFile != null)
			{
				if (!xliffFile.IsImportable())
				{
					readOnlyTranslationPackage.discardedFiles.Add(xliffFile);
					ULS.SendTraceTag(1639368u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ReadOnlyTranslationPackage.ReadFrom: XLIFF file element is missing information required to import.  Discarding.  (Original: {0})", xliffFile.Original);
				}
				else
				{
					string key2 = TranslationPackage.GetKey(xliffFile);
					if (!readOnlyTranslationPackage.FilesTable.ContainsKey(key2))
					{
						readOnlyTranslationPackage.FilesTable.Add(key2, xliffFile);
						readOnlyTranslationPackage.Files.Add(xliffFile);
						readOnlyTranslationPackage.StoreHeaderIds(xliffFile);
					}
					else
					{
						readOnlyTranslationPackage.discardedFiles.Add(xliffFile);
						ULS.SendTraceTag(1639369u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "ReadOnlyTranslationPackage.ReadFrom: XLIFF file element maps to an item already included.  Discarding.  (Original: {0})", xliffFile.Original);
					}
				}
				xliffFile = xliffReader.ReadFile();
			}
		}
		readOnlyTranslationPackage.Dirty = true;
		return readOnlyTranslationPackage;
	}

	internal override bool AddFile(XliffFile file)
	{
		throw new NotSupportedException();
	}
}
