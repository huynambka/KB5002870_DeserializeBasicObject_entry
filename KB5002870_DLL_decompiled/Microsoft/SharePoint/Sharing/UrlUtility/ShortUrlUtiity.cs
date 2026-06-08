using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Sharing.UrlUtility;

internal class ShortUrlUtiity
{
	private static Dictionary<string, string> hintInfoDictionary;

	private static Dictionary<string, string> progIdInfoDictionary;

	private static Guid LORSupportsFolderKillswitch = new Guid("2D9FBA6B-A11D-4A3D-8FD8-ABCCA8AC922A");

	private static Guid LORSupportsWordKillswitch = new Guid("18C49E11-3236-4873-8EB3-D15FD6002CD2");

	private static Guid LORSupportsExcelKillswitch = new Guid("7976BB49-789B-4A96-9A87-8869A1C86E58");

	private static Guid LORSupportsPowerPointKillswitch = new Guid("7B691E54-7EE0-4CD2-BBBB-C14EA0682BD6");

	private static Guid LORSupportsOneNoteKillswitch = new Guid("DE2228FB-7FA1-4150-91FF-2FDB03296271");

	private static Guid LORSupportsPhotoKillswitch = new Guid("2E4FA404-DB8B-4197-9D2C-061E06F0734E");

	private static Guid LORSupportsVideoKillswitch = new Guid("AA368FD4-E693-44EB-8CD9-A4D847AB7A15");

	private static Guid LORSupportsTextFileKillswitch = new Guid("44E27E37-EC81-47DD-B945-91A1CEB937DB");

	private static Guid LORSupportsPDFKillswitch = new Guid("80313721-613F-4F7B-9E06-05CCC4E34930");

	private static Guid LORSupportsWhiteboardKillswitch = new Guid("C119E4EC-DF60-4337-A71D-496B6D125BF2");

	private static readonly ProgIdHintInfo[] _progIdHintInfoArray = new ProgIdHintInfo[4]
	{
		new ProgIdHintInfo(new string[4] { "Excel.Sheet", "ODC.Cube", "ODC.Database", "ODC.Table" }, "x"),
		new ProgIdHintInfo(new string[1] { "Onenote.Notebook" }, "o"),
		new ProgIdHintInfo(new string[1] { "PowerPoint.Slide" }, "p"),
		new ProgIdHintInfo(new string[1] { "Word.Document" }, "w")
	};

	private static readonly FileHintInfo[] _hintInfoArray = new FileHintInfo[9]
	{
		new FileHintInfo(new string[38]
		{
			"JPG", "JPEG", "JPE", "GIF", "PNG", "BMP", "TIFF", "TIF", "ICO", "DIB",
			"JFIF", "JIF", "JFI", "WDP", "PANO", "RAW", "ARW", "CR2", "CRW", "DCR",
			"DNG", "ERF", "KDC", "MRW", "NEF", "ORF", "PEF", "PTX", "RAF", "SRF",
			"SR2", "X3F", "DDS", "PCT", "PICT", "PNS", "PSD", "TGA"
		}, "i"),
		new FileHintInfo(new string[31]
		{
			"MPG", "AVI", "MP4", "3GP", "WLMP", "WMX", "DVR-MS", "M1V", "MOD", "MP2",
			"MPE", "MPV", "MPV2", "MP2V", "VOB", "WM", "QT", "MM4P", "MPA", "FLV",
			"MOV", "MPEG", "WMV", "ASF", "M4V", "MKV", "MTS", "OGG", "SWF", "TS",
			"WEBM"
		}, "v"),
		new FileHintInfo(new string[8] { "DOC", "DOCX", "DOCM", "DOT", "DOTM", "DOTX", "ODT", "RTF" }, "w"),
		new FileHintInfo(new string[13]
		{
			"XLS", "XLSX", "XLSB", "XLSM", "XLTX", "XLT", "XLAM", "XLA", "XLL", "XLTM",
			"ODS", "XLTB", "CSV"
		}, "x"),
		new FileHintInfo(new string[12]
		{
			"PPT", "PPTX", "PPS", "PPSX", "PPTM", "POT", "PPSM", "POTX", "POTM", "PPAM",
			"PPA", "ODP"
		}, "p"),
		new FileHintInfo(new string[7] { "ONE", "ONETMP", "ONEBIN", "ONEPKG", "MS-ONE-STUB", "ONETOC", "ONETOC2" }, "o"),
		new FileHintInfo(new string[5] { "TXT", "HWP", "MD", "README", "TEXT" }, "t"),
		new FileHintInfo(new string[1] { "PDF" }, "b"),
		new FileHintInfo(new string[1] { "WBX" }, "bd")
	};

	public static string GetHintByFileExtensionName(string fileExtensionName)
	{
		if (string.IsNullOrEmpty(fileExtensionName))
		{
			ULS.SendTraceTag(23445601u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "UrlFormatFactory.GetHintByFileExtensionName(): fileExtensionName is null or empty.");
			return "u";
		}
		if (hintInfoDictionary == null)
		{
			hintInfoDictionary = BuildHintInfoDictionary();
		}
		if (hintInfoDictionary.ContainsKey(fileExtensionName))
		{
			ULS.SendTraceTag(23445602u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "UrlFormatFactory.GetHintByFileExtensionName(): fileExtensionName is supported.");
			return hintInfoDictionary[fileExtensionName];
		}
		return "u";
	}

	internal static string GetHintByProgId(string progId)
	{
		if (string.IsNullOrEmpty(progId))
		{
			ULS.SendTraceTag(24127701u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "UrlFormatFactory.GetHintByProgId(): progId is null or empty.");
			return "u";
		}
		progId = progId.ToUpperInvariant();
		if (progIdInfoDictionary == null)
		{
			progIdInfoDictionary = BuildProgIdInfoDictionary();
		}
		if (progIdInfoDictionary.ContainsKey(progId))
		{
			ULS.SendTraceTag(24127702u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "UrlFormatFactory.GetHintByFileExtensionName(): Find prog Id in prog Id dictionary.");
			return progIdInfoDictionary[progId];
		}
		return "u";
	}

	internal static string GetFileOrFolderTypeHint(SPListItem listItem)
	{
		return GetFileOrFolderTypeHint(listItem.Name, listItem.FileSystemObjectType, listItem.ProgId);
	}

	internal static string GetFileOrFolderTypeHint(string name, SPFileSystemObjectType spFileSystemObjectType, string progId)
	{
		switch (spFileSystemObjectType)
		{
		case SPFileSystemObjectType.Folder:
			if (!string.IsNullOrEmpty(progId) && progId.Equals("OneNote.Notebook", StringComparison.OrdinalIgnoreCase))
			{
				return CheckHintAvailability("o");
			}
			return CheckHintAvailability("f");
		case SPFileSystemObjectType.File:
			if (!string.IsNullOrEmpty(progId))
			{
				string hintByProgId = GetHintByProgId(progId);
				if (hintByProgId != "u")
				{
					return CheckHintAvailability(hintByProgId);
				}
			}
			if (!string.IsNullOrEmpty(name))
			{
				string formattedExtension = GetFormattedExtension(name);
				return CheckHintAvailability(GetHintByFileExtensionName(formattedExtension));
			}
			break;
		}
		return string.Empty;
	}

	private static string CheckHintAvailability(string hint)
	{
		if ((hint == "b" && SPKillSwitch.IsActivated(LORSupportsPDFKillswitch, "1/1/2018", "Links Open Rights supports PDF.")) || (hint == "f" && SPKillSwitch.IsActivated(LORSupportsFolderKillswitch, "1/1/2018", "Links Open Rights supports folder.")) || (hint == "i" && SPKillSwitch.IsActivated(LORSupportsPhotoKillswitch, "1/1/2018", "Links Open Rights supports Photo.")) || (hint == "o" && SPKillSwitch.IsActivated(LORSupportsOneNoteKillswitch, "1/1/2018", "Links Open Rights supports OneNote.")) || (hint == "p" && SPKillSwitch.IsActivated(LORSupportsPowerPointKillswitch, "1/1/2018", "Links Open Rights supports PowerPoint.")) || (hint == "t" && SPKillSwitch.IsActivated(LORSupportsTextFileKillswitch, "1/1/2018", "Links Open Rights supports TextFile.")) || (hint == "v" && SPKillSwitch.IsActivated(LORSupportsVideoKillswitch, "1/1/2018", "Links Open Rights supports Video.")) || (hint == "w" && SPKillSwitch.IsActivated(LORSupportsWordKillswitch, "1/1/2018", "Links Open Rights supports Word.")) || (hint == "x" && SPKillSwitch.IsActivated(LORSupportsExcelKillswitch, "1/1/2018", "Links Open Rights supports Excel.")) || (hint == "bd" && SPKillSwitch.IsActivated(LORSupportsWhiteboardKillswitch, "1/1/2018", "Links Open Rights supports Whiteboard.")))
		{
			return string.Empty;
		}
		return hint;
	}

	private static string GetFormattedExtension(string filename)
	{
		string result = null;
		if (!string.IsNullOrEmpty(filename))
		{
			try
			{
				result = Path.GetExtension(filename);
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(23445603u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "GetFormattedExtension : Exception encountered: '{0}'.", ex.ToString());
				result = null;
			}
			if (!string.IsNullOrEmpty(result))
			{
				result = result.Substring(1);
				result = result.ToUpperInvariant();
			}
			else
			{
				result = null;
			}
		}
		return result;
	}

	private static Dictionary<string, string> BuildHintInfoDictionary()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		FileHintInfo[] hintInfoArray = _hintInfoArray;
		foreach (FileHintInfo fileHintInfo in hintInfoArray)
		{
			string[] extensions = fileHintInfo.Extensions;
			foreach (string key in extensions)
			{
				dictionary[key] = fileHintInfo.Hint;
			}
		}
		return dictionary;
	}

	private static Dictionary<string, string> BuildProgIdInfoDictionary()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		ProgIdHintInfo[] progIdHintInfoArray = _progIdHintInfoArray;
		foreach (ProgIdHintInfo progIdHintInfo in progIdHintInfoArray)
		{
			string[] progIds = progIdHintInfo.ProgIds;
			foreach (string text in progIds)
			{
				dictionary[text.ToUpperInvariant()] = progIdHintInfo.Hint;
			}
		}
		return dictionary;
	}
}
