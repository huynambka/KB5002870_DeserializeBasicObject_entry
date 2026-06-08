using System.Xml;

namespace Microsoft.AnalysisServices;

public sealed class DismissedValidationResult
{
	internal const string AnnotationName = "B77886FF900E4C18A95F79A6BFA488A9";

	internal const string AnnotationNamespace = "B77886FF900E4C18A95F79A6BFA488A9";

	private ValidationResult validationResult;

	private XmlNode xmlNode;

	public ValidationResult ValidationResult => validationResult;

	public string Comments
	{
		get
		{
			return xmlNode.InnerText;
		}
		set
		{
			xmlNode.InnerText = value;
		}
	}

	internal DismissedValidationResult(ValidationResult validationResult, AnnotationCollection annotations, string comments)
	{
		Annotation annotation = annotations.Find("B77886FF900E4C18A95F79A6BFA488A9");
		if (annotation == null)
		{
			annotation = new Annotation("B77886FF900E4C18A95F79A6BFA488A9");
			annotations.Add(annotation);
		}
		XmlNode xmlNode = annotation.Value;
		if (xmlNode == null)
		{
			xmlNode = (annotation.Value = new XmlDocument().CreateNode(XmlNodeType.Element, "Results", "B77886FF900E4C18A95F79A6BFA488A9"));
		}
		this.xmlNode = validationResult.AppendTo(xmlNode);
		Comments = comments;
		this.validationResult = validationResult;
	}

	private DismissedValidationResult(ValidationResult validationResult, XmlNode node)
	{
		this.validationResult = validationResult;
		xmlNode = node;
	}

	internal static DismissedValidationResult TryToLoadFrom(XmlNode node)
	{
		ValidationResult validationResult = ValidationResult.TryToLoadFrom(node);
		if (validationResult != null)
		{
			return new DismissedValidationResult(validationResult, node);
		}
		return null;
	}

	internal void RemoveFromAnnotations()
	{
		xmlNode.ParentNode.RemoveChild(xmlNode);
	}
}
