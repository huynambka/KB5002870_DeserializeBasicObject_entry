using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Xml;
using Microsoft.OData.Edm;
using Microsoft.OData.Edm.Csdl;
using Microsoft.OData.Edm.Validation;
using Microsoft.OData.Metadata;

namespace Microsoft.OData;

internal sealed class ODataMetadataInputContext : ODataInputContext
{
	private XmlReader baseXmlReader;

	private BufferingXmlReader xmlReader;

	[SuppressMessage("DataWeb.Usage", "AC0014", Justification = "Throws every time")]
	public ODataMetadataInputContext(ODataMessageInfo messageInfo, ODataMessageReaderSettings messageReaderSettings)
		: base(ODataFormat.Metadata, messageInfo, messageReaderSettings)
	{
		try
		{
			baseXmlReader = ODataMetadataReaderUtils.CreateXmlReader(messageInfo.MessageStream, messageInfo.Encoding, messageReaderSettings);
			xmlReader = new BufferingXmlReader(baseXmlReader, null, messageReaderSettings.BaseUri, disableXmlBase: false, messageReaderSettings.MessageQuotas.MaxNestingDepth);
		}
		catch (Exception e)
		{
			if (ExceptionUtils.IsCatchableExceptionType(e))
			{
				messageInfo.MessageStream.Dispose();
			}
			throw;
		}
	}

	internal override IEdmModel ReadMetadataDocument(Func<Uri, XmlReader> getReferencedModelReaderFunc)
	{
		return ReadMetadataDocumentImplementation(getReferencedModelReaderFunc);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			try
			{
				if (baseXmlReader != null)
				{
					((IDisposable)baseXmlReader).Dispose();
				}
			}
			finally
			{
				baseXmlReader = null;
				xmlReader = null;
			}
		}
		base.Dispose(disposing);
	}

	private IEdmModel ReadMetadataDocumentImplementation(Func<Uri, XmlReader> getReferencedModelReaderFunc)
	{
		IEdmModel result = default(IEdmModel);
		IEnumerable<EdmError> enumerable = default(IEnumerable<EdmError>);
		if (!CsdlReader.TryParse((XmlReader)xmlReader, getReferencedModelReaderFunc, ref result, ref enumerable))
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (EdmError item in enumerable)
			{
				stringBuilder.AppendLine(((object)item).ToString());
			}
			throw new ODataException(Strings.ODataMetadataInputContext_ErrorReadingMetadata(stringBuilder.ToString()));
		}
		return result;
	}
}
