using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.OData.Edm.Csdl;
using Microsoft.OData.Edm.Validation;
using Microsoft.OData.Metadata;

namespace Microsoft.OData;

internal sealed class ODataMetadataOutputContext : ODataOutputContext
{
	private Stream messageOutputStream;

	private XmlWriter xmlWriter;

	[SuppressMessage("DataWeb.Usage", "AC0014", Justification = "Throws every time")]
	internal ODataMetadataOutputContext(ODataMessageInfo messageInfo, ODataMessageWriterSettings messageWriterSettings)
		: base(ODataFormat.Metadata, messageInfo, messageWriterSettings)
	{
		try
		{
			messageOutputStream = messageInfo.MessageStream;
			xmlWriter = ODataMetadataWriterUtils.CreateXmlWriter(messageOutputStream, messageWriterSettings, messageInfo.Encoding);
		}
		catch (Exception e)
		{
			if (ExceptionUtils.IsCatchableExceptionType(e))
			{
				messageOutputStream.Dispose();
			}
			throw;
		}
	}

	internal void Flush()
	{
		xmlWriter.Flush();
	}

	internal override void WriteInStreamError(ODataError error, bool includeDebugInformation)
	{
		ODataMetadataWriterUtils.WriteError(xmlWriter, error, includeDebugInformation, base.MessageWriterSettings.MessageQuotas.MaxNestingDepth);
		Flush();
	}

	internal override void WriteMetadataDocument()
	{
		IEnumerable<EdmError> enumerable = default(IEnumerable<EdmError>);
		if (!CsdlWriter.TryWriteCsdl(base.Model, xmlWriter, (CsdlTarget)1, ref enumerable))
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (EdmError item in enumerable)
			{
				stringBuilder.AppendLine(((object)item).ToString());
			}
			throw new ODataException(Strings.ODataMetadataOutputContext_ErrorWritingMetadata(stringBuilder.ToString()));
		}
		Flush();
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			if (xmlWriter != null)
			{
				xmlWriter.Flush();
				messageOutputStream.Dispose();
			}
		}
		finally
		{
			messageOutputStream = null;
			xmlWriter = null;
		}
		base.Dispose(disposing);
	}
}
