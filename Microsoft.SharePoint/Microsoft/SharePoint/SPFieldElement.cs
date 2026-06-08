using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001418 RID: 5144
	internal class SPFieldElement : SPElementDefinition
	{
		// Token: 0x17003E92 RID: 16018
		// (get) Token: 0x0600CE91 RID: 52881 RVA: 0x005283F0 File Offset: 0x005265F0
		public static string RootTag
		{
			get
			{
				return "Field";
			}
		}

		// Token: 0x17003E93 RID: 16019
		// (get) Token: 0x0600CE92 RID: 52882 RVA: 0x005283F7 File Offset: 0x005265F7
		public bool IsOverwriteFlagSet
		{
			get
			{
				return SPUtility.XmlAttrAsBool(base.XmlDefinition, "Overwrite");
			}
		}

		// Token: 0x17003E94 RID: 16020
		// (get) Token: 0x0600CE93 RID: 52883 RVA: 0x00528409 File Offset: 0x00526609
		public bool IsOverwriteInChildScopesFlagSet
		{
			get
			{
				return SPUtility.XmlAttrAsBool(base.XmlDefinition, "OverwriteInChildScopes");
			}
		}

		// Token: 0x17003E95 RID: 16021
		// (get) Token: 0x0600CE94 RID: 52884 RVA: 0x0052841C File Offset: 0x0052661C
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

		// Token: 0x17003E96 RID: 16022
		// (get) Token: 0x0600CE95 RID: 52885 RVA: 0x00528460 File Offset: 0x00526660
		internal Guid FieldID
		{
			get
			{
				Guid guid = new Guid(base.GetRootAttrVal("ID"));
				return guid;
			}
		}

		// Token: 0x0600CE96 RID: 52886 RVA: 0x00528480 File Offset: 0x00526680
		internal override void ElementActivated(SPFeaturePropertyCollection props, SPSqlCommand sqlcmdAppendOnly, SPWebApplication webApp, SPSite site, SPWeb webNull, bool fForce)
		{
			SPWeb webBasedOnScope = this.GetWebBasedOnScope(site, webNull);
			bool isOverwriteFlagSet = this.IsOverwriteFlagSet;
			bool flag = base.FeatureDefinition.FeatureDefinitionScope == SPFeatureDefinitionScope.Farm;
			bool flag2 = true;
			Guid guid = Guid.Empty;
			if (!flag)
			{
				guid = base.FeatureDefinition.SolutionId;
			}
			Guid guid2 = new Guid(base.GetRootAttrVal("ID"));
			XmlNode trimmedContentTypeOrFieldElementXmlDefinition = SPContentTypeElement.GetTrimmedContentTypeOrFieldElementXmlDefinition(base.XmlDefinition, false);
			SPField spfield = webBasedOnScope.AvailableFields.GetFieldById(guid2, false);
			if (spfield != null)
			{
				if (string.Compare(spfield.Scope, webBasedOnScope.ServerRelativeUrl, StringComparison.OrdinalIgnoreCase) != 0 || !isOverwriteFlagSet)
				{
					ULS.SendTraceTag(1630829167U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Field {0} in Feature '{1}' in the current web {2} was not updated because the OverWrite attribute is FALSE or the field does not exist in the current scope. Field scope is {3}, current web scope is {4}.", new object[]
					{
						guid2.ToString("B"),
						base.FeatureDefinition.Id.ToString("B"),
						webBasedOnScope.ID.ToString("B"),
						spfield.Scope,
						webBasedOnScope.ServerRelativeUrl
					});
					return;
				}
				spfield = webBasedOnScope.Fields.GetFieldById(guid2, false);
				if (spfield == null)
				{
					ULS.SendTraceTag(1714971441U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "Field {0} in Feature '{1}' could not be found in the current web {2}. The field will not be activated and operation will continue.", new object[]
					{
						guid2.ToString("B"),
						base.FeatureDefinition.Id.ToString("B"),
						webBasedOnScope.ID.ToString("B")
					});
					return;
				}
				bool flag3 = false;
				if (spfield.ReadOnlyField)
				{
					ULS.SendTraceTag(1714971256U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Field {0} in Feature '{1}' in the current web {2} was not updated because it is ReadOnly.", new object[]
					{
						guid2.ToString("B"),
						base.FeatureDefinition.Id.ToString("B"),
						webBasedOnScope.ID.ToString("B")
					});
					return;
				}
				if (spfield.Sealed)
				{
					ULS.SendTraceTag(1714971257U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Field {0} in Feature '{1}' in the current web {2} was not updated because it is Sealed.", new object[]
					{
						guid2.ToString("B"),
						base.FeatureDefinition.Id.ToString("B"),
						webBasedOnScope.ID.ToString("B")
					});
					return;
				}
				if (SPBuiltInFieldId.Contains(guid2))
				{
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
					dictionary2.Add("Version", 0);
					dictionary2.Add("List", 0);
					dictionary2.Add("WebId", 0);
					dictionary.Add(SPFieldElement.RootTag, dictionary2);
					string text = null;
					if (!XmlComparer.CompareElements(trimmedContentTypeOrFieldElementXmlDefinition, spfield.NodeLocalized, StringComparison.Ordinal, dictionary, ref text))
					{
						flag3 = true;
					}
					else
					{
						ULS.SendTraceTag(1714971258U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Field {0} in Feature '{1}' in the current web {2} was not updated because it has not changed from its built in version.", new object[]
						{
							guid2.ToString("B"),
							base.FeatureDefinition.Id.ToString("B"),
							webBasedOnScope.ID.ToString("B")
						});
					}
				}
				else
				{
					flag3 = true;
				}
				if (flag3)
				{
					this.PerformFixUpIfLookUpField(guid2, trimmedContentTypeOrFieldElementXmlDefinition, webBasedOnScope);
					spfield.SolutionId = guid;
					spfield.FeatureId = base.FeatureDefinition.Id;
					spfield.SchemaXml = trimmedContentTypeOrFieldElementXmlDefinition.OuterXml;
					ULS.SendTraceTag(1714971440U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Field {0} in Feature '{1}' in the current web {2} was updated.", new object[]
					{
						guid2.ToString("B"),
						base.FeatureDefinition.Id.ToString("B"),
						webBasedOnScope.ID.ToString("B")
					});
					return;
				}
			}
			else
			{
				if (flag)
				{
					if (!isOverwriteFlagSet)
					{
						goto IL_0498;
					}
				}
				try
				{
					this.PerformFixUpIfLookUpField(guid2, trimmedContentTypeOrFieldElementXmlDefinition, webBasedOnScope);
					webBasedOnScope.Fields.AddFieldAsXmlToWeb(trimmedContentTypeOrFieldElementXmlDefinition.OuterXml, SPAddFieldOptions.AddFieldInternalNameHint, base.FeatureDefinition.Id, guid);
					return;
				}
				catch (SPException ex)
				{
					ULS.SendTraceTag(5845859U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "An SPException was thrown while deleting database snapshot with error message {3}. Field {0} in Feature '{1}' in the current web {2} was not added, most likely because the field name already exists.", new object[]
					{
						guid2.ToString("B"),
						base.FeatureDefinition.Id.ToString("B"),
						webBasedOnScope.ID.ToString("B"),
						ex.Message
					});
					return;
				}
				IL_0498:
				if (site.CompatibilityLevel == 15)
				{
					string rootAttrVal = base.GetRootAttrVal("Name");
					if (webBasedOnScope.AvailableFields.GetFieldByInternalName(rootAttrVal, false) != null)
					{
						throw new SPException(SPResource.GetString("DuplicateFieldName", new object[] { rootAttrVal }));
					}
				}
				sqlcmdAppendOnly.AppendQuery("EXEC @ReturnCode = proc_ProvisionContentType ");
				sqlcmdAppendOnly.AppendGuid(site.ID, true);
				sqlcmdAppendOnly.AppendGuid(webBasedOnScope.ID, true);
				sqlcmdAppendOnly.AppendLiteral(webBasedOnScope.StoreRelativeUrl, true);
				sqlcmdAppendOnly.AppendInt(0, true);
				sqlcmdAppendOnly.AppendInt(0, true);
				sqlcmdAppendOnly.AppendBoolean(flag2, true);
				sqlcmdAppendOnly.AppendQuery(SPField.SqlBinaryFromGuid(guid2));
				sqlcmdAppendOnly.AppendQuery("\nIF (0 <> @ReturnCode) BEGIN GOTO cleanup END\n");
			}
		}

		// Token: 0x0600CE97 RID: 52887 RVA: 0x005289E0 File Offset: 0x00526BE0
		internal override void ElementDeactivating(SPSqlCommand sqlcmdAppendOnly, SPWebApplication webApp, SPSite site, SPWeb webNull, bool fForce)
		{
			this.ElementDeactivatingCore(sqlcmdAppendOnly, webApp, site, webNull, fForce);
		}

		// Token: 0x0600CE98 RID: 52888 RVA: 0x005289F0 File Offset: 0x00526BF0
		private void ElementDeactivatingCore(SPSqlCommand sqlcmdAppendOnly, SPWebApplication webApp, SPSite site, SPWeb webNull, bool bForce)
		{
			SPWeb webBasedOnScope = this.GetWebBasedOnScope(site, webNull);
			string rootAttrVal = base.GetRootAttrVal("ID");
			Guid guid = new Guid(rootAttrVal);
			if (webBasedOnScope.Fields.GetFieldById(guid, false) == null)
			{
				return;
			}
			if (site.ContentTypesAndFieldActivationPending)
			{
				SPFeatureActivationManager.ProvisionFieldsAndContentTypes(site);
			}
			sqlcmdAppendOnly.AppendQuery("EXEC proc_DeleteContentTypeInScope ");
			sqlcmdAppendOnly.AppendGuid(site.ID, true);
			sqlcmdAppendOnly.AppendInt(0, true);
			sqlcmdAppendOnly.AppendLiteral(webBasedOnScope.StoreRelativeUrl, true);
			sqlcmdAppendOnly.AppendBinary(guid.ToByteArray(), false);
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

		// Token: 0x0600CE99 RID: 52889 RVA: 0x00528A9C File Offset: 0x00526C9C
		internal SPWeb GetWebBasedOnScope(SPSite site, SPWeb web)
		{
			if (site == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(947351410U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "site", typeof(ArgumentNullException));
			}
			if (SPFeatureScope.Site == base.FeatureDefinition.Scope)
			{
				return site.RootWeb;
			}
			if (SPFeatureScope.Web == base.FeatureDefinition.Scope)
			{
				if (web == null)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(947351411U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "web", typeof(ArgumentNullException));
				}
				return web;
			}
			string name = base.XmlDefinition.Name;
			string text = base.FeatureDefinition.Scope.ToString();
			ULS.SendTraceTag(947351412U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Element with type '{0}' occurring in Feature '{1}' (id '{2}'), manifest '{3}' has invalid scope '{4}'.", new object[]
			{
				name,
				base.FeatureDefinition.DisplayName,
				base.FeatureDefinition.Id,
				base.ElementManifest.FeatureRelativePath,
				text
			});
			throw new InvalidOperationException(SPResource.GetString("InvalidFeatureElementScope", new object[] { name, text }));
		}

		// Token: 0x0600CE9A RID: 52890 RVA: 0x00528BA8 File Offset: 0x00526DA8
		private void PerformFixUpIfLookUpField(Guid fieldId, XmlNode xmlNodeOfAField, SPWeb web)
		{
			XmlAttributeCollection attributes = xmlNodeOfAField.Attributes;
			string text = null;
			if (attributes == null)
			{
				return;
			}
			XmlAttribute xmlAttribute = attributes["List"];
			XmlAttribute xmlAttribute2 = attributes["WebId"];
			if (xmlAttribute == null || string.IsNullOrEmpty(xmlAttribute.Value))
			{
				return;
			}
			string value = xmlAttribute.Value;
			if (SPUtility.IsReservedListName(value))
			{
				return;
			}
			Guid guid;
			if (SPUtility.TryParseGuid(value, out guid))
			{
				return;
			}
			if (!guid.Equals(Guid.Empty))
			{
				return;
			}
			if (xmlAttribute2 != null)
			{
				text = xmlAttribute2.Value;
			}
			SPList splist;
			if (text == null || text.Length == 0)
			{
				string text2 = SPUrlUtility.CombineUrl(web.Url, value);
				splist = web.TryGetListByUrl(text2);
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
				if (string.Compare(text, "~sitecollection", StringComparison.OrdinalIgnoreCase) != 0)
				{
					ULS.SendTraceTag(1718826084U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "The {0}={1} and {2}={3} attributes specified for field {4} in feature {5} cannot be resolved. The look up field may not operate correctly.", new object[]
					{
						"WebId",
						text,
						"List",
						value,
						fieldId.ToString("B"),
						base.FeatureDefinition.Id.ToString("B")
					});
					return;
				}
				if (web.IsRootWeb)
				{
					string text2 = SPUrlUtility.CombineUrl(web.Url, value);
					splist = web.TryGetListByUrl(text2);
					xmlAttribute2.Value = web.ID.ToString("B");
				}
				else
				{
					SPWeb rootWeb = web.Site.RootWeb;
					string text2 = SPUrlUtility.CombineUrl(rootWeb.Url, value);
					splist = rootWeb.TryGetListByUrl(text2);
					if (splist == null)
					{
						text2 = SPUrlUtility.CombineUrl(web.Url, value);
						splist = web.TryGetListByUrl(text2);
						xmlAttribute2.Value = web.ID.ToString("B");
					}
					else
					{
						xmlAttribute2.Value = rootWeb.ID.ToString("B");
					}
				}
			}
			string text3 = null;
			if (splist == null)
			{
				web.Request.AddToGuidMap(value, out text3);
				ULS.SendTraceTag(1718826085U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "The {0}={1} and {2}={3} attributes specified for field {4} in feature {5} could not be found. Set {6}={7}.", new object[]
				{
					"WebId",
					text,
					"List",
					value,
					fieldId.ToString("B"),
					base.FeatureDefinition.Id.ToString("B"),
					"List",
					text3
				});
				xmlAttribute.Value = text3;
				return;
			}
			text3 = splist.ID.ToString("B");
			ULS.SendTraceTag(1718826086U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "The {0}={1} and {2}={3} attributes specified for field {4} in feature {5} was resolved. Set {6}={7}.", new object[]
			{
				"WebId",
				text,
				"List",
				value,
				fieldId.ToString("B"),
				base.FeatureDefinition.Id.ToString("B"),
				"List",
				text3
			});
			xmlAttribute.Value = splist.ID.ToString("B");
		}
	}
}
