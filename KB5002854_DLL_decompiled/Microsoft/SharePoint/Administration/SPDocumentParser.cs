using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDocumentParser : SPAutoSerializingObject
{
	private class NativeMethods
	{
		[DllImport("ole32.dll", CharSet = CharSet.Unicode)]
		internal static extern int CLSIDFromProgID(string progId, out Guid guid);
	}

	private const string TAG_DocParser = "docParser";

	private const string ATTR_ProgId = "ProgId";

	private const string ATTR_Name = "name";

	[Persisted]
	private Guid m_ClassId;

	[Persisted]
	private string m_ProgId;

	[Persisted]
	private string m_FileExtension;

	public string FileExtension => m_FileExtension;

	public Guid ClassId => m_ClassId;

	public string ProgId => m_ProgId;

	public SPDocumentParser()
	{
	}

	public SPDocumentParser(string progId, string fileExtension)
	{
		m_ProgId = progId;
		int errorCode = NativeMethods.CLSIDFromProgID(progId, out m_ClassId);
		Marshal.ThrowExceptionForHR(errorCode);
		m_FileExtension = fileExtension.ToLower(CultureInfo.InvariantCulture);
	}

	internal static Dictionary<string, SPDocumentParser> InitializePluggableParsers()
	{
		Dictionary<string, SPDocumentParser> dictionary = new Dictionary<string, SPDocumentParser>(StringComparer.InvariantCultureIgnoreCase);
		XmlDocument xmlDocument = LoadDocparserXml();
		foreach (XmlNode item in xmlDocument.DocumentElement)
		{
			if (item.Name == "docParser")
			{
				XmlElement xmlElement = item as XmlElement;
				string value = xmlElement.Attributes["ProgId"].Value;
				string value2 = xmlElement.Attributes["name"].Value;
				SPDocumentParser value3 = new SPDocumentParser(value, value2);
				dictionary.Add(value2, value3);
			}
		}
		return dictionary;
	}

	internal void UpdateProgIdClassId(string progId)
	{
		m_ProgId = progId;
		int errorCode = NativeMethods.CLSIDFromProgID(progId, out m_ClassId);
		Marshal.ThrowExceptionForHR(errorCode);
	}

	private static XmlDocument LoadDocparserXml()
	{
		string path = SPUtility.GetRootSetupPath(SPWebApplication.WEB_CONFIG_PATH) + "\\docparse.xml";
		FileStream fileStream = File.OpenRead(path);
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(fileStream);
		fileStream.Close();
		return xmlDocument;
	}
}
