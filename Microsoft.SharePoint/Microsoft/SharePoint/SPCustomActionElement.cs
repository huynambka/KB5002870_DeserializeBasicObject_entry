using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint
{
	// Token: 0x0200132F RID: 4911
	[ClientCallableType(ServerTypeId = "{7295EB25-E721-42B6-AAC9-CBB6C39AFC54}", Name = "CustomActionElement", ValueObject = true)]
	internal class SPCustomActionElement : SPElementDefinition, IComparable<SPCustomActionElement>
	{
		// Token: 0x17003AF9 RID: 15097
		// (get) Token: 0x0600C46A RID: 50282 RVA: 0x004F49A2 File Offset: 0x004F2BA2
		public static string RootTag
		{
			get
			{
				return "CustomAction";
			}
		}

		// Token: 0x17003AFA RID: 15098
		// (get) Token: 0x0600C46B RID: 50283 RVA: 0x004F49AC File Offset: 0x004F2BAC
		public AdminType RequiredAdmin
		{
			get
			{
				AdminType adminType = AdminType.Farm;
				string rootAttrVal = base.GetRootAttrVal("RequiredAdmin");
				if (!string.IsNullOrEmpty(rootAttrVal))
				{
					adminType = (AdminType)Enum.Parse(typeof(AdminType), rootAttrVal, true);
				}
				return adminType;
			}
		}

		// Token: 0x17003AFB RID: 15099
		// (get) Token: 0x0600C46C RID: 50284 RVA: 0x004F49E7 File Offset: 0x004F2BE7
		public string ControlSrc
		{
			get
			{
				return base.GetRootAttrVal("ControlSrc");
			}
		}

		// Token: 0x17003AFC RID: 15100
		// (get) Token: 0x0600C46D RID: 50285 RVA: 0x004F49F4 File Offset: 0x004F2BF4
		public string ControlAssembly
		{
			get
			{
				return base.GetRootAttrVal("ControlAssembly");
			}
		}

		// Token: 0x17003AFD RID: 15101
		// (get) Token: 0x0600C46E RID: 50286 RVA: 0x004F4A01 File Offset: 0x004F2C01
		public string ControlClass
		{
			get
			{
				return base.GetRootAttrVal("ControlClass");
			}
		}

		// Token: 0x17003AFE RID: 15102
		// (get) Token: 0x0600C46F RID: 50287 RVA: 0x004F4A0E File Offset: 0x004F2C0E
		public string Description
		{
			get
			{
				return base.GetRootAttrVal("Description");
			}
		}

		// Token: 0x17003AFF RID: 15103
		// (get) Token: 0x0600C470 RID: 50288 RVA: 0x004F4A1B File Offset: 0x004F2C1B
		public bool RootWebOnly
		{
			get
			{
				return base.GetRootAttrIsTrue("RootWebOnly");
			}
		}

		// Token: 0x17003B00 RID: 15104
		// (get) Token: 0x0600C471 RID: 50289 RVA: 0x004F4A28 File Offset: 0x004F2C28
		public string GroupId
		{
			get
			{
				return base.GetRootAttrVal("GroupId");
			}
		}

		// Token: 0x17003B01 RID: 15105
		// (get) Token: 0x0600C472 RID: 50290 RVA: 0x004F4A35 File Offset: 0x004F2C35
		[ClientCallableProperty]
		public string ImageUrl
		{
			get
			{
				return base.GetRootAttrVal("ImageUrl");
			}
		}

		// Token: 0x17003B02 RID: 15106
		// (get) Token: 0x0600C473 RID: 50291 RVA: 0x004F4A42 File Offset: 0x004F2C42
		[ClientCallableProperty]
		public string Location
		{
			get
			{
				return base.GetRootAttrVal("Location");
			}
		}

		// Token: 0x17003B03 RID: 15107
		// (get) Token: 0x0600C474 RID: 50292 RVA: 0x004F4A4F File Offset: 0x004F2C4F
		public string ScriptSrc
		{
			get
			{
				return base.GetRootAttrVal("ScriptSrc");
			}
		}

		// Token: 0x17003B04 RID: 15108
		// (get) Token: 0x0600C475 RID: 50293 RVA: 0x004F4A5C File Offset: 0x004F2C5C
		public string ScriptBlock
		{
			get
			{
				return base.GetRootAttrVal("ScriptBlock");
			}
		}

		// Token: 0x17003B05 RID: 15109
		// (get) Token: 0x0600C476 RID: 50294 RVA: 0x004F4A69 File Offset: 0x004F2C69
		public string RegistrationType
		{
			get
			{
				return base.GetRootAttrVal("RegistrationType");
			}
		}

		// Token: 0x17003B06 RID: 15110
		// (get) Token: 0x0600C477 RID: 50295 RVA: 0x004F4A78 File Offset: 0x004F2C78
		[ClientCallableProperty(Name = "RegistrationType")]
		internal SPUserCustomActionRegistrationType RegistrationTypeEnum
		{
			get
			{
				string registrationType = this.RegistrationType;
				if (string.IsNullOrEmpty(registrationType))
				{
					return SPUserCustomActionRegistrationType.None;
				}
				if (string.Compare(registrationType, SPUserCustomActionRegistrationType.ContentType.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
				{
					return SPUserCustomActionRegistrationType.ContentType;
				}
				if (string.Compare(registrationType, SPUserCustomActionRegistrationType.FileType.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
				{
					return SPUserCustomActionRegistrationType.FileType;
				}
				if (string.Compare(registrationType, SPUserCustomActionRegistrationType.List.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
				{
					return SPUserCustomActionRegistrationType.List;
				}
				if (string.Compare(registrationType, SPUserCustomActionRegistrationType.ProgId.ToString(), StringComparison.OrdinalIgnoreCase) == 0)
				{
					return SPUserCustomActionRegistrationType.ProgId;
				}
				return SPUserCustomActionRegistrationType.None;
			}
		}

		// Token: 0x17003B07 RID: 15111
		// (get) Token: 0x0600C478 RID: 50296 RVA: 0x004F4AEF File Offset: 0x004F2CEF
		[ClientCallableProperty]
		public string RegistrationId
		{
			get
			{
				return base.GetRootAttrVal("RegistrationId");
			}
		}

		// Token: 0x17003B08 RID: 15112
		// (get) Token: 0x0600C479 RID: 50297 RVA: 0x004F4AFC File Offset: 0x004F2CFC
		[ClientCallableProperty]
		public bool RequireSiteAdministrator
		{
			get
			{
				return base.GetRootAttrIsTrue("RequireSiteAdministrator");
			}
		}

		// Token: 0x17003B09 RID: 15113
		// (get) Token: 0x0600C47A RID: 50298 RVA: 0x004F4B09 File Offset: 0x004F2D09
		public string RequireFlight
		{
			get
			{
				return base.GetRootAttrVal("RequireFlight");
			}
		}

		// Token: 0x17003B0A RID: 15114
		// (get) Token: 0x0600C47B RID: 50299 RVA: 0x004F4B16 File Offset: 0x004F2D16
		public SPBasePermissions Rights
		{
			get
			{
				return base.GetRootAttrAsPermissions("Rights");
			}
		}

		// Token: 0x17003B0B RID: 15115
		// (get) Token: 0x0600C47C RID: 50300 RVA: 0x004F4B23 File Offset: 0x004F2D23
		[ClientCallableProperty(Name = "Rights")]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		internal SPBasePermissions_Client Rights_Client
		{
			get
			{
				return new SPBasePermissions_Client(this.Rights);
			}
		}

		// Token: 0x17003B0C RID: 15116
		// (get) Token: 0x0600C47D RID: 50301 RVA: 0x004F4B30 File Offset: 0x004F2D30
		public bool ShowInReadOnlyContentTypes
		{
			get
			{
				return base.GetRootAttrIsTrue("ShowInReadOnlyContentTypes");
			}
		}

		// Token: 0x17003B0D RID: 15117
		// (get) Token: 0x0600C47E RID: 50302 RVA: 0x004F4B3D File Offset: 0x004F2D3D
		public bool ShowInLists
		{
			get
			{
				return !base.GetRootAttrIsFalse("ShowInLists");
			}
		}

		// Token: 0x17003B0E RID: 15118
		// (get) Token: 0x0600C47F RID: 50303 RVA: 0x004F4B4D File Offset: 0x004F2D4D
		public bool ShowInSealedContentTypes
		{
			get
			{
				return base.GetRootAttrIsTrue("ShowInSealedContentTypes");
			}
		}

		// Token: 0x17003B0F RID: 15119
		// (get) Token: 0x0600C480 RID: 50304 RVA: 0x004F4B5A File Offset: 0x004F2D5A
		public bool ShowIfWOPIProviderPresent
		{
			get
			{
				return !base.GetRootAttrIsFalse("ShowIfWOPIProviderPresent");
			}
		}

		// Token: 0x17003B10 RID: 15120
		// (get) Token: 0x0600C481 RID: 50305 RVA: 0x004F4B6A File Offset: 0x004F2D6A
		// (set) Token: 0x0600C482 RID: 50306 RVA: 0x004F4B8B File Offset: 0x004F2D8B
		[ClientCallableProperty(SetProperty = false)]
		public string Title
		{
			get
			{
				if (!string.IsNullOrEmpty(this.m_title))
				{
					return this.m_title;
				}
				return base.GetRootAttrVal("Title");
			}
			internal set
			{
				this.m_title = value;
			}
		}

		// Token: 0x17003B11 RID: 15121
		// (get) Token: 0x0600C483 RID: 50307 RVA: 0x004F4B94 File Offset: 0x004F2D94
		public override string UIVersion
		{
			get
			{
				return base.GetRootAttrVal("UIVersion");
			}
		}

		// Token: 0x17003B12 RID: 15122
		// (get) Token: 0x0600C484 RID: 50308 RVA: 0x004F4BA1 File Offset: 0x004F2DA1
		public int Sequence
		{
			get
			{
				return base.GetRootAttrAsInt32("Sequence", 65536);
			}
		}

		// Token: 0x17003B13 RID: 15123
		// (get) Token: 0x0600C485 RID: 50309 RVA: 0x004F4BB3 File Offset: 0x004F2DB3
		public int MenuGroupId
		{
			get
			{
				return base.GetRootAttrAsInt32("MenuGroupId", int.MaxValue);
			}
		}

		// Token: 0x17003B14 RID: 15124
		// (get) Token: 0x0600C486 RID: 50310 RVA: 0x004F4BC8 File Offset: 0x004F2DC8
		// (set) Token: 0x0600C487 RID: 50311 RVA: 0x004F4C1C File Offset: 0x004F2E1C
		[ClientCallableProperty(SetProperty = false)]
		public string UrlAction
		{
			get
			{
				if (!string.IsNullOrEmpty(this.m_urlAction))
				{
					return this.m_urlAction;
				}
				string text = SPFeatureDefinition.WssPrefix + "UrlAction";
				XmlNode xmlNode = base.XmlDefinition.SelectSingleNode(text, base.NamespaceManager);
				if (xmlNode == null)
				{
					return null;
				}
				return SPUtility.XmlGetAttrVal(xmlNode, "Url");
			}
			internal set
			{
				this.m_urlAction = value;
			}
		}

		// Token: 0x17003B15 RID: 15125
		// (get) Token: 0x0600C488 RID: 50312 RVA: 0x004F4C25 File Offset: 0x004F2E25
		// (set) Token: 0x0600C489 RID: 50313 RVA: 0x004F4C2D File Offset: 0x004F2E2D
		[ClientCallableProperty(SetProperty = false)]
		internal string EnabledScript { get; set; }

		// Token: 0x17003B16 RID: 15126
		// (get) Token: 0x0600C48A RID: 50314 RVA: 0x004F4C38 File Offset: 0x004F2E38
		[ClientCallableProperty]
		public string CommandUIExtension
		{
			get
			{
				string text = "wss:CommandUIExtension";
				XmlNode xmlNode = base.XmlDefinition.SelectSingleNode(text, base.NamespaceManager);
				if (xmlNode == null)
				{
					return null;
				}
				return xmlNode.OuterXml;
			}
		}

		// Token: 0x17003B17 RID: 15127
		// (get) Token: 0x0600C48B RID: 50315 RVA: 0x004F4C69 File Offset: 0x004F2E69
		internal string ServerRelativeUrlAction
		{
			get
			{
				return SPCustomActionElement.ServerRelativeUrlFromTokenizedUrl(this.UrlAction, SPContext.Current.Web, SPContext.Current.List, SPContext.Current.Item as SPListItem, false);
			}
		}

		// Token: 0x17003B18 RID: 15128
		// (get) Token: 0x0600C48C RID: 50316 RVA: 0x004F4C9A File Offset: 0x004F2E9A
		internal string ServerRelativeImageUrl
		{
			get
			{
				return SPCustomActionElement.ServerRelativeUrlFromTokenizedUrl(this.ImageUrl, SPContext.Current.Web, SPContext.Current.List, SPContext.Current.Item as SPListItem, false);
			}
		}

		// Token: 0x0600C48D RID: 50317 RVA: 0x004F4CCB File Offset: 0x004F2ECB
		private string GetServerRelativeImageUrlForWebListItem(SPWeb web, SPList list, SPListItem listItem)
		{
			return SPCustomActionElement.ServerRelativeUrlFromTokenizedUrl(this.ImageUrl, web, list, listItem, false);
		}

		// Token: 0x0600C48E RID: 50318 RVA: 0x004F4CDC File Offset: 0x004F2EDC
		private string GetServerRelativeUrlActionForWebListItem(SPWeb web, SPList list, SPListItem listItem)
		{
			return SPCustomActionElement.ServerRelativeUrlFromTokenizedUrl(this.UrlAction, web, list, listItem, false);
		}

		// Token: 0x17003B19 RID: 15129
		// (get) Token: 0x0600C48F RID: 50319 RVA: 0x004F4CF0 File Offset: 0x004F2EF0
		[ClientCallableProperty(SetProperty = false, IsBeta = true)]
		internal Guid ClientSideComponentId
		{
			get
			{
				string rootAttrVal = base.GetRootAttrVal("ClientSideComponentId");
				if (!string.IsNullOrWhiteSpace(rootAttrVal))
				{
					Guid empty = Guid.Empty;
					if (Guid.TryParse(rootAttrVal, out empty))
					{
						return empty;
					}
				}
				return Guid.Empty;
			}
		}

		// Token: 0x17003B1A RID: 15130
		// (get) Token: 0x0600C490 RID: 50320 RVA: 0x004F4D28 File Offset: 0x004F2F28
		[ClientCallableProperty(SetProperty = false, IsBeta = true)]
		internal string ClientSideComponentProperties
		{
			get
			{
				if (!SPKillSwitch.IsActivated(SPCustomActionElement.s_gClientSideComponentPropertiesKillswitch, "3/15/2017", "ClientSideComponentPropertiesKillswitch"))
				{
					return base.GetRootAttrVal("ClientSideComponentProperties") ?? "";
				}
				return "";
			}
		}

		// Token: 0x0600C491 RID: 50321 RVA: 0x004F4D5C File Offset: 0x004F2F5C
		int IComparable<SPCustomActionElement>.CompareTo(SPCustomActionElement caOtherElement)
		{
			int sequence = caOtherElement.Sequence;
			return this.Sequence - sequence;
		}

		// Token: 0x0600C492 RID: 50322 RVA: 0x004F4D78 File Offset: 0x004F2F78
		internal static string ServerRelativeUrlFromTokenizedUrl(string sTokenizedUrl, SPWeb web, SPList list, SPListItem listItem, bool bClientRender = false)
		{
			string text = SPCustomActionElement.ReplaceUrlTokens(sTokenizedUrl, web, list, listItem, bClientRender);
			if (!string.IsNullOrEmpty(text) && !SPUtility.IsAbsoluteUrl(text) && text[0] != '/' && web != null)
			{
				string text2 = web.ServerRelativeUrl;
				if (!text2.EndsWith("/"))
				{
					text2 += "/";
				}
				text = text2 + text;
			}
			return text;
		}

		// Token: 0x0600C493 RID: 50323 RVA: 0x004F4DD8 File Offset: 0x004F2FD8
		internal void RegisterCommandUIWithRibbon(SPWeb web, SPList list, SPListItem item, SPRibbon ribbon, string webPartId, bool showInRibbonIfV3CustomAction)
		{
			XmlDocument xmlDocument = null;
			string id = base.Id;
			string commandUIExtension = this.CommandUIExtension;
			if (!string.IsNullOrEmpty(commandUIExtension) && this.Location.StartsWith("CommandUI.Ribbon", StringComparison.Ordinal))
			{
				xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(commandUIExtension)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				XmlNodeList xmlNodeList = xmlDocument.SelectNodes("//@Image16by16");
				foreach (object obj in xmlNodeList)
				{
					XmlAttribute xmlAttribute = (XmlAttribute)obj;
					xmlAttribute.Value = SPCustomActionElement.ServerRelativeUrlFromTokenizedUrl(xmlAttribute.Value, web, list, item, false);
				}
				XmlNodeList xmlNodeList2 = xmlDocument.SelectNodes("//@Image32by32");
				foreach (object obj2 in xmlNodeList2)
				{
					XmlAttribute xmlAttribute2 = (XmlAttribute)obj2;
					xmlAttribute2.Value = SPCustomActionElement.ServerRelativeUrlFromTokenizedUrl(xmlAttribute2.Value, web, list, item, false);
				}
				ribbon.RegisterCommandUIExtension(web, list, item, true, webPartId, id, xmlDocument);
				return;
			}
			if (!this.Location.StartsWith("CommandUI.Ribbon", StringComparison.Ordinal))
			{
				if (!showInRibbonIfV3CustomAction)
				{
					return;
				}
				bool flag = SPContext.Current != null && SPContext.Current.Site.CompatibilityLevel >= 15;
				string text;
				string text2;
				if (flag)
				{
					text = "/_layouts/15/$Resources:core,Language;/images/formatmap16x16.png?rev=43".Replace("$Resources:core,Language;", web.LanguageCulture.LCID.ToString(CultureInfo.InvariantCulture));
					text2 = "/_layouts/15/$Resources:core,Language;/images/formatmap32x32.png?rev=43".Replace("$Resources:core,Language;", web.LanguageCulture.LCID.ToString(CultureInfo.InvariantCulture));
				}
				else
				{
					text = "/_layouts/$Resources:core,Language;/images/formatmap16x16.png".Replace("$Resources:core,Language;", web.LanguageCulture.LCID.ToString(CultureInfo.InvariantCulture));
					text2 = "/_layouts/$Resources:core,Language;/images/formatmap32x32.png".Replace("$Resources:core,Language;", web.LanguageCulture.LCID.ToString(CultureInfo.InvariantCulture));
				}
				string text3 = "";
				if (webPartId != null)
				{
					text3 = " WebPartId=\"" + webPartId + "\"";
				}
				string text4 = string.Concat(new string[]
				{
					"<CommandUIExtension xmlns=\"http://schemas.microsoft.com/sharepoint/\"><CommandUIDefinitions><CommandUIDefinition Location=\"{0}\"> <Button Id=\"{1}\" Alt=\"{2}\" Sequence=\"{3}\" Command=\"{4}\" Image16by16=\"",
					text,
					"\" Image16by16Top=\"",
					flag ? "-19" : "-32",
					"\" Image16by16Left=\"",
					flag ? "-249" : "-176",
					"\" Image32by32=\"",
					text2,
					"\" Image32by32Top=\"",
					flag ? "-409" : "-128",
					"\" Image32by32Left=\"",
					flag ? "-137" : "-320",
					"\" LabelText=\"{5}\" Description=\"{6}\" TemplateAlias=\"o1\"/></CommandUIDefinition></CommandUIDefinitions><CommandUIHandlers> <CommandUIHandler Command=\"{7}\"",
					text3,
					" CommandAction=\"{8}\"/></CommandUIHandlers></CommandUIExtension>"
				});
				string rootAttrVal = base.GetRootAttrVal("Sequence");
				string text5 = SPHttpUtility.XmlValueEncode(this.Title);
				string text6 = SPHttpUtility.XmlValueEncode(this.Description);
				string text7 = (string.IsNullOrEmpty(text6) ? text5 : text6);
				string text8 = ribbon.GetCommandIdFromV3CommandUIExtensionId(id);
				if (text8 == null)
				{
					text8 = Guid.NewGuid().ToString("B");
				}
				string text9 = this.UrlAction;
				if (string.IsNullOrEmpty(text9))
				{
					text9 = "";
				}
				else if (text9.StartsWith("javascript:", StringComparison.Ordinal))
				{
					text9 = SPCustomActionElement.ReplaceUrlTokens(text9, web, list, item, false);
				}
				else
				{
					text9 = SPCustomActionElement.ServerRelativeUrlFromTokenizedUrl(text9, web, list, item, false);
				}
				text9 = SPHttpUtility.XmlValueEncode(text9);
				string text10 = string.Format(CultureInfo.InvariantCulture, text4, new object[]
				{
					"Ribbon.CustomCommands.Commands.Controls._children",
					text8,
					string.IsNullOrEmpty(text7) ? "" : text7,
					string.IsNullOrEmpty(rootAttrVal) ? "" : rootAttrVal,
					text8,
					string.IsNullOrEmpty(text5) ? "" : text5,
					string.IsNullOrEmpty(text6) ? "" : text6,
					text8,
					text9
				});
				xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(text10)))
				{
					xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader2);
				}
				ribbon.RegisterV3CommandUIExtension(id, text8, xmlDocument);
			}
		}

		// Token: 0x0600C494 RID: 50324 RVA: 0x004F5284 File Offset: 0x004F3484
		internal override void ElementActivated(SPFeaturePropertyCollection props, SPSqlCommand sqlcmdAppendOnly, SPWebApplication webapp, SPSite site, SPWeb webNull, bool fForce)
		{
		}

		// Token: 0x0600C495 RID: 50325 RVA: 0x004F5288 File Offset: 0x004F3488
		internal static void UpdateCustomActionsTable(SPFeature feature, SPSite site, SPWeb web, CultureInfo cultureInfo, bool fForce)
		{
			if (feature.FeatureDefinitionScope != SPFeatureDefinitionScope.Site && feature.FeatureDefinitionScope != SPFeatureDefinitionScope.Web)
			{
				return;
			}
			Verify.ArgumentNotNullTag(2154703U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, site, "site");
			SPCustomActionElement.DeleteCustomActionsForFeature(feature, site, web, fForce);
			if (null != feature.Definition)
			{
				SPElementDefinitionCollection elementDefinitions = feature.Definition.GetElementDefinitions(cultureInfo);
				foreach (object obj in ((IEnumerable)elementDefinitions))
				{
					SPElementDefinition spelementDefinition = (SPElementDefinition)obj;
					SPCustomActionElement spcustomActionElement = spelementDefinition as SPCustomActionElement;
					if (spcustomActionElement != null)
					{
						try
						{
							spcustomActionElement.AddCustomActionToDatabase(site, web);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(2154704U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "The element{0} of type '{1}' for feature '{2}' (id: {3}) threw an exception during activation: {4}", new object[]
							{
								(spcustomActionElement.Id != null) ? (" '" + spcustomActionElement.Id + "'") : null,
								spcustomActionElement.ElementType,
								feature.Definition.DisplayName,
								feature.Definition.Id,
								ex.Message
							}) });
							feature.HandleProvisioningException(ex, fForce);
						}
					}
				}
			}
		}

		// Token: 0x0600C496 RID: 50326 RVA: 0x004F53FC File Offset: 0x004F35FC
		internal static void DeleteCustomActionsForFeature(SPFeature feature, SPSite site, SPWeb web, bool fForce)
		{
			Verify.ArgumentNotNullTag(2154705U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, site, "site");
			if (feature.FeatureDefinitionScope != SPFeatureDefinitionScope.Site && feature.FeatureDefinitionScope != SPFeatureDefinitionScope.Web)
			{
				return;
			}
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_DeleteCustomActionsForFeature(new Guid?(site.ID), new Guid?((web == null) ? Guid.Empty : web.ID), new Guid?(feature.DefinitionId), new int?((int)feature.SolutionLevel), new Guid?((web == null) ? site.RootWeb.ID : web.ID)))
			{
				try
				{
					SqlSession sqlSession = site.SqlSession;
					sqlSession.ExecuteNonQuery(spsqlCommand);
					if (spsqlCommand.ReturnValue != 0)
					{
						string text = "Can not delete SPUserCustomActions that belongs to FeatureId =" + feature.DefinitionId.ToString("B");
						ULS.SendTraceTag(2154706U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, text);
						SPUtility.ThrowSPExceptionWithTraceTag(2154707U, ULSCat.msoulscat_WSS_General, "SPUserCustomActionFailedToDelete", new object[]
						{
							feature.DefinitionId.ToString("B"),
							spsqlCommand.ReturnValue
						});
					}
				}
				catch (Exception ex)
				{
					string text2 = ((null != feature.Definition) ? feature.Definition.DisplayName : SPResource.GetString("Unknown", new object[0]));
					uint num = 2154708U;
					ULSCatBase msoulscat_WSS_General = ULSCat.msoulscat_WSS_General;
					ULSTraceLevel ulstraceLevel = ULSTraceLevel.High;
					string text3 = "{0}";
					object[] array = new object[1];
					object[] array2 = array;
					int num2 = 0;
					string text4 = "FailedDeactivationForCTElement";
					object[] array3 = new object[5];
					array3[0] = "UserCustomAction";
					object[] array4 = array3;
					int num3 = 1;
					Guid definitionId = feature.DefinitionId;
					array4[num3] = " '" + feature.DefinitionId + "'";
					array3[2] = text2;
					array3[3] = feature.DefinitionId;
					array3[4] = ex.ToString();
					array2[num2] = SPResource.GetString(text4, array3);
					ULS.SendTraceTag(num, msoulscat_WSS_General, ulstraceLevel, text3, array);
					if (!fForce)
					{
						throw;
					}
				}
			}
		}

		// Token: 0x0600C497 RID: 50327 RVA: 0x004F561C File Offset: 0x004F381C
		private void AddCustomActionToDatabase(SPSite site, SPWeb webNull)
		{
			if (string.Compare(this.Location, "ScriptLink", StringComparison.OrdinalIgnoreCase) == 0 && (!string.IsNullOrEmpty(this.RegistrationId) || !string.IsNullOrEmpty(this.CommandUIExtension) || !string.IsNullOrEmpty(this.RegistrationId) || (!string.IsNullOrEmpty(this.RegistrationType) && string.Compare(this.RegistrationType, "None", StringComparison.OrdinalIgnoreCase) != 0)))
			{
				SPUtility.ThrowSPExceptionWithTraceTag(1714974056U, ULSCat.msoulscat_WSS_General, "InvalidCustomActionUseOfScriptLink", new object[0]);
			}
			if (base.FeatureDefinition.FeatureDefinitionScope != SPFeatureDefinitionScope.Site && base.FeatureDefinition.FeatureDefinitionScope != SPFeatureDefinitionScope.Web)
			{
				return;
			}
			this.Validate();
			SPWeb webBasedOnScope = this.GetWebBasedOnScope(site, webNull);
			if (this.RootWebOnly && !webBasedOnScope.IsRootWeb)
			{
				ULS.SendTraceTag(1718513713U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Custom Action {0} in Feature '{1}' was not activated because current web is not the root web.", new object[]
				{
					base.Id,
					base.FeatureDefinition.Id.ToString("B")
				});
				return;
			}
			string registrationType = this.RegistrationType;
			string registrationId = this.RegistrationId;
			string rootAttrVal = base.GetRootAttrVal("FeatureId");
			SPUserCustomAction spuserCustomAction = null;
			Guid guid = Guid.NewGuid();
			string text = string.Empty;
			if (!string.IsNullOrEmpty(registrationType) && string.Compare(registrationType, "list", StringComparison.OrdinalIgnoreCase) == 0)
			{
				if (string.IsNullOrEmpty(registrationId))
				{
					text = SPResource.GetString("ImportUserCustomAction_EmptyRegId", new object[0]);
					ULS.SendTraceTag(963262836U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, text);
					throw new InvalidOperationException(text);
				}
				string urlFromListIdToken = this.GetUrlFromListIdToken(registrationId);
				Guid guid2;
				if (!string.IsNullOrEmpty(urlFromListIdToken))
				{
					SPResourcePath serverRelativeUrlFromUrl = webBasedOnScope.GetServerRelativeUrlFromUrl(SPResourcePath.FromLegacyUrl(urlFromListIdToken), true, false);
					SPList list = webBasedOnScope.GetList(serverRelativeUrlFromUrl);
					if (list == null)
					{
						text = string.Format(webBasedOnScope.Locale, SPResource.GetString("ImportUserCustomAction_ListToken", new object[0]), new object[] { urlFromListIdToken });
						ULS.SendTraceTag(963262837U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, text);
						throw new InvalidOperationException(text);
					}
					if (list.UserCustomActions == null)
					{
						text = SPResource.GetString("ImportUserCustomAction_ListCustomAction", new object[0]);
						ULS.SendTraceTag(963262838U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, text);
						throw new InvalidOperationException(text);
					}
					spuserCustomAction = list.UserCustomActions.Add(guid, base.XmlDefinition.OuterXml, base.FeatureDefinition.Version.ToString(), true);
				}
				else if (SPUtility.TryParseGuid(registrationId, out guid2))
				{
					try
					{
						SPList byId = webBasedOnScope.Lists.GetById(guid2);
						if (byId == null)
						{
							text = string.Format(webBasedOnScope.Locale, SPResource.GetString("ImportUserCustomAction_GUID", new object[0]), new object[] { registrationId });
							ULS.SendTraceTag(963262839U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, text);
							throw new InvalidOperationException(text);
						}
						if (byId.UserCustomActions == null)
						{
							text = SPResource.GetString("ImportUserCustomAction_ListCustomAction", new object[0]);
							ULS.SendTraceTag(963262840U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "regid is a GUID: " + text);
							throw new InvalidOperationException(text);
						}
						spuserCustomAction = byId.UserCustomActions.Add(guid, base.XmlDefinition.OuterXml, base.FeatureDefinition.Version.ToString(), true);
					}
					catch (Exception ex)
					{
						text = string.Format(webBasedOnScope.Locale, SPResource.GetString("ImportUserCustomAction_CatchError", new object[0]), new object[] { registrationId });
						ULS.SendTraceTag(963262841U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, text + ", exception=" + ex.ToString());
						throw new InvalidOperationException(text, ex);
					}
				}
			}
			if (spuserCustomAction == null)
			{
				switch (base.FeatureDefinition.Scope)
				{
				case SPFeatureScope.Site:
					if (webBasedOnScope.IsRootWeb)
					{
						spuserCustomAction = site.UserCustomActions.Add(guid, base.XmlDefinition.OuterXml, base.FeatureDefinition.Version.ToString(), false);
					}
					else
					{
						text = SPResource.GetString("ImportUserCustomAction_SiteScope", new object[0]);
						ULS.SendTraceTag(963273009U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, text);
					}
					break;
				case SPFeatureScope.Web:
					spuserCustomAction = webBasedOnScope.UserCustomActions.Add(guid, base.XmlDefinition.OuterXml, base.FeatureDefinition.Version.ToString(), false);
					break;
				default:
					text = string.Format(webBasedOnScope.Locale, SPResource.GetString("ImportUserCustomAction_RegType", new object[0]), new object[] { registrationType });
					ULS.SendTraceTag(963273010U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, text);
					throw new InvalidOperationException(text);
				}
			}
			if (spuserCustomAction != null)
			{
				SPWebFeatureDefinitionContext spwebFeatureDefinitionContext = base.FeatureDefinition.SPFeatureDefinitionContext as SPWebFeatureDefinitionContext;
				if (spwebFeatureDefinitionContext != null)
				{
					spuserCustomAction.FeatureId = base.FeatureDefinition.FeatureId;
					spuserCustomAction.SolutionId = new Guid?(spwebFeatureDefinitionContext.SolutionId);
					spuserCustomAction.SolutionWebId = spwebFeatureDefinitionContext.SolutionWebId;
					spuserCustomAction.SolutionLevel = spwebFeatureDefinitionContext.SolutionLevel;
				}
				else if (string.IsNullOrEmpty(rootAttrVal))
				{
					spuserCustomAction.FeatureId = base.FeatureDefinition.FeatureId;
				}
				SPUserCodeFeatureDefinitionContext spuserCodeFeatureDefinitionContext = base.FeatureDefinition.SPFeatureDefinitionContext as SPUserCodeFeatureDefinitionContext;
				if (spuserCodeFeatureDefinitionContext != null)
				{
					Guid? appInstanceId = spuserCodeFeatureDefinitionContext.AppInstanceId;
					if (appInstanceId != null)
					{
						spuserCustomAction.AppInstanceId = appInstanceId.Value;
					}
				}
				spuserCustomAction.Update();
				return;
			}
			text = SPResource.GetString("ImportUserCustomAction_WebCustomAction", new object[0]);
			ULS.SendTraceTag(963273012U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "can not add customaction " + text);
			throw new InvalidOperationException(text);
		}

		// Token: 0x0600C498 RID: 50328 RVA: 0x004F5BAC File Offset: 0x004F3DAC
		private string GetUrlFromListIdToken(string listUrl)
		{
			if (listUrl.IndexOf(this.ListIdTokenPrefix, StringComparison.OrdinalIgnoreCase) < 0)
			{
				return null;
			}
			int num = listUrl.IndexOf(":", StringComparison.OrdinalIgnoreCase);
			if (num >= 0)
			{
				int num2 = listUrl.IndexOf(";", num, StringComparison.OrdinalIgnoreCase);
				if (num2 > 0)
				{
					return listUrl.Substring(num + 1, num2 - num - 1);
				}
			}
			return null;
		}

		// Token: 0x0600C499 RID: 50329 RVA: 0x004F5C00 File Offset: 0x004F3E00
		private SPWeb GetWebBasedOnScope(SPSite site, SPWeb web)
		{
			if (site == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(963273013U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "site", typeof(ArgumentNullException));
			}
			if (SPFeatureScope.Site == base.FeatureDefinition.Scope)
			{
				return site.RootWeb;
			}
			if (SPFeatureScope.Web == base.FeatureDefinition.Scope)
			{
				if (web == null)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(963273014U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "web", typeof(ArgumentNullException));
				}
				return web;
			}
			string name = base.XmlDefinition.Name;
			string text = base.FeatureDefinition.Scope.ToString();
			ULS.SendTraceTag(963273015U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Element with type '{0}' occurring in Feature '{1}' (id '{2}'), manifest '{3}' has invalid scope '{4}'.", new object[]
			{
				name,
				base.FeatureDefinition.DisplayName,
				base.FeatureDefinition.Id,
				base.ElementManifest.FeatureRelativePath,
				text
			});
			throw new InvalidOperationException(SPResource.GetString("InvalidFeatureElementScope", new object[] { name, text }));
		}

		// Token: 0x0600C49A RID: 50330 RVA: 0x004F5D0C File Offset: 0x004F3F0C
		internal static string ReplaceUrlTokens(string urlAction, SPWeb web, SPList list, SPListItem item, bool bClientRender = false)
		{
			if (string.IsNullOrEmpty(urlAction))
			{
				return urlAction;
			}
			if (item != null)
			{
				string text = item.ID.ToString(CultureInfo.InvariantCulture);
				if (list.HasExternalDataSource)
				{
					text = item["BdcIdentity"] as string;
				}
				urlAction = urlAction.Replace("{ItemId}", text);
				urlAction = urlAction.Replace("{ItemUrl}", item.Url);
				string text2 = text;
				if (!string.IsNullOrEmpty(item.RecurrenceID))
				{
					text2 = item.RecurrenceID;
				}
				urlAction = urlAction.Replace("{RecurrenceId}", text2);
			}
			if (web != null)
			{
				urlAction = urlAction.Replace("{SiteUrl}", web.Url);
			}
			if (list != null)
			{
				urlAction = urlAction.Replace("{ListId}", list.ID.ToString("B"));
				if (list.RootFolder != null)
				{
					urlAction = urlAction.Replace("{ListUrlDir}", SPResourcePath.GetDecodedUrlOrDefault(list.RootFolder.Path));
				}
			}
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null && httpContext.Request != null && !bClientRender)
			{
				string rawUrl = httpContext.Request.RawUrl;
				Uri contextUri = SPAlternateUrl.ContextUri;
				if (!string.IsNullOrEmpty(rawUrl) && null != contextUri)
				{
					string text3;
					if (!SPUtility.StsStartsWith(rawUrl, "/"))
					{
						text3 = contextUri.GetLeftPart(UriPartial.Authority) + "/" + rawUrl;
					}
					else
					{
						text3 = contextUri.GetLeftPart(UriPartial.Authority) + rawUrl;
					}
					text3 = DeltaPage.RemoveDeltaQueryParameters(text3);
					urlAction = urlAction.Replace("{Source}", SPHttpUtility.UrlKeyValueEncode(text3));
				}
			}
			urlAction = SPUtility.GetServerRelativeUrlFromPrefixedUrl(urlAction);
			return urlAction;
		}

		// Token: 0x0600C49B RID: 50331 RVA: 0x004F5E94 File Offset: 0x004F4094
		internal void BuildToolbarButtonControl(TemplateControl tctlParent, SPWeb web, SPList list, SPListItem item, PAGETYPE pgtype, out Control newButtonControl, out bool isaCustomButtonControl)
		{
			newButtonControl = null;
			isaCustomButtonControl = false;
			bool flag = !string.IsNullOrEmpty(this.ControlSrc) || !string.IsNullOrEmpty(this.ControlAssembly) || !string.IsNullOrEmpty(this.ControlClass);
			if (flag)
			{
				if (!this.ValidControlAttributes())
				{
					string text = string.Format(CultureInfo.InvariantCulture, "CustomAction: Failed to build custom Toolbar button due to incorrectly specified Control attributes.  Feature '{0}' (id: {1}) control '{2}'.  ControlSrc \"{3}\", ControlAssembly \"{4}\", ControlClass \"{5}\".", new object[]
					{
						base.FeatureDefinition.DisplayName,
						base.FeatureDefinition.Id,
						base.Id,
						this.ControlSrc,
						this.ControlAssembly,
						this.ControlClass
					});
					ULS.SendTraceTag(926246452U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", new object[] { text });
					return;
				}
				try
				{
					newButtonControl = this.BuildCustomControl(tctlParent);
					isaCustomButtonControl = true;
					return;
				}
				catch (Exception ex)
				{
					string @string = SPResource.GetString("FailedToCreateCustomControlForMenu", new object[]
					{
						base.Id,
						base.FeatureDefinition.DisplayName,
						base.FeatureDefinition.Id,
						this.ControlSrc,
						this.ControlAssembly,
						this.ControlClass,
						ex.ToString()
					});
					ULS.SendTraceTag(943221111U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", new object[] { @string });
					return;
				}
			}
			SPLinkButton splinkButton;
			if (pgtype == PAGETYPE.PAGE_DISPLAYFORM || pgtype == PAGETYPE.PAGE_EDITFORM || pgtype == PAGETYPE.PAGE_NEWFORM)
			{
				splinkButton = new FormButton();
			}
			else
			{
				splinkButton = new SPLinkButton();
				splinkButton.HoverCellActiveCssClass = "ms-buttonactivehover";
				splinkButton.HoverCellInActiveCssClass = "ms-buttoninactivehover";
			}
			string title = this.Title;
			string description = this.Description;
			if (title != null)
			{
				splinkButton.Text = title;
			}
			if (description != null)
			{
				splinkButton.ToolTip = description;
			}
			if (this.ImageUrl != null)
			{
				splinkButton.ImageUrl = this.GetServerRelativeImageUrlForWebListItem(web, list, item);
			}
			if (this.UrlAction != null)
			{
				if (SPUtilityInternal.StsStartsWith(this.UrlAction, "javascript:"))
				{
					splinkButton.OnClientClick = SPCustomActionElement.ReplaceUrlTokens(this.UrlAction, web, list, item, false);
				}
				else
				{
					splinkButton.NavigateUrl = this.GetServerRelativeUrlActionForWebListItem(web, list, item);
				}
			}
			newButtonControl = splinkButton;
		}

		// Token: 0x0600C49C RID: 50332 RVA: 0x004F60F0 File Offset: 0x004F42F0
		internal Control BuildCustomControl(TemplateControl tctlParent)
		{
			return SPControlElement.BuildCustomControl(tctlParent, this.ControlAssembly, this.ControlClass, this.ControlSrc, base.XmlDefinition, base.FeatureDefinition, base.Id);
		}

		// Token: 0x0600C49D RID: 50333 RVA: 0x004F612C File Offset: 0x004F432C
		internal static string RenderECBItemsAsHtml(SPWeb web, SPList list)
		{
			string text = string.Empty;
			SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
			List<SPCustomActionElement> list2 = availableProvider.QueryForECBItems(web, list, false);
			if (list2.Count > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				SPSite site = web.Site;
				if (list == null)
				{
					stringBuilder.Append("<div id=\"ECBItems\" style=\"display:none\" height=\"0\" width=\"0\">");
				}
				else
				{
					string text2 = list.ID.ToString("B").ToLowerInvariant();
					string text3 = string.Format(CultureInfo.InvariantCulture, "<div id=\"ECBItems_{0}\" style=\"display:none\" height=\"0\" width=\"0\">", new object[] { text2 });
					stringBuilder.Append(text3);
				}
				int num = 0;
				foreach (SPCustomActionElement spcustomActionElement in list2)
				{
					if (list is SPDocumentLibrary || (!(spcustomActionElement.RegistrationType == "FileType") && !(spcustomActionElement.RegistrationType == "ProgId")))
					{
						if (list != null && list.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary && (!string.IsNullOrEmpty(spcustomActionElement.ScriptSrc) || !string.IsNullOrEmpty(spcustomActionElement.ScriptBlock)))
						{
							num++;
						}
						stringBuilder.Append("<div><div>");
						stringBuilder.Append(SPHttpUtility.HtmlEncode(spcustomActionElement.Title));
						stringBuilder.Append("</div><div>");
						string text4 = SPUtility.UrlFromPrefixedUrlCore(spcustomActionElement.ImageUrl, SPResourcePath.GetDecodedUrlOrDefault(web.ServerRelativePath), SPResourcePath.GetDecodedUrlOrDefault(site.ServerRelativePath));
						text4 = SPHttpUtility.HtmlUrlAttributeEncode(text4);
						stringBuilder.Append(text4);
						stringBuilder.Append("</div><div>");
						string text5 = SPUtility.UrlFromPrefixedUrlCore(spcustomActionElement.UrlAction, SPResourcePath.GetDecodedUrlOrDefault(web.ServerRelativePath), SPResourcePath.GetDecodedUrlOrDefault(site.ServerRelativePath));
						text5 = SPHttpUtility.HtmlEncode(text5);
						stringBuilder.Append(text5);
						string text6;
						string text7;
						SPCustomActionElement.GetRightsHexPair(spcustomActionElement.RequireSiteAdministrator, (ulong)spcustomActionElement.Rights, out text6, out text7);
						Guid? guid = null;
						stringBuilder.Append("</div><div>");
						stringBuilder.Append(text6);
						stringBuilder.Append("</div><div>");
						stringBuilder.Append(text7);
						stringBuilder.Append("</div><div>");
						stringBuilder.Append(SPHttpUtility.HtmlEncode(spcustomActionElement.RegistrationType));
						stringBuilder.Append("</div><div>");
						stringBuilder.Append(SPHttpUtility.HtmlEncode(spcustomActionElement.RegistrationId));
						stringBuilder.Append("</div><div>");
						stringBuilder.Append(Convert.ToString(spcustomActionElement.Sequence, CultureInfo.InvariantCulture));
						stringBuilder.Append("</div><div>");
						stringBuilder.Append(SPHttpUtility.HtmlEncode(Convert.ToString((guid == null) ? "" : guid.Value.ToString("D", CultureInfo.InvariantCulture).ToLower(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture)));
						stringBuilder.Append("</div></div>");
					}
				}
				stringBuilder.Append("</div>");
				text = stringBuilder.ToString();
				if (num > 0)
				{
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					dictionary.Add("CustomAction with JSLink Count", num);
					SPReliabilityMonitorBase.WriteUsageTag(9027787U, "OneDrive custom script count", null, default(Guid), dictionary, null);
				}
			}
			return text;
		}

		// Token: 0x0600C49E RID: 50334 RVA: 0x004F6478 File Offset: 0x004F4678
		internal static string ConvertToMenuItems(List<SPCustomActionElement> lstca)
		{
			string text = "<table>";
			foreach (SPCustomActionElement spcustomActionElement in lstca)
			{
				text += "<tr>";
				text += "<td>";
				text = text + "<img src=\"" + spcustomActionElement.ImageUrl + "\">";
				text += "</td>";
				text += "<td>";
				text += SPHttpUtility.HtmlEncode(spcustomActionElement.Title);
				text += "</td>";
				text += "</tr>";
			}
			text += "</table>";
			return text;
		}

		// Token: 0x0600C49F RID: 50335 RVA: 0x004F6548 File Offset: 0x004F4748
		internal static void GetRightsHexPair(bool requireSiteAdministrator, ulong rights, out string high, out string low)
		{
			if (!requireSiteAdministrator)
			{
				SPUtility.ConvertULongToInt32HexPair(rights, out high, out low);
				return;
			}
			SPUtility.ConvertULongToInt32HexPair(9223372036854775807UL, out high, out low);
		}

		// Token: 0x0600C4A0 RID: 50336 RVA: 0x004F6568 File Offset: 0x004F4768
		internal static void AddCustomToolbarButtons(SPWeb web, SPList list, SPListItem item, SPContext renderContext, PAGETYPE pgtype, Microsoft.SharePoint.WebControls.ToolBar toolbarControl, global::System.Web.UI.WebControls.WebParts.WebPart webPart, Page page)
		{
			List<SPCustomActionElement> list2 = SPCustomActionElement.QueryForToolbarButtons(web, list, item, pgtype);
			foreach (SPCustomActionElement spcustomActionElement in list2)
			{
				Control control = null;
				bool flag = false;
				if (!spcustomActionElement.Location.StartsWith("CommandUI.Ribbon", StringComparison.Ordinal))
				{
					spcustomActionElement.BuildToolbarButtonControl(toolbarControl, web, list, item, pgtype, out control, out flag);
					if (control != null)
					{
						toolbarControl.Buttons.Controls.Add(control);
						if (!flag)
						{
							spcustomActionElement.RegisterWithRibbon(web, list, item, renderContext, webPart, page, pgtype);
						}
					}
				}
				else
				{
					spcustomActionElement.RegisterWithRibbon(web, list, item, renderContext, webPart, page, pgtype);
				}
			}
		}

		// Token: 0x0600C4A1 RID: 50337 RVA: 0x004F6620 File Offset: 0x004F4820
		internal void RegisterWithRibbon(SPWeb web, SPList list, SPListItem item, SPContext renderContext, global::System.Web.UI.WebControls.WebParts.WebPart webPart, Page page, PAGETYPE pageType)
		{
			SPView spview = null;
			bool flag = true;
			string text = null;
			if (web == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1668167027U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "web", typeof(ArgumentNullException));
			}
			if (renderContext == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(1668167028U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "renderContext", typeof(ArgumentNullException));
			}
			if (3 >= web.UIVersion)
			{
				return;
			}
			SPRibbon current = SPRibbon.GetCurrent(page);
			if (current == null || !current.CommandUIVisible)
			{
				return;
			}
			if (PAGETYPE.PAGE_VIEW == pageType)
			{
				SPViewContext viewContext = renderContext.ViewContext;
				if (viewContext != null)
				{
					spview = viewContext.View;
				}
				if (viewContext == null || spview == null)
				{
					return;
				}
				if (string.Compare("ShowToolbar", spview.ToolbarType, StringComparison.OrdinalIgnoreCase) == 0)
				{
					flag = false;
				}
			}
			else if (webPart != null)
			{
				ListFormWebPart listFormWebPart = webPart as ListFormWebPart;
				if (listFormWebPart != null && listFormWebPart.ShowToolbarWithRibbon)
				{
					flag = false;
				}
			}
			if (webPart != null)
			{
				if (webPart is IListWebPart && (PAGETYPE.PAGE_DISPLAYFORM == pageType || PAGETYPE.PAGE_EDITFORM == pageType || PAGETYPE.PAGE_NEWFORM == pageType))
				{
					text = null;
				}
				else
				{
					text = SPWebPartManager.GetDomObjectID(webPart);
				}
			}
			this.RegisterCommandUIWithRibbon(web, list, item, current, text, flag);
		}

		// Token: 0x0600C4A2 RID: 50338 RVA: 0x004F6720 File Offset: 0x004F4920
		internal static List<SPCustomActionElement> QueryForToolbarButtons(SPWeb web, SPList list, SPListItem item, PAGETYPE pgtype)
		{
			new List<SPCustomActionElement>();
			SPSite site = web.Site;
			SPWebApplication webApplication = site.WebApplication;
			SPWebService contentService = SPWebService.ContentService;
			List<SPFeatureDefinition> list2 = new List<SPFeatureDefinition>();
			SPFeature.AddFeatureIdsToList(web.LanguageCulture, web.Site.CompatibilityLevel, contentService.Features, typeof(SPCustomActionElement), ref list2);
			SPFeature.AddFeatureIdsToList(web.LanguageCulture, web.Site.CompatibilityLevel, webApplication.Features, typeof(SPCustomActionElement), ref list2);
			SPFeature.AddFeatureIdsToList(web.LanguageCulture, web.Site.CompatibilityLevel, site.Features, typeof(SPCustomActionElement), ref list2);
			SPFeature.AddFeatureIdsToList(web.LanguageCulture, web.Site.CompatibilityLevel, web.Features, typeof(SPCustomActionElement), ref list2);
			string text = null;
			string text2 = null;
			switch (pgtype)
			{
			case PAGETYPE.PAGE_VIEW:
				text = "ViewToolbar";
				text2 = "CommandUI.Ribbon.ListView";
				break;
			case PAGETYPE.PAGE_DISPLAYFORM:
				text = "DisplayFormToolbar";
				text2 = "CommandUI.Ribbon.DisplayForm";
				break;
			case PAGETYPE.PAGE_EDITFORM:
				text = "EditFormToolbar";
				text2 = "CommandUI.Ribbon.EditForm";
				break;
			case PAGETYPE.PAGE_NEWFORM:
				text = "NewFormToolbar";
				text2 = "CommandUI.Ribbon.NewForm";
				break;
			}
			List<Dictionary<string, string>> list3 = new List<Dictionary<string, string>>();
			string text3 = ((int)list.BaseTemplate).ToString(CultureInfo.InvariantCulture);
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			list3.Add(dictionary);
			dictionary.Add("RegistrationType", "List");
			dictionary.Add("RegistrationId", text3);
			if (item != null)
			{
				SPFile file = item.File;
				if (file != null)
				{
					if (!string.IsNullOrEmpty(file.Name))
					{
						string text4 = Path.GetExtension(file.Name);
						if (!string.IsNullOrEmpty(text4) && text4.StartsWith("."))
						{
							text4 = text4.Substring(1);
						}
						Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
						list3.Add(dictionary2);
						dictionary2.Add("RegistrationType", "FileType");
						dictionary2.Add("RegistrationId", text4);
					}
					string text5 = (string)item["HTML_x0020_File_x0020_Type"];
					if (!string.IsNullOrEmpty(text5))
					{
						Dictionary<string, string> dictionary3 = new Dictionary<string, string>();
						list3.Add(dictionary3);
						dictionary3.Add("RegistrationType", "ProgId");
						dictionary3.Add("RegistrationId", text5);
					}
				}
				if (item.ParentList.AllowContentTypes && item.ContentTypeId != SPContentTypeId.Empty)
				{
					string text6 = item.ContentTypeId.ToString();
					Dictionary<string, string> dictionary4 = new Dictionary<string, string>();
					list3.Add(dictionary4);
					dictionary4.Add("RegistrationType", "ContentType");
					dictionary4.Add("RegistrationId", text6);
				}
			}
			else if (list.AllowContentTypes)
			{
				foreach (object obj in list.ContentTypes)
				{
					SPContentType spcontentType = (SPContentType)obj;
					Dictionary<string, string> dictionary5 = new Dictionary<string, string>();
					string text7 = spcontentType.Id.ToString();
					list3.Add(dictionary5);
					dictionary5.Add("RegistrationType", "ContentType");
					dictionary5.Add("RegistrationId", text7);
				}
			}
			if (list.HasListScopedUserCustomActions)
			{
				list3.Add(new Dictionary<string, string>
				{
					{ "RegistrationType", "List" },
					{ "RegistrationId", list.InternalName }
				});
			}
			List<SPCustomActionElement> userCustomActionsFromScope = SPElementProvider.GetUserCustomActionsFromScope(site, web, list, null, Thread.CurrentThread.CurrentUICulture);
			List<SPCustomActionElement> list4 = SPElementProvider.QueryForSortedElementsJoinOR<SPCustomActionElement>(list3, list2, userCustomActionsFromScope, CultureInfo.CurrentUICulture, null, web.UIVersion);
			List<SPCustomActionElement> list5 = new List<SPCustomActionElement>();
			SPCustomActionElement.RightsAndLocationTrimCustomActions(list4, list5, web, list, item, text, text2);
			return list5;
		}

		// Token: 0x0600C4A3 RID: 50339 RVA: 0x004F6B00 File Offset: 0x004F4D00
		private static void RightsAndLocationTrimCustomActions(List<SPCustomActionElement> lstPotentialActions, List<SPCustomActionElement> lstActions, SPWeb web, SPList list, SPListItem item, string v3Location, string v4Location)
		{
			bool flag = web.CurrentUser != null && web.CurrentUser.IsSiteAuditor;
			foreach (SPCustomActionElement spcustomActionElement in lstPotentialActions)
			{
				if (!(spcustomActionElement.Location != v3Location) || !(spcustomActionElement.Location != v4Location) || !(spcustomActionElement.Location != "CommandUI.Ribbon"))
				{
					bool flag2 = flag;
					if (!flag2 && !spcustomActionElement.RequireSiteAdministrator)
					{
						SPBasePermissions rights = spcustomActionElement.Rights;
						if (item != null && !item.IsNew)
						{
							flag2 = item.DoesUserHavePermissions(rights);
						}
						else
						{
							flag2 = list.DoesUserHavePermissions(rights);
						}
					}
					if (flag2)
					{
						lstActions.Add(spcustomActionElement);
					}
				}
			}
		}

		// Token: 0x0600C4A4 RID: 50340 RVA: 0x004F6BD0 File Offset: 0x004F4DD0
		private bool ValidControlAttributes()
		{
			bool flag = true;
			if (string.IsNullOrEmpty(this.ControlAssembly) ^ string.IsNullOrEmpty(this.ControlClass))
			{
				flag = false;
			}
			else if (!string.IsNullOrEmpty(this.ControlAssembly) && !string.IsNullOrEmpty(this.ControlSrc))
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600C4A5 RID: 50341 RVA: 0x004F6C1C File Offset: 0x004F4E1C
		internal static List<SPCustomActionElement> QueryForWOPI(List<SPCustomActionElement> lstCustomActionElement)
		{
			List<SPCustomActionElement> list = new List<SPCustomActionElement>();
			foreach (SPCustomActionElement spcustomActionElement in lstCustomActionElement)
			{
				if (SPCustomActionElement.QueryForWOPI(spcustomActionElement))
				{
					list.Add(spcustomActionElement);
				}
			}
			return list;
		}

		// Token: 0x0600C4A6 RID: 50342 RVA: 0x004F6C7C File Offset: 0x004F4E7C
		private static bool QueryForWOPI(SPCustomActionElement ca)
		{
			if (ca.ShowIfWOPIProviderPresent)
			{
				return true;
			}
			string text = string.Empty;
			string text2 = string.Empty;
			SPWOPIAction spwopiaction = SPWOPIAction.View;
			if (ca.RegistrationType.Equals("FileType"))
			{
				text = ca.RegistrationId;
			}
			else
			{
				if (!ca.RegistrationType.Equals("ProgId"))
				{
					ULS.SendTraceTag(1906376U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.VerboseEx, "Custom action RegistrationType {0} cannot be recognized by WOPI", new object[] { ca.RegistrationType });
					return true;
				}
				text2 = ca.RegistrationId;
			}
			if (SPBasePermissions.EditListItems == ca.Rights)
			{
				spwopiaction = SPWOPIAction.Edit;
			}
			return !SPWOPIHost.IsWOPIEnabled(text, text2, spwopiaction, false);
		}

		// Token: 0x0400736D RID: 29549
		internal const string c_tagCustomAction = "CustomAction";

		// Token: 0x0400736E RID: 29550
		internal const string c_tagUrlAction = "UrlAction";

		// Token: 0x0400736F RID: 29551
		internal const string c_tagCommandUIHandler = "CommandUIHandler";

		// Token: 0x04007370 RID: 29552
		internal const string c_tagCommandUIHandlers = "CommandUIHandlers";

		// Token: 0x04007371 RID: 29553
		internal const string c_tagCommandUIExtension = "CommandUIExtension";

		// Token: 0x04007372 RID: 29554
		internal const string c_tagCommandUIDefinitions = "CommandUIDefinitions";

		// Token: 0x04007373 RID: 29555
		internal const string c_tagCommandUIDefinition = "CommandUIDefinition";

		// Token: 0x04007374 RID: 29556
		internal const string c_attrControlAssembly = "ControlAssembly";

		// Token: 0x04007375 RID: 29557
		internal const string c_attrControlClass = "ControlClass";

		// Token: 0x04007376 RID: 29558
		internal const string c_attrControlSrc = "ControlSrc";

		// Token: 0x04007377 RID: 29559
		internal const string c_attrDescription = "Description";

		// Token: 0x04007378 RID: 29560
		internal const string c_attrImageUrl = "ImageUrl";

		// Token: 0x04007379 RID: 29561
		internal const string c_attrScriptSrc = "ScriptSrc";

		// Token: 0x0400737A RID: 29562
		internal const string c_attrScriptBlock = "ScriptBlock";

		// Token: 0x0400737B RID: 29563
		internal const string c_attrRegistrationType = "RegistrationType";

		// Token: 0x0400737C RID: 29564
		internal const string c_attrRegistrationId = "RegistrationId";

		// Token: 0x0400737D RID: 29565
		internal const string c_attrRequiredAdmin = "RequiredAdmin";

		// Token: 0x0400737E RID: 29566
		internal const string c_attrRequireSiteAdmin = "RequireSiteAdministrator";

		// Token: 0x0400737F RID: 29567
		internal const string c_attrRequireFlight = "RequireFlight";

		// Token: 0x04007380 RID: 29568
		internal const string c_attrRights = "Rights";

		// Token: 0x04007381 RID: 29569
		internal const string c_attrSequence = "Sequence";

		// Token: 0x04007382 RID: 29570
		internal const string c_attrShowInLists = "ShowInLists";

		// Token: 0x04007383 RID: 29571
		internal const string c_attrShowInSealedContentTypes = "ShowInSealedContentTypes";

		// Token: 0x04007384 RID: 29572
		internal const string c_attrShowInReadOnlyContentTypes = "ShowInReadOnlyContentTypes";

		// Token: 0x04007385 RID: 29573
		internal const string c_attrShowIfWOPIProviderPresent = "ShowIfWOPIProviderPresent";

		// Token: 0x04007386 RID: 29574
		internal const string c_attrTitle = "Title";

		// Token: 0x04007387 RID: 29575
		internal const string c_attrUIVersion = "UIVersion";

		// Token: 0x04007388 RID: 29576
		internal const string c_attrUrl = "Url";

		// Token: 0x04007389 RID: 29577
		internal const string c_attrHostWebDialog = "HostWebDialog";

		// Token: 0x0400738A RID: 29578
		internal const string c_attrHostWebDialogWidth = "HostWebDialogWidth";

		// Token: 0x0400738B RID: 29579
		internal const string c_attrHostWebDialogHeight = "HostWebDialogHeight";

		// Token: 0x0400738C RID: 29580
		internal const string c_attrClientSideComponentId = "ClientSideComponentId";

		// Token: 0x0400738D RID: 29581
		internal const string c_attrClientSideComponentProperties = "ClientSideComponentProperties";

		// Token: 0x0400738E RID: 29582
		internal const int c_MaxSequence = 65536;

		// Token: 0x0400738F RID: 29583
		internal readonly string ListIdTokenPrefix = "$listid:";

		// Token: 0x04007390 RID: 29584
		private string m_title;

		// Token: 0x04007391 RID: 29585
		private string m_urlAction;

		// Token: 0x04007392 RID: 29586
		private static Guid s_gClientSideComponentPropertiesKillswitch = new Guid("{093BDD4A-4BFC-4AB2-8AAC-1E4828E33FF0}");
	}
}
