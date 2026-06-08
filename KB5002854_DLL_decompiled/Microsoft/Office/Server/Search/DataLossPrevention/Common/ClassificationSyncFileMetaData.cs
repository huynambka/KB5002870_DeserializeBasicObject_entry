using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Office.Server.Search.DataLossPrevention.Common;

internal class ClassificationSyncFileMetaData
{
	internal const string XmlNameSpace = "http://schemas.protection.outlook.com/hygienews/";

	internal const string SyncFileElementName = "SyncFile";

	internal const string FileIdElementName = "FileId";

	internal const string TimestampElementName = "Timestamp";

	internal const string TenantElementName = "TenantId";

	internal const string FileTypeElementName = "Type";

	private const string CustomSensitiveType_SyncFileExpectedType = "TenantDlpSensitiveInformationType";

	internal Guid TenantId { get; private set; }

	internal string FileId { get; private set; }

	internal string FileType { get; private set; }

	internal DateTime Timestamp { get; private set; }

	internal static ClassificationSyncFileMetaData CreateFromDefinitionString(string definition)
	{
		if (string.IsNullOrWhiteSpace(definition))
		{
			throw new ArgumentNullException("definition");
		}
		byte[] bytes = Encoding.UTF8.GetBytes(definition);
		using MemoryStream inputStream = new MemoryStream(bytes);
		return CreateFromDefinitionStream(inputStream);
	}

	internal static ClassificationSyncFileMetaData CreateFromDefinitionStream(Stream inputStream)
	{
		if (inputStream == null)
		{
			throw new ArgumentNullException("inputStream");
		}
		inputStream.Seek(0L, SeekOrigin.Begin);
		string tenantIdString = null;
		string timestampString = null;
		string fileId = null;
		string fileType = null;
		try
		{
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.DtdProcessing = DtdProcessing.Prohibit;
			xmlReaderSettings.CloseInput = false;
			XmlReaderSettings settings = xmlReaderSettings;
			using XmlReader xmlReader = XmlReader.Create(inputStream, settings);
			while (xmlReader.Read())
			{
				if (xmlReader.NodeType == XmlNodeType.Element)
				{
					if (xmlReader.LocalName.Equals("FileId", StringComparison.OrdinalIgnoreCase))
					{
						fileId = GetTextValue(xmlReader);
					}
					else if (xmlReader.LocalName.Equals("TenantId", StringComparison.OrdinalIgnoreCase))
					{
						tenantIdString = GetTextValue(xmlReader);
					}
					else if (xmlReader.LocalName.Equals("Timestamp", StringComparison.OrdinalIgnoreCase))
					{
						timestampString = GetTextValue(xmlReader);
					}
					else if (xmlReader.LocalName.Equals("Type", StringComparison.OrdinalIgnoreCase))
					{
						fileType = GetTextValue(xmlReader);
					}
				}
			}
			return ValidateAndCreate(fileType, tenantIdString, fileId, timestampString);
		}
		catch (XmlException ex)
		{
			string text = "The custom sensitive type definition file is not a valid XML file.";
			ULS.SendTraceTag(18491153u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)10, "{0} Exception: {1}", new object[2] { text, ex });
			throw new InvalidOperationException(text, ex);
		}
		finally
		{
			inputStream.Seek(0L, SeekOrigin.Begin);
		}
	}

	internal static string ReplaceTenantElement(string definition, Guid spSiteSubscriptionId)
	{
		if (string.IsNullOrEmpty(definition))
		{
			throw new ArgumentNullException("definition");
		}
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.DtdProcessing = DtdProcessing.Prohibit;
		xmlReaderSettings.CloseInput = false;
		byte[] bytes = Encoding.UTF8.GetBytes(definition);
		using MemoryStream input = new MemoryStream(bytes);
		XmlReader reader = XmlReader.Create(input, xmlReaderSettings);
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(reader);
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
		string text = "ns";
		xmlNamespaceManager.AddNamespace(text, "http://schemas.protection.outlook.com/hygienews/");
		XmlNode xmlNode = xmlDocument.DocumentElement.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "//{0}:{1}/{0}:{2}", new object[3] { text, "SyncFile", "TenantId" }), xmlNamespaceManager);
		if (xmlNode != null)
		{
			string innerText = xmlNode.InnerText;
			if (string.IsNullOrEmpty(innerText))
			{
				throw new InvalidDataException(string.Format(CultureInfo.InvariantCulture, "Element {0} of the custom sensitive type sync file has empty value.", new object[1] { "TenantId" }));
			}
			if (!Guid.TryParse(innerText, out var result))
			{
				throw new InvalidDataException(string.Format(CultureInfo.InvariantCulture, "Element {0} of the custom sensitive type sync file is invalid Guid '{1}'.", new object[2] { "TenantId", innerText }));
			}
			if (result != spSiteSubscriptionId)
			{
				ULS.SendTraceTag(20067169u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_DataLossPrevention, (ULSTraceLevel)50, "In custom sensitive type sync file, replace tenant id '{0}' with SP site subscription id '{1}'.", new object[2] { result, spSiteSubscriptionId });
				xmlNode.InnerText = spSiteSubscriptionId.ToString("D");
				using MemoryStream memoryStream = new MemoryStream();
				XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
				xmlWriterSettings.Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
				xmlWriterSettings.ConformanceLevel = ConformanceLevel.Document;
				XmlWriter xmlWriter = XmlWriter.Create(memoryStream, xmlWriterSettings);
				xmlDocument.Save(xmlWriter);
				xmlWriter.Flush();
				return Encoding.UTF8.GetString(memoryStream.ToArray());
			}
			return definition;
		}
		throw new InvalidDataException(string.Format(CultureInfo.InvariantCulture, "Could not find {0} element in the custom sensitive type sync file definition.", new object[1] { "TenantId" }));
	}

	private static string GetTextValue(XmlReader reader)
	{
		while (reader.Read())
		{
			if (reader.NodeType == XmlNodeType.EndElement || reader.NodeType == XmlNodeType.Element)
			{
				return null;
			}
			if (reader.NodeType == XmlNodeType.Text)
			{
				return reader.Value;
			}
		}
		return null;
	}

	private static ClassificationSyncFileMetaData ValidateAndCreate(string fileType, string tenantIdString, string fileId, string timestampString)
	{
		if (string.IsNullOrWhiteSpace(fileType))
		{
			throw new InvalidDataException(string.Format(CultureInfo.InvariantCulture, "Cannot find {0} element in senstive types definition file.", new object[1] { "Type" }));
		}
		if (!fileType.Equals("TenantDlpSensitiveInformationType", StringComparison.OrdinalIgnoreCase))
		{
			throw new InvalidDataException(string.Format(CultureInfo.InvariantCulture, "File type of the senstive types definition file is invalid. Expect:{0}, Actual:{1}.", new object[2] { "TenantDlpSensitiveInformationType", fileType }));
		}
		if (string.IsNullOrWhiteSpace(tenantIdString))
		{
			throw new InvalidDataException(string.Format(CultureInfo.InvariantCulture, "Cannot find {0} element in senstive types definition file.", new object[1] { "TenantId" }));
		}
		if (!Guid.TryParse(tenantIdString, out var result))
		{
			throw new InvalidDataException(string.Format(CultureInfo.InvariantCulture, "Tenant ID '{0}' is an invalid Guid.", new object[1] { tenantIdString }));
		}
		if (string.IsNullOrWhiteSpace(fileId))
		{
			throw new InvalidDataException(string.Format(CultureInfo.InvariantCulture, "Cannot find {0} element in senstive types definition file.", new object[1] { "FileId" }));
		}
		if (string.IsNullOrWhiteSpace(timestampString))
		{
			throw new InvalidDataException(string.Format(CultureInfo.InvariantCulture, "Cannot find {0} element in senstive types definition file.", new object[1] { "Timestamp" }));
		}
		if (!DateTime.TryParse(timestampString, out var result2))
		{
			throw new InvalidDataException(string.Format(CultureInfo.InvariantCulture, "Timestamp '{0}' is an invalid DateTime.", new object[1] { timestampString }));
		}
		ClassificationSyncFileMetaData classificationSyncFileMetaData = new ClassificationSyncFileMetaData();
		classificationSyncFileMetaData.FileType = fileType;
		classificationSyncFileMetaData.TenantId = result;
		classificationSyncFileMetaData.FileId = fileId;
		classificationSyncFileMetaData.Timestamp = result2;
		return classificationSyncFileMetaData;
	}
}
