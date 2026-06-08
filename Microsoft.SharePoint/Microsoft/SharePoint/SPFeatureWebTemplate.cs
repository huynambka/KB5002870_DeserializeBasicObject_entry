using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020013E4 RID: 5092
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPFeatureWebTemplate : SPWebTemplate
	{
		// Token: 0x0600CB72 RID: 52082 RVA: 0x00517DAC File Offset: 0x00515FAC
		internal SPFeatureWebTemplate(SPWebTemplateElement element, int webTemplateId, string webTemplateName, string webTemplateFeatureName, string title, string description, string relativeImageUrl, uint localId, string displayCategory, int productVersion, string featureRelativeSetupPath)
			: base(webTemplateId, webTemplateFeatureName, title, description, relativeImageUrl, productVersion, false, false, localId, null, null, null, false, false, null, displayCategory, featureRelativeSetupPath, false, Guid.Empty, true, null)
		{
			if (element == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(2446304U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "element", typeof(ArgumentNullException));
			}
			if (null == element.FeatureDefinition)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(2446305U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "element.FeatureDefinition", typeof(ArgumentNullException));
			}
			this.m_featureWebTemplateElement = element;
			this.m_webTemplateName = webTemplateName;
		}

		// Token: 0x0600CB73 RID: 52083 RVA: 0x00517E44 File Offset: 0x00516044
		private int GetCompatibilityLevelFromOnetXml()
		{
			string text;
			XmlElement xmlElement = this.m_featureWebTemplateElement.LoadOnetXml(out text);
			XmlAttribute xmlAttribute = xmlElement.Attributes["UIVersion"];
			if (xmlAttribute != null)
			{
				int num;
				if (int.TryParse(xmlAttribute.Value, out num))
				{
					return SPUtility.GetNormalizedProductVersion(num);
				}
				ULS.SendTraceTag(2446306U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "UIVersion='{0}' is not a number. Template='{1}'", new object[] { xmlAttribute.Value, this.m_webTemplateName });
			}
			else
			{
				ULS.SendTraceTag(2446307U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "The UIVersion attribute is missing. Assuming UIVersion=ProductVersion. Template='{0}'", new object[] { this.m_webTemplateName });
			}
			return 0;
		}

		// Token: 0x17003D6D RID: 15725
		// (get) Token: 0x0600CB74 RID: 52084 RVA: 0x00517EEA File Offset: 0x005160EA
		public override int CompatibilityLevel
		{
			get
			{
				if (this.m_compatibilityLevel == -1)
				{
					this.m_compatibilityLevel = this.GetCompatibilityLevelFromOnetXml();
				}
				if (this.m_compatibilityLevel <= 0)
				{
					return base.CompatibilityLevel;
				}
				return this.m_compatibilityLevel;
			}
		}

		// Token: 0x17003D6E RID: 15726
		// (get) Token: 0x0600CB75 RID: 52085 RVA: 0x00517F17 File Offset: 0x00516117
		public override bool IsFarmWideTemplate
		{
			get
			{
				return this.m_featureWebTemplateElement.FeatureDefinition.Scope == SPFeatureScope.Farm;
			}
		}

		// Token: 0x17003D6F RID: 15727
		// (get) Token: 0x0600CB76 RID: 52086 RVA: 0x00517F30 File Offset: 0x00516130
		internal bool IsGeneratedBySaveAsTemplate
		{
			get
			{
				SPWebTemplateElement featureWebTemplateElement = this.FeatureWebTemplateElement;
				return featureWebTemplateElement != null && !(featureWebTemplateElement.FeatureDefinition == null) && SPSolutionExporter.IsGeneratedBySaveAsTemplate(featureWebTemplateElement.FeatureDefinition.Properties);
			}
		}

		// Token: 0x17003D70 RID: 15728
		// (get) Token: 0x0600CB77 RID: 52087 RVA: 0x00517F67 File Offset: 0x00516167
		internal string WebTemplateName
		{
			get
			{
				return this.m_webTemplateName;
			}
		}

		// Token: 0x17003D71 RID: 15729
		// (get) Token: 0x0600CB78 RID: 52088 RVA: 0x00517F6F File Offset: 0x0051616F
		internal SPWebTemplateElement FeatureWebTemplateElement
		{
			get
			{
				return this.m_featureWebTemplateElement;
			}
		}

		// Token: 0x040082FD RID: 33533
		private const int CompatibilityLevel_NotInitialized = -1;

		// Token: 0x040082FE RID: 33534
		private const int CompatibilityLevel_Default = 0;

		// Token: 0x040082FF RID: 33535
		private SPWebTemplateElement m_featureWebTemplateElement;

		// Token: 0x04008300 RID: 33536
		private string m_webTemplateName;

		// Token: 0x04008301 RID: 33537
		private int m_compatibilityLevel = -1;
	}
}
