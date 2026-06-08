using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Packaging;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Xml.Linq;

namespace Microsoft.Office.CompliancePolicy.Classification;

public static class ClassificationUtils
{
	public static readonly Guid OobRulePackId = Guid.Empty;

	private static readonly string classificationDefXmlResourceId = "DefaultClassificationDefinitions.xml";

	private static readonly Uri defaultXmlContentPackagePartUri = PackUriHelper.CreatePartUri(new Uri("config", UriKind.Relative));

	public static RuleDefinitionDetails ValidateRuleId(string ruleId, IDictionary<Guid, RuleDefinitionDetails> ruleDefinitionTable)
	{
		ArgumentValidator.ThrowIfNullOrWhiteSpace("ruleId", ruleId);
		ArgumentValidator.ThrowIfCollectionNullOrEmpty("ruleDefinitionTable", ruleDefinitionTable);
		RuleDefinitionDetails ruleDefinitionDetails = null;
		if (Guid.TryParse(ruleId, out var result))
		{
			if (ruleDefinitionTable.ContainsKey(result))
			{
				ruleDefinitionDetails = ruleDefinitionTable[result];
			}
		}
		else
		{
			ruleDefinitionDetails = ruleDefinitionTable.Values.FirstOrDefault((RuleDefinitionDetails p) => p.LocalizableDetails.Values.Any((CLASSIFICATION_DEFINITION_DETAILS v) => v.DefinitionName.Equals(ruleId, StringComparison.InvariantCultureIgnoreCase)));
		}
		return ruleDefinitionDetails?.Clone();
	}

	public static Stream GetBuiltInDlpSensitiveInformationCollectionStream()
	{
		return Assembly.GetExecutingAssembly().GetManifestResourceStream(classificationDefXmlResourceId);
	}

	public static XDocument GetRuleCollectionDocument(byte[] compressedBytes)
	{
		byte[] bytes = UncompressXmlBytes(compressedBytes);
		try
		{
			return XDocument.Parse(Encoding.Unicode.GetString(bytes));
		}
		catch (ArgumentException ex)
		{
			throw new AggregateException(ex);
		}
	}

	public static byte[] UncompressXmlBytes(byte[] compressedBytes)
	{
		if (compressedBytes == null)
		{
			throw new ArgumentNullException("compressedBytes");
		}
		if (!TryUncompressXmlBytes(compressedBytes, out var uncompressedXmlBytes, out var operationException))
		{
			throw new AggregateException(operationException);
		}
		return uncompressedXmlBytes;
	}

	public static bool TryUncompressXmlBytes(byte[] compressedXmlBytes, out byte[] uncompressedXmlBytes, out Exception operationException)
	{
		uncompressedXmlBytes = null;
		operationException = null;
		if (compressedXmlBytes == null)
		{
			operationException = new ArgumentNullException("compressedXmlBytes");
			return false;
		}
		using Stream stream = new MemoryStream(compressedXmlBytes);
		using Package package = Package.Open(stream, FileMode.Open);
		PackagePart part;
		try
		{
			part = package.GetPart(defaultXmlContentPackagePartUri);
		}
		catch (InvalidOperationException ex)
		{
			operationException = ex;
			return false;
		}
		using MemoryStream memoryStream = new MemoryStream(compressedXmlBytes.Length);
		try
		{
			part.GetStream().CopyTo(memoryStream);
		}
		catch (IOException ex2)
		{
			operationException = ex2;
			return false;
		}
		uncompressedXmlBytes = memoryStream.ToArray();
		return true;
	}

	public static bool TryCompressXmlBytes(byte[] uncompressedXmlBytes, out byte[] compressedXmlBytes)
	{
		compressedXmlBytes = null;
		if (uncompressedXmlBytes == null)
		{
			return false;
		}
		using MemoryStream memoryStream = new MemoryStream();
		using (Package package = Package.Open(memoryStream, FileMode.Create))
		{
			PackagePart packagePart = package.CreatePart(defaultXmlContentPackagePartUri, "text/xml", CompressionOption.Normal);
			try
			{
				packagePart.GetStream().Write(uncompressedXmlBytes, 0, uncompressedXmlBytes.Length);
			}
			catch (IOException)
			{
				return false;
			}
		}
		compressedXmlBytes = memoryStream.ToArray();
		return true;
	}
}
