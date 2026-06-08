using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Web.Services;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

internal class ImagingImpl : SPBaseImpl, IImaging
{
	protected class Base64Encoder
	{
		private char[] CharForByte = new char[64]
		{
			'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J',
			'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T',
			'U', 'V', 'W', 'X', 'Y', 'Z', 'a', 'b', 'c', 'd',
			'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n',
			'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x',
			'y', 'z', '0', '1', '2', '3', '4', '5', '6', '7',
			'8', '9', '+', '/'
		};

		private byte[] m_bytes;

		private int m_index;

		private char[] outBuffer = new char[963];

		public Base64Encoder(byte[] bytes)
		{
			m_bytes = bytes;
		}

		public string EncodeLine()
		{
			if (m_bytes == null || m_index >= m_bytes.Length)
			{
				return null;
			}
			int num = m_index + 720;
			if (num >= m_bytes.Length)
			{
				num = m_bytes.Length;
			}
			int num2 = num % 3;
			int num3 = num / 3 * 3;
			int num4 = 0;
			int num5 = 0;
			while (m_index < num3)
			{
				int num6 = m_bytes[m_index];
				outBuffer[num4] = CharForByte[num6 >> 2];
				num5 = num6 & 3;
				num4++;
				m_index++;
				num6 = m_bytes[m_index];
				outBuffer[num4] = CharForByte[(num5 << 4) | (num6 >> 4)];
				num5 = num6 & 0xF;
				num4++;
				m_index++;
				num6 = m_bytes[m_index];
				outBuffer[num4] = CharForByte[(num5 << 2) | (num6 >> 6)];
				num4++;
				outBuffer[num4] = CharForByte[num6 & 0x3F];
				num4++;
				m_index++;
			}
			if (num2 != 0)
			{
				int num6 = m_bytes[m_index];
				outBuffer[num4] = CharForByte[num6 >> 2];
				num5 = num6 & 3;
				num4++;
				m_index++;
				if (num2 == 2)
				{
					num6 = m_bytes[m_index];
					m_index++;
				}
				else
				{
					num6 = 0;
				}
				outBuffer[num4] = CharForByte[(num5 << 4) | (num6 >> 4)];
				num5 = num6 & 0xF;
				num4++;
				if (num2 == 2)
				{
					outBuffer[num4] = CharForByte[num5 << 2];
				}
				else
				{
					outBuffer[num4] = '=';
				}
				num4++;
				outBuffer[num4] = '=';
				num4++;
			}
			outBuffer[num4++] = '\n';
			outBuffer[num4++] = '\r';
			return new string(outBuffer, 0, num4);
		}
	}

	private const string m_strQueryFields = "<ViewFields><FieldRef Name=\"ID\" /><FieldRef Name=\"Created\" /><FieldRef Name=\"Author\" /><FieldRef Name=\"Modified\" /><FieldRef Name=\"Editor\" /><FieldRef Name=\"FileRef\" /><FieldRef Name=\"FileDirRef\" /><FieldRef Name=\"Last_x0020_Modified\" /><FieldRef Name=\"Created_x0020_Date\" /><FieldRef Name=\"File_x0020_Size\" /><FieldRef Name=\"FSObjType\" /><FieldRef Name=\"Modified_x0020_By\" /><FieldRef Name=\"Created_x0020_By\" /><FieldRef Name=\"FileLeafRef\" /><FieldRef Name=\"EncodedAbsUrl\" /><FieldRef Name=\"BaseName\" /><FieldRef Name=\"File_x0020_Type\" /><FieldRef Name=\"ImageWidth\" /><FieldRef Name=\"ImageHeight\" /><FieldRef Name=\"Description\" /><FieldRef Name=\"Title\" /><FieldRef Name=\"Keywords\" /><FieldRef Name=\"ImageCreateDate\" /></ViewFields>";

	private const string m_strQueryFieldsForXmlOutput = "<ViewFields><FieldRef Name=\"ID\" /><FieldRef Name=\"Author\" /><FieldRef Name=\"Editor\" /><FieldRef Name=\"Created\" /><FieldRef Name=\"Modified\" /><FieldRef Name=\"File_x0020_Size\" /><FieldRef Name=\"FSObjType\" /><FieldRef Name=\"FileLeafRef\" /><FieldRef Name=\"EncodedAbsUrl\" /><FieldRef Name=\"ImageWidth\" /><FieldRef Name=\"ImageHeight\" /><FieldRef Name=\"Description\" /><FieldRef Name=\"Title\" /><FieldRef Name=\"Keywords\" /><FieldRef Name=\"ImageCreateDate\" /></ViewFields>";

	private char[] illegalSTSFileNameChars = new char[14]
	{
		'/', '\\', ':', '*', '?', '"', '<', '>', '|', '#',
		'\t', '{', '}', '%'
	};

	private char[] illegalSTSPathChars = new char[13]
	{
		'\\', ':', '*', '?', '"', '<', '>', '|', '#', '\t',
		'{', '}', '%'
	};

	internal static bool SameStrings(string str1, string str2)
	{
		return 0 == string.Compare(str1, str2, ignoreCase: true, CultureInfo.InvariantCulture);
	}

	private string QueryString(bool fXML, bool fRecursive)
	{
		string text = ((!fRecursive) ? "<View ModerationType=\"Moderator\">" : "<View ModerationType=\"Moderator\" Scope=\"Recursive\">");
		if (fXML)
		{
			return text + "<ViewFields><FieldRef Name=\"ID\" /><FieldRef Name=\"Author\" /><FieldRef Name=\"Editor\" /><FieldRef Name=\"Created\" /><FieldRef Name=\"Modified\" /><FieldRef Name=\"File_x0020_Size\" /><FieldRef Name=\"FSObjType\" /><FieldRef Name=\"FileLeafRef\" /><FieldRef Name=\"EncodedAbsUrl\" /><FieldRef Name=\"ImageWidth\" /><FieldRef Name=\"ImageHeight\" /><FieldRef Name=\"Description\" /><FieldRef Name=\"Title\" /><FieldRef Name=\"Keywords\" /><FieldRef Name=\"ImageCreateDate\" /></ViewFields></View>";
		}
		return text + "<ViewFields><FieldRef Name=\"ID\" /><FieldRef Name=\"Created\" /><FieldRef Name=\"Author\" /><FieldRef Name=\"Modified\" /><FieldRef Name=\"Editor\" /><FieldRef Name=\"FileRef\" /><FieldRef Name=\"FileDirRef\" /><FieldRef Name=\"Last_x0020_Modified\" /><FieldRef Name=\"Created_x0020_Date\" /><FieldRef Name=\"File_x0020_Size\" /><FieldRef Name=\"FSObjType\" /><FieldRef Name=\"Modified_x0020_By\" /><FieldRef Name=\"Created_x0020_By\" /><FieldRef Name=\"FileLeafRef\" /><FieldRef Name=\"EncodedAbsUrl\" /><FieldRef Name=\"BaseName\" /><FieldRef Name=\"File_x0020_Type\" /><FieldRef Name=\"ImageWidth\" /><FieldRef Name=\"ImageHeight\" /><FieldRef Name=\"Description\" /><FieldRef Name=\"Title\" /><FieldRef Name=\"Keywords\" /><FieldRef Name=\"ImageCreateDate\" /></ViewFields></View>";
	}

	public ImagingImpl(WebService webService)
		: base(webService)
	{
	}

	private void ThrowImagingSoapException(string strError, int iCode)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		COMException ex = new COMException(strError, iCode);
		throw new SPException(ex);
	}

	private void ThrowImagingSoapException(int iCode)
	{
		ThrowImagingSoapException("Fault occured", iCode);
	}

	private void ThrowListNotFound(string strListTitle)
	{
		string strError = "The list " + strListTitle + " is not found";
		ThrowImagingSoapException(strError, 1);
	}

	private void ThrowIsNotLibrary(string strListTitle)
	{
		string strError = "The list " + strListTitle + " is not an image library";
		ThrowImagingSoapException(strError, 2);
	}

	private void ThrowItemNotFound(string itemFileName)
	{
		string strError = "Item not found: " + itemFileName;
		ThrowImagingSoapException(strError, 3);
	}

	private void ThrowFolderNotFound(string folderName)
	{
		string strError = "folder not found: " + folderName;
		ThrowImagingSoapException(strError, 4);
	}

	private void ThrowInvalidArgument()
	{
		ThrowImagingSoapException("Invalid argument", 5);
	}

	private void ThrowExceededLimit()
	{
		ThrowImagingSoapException("Size limit exceeded", 5);
	}

	private void ThrowFileExists(string fileName)
	{
		string strError = "file " + fileName + " already exists.";
		ThrowImagingSoapException(strError, 6);
	}

	private void ThrowIllegalFileName(string fileName)
	{
		string strError = "file " + fileName + " contains illegal character(s).";
		ThrowImagingSoapException(strError, 6);
	}

	private void AddXmlAttribute(ref StringBuilder strBuilder, string attributeName, string attributeValue)
	{
		strBuilder.Append(" " + attributeName + "=\"" + EncodeXmlAttribute(attributeValue) + "\"");
	}

	private void AddXmlAttribute(ref string str, string attributeName, string attributeValue)
	{
		string text = str;
		str = text + " " + attributeName + "=\"" + EncodeXmlAttribute(attributeValue) + "\"";
	}

	private void AddXmlAttribute(ref XmlNode node, string attributeName, string attributeValue)
	{
		XmlNode xmlNode = node.OwnerDocument.CreateNode(XmlNodeType.Attribute, attributeName, "");
		xmlNode.Value = attributeValue;
		node.Attributes.SetNamedItem(xmlNode);
	}

	private bool FLegalFileName(string fileName)
	{
		if (0 > fileName.IndexOfAny(illegalSTSFileNameChars))
		{
			return true;
		}
		return false;
	}

	private bool FLegalSubFolderPath(string path)
	{
		if (0 <= path.IndexOfAny(illegalSTSPathChars))
		{
			return false;
		}
		if (0 <= path.IndexOf(".."))
		{
			return false;
		}
		string text = path.ToLower();
		if (text == "forms" || text.StartsWith("forms/"))
		{
			return false;
		}
		if (text == "_t" || text.StartsWith("_t/") || text.IndexOf("/_t/") >= 0 || text.EndsWith("/_t"))
		{
			return false;
		}
		if (text == "_w" || text.StartsWith("_w/") || text.IndexOf("/_w/") >= 0 || text.EndsWith("/_w"))
		{
			return false;
		}
		return true;
	}

	private SPList GetImageLibrary(string strListTitle)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Invalid comparison between Unknown and I4
		SPListCollection lists = base.Web.Lists;
		lists.IncludeRootFolder = true;
		SPList val = null;
		try
		{
			val = lists[strListTitle];
		}
		catch (ArgumentException)
		{
			ThrowListNotFound(strListTitle);
		}
		if (val == null)
		{
			ThrowListNotFound(strListTitle);
		}
		if ((int)val.BaseTemplate != 109)
		{
			ThrowIsNotLibrary(strListTitle);
		}
		return val;
	}

	private SPListItemCollection GetItemCollectionCore(SPList list, SPFolder folder, bool fXML)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		SPDocumentLibrary val = (SPDocumentLibrary)list;
		SPQuery val2 = new SPQuery();
		val2.ViewXml = QueryString(fXML, fRecursive: false);
		val2.DatesInUtc = true;
		val2.Folder = folder;
		return ((SPList)val).GetItems(val2);
	}

	private SPListItemCollection GetItemCollection(SPList list, SPFolder folder)
	{
		return GetItemCollectionCore(list, folder, fXML: false);
	}

	private SPListItemCollection GetItemsRecursiveCore(SPList list, bool fXML)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		val.ViewXml = QueryString(fXML, fRecursive: true);
		val.DatesInUtc = true;
		if (list.MultipleDataList)
		{
			val.MeetingInstanceId = -1;
		}
		return list.GetItems(val);
	}

	private SPListItemCollection GetItemsForTheirModifiedTime(SPList list, SPFolder folder)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		string viewXml = "<View ModerationType=\"Moderator\"><ViewFields><FieldRef Name=\"ID\" /><FieldRef Name=\"Modified\" /><FieldRef Name=\"FileLeafRef\" /></ViewFields><Query><OrderBy><FieldRef Name=\"ID\" Ascending=\"FALSE\"/></OrderBy></Query></View>";
		SPDocumentLibrary val = (SPDocumentLibrary)list;
		SPQuery val2 = new SPQuery();
		val2.ViewXml = viewXml;
		val2.DatesInUtc = true;
		val2.Folder = folder;
		return ((SPList)val).GetItems(val2);
	}

	private SPListItemCollection GetItemsRecursive(SPList list)
	{
		return GetItemsRecursiveCore(list, fXML: false);
	}

	private bool FIsStringEmpty(string str)
	{
		if (str != null)
		{
			return str.Length == 0;
		}
		return true;
	}

	private SPFolder GetChildFolder(SPWeb currentWeb, SPList list, SPFolder parentFolder, string childName)
	{
		if (FIsStringEmpty(childName))
		{
			return null;
		}
		SPFolder val = parentFolder;
		bool flag = false;
		SPListItemCollection itemCollection = GetItemCollection(list, val);
		for (int i = 0; i < ((SPBaseCollection)itemCollection).Count; i++)
		{
			string s = ((SPItem)itemCollection[i])["FSObjType"].ToString();
			uint num = uint.Parse(s);
			if (num == 1 && SameStrings(((SPItem)itemCollection[i])["FileLeafRef"].ToString(), childName))
			{
				string text = parentFolder.ServerRelativeUrl + "/" + ((SPItem)itemCollection[i])["FileLeafRef"].ToString();
				val = currentWeb.GetFolder(text);
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return null;
		}
		return val;
	}

	private SPFolder GetFolder(SPList list, string strFolder)
	{
		if (FIsStringEmpty(strFolder))
		{
			return null;
		}
		if (!FLegalSubFolderPath(strFolder))
		{
			ThrowInvalidArgument();
		}
		strFolder = list.RootFolder.Url + '/' + strFolder;
		SPFolder folder = base.Web.GetFolder(strFolder);
		if (!folder.Exists)
		{
			ThrowFolderNotFound(strFolder);
		}
		return folder;
	}

	private void ValidateFileName(string fileName)
	{
		if (fileName != null)
		{
			if (fileName.LastIndexOf('/') != -1 || fileName.LastIndexOf('\\') != -1)
			{
				ThrowInvalidArgument();
			}
			if (!FLegalFileName(fileName))
			{
				ThrowIllegalFileName(fileName);
			}
		}
	}

	private string LastModifiedTimeString(string lastModifiedTime)
	{
		return DateTime.Parse(lastModifiedTime).ToString("s") + "Z";
	}

	private string EncodeXmlAttribute(string rawAttr)
	{
		return SPHttpUtility.HtmlEncode(rawAttr);
	}

	private SPWeb FindSubweb(string strUrl, out string strRest)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		strRest = strUrl;
		if (FIsStringEmpty(strUrl))
		{
			return null;
		}
		Uri uri = new Uri(strUrl);
		string text = "";
		SPWeb val = null;
		try
		{
			SPSite val2 = new SPSite(uri.ToString());
			val = val2.OpenWeb();
			text = val.Url;
		}
		catch
		{
			return null;
		}
		Uri uri2 = new Uri(text);
		if (uri2.Equals(uri))
		{
			strRest = "";
		}
		else
		{
			text += "/";
			uri2 = new Uri(text);
			if (uri2.Equals(uri))
			{
				strRest = "";
			}
			else
			{
				int num = 0;
				int num2 = 0;
				for (num = text.IndexOf('/'); num > 0; num = text.IndexOf('/', num + 1))
				{
					num2 = strRest.IndexOf('/', num2 + 1);
				}
				strRest = strRest.Substring(num2 + 1);
			}
		}
		return val;
	}

	public SoapXmlElement ListPictureLibrary()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		StringBuilder strBuilder = new StringBuilder();
		strBuilder.Append("<PictLib xmlns=\"http://schemas.microsoft.com/sharepoint/soap/ois/\">");
		SPListCollection lists = base.Web.Lists;
		lists.IncludeRootFolder = true;
		for (int i = 0; i < ((SPBaseCollection)lists).Count; i++)
		{
			SPList val = lists[i];
			if ((int)val.BaseTemplate == 109 && !val.Hidden)
			{
				strBuilder.Append("<Library name=\"" + val.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture) + "\"");
				AddXmlAttribute(ref strBuilder, "title", val.Title);
				AddXmlAttribute(ref strBuilder, "guid", val.ID.ToString());
				AddXmlAttribute(ref strBuilder, "url", val.RootFolder.Url);
				strBuilder.Append("/>");
			}
		}
		strBuilder.Append("</PictLib>");
		return SoapXml.String2SoapXmlElement(strBuilder.ToString());
	}

	public SoapXmlElement Upload(string strListName, string strFolder, byte[] bytes, string fileName, bool fOverWriteIfExist)
	{
		if (strListName == null || bytes == null || fileName == null)
		{
			ThrowInvalidArgument();
		}
		ValidateFileName(fileName);
		SPList imageLibrary = GetImageLibrary(strListName);
		SPFolder folder = GetFolder(imageLibrary, strFolder);
		SPFolder val = folder;
		if (val == null)
		{
			val = imageLibrary.RootFolder;
		}
		bool flag = false;
		try
		{
			SPFile val2 = val.Files[fileName];
			if (fOverWriteIfExist)
			{
				val2.SaveBinary(bytes);
			}
			else
			{
				flag = true;
			}
		}
		catch
		{
			SPFile val2 = val.Files.Add(fileName, bytes);
		}
		if (flag)
		{
			ThrowFileExists(fileName);
		}
		StringBuilder strBuilder = new StringBuilder();
		string text = string.Empty;
		SPListItemCollection itemsForTheirModifiedTime = GetItemsForTheirModifiedTime(imageLibrary, folder);
		for (int i = 0; i < ((SPBaseCollection)itemsForTheirModifiedTime).Count; i++)
		{
			object obj2 = ((SPItem)itemsForTheirModifiedTime[i])["FileLeafRef"];
			if (obj2 != null && obj2.ToString().Length != 0 && SameStrings(obj2.ToString(), fileName))
			{
				text = LastModifiedTimeString(((SPItem)itemsForTheirModifiedTime[i])["Modified"].ToString());
				break;
			}
		}
		if (text.Length == 0)
		{
			text = SPContext.GetContext(base.Context).RegionalSettings.TimeZone.LocalTimeToUTC(DateTime.Now).ToString("s") + "Z";
		}
		strBuilder.Append("<Upload xmlns=\"http://schemas.microsoft.com/sharepoint/soap/ois/\"");
		AddXmlAttribute(ref strBuilder, "lastmodified", text);
		strBuilder.Append("/>");
		return SoapXml.String2SoapXmlElement(strBuilder.ToString());
	}

	public SoapXmlElement GetItemsXMLData(string strListName, string strFolder, string[] itemFileNames)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (strListName == null || itemFileNames == null || itemFileNames.Length < 1)
		{
			ThrowInvalidArgument();
		}
		SPList imageLibrary = GetImageLibrary(strListName);
		SPFolder folder = GetFolder(imageLibrary, strFolder);
		SPListItemCollection itemCollectionCore = GetItemCollectionCore(imageLibrary, folder, fXML: true);
		string[] array = new string[10] { "ID", "Author", "Editor", "File_x0020_Size", "ImageWidth", "ImageHeight", "Description", "Title", "Keywords", "ImageCreateDate" };
		string[] array2 = new string[2] { "Created", "Modified" };
		stringBuilder.Append("<results xmlns=\"http://schemas.microsoft.com/sharepoint/soap/ois/\">");
		for (int i = 0; i < itemFileNames.Length; i++)
		{
			ValidateFileName(itemFileNames[i]);
			bool flag = false;
			string str = "<item";
			AddXmlAttribute(ref str, "name", itemFileNames[i]);
			for (int j = 0; j < ((SPBaseCollection)itemCollectionCore).Count; j++)
			{
				object obj = ((SPItem)itemCollectionCore[j])["FileLeafRef"];
				if (obj == null || obj.ToString().Length == 0 || !SameStrings(obj.ToString(), itemFileNames[i]))
				{
					continue;
				}
				flag = true;
				string[] array3 = array;
				foreach (string text in array3)
				{
					try
					{
						AddXmlAttribute(ref str, text, ((SPItem)itemCollectionCore[j])["ows_" + text].ToString());
					}
					catch
					{
					}
				}
				string[] array4 = array2;
				foreach (string text2 in array4)
				{
					try
					{
						string attributeValue = DateTime.Parse(((SPItem)itemCollectionCore[j])["ows_" + text2].ToString()).ToString("s") + "Z";
						AddXmlAttribute(ref str, text2, attributeValue);
					}
					catch
					{
					}
				}
				break;
			}
			if (!flag)
			{
				AddXmlAttribute(ref str, "found", "false");
			}
			str += "/>\n\r";
			stringBuilder.Append(str);
		}
		stringBuilder.Append("</results>");
		return SoapXml.String2SoapXmlElement(stringBuilder.ToString());
	}

	public SoapXmlElement GetItemsByIds(string strListName, uint[] ids)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (strListName == null || ids == null || ids.Length < 1)
		{
			ThrowInvalidArgument();
		}
		SPList imageLibrary = GetImageLibrary(strListName);
		bool[] array = new bool[ids.Length];
		for (int i = 0; i < ids.Length; i++)
		{
			array[i] = false;
		}
		SPListItemCollection itemsRecursiveCore = GetItemsRecursiveCore(imageLibrary, fXML: true);
		stringBuilder.Append("<results xmlns=\"http://schemas.microsoft.com/sharepoint/soap/ois/\">");
		for (int j = 0; j < ((SPBaseCollection)itemsRecursiveCore).Count; j++)
		{
			uint num = uint.Parse(((SPItem)itemsRecursiveCore[j])["ID"].ToString());
			bool flag = false;
			for (int k = 0; k < ids.Length; k++)
			{
				if (num == ids[k])
				{
					array[k] = true;
					if (!flag)
					{
						stringBuilder.Append(itemsRecursiveCore[j].Xml);
						flag = true;
					}
				}
			}
		}
		stringBuilder.Append("</results>");
		return SoapXml.String2SoapXmlElement(stringBuilder.ToString());
	}

	public SoapXmlElement Delete(string strListName, string strFolder, string[] itemFileNames)
	{
		StringBuilder strBuilder = new StringBuilder();
		if (strListName == null || itemFileNames == null || itemFileNames.Length < 1)
		{
			ThrowInvalidArgument();
		}
		SPList imageLibrary = GetImageLibrary(strListName);
		SPFolder folder = GetFolder(imageLibrary, strFolder);
		SPListItemCollection itemCollection = GetItemCollection(imageLibrary, folder);
		int num = 0;
		strBuilder.Append("<results xmlns=\"http://schemas.microsoft.com/sharepoint/soap/ois/\">");
		for (int i = 0; i < itemFileNames.Length; i++)
		{
			ValidateFileName(itemFileNames[i]);
			bool flag = false;
			strBuilder.Append("<result");
			AddXmlAttribute(ref strBuilder, "name", itemFileNames[i]);
			for (num = 0; num < ((SPBaseCollection)itemCollection).Count; num++)
			{
				object obj = ((SPItem)itemCollection[num])["FileLeafRef"];
				if (obj == null || obj.ToString().Length == 0 || !SameStrings(obj.ToString(), itemFileNames[i]))
				{
					continue;
				}
				try
				{
					SPListItem val = itemCollection[num];
					if (base.Site.WebApplication.RecycleBinEnabled)
					{
						val.Recycle();
					}
					else
					{
						((SPItem)val).Delete();
					}
					flag = true;
					AddXmlAttribute(ref strBuilder, "deleted", "true");
				}
				catch
				{
				}
				break;
			}
			if (!flag)
			{
				AddXmlAttribute(ref strBuilder, "deleted", "false");
			}
			strBuilder.Append("/>");
		}
		strBuilder.Append("</results>");
		return SoapXml.String2SoapXmlElement(strBuilder.ToString());
	}

	public SoapXmlElement Rename(string strListName, string strFolder, XmlElement request)
	{
		if (FIsStringEmpty(strListName))
		{
			ThrowInvalidArgument();
		}
		XmlNodeList elementsByTagName = request.GetElementsByTagName("file");
		SPList imageLibrary = GetImageLibrary(strListName);
		SPFolder folder = GetFolder(imageLibrary, strFolder);
		SPListItemCollection itemCollection = GetItemCollection(imageLibrary, folder);
		int num = 0;
		int num2 = 0;
		StringBuilder strBuilder = new StringBuilder();
		strBuilder.Append("<results xmlns=\"http://schemas.microsoft.com/sharepoint/soap/ois/\">");
		int count = elementsByTagName.Count;
		bool[] array = new bool[count];
		string[] array2 = new string[count];
		string[] array3 = new string[count];
		string[] array4 = new string[count];
		int[] array5 = new int[count];
		for (num2 = count - 1; num2 >= 0; num2--)
		{
			XmlNode xmlNode = elementsByTagName[num2];
			string value = xmlNode.Attributes["filename"].Value;
			string value2 = xmlNode.Attributes["newbasename"].Value;
			array[num2] = true;
			array5[num2] = -1;
			array2[num2] = value;
			array3[num2] = value2;
			if (value.Length == 0 || value2.Length == 0)
			{
				array[num2] = false;
			}
			else if (!FLegalFileName(value2))
			{
				array[num2] = false;
			}
			else
			{
				for (int num3 = count - 1; num3 > num2; num3--)
				{
					if (array[num3])
					{
						if (SameStrings(value, array2[num3]))
						{
							array[num2] = false;
							break;
						}
						if (SameStrings(value2, array3[num3]))
						{
							array[num2] = false;
							break;
						}
					}
				}
			}
		}
		for (num = 0; num < ((SPBaseCollection)itemCollection).Count; num++)
		{
			SPListItem val = itemCollection[num];
			object obj = ((SPItem)val)["FileLeafRef"];
			if (obj == null)
			{
				continue;
			}
			string str = obj.ToString();
			string text = "";
			try
			{
				text = ((SPItem)val)["ows_File_x0020_Type"].ToString();
				if (text.Length != 0)
				{
					text = "." + text;
				}
			}
			catch
			{
				text = "";
			}
			for (num2 = 0; num2 < count; num2++)
			{
				if (array[num2] && SameStrings(str, array2[num2]))
				{
					array5[num2] = num;
					array4[num2] = text;
				}
			}
		}
		for (num = 0; num < ((SPBaseCollection)itemCollection).Count; num++)
		{
			SPListItem val2 = itemCollection[num];
			object obj3 = ((SPItem)val2)["FileLeafRef"];
			if (obj3 == null)
			{
				continue;
			}
			string str2 = obj3.ToString();
			for (num2 = 0; num2 < count; num2++)
			{
				if (array[num2] && SameStrings(str2, array3[num2] + array4[num2]))
				{
					array[num2] = false;
				}
			}
		}
		string text2 = ((folder == null) ? imageLibrary.RootFolder.ServerRelativeUrl : folder.ServerRelativeUrl);
		for (num2 = 0; num2 < count; num2++)
		{
			strBuilder.Append("<result");
			AddXmlAttribute(ref strBuilder, "name", array2[num2]);
			if (array[num2] && array5[num2] >= 0)
			{
				SPListItem val3 = itemCollection[array5[num2]];
				if (val3.File != null)
				{
					((SPItem)val3)["BaseName"] = array3[num2];
					try
					{
						((SPItem)val3).Update();
						AddXmlAttribute(ref strBuilder, "renamed", "true");
						AddXmlAttribute(ref strBuilder, "newbasename", array3[num2]);
						try
						{
							AddXmlAttribute(ref strBuilder, "lastmodified", LastModifiedTimeString(((SPItem)val3)["Modified"].ToString()));
							string text3 = text2 + "/" + array3[num2] + array4[num2];
							base.Web.GetFile(text3).OpenBinary();
						}
						catch
						{
						}
					}
					catch
					{
						AddXmlAttribute(ref strBuilder, "renamed", "false");
					}
				}
				else
				{
					SPFolder folder2 = base.Web.GetFolder(((SPItem)val3)["FileRef"].ToString());
					if (folder2.Exists)
					{
						try
						{
							folder2.MoveTo(text2 + "/" + array3[num2]);
							AddXmlAttribute(ref strBuilder, "renamed", "true");
							AddXmlAttribute(ref strBuilder, "newbasename", array3[num2]);
						}
						catch
						{
							AddXmlAttribute(ref strBuilder, "renamed", "false");
						}
					}
					else
					{
						AddXmlAttribute(ref strBuilder, "renamed", "false");
					}
				}
			}
			else
			{
				AddXmlAttribute(ref strBuilder, "renamed", "false");
			}
			strBuilder.Append("/>");
		}
		strBuilder.Append("</results>");
		return SoapXml.String2SoapXmlElement(strBuilder.ToString());
	}

	public XmlDocument Download(string strListName, string strFolder, string[] itemFileNames, uint type, bool fFetchOriginalIfNotAvailable)
	{
		if (strListName == null || itemFileNames == null || itemFileNames.Length < 1 || type < 0 || type > 2)
		{
			ThrowInvalidArgument();
		}
		int num = 0;
		int imagingDownloadSizeLimit = base.Site.WebApplication.WebService.ImagingDownloadSizeLimit;
		SPList imageLibrary = GetImageLibrary(strListName);
		SPListItemCollection val = null;
		SPFolder folder = GetFolder(imageLibrary, strFolder);
		val = GetItemCollection(imageLibrary, folder);
		byte[] array = null;
		int num2 = 0;
		XmlDocument xmlDocument = new XmlDocument();
		XmlNode xmlNode = xmlDocument.CreateNode(XmlNodeType.Element, "Files", "http://schemas.microsoft.com/sharepoint/soap/ois/");
		XmlNode xmlNode2 = xmlDocument.CreateNode(XmlNodeType.Element, "File", "http://schemas.microsoft.com/sharepoint/soap/ois/");
		string[] array2 = new string[itemFileNames.Length];
		string[] array3 = new string[itemFileNames.Length];
		string[] array4 = new string[itemFileNames.Length];
		for (int i = 0; i < itemFileNames.Length; i++)
		{
			ValidateFileName(itemFileNames[i]);
			array2[i] = null;
			array4[i] = null;
			array3[i] = null;
		}
		for (num2 = 0; num2 < ((SPBaseCollection)val).Count; num2++)
		{
			SPListItem val2 = val[num2];
			string s = ((SPItem)val2)["Modified"].ToString();
			s = DateTime.Parse(s).ToString("s") + "Z";
			object obj = ((SPItem)val2)["FileLeafRef"];
			if (obj == null || obj.ToString().Length == 0)
			{
				continue;
			}
			string text = null;
			string text2 = ((SPItem)val2)["FileRef"].ToString();
			int num3 = text2.LastIndexOf('/');
			int num4 = text2.LastIndexOf('.');
			if (num3 < 0)
			{
				continue;
			}
			string text3 = text2.Substring(0, num3);
			string text4;
			string text5;
			if (num4 > num3)
			{
				text4 = text2.Substring(num4 + 1, text2.Length - num4 - 1);
				text5 = text2.Substring(num3 + 1, num4 - num3 - 1);
			}
			else
			{
				text4 = string.Empty;
				text5 = text2.Substring(num3 + 1, text2.Length - num3 - 1);
			}
			for (int j = 0; j < itemFileNames.Length; j++)
			{
				if (SameStrings(obj.ToString(), itemFileNames[j]))
				{
					switch (type)
					{
					case 1u:
						text = text3 + "/_t/" + text5 + "_" + text4 + ".jpg";
						break;
					case 2u:
						text = text3 + "/_w/" + text5 + "_" + text4 + ".jpg";
						break;
					case 0u:
						text = text2;
						break;
					}
					array2[j] = text;
					array3[j] = s;
					array4[j] = text2;
					break;
				}
			}
		}
		for (int k = 0; k < itemFileNames.Length; k++)
		{
			XmlNode node = xmlNode2.Clone();
			AddXmlAttribute(ref node, "name", itemFileNames[k]);
			if (array2[k] == null)
			{
				AddXmlAttribute(ref node, "found", "false");
				xmlNode.AppendChild(node);
				continue;
			}
			SPFile file = base.Web.GetFile(array2[k]);
			if (file == null)
			{
				AddXmlAttribute(ref node, "found", "false");
				xmlNode.AppendChild(node);
				continue;
			}
			bool flag = false;
			try
			{
				array = file.OpenBinary();
			}
			catch (Exception ex)
			{
				if (!fFetchOriginalIfNotAvailable)
				{
					throw ex;
				}
				array = null;
			}
			if (array == null)
			{
				file = base.Web.GetFile(array4[k]);
				array = file.OpenBinary();
				flag = true;
			}
			AddXmlAttribute(ref node, "lastmodified", array3[k]);
			if (flag)
			{
				AddXmlAttribute(ref node, "originalDownloaded", "true");
			}
			StringBuilder stringBuilder = new StringBuilder();
			int num5 = array.Length;
			num += num5;
			if (num > imagingDownloadSizeLimit)
			{
				ThrowExceededLimit();
			}
			Base64Encoder base64Encoder = new Base64Encoder(array);
			int capacity = (num5 / 720 + 1) * 963;
			stringBuilder.EnsureCapacity(capacity);
			for (string text6 = base64Encoder.EncodeLine(); text6 != null; text6 = base64Encoder.EncodeLine())
			{
				stringBuilder.Append(text6);
			}
			XmlText newChild = xmlDocument.CreateTextNode(stringBuilder.ToString());
			node.AppendChild(newChild);
			xmlNode.AppendChild(node);
		}
		xmlDocument.AppendChild(xmlNode);
		return xmlDocument;
	}

	public SoapXmlElement Edit(string strListName, string strFolder, string itemFileName, XmlElement recipe)
	{
		return SoapXml.String2SoapXmlElement("<notImplemented/>");
	}

	public SoapXmlElement CheckSubwebAndList(string strUrl)
	{
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Expected O, but got Unknown
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Invalid comparison between Unknown and I4
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Invalid comparison between Unknown and I4
		StringBuilder strBuilder = new StringBuilder();
		strBuilder.Append("<result xmlns=\"http://schemas.microsoft.com/sharepoint/soap/ois/\" ");
		string strRest = string.Empty;
		SPWeb val = FindSubweb(strUrl, out strRest);
		AddXmlAttribute(ref strBuilder, "url", strUrl);
		if (val == null)
		{
			AddXmlAttribute(ref strBuilder, "found", "false");
			strBuilder.Append("/>");
			return SoapXml.String2SoapXmlElement(strBuilder.ToString());
		}
		SPWeb val2 = val;
		try
		{
			AddXmlAttribute(ref strBuilder, "subweb", val.Url);
			if (strRest.Length == 0)
			{
				strBuilder.Append("/>");
				return SoapXml.String2SoapXmlElement(strBuilder.ToString());
			}
			char[] separator = new char[1] { '/' };
			string[] array = strRest.Split(separator);
			string str = array[0];
			SPListCollection lists = val.Lists;
			lists.IncludeRootFolder = true;
			bool flag = false;
			SPList val3 = null;
			int num = 1;
			if (lists != null)
			{
				foreach (SPList item in (SPBaseCollection)lists)
				{
					SPList val4 = item;
					string url = val4.RootFolder.Url;
					int length = val4.RootFolder.Url.Length;
					if (SameStrings(url, str))
					{
						if ((int)val4.BaseTemplate != 109)
						{
							ThrowIsNotLibrary(val4.Title);
						}
						flag = true;
						val3 = val4;
						break;
					}
					if (string.Compare(strRest, 0, url, 0, length, ignoreCase: true, CultureInfo.InvariantCulture) == 0 && (strRest.Length == length || strRest[length] == '/'))
					{
						if ((int)val4.BaseTemplate != 109)
						{
							ThrowIsNotLibrary(val4.Title);
						}
						flag = true;
						val3 = val4;
						num += url.Split(separator).Length;
						break;
					}
				}
			}
			if (!flag)
			{
				AddXmlAttribute(ref strBuilder, "rest", strRest);
				strBuilder.Append("/>");
				return SoapXml.String2SoapXmlElement(strBuilder.ToString());
			}
			AddXmlAttribute(ref strBuilder, "list", val3.Title);
			AddXmlAttribute(ref strBuilder, "listGuid", val3.ID.ToString());
			SPFolder parentFolder = val3.RootFolder;
			int num2 = 0;
			for (int i = num; i < array.Length; i++)
			{
				SPFolder childFolder = GetChildFolder(val, val3, parentFolder, array[i]);
				if (childFolder == null)
				{
					break;
				}
				num2 = i;
				parentFolder = childFolder;
			}
			strRest = string.Empty;
			for (int j = num2 + num; j < array.Length; j++)
			{
				strRest = strRest + "/" + array[j];
			}
			string text = string.Empty;
			for (int k = 1; k <= num2; k++)
			{
				text = ((text.Length != 0) ? (text + "/" + array[k]) : array[k]);
			}
			if (text.Length != 0)
			{
				AddXmlAttribute(ref strBuilder, "folder", text);
			}
			AddXmlAttribute(ref strBuilder, "rest", strRest);
			strBuilder.Append("/>");
			return SoapXml.String2SoapXmlElement(strBuilder.ToString());
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	public SoapXmlElement GetListItems(string strListName, string strFolder)
	{
		StringBuilder strBuilder = new StringBuilder();
		if (strListName == null)
		{
			ThrowInvalidArgument();
		}
		SPList imageLibrary = GetImageLibrary(strListName);
		SPFolder folder = GetFolder(imageLibrary, strFolder);
		SPListItemCollection itemCollectionCore = GetItemCollectionCore(imageLibrary, folder, fXML: true);
		strBuilder.Append("<Library xmlns=\"http://schemas.microsoft.com/sharepoint/soap/ois/\"");
		AddXmlAttribute(ref strBuilder, "name", strListName);
		strBuilder.Append(">");
		for (int i = 0; i < ((SPBaseCollection)itemCollectionCore).Count; i++)
		{
			strBuilder.Append(itemCollectionCore[i].Xml);
		}
		strBuilder.Append("</Library>");
		return SoapXml.String2SoapXmlElement(strBuilder.ToString());
	}

	public SoapXmlElement CreateNewFolder(string strListName, string strParentFolder)
	{
		StringBuilder strBuilder = new StringBuilder();
		SPList imageLibrary = GetImageLibrary(strListName);
		SPFolder val = null;
		val = ((!FIsStringEmpty(strParentFolder)) ? GetFolder(imageLibrary, strParentFolder) : imageLibrary.RootFolder);
		string text = "New folder";
		int num = 0;
		while (GetChildFolder(base.Web, imageLibrary, val, text) != null)
		{
			num++;
			text = "New folder (" + num + ")";
		}
		SPFolderCollection subFolders = val.SubFolders;
		subFolders.Add(text);
		strBuilder.Append("<NewFolder xmlns=\"http://schemas.microsoft.com/sharepoint/soap/ois/\"");
		AddXmlAttribute(ref strBuilder, "title", text);
		strBuilder.Append("/>");
		return SoapXml.String2SoapXmlElement(strBuilder.ToString());
	}
}
