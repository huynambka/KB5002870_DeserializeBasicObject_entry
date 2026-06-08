using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

internal abstract class TranslationPackage
{
	private List<XliffFile> files;

	private Dictionary<string, XliffFile> filesTable;

	private Dictionary<Guid, List<Guid>> webListIdsTable;

	private ReadOnlyCollection<XliffFile> cachedListItemFiles;

	private ReadOnlyCollection<XliffFile> cachedTermSetItemFiles;

	private long cachedLength;

	internal abstract bool IsReadOnly { get; }

	internal long Length
	{
		get
		{
			EnsureCachedMembers();
			return cachedLength;
		}
	}

	internal virtual ReadOnlyCollection<XliffFile> DiscardedFiles => new ReadOnlyCollection<XliffFile>(new List<XliffFile>());

	internal ReadOnlyCollection<XliffFile> AllFiles => new ReadOnlyCollection<XliffFile>(Files);

	internal ReadOnlyCollection<XliffFile> ListItemFiles
	{
		get
		{
			EnsureCachedMembers();
			return cachedListItemFiles;
		}
	}

	internal ReadOnlyCollection<XliffFile> TermSetItemFiles
	{
		get
		{
			EnsureCachedMembers();
			return cachedTermSetItemFiles;
		}
	}

	internal ReadOnlyCollection<Guid> WebIds => new ReadOnlyCollection<Guid>(new List<Guid>(WebListIdsTable.Keys));

	protected bool Dirty { get; set; }

	protected List<XliffFile> Files => files;

	protected Dictionary<string, XliffFile> FilesTable => filesTable;

	protected Dictionary<Guid, List<Guid>> WebListIdsTable => webListIdsTable;

	protected TranslationPackage()
	{
		Dirty = true;
		files = new List<XliffFile>();
		filesTable = new Dictionary<string, XliffFile>();
		webListIdsTable = new Dictionary<Guid, List<Guid>>();
	}

	internal static TranslationPackage Create()
	{
		return WritableTranslationPackage.Create();
	}

	internal static TranslationPackage ReadFrom(Stream stream, string startingKey = null)
	{
		CommonUtilities.ConfirmNotNull((object)stream, "stream");
		return ReadOnlyTranslationPackage.ReadFrom(stream, startingKey);
	}

	internal void WriteTo(Stream stream)
	{
		CommonUtilities.ConfirmNotNull((object)stream, "stream");
		using XliffWriter xliffWriter = new XliffWriter(stream);
		xliffWriter.WriteXliffStartElement();
		foreach (XliffFile file in Files)
		{
			xliffWriter.WriteXliffFile(file);
		}
		xliffWriter.WriteXliffEndElement();
	}

	internal static string GetKey(XliffFile file)
	{
		CommonUtilities.ConfirmNotNull((object)file, "file");
		string result = null;
		if (file.HeaderElement.HeaderType == XliffHeaderType.ListItem)
		{
			result = file.Original.ToString();
		}
		else if (file.HeaderElement.HeaderType == XliffHeaderType.TermSetItem)
		{
			result = file.TermSetItemHeader.TermSetId.ToString() + "." + file.Original.ToString();
		}
		else
		{
			ULS.SendTraceTag(1639366u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "TranslationPackage.GetKey: File has unrecognized type.  (Original: {0})", file.Original);
		}
		return result;
	}

	internal abstract bool AddFile(XliffFile file);

	internal ReadOnlyCollection<Guid> GetListIds(Guid webId)
	{
		return new ReadOnlyCollection<Guid>(WebListIdsTable[webId]);
	}

	internal ReadOnlyCollection<XliffExternalFile> GetSourceBinaryExternalFiles()
	{
		List<XliffExternalFile> list = new List<XliffExternalFile>();
		foreach (XliffBinUnit binUnit in GetBinUnits())
		{
			if (binUnit.SourceElement != null && binUnit.SourceElement.File is XliffExternalFile item)
			{
				list.Add(item);
			}
		}
		return new ReadOnlyCollection<XliffExternalFile>(list);
	}

	internal ReadOnlyCollection<XliffExternalFile> GetBinaryExternalFiles()
	{
		List<XliffExternalFile> list = new List<XliffExternalFile>();
		foreach (XliffBinUnit binUnit in GetBinUnits())
		{
			if (binUnit.SourceElement != null && binUnit.SourceElement.File is XliffExternalFile item)
			{
				list.Add(item);
			}
			if (binUnit.TargetElement != null && binUnit.TargetElement.File is XliffExternalFile item2)
			{
				list.Add(item2);
			}
		}
		return new ReadOnlyCollection<XliffExternalFile>(list);
	}

	internal void EnsureNoDiscardedFiles()
	{
		if (DiscardedFiles.Count != 0)
		{
			throw new InvalidOperationException(TranslationResources.GetFormattedString("ErrorXliffReaderRequiredNotesMissing", DiscardedFiles[0].Original));
		}
	}

	internal void EnsureSingleWebAndList()
	{
		ReadOnlyCollection<Guid> webIds = WebIds;
		bool flag = webIds.Count <= 1;
		if (webIds.Count == 1)
		{
			flag = GetListIds(webIds[0]).Count <= 1;
		}
		if (!flag)
		{
			ULS.SendTraceTag(1639367u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.High, "XliffReader.EnsureSingleWebAndList: All files in translation package must be in the same list.");
			throw new InvalidOperationException(TranslationResources.GetString("ErrorXliffReaderItemsFromMultipleLists"));
		}
	}

	protected void StoreHeaderIds(XliffFile file)
	{
		if (file.HeaderElement.HeaderType != XliffHeaderType.ListItem)
		{
			return;
		}
		if (WebListIdsTable.TryGetValue(file.ListItemHeader.WebId, out var value))
		{
			if (!value.Contains(file.ListItemHeader.ListId))
			{
				value.Add(file.ListItemHeader.ListId);
			}
		}
		else
		{
			value = new List<Guid>();
			value.Add(file.ListItemHeader.ListId);
			WebListIdsTable.Add(file.ListItemHeader.WebId, value);
		}
	}

	private List<XliffBinUnit> GetBinUnits()
	{
		List<XliffBinUnit> list = new List<XliffBinUnit>();
		foreach (XliffFile allFile in AllFiles)
		{
			if (allFile.BodyElement != null)
			{
				List<XliffBinUnit> binUnitElements = allFile.BodyElement.BinUnitElements;
				if (binUnitElements != null)
				{
					list.AddRange(binUnitElements);
				}
			}
		}
		return list;
	}

	private void EnsureCachedMembers()
	{
		if (!Dirty)
		{
			return;
		}
		cachedLength = XliffRoot.Length;
		List<XliffFile> list = new List<XliffFile>();
		List<XliffFile> list2 = new List<XliffFile>();
		checked
		{
			foreach (XliffFile file in Files)
			{
				cachedLength += file.Length;
				if (file.HeaderElement.HeaderType == XliffHeaderType.ListItem)
				{
					list.Add(file);
				}
				else if (file.HeaderElement.HeaderType == XliffHeaderType.TermSetItem)
				{
					list2.Add(file);
				}
			}
			foreach (XliffFile discardedFile in DiscardedFiles)
			{
				cachedLength += discardedFile.Length;
			}
			cachedListItemFiles = new ReadOnlyCollection<XliffFile>(list);
			cachedTermSetItemFiles = new ReadOnlyCollection<XliffFile>(list2);
			Dirty = false;
		}
	}
}
