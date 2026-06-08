using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.Util;

internal sealed class FilePathUtils
{
	private const int bufferSize = 255;

	private static readonly char[] fileSeperators = new char[2] { '\\', '/' };

	private static readonly string[] crgstrUrlHexValue = new string[256]
	{
		"%00", "%01", "%02", "%03", "%04", "%05", "%06", "%07", "%08", "%09",
		"%0A", "%0B", "%0C", "%0D", "%0E", "%0F", "%10", "%11", "%12", "%13",
		"%14", "%15", "%16", "%17", "%18", "%19", "%1A", "%1B", "%1C", "%1D",
		"%1E", "%1F", "%20", "%21", "%22", "%23", "%24", "%25", "%26", "%27",
		"%28", "%29", "%2A", "%2B", "%2C", "%2D", "%2E", "%2F", "%30", "%31",
		"%32", "%33", "%34", "%35", "%36", "%37", "%38", "%39", "%3A", "%3B",
		"%3C", "%3D", "%3E", "%3F", "%40", "%41", "%42", "%43", "%44", "%45",
		"%46", "%47", "%48", "%49", "%4A", "%4B", "%4C", "%4D", "%4E", "%4F",
		"%50", "%51", "%52", "%53", "%54", "%55", "%56", "%57", "%58", "%59",
		"%5A", "%5B", "%5C", "%5D", "%5E", "%5F", "%60", "%61", "%62", "%63",
		"%64", "%65", "%66", "%67", "%68", "%69", "%6A", "%6B", "%6C", "%6D",
		"%6E", "%6F", "%70", "%71", "%72", "%73", "%74", "%75", "%76", "%77",
		"%78", "%79", "%7A", "%7B", "%7C", "%7D", "%7E", "%7F", "%80", "%81",
		"%82", "%83", "%84", "%85", "%86", "%87", "%88", "%89", "%8A", "%8B",
		"%8C", "%8D", "%8E", "%8F", "%90", "%91", "%92", "%93", "%94", "%95",
		"%96", "%97", "%98", "%99", "%9A", "%9B", "%9C", "%9D", "%9E", "%9F",
		"%A0", "%A1", "%A2", "%A3", "%A4", "%A5", "%A6", "%A7", "%A8", "%A9",
		"%AA", "%AB", "%AC", "%AD", "%AE", "%AF", "%B0", "%B1", "%B2", "%B3",
		"%B4", "%B5", "%B6", "%B7", "%B8", "%B9", "%BA", "%BB", "%BC", "%BD",
		"%BE", "%BF", "%C0", "%C1", "%C2", "%C3", "%C4", "%C5", "%C6", "%C7",
		"%C8", "%C9", "%CA", "%CB", "%CC", "%CD", "%CE", "%CF", "%D0", "%D1",
		"%D2", "%D3", "%D4", "%D5", "%D6", "%D7", "%D8", "%D9", "%DA", "%DB",
		"%DC", "%DD", "%DE", "%DF", "%E0", "%E1", "%E2", "%E3", "%E4", "%E5",
		"%E6", "%E7", "%E8", "%E9", "%EA", "%EB", "%EC", "%ED", "%EE", "%EF",
		"%F0", "%F1", "%F2", "%F3", "%F4", "%F5", "%F6", "%F7", "%F8", "%F9",
		"%FA", "%FB", "%FC", "%FD", "%FE", "%FF"
	};

	internal static void VerifySolutionFileName(string solutionFilePath)
	{
		if (solutionFilePath == null)
		{
			throw new ArgumentNullException("solutionFilePath");
		}
		if (!TryVerifySolutionFileName(solutionFilePath, allowUnicode: true, requireXsnExtension: true))
		{
			string fileName = Path.GetFileName(solutionFilePath);
			throw new InfoPathException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FileNameContainsInvalidCharsError, InfoPathResourceManager.Conversion.None), new object[1] { fileName }));
		}
	}

	internal static bool TryVerifySolutionFileName(string solutionFilePath, bool allowUnicode, bool requireXsnExtension)
	{
		string fileName = Path.GetFileName(solutionFilePath);
		Regex regex = new Regex("^[a-zA-Z0-9_\\-\\.]+$");
		Regex regex2 = new Regex("^.+\\.[xX][sS][nN]$");
		if (!allowUnicode && !regex.IsMatch(fileName))
		{
			return false;
		}
		if (requireXsnExtension && !regex2.IsMatch(fileName))
		{
			return false;
		}
		if (SPUrlUtility.IndexOfIllegalCharInUrlLeafName(fileName) >= 0)
		{
			return false;
		}
		return true;
	}

	internal static string ConvertToAbsoluteFileName(string sourceName, InfoPathResourceManager.Ids fileNotFoundMessageId)
	{
		return ConvertToAbsoluteFileName(sourceName, verifyExistance: true, fileNotFoundMessageId);
	}

	internal static string ConvertToAbsoluteFileName(string sourceName, bool verifyExistance, InfoPathResourceManager.Ids fileNotFoundMessageId)
	{
		try
		{
			if (!Path.IsPathRooted(sourceName))
			{
				string currentDirectory = Environment.CurrentDirectory;
				sourceName = Path.Combine(currentDirectory, sourceName);
			}
		}
		catch (ArgumentException)
		{
			throw new InfoPathException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(fileNotFoundMessageId), new object[1] { sourceName }));
		}
		if (verifyExistance && !File.Exists(sourceName))
		{
			throw new InfoPathException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(fileNotFoundMessageId), new object[1] { sourceName }));
		}
		return sourceName;
	}

	private FilePathUtils()
	{
	}

	internal static void SplitFilePath(string fileLocation, out string filePath, out string fileName)
	{
		filePath = string.Empty;
		fileName = string.Empty;
		if (fileLocation == null || fileLocation.Length == 0)
		{
			return;
		}
		int num = fileLocation.LastIndexOfAny(fileSeperators);
		if (num != -1)
		{
			if (num < fileLocation.Length - 1)
			{
				filePath = fileLocation.Substring(0, num);
				fileName = fileLocation.Substring(num + 1);
			}
		}
		else
		{
			filePath = string.Empty;
			fileName = fileLocation;
		}
	}

	internal static string GetFileNameFromUri(string fileLocation)
	{
		fileLocation = GetDisplayFormat(fileLocation);
		SplitFilePath(fileLocation, out var _, out var fileName);
		return fileName;
	}

	internal static string GetFileNameFromUriNoEncoding(string fileLocation)
	{
		fileLocation = GetDisplayFormatNoEncoding(fileLocation);
		SplitFilePath(fileLocation, out var _, out var fileName);
		return fileName;
	}

	internal static string GetFolderPath(Uri targetUri)
	{
		StringBuilder stringBuilder = new StringBuilder(targetUri.GetLeftPart(UriPartial.Authority));
		for (int i = 0; i < targetUri.Segments.Length - 1; i++)
		{
			stringBuilder.Append(targetUri.Segments[i]);
		}
		string text = stringBuilder.ToString();
		return text.TrimEnd('/');
	}

	internal static string GetDisplayFormat(string location)
	{
		return SPHttpUtility.HtmlEncode(GetDisplayFormatNoEncoding(location));
	}

	internal static string GetDisplayFormatNoEncoding(string location)
	{
		if (Uri.TryCreate(location, UriKind.RelativeOrAbsolute, out var result))
		{
			location = result.ToString();
		}
		return location;
	}

	internal static string GetFolderFromUri(string folderUri)
	{
		string result = string.Empty;
		if (folderUri != null && folderUri.Length != 0)
		{
			int num = folderUri.LastIndexOfAny(fileSeperators);
			if (num != -1 && num <= folderUri.Length - 1)
			{
				result = folderUri.Substring(0, num);
			}
		}
		return result;
	}

	internal static void AddFileDownloadHttpHeader(HttpContext context, string fileName)
	{
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Invalid comparison between Unknown and I4
		HttpResponse response = context.Response;
		string path = fileName.Replace('\n', ' ').Replace('\t', ' ').Replace(';', ' ');
		string extension = Path.GetExtension(path);
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path);
		bool flag = true;
		SPWebApplication val = null;
		SPSite val2 = SiteAndWebCache.Fetch().EnsureRequestSite();
		BrowserType type = Browser.DetectBrowser(context, 0).Type;
		string text3;
		if (type == BrowserType.IE)
		{
			string text = UrlEncodeForFilename(fileNameWithoutExtension, 128);
			string text2 = UrlEncodeForFilename(extension, 128);
			text3 = ((!string.IsNullOrEmpty(extension)) ? StrMimeType(text2) : "application/octet-stream");
			response.AppendHeader("Content-Type", text3);
			response.AppendHeader("Content-Disposition", string.Format(CultureInfo.InvariantCulture, "attachment;filename=\"{0}\"", new object[1] { text + text2 }));
		}
		else
		{
			string text4 = HttpEncodingUtility.UrlPathEncode(fileNameWithoutExtension);
			string text5 = HttpEncodingUtility.UrlPathEncode(extension);
			text3 = ((!string.IsNullOrEmpty(extension)) ? StrMimeType(text5) : "application/octet-stream");
			response.AppendHeader("Content-Disposition", string.Format(CultureInfo.InvariantCulture, "attachment;filename=\"{0}\"", new object[1] { text4 + text5 }));
		}
		if (val2 != null)
		{
			val = val2.WebApplication;
		}
		bool flag2 = (SPPersistedObject)(object)val == (SPPersistedObject)null || (int)val.BrowserFileHandling == 1;
		if (flag2)
		{
			response.AppendHeader("X-Content-Type-Options", "nosniff");
		}
		if (flag2 && ((SPPersistedObject)(object)val == (SPPersistedObject)null || !val.AllowedInlineDownloadedMimeTypes.Contains(text3)))
		{
			response.AppendHeader("X-Download-Options", "noopen");
		}
	}

	internal static string StrMimeType(string strExt)
	{
		return GetMimeType1(strExt);
	}

	internal static string GetMimeType1(string strExt)
	{
		switch (strExt.ToUpper(CultureInfo.InvariantCulture))
		{
		case ".ACCDB":
		case ".ACCDE":
			return "application/msaccess";
		case ".BMP":
			return "image/bmp";
		case ".CSS":
			return "text/css";
		case ".CSV":
		case ".XLS":
			return "application/vnd.ms-excel";
		case ".DOC":
			return "application/msword";
		case ".DOCM":
			return "application/vnd.ms-word.document.macroEnabled.12";
		case ".DOCX":
			return "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
		case ".DOTM":
			return "application/vnd.ms-word.template.macroEnabled.12";
		case ".DOTX":
			return "application/vnd.openxmlformats-officedocument.wordprocessingml.template";
		case ".GIF":
			return "image/gif";
		case ".HTM":
		case ".HTML":
			return "text/html";
		case ".ICS":
			return "text/calendar";
		case ".JPE":
		case ".JPEG":
		case ".JPG":
			return "image/jpeg";
		default:
			return GetMimeType2(strExt);
		}
	}

	internal static string GetMimeType2(string strExt)
	{
		switch (strExt.ToUpper(CultureInfo.InvariantCulture))
		{
		case ".MDB":
			return "application/msaccess";
		case ".MHT":
			return "message/rfc822";
		case ".MPP":
			return "application/vnd.ms-project";
		case ".ONE":
			return "application/msonenote";
		case ".PDF":
			return "application/pdf";
		case ".PPS":
		case ".PPT":
			return "application/vnd.ms-powerpoint";
		case ".POTM":
			return "application/vnd.ms-powerpoint.template.macroEnabled.12";
		case ".POTX":
			return "application/vnd.openxmlformats-officedocument.presentationml.template";
		case ".PPSM":
			return "application/vnd.ms-powerpoint.slideshow.macroEnabled.12";
		case ".PPSX":
			return "application/vnd.openxmlformats-officedocument.presentationml.slideshow";
		case ".PPTM":
			return "application/vnd.ms-powerpoint.presentation.macroEnabled.12";
		case ".PPTX":
			return "application/vnd.openxmlformats-officedocument.presentationml.presentation";
		case ".PS":
			return "application/postscript";
		case ".PUB":
			return "application/vnd.ms-publisher";
		default:
			return GetMimeType3(strExt);
		}
	}

	internal static string GetMimeType3(string strExt)
	{
		switch (strExt.ToUpper(CultureInfo.InvariantCulture))
		{
		case ".RTF":
			return "application/msword";
		case ".SWF":
			return "application/x-shockwave-flash";
		case ".THMX":
			return "application/vnd.ms-officetheme";
		case ".TXT":
			return "text/plain";
		case ".VDX":
		case ".VSD":
		case ".VSS":
		case ".VSX":
		case ".VST":
		case ".VTX":
			return "application/vnd.visio";
		case ".VDW":
			return "application/vnd.visio.webdrawing";
		case ".VSDX":
			return "application/vnd.ms-visio.drawing";
		case ".VSDM":
			return "application/vnd.ms-visio.drawing.macroEnabled";
		case ".VSSX":
			return "application/vnd.ms-visio.stencil";
		case ".VSSM":
			return "application/vnd.ms-visio.stencil.macroEnabled";
		case ".VSTX":
			return "application/vnd.ms-visio.template";
		case ".VSTM":
			return "application/vnd.ms-visio.template.macroEnabled";
		case ".XLXB":
			return "application/vnd.ms-excel.sheet.binary.macroEnabled.12";
		case ".XLSM":
			return "application/vnd.ms-excel.sheet.macroEnabled.12";
		case ".XLSX":
			return "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
		case ".XLTX":
			return "application/vnd.openxmlformats-officedocument.spreadsheetml.template";
		case ".XLTM":
			return "application/vnd.ms-excel.template.macroEnabled.12";
		case ".XML":
			return "text/xml";
		case ".XPS":
			return "application/vnd.ms-xpsdocument";
		case ".XSN":
			return "application/ms-infopath.xml";
		default:
			return "application/octet-stream";
		}
	}

	internal static string UrlEncodeForFilename(string str, int lengthLimit)
	{
		if (str == null)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder(255);
		string text = "";
		for (int i = 0; i < str.Length && stringBuilder.Length < lengthLimit; i++)
		{
			char c = str[i];
			bool fUsedNextChar = false;
			if (c <= '\u007f')
			{
				switch (c)
				{
				case ' ':
				case '"':
				case '#':
				case '%':
				case '&':
				case '\'':
				case ':':
				case ';':
				case '<':
				case '=':
				case '>':
				case '?':
					break;
				case '!':
				case '$':
				case '(':
				case ')':
				case '*':
				case '+':
				case ',':
				case '-':
				case '.':
				case '/':
				case '0':
				case '1':
				case '2':
				case '3':
				case '4':
				case '5':
				case '6':
				case '7':
				case '8':
				case '9':
				case '@':
				case 'A':
				case 'B':
				case 'C':
				case 'D':
				case 'E':
				case 'F':
				case 'G':
				case 'H':
				case 'I':
				case 'J':
				case 'K':
				case 'L':
				case 'M':
				case 'N':
				case 'O':
				case 'P':
				case 'Q':
				case 'R':
				case 'S':
				case 'T':
				case 'U':
				case 'V':
				case 'W':
				case 'X':
				case 'Y':
				case 'Z':
				case '[':
				case '\\':
				case ']':
				case '^':
				case '_':
				case '`':
				case 'a':
				case 'b':
				case 'c':
				case 'd':
				case 'e':
				case 'f':
				case 'g':
				case 'h':
				case 'i':
				case 'j':
				case 'k':
				case 'l':
				case 'm':
				case 'n':
				case 'o':
				case 'p':
				case 'q':
				case 'r':
				case 's':
				case 't':
				case 'u':
				case 'v':
				case 'w':
				case 'x':
				case 'y':
				case 'z':
				case '{':
				case '|':
				case '}':
				case '~':
					stringBuilder.Append(c);
					continue;
				default:
					continue;
				}
			}
			text = UrlEncodeUnicodeChar(str[i], (i < str.Length - 1) ? str[i + 1] : '\0', out fUsedNextChar);
			if (text.Length + stringBuilder.Length > lengthLimit)
			{
				break;
			}
			stringBuilder.Append(text);
			if (fUsedNextChar)
			{
				i++;
			}
		}
		return stringBuilder.ToString();
	}

	private static string UrlEncodeUnicodeChar(char ch, char chNext, out bool fUsedNextChar)
	{
		int num = 192;
		int num2 = 224;
		int num3 = 240;
		int num4 = 128;
		int num5 = 55296;
		int num6 = 64512;
		int num7 = 65536;
		StringBuilder stringBuilder = new StringBuilder(12);
		fUsedNextChar = false;
		int num8 = ch;
		if (num8 <= 127)
		{
			stringBuilder.Append(crgstrUrlHexValue[num8]);
		}
		else if (num8 <= 2047)
		{
			int num9 = num | (num8 >> 6);
			stringBuilder.Append(crgstrUrlHexValue[num9]);
			num9 = num4 | (num8 & 0x3F);
			stringBuilder.Append(crgstrUrlHexValue[num9]);
		}
		else if ((num8 & num6) != num5)
		{
			int num9 = num2 | (num8 >> 12);
			stringBuilder.Append(crgstrUrlHexValue[num9]);
			num9 = num4 | ((num8 & 0xFC0) >> 6);
			stringBuilder.Append(crgstrUrlHexValue[num9]);
			num9 = num4 | (num8 & 0x3F);
			stringBuilder.Append(crgstrUrlHexValue[num9]);
		}
		else if (chNext != 0)
		{
			num8 = (num8 & 0x3FF) << 10;
			fUsedNextChar = true;
			num8 |= chNext & 0x3FF;
			num8 += num7;
			int num9 = num3 | (num8 >> 18);
			stringBuilder.Append(crgstrUrlHexValue[num9]);
			num9 = num4 | ((num8 & 0x3F000) >> 12);
			stringBuilder.Append(crgstrUrlHexValue[num9]);
			num9 = num4 | ((num8 & 0xFC0) >> 6);
			stringBuilder.Append(crgstrUrlHexValue[num9]);
			num9 = num4 | (num8 & 0x3F);
			stringBuilder.Append(crgstrUrlHexValue[num9]);
		}
		return stringBuilder.ToString();
	}
}
