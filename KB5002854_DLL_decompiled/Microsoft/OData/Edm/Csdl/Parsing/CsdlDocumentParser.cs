using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using Microsoft.OData.Edm.Csdl.Parsing.Ast;
using Microsoft.OData.Edm.Csdl.Parsing.Common;
using Microsoft.OData.Edm.Validation;
using Microsoft.OData.Edm.Vocabularies;

namespace Microsoft.OData.Edm.Csdl.Parsing;

internal class CsdlDocumentParser : EdmXmlDocumentParser<CsdlSchema>
{
	private enum Optionality
	{
		Optional,
		Required
	}

	private Version artifactVersion;

	private int entityContainerCount;

	internal override IEnumerable<KeyValuePair<Version, string>> SupportedVersions => CsdlConstants.SupportedVersions.SelectMany((KeyValuePair<Version, string[]> kvp) => kvp.Value.Select((string ns) => new KeyValuePair<Version, string>(kvp.Key, ns)));

	internal CsdlDocumentParser(string documentPath, XmlReader reader)
		: base(documentPath, reader)
	{
		entityContainerCount = 0;
	}

	protected override bool TryGetDocumentElementParser(Version csdlArtifactVersion, XmlElementInfo rootElement, out XmlElementParser<CsdlSchema> parser)
	{
		EdmUtil.CheckArgumentNull(rootElement, "rootElement");
		artifactVersion = csdlArtifactVersion;
		if (string.Equals(rootElement.Name, "Schema", StringComparison.Ordinal))
		{
			parser = CreateRootElementParser();
			return true;
		}
		parser = null;
		return false;
	}

	protected override void AnnotateItem(object result, XmlElementValueCollection childValues)
	{
		if (!(result is CsdlElement csdlElement))
		{
			return;
		}
		foreach (XmlAnnotationInfo annotation in currentElement.Annotations)
		{
			csdlElement.AddAnnotation(new CsdlDirectValueAnnotation(annotation.NamespaceName, annotation.Name, annotation.Value, annotation.IsAttribute, annotation.Location));
		}
		foreach (CsdlAnnotation item in childValues.ValuesOfType<CsdlAnnotation>())
		{
			csdlElement.AddAnnotation(item);
		}
	}

	private XmlElementParser<CsdlSchema> CreateRootElementParser()
	{
		XmlElementParser<CsdlDocumentation> xmlElementParser = CsdlElement("Documentation", OnDocumentationElement, Element("Summary", (XmlElementInfo element, XmlElementValueCollection xmlElementValueCollection) => xmlElementValueCollection.FirstText.Value), Element("LongDescription", (XmlElementInfo element, XmlElementValueCollection xmlElementValueCollection) => xmlElementValueCollection.FirstText.TextValue));
		XmlElementParser<CsdlTypeReference> xmlElementParser2 = CsdlElement("ReferenceType", OnEntityReferenceTypeElement, xmlElementParser);
		XmlElementParser<CsdlTypeReference> xmlElementParser3 = CsdlElement("CollectionType", OnCollectionTypeElement, xmlElementParser, CsdlElement("TypeRef", OnTypeRefElement, xmlElementParser), xmlElementParser2);
		XmlElementParser<CsdlProperty> xmlElementParser4 = CsdlElement("Property", OnPropertyElement, xmlElementParser);
		XmlElementParser<CsdlExpressionBase> xmlElementParser5 = CsdlElement("String", (Func<XmlElementInfo, XmlElementValueCollection, CsdlExpressionBase>)OnStringConstantExpression, new XmlElementParser[0]);
		XmlElementParser<CsdlExpressionBase> xmlElementParser6 = CsdlElement("Binary", (Func<XmlElementInfo, XmlElementValueCollection, CsdlExpressionBase>)OnBinaryConstantExpression, new XmlElementParser[0]);
		XmlElementParser<CsdlExpressionBase> xmlElementParser7 = CsdlElement("Int", (Func<XmlElementInfo, XmlElementValueCollection, CsdlExpressionBase>)OnIntConstantExpression, new XmlElementParser[0]);
		XmlElementParser<CsdlExpressionBase> xmlElementParser8 = CsdlElement("Float", (Func<XmlElementInfo, XmlElementValueCollection, CsdlExpressionBase>)OnFloatConstantExpression, new XmlElementParser[0]);
		XmlElementParser<CsdlExpressionBase> xmlElementParser9 = CsdlElement("Guid", (Func<XmlElementInfo, XmlElementValueCollection, CsdlExpressionBase>)OnGuidConstantExpression, new XmlElementParser[0]);
		XmlElementParser<CsdlExpressionBase> xmlElementParser10 = CsdlElement("Decimal", (Func<XmlElementInfo, XmlElementValueCollection, CsdlExpressionBase>)OnDecimalConstantExpression, new XmlElementParser[0]);
		XmlElementParser<CsdlExpressionBase> xmlElementParser11 = CsdlElement("Bool", (Func<XmlElementInfo, XmlElementValueCollection, CsdlExpressionBase>)OnBoolConstantExpression, new XmlElementParser[0]);
		XmlElementParser<CsdlExpressionBase> xmlElementParser12 = CsdlElement("Duration", (Func<XmlElementInfo, XmlElementValueCollection, CsdlExpressionBase>)OnDurationConstantExpression, new XmlElementParser[0]);
		XmlElementParser<CsdlExpressionBase> xmlElementParser13 = CsdlElement("Date", (Func<XmlElementInfo, XmlElementValueCollection, CsdlExpressionBase>)OnDateConstantExpression, new XmlElementParser[0]);
		XmlElementParser<CsdlExpressionBase> xmlElementParser14 = CsdlElement("TimeOfDay", (Func<XmlElementInfo, XmlElementValueCollection, CsdlExpressionBase>)OnTimeOfDayConstantExpression, new XmlElementParser[0]);
		XmlElementParser<CsdlExpressionBase> xmlElementParser15 = CsdlElement("DateTimeOffset", (Func<XmlElementInfo, XmlElementValueCollection, CsdlExpressionBase>)OnDateTimeOffsetConstantExpression, new XmlElementParser[0]);
		XmlElementParser<CsdlExpressionBase> xmlElementParser16 = CsdlElement("Null", (Func<XmlElementInfo, XmlElementValueCollection, CsdlExpressionBase>)OnNullConstantExpression, new XmlElementParser[0]);
		XmlElementParser<CsdlExpressionBase> xmlElementParser17 = CsdlElement("Path", (Func<XmlElementInfo, XmlElementValueCollection, CsdlExpressionBase>)OnPathExpression, new XmlElementParser[0]);
		XmlElementParser<CsdlExpressionBase> xmlElementParser18 = CsdlElement("PropertyPath", (Func<XmlElementInfo, XmlElementValueCollection, CsdlExpressionBase>)OnPropertyPathExpression, new XmlElementParser[0]);
		XmlElementParser<CsdlExpressionBase> xmlElementParser19 = CsdlElement("NavigationPropertyPath", (Func<XmlElementInfo, XmlElementValueCollection, CsdlExpressionBase>)OnNavigationPropertyPathExpression, new XmlElementParser[0]);
		XmlElementParser<CsdlExpressionBase> xmlElementParser20 = CsdlElement("EnumMember", (Func<XmlElementInfo, XmlElementValueCollection, CsdlExpressionBase>)OnEnumMemberExpression, new XmlElementParser[0]);
		XmlElementParser<CsdlExpressionBase> xmlElementParser21 = CsdlElement("If", OnIfExpression);
		XmlElementParser<CsdlExpressionBase> xmlElementParser22 = CsdlElement("Cast", OnCastExpression);
		XmlElementParser<CsdlExpressionBase> xmlElementParser23 = CsdlElement("IsType", OnIsTypeExpression);
		XmlElementParser<CsdlPropertyValue> xmlElementParser24 = CsdlElement("PropertyValue", OnPropertyValueElement);
		XmlElementParser<CsdlRecordExpression> xmlElementParser25 = CsdlElement("Record", OnRecordElement, xmlElementParser24);
		XmlElementParser<CsdlLabeledExpression> xmlElementParser26 = CsdlElement("LabeledElement", OnLabeledElement);
		XmlElementParser<CsdlCollectionExpression> xmlElementParser27 = CsdlElement("Collection", OnCollectionElement);
		XmlElementParser<CsdlExpressionBase> xmlElementParser28 = CsdlElement("Apply", (Func<XmlElementInfo, XmlElementValueCollection, CsdlExpressionBase>)OnApplyElement, new XmlElementParser[0]);
		XmlElementParser<CsdlExpressionBase> xmlElementParser29 = CsdlElement("LabeledElementReference", (Func<XmlElementInfo, XmlElementValueCollection, CsdlExpressionBase>)OnLabeledElementReferenceExpression, new XmlElementParser[0]);
		XmlElementParser[] children = new XmlElementParser[25]
		{
			xmlElementParser5, xmlElementParser6, xmlElementParser7, xmlElementParser8, xmlElementParser9, xmlElementParser10, xmlElementParser11, xmlElementParser13, xmlElementParser15, xmlElementParser12,
			xmlElementParser14, xmlElementParser16, xmlElementParser17, xmlElementParser18, xmlElementParser19, xmlElementParser21, xmlElementParser23, xmlElementParser22, xmlElementParser25, xmlElementParser27,
			xmlElementParser29, xmlElementParser24, xmlElementParser26, xmlElementParser20, xmlElementParser28
		};
		AddChildParsers(xmlElementParser21, children);
		AddChildParsers(xmlElementParser22, children);
		AddChildParsers(xmlElementParser23, children);
		AddChildParsers(xmlElementParser24, children);
		AddChildParsers(xmlElementParser27, children);
		AddChildParsers(xmlElementParser26, children);
		AddChildParsers(xmlElementParser28, children);
		XmlElementParser<CsdlAnnotation> xmlElementParser30 = CsdlElement("Annotation", OnAnnotationElement);
		AddChildParsers(xmlElementParser30, children);
		xmlElementParser4.AddChildParser(xmlElementParser30);
		xmlElementParser3.AddChildParser(xmlElementParser3);
		return CsdlElement("Schema", OnSchemaElement, xmlElementParser, CsdlElement("ComplexType", OnComplexTypeElement, xmlElementParser, xmlElementParser4, CsdlElement("NavigationProperty", OnNavigationPropertyElement, xmlElementParser, CsdlElement("ReferentialConstraint", OnReferentialConstraintElement, xmlElementParser), CsdlElement("OnDelete", OnDeleteActionElement, xmlElementParser), xmlElementParser30), xmlElementParser30), CsdlElement("EntityType", OnEntityTypeElement, xmlElementParser, CsdlElement("Key", OnEntityKeyElement, CsdlElement("PropertyRef", OnPropertyRefElement)), xmlElementParser4, CsdlElement("NavigationProperty", OnNavigationPropertyElement, xmlElementParser, CsdlElement("ReferentialConstraint", OnReferentialConstraintElement, xmlElementParser), CsdlElement("OnDelete", OnDeleteActionElement, xmlElementParser), xmlElementParser30), xmlElementParser30), CsdlElement("EnumType", OnEnumTypeElement, xmlElementParser, CsdlElement("Member", OnEnumMemberElement, xmlElementParser, xmlElementParser30), xmlElementParser30), CsdlElement("TypeDefinition", OnTypeDefinitionElement, xmlElementParser30), CsdlElement("Action", OnActionElement, xmlElementParser, CsdlElement("Parameter", OnParameterElement, xmlElementParser, CsdlElement("TypeRef", OnTypeRefElement, xmlElementParser), xmlElementParser3, xmlElementParser2, xmlElementParser30), CsdlElement("ReturnType", OnReturnTypeElement, xmlElementParser, CsdlElement("TypeRef", OnTypeRefElement, xmlElementParser), xmlElementParser3, xmlElementParser2), xmlElementParser30), CsdlElement("Function", (Func<XmlElementInfo, XmlElementValueCollection, CsdlOperation>)OnFunctionElement, new XmlElementParser[4]
		{
			xmlElementParser,
			CsdlElement("Parameter", OnParameterElement, xmlElementParser, CsdlElement("TypeRef", OnTypeRefElement, xmlElementParser), xmlElementParser3, xmlElementParser2, xmlElementParser30),
			CsdlElement("ReturnType", OnReturnTypeElement, xmlElementParser, CsdlElement("TypeRef", OnTypeRefElement, xmlElementParser), xmlElementParser3, xmlElementParser2),
			xmlElementParser30
		}), CsdlElement("Term", OnTermElement, CsdlElement("TypeRef", OnTypeRefElement, xmlElementParser), xmlElementParser3, xmlElementParser2, xmlElementParser30), CsdlElement("Annotations", OnAnnotationsElement, xmlElementParser30), CsdlElement("EntityContainer", OnEntityContainerElement, xmlElementParser, CsdlElement("EntitySet", OnEntitySetElement, xmlElementParser, CsdlElement("NavigationPropertyBinding", OnNavigationPropertyBindingElement), xmlElementParser30), CsdlElement("Singleton", OnSingletonElement, xmlElementParser, CsdlElement("NavigationPropertyBinding", OnNavigationPropertyBindingElement), xmlElementParser30), CsdlElement("ActionImport", OnActionImportElement, xmlElementParser, xmlElementParser30), CsdlElement("FunctionImport", (Func<XmlElementInfo, XmlElementValueCollection, CsdlOperationImport>)OnFunctionImportElement, new XmlElementParser[3]
		{
			xmlElementParser,
			CsdlElement("Parameter", OnFunctionImportParameterElement, xmlElementParser, xmlElementParser30),
			xmlElementParser30
		}), xmlElementParser30));
	}

	private static CsdlDocumentation Documentation(XmlElementValueCollection childValues)
	{
		return childValues.ValuesOfType<CsdlDocumentation>().FirstOrDefault();
	}

	private CsdlSchema OnSchemaElement(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		string namespaceName = Optional("Namespace") ?? string.Empty;
		string alias = OptionalAlias("Alias");
		return new CsdlSchema(namespaceName, alias, artifactVersion, childValues.ValuesOfType<CsdlStructuredType>(), childValues.ValuesOfType<CsdlEnumType>(), childValues.ValuesOfType<CsdlOperation>(), childValues.ValuesOfType<CsdlTerm>(), childValues.ValuesOfType<CsdlEntityContainer>(), childValues.ValuesOfType<CsdlAnnotations>(), childValues.ValuesOfType<CsdlTypeDefinition>(), Documentation(childValues), element.Location);
	}

	private CsdlDocumentation OnDocumentationElement(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		return new CsdlDocumentation(childValues["Summary"].TextValue, childValues["LongDescription"].TextValue, element.Location);
	}

	private CsdlComplexType OnComplexTypeElement(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		string name = Required("Name");
		string baseTypeName = OptionalQualifiedName("BaseType");
		bool isOpen = OptionalBoolean("OpenType") ?? false;
		bool isAbstract = OptionalBoolean("Abstract") ?? false;
		return new CsdlComplexType(name, baseTypeName, isAbstract, isOpen, childValues.ValuesOfType<CsdlProperty>(), childValues.ValuesOfType<CsdlNavigationProperty>(), Documentation(childValues), element.Location);
	}

	private CsdlEntityType OnEntityTypeElement(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		string name = Required("Name");
		string baseTypeName = OptionalQualifiedName("BaseType");
		bool isOpen = OptionalBoolean("OpenType") ?? false;
		bool isAbstract = OptionalBoolean("Abstract") ?? false;
		bool hasStream = OptionalBoolean("HasStream") ?? false;
		CsdlKey key = childValues.ValuesOfType<CsdlKey>().FirstOrDefault();
		return new CsdlEntityType(name, baseTypeName, isAbstract, isOpen, hasStream, key, childValues.ValuesOfType<CsdlProperty>(), childValues.ValuesOfType<CsdlNavigationProperty>(), Documentation(childValues), element.Location);
	}

	private CsdlProperty OnPropertyElement(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		string typeString = OptionalType("Type");
		CsdlTypeReference type = ParseTypeReference(typeString, childValues, element.Location, Optionality.Required);
		string name = Required("Name");
		string defaultValue = Optional("DefaultValue");
		return new CsdlProperty(name, type, defaultValue, Documentation(childValues), element.Location);
	}

	private CsdlTerm OnTermElement(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		string typeString = OptionalType("Type");
		CsdlTypeReference type = ParseTypeReference(typeString, childValues, element.Location, Optionality.Required);
		string name = Required("Name");
		string appliesTo = Optional("AppliesTo");
		string defaultValue = Optional("DefaultValue");
		return new CsdlTerm(name, type, appliesTo, defaultValue, Documentation(childValues), element.Location);
	}

	private CsdlAnnotations OnAnnotationsElement(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		string target = Required("Target");
		string qualifier = Optional("Qualifier");
		IEnumerable<CsdlAnnotation> annotations = childValues.ValuesOfType<CsdlAnnotation>();
		return new CsdlAnnotations(annotations, target, qualifier);
	}

	private CsdlAnnotation OnAnnotationElement(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		string term = RequiredQualifiedName("Term");
		string qualifier = Optional("Qualifier");
		CsdlExpressionBase expression = ParseAnnotationExpression(element, childValues);
		return new CsdlAnnotation(term, qualifier, expression, element.Location);
	}

	private CsdlPropertyValue OnPropertyValueElement(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		string property = Required("Property");
		CsdlExpressionBase expression = ParseAnnotationExpression(element, childValues);
		return new CsdlPropertyValue(property, expression, element.Location);
	}

	private CsdlRecordExpression OnRecordElement(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		string text = OptionalQualifiedName("Type");
		IEnumerable<CsdlPropertyValue> propertyValues = childValues.ValuesOfType<CsdlPropertyValue>();
		return new CsdlRecordExpression((text != null) ? new CsdlNamedTypeReference(text, isNullable: false, element.Location) : null, propertyValues, element.Location);
	}

	private CsdlCollectionExpression OnCollectionElement(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		string typeString = OptionalType("Type");
		CsdlTypeReference type = ParseTypeReference(typeString, childValues, element.Location, Optionality.Optional);
		IEnumerable<CsdlExpressionBase> elementValues = childValues.ValuesOfType<CsdlExpressionBase>();
		return new CsdlCollectionExpression(type, elementValues, element.Location);
	}

	private CsdlLabeledExpression OnLabeledElement(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		string label = Required("Name");
		IEnumerable<CsdlExpressionBase> source = childValues.ValuesOfType<CsdlExpressionBase>();
		if (source.Count() != 1)
		{
			ReportError(element.Location, EdmErrorCode.InvalidLabeledElementExpressionIncorrectNumberOfOperands, Strings.CsdlParser_InvalidLabeledElementExpressionIncorrectNumberOfOperands);
		}
		return new CsdlLabeledExpression(label, source.ElementAtOrDefault(0), element.Location);
	}

	private CsdlApplyExpression OnApplyElement(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		string function = Optional("Function");
		IEnumerable<CsdlExpressionBase> arguments = childValues.ValuesOfType<CsdlExpressionBase>();
		return new CsdlApplyExpression(function, arguments, element.Location);
	}

	private static void AddChildParsers(XmlElementParser parent, IEnumerable<XmlElementParser> children)
	{
		foreach (XmlElementParser child in children)
		{
			parent.AddChildParser(child);
		}
	}

	private static CsdlConstantExpression ConstantExpression(EdmValueKind kind, XmlElementValueCollection childValues, CsdlLocation location)
	{
		XmlTextValue firstText = childValues.FirstText;
		return new CsdlConstantExpression(kind, (firstText != null) ? firstText.TextValue : string.Empty, location);
	}

	private static CsdlConstantExpression OnIntConstantExpression(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		return ConstantExpression(EdmValueKind.Integer, childValues, element.Location);
	}

	private static CsdlConstantExpression OnStringConstantExpression(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		return ConstantExpression(EdmValueKind.String, childValues, element.Location);
	}

	private static CsdlConstantExpression OnBinaryConstantExpression(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		return ConstantExpression(EdmValueKind.Binary, childValues, element.Location);
	}

	private static CsdlConstantExpression OnFloatConstantExpression(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		return ConstantExpression(EdmValueKind.Floating, childValues, element.Location);
	}

	private static CsdlConstantExpression OnGuidConstantExpression(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		return ConstantExpression(EdmValueKind.Guid, childValues, element.Location);
	}

	private static CsdlConstantExpression OnDecimalConstantExpression(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		return ConstantExpression(EdmValueKind.Decimal, childValues, element.Location);
	}

	private static CsdlConstantExpression OnBoolConstantExpression(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		return ConstantExpression(EdmValueKind.Boolean, childValues, element.Location);
	}

	private static CsdlConstantExpression OnDurationConstantExpression(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		return ConstantExpression(EdmValueKind.Duration, childValues, element.Location);
	}

	private static CsdlConstantExpression OnDateConstantExpression(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		return ConstantExpression(EdmValueKind.Date, childValues, element.Location);
	}

	private static CsdlConstantExpression OnDateTimeOffsetConstantExpression(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		return ConstantExpression(EdmValueKind.DateTimeOffset, childValues, element.Location);
	}

	private static CsdlConstantExpression OnTimeOfDayConstantExpression(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		return ConstantExpression(EdmValueKind.TimeOfDay, childValues, element.Location);
	}

	private static CsdlConstantExpression OnNullConstantExpression(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		return ConstantExpression(EdmValueKind.Null, childValues, element.Location);
	}

	private static CsdlPathExpression OnPathExpression(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		XmlTextValue firstText = childValues.FirstText;
		return new CsdlPathExpression((firstText != null) ? firstText.TextValue : string.Empty, element.Location);
	}

	private static CsdlPropertyPathExpression OnPropertyPathExpression(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		XmlTextValue firstText = childValues.FirstText;
		return new CsdlPropertyPathExpression((firstText != null) ? firstText.TextValue : string.Empty, element.Location);
	}

	private static CsdlNavigationPropertyPathExpression OnNavigationPropertyPathExpression(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		XmlTextValue firstText = childValues.FirstText;
		return new CsdlNavigationPropertyPathExpression((firstText != null) ? firstText.TextValue : string.Empty, element.Location);
	}

	private CsdlLabeledExpressionReferenceExpression OnLabeledElementReferenceExpression(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		string label = Required("Name");
		return new CsdlLabeledExpressionReferenceExpression(label, element.Location);
	}

	private CsdlEnumMemberExpression OnEnumMemberExpression(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		string enumMemberPath = RequiredEnumMemberPath(childValues.FirstText);
		return new CsdlEnumMemberExpression(enumMemberPath, element.Location);
	}

	private CsdlExpressionBase OnIfExpression(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		IEnumerable<CsdlExpressionBase> source = childValues.ValuesOfType<CsdlExpressionBase>();
		if (source.Count() != 3)
		{
			ReportError(element.Location, EdmErrorCode.InvalidIfExpressionIncorrectNumberOfOperands, Strings.CsdlParser_InvalidIfExpressionIncorrectNumberOfOperands);
		}
		return new CsdlIfExpression(source.ElementAtOrDefault(0), source.ElementAtOrDefault(1), source.ElementAtOrDefault(2), element.Location);
	}

	private CsdlExpressionBase OnCastExpression(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		string typeString = OptionalType("Type");
		CsdlTypeReference type = ParseTypeReference(typeString, childValues, element.Location, Optionality.Required);
		IEnumerable<CsdlExpressionBase> source = childValues.ValuesOfType<CsdlExpressionBase>();
		if (source.Count() != 1)
		{
			ReportError(element.Location, EdmErrorCode.InvalidCastExpressionIncorrectNumberOfOperands, Strings.CsdlParser_InvalidCastExpressionIncorrectNumberOfOperands);
		}
		return new CsdlCastExpression(type, source.ElementAtOrDefault(0), element.Location);
	}

	private CsdlExpressionBase OnIsTypeExpression(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		string typeString = OptionalType("Type");
		CsdlTypeReference type = ParseTypeReference(typeString, childValues, element.Location, Optionality.Required);
		IEnumerable<CsdlExpressionBase> source = childValues.ValuesOfType<CsdlExpressionBase>();
		if (source.Count() != 1)
		{
			ReportError(element.Location, EdmErrorCode.InvalidIsTypeExpressionIncorrectNumberOfOperands, Strings.CsdlParser_InvalidIsTypeExpressionIncorrectNumberOfOperands);
		}
		return new CsdlIsTypeExpression(type, source.ElementAtOrDefault(0), element.Location);
	}

	private CsdlTypeDefinition OnTypeDefinitionElement(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		string name = Required("Name");
		string underlyingTypeName = RequiredType("UnderlyingType");
		return new CsdlTypeDefinition(name, underlyingTypeName, element.Location);
	}

	private CsdlExpressionBase ParseAnnotationExpression(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		CsdlExpressionBase csdlExpressionBase = childValues.ValuesOfType<CsdlExpressionBase>().FirstOrDefault();
		if (csdlExpressionBase != null)
		{
			return csdlExpressionBase;
		}
		string text = Optional("Path");
		if (text != null)
		{
			return new CsdlPathExpression(text, element.Location);
		}
		string text2 = Optional("PropertyPath");
		if (text2 != null)
		{
			return new CsdlPropertyPathExpression(text2, element.Location);
		}
		string text3 = Optional("NavigationPropertyPath");
		if (text3 != null)
		{
			return new CsdlNavigationPropertyPathExpression(text3, element.Location);
		}
		string text4 = Optional("EnumMember");
		if (text4 != null)
		{
			return new CsdlEnumMemberExpression(ValidateEnumMembersPath(text4), element.Location);
		}
		string text5 = Optional("String");
		EdmValueKind kind;
		if (text5 != null)
		{
			kind = EdmValueKind.String;
		}
		else
		{
			text5 = Optional("Bool");
			if (text5 != null)
			{
				kind = EdmValueKind.Boolean;
			}
			else
			{
				text5 = Optional("Int");
				if (text5 != null)
				{
					kind = EdmValueKind.Integer;
				}
				else
				{
					text5 = Optional("Float");
					if (text5 != null)
					{
						kind = EdmValueKind.Floating;
					}
					else
					{
						text5 = Optional("DateTimeOffset");
						if (text5 != null)
						{
							kind = EdmValueKind.DateTimeOffset;
						}
						else
						{
							text5 = Optional("Duration");
							if (text5 != null)
							{
								kind = EdmValueKind.Duration;
							}
							else
							{
								text5 = Optional("Decimal");
								if (text5 != null)
								{
									kind = EdmValueKind.Decimal;
								}
								else
								{
									text5 = Optional("Binary");
									if (text5 != null)
									{
										kind = EdmValueKind.Binary;
									}
									else
									{
										text5 = Optional("Guid");
										if (text5 != null)
										{
											kind = EdmValueKind.Guid;
										}
										else
										{
											text5 = Optional("Date");
											if (text5 != null)
											{
												kind = EdmValueKind.Date;
											}
											else
											{
												text5 = Optional("TimeOfDay");
												if (text5 == null)
												{
													return null;
												}
												kind = EdmValueKind.TimeOfDay;
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		return new CsdlConstantExpression(kind, text5, element.Location);
	}

	private CsdlNamedTypeReference ParseNamedTypeReference(string typeName, bool isNullable, CsdlLocation parentLocation)
	{
		EdmPrimitiveTypeKind primitiveTypeKind = EdmCoreModel.Instance.GetPrimitiveTypeKind(typeName);
		bool Unbounded;
		int? maxLength;
		int? precision;
		int? scale;
		bool? unicode;
		int? srid;
		switch (primitiveTypeKind)
		{
		case EdmPrimitiveTypeKind.Boolean:
		case EdmPrimitiveTypeKind.Byte:
		case EdmPrimitiveTypeKind.Double:
		case EdmPrimitiveTypeKind.Guid:
		case EdmPrimitiveTypeKind.Int16:
		case EdmPrimitiveTypeKind.Int32:
		case EdmPrimitiveTypeKind.Int64:
		case EdmPrimitiveTypeKind.SByte:
		case EdmPrimitiveTypeKind.Single:
		case EdmPrimitiveTypeKind.Stream:
		case EdmPrimitiveTypeKind.Date:
			return new CsdlPrimitiveTypeReference(primitiveTypeKind, typeName, isNullable, parentLocation);
		case EdmPrimitiveTypeKind.Binary:
			ParseBinaryFacets(out Unbounded, out maxLength);
			return new CsdlBinaryTypeReference(Unbounded, maxLength, typeName, isNullable, parentLocation);
		case EdmPrimitiveTypeKind.DateTimeOffset:
		case EdmPrimitiveTypeKind.Duration:
		case EdmPrimitiveTypeKind.TimeOfDay:
			ParseTemporalFacets(out precision);
			return new CsdlTemporalTypeReference(primitiveTypeKind, precision, typeName, isNullable, parentLocation);
		case EdmPrimitiveTypeKind.Decimal:
			ParseDecimalFacets(out precision, out scale);
			return new CsdlDecimalTypeReference(precision, scale, typeName, isNullable, parentLocation);
		case EdmPrimitiveTypeKind.String:
			ParseStringFacets(out Unbounded, out maxLength, out unicode);
			return new CsdlStringTypeReference(Unbounded, maxLength, unicode, typeName, isNullable, parentLocation);
		case EdmPrimitiveTypeKind.Geography:
		case EdmPrimitiveTypeKind.GeographyPoint:
		case EdmPrimitiveTypeKind.GeographyLineString:
		case EdmPrimitiveTypeKind.GeographyPolygon:
		case EdmPrimitiveTypeKind.GeographyCollection:
		case EdmPrimitiveTypeKind.GeographyMultiPolygon:
		case EdmPrimitiveTypeKind.GeographyMultiLineString:
		case EdmPrimitiveTypeKind.GeographyMultiPoint:
			ParseSpatialFacets(out srid, 4326);
			return new CsdlSpatialTypeReference(primitiveTypeKind, srid, typeName, isNullable, parentLocation);
		case EdmPrimitiveTypeKind.Geometry:
		case EdmPrimitiveTypeKind.GeometryPoint:
		case EdmPrimitiveTypeKind.GeometryLineString:
		case EdmPrimitiveTypeKind.GeometryPolygon:
		case EdmPrimitiveTypeKind.GeometryCollection:
		case EdmPrimitiveTypeKind.GeometryMultiPolygon:
		case EdmPrimitiveTypeKind.GeometryMultiLineString:
		case EdmPrimitiveTypeKind.GeometryMultiPoint:
			ParseSpatialFacets(out srid, 0);
			return new CsdlSpatialTypeReference(primitiveTypeKind, srid, typeName, isNullable, parentLocation);
		case EdmPrimitiveTypeKind.None:
			if (string.Equals(typeName, "Edm.Untyped", StringComparison.Ordinal))
			{
				return new CsdlUntypedTypeReference(typeName, parentLocation);
			}
			break;
		}
		ParseTypeDefinitionFacets(out Unbounded, out maxLength, out unicode, out precision, out scale, out srid);
		return new CsdlNamedTypeReference(Unbounded, maxLength, unicode, precision, scale, srid, typeName, isNullable, parentLocation);
	}

	private CsdlTypeReference ParseTypeReference(string typeString, XmlElementValueCollection childValues, CsdlLocation parentLocation, Optionality typeInfoOptionality)
	{
		bool isNullable = OptionalBoolean("Nullable") ?? true;
		CsdlTypeReference csdlTypeReference = null;
		if (typeString != null)
		{
			string[] array = typeString.Split('(', ')');
			string text = array[0];
			switch (text)
			{
			case "Collection":
			{
				string typeName2 = ((array.Count() > 1) ? array[1] : typeString);
				csdlTypeReference = new CsdlExpressionTypeReference(new CsdlCollectionType(ParseNamedTypeReference(typeName2, isNullable, parentLocation), parentLocation), isNullable, parentLocation);
				break;
			}
			case "Ref":
			{
				string typeName = ((array.Count() > 1) ? array[1] : typeString);
				csdlTypeReference = new CsdlExpressionTypeReference(new CsdlEntityReferenceType(ParseNamedTypeReference(typeName, isNullable, parentLocation), parentLocation), isNullable: true, parentLocation);
				break;
			}
			default:
				csdlTypeReference = ParseNamedTypeReference(text, isNullable, parentLocation);
				break;
			}
		}
		else if (childValues != null)
		{
			csdlTypeReference = childValues.ValuesOfType<CsdlTypeReference>().FirstOrDefault();
		}
		if (csdlTypeReference == null && typeInfoOptionality == Optionality.Required)
		{
			if (childValues != null)
			{
				ReportError(parentLocation, EdmErrorCode.MissingType, Strings.CsdlParser_MissingTypeAttributeOrElement);
			}
			csdlTypeReference = new CsdlNamedTypeReference(string.Empty, isNullable, parentLocation);
		}
		return csdlTypeReference;
	}

	private CsdlNamedElement OnNavigationPropertyElement(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		string name = Required("Name");
		string type = RequiredType("Type");
		bool? nullable = OptionalBoolean("Nullable");
		string partner = Optional("Partner");
		bool? flag = OptionalBoolean("ContainsTarget");
		CsdlOnDelete onDelete = childValues.ValuesOfType<CsdlOnDelete>().FirstOrDefault();
		IEnumerable<CsdlReferentialConstraint> referentialConstraints = childValues.ValuesOfType<CsdlReferentialConstraint>().ToList();
		return new CsdlNavigationProperty(name, type, nullable, partner, flag ?? false, onDelete, referentialConstraints, Documentation(childValues), element.Location);
	}

	private static CsdlKey OnEntityKeyElement(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		return new CsdlKey(new List<CsdlPropertyReference>(childValues.ValuesOfType<CsdlPropertyReference>()), element.Location);
	}

	private CsdlPropertyReference OnPropertyRefElement(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		return new CsdlPropertyReference(Required("Name"), element.Location);
	}

	private CsdlEnumType OnEnumTypeElement(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		string name = Required("Name");
		string underlyingTypeName = OptionalType("UnderlyingType");
		return new CsdlEnumType(name, underlyingTypeName, OptionalBoolean("IsFlags") ?? false, childValues.ValuesOfType<CsdlEnumMember>(), Documentation(childValues), element.Location);
	}

	private CsdlEnumMember OnEnumMemberElement(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		string name = Required("Name");
		long? value = OptionalLong("Value");
		return new CsdlEnumMember(name, value, Documentation(childValues), element.Location);
	}

	private CsdlOnDelete OnDeleteActionElement(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		EdmOnDeleteAction action = RequiredOnDeleteAction("Action");
		return new CsdlOnDelete(action, Documentation(childValues), element.Location);
	}

	private CsdlReferentialConstraint OnReferentialConstraintElement(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		string propertyName = Required("Property");
		string referencedPropertyName = Required("ReferencedProperty");
		return new CsdlReferentialConstraint(propertyName, referencedPropertyName, Documentation(childValues), element.Location);
	}

	internal CsdlAction OnActionElement(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		string name = Required("Name");
		bool isBound = OptionalBoolean("IsBound") ?? false;
		string entitySetPath = Optional("EntitySetPath");
		IEnumerable<CsdlOperationParameter> parameters = childValues.ValuesOfType<CsdlOperationParameter>();
		CsdlTypeReference returnType = childValues.ValuesOfType<CsdlOperationReturnType>().FirstOrDefault()?.ReturnType;
		ReportOperationReadErrorsIfExist(entitySetPath, isBound, name);
		return new CsdlAction(name, parameters, returnType, isBound, entitySetPath, Documentation(childValues), element.Location);
	}

	internal CsdlFunction OnFunctionElement(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		string name = Required("Name");
		bool isBound = OptionalBoolean("IsBound") ?? false;
		string entitySetPath = Optional("EntitySetPath");
		bool isComposable = OptionalBoolean("IsComposable") ?? false;
		IEnumerable<CsdlOperationParameter> parameters = childValues.ValuesOfType<CsdlOperationParameter>();
		CsdlTypeReference returnType = childValues.ValuesOfType<CsdlOperationReturnType>().FirstOrDefault()?.ReturnType;
		ReportOperationReadErrorsIfExist(entitySetPath, isBound, name);
		return new CsdlFunction(name, parameters, returnType, isBound, entitySetPath, isComposable, Documentation(childValues), element.Location);
	}

	private void ReportOperationReadErrorsIfExist(string entitySetPath, bool isBound, string name)
	{
		if (entitySetPath != null && !isBound)
		{
			ReportError(currentElement.Location, EdmErrorCode.InvalidEntitySetPath, Strings.CsdlParser_InvalidEntitySetPathWithUnboundAction("Action", name));
		}
	}

	private CsdlOperationParameter OnParameterElement(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		string name = Required("Name");
		string typeString = OptionalType("Type");
		CsdlTypeReference type = ParseTypeReference(typeString, childValues, element.Location, Optionality.Required);
		return new CsdlOperationParameter(name, type, Documentation(childValues), element.Location);
	}

	private CsdlActionImport OnActionImportElement(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		string name = Required("Name");
		string schemaOperationQualifiedTypeName = RequiredQualifiedName("Action");
		string entitySet = Optional("EntitySet");
		return new CsdlActionImport(name, schemaOperationQualifiedTypeName, entitySet, Documentation(childValues), element.Location);
	}

	private CsdlFunctionImport OnFunctionImportElement(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		string name = Required("Name");
		string schemaOperationQualifiedTypeName = RequiredQualifiedName("Function");
		string entitySet = Optional("EntitySet");
		bool includeInServiceDocument = OptionalBoolean("IncludeInServiceDocument") ?? false;
		return new CsdlFunctionImport(name, schemaOperationQualifiedTypeName, entitySet, includeInServiceDocument, Documentation(childValues), element.Location);
	}

	private CsdlOperationParameter OnFunctionImportParameterElement(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		string name = Required("Name");
		string typeString = RequiredType("Type");
		CsdlTypeReference type = ParseTypeReference(typeString, null, element.Location, Optionality.Required);
		return new CsdlOperationParameter(name, type, Documentation(childValues), element.Location);
	}

	private CsdlTypeReference OnEntityReferenceTypeElement(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		string typeString = RequiredType("Type");
		return new CsdlExpressionTypeReference(new CsdlEntityReferenceType(ParseTypeReference(typeString, null, element.Location, Optionality.Required), element.Location), isNullable: true, element.Location);
	}

	private CsdlTypeReference OnTypeRefElement(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		string typeString = RequiredType("Type");
		return ParseTypeReference(typeString, null, element.Location, Optionality.Required);
	}

	private CsdlTypeReference OnCollectionTypeElement(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		string typeString = OptionalType("ElementType");
		CsdlTypeReference csdlTypeReference = ParseTypeReference(typeString, childValues, element.Location, Optionality.Required);
		return new CsdlExpressionTypeReference(new CsdlCollectionType(csdlTypeReference, element.Location), csdlTypeReference.IsNullable, element.Location);
	}

	private CsdlOperationReturnType OnReturnTypeElement(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		string typeString = RequiredType("Type");
		CsdlTypeReference returnType = ParseTypeReference(typeString, childValues, element.Location, Optionality.Required);
		return new CsdlOperationReturnType(returnType, element.Location);
	}

	private CsdlEntityContainer OnEntityContainerElement(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		string name = Required("Name");
		string extends = Optional("Extends");
		if (entityContainerCount++ > 0)
		{
			ReportError(currentElement.Location, EdmErrorCode.MetadataDocumentCannotHaveMoreThanOneEntityContainer, Strings.CsdlParser_MetadataDocumentCannotHaveMoreThanOneEntityContainer);
		}
		return new CsdlEntityContainer(name, extends, childValues.ValuesOfType<CsdlEntitySet>(), childValues.ValuesOfType<CsdlSingleton>(), childValues.ValuesOfType<CsdlOperationImport>(), Documentation(childValues), element.Location);
	}

	private CsdlEntitySet OnEntitySetElement(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		string name = Required("Name");
		string elementType = RequiredQualifiedName("EntityType");
		return new CsdlEntitySet(name, elementType, childValues.ValuesOfType<CsdlNavigationPropertyBinding>(), Documentation(childValues), element.Location);
	}

	private CsdlSingleton OnSingletonElement(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		string name = Required("Name");
		string type = RequiredQualifiedName("Type");
		return new CsdlSingleton(name, type, childValues.ValuesOfType<CsdlNavigationPropertyBinding>(), Documentation(childValues), element.Location);
	}

	private CsdlNavigationPropertyBinding OnNavigationPropertyBindingElement(XmlElementInfo element, XmlElementValueCollection childValues)
	{
		string path = Required("Path");
		string target = Required("Target");
		return new CsdlNavigationPropertyBinding(path, target, Documentation(childValues), element.Location);
	}

	private void ParseMaxLength(out bool Unbounded, out int? maxLength)
	{
		string text = Optional("MaxLength");
		if (text == null)
		{
			Unbounded = false;
			maxLength = null;
		}
		else if (text.EqualsOrdinalIgnoreCase("max"))
		{
			Unbounded = true;
			maxLength = null;
		}
		else
		{
			Unbounded = false;
			maxLength = OptionalMaxLength("MaxLength");
		}
	}

	private void ParseBinaryFacets(out bool Unbounded, out int? maxLength)
	{
		ParseMaxLength(out Unbounded, out maxLength);
	}

	private void ParseDecimalFacets(out int? precision, out int? scale)
	{
		precision = OptionalInteger("Precision");
		scale = OptionalScale("Scale");
	}

	private void ParseStringFacets(out bool Unbounded, out int? maxLength, out bool? unicode)
	{
		ParseMaxLength(out Unbounded, out maxLength);
		unicode = OptionalBoolean("Unicode") ?? true;
	}

	private void ParseTemporalFacets(out int? precision)
	{
		precision = OptionalInteger("Precision") ?? 0;
	}

	private void ParseSpatialFacets(out int? srid, int defaultSrid)
	{
		srid = OptionalSrid("SRID", defaultSrid);
	}

	private void ParseTypeDefinitionFacets(out bool isUnbounded, out int? maxLength, out bool? unicode, out int? precision, out int? scale, out int? srid)
	{
		ParseMaxLength(out isUnbounded, out maxLength);
		unicode = OptionalBoolean("Unicode");
		precision = OptionalInteger("Precision");
		scale = OptionalScale("Scale");
		srid = OptionalSrid("SRID", int.MinValue);
	}
}
