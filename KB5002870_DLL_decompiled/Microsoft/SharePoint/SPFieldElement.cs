using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPFieldElement : SPElementDefinition
{
	public static string RootTag => "Field";

	public bool IsOverwriteFlagSet => SPUtility.XmlAttrAsBool(base.XmlDefinition, "Overwrite");

	public bool IsOverwriteInChildScopesFlagSet => SPUtility.XmlAttrAsBool(base.XmlDefinition, "OverwriteInChildScopes");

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

	internal Guid FieldID => new Guid(GetRootAttrVal("ID"));

	internal override void ElementActivated(SPFeaturePropertyCollection props, SPSqlCommand sqlcmdAppendOnly, SPWebApplication webApp, SPSite site, SPWeb webNull, bool fForce)
	{
		SPWeb webBasedOnScope = GetWebBasedOnScope(site, webNull);
		bool isOverwriteFlagSet = IsOverwriteFlagSet;
		bool flag = base.FeatureDefinition.FeatureDefinitionScope == SPFeatureDefinitionScope.Farm;
		bool b = true;
		Guid solutionId = Guid.Empty;
		if (!flag)
		{
			solutionId = base.FeatureDefinition.SolutionId;
		}
		Guid guid = new Guid(GetRootAttrVal("ID"));
		XmlNode trimmedContentTypeOrFieldElementXmlDefinition = SPContentTypeElement.GetTrimmedContentTypeOrFieldElementXmlDefinition(base.XmlDefinition, isContentTypeElelement: false);
		SPField fieldById = webBasedOnScope.AvailableFields.GetFieldById(guid, bThrowException: false);
		if (fieldById != null)
		{
			if (string.Compare(fieldById.Scope, webBasedOnScope.ServerRelativeUrl, StringComparison.OrdinalIgnoreCase) != 0 || !isOverwriteFlagSet)
			{
				ULS.SendTraceTag(1630829167u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Field {0} in Feature '{1}' in the current web {2} was not updated because the OverWrite attribute is FALSE or the field does not exist in the current scope. Field scope is {3}, current web scope is {4}.", guid.ToString("B"), base.FeatureDefinition.Id.ToString("B"), webBasedOnScope.ID.ToString("B"), fieldById.Scope, webBasedOnScope.ServerRelativeUrl);
				return;
			}
			fieldById = webBasedOnScope.Fields.GetFieldById(guid, bThrowException: false);
			if (fieldById != null)
			{
				bool flag2 = false;
				if (fieldById.ReadOnlyField)
				{
					ULS.SendTraceTag(1714971256u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Field {0} in Feature '{1}' in the current web {2} was not updated because it is ReadOnly.", guid.ToString("B"), base.FeatureDefinition.Id.ToString("B"), webBasedOnScope.ID.ToString("B"));
					return;
				}
				if (fieldById.Sealed)
				{
					ULS.SendTraceTag(1714971257u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Field {0} in Feature '{1}' in the current web {2} was not updated because it is Sealed.", guid.ToString("B"), base.FeatureDefinition.Id.ToString("B"), webBasedOnScope.ID.ToString("B"));
					return;
				}
				if (SPBuiltInFieldId.Contains(guid))
				{
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
					dictionary2.Add("Version", 0);
					dictionary2.Add("List", 0);
					dictionary2.Add("WebId", 0);
					dictionary.Add(RootTag, dictionary2);
					string difference = null;
					if (!XmlComparer.CompareElements(trimmedContentTypeOrFieldElementXmlDefinition, fieldById.NodeLocalized, StringComparison.Ordinal, dictionary, ref difference))
					{
						flag2 = true;
					}
					else
					{
						ULS.SendTraceTag(1714971258u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Field {0} in Feature '{1}' in the current web {2} was not updated because it has not changed from its built in version.", guid.ToString("B"), base.FeatureDefinition.Id.ToString("B"), webBasedOnScope.ID.ToString("B"));
					}
				}
				else
				{
					flag2 = true;
				}
				if (flag2)
				{
					PerformFixUpIfLookUpField(guid, trimmedContentTypeOrFieldElementXmlDefinition, webBasedOnScope);
					fieldById.SolutionId = solutionId;
					fieldById.FeatureId = base.FeatureDefinition.Id;
					fieldById.SchemaXml = trimmedContentTypeOrFieldElementXmlDefinition.OuterXml;
					ULS.SendTraceTag(1714971440u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Field {0} in Feature '{1}' in the current web {2} was updated.", guid.ToString("B"), base.FeatureDefinition.Id.ToString("B"), webBasedOnScope.ID.ToString("B"));
				}
			}
			else
			{
				ULS.SendTraceTag(1714971441u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Field {0} in Feature '{1}' could not be found in the current web {2}. The field will not be activated and operation will continue.", guid.ToString("B"), base.FeatureDefinition.Id.ToString("B"), webBasedOnScope.ID.ToString("B"));
			}
			return;
		}
		if (!flag || isOverwriteFlagSet)
		{
			try
			{
				PerformFixUpIfLookUpField(guid, trimmedContentTypeOrFieldElementXmlDefinition, webBasedOnScope);
				webBasedOnScope.Fields.AddFieldAsXmlToWeb(trimmedContentTypeOrFieldElementXmlDefinition.OuterXml, SPAddFieldOptions.AddFieldInternalNameHint, base.FeatureDefinition.Id, solutionId);
				return;
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(5845859u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "An SPException was thrown while deleting database snapshot with error message {3}. Field {0} in Feature '{1}' in the current web {2} was not added, most likely because the field name already exists.", guid.ToString("B"), base.FeatureDefinition.Id.ToString("B"), webBasedOnScope.ID.ToString("B"), ex.Message);
				return;
			}
		}
		if (site.CompatibilityLevel == 15)
		{
			string rootAttrVal = GetRootAttrVal("Name");
			if (webBasedOnScope.AvailableFields.GetFieldByInternalName(rootAttrVal, bThrowException: false) != null)
			{
				throw new SPException(SPResource.GetString("DuplicateFieldName", rootAttrVal));
			}
		}
		sqlcmdAppendOnly.AppendQuery("EXEC @ReturnCode = proc_ProvisionContentType ");
		sqlcmdAppendOnly.AppendGuid(site.ID, bAddComma: true);
		sqlcmdAppendOnly.AppendGuid(webBasedOnScope.ID, bAddComma: true);
		sqlcmdAppendOnly.AppendLiteral(webBasedOnScope.StoreRelativeUrl, bAddComma: true);
		sqlcmdAppendOnly.AppendInt(0, bAddComma: true);
		sqlcmdAppendOnly.AppendInt(0, bAddComma: true);
		sqlcmdAppendOnly.AppendBoolean(b, bAddComma: true);
		sqlcmdAppendOnly.AppendQuery(SPField.SqlBinaryFromGuid(guid));
		sqlcmdAppendOnly.AppendQuery("\nIF (0 <> @ReturnCode) BEGIN GOTO cleanup END\n");
	}

	internal override void ElementDeactivating(SPSqlCommand sqlcmdAppendOnly, SPWebApplication webApp, SPSite site, SPWeb webNull, bool fForce)
	{
		ElementDeactivatingCore(sqlcmdAppendOnly, webApp, site, webNull, fForce);
	}

	private void ElementDeactivatingCore(SPSqlCommand sqlcmdAppendOnly, SPWebApplication webApp, SPSite site, SPWeb webNull, bool bForce)
	{
		SPWeb webBasedOnScope = GetWebBasedOnScope(site, webNull);
		string rootAttrVal = GetRootAttrVal("ID");
		Guid fieldId = new Guid(rootAttrVal);
		if (webBasedOnScope.Fields.GetFieldById(fieldId, bThrowException: false) != null)
		{
			if (site.ContentTypesAndFieldActivationPending)
			{
				SPFeatureActivationManager.ProvisionFieldsAndContentTypes(site);
			}
			sqlcmdAppendOnly.AppendQuery("EXEC proc_DeleteContentTypeInScope ");
			sqlcmdAppendOnly.AppendGuid(site.ID, bAddComma: true);
			sqlcmdAppendOnly.AppendInt(0, bAddComma: true);
			sqlcmdAppendOnly.AppendLiteral(webBasedOnScope.StoreRelativeUrl, bAddComma: true);
			sqlcmdAppendOnly.AppendBinary(fieldId.ToByteArray(), bAddComma: false);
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

	internal SPWeb GetWebBasedOnScope(SPSite site, SPWeb web)
	{
		if (site == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(947351410u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "site", typeof(ArgumentNullException));
		}
		if (SPFeatureScope.Site == base.FeatureDefinition.Scope)
		{
			return site.RootWeb;
		}
		if (SPFeatureScope.Web == base.FeatureDefinition.Scope)
		{
			if (web == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(947351411u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "web", typeof(ArgumentNullException));
			}
			return web;
		}
		string name = base.XmlDefinition.Name;
		string text = base.FeatureDefinition.Scope.ToString();
		ULS.SendTraceTag(947351412u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Element with type '{0}' occurring in Feature '{1}' (id '{2}'), manifest '{3}' has invalid scope '{4}'.", name, base.FeatureDefinition.DisplayName, base.FeatureDefinition.Id, base.ElementManifest.FeatureRelativePath, text);
		throw new InvalidOperationException(SPResource.GetString("InvalidFeatureElementScope", name, text));
	}

	private void PerformFixUpIfLookUpField(Guid fieldId, XmlNode xmlNodeOfAField, SPWeb web)
	{
		XmlAttributeCollection attributes = xmlNodeOfAField.Attributes;
		XmlAttribute xmlAttribute = null;
		XmlAttribute xmlAttribute2 = null;
		string text = null;
		string text2 = null;
		SPList sPList = null;
		string text3 = null;
		if (attributes == null)
		{
			return;
		}
		xmlAttribute = attributes["List"];
		xmlAttribute2 = attributes["WebId"];
		if (xmlAttribute == null || string.IsNullOrEmpty(xmlAttribute.Value))
		{
			return;
		}
		text = xmlAttribute.Value;
		if (SPUtility.IsReservedListName(text) || SPUtility.TryParseGuid(text, out var guid) || !guid.Equals(Guid.Empty))
		{
			return;
		}
		if (xmlAttribute2 != null)
		{
			text3 = xmlAttribute2.Value;
		}
		if (text3 == null || text3.Length == 0)
		{
			text2 = SPUrlUtility.CombineUrl(web.Url, text);
			sPList = web.TryGetListByUrl(text2);
			if (xmlAttribute2 != null)
			{
				xmlAttribute2.Value = web.ID.ToString("B");
			}
			else
			{
				xmlAttribute2 = xmlNodeOfAField.OwnerDocument.CreateAttribute("WebId");
				xmlAttribute2.Value = web.ID.ToString("B");
				attributes.SetNamedItem(xmlAttribute2);
			}
		}
		else
		{
			if (string.Compare(text3, "~sitecollection", StringComparison.OrdinalIgnoreCase) != 0)
			{
				ULS.SendTraceTag(1718826084u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "The {0}={1} and {2}={3} attributes specified for field {4} in feature {5} cannot be resolved. The look up field may not operate correctly.", "WebId", text3, "List", text, fieldId.ToString("B"), base.FeatureDefinition.Id.ToString("B"));
				return;
			}
			if (web.IsRootWeb)
			{
				text2 = SPUrlUtility.CombineUrl(web.Url, text);
				sPList = web.TryGetListByUrl(text2);
				xmlAttribute2.Value = web.ID.ToString("B");
			}
			else
			{
				SPWeb rootWeb = web.Site.RootWeb;
				text2 = SPUrlUtility.CombineUrl(rootWeb.Url, text);
				sPList = rootWeb.TryGetListByUrl(text2);
				if (sPList == null)
				{
					text2 = SPUrlUtility.CombineUrl(web.Url, text);
					sPList = web.TryGetListByUrl(text2);
					xmlAttribute2.Value = web.ID.ToString("B");
				}
				else
				{
					xmlAttribute2.Value = rootWeb.ID.ToString("B");
				}
			}
		}
		string pbstrGuid = null;
		if (sPList == null)
		{
			web.Request.AddToGuidMap(text, out pbstrGuid);
			ULS.SendTraceTag(1718826085u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "The {0}={1} and {2}={3} attributes specified for field {4} in feature {5} could not be found. Set {6}={7}.", "WebId", text3, "List", text, fieldId.ToString("B"), base.FeatureDefinition.Id.ToString("B"), "List", pbstrGuid);
			xmlAttribute.Value = pbstrGuid;
		}
		else
		{
			pbstrGuid = sPList.ID.ToString("B");
			ULS.SendTraceTag(1718826086u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "The {0}={1} and {2}={3} attributes specified for field {4} in feature {5} was resolved. Set {6}={7}.", "WebId", text3, "List", text, fieldId.ToString("B"), base.FeatureDefinition.Id.ToString("B"), "List", pbstrGuid);
			xmlAttribute.Value = sPList.ID.ToString("B");
		}
	}
}
