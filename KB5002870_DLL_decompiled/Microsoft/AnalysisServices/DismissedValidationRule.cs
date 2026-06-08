using System.Xml;

namespace Microsoft.AnalysisServices;

public sealed class DismissedValidationRule
{
	internal const string AnnotationName = "CA1792B06E6B48BDAD71EFE2A95A0F02";

	internal const string AnnotationNamespace = "CA1792B06E6B48BDAD71EFE2A95A0F02";

	private ValidationRule validationRule;

	private XmlNode xmlNode;

	public ValidationRule ValidationRule => validationRule;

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

	internal DismissedValidationRule(ValidationRule validationRule, AnnotationCollection annotations, string comments)
	{
		Annotation annotation = annotations.Find("CA1792B06E6B48BDAD71EFE2A95A0F02");
		if (annotation == null)
		{
			annotation = new Annotation("CA1792B06E6B48BDAD71EFE2A95A0F02");
			annotations.Add(annotation);
		}
		XmlNode xmlNode = annotation.Value;
		if (xmlNode == null)
		{
			xmlNode = (annotation.Value = new XmlDocument().CreateNode(XmlNodeType.Element, "Rules", "CA1792B06E6B48BDAD71EFE2A95A0F02"));
		}
		XmlDocument ownerDocument = xmlNode.OwnerDocument;
		XmlNode xmlNode3 = xmlNode.AppendChild(ownerDocument.CreateNode(XmlNodeType.Element, "Rule", "CA1792B06E6B48BDAD71EFE2A95A0F02"));
		xmlNode3.Attributes.Append(ownerDocument.CreateAttribute("id")).Value = XmlConvert.ToString(validationRule.ID);
		if (!string.IsNullOrEmpty(comments))
		{
			xmlNode3.AppendChild(ownerDocument.CreateTextNode(comments));
		}
		this.validationRule = validationRule;
		this.xmlNode = xmlNode3;
	}

	private DismissedValidationRule(ValidationRule validationRule, XmlNode node)
	{
		this.validationRule = validationRule;
		xmlNode = node;
	}

	internal void RemoveFromAnnotations()
	{
		xmlNode.ParentNode.RemoveChild(xmlNode);
	}

	internal static DismissedValidationRule TryToLoadFrom(XmlNode node)
	{
		ValidationRule validationRule = ValidationRule.Find(XmlConvert.ToInt32(node.Attributes["id"].Value));
		if (validationRule != null)
		{
			return new DismissedValidationRule(validationRule, node);
		}
		return null;
	}
}
