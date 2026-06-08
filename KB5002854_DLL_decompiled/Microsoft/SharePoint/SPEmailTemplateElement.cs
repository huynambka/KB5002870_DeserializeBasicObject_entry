using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPEmailTemplateElement : SPElementDefinition
{
	internal const string c_tagEmailTemplate = "EmailTemplate";

	public static string RootTag => "EmailTemplate";

	private string Subject
	{
		get
		{
			string xpath = SPElementDefinition.WssPrefix + "Subject";
			XmlNode xmlNode = base.XmlDefinition.SelectSingleNode(xpath, base.NamespaceManager);
			if (xmlNode != null)
			{
				return xmlNode.InnerXml;
			}
			return string.Empty;
		}
	}

	private string Body
	{
		get
		{
			string xpath = SPElementDefinition.WssPrefix + "Body";
			XmlNode xmlNode = base.XmlDefinition.SelectSingleNode(xpath, base.NamespaceManager);
			if (xmlNode != null)
			{
				return xmlNode.InnerXml;
			}
			return string.Empty;
		}
	}

	public string TemplateFile
	{
		get
		{
			string rootAttrVal = GetRootAttrVal("TemplateFile");
			if (!string.IsNullOrWhiteSpace(rootAttrVal))
			{
				return rootAttrVal;
			}
			return string.Empty;
		}
	}

	public string Locale
	{
		get
		{
			string rootAttrVal = GetRootAttrVal("Locale");
			if (rootAttrVal != null)
			{
				return rootAttrVal;
			}
			return string.Empty;
		}
	}

	public int Sequence
	{
		get
		{
			string rootAttrVal = GetRootAttrVal("Sequence");
			if (rootAttrVal != null)
			{
				if (int.TryParse(rootAttrVal, out var result))
				{
					return result;
				}
				return int.MaxValue;
			}
			return int.MaxValue;
		}
	}

	public XmlDocument GetLocalizedTemplateXml(CultureInfo culture)
	{
		if (!string.IsNullOrEmpty(TemplateFile))
		{
			if (base.FeatureDefinition.SPFeatureDefinitionContext.FileExists(base.FeatureDefinition, TemplateFile))
			{
				return base.FeatureDefinition.SPFeatureDefinitionContext.LoadFileAsLocalizedXmlDocument(base.FeatureDefinition, TemplateFile, culture);
			}
			SPUtility.ThrowSPExceptionWithTraceTag(1451716u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "CannotFindEmailContentFileException", TemplateFile, base.FeatureDefinition.Id, base.Id);
			return null;
		}
		return new XmlDocument();
	}

	private static bool MatchesLocale(string searchLocale, string templatelocale)
	{
		if (string.IsNullOrEmpty(templatelocale))
		{
			return true;
		}
		if (searchLocale.StartsWith(templatelocale, StringComparison.OrdinalIgnoreCase))
		{
			if (searchLocale.Length == templatelocale.Length)
			{
				return true;
			}
			if (searchLocale.Length > templatelocale.Length && searchLocale[templatelocale.Length] == '-')
			{
				return true;
			}
			return false;
		}
		return false;
	}

	private static SPEmailTemplateElement BestMatchingTemplate(string locale, SPEmailTemplateElement bestMatchSoFar, SPEmailTemplateElement template)
	{
		if (bestMatchSoFar == null)
		{
			if (MatchesLocale(locale, template.Locale))
			{
				return template;
			}
			return null;
		}
		if (MatchesLocale(locale, template.Locale))
		{
			if (bestMatchSoFar.Sequence < template.Sequence)
			{
				return bestMatchSoFar;
			}
			if (bestMatchSoFar.Sequence > template.Sequence)
			{
				return template;
			}
			if (MatchesLocale(bestMatchSoFar.Locale, template.Locale))
			{
				return bestMatchSoFar;
			}
			return template;
		}
		return bestMatchSoFar;
	}

	internal static SPEmailTemplateElement FindMatchingEmailTemplate(string locale, List<SPEmailTemplateElement> emailtemplates)
	{
		SPEmailTemplateElement sPEmailTemplateElement = null;
		foreach (SPEmailTemplateElement emailtemplate in emailtemplates)
		{
			if (sPEmailTemplateElement != null && !string.Equals(sPEmailTemplateElement.Id, emailtemplate.Id, StringComparison.OrdinalIgnoreCase))
			{
				throw new SPException("Id attributes are different");
			}
			sPEmailTemplateElement = BestMatchingTemplate(locale, sPEmailTemplateElement, emailtemplate);
		}
		return sPEmailTemplateElement;
	}
}
