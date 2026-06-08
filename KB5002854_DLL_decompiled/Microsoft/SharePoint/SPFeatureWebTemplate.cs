using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPFeatureWebTemplate : SPWebTemplate
{
	private const int CompatibilityLevel_NotInitialized = -1;

	private const int CompatibilityLevel_Default = 0;

	private SPWebTemplateElement m_featureWebTemplateElement;

	private string m_webTemplateName;

	private int m_compatibilityLevel = -1;

	public override int CompatibilityLevel
	{
		get
		{
			if (m_compatibilityLevel == -1)
			{
				m_compatibilityLevel = GetCompatibilityLevelFromOnetXml();
			}
			if (m_compatibilityLevel <= 0)
			{
				return base.CompatibilityLevel;
			}
			return m_compatibilityLevel;
		}
	}

	public override bool IsFarmWideTemplate
	{
		get
		{
			if (m_featureWebTemplateElement.FeatureDefinition.Scope == SPFeatureScope.Farm)
			{
				return true;
			}
			return false;
		}
	}

	internal bool IsGeneratedBySaveAsTemplate
	{
		get
		{
			SPWebTemplateElement featureWebTemplateElement = FeatureWebTemplateElement;
			if (featureWebTemplateElement == null || featureWebTemplateElement.FeatureDefinition == null)
			{
				return false;
			}
			return SPSolutionExporter.IsGeneratedBySaveAsTemplate(featureWebTemplateElement.FeatureDefinition.Properties);
		}
	}

	internal string WebTemplateName => m_webTemplateName;

	internal SPWebTemplateElement FeatureWebTemplateElement => m_featureWebTemplateElement;

	internal SPFeatureWebTemplate(SPWebTemplateElement element, int webTemplateId, string webTemplateName, string webTemplateFeatureName, string title, string description, string relativeImageUrl, uint localId, string displayCategory, int productVersion, string featureRelativeSetupPath)
		: base(webTemplateId, webTemplateFeatureName, title, description, relativeImageUrl, productVersion, bUnique: false, bHidden: false, localId, null, null, null, bRootWebOnly: false, bSubWebOnly: false, null, displayCategory, featureRelativeSetupPath, bAllowGlobalFeatureAssociations: false, Guid.Empty, bSupportsMultilingualUI: true, null)
	{
		if (element == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(2446304u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "element", typeof(ArgumentNullException));
		}
		if (null == element.FeatureDefinition)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(2446305u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "element.FeatureDefinition", typeof(ArgumentNullException));
		}
		m_featureWebTemplateElement = element;
		m_webTemplateName = webTemplateName;
	}

	private int GetCompatibilityLevelFromOnetXml()
	{
		string featureRelativeOnetXmlPath;
		XmlElement xmlElement = m_featureWebTemplateElement.LoadOnetXml(out featureRelativeOnetXmlPath);
		XmlAttribute xmlAttribute = xmlElement.Attributes["UIVersion"];
		if (xmlAttribute != null)
		{
			if (int.TryParse(xmlAttribute.Value, out var result))
			{
				return SPUtility.GetNormalizedProductVersion(result);
			}
			ULS.SendTraceTag(2446306u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "UIVersion='{0}' is not a number. Template='{1}'", xmlAttribute.Value, m_webTemplateName);
		}
		else
		{
			ULS.SendTraceTag(2446307u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "The UIVersion attribute is missing. Assuming UIVersion=ProductVersion. Template='{0}'", m_webTemplateName);
		}
		return 0;
	}
}
