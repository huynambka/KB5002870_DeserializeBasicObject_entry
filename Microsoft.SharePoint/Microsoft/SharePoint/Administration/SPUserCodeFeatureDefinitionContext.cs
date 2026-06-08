using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009E0 RID: 2528
	internal abstract class SPUserCodeFeatureDefinitionContext : SPFeatureDefinitionContext
	{
		// Token: 0x06006967 RID: 26983 RVA: 0x0031F1DC File Offset: 0x0031D3DC
		internal SPUserCodeFeatureDefinitionContext(SPUserSolution userSolution, Guid solutionId, string signature)
		{
			if (solutionId.Equals(Guid.Empty))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(140556U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "solutionId", typeof(ArgumentException));
			}
			if (string.IsNullOrEmpty(signature))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(140557U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "signature", typeof(ArgumentNullException));
			}
			this.m_userSolution = userSolution;
			this.m_solutionId = solutionId;
			this.m_signature = signature;
		}

		// Token: 0x06006968 RID: 26984 RVA: 0x0031F256 File Offset: 0x0031D456
		internal override string GetSetupFullPath(SPFeatureDefinition featdef)
		{
			return string.Empty;
		}

		// Token: 0x06006969 RID: 26985 RVA: 0x0031F25D File Offset: 0x0031D45D
		internal override string GetRootDirectoryFullPath(SPFeatureDefinition featdef)
		{
			return string.Empty;
		}

		// Token: 0x0600696A RID: 26986 RVA: 0x0031F264 File Offset: 0x0031D464
		internal override bool IsPathSubsumed(SPFeatureDefinition featdef, string featureRelativePath)
		{
			return true;
		}

		// Token: 0x0600696B RID: 26987 RVA: 0x0031F268 File Offset: 0x0031D468
		internal override bool FileExists(SPFeatureDefinition featdef, string featureRelativePath)
		{
			string cabRelativePathPathFromFeatureRelativePath = this.GetCabRelativePathPathFromFeatureRelativePath(featdef, featureRelativePath);
			return this.FileExists(cabRelativePathPathFromFeatureRelativePath);
		}

		// Token: 0x0600696C RID: 26988 RVA: 0x0031F288 File Offset: 0x0031D488
		internal override Stream LoadFileAsStream(SPFeatureDefinition featdef, string featureRelativePath)
		{
			return this.Extract(featdef, featureRelativePath);
		}

		// Token: 0x0600696D RID: 26989 RVA: 0x0031F2A0 File Offset: 0x0031D4A0
		internal override XmlTextReader LoadFileAsXmlTextReader(SPFeatureDefinition featdef, string featureRelativePath)
		{
			XmlDocument xmlDocument = null;
			string text = this.BuildKeyForFeatureDefinition(featdef, featureRelativePath, CultureInfo.InvariantCulture);
			if (!SPXmlDocCache.TryGetValue(text, out xmlDocument))
			{
				xmlDocument = new XmlDocument();
				Stream stream = this.Extract(featdef, featureRelativePath);
				XmlReader xmlReader = XmlReader.Create(stream);
				xmlDocument.Load(xmlReader);
				int num = text.Length * 2 + (int)stream.Length;
				SPXmlDocCache.Add(text, xmlDocument, true, true, num);
			}
			return new XmlTextReader(new StringReader(xmlDocument.OuterXml))
			{
				DtdProcessing = DtdProcessing.Prohibit
			};
		}

		// Token: 0x0600696E RID: 26990 RVA: 0x0031F328 File Offset: 0x0031D528
		internal override XmlDocument LoadFileAsXmlDocument(SPFeatureDefinition featdef, string featureRelativePath)
		{
			if (featureRelativePath.Equals("feature.xml", StringComparison.OrdinalIgnoreCase))
			{
				XmlDocument xmlDocument = null;
				string text = this.BuildKeyForFeatureDefinition(featdef, featureRelativePath, CultureInfo.InvariantCulture);
				if (!SPXmlDocCache.TryGetValue(text, out xmlDocument))
				{
					Stream stream = this.Extract(featdef, featureRelativePath);
					xmlDocument = new XmlDocument();
					XmlReader xmlReader = XmlReader.Create(stream);
					xmlDocument.Load(xmlReader);
					int num = text.Length * 2 + (int)stream.Length;
					SPXmlDocCache.Add(text, xmlDocument, true, true, num);
				}
				return xmlDocument;
			}
			return this.LoadFileAsLocalizedXmlDocument(featdef, featureRelativePath, CultureInfo.InvariantCulture);
		}

		// Token: 0x0600696F RID: 26991 RVA: 0x0031F3AC File Offset: 0x0031D5AC
		internal override XmlDocument LoadFileAsLocalizedXmlDocument(SPFeatureDefinition featdef, string featureRelativePath, CultureInfo culture)
		{
			XmlDocument xmlDocument = null;
			if (featdef == null)
			{
				return null;
			}
			string text = this.BuildKeyForFeatureDefinition(featdef, featureRelativePath, culture);
			if (!SPXmlDocCache.TryGetValue(text, out xmlDocument))
			{
				ISPEnableModuleCallback enableModuleCallback = featdef.SPFeatureDefinitionContext.GetEnableModuleCallback(featdef);
				string text2 = "Features" + '\\' + featdef.DirectoryName;
				string text3 = text2 + '\\' + featureRelativePath;
				string solutionSignature = this.SolutionSignature;
				uint num = (uint)((culture == CultureInfo.InvariantCulture) ? 0 : culture.LCID);
				string text4;
				using (SPRequest requestNoAuth = SPFarm.RequestNoAuth)
				{
					text4 = requestNoAuth.LocalizeXml(text3, featdef.Id.ToString(), text2, num, featdef.CompatibilityLevel, featdef.DefaultResourceFile, enableModuleCallback, solutionSignature);
				}
				xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text4)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				int num2 = text4.Length * 2;
				SPXmlDocCache.Add(text, xmlDocument, true, true, num2);
			}
			return xmlDocument;
		}

		// Token: 0x06006970 RID: 26992 RVA: 0x0031F4E0 File Offset: 0x0031D6E0
		internal override bool SupportsLanguage(SPFeatureDefinition featdef, CultureInfo culture)
		{
			string resourceFileFeatureRelativePath = SPFeatureDefinition.GetResourceFileFeatureRelativePath(culture);
			XmlDocument xmlDocument = null;
			bool flag = false;
			string text = this.BuildKeyForFeatureDefinition(featdef, resourceFileFeatureRelativePath + "|ResourceInfoKey", CultureInfo.InvariantCulture);
			if (!SPXmlDocCache.TryGetValue(text, out xmlDocument))
			{
				bool flag2 = this.FileExists(featdef, resourceFileFeatureRelativePath);
				xmlDocument = new XmlDocument();
				string text2 = string.Format(CultureInfo.InvariantCulture, "<Info exists='{0}'></Info>", new object[] { flag2.ToString() });
				xmlDocument.LoadXml(text2);
				int num = text.Length * 2 + text2.Length;
				SPXmlDocCache.Add(text, xmlDocument, true, true, num);
			}
			if (xmlDocument != null)
			{
				flag = SPUtility.XmlIsAttrTrue(xmlDocument.DocumentElement, "exists");
			}
			return flag;
		}

		// Token: 0x06006971 RID: 26993 RVA: 0x0031F58C File Offset: 0x0031D78C
		internal override void Invalidate(SPFeatureDefinition featdef, string featureRelativePath, CultureInfo culture)
		{
			string text = this.BuildKeyForFeatureDefinition(featdef, featureRelativePath, culture);
			SPXmlDocCache.Remove(text);
		}

		// Token: 0x06006972 RID: 26994 RVA: 0x0031F5AC File Offset: 0x0031D7AC
		internal void Invalidate(string featureRelativePath)
		{
			string text = this.BuildKey(featureRelativePath, CultureInfo.InvariantCulture);
			SPXmlDocCache.Remove(text);
		}

		// Token: 0x06006973 RID: 26995 RVA: 0x0031F5CD File Offset: 0x0031D7CD
		internal override ISPEnableModuleCallback GetEnableModuleCallback(SPFeatureDefinition featdef)
		{
			return new SPUserCodeFeatureDefinitionContext.EnableModuleCallback(this, featdef);
		}

		// Token: 0x17001DD5 RID: 7637
		// (get) Token: 0x06006974 RID: 26996 RVA: 0x0031F5D6 File Offset: 0x0031D7D6
		internal override bool ForceUnghost
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17001DD6 RID: 7638
		// (get) Token: 0x06006975 RID: 26997 RVA: 0x0031F5D9 File Offset: 0x0031D7D9
		internal override bool ShouldRegisterSolutionIdWithEvents
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17001DD7 RID: 7639
		// (get) Token: 0x06006976 RID: 26998 RVA: 0x0031F5DC File Offset: 0x0031D7DC
		internal override string SolutionSignature
		{
			get
			{
				return this.m_signature;
			}
		}

		// Token: 0x17001DD8 RID: 7640
		// (get) Token: 0x06006977 RID: 26999 RVA: 0x0031F5E4 File Offset: 0x0031D7E4
		internal Guid SolutionId
		{
			get
			{
				return this.m_solutionId;
			}
		}

		// Token: 0x17001DD9 RID: 7641
		// (get) Token: 0x06006978 RID: 27000 RVA: 0x0031F5EC File Offset: 0x0031D7EC
		internal override Guid? SolutionWebId
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001DDA RID: 7642
		// (get) Token: 0x06006979 RID: 27001 RVA: 0x0031F602 File Offset: 0x0031D802
		internal override SPSolutionLevel SolutionLevel
		{
			get
			{
				return SPSolutionLevel.Active;
			}
		}

		// Token: 0x17001DDB RID: 7643
		// (get) Token: 0x0600697A RID: 27002 RVA: 0x0031F605 File Offset: 0x0031D805
		internal Guid? AppInstanceId
		{
			get
			{
				return this.m_userSolution.AppInstanceId;
			}
		}

		// Token: 0x17001DDC RID: 7644
		// (get) Token: 0x0600697B RID: 27003 RVA: 0x0031F612 File Offset: 0x0031D812
		internal bool CanActivate
		{
			get
			{
				return !this.m_userSolution.HasAssemblies || SPUserCodeService.Local.IsEnabled;
			}
		}

		// Token: 0x0600697C RID: 27004 RVA: 0x0031F630 File Offset: 0x0031D830
		internal List<string> GetFeatures()
		{
			List<string> list = new List<string>();
			XmlDocument manifest = this.GetManifest();
			if (manifest != null)
			{
				XmlNodeList xmlNodeList = manifest.DocumentElement.SelectNodes("sln:FeatureManifests/sln:FeatureManifest", SPSolutionPackage.GetSolutionPackageNamespaceMgr(manifest));
				if (xmlNodeList != null)
				{
					foreach (object obj in xmlNodeList)
					{
						XmlNode xmlNode = (XmlNode)obj;
						string text = SPUtility.XmlGetAttrVal(xmlNode, "Location");
						if (text != null && text.StartsWith("Template\\Features\\", StringComparison.OrdinalIgnoreCase))
						{
							string text2 = text.Substring("Template\\Features\\".Length);
							list.Add(text2);
						}
					}
				}
			}
			return list;
		}

		// Token: 0x0600697D RID: 27005 RVA: 0x0031F6F0 File Offset: 0x0031D8F0
		internal XmlDocument GetManifest()
		{
			XmlDocument xmlDocument = null;
			string text = this.BuildKey("manifest.xml", CultureInfo.InvariantCulture);
			if (!SPXmlDocCache.TryGetValue(text, out xmlDocument))
			{
				Stream stream = this.Extract("manifest.xml");
				if (stream != null)
				{
					xmlDocument = new XmlDocument();
					XmlReader xmlReader = XmlReader.Create(stream);
					xmlDocument.Load(xmlReader);
				}
				int num = text.Length * 2 + (int)stream.Length;
				SPXmlDocCache.Add(text, xmlDocument, true, true, num);
			}
			return xmlDocument;
		}

		// Token: 0x0600697E RID: 27006 RVA: 0x0031F764 File Offset: 0x0031D964
		internal Stream Extract(string cabRelativePath)
		{
			Stream stream = null;
			if (this.m_userSolution != null)
			{
				stream = this.m_userSolution.Extract(cabRelativePath);
			}
			return stream;
		}

		// Token: 0x0600697F RID: 27007 RVA: 0x0031F78C File Offset: 0x0031D98C
		internal bool FileExists(string cabRelativePath)
		{
			bool flag = false;
			if (this.m_userSolution != null)
			{
				flag = this.m_userSolution.FileExists(cabRelativePath);
			}
			return flag;
		}

		// Token: 0x17001DDD RID: 7645
		// (get) Token: 0x06006980 RID: 27008 RVA: 0x0031F7B1 File Offset: 0x0031D9B1
		// (set) Token: 0x06006981 RID: 27009 RVA: 0x0031F7B9 File Offset: 0x0031D9B9
		internal bool AllowRemove
		{
			get
			{
				return this.m_allowRemove;
			}
			set
			{
				this.m_allowRemove = value;
			}
		}

		// Token: 0x06006982 RID: 27010 RVA: 0x0031F7C2 File Offset: 0x0031D9C2
		internal string GetCabRelativePathFromTemplateRelativePath(string templateRelativePath)
		{
			return "Template" + '\\' + templateRelativePath;
		}

		// Token: 0x06006983 RID: 27011 RVA: 0x0031F7D8 File Offset: 0x0031D9D8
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

		// Token: 0x06006984 RID: 27012 RVA: 0x0031F804 File Offset: 0x0031DA04
		private string BuildKeyForFeatureDefinition(SPFeatureDefinition featureDefinition, string pathTemplateRelative, CultureInfo culture)
		{
			if (null == featureDefinition)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(140560U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "featureDefinition", typeof(ArgumentNullException));
			}
			if (!this.m_solutionId.Equals(featureDefinition.SolutionId))
			{
				ULS.SendTraceTag(140561U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Monitorable, "FeatureDefinition's SolutionID doesn't match SPSiteDefinitionContext");
				throw SPUtility.GetStandardArgumentException("featureDefinition");
			}
			return this.BuildKey(this.GetCabRelativePathPathFromFeatureRelativePath(featureDefinition, pathTemplateRelative), culture);
		}

		// Token: 0x06006985 RID: 27013 RVA: 0x0031F880 File Offset: 0x0031DA80
		protected string BuildKey(string pathTemplateRelative, CultureInfo culture)
		{
			if (string.IsNullOrEmpty(pathTemplateRelative))
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(140562U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "pathTemplateRelative", typeof(ArgumentNullException));
			}
			if (culture == null)
			{
				culture = CultureInfo.InvariantCulture;
			}
			return string.Concat(new string[]
			{
				this.m_solutionId.ToString("B"),
				"|",
				this.m_signature,
				"|",
				pathTemplateRelative,
				"|",
				culture.Name
			});
		}

		// Token: 0x06006986 RID: 27014 RVA: 0x0031F910 File Offset: 0x0031DB10
		private string GetCabRelativePathPathFromFeatureRelativePath(SPFeatureDefinition featdef, string featureRelativePath)
		{
			return string.Concat(new object[] { "Template\\Features", '\\', featdef.DirectoryName, '\\', featureRelativePath });
		}

		// Token: 0x06006987 RID: 27015 RVA: 0x0031F958 File Offset: 0x0031DB58
		private Stream Extract(SPFeatureDefinition featdef, string featureRelativePath)
		{
			string cabRelativePathPathFromFeatureRelativePath = this.GetCabRelativePathPathFromFeatureRelativePath(featdef, featureRelativePath);
			return this.Extract(cabRelativePathPathFromFeatureRelativePath);
		}

		// Token: 0x04003E33 RID: 15923
		internal const char DirectorySeparatorChar = '\\';

		// Token: 0x04003E34 RID: 15924
		internal const string TemplateFolderPath = "Template";

		// Token: 0x04003E35 RID: 15925
		internal const string FeaturesFoldersName = "Features";

		// Token: 0x04003E36 RID: 15926
		internal const string FeaturesFolderPath = "Template\\Features";

		// Token: 0x04003E37 RID: 15927
		private const string FeaturesFolderPathWithEndingSeparator = "Template\\Features\\";

		// Token: 0x04003E38 RID: 15928
		private SPUserSolution m_userSolution;

		// Token: 0x04003E39 RID: 15929
		private Guid m_solutionId;

		// Token: 0x04003E3A RID: 15930
		private string m_signature;

		// Token: 0x04003E3B RID: 15931
		private bool m_allowRemove;

		// Token: 0x020009E1 RID: 2529
		internal class EnableModuleCallback : ISPEnableModuleCallback
		{
			// Token: 0x06006988 RID: 27016 RVA: 0x0031F975 File Offset: 0x0031DB75
			internal EnableModuleCallback(SPUserCodeFeatureDefinitionContext featdefContext, SPFeatureDefinition featdef)
			{
				this.m_featdefContext = featdefContext;
				this.m_featdef = featdef;
			}

			// Token: 0x06006989 RID: 27017 RVA: 0x0031F98C File Offset: 0x0031DB8C
			bool ISPEnableModuleCallback.fileExists(string templateRelativePath)
			{
				string cabRelativePathFromTemplateRelativePath = this.m_featdefContext.GetCabRelativePathFromTemplateRelativePath(templateRelativePath);
				return this.m_featdefContext.FileExists(cabRelativePathFromTemplateRelativePath);
			}

			// Token: 0x0600698A RID: 27018 RVA: 0x0031F9B4 File Offset: 0x0031DBB4
			byte[] ISPEnableModuleCallback.GetFileContents(string templateRelativePath)
			{
				string cabRelativePathFromTemplateRelativePath = this.m_featdefContext.GetCabRelativePathFromTemplateRelativePath(templateRelativePath);
				Stream stream = this.m_featdefContext.Extract(cabRelativePathFromTemplateRelativePath);
				byte[] array = new byte[stream.Length];
				stream.Read(array, 0, array.Length);
				return array;
			}

			// Token: 0x0600698B RID: 27019 RVA: 0x0031F9F5 File Offset: 0x0031DBF5
			string ISPEnableModuleCallback.GetTemplatePath()
			{
				return "Template";
			}

			// Token: 0x0600698C RID: 27020 RVA: 0x0031F9FC File Offset: 0x0031DBFC
			string ISPEnableModuleCallback.GetTemplateRelativePathForFeature()
			{
				return "Features" + '\\' + this.m_featdef.DirectoryName;
			}

			// Token: 0x04003E3C RID: 15932
			private SPUserCodeFeatureDefinitionContext m_featdefContext;

			// Token: 0x04003E3D RID: 15933
			private SPFeatureDefinition m_featdef;
		}
	}
}
