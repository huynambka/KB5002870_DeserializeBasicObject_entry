using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using Microsoft.OData.Edm.Validation;

namespace Microsoft.OData.Edm.Csdl.Parsing.Common;

internal abstract class EdmXmlDocumentParser<TResult> : XmlDocumentParser<TResult>
{
	protected XmlElementInfo currentElement;

	private readonly Stack<XmlElementInfo> elementStack = new Stack<XmlElementInfo>();

	private HashSetInternal<string> edmNamespaces;

	internal abstract IEnumerable<KeyValuePair<Version, string>> SupportedVersions { get; }

	internal EdmXmlDocumentParser(string artifactLocation, XmlReader reader)
		: base(reader, artifactLocation)
	{
	}

	internal XmlAttributeInfo GetOptionalAttribute(XmlElementInfo element, string attributeName)
	{
		return element.Attributes[attributeName];
	}

	internal XmlAttributeInfo GetRequiredAttribute(XmlElementInfo element, string attributeName)
	{
		XmlAttributeInfo xmlAttributeInfo = element.Attributes[attributeName];
		if (xmlAttributeInfo.IsMissing)
		{
			ReportError(element.Location, EdmErrorCode.MissingAttribute, Strings.XmlParser_MissingAttribute(attributeName, element.Name));
			return xmlAttributeInfo;
		}
		return xmlAttributeInfo;
	}

	protected override XmlReader InitializeReader(XmlReader reader)
	{
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.CheckCharacters = true;
		xmlReaderSettings.CloseInput = false;
		xmlReaderSettings.IgnoreWhitespace = true;
		xmlReaderSettings.ConformanceLevel = ConformanceLevel.Auto;
		xmlReaderSettings.IgnoreComments = true;
		xmlReaderSettings.IgnoreProcessingInstructions = true;
		xmlReaderSettings.DtdProcessing = DtdProcessing.Prohibit;
		XmlReaderSettings settings = xmlReaderSettings;
		return XmlReader.Create(reader, settings);
	}

	protected override bool TryGetDocumentVersion(string xmlNamespaceName, out Version version, out string[] expectedNamespaces)
	{
		expectedNamespaces = SupportedVersions.Select((KeyValuePair<Version, string> v) => v.Value).ToArray();
		version = (from v in SupportedVersions
			where v.Value == xmlNamespaceName
			select v.Key).FirstOrDefault();
		return version != null;
	}

	protected override bool IsOwnedNamespace(string namespaceName)
	{
		return IsEdmNamespace(namespaceName);
	}

	protected XmlElementParser<TItem> CsdlElement<TItem>(string elementName, Func<XmlElementInfo, XmlElementValueCollection, TItem> initializer, params XmlElementParser[] childParsers) where TItem : class
	{
		return Element(elementName, delegate(XmlElementInfo element, XmlElementValueCollection childValues)
		{
			BeginItem(element);
			TItem result = initializer(element, childValues);
			AnnotateItem(result, childValues);
			EndItem();
			return result;
		}, childParsers);
	}

	protected void BeginItem(XmlElementInfo element)
	{
		elementStack.Push(element);
		currentElement = element;
	}

	protected abstract void AnnotateItem(object result, XmlElementValueCollection childValues);

	protected void EndItem()
	{
		elementStack.Pop();
		currentElement = ((elementStack.Count == 0) ? null : elementStack.Peek());
	}

	protected int? OptionalInteger(string attributeName)
	{
		XmlAttributeInfo optionalAttribute = GetOptionalAttribute(currentElement, attributeName);
		if (!optionalAttribute.IsMissing)
		{
			if (!EdmValueParser.TryParseInt(optionalAttribute.Value, out var result))
			{
				ReportError(currentElement.Location, EdmErrorCode.InvalidInteger, Strings.ValueParser_InvalidInteger(optionalAttribute.Value));
			}
			return result;
		}
		return null;
	}

	protected long? OptionalLong(string attributeName)
	{
		XmlAttributeInfo optionalAttribute = GetOptionalAttribute(currentElement, attributeName);
		if (!optionalAttribute.IsMissing)
		{
			if (!EdmValueParser.TryParseLong(optionalAttribute.Value, out var result))
			{
				ReportError(currentElement.Location, EdmErrorCode.InvalidLong, Strings.ValueParser_InvalidLong(optionalAttribute.Value));
			}
			return result;
		}
		return null;
	}

	protected int? OptionalSrid(string attributeName, int defaultSrid)
	{
		XmlAttributeInfo optionalAttribute = GetOptionalAttribute(currentElement, attributeName);
		if (!optionalAttribute.IsMissing)
		{
			int? result;
			if (optionalAttribute.Value.EqualsOrdinalIgnoreCase("Variable"))
			{
				result = null;
			}
			else if (!EdmValueParser.TryParseInt(optionalAttribute.Value, out result))
			{
				ReportError(currentElement.Location, EdmErrorCode.InvalidSrid, Strings.ValueParser_InvalidSrid(optionalAttribute.Value));
			}
			return result;
		}
		return defaultSrid;
	}

	protected int? OptionalScale(string attributeName)
	{
		XmlAttributeInfo optionalAttribute = GetOptionalAttribute(currentElement, attributeName);
		if (!optionalAttribute.IsMissing)
		{
			int? result;
			if (optionalAttribute.Value.EqualsOrdinalIgnoreCase("Variable"))
			{
				result = null;
			}
			else if (!EdmValueParser.TryParseInt(optionalAttribute.Value, out result))
			{
				ReportError(currentElement.Location, EdmErrorCode.InvalidSrid, Strings.ValueParser_InvalidScale(optionalAttribute.Value));
			}
			return result;
		}
		return 0;
	}

	protected int? OptionalMaxLength(string attributeName)
	{
		XmlAttributeInfo optionalAttribute = GetOptionalAttribute(currentElement, attributeName);
		if (!optionalAttribute.IsMissing)
		{
			if (!EdmValueParser.TryParseInt(optionalAttribute.Value, out var result))
			{
				ReportError(currentElement.Location, EdmErrorCode.InvalidMaxLength, Strings.ValueParser_InvalidMaxLength(optionalAttribute.Value));
			}
			return result;
		}
		return null;
	}

	protected EdmMultiplicity RequiredMultiplicity(string attributeName)
	{
		XmlAttributeInfo requiredAttribute = GetRequiredAttribute(currentElement, attributeName);
		if (!requiredAttribute.IsMissing)
		{
			switch (requiredAttribute.Value)
			{
			case "1":
				return EdmMultiplicity.One;
			case "0..1":
				return EdmMultiplicity.ZeroOrOne;
			case "*":
				return EdmMultiplicity.Many;
			}
			ReportError(currentElement.Location, EdmErrorCode.InvalidMultiplicity, Strings.CsdlParser_InvalidMultiplicity(requiredAttribute.Value));
		}
		return EdmMultiplicity.One;
	}

	protected EdmOnDeleteAction RequiredOnDeleteAction(string attributeName)
	{
		XmlAttributeInfo requiredAttribute = GetRequiredAttribute(currentElement, attributeName);
		if (!requiredAttribute.IsMissing)
		{
			switch (requiredAttribute.Value)
			{
			case "None":
				return EdmOnDeleteAction.None;
			case "Cascade":
				return EdmOnDeleteAction.Cascade;
			}
			ReportError(currentElement.Location, EdmErrorCode.InvalidOnDelete, Strings.CsdlParser_InvalidDeleteAction(requiredAttribute.Value));
		}
		return EdmOnDeleteAction.None;
	}

	protected bool? OptionalBoolean(string attributeName)
	{
		XmlAttributeInfo optionalAttribute = GetOptionalAttribute(currentElement, attributeName);
		if (!optionalAttribute.IsMissing)
		{
			if (!EdmValueParser.TryParseBool(optionalAttribute.Value, out var result))
			{
				ReportError(currentElement.Location, EdmErrorCode.InvalidBoolean, Strings.ValueParser_InvalidBoolean(optionalAttribute.Value));
			}
			return result;
		}
		return null;
	}

	protected string Optional(string attributeName)
	{
		XmlAttributeInfo optionalAttribute = GetOptionalAttribute(currentElement, attributeName);
		if (optionalAttribute.IsMissing)
		{
			return null;
		}
		return optionalAttribute.Value;
	}

	protected string Required(string attributeName)
	{
		XmlAttributeInfo requiredAttribute = GetRequiredAttribute(currentElement, attributeName);
		if (requiredAttribute.IsMissing)
		{
			return string.Empty;
		}
		return requiredAttribute.Value;
	}

	protected string OptionalAlias(string attributeName)
	{
		XmlAttributeInfo optionalAttribute = GetOptionalAttribute(currentElement, attributeName);
		if (!optionalAttribute.IsMissing)
		{
			return ValidateAlias(optionalAttribute.Value);
		}
		return null;
	}

	protected string RequiredAlias(string attributeName)
	{
		XmlAttributeInfo requiredAttribute = GetRequiredAttribute(currentElement, attributeName);
		if (!requiredAttribute.IsMissing)
		{
			return ValidateAlias(requiredAttribute.Value);
		}
		return null;
	}

	protected string RequiredEntitySetPath(string attributeName)
	{
		XmlAttributeInfo requiredAttribute = GetRequiredAttribute(currentElement, attributeName);
		if (!requiredAttribute.IsMissing)
		{
			return ValidateEntitySetPath(requiredAttribute.Value);
		}
		return null;
	}

	protected string RequiredEnumMemberPath(string attributeName)
	{
		XmlAttributeInfo requiredAttribute = GetRequiredAttribute(currentElement, attributeName);
		if (!requiredAttribute.IsMissing)
		{
			return ValidateEnumMemberPath(requiredAttribute.Value);
		}
		return null;
	}

	protected string RequiredEnumMemberPath(XmlTextValue text)
	{
		string path = ((text != null) ? text.TextValue : string.Empty);
		return ValidateEnumMembersPath(path);
	}

	protected string OptionalType(string attributeName)
	{
		XmlAttributeInfo optionalAttribute = GetOptionalAttribute(currentElement, attributeName);
		if (!optionalAttribute.IsMissing)
		{
			return ValidateTypeName(optionalAttribute.Value);
		}
		return null;
	}

	protected string RequiredType(string attributeName)
	{
		XmlAttributeInfo requiredAttribute = GetRequiredAttribute(currentElement, attributeName);
		if (!requiredAttribute.IsMissing)
		{
			return ValidateTypeName(requiredAttribute.Value);
		}
		return null;
	}

	protected string OptionalQualifiedName(string attributeName)
	{
		XmlAttributeInfo optionalAttribute = GetOptionalAttribute(currentElement, attributeName);
		if (!optionalAttribute.IsMissing)
		{
			return ValidateQualifiedName(optionalAttribute.Value);
		}
		return null;
	}

	protected string RequiredQualifiedName(string attributeName)
	{
		XmlAttributeInfo requiredAttribute = GetRequiredAttribute(currentElement, attributeName);
		if (!requiredAttribute.IsMissing)
		{
			return ValidateQualifiedName(requiredAttribute.Value);
		}
		return null;
	}

	protected string ValidateEnumMembersPath(string path)
	{
		if (string.IsNullOrEmpty(path.Trim()))
		{
			ReportError(currentElement.Location, EdmErrorCode.InvalidEnumMemberPath, Strings.CsdlParser_InvalidEnumMemberPath(path));
		}
		string[] array = (from s in path.Split(' ')
			where !string.IsNullOrEmpty(s)
			select s).ToArray();
		string text = null;
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			string[] array3 = text2.Split('/');
			if (array3.Count() != 2 || !EdmUtil.IsValidDottedName(array3[0]) || !EdmUtil.IsValidUndottedName(array3[1]))
			{
				ReportError(currentElement.Location, EdmErrorCode.InvalidEnumMemberPath, Strings.CsdlParser_InvalidEnumMemberPath(path));
			}
			if (text != null && array3[0] != text)
			{
				ReportError(currentElement.Location, EdmErrorCode.InvalidEnumMemberPath, Strings.CsdlParser_InvalidEnumMemberPath(path));
			}
			text = array3[0];
		}
		return string.Join(" ", array);
	}

	private string ValidateTypeName(string name)
	{
		string[] array = name.Split('(', ')');
		string text = array[0];
		switch (text)
		{
		case "Collection":
			if (array.Count() == 1)
			{
				return name;
			}
			text = array[1];
			break;
		case "Ref":
			if (array.Count() == 1)
			{
				ReportError(currentElement.Location, EdmErrorCode.InvalidTypeName, Strings.CsdlParser_InvalidTypeName(name));
				return name;
			}
			text = array[1];
			break;
		}
		if (EdmUtil.IsQualifiedName(text) || EdmCoreModel.Instance.GetPrimitiveTypeKind(text) != EdmPrimitiveTypeKind.None)
		{
			return name;
		}
		ReportError(currentElement.Location, EdmErrorCode.InvalidTypeName, Strings.CsdlParser_InvalidTypeName(name));
		return name;
	}

	private string ValidateAlias(string name)
	{
		if (!EdmUtil.IsValidUndottedName(name))
		{
			ReportError(currentElement.Location, EdmErrorCode.InvalidQualifiedName, Strings.CsdlParser_InvalidAlias(name));
		}
		return name;
	}

	private string ValidateEntitySetPath(string path)
	{
		string[] array = path.Split('/');
		if (array.Count() != 2 || !EdmUtil.IsValidDottedName(array[0]) || !EdmUtil.IsValidUndottedName(array[1]))
		{
			ReportError(currentElement.Location, EdmErrorCode.InvalidEntitySetPath, Strings.CsdlParser_InvalidEntitySetPath(path));
		}
		return path;
	}

	private string ValidateEnumMemberPath(string path)
	{
		string[] array = path.Split('/');
		if (array.Count() != 2 || !EdmUtil.IsValidDottedName(array[0]) || !EdmUtil.IsValidUndottedName(array[1]))
		{
			ReportError(currentElement.Location, EdmErrorCode.InvalidEnumMemberPath, Strings.CsdlParser_InvalidEnumMemberPath(path));
		}
		return path;
	}

	private string ValidateQualifiedName(string qualifiedName)
	{
		if (!EdmUtil.IsQualifiedName(qualifiedName))
		{
			ReportError(currentElement.Location, EdmErrorCode.InvalidQualifiedName, Strings.CsdlParser_InvalidQualifiedName(qualifiedName));
		}
		return qualifiedName;
	}

	private bool IsEdmNamespace(string xmlNamespaceUri)
	{
		if (edmNamespaces == null)
		{
			edmNamespaces = new HashSetInternal<string>();
			foreach (string[] value in CsdlConstants.SupportedVersions.Values)
			{
				string[] array = value;
				foreach (string thingToAdd in array)
				{
					edmNamespaces.Add(thingToAdd);
				}
			}
		}
		return edmNamespaces.Contains(xmlNamespaceUri);
	}
}
