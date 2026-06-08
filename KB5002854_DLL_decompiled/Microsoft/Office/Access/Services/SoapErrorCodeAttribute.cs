using System;
using System.Web.Services.Protocols;
using System.Xml;

namespace Microsoft.Office.Access.Services;

[AttributeUsage(AttributeTargets.Field)]
internal sealed class SoapErrorCodeAttribute : Attribute
{
	internal enum ErrorCodeType
	{
		Server,
		Client
	}

	private static class NonLocalizedStrings
	{
		internal const string InvalidSubcodeString = "Invalid character ':' in subcode. The colon will be added automatically by the SoapException.";
	}

	internal static readonly string SubcodeNamespace = "http://schemas.microsoft.com/office/14/access/server/soap/";

	private XmlQualifiedName m_code;

	private ErrorCodeType m_codeType;

	private XmlQualifiedName m_subcode;

	internal XmlQualifiedName Code => m_code;

	internal ErrorCodeType CodeType
	{
		get
		{
			return m_codeType;
		}
		set
		{
			if (value != ErrorCodeType.Server && value != ErrorCodeType.Client)
			{
				throw ExceptionHelper.NewInvalidEnumArgumentException("value", (int)value, typeof(ErrorCodeType));
			}
			m_codeType = value;
		}
	}

	internal XmlQualifiedName Subcode => m_subcode;

	internal SoapErrorCodeAttribute(string subcode)
		: this(subcode, ErrorCodeType.Server)
	{
	}

	internal SoapErrorCodeAttribute(string subcode, ErrorCodeType codeType)
	{
		if (subcode.Contains(":"))
		{
			throw ExceptionHelper.NewArgumentException("Invalid character ':' in subcode. The colon will be added automatically by the SoapException.", "subcode");
		}
		m_code = ErrorCodeTypeToXmlQualifiedName(codeType);
		m_subcode = new XmlQualifiedName(subcode, SubcodeNamespace);
	}

	private static XmlQualifiedName ErrorCodeTypeToXmlQualifiedName(ErrorCodeType codeType)
	{
		XmlQualifiedName empty = XmlQualifiedName.Empty;
		return codeType switch
		{
			ErrorCodeType.Client => SoapException.ClientFaultCode, 
			ErrorCodeType.Server => SoapException.ServerFaultCode, 
			_ => throw ExceptionHelper.NewInvalidEnumArgumentException("codeType", (int)codeType, typeof(ErrorCodeType)), 
		};
	}
}
