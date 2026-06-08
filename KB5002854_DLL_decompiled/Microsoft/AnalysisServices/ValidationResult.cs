using System.Collections.Specialized;
using System.Xml;

namespace Microsoft.AnalysisServices;

public sealed class ValidationResult
{
	private ModelComponent source;

	private string sourcePath;

	private string sourceType;

	private ValidationRule rule;

	private string[] parameters;

	private string description;

	public ModelComponent Source => source;

	public string SourcePath
	{
		get
		{
			if (sourcePath != null)
			{
				return sourcePath;
			}
			if (source != null)
			{
				return source.GetObjectPath();
			}
			return null;
		}
	}

	public string SourceType
	{
		get
		{
			if (sourceType != null)
			{
				return sourceType;
			}
			if (source != null)
			{
				return source.GetType().Name;
			}
			return null;
		}
	}

	public ValidationRule Rule => rule;

	public string Description
	{
		get
		{
			if (description == null)
			{
				return rule.GetDescription(parameters);
			}
			return description;
		}
	}

	internal ValidationResult(ModelComponent source, ValidationRule rule, string[] parameters)
	{
		this.source = source;
		sourcePath = null;
		sourceType = null;
		this.rule = rule;
		this.parameters = parameters;
		description = null;
	}

	internal ValidationResult(ModelComponent source, string description, ValidationRule rule)
	{
		this.source = source;
		sourcePath = null;
		sourceType = null;
		this.rule = rule;
		parameters = null;
		this.description = description;
	}

	private ValidationResult(string sourcePath, string sourceType, ValidationRule rule, StringCollection parameters)
	{
		source = null;
		this.sourcePath = sourcePath;
		this.sourceType = sourceType;
		this.rule = rule;
		if (parameters == null || parameters.Count == 0)
		{
			this.parameters = null;
		}
		else
		{
			this.parameters = new string[parameters.Count];
			parameters.CopyTo(this.parameters, 0);
		}
		description = null;
	}

	public override string ToString()
	{
		if (source != null)
		{
			return ValidationSR.FullErrorText(source.FriendlyPath, Description);
		}
		return Description;
	}

	internal XmlNode AppendTo(XmlNode node)
	{
		XmlDocument ownerDocument = node.OwnerDocument;
		XmlNode xmlNode = node.AppendChild(ownerDocument.CreateNode(XmlNodeType.Element, "Result", "B77886FF900E4C18A95F79A6BFA488A9"));
		XmlAttributeCollection attributes = xmlNode.Attributes;
		attributes.Append(ownerDocument.CreateAttribute("sourcePath")).Value = SourcePath;
		attributes.Append(ownerDocument.CreateAttribute("sourceType")).Value = SourceType;
		attributes.Append(ownerDocument.CreateAttribute("rule")).Value = XmlConvert.ToString(rule.ID);
		if (parameters != null)
		{
			int i = 0;
			for (int num = parameters.Length; i < num; i++)
			{
				attributes.Append(ownerDocument.CreateAttribute("param" + i)).Value = parameters[i];
			}
		}
		return xmlNode;
	}

	internal static ValidationResult TryToLoadFrom(XmlNode node)
	{
		XmlAttribute xmlAttribute = node.Attributes["sourcePath"];
		if (xmlAttribute == null)
		{
			return null;
		}
		string value = xmlAttribute.Value;
		if (string.IsNullOrEmpty(value))
		{
			value = null;
		}
		xmlAttribute = node.Attributes["sourceType"];
		if (xmlAttribute == null)
		{
			return null;
		}
		string value2 = xmlAttribute.Value;
		if (string.IsNullOrEmpty(value2))
		{
			value2 = null;
		}
		xmlAttribute = node.Attributes["rule"];
		if (xmlAttribute == null)
		{
			return null;
		}
		if (!int.TryParse(xmlAttribute.Value, out var result))
		{
			return null;
		}
		ValidationRule validationRule = ValidationRule.Find(result);
		if (validationRule == null)
		{
			return null;
		}
		xmlAttribute = node.Attributes["param0"];
		if (xmlAttribute == null)
		{
			return new ValidationResult(value, value2, validationRule, null);
		}
		StringCollection stringCollection = new StringCollection();
		int num = 1;
		while (xmlAttribute != null)
		{
			stringCollection.Add(xmlAttribute.Value);
			xmlAttribute = node.Attributes["param" + num];
			num++;
		}
		return new ValidationResult(value, value2, validationRule, stringCollection);
	}

	internal bool IsTheSame(ValidationResult obj)
	{
		if (rule != obj.rule)
		{
			return false;
		}
		if (SourceType != obj.SourceType)
		{
			return false;
		}
		if (SourcePath != obj.SourcePath)
		{
			return false;
		}
		if (parameters == null)
		{
			if (obj.parameters != null && obj.parameters.Length > 0)
			{
				return false;
			}
		}
		else
		{
			if (obj.parameters == null)
			{
				return parameters.Length == 0;
			}
			if (parameters.Length != obj.parameters.Length)
			{
				return false;
			}
			int i = 0;
			for (int num = parameters.Length; i < num; i++)
			{
				if (parameters[i] != obj.parameters[i])
				{
					return false;
				}
			}
		}
		return true;
	}
}
