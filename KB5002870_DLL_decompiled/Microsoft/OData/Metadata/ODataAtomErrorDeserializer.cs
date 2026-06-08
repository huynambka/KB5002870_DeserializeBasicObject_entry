using System;
using System.Xml;

namespace Microsoft.OData.Metadata;

internal sealed class ODataAtomErrorDeserializer
{
	[Flags]
	private enum DuplicateErrorElementPropertyBitMask
	{
		None = 0,
		Code = 1,
		Message = 2,
		InnerError = 4
	}

	[Flags]
	private enum DuplicateInnerErrorElementPropertyBitMask
	{
		None = 0,
		Message = 1,
		TypeName = 2,
		StackTrace = 4,
		InternalException = 8
	}

	internal static ODataError ReadErrorElement(BufferingXmlReader xmlReader, int maxInnerErrorDepth)
	{
		ODataError oDataError = new ODataError();
		DuplicateErrorElementPropertyBitMask elementsFoundBitField = DuplicateErrorElementPropertyBitMask.None;
		if (!xmlReader.IsEmptyElement)
		{
			xmlReader.Read();
			do
			{
				XmlNodeType nodeType = xmlReader.NodeType;
				if (nodeType != XmlNodeType.Element)
				{
					if (nodeType == XmlNodeType.EndElement)
					{
						continue;
					}
				}
				else if (xmlReader.NamespaceEquals(xmlReader.ODataMetadataNamespace))
				{
					switch (xmlReader.LocalName)
					{
					case "code":
						VerifyErrorElementNotFound(ref elementsFoundBitField, DuplicateErrorElementPropertyBitMask.Code, "code");
						oDataError.ErrorCode = xmlReader.ReadElementValue();
						continue;
					case "message":
						VerifyErrorElementNotFound(ref elementsFoundBitField, DuplicateErrorElementPropertyBitMask.Message, "message");
						oDataError.Message = xmlReader.ReadElementValue();
						continue;
					case "innererror":
						VerifyErrorElementNotFound(ref elementsFoundBitField, DuplicateErrorElementPropertyBitMask.InnerError, "innererror");
						oDataError.InnerError = ReadInnerErrorElement(xmlReader, 0, maxInnerErrorDepth);
						continue;
					}
				}
				xmlReader.Skip();
			}
			while (xmlReader.NodeType != XmlNodeType.EndElement);
		}
		return oDataError;
	}

	private static void VerifyErrorElementNotFound(ref DuplicateErrorElementPropertyBitMask elementsFoundBitField, DuplicateErrorElementPropertyBitMask elementFoundBitMask, string elementName)
	{
		if ((elementsFoundBitField & elementFoundBitMask) == elementFoundBitMask)
		{
			throw new ODataException(Strings.ODataAtomErrorDeserializer_MultipleErrorElementsWithSameName(elementName));
		}
		elementsFoundBitField |= elementFoundBitMask;
	}

	private static void VerifyInnerErrorElementNotFound(ref DuplicateInnerErrorElementPropertyBitMask elementsFoundBitField, DuplicateInnerErrorElementPropertyBitMask elementFoundBitMask, string elementName)
	{
		if ((elementsFoundBitField & elementFoundBitMask) == elementFoundBitMask)
		{
			throw new ODataException(Strings.ODataAtomErrorDeserializer_MultipleInnerErrorElementsWithSameName(elementName));
		}
		elementsFoundBitField |= elementFoundBitMask;
	}

	private static ODataInnerError ReadInnerErrorElement(BufferingXmlReader xmlReader, int recursionDepth, int maxInnerErrorDepth)
	{
		ValidationUtils.IncreaseAndValidateRecursionDepth(ref recursionDepth, maxInnerErrorDepth);
		ODataInnerError oDataInnerError = new ODataInnerError();
		DuplicateInnerErrorElementPropertyBitMask elementsFoundBitField = DuplicateInnerErrorElementPropertyBitMask.None;
		if (!xmlReader.IsEmptyElement)
		{
			xmlReader.Read();
			do
			{
				XmlNodeType nodeType = xmlReader.NodeType;
				if (nodeType != XmlNodeType.Element)
				{
					if (nodeType == XmlNodeType.EndElement)
					{
						continue;
					}
				}
				else if (xmlReader.NamespaceEquals(xmlReader.ODataMetadataNamespace))
				{
					switch (xmlReader.LocalName)
					{
					case "message":
						VerifyInnerErrorElementNotFound(ref elementsFoundBitField, DuplicateInnerErrorElementPropertyBitMask.Message, "message");
						oDataInnerError.Message = xmlReader.ReadElementValue();
						continue;
					case "type":
						VerifyInnerErrorElementNotFound(ref elementsFoundBitField, DuplicateInnerErrorElementPropertyBitMask.TypeName, "type");
						oDataInnerError.TypeName = xmlReader.ReadElementValue();
						continue;
					case "stacktrace":
						VerifyInnerErrorElementNotFound(ref elementsFoundBitField, DuplicateInnerErrorElementPropertyBitMask.StackTrace, "stacktrace");
						oDataInnerError.StackTrace = xmlReader.ReadElementValue();
						continue;
					case "internalexception":
						VerifyInnerErrorElementNotFound(ref elementsFoundBitField, DuplicateInnerErrorElementPropertyBitMask.InternalException, "internalexception");
						oDataInnerError.InnerError = ReadInnerErrorElement(xmlReader, recursionDepth, maxInnerErrorDepth);
						continue;
					}
				}
				xmlReader.Skip();
			}
			while (xmlReader.NodeType != XmlNodeType.EndElement);
		}
		xmlReader.Read();
		return oDataInnerError;
	}
}
