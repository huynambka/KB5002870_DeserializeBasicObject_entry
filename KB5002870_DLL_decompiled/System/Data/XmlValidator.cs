using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Globalization;
using System.Reflection;
using System.Xml.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace System.Data;

public sealed class XmlValidator
{
	public class TypeMappingProvider
	{
		private static readonly AssemblyName MscorlibAssemblyName = typeof(object).Assembly.GetName();

		private readonly IDictionary<string, Type> _mapping = new Dictionary<string, Type>();

		private void AddMapping<T>()
		{
			_mapping.Add(typeof(T).FullName, typeof(T));
		}

		public TypeMappingProvider()
		{
			AddMapping<SqlBinary>();
			AddMapping<SqlBoolean>();
			AddMapping<SqlByte>();
			AddMapping<SqlBytes>();
			AddMapping<SqlChars>();
			AddMapping<SqlDateTime>();
			AddMapping<SqlDecimal>();
			AddMapping<SqlDouble>();
			AddMapping<SqlGuid>();
			AddMapping<SqlInt16>();
			AddMapping<SqlInt32>();
			AddMapping<SqlInt64>();
			AddMapping<SqlMoney>();
			AddMapping<SqlSingle>();
			AddMapping<SqlString>();
			_mapping.Add("Type", typeof(Type));
		}

		public void Remap(ParsedType parsedType)
		{
			if (parsedType.AssemblyName == null)
			{
				if (_mapping.TryGetValue(parsedType.TypeName, out var value))
				{
					parsedType.TypeName = value.FullName;
					parsedType.BaseName = GetBaseType(value).FullName;
					parsedType.AssemblyName = value.Assembly.GetName();
				}
				else
				{
					parsedType.AssemblyName = MscorlibAssemblyName;
				}
			}
		}

		public static Type GetBaseType(Type type)
		{
			Type type2 = null;
			while (type != type2)
			{
				type2 = type;
				if (type.IsArray || type.IsPointer)
				{
					type = type.GetElementType();
					continue;
				}
				if (!type.IsGenericType || type.IsGenericTypeDefinition)
				{
					break;
				}
				type = type.GetGenericTypeDefinition();
			}
			return type;
		}
	}

	private readonly TypeMap _allowedTypes = new TypeMap();

	private readonly TypeMappingProvider _typeMapper = new TypeMappingProvider();

	private readonly Dictionary<string, HashSet<string>> _blockedElements = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase) { 
	{
		"http://www.w3.org/2001/XMLSchema",
		new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "import", "include", "redefine", "override" }
	} };

	private readonly Dictionary<string, HashSet<string>> _blockedAttributes = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase)
	{
		{
			"http://www.w3.org/2001/XMLSchema",
			new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "schemaLocation" }
		},
		{
			"http://www.w3.org/2001/XMLSchema-instance",
			new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "schemaLocation", "noNamespaceSchemaLocation" }
		}
	};

	private static readonly XmlValidator _default = new XmlValidator();

	public static XmlValidator Default => _default;

	public XmlValidator()
		: this(DefaultAllowList.Members)
	{
	}

	public XmlValidator(IEnumerable<Type> allowedTypes)
	{
		foreach (Type allowedType in allowedTypes)
		{
			_allowedTypes.Add(allowedType);
		}
	}

	public void ValidateXml(string xml)
	{
		if (!string.IsNullOrWhiteSpace(xml))
		{
			ValidateXml(XDocument.Load(XmlUtil.CreateSafeXmlReader(xml)));
		}
	}

	private bool IsAllowedExpression(string expression)
	{
		return expression.IndexOf("CONVERT", StringComparison.OrdinalIgnoreCase) < 0;
	}

	private bool IsAllowedType(string typeName, AssemblyName assemblyName)
	{
		if (typeName == null)
		{
			throw new ArgumentNullException("typeName");
		}
		if (assemblyName == null)
		{
			throw new ArgumentNullException("assemblyName");
		}
		while (true)
		{
			if (_allowedTypes.Contains(typeName, assemblyName))
			{
				return true;
			}
			if (!typeName.EndsWith("[]", StringComparison.Ordinal))
			{
				break;
			}
			typeName = typeName.Substring(0, typeName.Length - 2);
		}
		return false;
	}

	private bool IsAllowedType(ParsedType parsedType)
	{
		Stack<ParsedType> stack = new Stack<ParsedType>();
		stack.Push(parsedType);
		while (stack.Count > 0)
		{
			ParsedType parsedType2 = stack.Pop();
			_typeMapper.Remap(parsedType2);
			if (!_allowedTypes.Contains(parsedType2.BaseName, parsedType2.AssemblyName) || parsedType2.HasReference || parsedType2.HasPointer)
			{
				return false;
			}
			foreach (ParsedType innerType in parsedType2.InnerTypes)
			{
				stack.Push(innerType);
			}
		}
		return true;
	}

	private bool IsAllowedElement(XElement element)
	{
		string localName = element.Name.LocalName;
		string namespaceName = element.Name.NamespaceName;
		if (_blockedElements.TryGetValue(namespaceName, out var value))
		{
			return !value.Contains(localName);
		}
		return true;
	}

	private bool IsAllowedAttribute(XAttribute attribute)
	{
		string localName = attribute.Name.LocalName;
		string namespaceName = attribute.Name.NamespaceName;
		if (_blockedAttributes.TryGetValue(namespaceName, out var value))
		{
			return !value.Contains(localName);
		}
		return true;
	}

	private void ValidateExpressionIsAllowed(string expression)
	{
		if (!IsAllowedExpression(expression))
		{
			ThrowInvalidExpressionException(expression);
		}
	}

	private void ValidateTypeIsAllowed(string fullTypeName)
	{
		SPFarm local = SPFarm.Local;
		if (null != local && local.ServerDebugFlags.Contains(53021))
		{
			TypeInAssembly typeInAssembly = TypeNameParser.ParseAssemblyQualifiedName(fullTypeName);
			if (!IsAllowedType(typeInAssembly.TypeNameText, typeInAssembly.AssemblyNameText))
			{
				ThrowInvalidTypeException(fullTypeName);
			}
		}
		else
		{
			ParsedType parsedType = TypeNameParser.Default.ParseTypeName(fullTypeName);
			if (!IsAllowedType(parsedType))
			{
				ThrowInvalidTypeException(fullTypeName);
			}
		}
	}

	private void ValidateElementIsAllowed(XElement element)
	{
		if (!IsAllowedElement(element))
		{
			ThrowInvalidElementException(element);
		}
	}

	private void ValidateAttributesAreAllowed(XElement element)
	{
		foreach (XAttribute item in element.Attributes())
		{
			if (!IsAllowedAttribute(item))
			{
				ThrowInvalidAttributeException(element, item);
			}
		}
	}

	private void ValidateXml(XDocument document)
	{
		foreach (XElement item in document.Descendants())
		{
			ValidateElementIsAllowed(item);
			ValidateAttributesAreAllowed(item);
			foreach (XAttribute item2 in item.Attributes(Constants.MSD_DATATYPE_XName))
			{
				ValidateTypeIsAllowed(item2.Value);
			}
			foreach (XAttribute item3 in item.Attributes(Constants.MSD_INSTANCETYPE_XName))
			{
				ValidateTypeIsAllowed(item3.Value);
			}
			foreach (XAttribute item4 in item.Attributes(Constants.MSD_EXPRESSION_XName))
			{
				ValidateExpressionIsAllowed(item4.Value);
			}
		}
	}

	private void ThrowInvalidExpressionException(string expression)
	{
		throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The expression '{0}' is forbidden.", new object[1] { expression }));
	}

	private void ThrowInvalidTypeException(string typeName)
	{
		throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The parsed type '{0}' is forbidden.", new object[1] { typeName }));
	}

	private void ThrowInvalidElementException(XElement element)
	{
		ULS.SendTraceTag(503623948u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Found dangerous XML element: '{0}' in namespace '{1}'.", element.Name.LocalName, element.Name.NamespaceName);
		throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The element '{0}' is forbidden.", new object[1] { element.Name.LocalName }));
	}

	private void ThrowInvalidAttributeException(XElement element, XAttribute attribute)
	{
		ULS.SendTraceTag(503623947u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Found dangerous XML element: '{0}' with attribute: '{1}' in namespace '{2}'.", element.Name.LocalName, attribute.Name.LocalName, attribute.Name.NamespaceName);
		throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The element '{0}' attribute '{1}' is forbidden.", new object[2]
		{
			element.Name.LocalName,
			attribute.Name.LocalName
		}));
	}
}
