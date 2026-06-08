using System;
using System.Xml;
using Microsoft.OData.JsonLight;

namespace Microsoft.OData;

public sealed class ODataInstanceAnnotation : ODataAnnotatable
{
	public string Name { get; private set; }

	public ODataValue Value { get; private set; }

	public ODataInstanceAnnotation(string name, ODataValue value)
		: this(name, value, isCustomAnnotation: false)
	{
	}

	internal ODataInstanceAnnotation(string annotationName, ODataValue annotationValue, bool isCustomAnnotation)
	{
		ExceptionUtils.CheckArgumentStringNotNullOrEmpty(annotationName, "annotationName");
		if (!isCustomAnnotation && ODataAnnotationNames.IsODataAnnotationName(annotationName))
		{
			throw new ArgumentException(Strings.ODataInstanceAnnotation_ReservedNamesNotAllowed(annotationName, "odata."));
		}
		ValidateName(annotationName);
		ValidateValue(annotationValue);
		Name = annotationName;
		Value = annotationValue;
	}

	internal static void ValidateName(string name)
	{
		if (name.IndexOf('.') < 0 || name[0] == '.' || name[name.Length - 1] == '.')
		{
			throw new ArgumentException(Strings.ODataInstanceAnnotation_NeedPeriodInName(name));
		}
		try
		{
			XmlConvert.VerifyNCName(name);
		}
		catch (XmlException innerException)
		{
			throw new ArgumentException(Strings.ODataInstanceAnnotation_BadTermName(name), innerException);
		}
	}

	internal static void ValidateValue(ODataValue value)
	{
		ExceptionUtils.CheckArgumentNotNull(value, "value");
		if (value is ODataStreamReferenceValue)
		{
			throw new ArgumentException(Strings.ODataInstanceAnnotation_ValueCannotBeODataStreamReferenceValue, "value");
		}
	}
}
