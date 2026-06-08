using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Xml;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class Files : Dictionary<string, SolutionFile>, ISolutionComponent, IBinarySerializable
{
	private Solution _solution;

	private string _templateSeedFileName;

	private bool _templateFileHasFileAttachmentPI;

	private bool _templateSeedFileValidated;

	private bool _templateSeedFilePopulated;

	private InfoPathXmlDocument _templateSeedFile;

	internal SolutionFile TemplateFile => base[_templateSeedFileName];

	internal bool TemplateFileHasFileAttachmentPI => _templateFileHasFileAttachmentPI;

	internal Solution Solution => _solution;

	internal Files(Solution solution)
		: base((IEqualityComparer<string>)StringComparer.OrdinalIgnoreCase)
	{
		_solution = solution;
	}

	private void PrepareTemplateSeedFile()
	{
		SafeXmlDocument safeXmlDocument = null;
		try
		{
			using Stream inStream = TemplateFile.ReadFile();
			safeXmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
			safeXmlDocument.PreserveWhitespace = true;
			safeXmlDocument.SafeLoad(inStream);
		}
		catch (XmlException ex)
		{
			Solution.ConverterLog.Add(ConverterLogId.XsfCantCreateInvalidTemplateSeedInvalidXml, ConverterLogLocation.Create(null, TemplateFile.Name, ex.LineNumber, ex.LinePosition), ex.Message);
		}
		if (!DocumentPIData.TryParse(safeXmlDocument, out var piData))
		{
			Solution.ConverterLog.Add(ConverterLogId.XsfCantCreateInvalidTemplateSeedInvalidPI, ConverterLogLocation.Create(TemplateFile.Name));
		}
		_templateFileHasFileAttachmentPI = piData.IsFileAttachmentPresent;
		VersionComparisonResult versionComparisonResult = VersionComparisonResult.Error;
		if (piData.TryGetValue(DocumentPIAttribute.SolutionVersion, out var value))
		{
			versionComparisonResult = VersionUpgrade.CompareDocumentSolutionVersion(value, _solution.Information.Version);
		}
		if (versionComparisonResult != VersionComparisonResult.Same)
		{
			Solution.ConverterLog.Add(ConverterLogId.XsfCantCreateInvalidTemplateSeedVersionMismatch, ConverterLogLocation.Create(TemplateFile.Name));
		}
		if (piData.TryGetValue(DocumentPIAttribute.Urn, out var value2) && !string.Equals(value2, Solution.Information.Name.OriginalString, StringComparison.Ordinal))
		{
			Solution.ConverterLog.Add(ConverterLogId.XsfCantCreateInvalidTemplateUrnMismatch, ConverterLogLocation.Create(TemplateFile.Name));
		}
		_templateSeedFileValidated = true;
	}

	internal InfoPathXmlDocument InstantiateTemplateFile()
	{
		if (!_templateSeedFileValidated)
		{
			return null;
		}
		XmlNameTable xmlNameTable = new InfoPathNameTable(_solution.NameTable);
		InfoPathXmlDocument infoPathXmlDocument = new InfoPathXmlDocument(xmlNameTable);
		using (Stream input = TemplateFile.ReadFile())
		{
			XmlReaderSettings xmlReaderSettings = SafeXmlDocument.CreateSafeReaderSettings(SafeXmlSetting.BlockExternalInput);
			xmlReaderSettings.NameTable = xmlNameTable;
			infoPathXmlDocument.PreserveWhitespace = true;
			using XmlReader reader = XmlReader.Create(input, xmlReaderSettings);
			infoPathXmlDocument.Load(reader);
		}
		if (Solution.DataSetValidation != null)
		{
			Solution.DataSetValidation.PopulateInitialAutoIncrementFields(infoPathXmlDocument);
			_templateSeedFilePopulated = true;
		}
		return infoPathXmlDocument;
	}

	void ISolutionComponent.Parse(XPathNavigator documentClassNode, XmlNamespaceManager solutionNamespaceManager, ConversionContext context)
	{
		XPathNodeIterator xPathNodeIterator = documentClassNode.Select("xsf:package/xsf:files/xsf:file", solutionNamespaceManager);
		while (xPathNodeIterator.MoveNext())
		{
			SolutionFile solutionFile = new SolutionFile(Solution, xPathNodeIterator.Current, solutionNamespaceManager);
			Add(solutionFile.Name, solutionFile);
		}
		string text = null;
		XPathNavigator xPathNavigator = documentClassNode.SelectSingleNode("xsf:fileNew/xsf:initialXmlDocument/@href", solutionNamespaceManager);
		if (xPathNavigator != null)
		{
			text = xPathNavigator.Value;
		}
		if (text == null)
		{
			Solution.ConverterLog.Add(ConverterLogId.XsfCantCreateNoSeed, ConverterLogLocation.Manifest(documentClassNode));
		}
		else if (!ContainsKey(text))
		{
			Solution.ConverterLog.Add(ConverterLogId.XsfCantCreateSeedFileMissing, ConverterLogLocation.Manifest(documentClassNode), text);
		}
		else
		{
			_templateSeedFileName = text;
			PrepareTemplateSeedFile();
		}
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write(_templateSeedFileName);
		writer.Write(_templateFileHasFileAttachmentPI);
		writer.WriteObjectMap(this);
	}

	public void Deserialize(EnhancedBinaryReader reader)
	{
		_templateSeedFileName = reader.ReadString();
		_templateFileHasFileAttachmentPI = reader.ReadBoolean();
		reader.ReadObjectMap(this, delegate(EnhancedBinaryReader innerReader, out SolutionFile newObject)
		{
			newObject = new SolutionFile(_solution, reader);
		});
		PrepareTemplateSeedFile();
	}

	bool ISolutionComponent.ViewIsImmutableForFirstRequest()
	{
		return true;
	}

	internal XmlDocument GetAndPopulateTemplateSeedFile()
	{
		if (_templateSeedFile == null)
		{
			_templateSeedFile = InstantiateTemplateFile();
		}
		if (_templateSeedFile != null && !_templateSeedFilePopulated && Solution.DataSetValidation != null)
		{
			Solution.DataSetValidation.PopulateInitialAutoIncrementFields(_templateSeedFile);
			_templateSeedFilePopulated = true;
		}
		return _templateSeedFile;
	}
}
