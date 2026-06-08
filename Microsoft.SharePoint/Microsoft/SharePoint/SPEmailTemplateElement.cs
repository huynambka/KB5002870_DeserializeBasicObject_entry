using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200135A RID: 4954
	internal class SPEmailTemplateElement : SPElementDefinition
	{
		// Token: 0x17003BBD RID: 15293
		// (get) Token: 0x0600C60B RID: 50699 RVA: 0x004FCCB6 File Offset: 0x004FAEB6
		public static string RootTag
		{
			get
			{
				return "EmailTemplate";
			}
		}

		// Token: 0x17003BBE RID: 15294
		// (get) Token: 0x0600C60C RID: 50700 RVA: 0x004FCCC0 File Offset: 0x004FAEC0
		private string Subject
		{
			get
			{
				string text = SPElementDefinition.WssPrefix + "Subject";
				XmlNode xmlNode = base.XmlDefinition.SelectSingleNode(text, base.NamespaceManager);
				if (xmlNode != null)
				{
					return xmlNode.InnerXml;
				}
				return string.Empty;
			}
		}

		// Token: 0x17003BBF RID: 15295
		// (get) Token: 0x0600C60D RID: 50701 RVA: 0x004FCD00 File Offset: 0x004FAF00
		private string Body
		{
			get
			{
				string text = SPElementDefinition.WssPrefix + "Body";
				XmlNode xmlNode = base.XmlDefinition.SelectSingleNode(text, base.NamespaceManager);
				if (xmlNode != null)
				{
					return xmlNode.InnerXml;
				}
				return string.Empty;
			}
		}

		// Token: 0x17003BC0 RID: 15296
		// (get) Token: 0x0600C60E RID: 50702 RVA: 0x004FCD40 File Offset: 0x004FAF40
		public string TemplateFile
		{
			get
			{
				string rootAttrVal = base.GetRootAttrVal("TemplateFile");
				if (!string.IsNullOrWhiteSpace(rootAttrVal))
				{
					return rootAttrVal;
				}
				return string.Empty;
			}
		}

		// Token: 0x0600C60F RID: 50703 RVA: 0x004FCD68 File Offset: 0x004FAF68
		public XmlDocument GetLocalizedTemplateXml(CultureInfo culture)
		{
			if (string.IsNullOrEmpty(this.TemplateFile))
			{
				return new XmlDocument();
			}
			if (base.FeatureDefinition.SPFeatureDefinitionContext.FileExists(base.FeatureDefinition, this.TemplateFile))
			{
				return base.FeatureDefinition.SPFeatureDefinitionContext.LoadFileAsLocalizedXmlDocument(base.FeatureDefinition, this.TemplateFile, culture);
			}
			SPUtility.ThrowSPExceptionWithTraceTag(1451716U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "CannotFindEmailContentFileException", new object[]
			{
				this.TemplateFile,
				base.FeatureDefinition.Id,
				base.Id
			});
			return null;
		}

		// Token: 0x17003BC1 RID: 15297
		// (get) Token: 0x0600C610 RID: 50704 RVA: 0x004FCE08 File Offset: 0x004FB008
		public string Locale
		{
			get
			{
				string rootAttrVal = base.GetRootAttrVal("Locale");
				if (rootAttrVal != null)
				{
					return rootAttrVal;
				}
				return string.Empty;
			}
		}

		// Token: 0x17003BC2 RID: 15298
		// (get) Token: 0x0600C611 RID: 50705 RVA: 0x004FCE2C File Offset: 0x004FB02C
		public int Sequence
		{
			get
			{
				string rootAttrVal = base.GetRootAttrVal("Sequence");
				if (rootAttrVal == null)
				{
					return int.MaxValue;
				}
				int num;
				if (int.TryParse(rootAttrVal, out num))
				{
					return num;
				}
				return int.MaxValue;
			}
		}

		// Token: 0x0600C612 RID: 50706 RVA: 0x004FCE60 File Offset: 0x004FB060
		private static bool MatchesLocale(string searchLocale, string templatelocale)
		{
			return string.IsNullOrEmpty(templatelocale) || (searchLocale.StartsWith(templatelocale, StringComparison.OrdinalIgnoreCase) && (searchLocale.Length == templatelocale.Length || (searchLocale.Length > templatelocale.Length && searchLocale[templatelocale.Length] == '-')));
		}

		// Token: 0x0600C613 RID: 50707 RVA: 0x004FCEB4 File Offset: 0x004FB0B4
		private static SPEmailTemplateElement BestMatchingTemplate(string locale, SPEmailTemplateElement bestMatchSoFar, SPEmailTemplateElement template)
		{
			if (bestMatchSoFar == null)
			{
				if (SPEmailTemplateElement.MatchesLocale(locale, template.Locale))
				{
					return template;
				}
				return null;
			}
			else
			{
				if (!SPEmailTemplateElement.MatchesLocale(locale, template.Locale))
				{
					return bestMatchSoFar;
				}
				if (bestMatchSoFar.Sequence < template.Sequence)
				{
					return bestMatchSoFar;
				}
				if (bestMatchSoFar.Sequence > template.Sequence)
				{
					return template;
				}
				if (SPEmailTemplateElement.MatchesLocale(bestMatchSoFar.Locale, template.Locale))
				{
					return bestMatchSoFar;
				}
				return template;
			}
		}

		// Token: 0x0600C614 RID: 50708 RVA: 0x004FCF1C File Offset: 0x004FB11C
		internal static SPEmailTemplateElement FindMatchingEmailTemplate(string locale, List<SPEmailTemplateElement> emailtemplates)
		{
			SPEmailTemplateElement spemailTemplateElement = null;
			foreach (SPEmailTemplateElement spemailTemplateElement2 in emailtemplates)
			{
				if (spemailTemplateElement != null && !string.Equals(spemailTemplateElement.Id, spemailTemplateElement2.Id, StringComparison.OrdinalIgnoreCase))
				{
					throw new SPException("Id attributes are different");
				}
				spemailTemplateElement = SPEmailTemplateElement.BestMatchingTemplate(locale, spemailTemplateElement, spemailTemplateElement2);
			}
			return spemailTemplateElement;
		}

		// Token: 0x0400748C RID: 29836
		internal const string c_tagEmailTemplate = "EmailTemplate";
	}
}
