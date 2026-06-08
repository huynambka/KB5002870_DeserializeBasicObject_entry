using System;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Web.Services.Protocols;
using System.Xml;

namespace Microsoft.Office.Access.Services;

internal static class ExceptionHelper
{
	private static class NonLocalizedStrings
	{
		internal const string Argument = "Value does not fall within the expected range.";

		internal const string ArgumentNull = "Value cannot be null.";

		internal const string ArgumentOutOfRange = "Specified argument was out of the range of valid values.";

		internal const string InvalidString = "Specified argument is an empty string or is too long.";

		internal const string EnumAttributeNotFound = "Internal";

		internal const string EnumMemberNotFound = "Internal";

		internal const string InvalidEnumArgument = "The value of argument '{0}' ({1}) is invalid for Enum type '{2}'.";
	}

	internal static void VerifyArgumentNonNull(object argument, string argumentName)
	{
		if (argument == null)
		{
			throw NewArgumentNullException(argumentName);
		}
	}

	internal static void VerifyStringArgumentValid(string argument, string argumentName)
	{
		VerifyStringArgumentValid(argument, argumentName, trim: false);
	}

	internal static void VerifyStringArgumentValid(string argument, string argumentName, bool trim)
	{
		if (argument == null)
		{
			throw NewArgumentNullException(argumentName);
		}
		if ((!trim && argument.Length == 0) || (trim && argument.Trim().Length == 0))
		{
			throw NewInvalidStringArgumentException(argument, argumentName);
		}
	}

	internal static void VerifyStringArgumentLength(string argument, string argumentName, long maxLength)
	{
		VerifyStringArgumentLength(argument, argumentName, maxLength, mayBeEmpty: false, mayBeNull: false);
	}

	internal static void VerifyStringArgumentLength(string argument, string argumentName, long maxLength, bool mayBeEmpty)
	{
		VerifyStringArgumentLength(argument, argumentName, maxLength, mayBeEmpty, mayBeNull: false);
	}

	internal static void VerifyStringArgumentLength(string argument, string argumentName, long maxLength, bool mayBeEmpty, bool mayBeNull)
	{
		if (argument == null)
		{
			if (!mayBeNull)
			{
				throw NewArgumentNullException(argumentName);
			}
			return;
		}
		if (argument.Length == 0 && !mayBeEmpty)
		{
			throw NewInvalidStringArgumentException(argument, argumentName);
		}
		if (argument.Length > maxLength)
		{
			throw NewInvalidStringArgumentException(argument, argumentName);
		}
	}

	internal static Exception NewArgumentException(string argumentName)
	{
		return NewArgumentException("Value does not fall within the expected range.", argumentName);
	}

	internal static Exception NewArgumentException(string message, string argumentName)
	{
		return new ArgumentException(message, argumentName);
	}

	internal static Exception NewArgumentNullException(string argumentName)
	{
		return new ArgumentNullException(argumentName, "Value cannot be null.");
	}

	internal static Exception NewArgumentOutOfRangeException(string argumentName, object actualValue)
	{
		return new ArgumentOutOfRangeException(argumentName, actualValue, "Specified argument was out of the range of valid values.");
	}

	internal static Exception NewInvalidEnumArgumentException(string argumentName, int invalidValue, Type enumClass)
	{
		string message = string.Format(CultureInfo.InvariantCulture, "The value of argument '{0}' ({1}) is invalid for Enum type '{2}'.", new object[3] { argumentName, invalidValue, enumClass });
		return new InvalidEnumArgumentException(message);
	}

	internal static Exception NewInvalidStringArgumentException(string argument, string argumentName)
	{
		if (argument == null)
		{
			return NewArgumentNullException(argumentName);
		}
		return new ArgumentException("Specified argument is an empty string or is too long.", argumentName);
	}

	internal static Exception NewWin32Exception()
	{
		return new Win32Exception();
	}

	internal static Exception NewWin32Exception(int errorCode)
	{
		return new Win32Exception(errorCode);
	}

	internal static XmlQualifiedName GetMessageIdCode(AccessServerMessageId messageId)
	{
		SoapErrorCodeAttribute soapErrorCodeAttribute = GetSoapErrorCodeAttribute(messageId);
		if (soapErrorCodeAttribute == null)
		{
			return SoapException.ServerFaultCode;
		}
		return soapErrorCodeAttribute.Code;
	}

	internal static XmlNode GetMessageDetail(AccessServerMessage message)
	{
		XmlDocument xmlDocument = new XmlDocument();
		XmlNode xmlNode = xmlDocument.CreateElement("soap", "Detail", "http://www.w3.org/2003/05/soap-envelope");
		string text = message.RequestCorrelationId.ToString();
		string innerText = message.Timestamp.ToString();
		if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text))
		{
			XmlNode xmlNode2 = xmlDocument.CreateElement("soap", "TechDetail", "http://www.w3.org/2003/05/soap-envelope");
			XmlNode xmlNode3 = xmlDocument.CreateElement("CorrelationID");
			xmlNode3.InnerText = text;
			XmlNode xmlNode4 = xmlDocument.CreateElement("Timestamp");
			xmlNode4.InnerText = innerText;
			xmlNode2.AppendChild(xmlNode3);
			xmlNode2.AppendChild(xmlNode4);
			xmlNode.AppendChild(xmlNode2);
		}
		return xmlNode;
	}

	internal static SoapFaultSubCode GetMessageIdSubcode(AccessServerMessageId messageId)
	{
		SoapErrorCodeAttribute soapErrorCodeAttribute = GetSoapErrorCodeAttribute(messageId);
		XmlQualifiedName code = ((soapErrorCodeAttribute == null) ? new XmlQualifiedName(messageId.ToString(), SoapErrorCodeAttribute.SubcodeNamespace) : soapErrorCodeAttribute.Subcode);
		return new SoapFaultSubCode(code);
	}

	internal static string GetEnumDescription(Enum enumValue, params object[] args)
	{
		Type type = enumValue.GetType();
		string result = string.Empty;
		MemberInfo[] member = type.GetMember(enumValue.ToString());
		if (member.Length == 0 || member[0] == null)
		{
			return "Internal";
		}
		Type typeFromHandle = typeof(ResourceIdAttribute);
		object[] customAttributes = member[0].GetCustomAttributes(typeFromHandle, inherit: true);
		if (customAttributes.Length == 0 || customAttributes[0] == null)
		{
			typeFromHandle = typeof(NonLocalizedDescriptionAttribute);
			customAttributes = member[0].GetCustomAttributes(typeFromHandle, inherit: true);
			if (customAttributes.Length == 0 || customAttributes[0] == null)
			{
				return "Internal";
			}
		}
		if (typeFromHandle == typeof(ResourceIdAttribute))
		{
			if (customAttributes[0] is ResourceIdAttribute { ResourceId: var resourceId })
			{
				result = StringManager.GetString(resourceId, args);
			}
		}
		else if (customAttributes[0] is NonLocalizedDescriptionAttribute nonLocalizedDescriptionAttribute)
		{
			result = ((args == null || args.Length <= 0) ? nonLocalizedDescriptionAttribute.Description : string.Format(CultureInfo.InvariantCulture, nonLocalizedDescriptionAttribute.Description, args));
		}
		return result;
	}

	internal static bool VerifyEnumerationValue<T>(T enumValue)
	{
		return Enum.IsDefined(typeof(T), enumValue);
	}

	internal static bool IsUnrecoverable(Exception e)
	{
		if (e is CriticalException)
		{
			HelperMethods.HandleShutdown(e);
		}
		return false;
	}

	internal static bool IsUnrecoverable(Exception e, params Type[] recoverableTypes)
	{
		foreach (Type type in recoverableTypes)
		{
			if (type.IsAssignableFrom(e.GetType()))
			{
				return false;
			}
		}
		return IsUnrecoverable(e);
	}

	private static SoapErrorCodeAttribute GetSoapErrorCodeAttribute(Enum enumValue)
	{
		Type type = enumValue.GetType();
		MemberInfo[] member = type.GetMember(enumValue.ToString());
		object[] customAttributes = member[0].GetCustomAttributes(typeof(SoapErrorCodeAttribute), inherit: true);
		if (customAttributes == null || customAttributes.Length == 0)
		{
			return null;
		}
		return customAttributes[0] as SoapErrorCodeAttribute;
	}
}
