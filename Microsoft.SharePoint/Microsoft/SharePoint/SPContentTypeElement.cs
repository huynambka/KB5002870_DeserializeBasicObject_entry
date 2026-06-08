using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001315 RID: 4885
	internal class SPContentTypeElement : SPElementDefinition, IComparable<SPContentTypeElement>
	{
		// Token: 0x17003A40 RID: 14912
		// (get) Token: 0x0600C2A7 RID: 49831 RVA: 0x004EBE50 File Offset: 0x004EA050
		public static string RootTag
		{
			get
			{
				return "ContentType";
			}
		}

		// Token: 0x17003A41 RID: 14913
		// (get) Token: 0x0600C2A8 RID: 49832 RVA: 0x004EBE57 File Offset: 0x004EA057
		public string ID
		{
			get
			{
				return base.GetRootAttrVal("ID");
			}
		}

		// Token: 0x17003A42 RID: 14914
		// (get) Token: 0x0600C2A9 RID: 49833 RVA: 0x004EBE64 File Offset: 0x004EA064
		public bool IsOverwriteFlagSet
		{
			get
			{
				return SPUtility.XmlAttrAsBool(base.XmlDefinition, "Overwrite");
			}
		}

		// Token: 0x17003A43 RID: 14915
		// (get) Token: 0x0600C2AA RID: 49834 RVA: 0x004EBE76 File Offset: 0x004EA076
		internal bool IsInheritsFlagSet
		{
			get
			{
				return SPUtility.XmlAttrAsBool(base.XmlDefinition, "Inherits");
			}
		}

		// Token: 0x17003A44 RID: 14916
		// (get) Token: 0x0600C2AB RID: 49835 RVA: 0x004EBE88 File Offset: 0x004EA088
		internal string Name
		{
			get
			{
				return base.GetRootAttrVal("Name");
			}
		}

		// Token: 0x17003A45 RID: 14917
		// (get) Token: 0x0600C2AC RID: 49836 RVA: 0x004EBE98 File Offset: 0x004EA098
		internal List<string> DelayActivateTemplateBinding
		{
			get
			{
				List<string> list = new List<string>();
				string rootAttrVal = base.GetRootAttrVal("DelayActivateTemplateBinding");
				char[] array = new char[] { ',' };
				if (!string.IsNullOrEmpty(rootAttrVal))
				{
					list.AddRange(rootAttrVal.Split(array, StringSplitOptions.RemoveEmptyEntries));
				}
				return list;
			}
		}

		// Token: 0x17003A46 RID: 14918
		// (get) Token: 0x0600C2AD RID: 49837 RVA: 0x004EBEDC File Offset: 0x004EA0DC
		// (set) Token: 0x0600C2AE RID: 49838 RVA: 0x004EBEE4 File Offset: 0x004EA0E4
		internal List<SPContentTypeId> BatchedContentTypes { get; set; }

		// Token: 0x0600C2AF RID: 49839 RVA: 0x004EBEF0 File Offset: 0x004EA0F0
		int IComparable<SPContentTypeElement>.CompareTo(SPContentTypeElement caOtherElement)
		{
			string text = this.ID;
			if (text.StartsWith("$Resources", StringComparison.Ordinal))
			{
				text = SPUtility.GetLocalizedString(text, "core", (uint)CultureInfo.CurrentUICulture.LCID);
			}
			text = text.ToLower(CultureInfo.InvariantCulture);
			string text2 = caOtherElement.ID;
			if (text2.StartsWith("$Resources", StringComparison.Ordinal))
			{
				text2 = SPUtility.GetLocalizedString(text2, "core", (uint)CultureInfo.CurrentUICulture.LCID);
			}
			text2 = text2.ToLower(CultureInfo.InvariantCulture);
			return text.CompareTo(text2);
		}

		// Token: 0x0600C2B0 RID: 49840 RVA: 0x004EBF74 File Offset: 0x004EA174
		internal override void ElementActivated(SPFeaturePropertyCollection props, SPSqlCommand sqlcmdAppendOnly, SPWebApplication webApp, SPSite site, SPWeb webNull, bool fForce)
		{
			SPWeb webBasedOnScope = this.GetWebBasedOnScope(site, webNull);
			bool flag = base.FeatureDefinition.FeatureDefinitionScope == SPFeatureDefinitionScope.Farm;
			string rootAttrVal = base.GetRootAttrVal("ID");
			SPContentTypeId spcontentTypeId = new SPContentTypeId(rootAttrVal);
			string rootAttrVal2 = base.GetRootAttrVal("Name");
			SPContentType spcontentType = null;
			SPContentType spcontentType2 = null;
			bool isOverwriteFlagSet = this.IsOverwriteFlagSet;
			bool isInheritsFlagSet = this.IsInheritsFlagSet;
			XmlNode xmlNode;
			if (isInheritsFlagSet)
			{
				xmlNode = SPContentTypeElement.GetTrimmedContentTypeOrFieldElementXmlDefinition(base.XmlDefinitionWithResourceTokens, true);
			}
			else
			{
				xmlNode = SPContentTypeElement.GetTrimmedContentTypeOrFieldElementXmlDefinition(base.XmlDefinition, true);
			}
			if (isOverwriteFlagSet || !flag || isInheritsFlagSet)
			{
				this.PerformTargetPathFixUp(xmlNode, webBasedOnScope);
			}
			string outerXml = xmlNode.OuterXml;
			try
			{
				SPContentType.ValidateName(rootAttrVal2);
			}
			catch (SPException)
			{
				ULS.SendTraceTag(913585251U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPContentTypeElement.ElementActivated(). Skipped activation because of InvalidName: '{0}'", new object[] { rootAttrVal2 });
				if (!flag)
				{
					throw;
				}
				goto IL_055D;
			}
			if (isInheritsFlagSet)
			{
				spcontentType = new SPContentType(spcontentTypeId, webBasedOnScope.ContentTypes, SPUtility.XmlGetAttrVal(base.XmlDefinitionWithResourceTokens, "Name"));
			}
			else
			{
				spcontentType = new SPContentType();
				spcontentType.Web = webBasedOnScope;
			}
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(outerXml)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlTextReader.MoveToContent();
				spcontentType.Load(xmlTextReader, isInheritsFlagSet);
			}
			spcontentType2 = spcontentType.Web.AvailableContentTypes[spcontentType.Id];
			if (spcontentType2 != null)
			{
				if (!webBasedOnScope.ID.Equals(spcontentType2.ParentWeb.ID) || !isOverwriteFlagSet)
				{
					ULS.SendTraceTag(913585252U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Content type {0} in Feature '{1}' in the current web {2} was not updated because the OverWrite attribute is FALSE or the content type does not exist in the current scope. Content type scope is {3}, current web scope is {4}.", new object[]
					{
						spcontentType2.Id.ToString(),
						base.FeatureDefinition.Id.ToString("B"),
						spcontentType2.ParentWeb.ID.ToString("B"),
						spcontentType2.Scope,
						webBasedOnScope.ServerRelativeUrl
					});
				}
				else
				{
					bool flag2 = false;
					if (spcontentType2.ReadOnly)
					{
						ULS.SendTraceTag(1714971252U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Content type {0} in Feature '{1}' in the current web {2} was not updated because it is ReadOnly.", new object[]
						{
							spcontentType2.Id.ToString(),
							base.FeatureDefinition.Id.ToString("B"),
							spcontentType2.ParentWeb.ID.ToString("B")
						});
					}
					else if (spcontentType2.Sealed)
					{
						ULS.SendTraceTag(1714971253U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Content type {0} in Feature '{1}' in the current web {2} was not updated because it is Sealed.", new object[]
						{
							spcontentType2.Id.ToString(),
							base.FeatureDefinition.Id.ToString("B"),
							spcontentType2.ParentWeb.ID.ToString("B")
						});
					}
					else if (SPBuiltInContentTypeId.Contains(spcontentType2.Id))
					{
						Dictionary<string, object> dictionary = new Dictionary<string, object>();
						Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
						dictionary2.Add("Version", 0);
						dictionary.Add(SPContentTypeElement.RootTag, dictionary2);
						string text = null;
						if (!XmlComparer.CompareElements(xmlNode, spcontentType2.NodeLocalized, StringComparison.Ordinal, dictionary, ref text))
						{
							flag2 = true;
						}
						else
						{
							ULS.SendTraceTag(1714971254U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Content type {0} in Feature '{1}' in the current web {2} was not updated because it has not changed from its built in version.", new object[]
							{
								spcontentType2.Id.ToString(),
								base.FeatureDefinition.Id.ToString("B"),
								spcontentType2.ParentWeb.ID.ToString("B")
							});
						}
					}
					else
					{
						flag2 = true;
					}
					if (flag2)
					{
						this.UpdateContentType(spcontentType, spcontentType2, outerXml, flag, isInheritsFlagSet);
						ULS.SendTraceTag(1714971255U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Content type {0} in Feature '{1}' in the current web {2} was updated.", new object[]
						{
							spcontentType2.Id.ToString(),
							base.FeatureDefinition.Id.ToString("B"),
							spcontentType2.ParentWeb.ID.ToString("B")
						});
					}
				}
			}
			else
			{
				if (SPContentTypeManager.ContentTypesAndFieldActivationPending(site))
				{
					SPContentTypeManager.TestParentContentTypeDeployment(spcontentType.Id, site, this.BatchedContentTypes);
					SPContentTypeManager.TestFieldsDeployment(this.GetFields(), site);
				}
				if (!flag || isOverwriteFlagSet || isInheritsFlagSet)
				{
					spcontentType.NextChildByte = 0;
					spcontentType2 = spcontentType.Web.ContentTypes.AddContentType(spcontentType, false, false, true);
					if (!isInheritsFlagSet)
					{
						using (XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(outerXml)))
						{
							xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
							if (xmlTextReader2.ReadToDescendant("FieldRefs"))
							{
								xmlTextReader2.MoveToContent();
								spcontentType2.FieldLinks.Load(xmlTextReader2);
							}
						}
					}
					if (!flag)
					{
						spcontentType2.SolutionId = base.FeatureDefinition.SolutionId;
					}
					spcontentType2.FeatureId = base.FeatureDefinition.Id;
					spcontentType2.Update(false, true, false);
				}
				else
				{
					this.ElementActivatedForFullTrustContentType(site, webBasedOnScope, rootAttrVal, rootAttrVal2, sqlcmdAppendOnly);
				}
			}
			IL_055D:
			if (spcontentType != null)
			{
				spcontentType.CloseWebAsNecessary();
			}
		}

		// Token: 0x0600C2B1 RID: 49841 RVA: 0x004EC514 File Offset: 0x004EA714
		internal override void ElementDeactivating(SPSqlCommand sqlcmdAppendOnly, SPWebApplication webapp, SPSite site, SPWeb web, bool fForce)
		{
			this.ElementDeactivatingCore(sqlcmdAppendOnly, site, web, fForce);
		}

		// Token: 0x0600C2B2 RID: 49842 RVA: 0x004EC524 File Offset: 0x004EA724
		private void ElementDeactivatingCore(SPSqlCommand sqlcmdAppendOnly, SPSite site, SPWeb webNull, bool bForce)
		{
			string rootAttrVal = base.GetRootAttrVal("ID");
			SPContentTypeId spcontentTypeId = new SPContentTypeId(rootAttrVal);
			SPWeb webBasedOnScope = this.GetWebBasedOnScope(site, webNull);
			if (webBasedOnScope.ContentTypes[spcontentTypeId] == null)
			{
				return;
			}
			if (SPContentTypeManager.ContentTypesAndFieldActivationPending(site) && SPContentTypeManager.IsOutOfBoxContentType(spcontentTypeId, webBasedOnScope))
			{
				SPFeatureActivationManager.ProvisionFieldsAndContentTypes(site);
			}
			sqlcmdAppendOnly.AppendQuery("EXEC proc_DeactivateContentTypeInScope ");
			sqlcmdAppendOnly.AppendGuid(site.ID, true);
			sqlcmdAppendOnly.AppendGuid(webBasedOnScope.ID, true);
			sqlcmdAppendOnly.AppendInt(webBasedOnScope.CurrentUser.ID, true);
			sqlcmdAppendOnly.AppendInt(webBasedOnScope.CurrentSiteAppPrincipalId, true);
			sqlcmdAppendOnly.AppendInt(1, true);
			sqlcmdAppendOnly.AppendLiteral(webBasedOnScope.StoreRelativeUrl, true);
			sqlcmdAppendOnly.AppendQuery(rootAttrVal);
			if (bForce)
			{
				sqlcmdAppendOnly.AppendQuery(", 2");
			}
			else
			{
				sqlcmdAppendOnly.AppendQuery(", 1");
			}
			sqlcmdAppendOnly.AppendQuery("\n");
		}

		// Token: 0x0600C2B3 RID: 49843 RVA: 0x004EC5FC File Offset: 0x004EA7FC
		private SPWeb GetWebBasedOnScope(SPSite site, SPWeb web)
		{
			if (site == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(947351407U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "site", typeof(ArgumentNullException));
			}
			if (SPFeatureScope.Site == base.FeatureDefinition.Scope)
			{
				return site.RootWeb;
			}
			if (SPFeatureScope.Web == base.FeatureDefinition.Scope)
			{
				if (web == null)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(947351408U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "web", typeof(ArgumentNullException));
				}
				return web;
			}
			string name = base.XmlDefinition.Name;
			string text = base.FeatureDefinition.Scope.ToString();
			ULS.SendTraceTag(947351409U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Element with type '{0}' occurring in Feature '{1}' (id '{2}'), manifest '{3}' has invalid scope '{4}'.", new object[]
			{
				name,
				base.FeatureDefinition.DisplayName,
				base.FeatureDefinition.Id,
				base.ElementManifest.FeatureRelativePath,
				text
			});
			throw new InvalidOperationException(SPResource.GetString("InvalidFeatureElementScope", new object[] { name, text }));
		}

		// Token: 0x0600C2B4 RID: 49844 RVA: 0x004EC708 File Offset: 0x004EA908
		private void ElementActivatedForFullTrustContentType(SPSite site, SPWeb web, string contenttypeId, string contenttypeName, SPSqlCommand sqlCommand)
		{
			bool flag = true;
			bool flag2 = true;
			try
			{
				if (sqlCommand == null)
				{
					flag = false;
					sqlCommand = new SPSqlCommand();
					sqlCommand.AppendQuery("EXEC proc_ProvisionContentType ");
				}
				else
				{
					sqlCommand.AppendQuery("EXEC @ReturnCode = proc_ProvisionContentType ");
				}
				sqlCommand.AppendGuid(site.ID, true);
				sqlCommand.AppendGuid(web.ID, true);
				sqlCommand.AppendLiteral(web.StoreRelativeUrl, true);
				sqlCommand.AppendInt(1, true);
				sqlCommand.AppendInt(0, true);
				sqlCommand.AppendBoolean(flag2, true);
				sqlCommand.AppendQuery(contenttypeId + ",");
				sqlCommand.AppendLiteral(contenttypeName);
				if (!flag)
				{
					sqlCommand.AppendQuery("\n");
				}
				else
				{
					sqlCommand.AppendQuery("\nIF (0 <> @ReturnCode) BEGIN GOTO cleanup END\n");
				}
				string text = SPElementDefinition.WssPrefix + "FieldRefs/" + SPElementDefinition.WssPrefix + "FieldRef";
				XmlNodeList xmlNodeList = base.XmlDefinition.SelectNodes(text, base.NamespaceManager);
				foreach (object obj in xmlNodeList)
				{
					XmlNode xmlNode = (XmlNode)obj;
					sqlCommand.AppendQuery("EXEC proc_MapFieldToContentType ");
					sqlCommand.AppendGuid(site.ID, true);
					sqlCommand.AppendGuid(web.ID, true);
					sqlCommand.AppendQuery(contenttypeId + ",");
					Guid guid = new Guid(SPUtility.XmlGetAttrVal(xmlNode, "ID"));
					sqlCommand.AppendGuid(guid);
					sqlCommand.AppendQuery("\n");
				}
				if (!flag)
				{
					SqlSession sqlSession = site.SqlSession;
					sqlCommand.AppendQuery("EXEC proc_UpdateDiskUsed ");
					sqlCommand.AppendGuid(site.ID, false);
					sqlCommand.AppendQuery("\n");
					sqlSession.ExecuteNonQuery(sqlCommand);
				}
			}
			finally
			{
				if (!flag)
				{
					sqlCommand.Dispose();
				}
			}
		}

		// Token: 0x0600C2B5 RID: 49845 RVA: 0x004EC908 File Offset: 0x004EAB08
		internal List<Guid> GetFields()
		{
			List<Guid> list = new List<Guid>();
			string text = SPElementDefinition.WssPrefix + "FieldRefs/" + SPElementDefinition.WssPrefix + "FieldRef";
			XmlNodeList xmlNodeList = base.XmlDefinition.SelectNodes(text, base.NamespaceManager);
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				Guid guid = new Guid(SPUtility.XmlGetAttrVal(xmlNode, "ID"));
				list.Add(guid);
			}
			return list;
		}

		// Token: 0x0600C2B6 RID: 49846 RVA: 0x004EC9AC File Offset: 0x004EABAC
		private void UpdateContentType(SPContentType sourceContentType, SPContentType targetContentType, string xmlFeatureContentType, bool isFarmScope, bool fInherits)
		{
			this.UpdateContentTypeMetaData(sourceContentType, targetContentType, xmlFeatureContentType);
			if (fInherits)
			{
				StringBuilder stringBuilder = new StringBuilder();
				XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
				sourceContentType.FieldLinks.Save(xmlTextWriter);
				xmlTextWriter.Flush();
				xmlTextWriter.Close();
				XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(stringBuilder.ToString()));
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlTextReader.MoveToContent();
				targetContentType.FieldLinks.Load(xmlTextReader);
				xmlTextReader.Close();
			}
			else
			{
				SPContentTypeElement.UpdateContentTypeFieldLinks(targetContentType, xmlFeatureContentType);
			}
			if (!isFarmScope)
			{
				targetContentType.SolutionId = base.FeatureDefinition.SolutionId;
			}
			targetContentType.FeatureId = base.FeatureDefinition.Id;
			targetContentType.SchemaXmlWithResourceTokens = string.Empty;
			targetContentType.UpdateOnWeb(false, true, true);
		}

		// Token: 0x0600C2B7 RID: 49847 RVA: 0x004ECA6C File Offset: 0x004EAC6C
		private void UpdateContentTypeMetaData(SPContentType sourceContentType, SPContentType targetContentType, string xmlFeatureContentType)
		{
			targetContentType.Name = sourceContentType.Name;
			targetContentType.Description = sourceContentType.Description;
			targetContentType.Group = sourceContentType.Group;
			targetContentType.ReadOnly = sourceContentType.ReadOnly;
			if (targetContentType.DocumentTemplate != sourceContentType.DocumentTemplate)
			{
				targetContentType.DocumentTemplate = sourceContentType.DocumentTemplate;
			}
			SPResourcePath spresourcePath = null;
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(xmlFeatureContentType)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlTextReader.MoveToContent();
				if (xmlTextReader.ReadToDescendant("Folder") && xmlTextReader.MoveToAttribute("TargetName"))
				{
					spresourcePath = SPResourcePath.FromDecodedUrl(xmlTextReader.Value);
				}
			}
			if (!SPResourcePath.IsNullOrEmpty(spresourcePath) && targetContentType.FolderPath != spresourcePath)
			{
				targetContentType.SetResourceFolder(spresourcePath);
			}
			using (XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(xmlFeatureContentType)))
			{
				xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
				xmlTextReader2.MoveToContent();
				if (xmlTextReader2.ReadToDescendant("XmlDocuments"))
				{
					targetContentType.XmlDocuments.Load(xmlTextReader2);
				}
			}
		}

		// Token: 0x0600C2B8 RID: 49848 RVA: 0x004ECB90 File Offset: 0x004EAD90
		private static void UpdateContentTypeFieldLinks(SPContentType targetContentType, string xmlFeatureContentType)
		{
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(xmlFeatureContentType)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlTextReader.MoveToContent();
				if (xmlTextReader.ReadToDescendant("FieldRefs"))
				{
					targetContentType.FieldLinks.Load(xmlTextReader);
				}
			}
		}

		// Token: 0x0600C2B9 RID: 49849 RVA: 0x004ECBEC File Offset: 0x004EADEC
		internal static XmlNode GetTrimmedContentTypeOrFieldElementXmlDefinition(XmlNode xmlNodeElement, bool isContentTypeElelement)
		{
			bool flag = false;
			string text = xmlNodeElement.OuterXml;
			string namespaceURI = xmlNodeElement.NamespaceURI;
			string text2;
			if (isContentTypeElelement)
			{
				text2 = SPContentTypeElement.RootTag;
			}
			else
			{
				text2 = SPFieldElement.RootTag;
			}
			if (!string.IsNullOrEmpty(namespaceURI))
			{
				string text3 = "xmlns=" + "\"" + namespaceURI + "\"";
				text = SPUtility.RemoveXmlAttributeWithNameAndValueFromFirstNode(text, text2, text3);
				flag = true;
			}
			XmlAttribute xmlAttribute = xmlNodeElement.Attributes["Version"];
			if (xmlAttribute != null)
			{
				text = SPUtility.RemoveXmlAttributeWithNameFromFirstNode(text, text2, "Version");
				flag = true;
			}
			XmlAttribute xmlAttribute2 = xmlNodeElement.Attributes["Overwrite"];
			if (xmlAttribute2 != null)
			{
				string text4 = "Overwrite=" + "\"" + xmlAttribute2.Value + "\"";
				text = SPUtility.RemoveXmlAttributeWithNameAndValueFromFirstNode(text, text2, text4);
				flag = true;
			}
			if (flag)
			{
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				return xmlDocument.DocumentElement;
			}
			return xmlNodeElement;
		}

		// Token: 0x0600C2BA RID: 49850 RVA: 0x004ECCFC File Offset: 0x004EAEFC
		private void PerformTargetPathFixUp(XmlNode xmlNodeContentType, SPWeb web)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "/{0}ContentType/{1}DocumentTemplate", new object[]
			{
				SPFeatureDefinition.WssPrefix,
				SPFeatureDefinition.WssPrefix
			});
			XmlElement documentElement = xmlNodeContentType.OwnerDocument.DocumentElement;
			XmlNode xmlNode = documentElement.SelectSingleNode(text, base.NamespaceManager);
			if (xmlNode == null)
			{
				xmlNode = documentElement.SelectSingleNode("/ContentType/DocumentTemplate");
			}
			if (xmlNode == null)
			{
				return;
			}
			XmlElement xmlElement = (XmlElement)xmlNode;
			XmlAttributeCollection attributes = xmlElement.Attributes;
			if (attributes == null)
			{
				return;
			}
			XmlAttribute xmlAttribute = attributes["TargetName"];
			if (xmlAttribute == null)
			{
				return;
			}
			string value = xmlAttribute.Value;
			if (string.Compare("~site", value, StringComparison.OrdinalIgnoreCase) == 0)
			{
				xmlAttribute.Value = web.ServerRelativeUrl;
				return;
			}
			if (value.StartsWith(SPUtility.WebRelativeUrlPrefix, StringComparison.OrdinalIgnoreCase))
			{
				if (value.Length == "~site".Length)
				{
					xmlAttribute.Value = web.ServerRelativeUrl + "/";
					return;
				}
				string text2 = value.Substring("~site".Length);
				xmlAttribute.Value = web.ServerRelativeUrl + text2;
			}
		}

		// Token: 0x0400725A RID: 29274
		private const string Overwrite = "Overwrite";

		// Token: 0x0400725B RID: 29275
		private const string Inherits = "Inherits";
	}
}
