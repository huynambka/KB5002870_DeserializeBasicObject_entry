using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal abstract class SPUserCodeFeatureDefinitionContext : SPFeatureDefinitionContext
{
	internal class EnableModuleCallback : ISPEnableModuleCallback
	{
		private SPUserCodeFeatureDefinitionContext m_featdefContext;

		private SPFeatureDefinition m_featdef;

		internal EnableModuleCallback(SPUserCodeFeatureDefinitionContext featdefContext, SPFeatureDefinition featdef)
		{
			m_featdefContext = featdefContext;
			m_featdef = featdef;
		}

		bool ISPEnableModuleCallback.fileExists(string templateRelativePath)
		{
			string cabRelativePathFromTemplateRelativePath = m_featdefContext.GetCabRelativePathFromTemplateRelativePath(templateRelativePath);
			return m_featdefContext.FileExists(cabRelativePathFromTemplateRelativePath);
		}

		byte[] ISPEnableModuleCallback.GetFileContents(string templateRelativePath)
		{
			string cabRelativePathFromTemplateRelativePath = m_featdefContext.GetCabRelativePathFromTemplateRelativePath(templateRelativePath);
			Stream stream = m_featdefContext.Extract(cabRelativePathFromTemplateRelativePath);
			byte[] array = new byte[stream.Length];
			stream.Read(array, 0, array.Length);
			return array;
		}

		string ISPEnableModuleCallback.GetTemplatePath()
		{
			return "Template";
		}

		string ISPEnableModuleCallback.GetTemplateRelativePathForFeature()
		{
			return "Features" + '\\' + m_featdef.DirectoryName;
		}
	}

	internal const char DirectorySeparatorChar = '\\';

	internal const string TemplateFolderPath = "Template";

	internal const string FeaturesFoldersName = "Features";

	internal const string FeaturesFolderPath = "Template\\Features";

	private const string FeaturesFolderPathWithEndingSeparator = "Template\\Features\\";

	private SPUserSolution m_userSolution;

	private Guid m_solutionId;

	private string m_signature;

	private bool m_allowRemove;

	internal override bool ForceUnghost => true;

	internal override bool ShouldRegisterSolutionIdWithEvents => true;

	internal override string SolutionSignature => m_signature;

	internal Guid SolutionId => m_solutionId;

	internal override Guid? SolutionWebId => null;

	internal override SPSolutionLevel SolutionLevel => SPSolutionLevel.Active;

	internal Guid? AppInstanceId => m_userSolution.AppInstanceId;

	internal bool CanActivate
	{
		get
		{
			if (m_userSolution.HasAssemblies)
			{
				return SPUserCodeService.Local.IsEnabled;
			}
			return true;
		}
	}

	internal bool AllowRemove
	{
		get
		{
			return m_allowRemove;
		}
		set
		{
			m_allowRemove = value;
		}
	}

	internal SPUserCodeFeatureDefinitionContext(SPUserSolution userSolution, Guid solutionId, string signature)
	{
		if (solutionId.Equals(Guid.Empty))
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(140556u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "solutionId", typeof(ArgumentException));
		}
		if (string.IsNullOrEmpty(signature))
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(140557u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "signature", typeof(ArgumentNullException));
		}
		m_userSolution = userSolution;
		m_solutionId = solutionId;
		m_signature = signature;
	}

	internal override string GetSetupFullPath(SPFeatureDefinition featdef)
	{
		return string.Empty;
	}

	internal override string GetRootDirectoryFullPath(SPFeatureDefinition featdef)
	{
		return string.Empty;
	}

	internal override bool IsPathSubsumed(SPFeatureDefinition featdef, string featureRelativePath)
	{
		return true;
	}

	internal override bool FileExists(SPFeatureDefinition featdef, string featureRelativePath)
	{
		string cabRelativePathPathFromFeatureRelativePath = GetCabRelativePathPathFromFeatureRelativePath(featdef, featureRelativePath);
		return FileExists(cabRelativePathPathFromFeatureRelativePath);
	}

	internal override Stream LoadFileAsStream(SPFeatureDefinition featdef, string featureRelativePath)
	{
		return Extract(featdef, featureRelativePath);
	}

	internal override XmlTextReader LoadFileAsXmlTextReader(SPFeatureDefinition featdef, string featureRelativePath)
	{
		XmlTextReader xmlTextReader = null;
		XmlDocument xmlDocumentRetrieved = null;
		bool flag = false;
		string text = BuildKeyForFeatureDefinition(featdef, featureRelativePath, CultureInfo.InvariantCulture);
		if (!SPXmlDocCache.TryGetValue(text, out xmlDocumentRetrieved))
		{
			xmlDocumentRetrieved = new XmlDocument();
			Stream stream = Extract(featdef, featureRelativePath);
			XmlReader reader = XmlReader.Create(stream);
			xmlDocumentRetrieved.Load(reader);
			int sizeInBytes = text.Length * 2 + (int)stream.Length;
			SPXmlDocCache.Add(text, xmlDocumentRetrieved, overwriteIfExists: true, doesExpire: true, sizeInBytes);
		}
		xmlTextReader = new XmlTextReader(new StringReader(xmlDocumentRetrieved.OuterXml));
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		return xmlTextReader;
	}

	internal override XmlDocument LoadFileAsXmlDocument(SPFeatureDefinition featdef, string featureRelativePath)
	{
		if (featureRelativePath.Equals("feature.xml", StringComparison.OrdinalIgnoreCase))
		{
			XmlDocument xmlDocumentRetrieved = null;
			bool flag = false;
			string text = BuildKeyForFeatureDefinition(featdef, featureRelativePath, CultureInfo.InvariantCulture);
			if (!SPXmlDocCache.TryGetValue(text, out xmlDocumentRetrieved))
			{
				Stream stream = Extract(featdef, featureRelativePath);
				xmlDocumentRetrieved = new XmlDocument();
				XmlReader reader = XmlReader.Create(stream);
				xmlDocumentRetrieved.Load(reader);
				int sizeInBytes = text.Length * 2 + (int)stream.Length;
				SPXmlDocCache.Add(text, xmlDocumentRetrieved, overwriteIfExists: true, doesExpire: true, sizeInBytes);
			}
			return xmlDocumentRetrieved;
		}
		return LoadFileAsLocalizedXmlDocument(featdef, featureRelativePath, CultureInfo.InvariantCulture);
	}

	internal override XmlDocument LoadFileAsLocalizedXmlDocument(SPFeatureDefinition featdef, string featureRelativePath, CultureInfo culture)
	{
		XmlDocument xmlDocumentRetrieved = null;
		if (featdef == null)
		{
			return null;
		}
		bool flag = false;
		string key = BuildKeyForFeatureDefinition(featdef, featureRelativePath, culture);
		if (!SPXmlDocCache.TryGetValue(key, out xmlDocumentRetrieved))
		{
			ISPEnableModuleCallback enableModuleCallback = featdef.SPFeatureDefinitionContext.GetEnableModuleCallback(featdef);
			string text = "Features" + '\\' + featdef.DirectoryName;
			string bstrXmlPath = text + '\\' + featureRelativePath;
			string solutionSignature = SolutionSignature;
			uint lcid = ((culture != CultureInfo.InvariantCulture) ? ((uint)culture.LCID) : 0u);
			string text2;
			using (SPRequest sPRequest = SPFarm.RequestNoAuth)
			{
				text2 = sPRequest.LocalizeXml(bstrXmlPath, featdef.Id.ToString(), text, lcid, featdef.CompatibilityLevel, featdef.DefaultResourceFile, enableModuleCallback, solutionSignature);
			}
			xmlDocumentRetrieved = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text2)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocumentRetrieved.Load(xmlTextReader);
			}
			int sizeInBytes = text2.Length * 2;
			SPXmlDocCache.Add(key, xmlDocumentRetrieved, overwriteIfExists: true, doesExpire: true, sizeInBytes);
		}
		return xmlDocumentRetrieved;
	}

	internal override bool SupportsLanguage(SPFeatureDefinition featdef, CultureInfo culture)
	{
		string resourceFileFeatureRelativePath = SPFeatureDefinition.GetResourceFileFeatureRelativePath(culture);
		XmlDocument xmlDocumentRetrieved = null;
		bool result = false;
		string text = BuildKeyForFeatureDefinition(featdef, resourceFileFeatureRelativePath + "|ResourceInfoKey", CultureInfo.InvariantCulture);
		if (!SPXmlDocCache.TryGetValue(text, out xmlDocumentRetrieved))
		{
			bool flag = FileExists(featdef, resourceFileFeatureRelativePath);
			xmlDocumentRetrieved = new XmlDocument();
			string text2 = string.Format(CultureInfo.InvariantCulture, "<Info exists='{0}'></Info>", new object[1] { flag.ToString() });
			xmlDocumentRetrieved.LoadXml(text2);
			int sizeInBytes = text.Length * 2 + text2.Length;
			SPXmlDocCache.Add(text, xmlDocumentRetrieved, overwriteIfExists: true, doesExpire: true, sizeInBytes);
		}
		if (xmlDocumentRetrieved != null)
		{
			result = SPUtility.XmlIsAttrTrue(xmlDocumentRetrieved.DocumentElement, "exists");
		}
		return result;
	}

	internal override void Invalidate(SPFeatureDefinition featdef, string featureRelativePath, CultureInfo culture)
	{
		string key = BuildKeyForFeatureDefinition(featdef, featureRelativePath, culture);
		SPXmlDocCache.Remove(key);
	}

	internal void Invalidate(string featureRelativePath)
	{
		string key = BuildKey(featureRelativePath, CultureInfo.InvariantCulture);
		SPXmlDocCache.Remove(key);
	}

	internal override ISPEnableModuleCallback GetEnableModuleCallback(SPFeatureDefinition featdef)
	{
		return (ISPEnableModuleCallback)(object)new EnableModuleCallback(this, featdef);
	}

	internal List<string> GetFeatures()
	{
		List<string> list = new List<string>();
		XmlDocument manifest = GetManifest();
		if (manifest != null)
		{
			XmlNodeList xmlNodeList = manifest.DocumentElement.SelectNodes("sln:FeatureManifests/sln:FeatureManifest", SPSolutionPackage.GetSolutionPackageNamespaceMgr(manifest));
			if (xmlNodeList != null)
			{
				foreach (XmlNode item2 in xmlNodeList)
				{
					string text = SPUtility.XmlGetAttrVal(item2, "Location");
					if (text != null && text.StartsWith("Template\\Features\\", StringComparison.OrdinalIgnoreCase))
					{
						string item = text.Substring("Template\\Features\\".Length);
						list.Add(item);
					}
				}
			}
		}
		return list;
	}

	internal XmlDocument GetManifest()
	{
		XmlDocument xmlDocumentRetrieved = null;
		bool flag = false;
		string text = BuildKey("manifest.xml", CultureInfo.InvariantCulture);
		if (!SPXmlDocCache.TryGetValue(text, out xmlDocumentRetrieved))
		{
			Stream stream = Extract("manifest.xml");
			if (stream != null)
			{
				xmlDocumentRetrieved = new XmlDocument();
				XmlReader reader = XmlReader.Create(stream);
				xmlDocumentRetrieved.Load(reader);
			}
			int sizeInBytes = text.Length * 2 + (int)stream.Length;
			SPXmlDocCache.Add(text, xmlDocumentRetrieved, overwriteIfExists: true, doesExpire: true, sizeInBytes);
		}
		return xmlDocumentRetrieved;
	}

	internal Stream Extract(string cabRelativePath)
	{
		Stream result = null;
		if (m_userSolution != null)
		{
			result = m_userSolution.Extract(cabRelativePath);
		}
		return result;
	}

	internal bool FileExists(string cabRelativePath)
	{
		bool result = false;
		if (m_userSolution != null)
		{
			result = m_userSolution.FileExists(cabRelativePath);
		}
		return result;
	}

	internal string GetCabRelativePathFromTemplateRelativePath(string templateRelativePath)
	{
		return "Template" + '\\' + templateRelativePath;
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	private string BuildKeyForFeatureDefinition(SPFeatureDefinition featureDefinition, string pathTemplateRelative, CultureInfo culture)
	{
		if (null == featureDefinition)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(140560u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "featureDefinition", typeof(ArgumentNullException));
		}
		if (!m_solutionId.Equals(featureDefinition.SolutionId))
		{
			ULS.SendTraceTag(140561u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Monitorable, "FeatureDefinition's SolutionID doesn't match SPSiteDefinitionContext");
			throw SPUtility.GetStandardArgumentException("featureDefinition");
		}
		return BuildKey(GetCabRelativePathPathFromFeatureRelativePath(featureDefinition, pathTemplateRelative), culture);
	}

	protected string BuildKey(string pathTemplateRelative, CultureInfo culture)
	{
		if (string.IsNullOrEmpty(pathTemplateRelative))
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(140562u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "pathTemplateRelative", typeof(ArgumentNullException));
		}
		if (culture == null)
		{
			culture = CultureInfo.InvariantCulture;
		}
		return m_solutionId.ToString("B") + "|" + m_signature + "|" + pathTemplateRelative + "|" + culture.Name;
	}

	private string GetCabRelativePathPathFromFeatureRelativePath(SPFeatureDefinition featdef, string featureRelativePath)
	{
		return "Template\\Features" + '\\' + featdef.DirectoryName + '\\' + featureRelativePath;
	}

	private Stream Extract(SPFeatureDefinition featdef, string featureRelativePath)
	{
		string cabRelativePathPathFromFeatureRelativePath = GetCabRelativePathPathFromFeatureRelativePath(featdef, featureRelativePath);
		return Extract(cabRelativePathPathFromFeatureRelativePath);
	}
}
