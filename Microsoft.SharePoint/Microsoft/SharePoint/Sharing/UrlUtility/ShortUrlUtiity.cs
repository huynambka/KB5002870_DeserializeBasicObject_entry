using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Sharing.UrlUtility
{
	// Token: 0x02001E14 RID: 7700
	internal class ShortUrlUtiity
	{
		// Token: 0x06012F78 RID: 77688 RVA: 0x0074C72C File Offset: 0x0074A92C
		public static string GetHintByFileExtensionName(string fileExtensionName)
		{
			if (string.IsNullOrEmpty(fileExtensionName))
			{
				ULS.SendTraceTag(23445601U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "UrlFormatFactory.GetHintByFileExtensionName(): fileExtensionName is null or empty.");
				return "u";
			}
			if (ShortUrlUtiity.hintInfoDictionary == null)
			{
				ShortUrlUtiity.hintInfoDictionary = ShortUrlUtiity.BuildHintInfoDictionary();
			}
			if (ShortUrlUtiity.hintInfoDictionary.ContainsKey(fileExtensionName))
			{
				ULS.SendTraceTag(23445602U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "UrlFormatFactory.GetHintByFileExtensionName(): fileExtensionName is supported.");
				return ShortUrlUtiity.hintInfoDictionary[fileExtensionName];
			}
			return "u";
		}

		// Token: 0x06012F79 RID: 77689 RVA: 0x0074C7A4 File Offset: 0x0074A9A4
		internal static string GetHintByProgId(string progId)
		{
			if (string.IsNullOrEmpty(progId))
			{
				ULS.SendTraceTag(24127701U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "UrlFormatFactory.GetHintByProgId(): progId is null or empty.");
				return "u";
			}
			progId = progId.ToUpperInvariant();
			if (ShortUrlUtiity.progIdInfoDictionary == null)
			{
				ShortUrlUtiity.progIdInfoDictionary = ShortUrlUtiity.BuildProgIdInfoDictionary();
			}
			if (ShortUrlUtiity.progIdInfoDictionary.ContainsKey(progId))
			{
				ULS.SendTraceTag(24127702U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "UrlFormatFactory.GetHintByFileExtensionName(): Find prog Id in prog Id dictionary.");
				return ShortUrlUtiity.progIdInfoDictionary[progId];
			}
			return "u";
		}

		// Token: 0x06012F7A RID: 77690 RVA: 0x0074C822 File Offset: 0x0074AA22
		internal static string GetFileOrFolderTypeHint(SPListItem listItem)
		{
			return ShortUrlUtiity.GetFileOrFolderTypeHint(listItem.Name, listItem.FileSystemObjectType, listItem.ProgId);
		}

		// Token: 0x06012F7B RID: 77691 RVA: 0x0074C83C File Offset: 0x0074AA3C
		internal static string GetFileOrFolderTypeHint(string name, SPFileSystemObjectType spFileSystemObjectType, string progId)
		{
			if (spFileSystemObjectType != SPFileSystemObjectType.Folder)
			{
				if (spFileSystemObjectType == SPFileSystemObjectType.File)
				{
					if (!string.IsNullOrEmpty(progId))
					{
						string hintByProgId = ShortUrlUtiity.GetHintByProgId(progId);
						if (hintByProgId != "u")
						{
							return ShortUrlUtiity.CheckHintAvailability(hintByProgId);
						}
					}
					if (!string.IsNullOrEmpty(name))
					{
						string formattedExtension = ShortUrlUtiity.GetFormattedExtension(name);
						return ShortUrlUtiity.CheckHintAvailability(ShortUrlUtiity.GetHintByFileExtensionName(formattedExtension));
					}
				}
				return string.Empty;
			}
			if (!string.IsNullOrEmpty(progId) && progId.Equals("OneNote.Notebook", StringComparison.OrdinalIgnoreCase))
			{
				return ShortUrlUtiity.CheckHintAvailability("o");
			}
			return ShortUrlUtiity.CheckHintAvailability("f");
		}

		// Token: 0x06012F7C RID: 77692 RVA: 0x0074C8C0 File Offset: 0x0074AAC0
		private static string CheckHintAvailability(string hint)
		{
			if ((hint == "b" && SPKillSwitch.IsActivated(ShortUrlUtiity.LORSupportsPDFKillswitch, "1/1/2018", "Links Open Rights supports PDF.")) || (hint == "f" && SPKillSwitch.IsActivated(ShortUrlUtiity.LORSupportsFolderKillswitch, "1/1/2018", "Links Open Rights supports folder.")) || (hint == "i" && SPKillSwitch.IsActivated(ShortUrlUtiity.LORSupportsPhotoKillswitch, "1/1/2018", "Links Open Rights supports Photo.")) || (hint == "o" && SPKillSwitch.IsActivated(ShortUrlUtiity.LORSupportsOneNoteKillswitch, "1/1/2018", "Links Open Rights supports OneNote.")) || (hint == "p" && SPKillSwitch.IsActivated(ShortUrlUtiity.LORSupportsPowerPointKillswitch, "1/1/2018", "Links Open Rights supports PowerPoint.")) || (hint == "t" && SPKillSwitch.IsActivated(ShortUrlUtiity.LORSupportsTextFileKillswitch, "1/1/2018", "Links Open Rights supports TextFile.")) || (hint == "v" && SPKillSwitch.IsActivated(ShortUrlUtiity.LORSupportsVideoKillswitch, "1/1/2018", "Links Open Rights supports Video.")) || (hint == "w" && SPKillSwitch.IsActivated(ShortUrlUtiity.LORSupportsWordKillswitch, "1/1/2018", "Links Open Rights supports Word.")) || (hint == "x" && SPKillSwitch.IsActivated(ShortUrlUtiity.LORSupportsExcelKillswitch, "1/1/2018", "Links Open Rights supports Excel.")) || (hint == "bd" && SPKillSwitch.IsActivated(ShortUrlUtiity.LORSupportsWhiteboardKillswitch, "1/1/2018", "Links Open Rights supports Whiteboard.")))
			{
				return string.Empty;
			}
			return hint;
		}

		// Token: 0x06012F7D RID: 77693 RVA: 0x0074CA44 File Offset: 0x0074AC44
		private static string GetFormattedExtension(string filename)
		{
			string text = null;
			if (!string.IsNullOrEmpty(filename))
			{
				try
				{
					text = Path.GetExtension(filename);
				}
				catch (ArgumentException ex)
				{
					ULS.SendTraceTag(23445603U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "GetFormattedExtension : Exception encountered: '{0}'.", new object[] { ex.ToString() });
					text = null;
				}
				if (!string.IsNullOrEmpty(text))
				{
					text = text.Substring(1);
					text = text.ToUpperInvariant();
				}
				else
				{
					text = null;
				}
			}
			return text;
		}

		// Token: 0x06012F7E RID: 77694 RVA: 0x0074CABC File Offset: 0x0074ACBC
		private static Dictionary<string, string> BuildHintInfoDictionary()
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (FileHintInfo fileHintInfo in ShortUrlUtiity._hintInfoArray)
			{
				foreach (string text in fileHintInfo.Extensions)
				{
					dictionary[text] = fileHintInfo.Hint;
				}
			}
			return dictionary;
		}

		// Token: 0x06012F7F RID: 77695 RVA: 0x0074CB1C File Offset: 0x0074AD1C
		private static Dictionary<string, string> BuildProgIdInfoDictionary()
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (ProgIdHintInfo progIdHintInfo in ShortUrlUtiity._progIdHintInfoArray)
			{
				foreach (string text in progIdHintInfo.ProgIds)
				{
					dictionary[text.ToUpperInvariant()] = progIdHintInfo.Hint;
				}
			}
			return dictionary;
		}

		// Token: 0x0400C6E2 RID: 50914
		private static Dictionary<string, string> hintInfoDictionary;

		// Token: 0x0400C6E3 RID: 50915
		private static Dictionary<string, string> progIdInfoDictionary;

		// Token: 0x0400C6E4 RID: 50916
		private static Guid LORSupportsFolderKillswitch = new Guid("2D9FBA6B-A11D-4A3D-8FD8-ABCCA8AC922A");

		// Token: 0x0400C6E5 RID: 50917
		private static Guid LORSupportsWordKillswitch = new Guid("18C49E11-3236-4873-8EB3-D15FD6002CD2");

		// Token: 0x0400C6E6 RID: 50918
		private static Guid LORSupportsExcelKillswitch = new Guid("7976BB49-789B-4A96-9A87-8869A1C86E58");

		// Token: 0x0400C6E7 RID: 50919
		private static Guid LORSupportsPowerPointKillswitch = new Guid("7B691E54-7EE0-4CD2-BBBB-C14EA0682BD6");

		// Token: 0x0400C6E8 RID: 50920
		private static Guid LORSupportsOneNoteKillswitch = new Guid("DE2228FB-7FA1-4150-91FF-2FDB03296271");

		// Token: 0x0400C6E9 RID: 50921
		private static Guid LORSupportsPhotoKillswitch = new Guid("2E4FA404-DB8B-4197-9D2C-061E06F0734E");

		// Token: 0x0400C6EA RID: 50922
		private static Guid LORSupportsVideoKillswitch = new Guid("AA368FD4-E693-44EB-8CD9-A4D847AB7A15");

		// Token: 0x0400C6EB RID: 50923
		private static Guid LORSupportsTextFileKillswitch = new Guid("44E27E37-EC81-47DD-B945-91A1CEB937DB");

		// Token: 0x0400C6EC RID: 50924
		private static Guid LORSupportsPDFKillswitch = new Guid("80313721-613F-4F7B-9E06-05CCC4E34930");

		// Token: 0x0400C6ED RID: 50925
		private static Guid LORSupportsWhiteboardKillswitch = new Guid("C119E4EC-DF60-4337-A71D-496B6D125BF2");

		// Token: 0x0400C6EE RID: 50926
		private static readonly ProgIdHintInfo[] _progIdHintInfoArray = new ProgIdHintInfo[]
		{
			new ProgIdHintInfo(new string[] { "Excel.Sheet", "ODC.Cube", "ODC.Database", "ODC.Table" }, "x"),
			new ProgIdHintInfo(new string[] { "Onenote.Notebook" }, "o"),
			new ProgIdHintInfo(new string[] { "PowerPoint.Slide" }, "p"),
			new ProgIdHintInfo(new string[] { "Word.Document" }, "w")
		};

		// Token: 0x0400C6EF RID: 50927
		private static readonly FileHintInfo[] _hintInfoArray = new FileHintInfo[]
		{
			new FileHintInfo(new string[]
			{
				"JPG", "JPEG", "JPE", "GIF", "PNG", "BMP", "TIFF", "TIF", "ICO", "DIB",
				"JFIF", "JIF", "JFI", "WDP", "PANO", "RAW", "ARW", "CR2", "CRW", "DCR",
				"DNG", "ERF", "KDC", "MRW", "NEF", "ORF", "PEF", "PTX", "RAF", "SRF",
				"SR2", "X3F", "DDS", "PCT", "PICT", "PNS", "PSD", "TGA"
			}, "i"),
			new FileHintInfo(new string[]
			{
				"MPG", "AVI", "MP4", "3GP", "WLMP", "WMX", "DVR-MS", "M1V", "MOD", "MP2",
				"MPE", "MPV", "MPV2", "MP2V", "VOB", "WM", "QT", "MM4P", "MPA", "FLV",
				"MOV", "MPEG", "WMV", "ASF", "M4V", "MKV", "MTS", "OGG", "SWF", "TS",
				"WEBM"
			}, "v"),
			new FileHintInfo(new string[] { "DOC", "DOCX", "DOCM", "DOT", "DOTM", "DOTX", "ODT", "RTF" }, "w"),
			new FileHintInfo(new string[]
			{
				"XLS", "XLSX", "XLSB", "XLSM", "XLTX", "XLT", "XLAM", "XLA", "XLL", "XLTM",
				"ODS", "XLTB", "CSV"
			}, "x"),
			new FileHintInfo(new string[]
			{
				"PPT", "PPTX", "PPS", "PPSX", "PPTM", "POT", "PPSM", "POTX", "POTM", "PPAM",
				"PPA", "ODP"
			}, "p"),
			new FileHintInfo(new string[] { "ONE", "ONETMP", "ONEBIN", "ONEPKG", "MS-ONE-STUB", "ONETOC", "ONETOC2" }, "o"),
			new FileHintInfo(new string[] { "TXT", "HWP", "MD", "README", "TEXT" }, "t"),
			new FileHintInfo(new string[] { "PDF" }, "b"),
			new FileHintInfo(new string[] { "WBX" }, "bd")
		};
	}
}
