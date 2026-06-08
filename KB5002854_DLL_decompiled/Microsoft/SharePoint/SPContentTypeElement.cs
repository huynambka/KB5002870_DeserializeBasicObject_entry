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

namespace Microsoft.SharePoint;

internal class SPContentTypeElement : SPElementDefinition, IComparable<SPContentTypeElement>
{
	private const string Overwrite = "Overwrite";

	private const string Inherits = "Inherits";

	public static string RootTag => "ContentType";

	public string ID => GetRootAttrVal("ID");

	public bool IsOverwriteFlagSet => SPUtility.XmlAttrAsBool(base.XmlDefinition, "Overwrite");

	internal bool IsInheritsFlagSet => SPUtility.XmlAttrAsBool(base.XmlDefinition, "Inherits");

	internal string Name => GetRootAttrVal("Name");

	internal List<string> DelayActivateTemplateBinding
	{
		get
		{
			List<string> list = new List<string>();
			string rootAttrVal = GetRootAttrVal("DelayActivateTemplateBinding");
			char[] separator = new char[1] { ',' };
			if (!string.IsNullOrEmpty(rootAttrVal))
			{
				list.AddRange(rootAttrVal.Split(separator, StringSplitOptions.RemoveEmptyEntries));
			}
			return list;
		}
	}

	internal List<SPContentTypeId> BatchedContentTypes { get; set; }

	int IComparable<SPContentTypeElement>.CompareTo(SPContentTypeElement caOtherElement)
	{
		string text = ID;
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

	internal override void ElementActivated(SPFeaturePropertyCollection props, SPSqlCommand sqlcmdAppendOnly, SPWebApplication webApp, SPSite site, SPWeb webNull, bool fForce)
	{
		SPWeb webBasedOnScope = GetWebBasedOnScope(site, webNull);
		bool flag = base.FeatureDefinition.FeatureDefinitionScope == SPFeatureDefinitionScope.Farm;
		string rootAttrVal = GetRootAttrVal("ID");
		SPContentTypeId contentTypeId = new SPContentTypeId(rootAttrVal);
		string rootAttrVal2 = GetRootAttrVal("Name");
		SPContentType sPContentType = null;
		SPContentType sPContentType2 = null;
		bool isOverwriteFlagSet = IsOverwriteFlagSet;
		bool isInheritsFlagSet = IsInheritsFlagSet;
		XmlNode xmlNode = ((!isInheritsFlagSet) ? GetTrimmedContentTypeOrFieldElementXmlDefinition(base.XmlDefinition, isContentTypeElelement: true) : GetTrimmedContentTypeOrFieldElementXmlDefinition(base.XmlDefinitionWithResourceTokens, isContentTypeElelement: true));
		if (isOverwriteFlagSet || !flag || isInheritsFlagSet)
		{
			PerformTargetPathFixUp(xmlNode, webBasedOnScope);
		}
		string outerXml = xmlNode.OuterXml;
		try
		{
			SPContentType.ValidateName(rootAttrVal2);
		}
		catch (SPException)
		{
			ULS.SendTraceTag(913585251u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPContentTypeElement.ElementActivated(). Skipped activation because of InvalidName: '{0}'", rootAttrVal2);
			if (!flag)
			{
				throw;
			}
			goto IL_055d;
		}
		if (isInheritsFlagSet)
		{
			sPContentType = new SPContentType(contentTypeId, webBasedOnScope.ContentTypes, SPUtility.XmlGetAttrVal(base.XmlDefinitionWithResourceTokens, "Name"));
		}
		else
		{
			sPContentType = new SPContentType();
			sPContentType.Web = webBasedOnScope;
		}
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(outerXml)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlTextReader.MoveToContent();
			sPContentType.Load(xmlTextReader, isInheritsFlagSet);
		}
		sPContentType2 = sPContentType.Web.AvailableContentTypes[sPContentType.Id];
		if (sPContentType2 != null)
		{
			if (!webBasedOnScope.ID.Equals(sPContentType2.ParentWeb.ID) || !isOverwriteFlagSet)
			{
				ULS.SendTraceTag(913585252u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Content type {0} in Feature '{1}' in the current web {2} was not updated because the OverWrite attribute is FALSE or the content type does not exist in the current scope. Content type scope is {3}, current web scope is {4}.", sPContentType2.Id.ToString(), base.FeatureDefinition.Id.ToString("B"), sPContentType2.ParentWeb.ID.ToString("B"), sPContentType2.Scope, webBasedOnScope.ServerRelativeUrl);
			}
			else
			{
				bool flag2 = false;
				if (sPContentType2.ReadOnly)
				{
					ULS.SendTraceTag(1714971252u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Content type {0} in Feature '{1}' in the current web {2} was not updated because it is ReadOnly.", sPContentType2.Id.ToString(), base.FeatureDefinition.Id.ToString("B"), sPContentType2.ParentWeb.ID.ToString("B"));
				}
				else if (sPContentType2.Sealed)
				{
					ULS.SendTraceTag(1714971253u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Content type {0} in Feature '{1}' in the current web {2} was not updated because it is Sealed.", sPContentType2.Id.ToString(), base.FeatureDefinition.Id.ToString("B"), sPContentType2.ParentWeb.ID.ToString("B"));
				}
				else if (SPBuiltInContentTypeId.Contains(sPContentType2.Id))
				{
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
					dictionary2.Add("Version", 0);
					dictionary.Add(RootTag, dictionary2);
					string difference = null;
					if (!XmlComparer.CompareElements(xmlNode, sPContentType2.NodeLocalized, StringComparison.Ordinal, dictionary, ref difference))
					{
						flag2 = true;
					}
					else
					{
						ULS.SendTraceTag(1714971254u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Content type {0} in Feature '{1}' in the current web {2} was not updated because it has not changed from its built in version.", sPContentType2.Id.ToString(), base.FeatureDefinition.Id.ToString("B"), sPContentType2.ParentWeb.ID.ToString("B"));
					}
				}
				else
				{
					flag2 = true;
				}
				if (flag2)
				{
					UpdateContentType(sPContentType, sPContentType2, outerXml, flag, isInheritsFlagSet);
					ULS.SendTraceTag(1714971255u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Content type {0} in Feature '{1}' in the current web {2} was updated.", sPContentType2.Id.ToString(), base.FeatureDefinition.Id.ToString("B"), sPContentType2.ParentWeb.ID.ToString("B"));
				}
			}
		}
		else
		{
			if (SPContentTypeManager.ContentTypesAndFieldActivationPending(site))
			{
				SPContentTypeManager.TestParentContentTypeDeployment(sPContentType.Id, site, BatchedContentTypes);
				SPContentTypeManager.TestFieldsDeployment(GetFields(), site);
			}
			if (!flag || isOverwriteFlagSet || isInheritsFlagSet)
			{
				sPContentType.NextChildByte = 0;
				sPContentType2 = sPContentType.Web.ContentTypes.AddContentType(sPContentType, updateResourceFileProperty: false, checkName: false, setNextChildByte: true);
				if (!isInheritsFlagSet)
				{
					using XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(outerXml));
					xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
					if (xmlTextReader2.ReadToDescendant("FieldRefs"))
					{
						xmlTextReader2.MoveToContent();
						sPContentType2.FieldLinks.Load(xmlTextReader2);
					}
				}
				if (!flag)
				{
					sPContentType2.SolutionId = base.FeatureDefinition.SolutionId;
				}
				sPContentType2.FeatureId = base.FeatureDefinition.Id;
				sPContentType2.Update(updateChildren: false, ignoreSealedOrReadOnly: true, throwOnSealedOrReadOnly: false);
			}
			else
			{
				ElementActivatedForFullTrustContentType(site, webBasedOnScope, rootAttrVal, rootAttrVal2, sqlcmdAppendOnly);
			}
		}
		goto IL_055d;
		IL_055d:
		sPContentType?.CloseWebAsNecessary();
	}

	internal override void ElementDeactivating(SPSqlCommand sqlcmdAppendOnly, SPWebApplication webapp, SPSite site, SPWeb web, bool fForce)
	{
		ElementDeactivatingCore(sqlcmdAppendOnly, site, web, fForce);
	}

	private void ElementDeactivatingCore(SPSqlCommand sqlcmdAppendOnly, SPSite site, SPWeb webNull, bool bForce)
	{
		string rootAttrVal = GetRootAttrVal("ID");
		SPContentTypeId id = new SPContentTypeId(rootAttrVal);
		SPWeb webBasedOnScope = GetWebBasedOnScope(site, webNull);
		if (webBasedOnScope.ContentTypes[id] != null)
		{
			if (SPContentTypeManager.ContentTypesAndFieldActivationPending(site) && SPContentTypeManager.IsOutOfBoxContentType(id, webBasedOnScope))
			{
				SPFeatureActivationManager.ProvisionFieldsAndContentTypes(site);
			}
			sqlcmdAppendOnly.AppendQuery("EXEC proc_DeactivateContentTypeInScope ");
			sqlcmdAppendOnly.AppendGuid(site.ID, bAddComma: true);
			sqlcmdAppendOnly.AppendGuid(webBasedOnScope.ID, bAddComma: true);
			sqlcmdAppendOnly.AppendInt(webBasedOnScope.CurrentUser.ID, bAddComma: true);
			sqlcmdAppendOnly.AppendInt(webBasedOnScope.CurrentSiteAppPrincipalId, bAddComma: true);
			sqlcmdAppendOnly.AppendInt(1, bAddComma: true);
			sqlcmdAppendOnly.AppendLiteral(webBasedOnScope.StoreRelativeUrl, bAddComma: true);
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
	}

	private SPWeb GetWebBasedOnScope(SPSite site, SPWeb web)
	{
		if (site == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(947351407u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "site", typeof(ArgumentNullException));
		}
		if (SPFeatureScope.Site == base.FeatureDefinition.Scope)
		{
			return site.RootWeb;
		}
		if (SPFeatureScope.Web == base.FeatureDefinition.Scope)
		{
			if (web == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(947351408u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "web", typeof(ArgumentNullException));
			}
			return web;
		}
		string name = base.XmlDefinition.Name;
		string text = base.FeatureDefinition.Scope.ToString();
		ULS.SendTraceTag(947351409u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Element with type '{0}' occurring in Feature '{1}' (id '{2}'), manifest '{3}' has invalid scope '{4}'.", name, base.FeatureDefinition.DisplayName, base.FeatureDefinition.Id, base.ElementManifest.FeatureRelativePath, text);
		throw new InvalidOperationException(SPResource.GetString("InvalidFeatureElementScope", name, text));
	}

	private void ElementActivatedForFullTrustContentType(SPSite site, SPWeb web, string contenttypeId, string contenttypeName, SPSqlCommand sqlCommand)
	{
		bool flag = true;
		bool b = true;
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
			sqlCommand.AppendGuid(site.ID, bAddComma: true);
			sqlCommand.AppendGuid(web.ID, bAddComma: true);
			sqlCommand.AppendLiteral(web.StoreRelativeUrl, bAddComma: true);
			sqlCommand.AppendInt(1, bAddComma: true);
			sqlCommand.AppendInt(0, bAddComma: true);
			sqlCommand.AppendBoolean(b, bAddComma: true);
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
			string xpath = SPElementDefinition.WssPrefix + "FieldRefs/" + SPElementDefinition.WssPrefix + "FieldRef";
			XmlNodeList xmlNodeList = base.XmlDefinition.SelectNodes(xpath, base.NamespaceManager);
			foreach (XmlNode item in xmlNodeList)
			{
				sqlCommand.AppendQuery("EXEC proc_MapFieldToContentType ");
				sqlCommand.AppendGuid(site.ID, bAddComma: true);
				sqlCommand.AppendGuid(web.ID, bAddComma: true);
				sqlCommand.AppendQuery(contenttypeId + ",");
				Guid guid = new Guid(SPUtility.XmlGetAttrVal(item, "ID"));
				sqlCommand.AppendGuid(guid);
				sqlCommand.AppendQuery("\n");
			}
			if (!flag)
			{
				SqlSession sqlSession = site.SqlSession;
				sqlCommand.AppendQuery("EXEC proc_UpdateDiskUsed ");
				sqlCommand.AppendGuid(site.ID, bAddComma: false);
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

	internal List<Guid> GetFields()
	{
		List<Guid> list = new List<Guid>();
		string xpath = SPElementDefinition.WssPrefix + "FieldRefs/" + SPElementDefinition.WssPrefix + "FieldRef";
		XmlNodeList xmlNodeList = base.XmlDefinition.SelectNodes(xpath, base.NamespaceManager);
		foreach (XmlNode item2 in xmlNodeList)
		{
			Guid item = new Guid(SPUtility.XmlGetAttrVal(item2, "ID"));
			list.Add(item);
		}
		return list;
	}

	private void UpdateContentType(SPContentType sourceContentType, SPContentType targetContentType, string xmlFeatureContentType, bool isFarmScope, bool fInherits)
	{
		UpdateContentTypeMetaData(sourceContentType, targetContentType, xmlFeatureContentType);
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
			UpdateContentTypeFieldLinks(targetContentType, xmlFeatureContentType);
		}
		if (!isFarmScope)
		{
			targetContentType.SolutionId = base.FeatureDefinition.SolutionId;
		}
		targetContentType.FeatureId = base.FeatureDefinition.Id;
		targetContentType.SchemaXmlWithResourceTokens = string.Empty;
		targetContentType.UpdateOnWeb(bPushdown: false, ignoreSealedOrReadOnly: true, bThrowOnSealedOrReadOnly: true);
	}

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
		SPResourcePath sPResourcePath = null;
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(xmlFeatureContentType)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlTextReader.MoveToContent();
			if (xmlTextReader.ReadToDescendant("Folder") && xmlTextReader.MoveToAttribute("TargetName"))
			{
				sPResourcePath = SPResourcePath.FromDecodedUrl(xmlTextReader.Value);
			}
		}
		if (!SPResourcePath.IsNullOrEmpty(sPResourcePath) && targetContentType.FolderPath != sPResourcePath)
		{
			targetContentType.SetResourceFolder(sPResourcePath);
		}
		using XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(xmlFeatureContentType));
		xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
		xmlTextReader2.MoveToContent();
		if (xmlTextReader2.ReadToDescendant("XmlDocuments"))
		{
			targetContentType.XmlDocuments.Load(xmlTextReader2);
		}
	}

	private static void UpdateContentTypeFieldLinks(SPContentType targetContentType, string xmlFeatureContentType)
	{
		using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(xmlFeatureContentType));
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		xmlTextReader.MoveToContent();
		if (xmlTextReader.ReadToDescendant("FieldRefs"))
		{
			targetContentType.FieldLinks.Load(xmlTextReader);
		}
	}

	internal static XmlNode GetTrimmedContentTypeOrFieldElementXmlDefinition(XmlNode xmlNodeElement, bool isContentTypeElelement)
	{
		bool flag = false;
		string text = null;
		string text2 = xmlNodeElement.OuterXml;
		string namespaceURI = xmlNodeElement.NamespaceURI;
		text = ((!isContentTypeElelement) ? SPFieldElement.RootTag : RootTag);
		if (!string.IsNullOrEmpty(namespaceURI))
		{
			string attributeNameAndValue = "xmlns=" + "\"" + namespaceURI + "\"";
			text2 = SPUtility.RemoveXmlAttributeWithNameAndValueFromFirstNode(text2, text, attributeNameAndValue);
			flag = true;
		}
		XmlAttribute xmlAttribute = xmlNodeElement.Attributes["Version"];
		if (xmlAttribute != null)
		{
			text2 = SPUtility.RemoveXmlAttributeWithNameFromFirstNode(text2, text, "Version");
			flag = true;
		}
		XmlAttribute xmlAttribute2 = xmlNodeElement.Attributes["Overwrite"];
		if (xmlAttribute2 != null)
		{
			string attributeNameAndValue2 = "Overwrite=" + "\"" + xmlAttribute2.Value + "\"";
			text2 = SPUtility.RemoveXmlAttributeWithNameAndValueFromFirstNode(text2, text, attributeNameAndValue2);
			flag = true;
		}
		if (flag)
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text2)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			return xmlDocument.DocumentElement;
		}
		return xmlNodeElement;
	}

	private void PerformTargetPathFixUp(XmlNode xmlNodeContentType, SPWeb web)
	{
		XmlElement xmlElement = null;
		string xpath = string.Format(CultureInfo.InvariantCulture, "/{0}ContentType/{1}DocumentTemplate", new object[2]
		{
			SPFeatureDefinition.WssPrefix,
			SPFeatureDefinition.WssPrefix
		});
		xmlElement = xmlNodeContentType.OwnerDocument.DocumentElement;
		XmlNode xmlNode = xmlElement.SelectSingleNode(xpath, base.NamespaceManager);
		if (xmlNode == null)
		{
			xmlNode = xmlElement.SelectSingleNode("/ContentType/DocumentTemplate");
		}
		if (xmlNode == null)
		{
			return;
		}
		XmlElement xmlElement2 = (XmlElement)xmlNode;
		XmlAttributeCollection attributes = xmlElement2.Attributes;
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
		}
		else if (value.StartsWith(SPUtility.WebRelativeUrlPrefix, StringComparison.OrdinalIgnoreCase))
		{
			if (value.Length == "~site".Length)
			{
				xmlAttribute.Value = web.ServerRelativeUrl + "/";
				return;
			}
			string text = value.Substring("~site".Length);
			xmlAttribute.Value = web.ServerRelativeUrl + text;
		}
	}
}
