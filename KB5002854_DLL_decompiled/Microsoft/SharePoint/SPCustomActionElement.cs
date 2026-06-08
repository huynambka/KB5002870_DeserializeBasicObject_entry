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

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "{7295EB25-E721-42B6-AAC9-CBB6C39AFC54}", Name = "CustomActionElement", ValueObject = true)]
internal class SPCustomActionElement : SPElementDefinition, IComparable<SPCustomActionElement>
{
	internal const string c_tagCustomAction = "CustomAction";

	internal const string c_tagUrlAction = "UrlAction";

	internal const string c_tagCommandUIHandler = "CommandUIHandler";

	internal const string c_tagCommandUIHandlers = "CommandUIHandlers";

	internal const string c_tagCommandUIExtension = "CommandUIExtension";

	internal const string c_tagCommandUIDefinitions = "CommandUIDefinitions";

	internal const string c_tagCommandUIDefinition = "CommandUIDefinition";

	internal const string c_attrControlAssembly = "ControlAssembly";

	internal const string c_attrControlClass = "ControlClass";

	internal const string c_attrControlSrc = "ControlSrc";

	internal const string c_attrDescription = "Description";

	internal const string c_attrImageUrl = "ImageUrl";

	internal const string c_attrScriptSrc = "ScriptSrc";

	internal const string c_attrScriptBlock = "ScriptBlock";

	internal const string c_attrRegistrationType = "RegistrationType";

	internal const string c_attrRegistrationId = "RegistrationId";

	internal const string c_attrRequiredAdmin = "RequiredAdmin";

	internal const string c_attrRequireSiteAdmin = "RequireSiteAdministrator";

	internal const string c_attrRequireFlight = "RequireFlight";

	internal const string c_attrRights = "Rights";

	internal const string c_attrSequence = "Sequence";

	internal const string c_attrShowInLists = "ShowInLists";

	internal const string c_attrShowInSealedContentTypes = "ShowInSealedContentTypes";

	internal const string c_attrShowInReadOnlyContentTypes = "ShowInReadOnlyContentTypes";

	internal const string c_attrShowIfWOPIProviderPresent = "ShowIfWOPIProviderPresent";

	internal const string c_attrTitle = "Title";

	internal const string c_attrUIVersion = "UIVersion";

	internal const string c_attrUrl = "Url";

	internal const string c_attrHostWebDialog = "HostWebDialog";

	internal const string c_attrHostWebDialogWidth = "HostWebDialogWidth";

	internal const string c_attrHostWebDialogHeight = "HostWebDialogHeight";

	internal const string c_attrClientSideComponentId = "ClientSideComponentId";

	internal const string c_attrClientSideComponentProperties = "ClientSideComponentProperties";

	internal const int c_MaxSequence = 65536;

	internal readonly string ListIdTokenPrefix = "$listid:";

	private string m_title;

	private string m_urlAction;

	private static Guid s_gClientSideComponentPropertiesKillswitch = new Guid("{093BDD4A-4BFC-4AB2-8AAC-1E4828E33FF0}");

	public static string RootTag => "CustomAction";

	public AdminType RequiredAdmin
	{
		get
		{
			AdminType result = AdminType.Farm;
			string rootAttrVal = GetRootAttrVal("RequiredAdmin");
			if (!string.IsNullOrEmpty(rootAttrVal))
			{
				result = (AdminType)Enum.Parse(typeof(AdminType), rootAttrVal, ignoreCase: true);
			}
			return result;
		}
	}

	public string ControlSrc => GetRootAttrVal("ControlSrc");

	public string ControlAssembly => GetRootAttrVal("ControlAssembly");

	public string ControlClass => GetRootAttrVal("ControlClass");

	public string Description => GetRootAttrVal("Description");

	public bool RootWebOnly => GetRootAttrIsTrue("RootWebOnly");

	public string GroupId => GetRootAttrVal("GroupId");

	[ClientCallableProperty]
	public string ImageUrl => GetRootAttrVal("ImageUrl");

	[ClientCallableProperty]
	public string Location => GetRootAttrVal("Location");

	public string ScriptSrc => GetRootAttrVal("ScriptSrc");

	public string ScriptBlock => GetRootAttrVal("ScriptBlock");

	public string RegistrationType => GetRootAttrVal("RegistrationType");

	[ClientCallableProperty(Name = "RegistrationType")]
	internal SPUserCustomActionRegistrationType RegistrationTypeEnum
	{
		get
		{
			string registrationType = RegistrationType;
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

	[ClientCallableProperty]
	public string RegistrationId => GetRootAttrVal("RegistrationId");

	[ClientCallableProperty]
	public bool RequireSiteAdministrator => GetRootAttrIsTrue("RequireSiteAdministrator");

	public string RequireFlight => GetRootAttrVal("RequireFlight");

	public SPBasePermissions Rights => GetRootAttrAsPermissions("Rights");

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallableProperty(Name = "Rights")]
	internal SPBasePermissions_Client Rights_Client => new SPBasePermissions_Client(Rights);

	public bool ShowInReadOnlyContentTypes => GetRootAttrIsTrue("ShowInReadOnlyContentTypes");

	public bool ShowInLists => !GetRootAttrIsFalse("ShowInLists");

	public bool ShowInSealedContentTypes => GetRootAttrIsTrue("ShowInSealedContentTypes");

	public bool ShowIfWOPIProviderPresent => !GetRootAttrIsFalse("ShowIfWOPIProviderPresent");

	[ClientCallableProperty(SetProperty = false)]
	public string Title
	{
		get
		{
			if (!string.IsNullOrEmpty(m_title))
			{
				return m_title;
			}
			return GetRootAttrVal("Title");
		}
		internal set
		{
			m_title = value;
		}
	}

	public override string UIVersion => GetRootAttrVal("UIVersion");

	public int Sequence => GetRootAttrAsInt32("Sequence", 65536);

	public int MenuGroupId => GetRootAttrAsInt32("MenuGroupId", int.MaxValue);

	[ClientCallableProperty(SetProperty = false)]
	public string UrlAction
	{
		get
		{
			if (!string.IsNullOrEmpty(m_urlAction))
			{
				return m_urlAction;
			}
			string xpath = SPFeatureDefinition.WssPrefix + "UrlAction";
			XmlNode xmlNode = base.XmlDefinition.SelectSingleNode(xpath, base.NamespaceManager);
			if (xmlNode == null)
			{
				return null;
			}
			return SPUtility.XmlGetAttrVal(xmlNode, "Url");
		}
		internal set
		{
			m_urlAction = value;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	internal string EnabledScript { get; set; }

	[ClientCallableProperty]
	public string CommandUIExtension
	{
		get
		{
			string xpath = "wss:CommandUIExtension";
			return base.XmlDefinition.SelectSingleNode(xpath, base.NamespaceManager)?.OuterXml;
		}
	}

	internal string ServerRelativeUrlAction => ServerRelativeUrlFromTokenizedUrl(UrlAction, SPContext.Current.Web, SPContext.Current.List, SPContext.Current.Item as SPListItem);

	internal string ServerRelativeImageUrl => ServerRelativeUrlFromTokenizedUrl(ImageUrl, SPContext.Current.Web, SPContext.Current.List, SPContext.Current.Item as SPListItem);

	[ClientCallableProperty(SetProperty = false, IsBeta = true)]
	internal Guid ClientSideComponentId
	{
		get
		{
			string rootAttrVal = GetRootAttrVal("ClientSideComponentId");
			if (!string.IsNullOrWhiteSpace(rootAttrVal))
			{
				Guid result = Guid.Empty;
				if (Guid.TryParse(rootAttrVal, out result))
				{
					return result;
				}
			}
			return Guid.Empty;
		}
	}

	[ClientCallableProperty(SetProperty = false, IsBeta = true)]
	internal string ClientSideComponentProperties
	{
		get
		{
			if (!SPKillSwitch.IsActivated(s_gClientSideComponentPropertiesKillswitch, "3/15/2017", "ClientSideComponentPropertiesKillswitch"))
			{
				return GetRootAttrVal("ClientSideComponentProperties") ?? "";
			}
			return "";
		}
	}

	private string GetServerRelativeImageUrlForWebListItem(SPWeb web, SPList list, SPListItem listItem)
	{
		return ServerRelativeUrlFromTokenizedUrl(ImageUrl, web, list, listItem);
	}

	private string GetServerRelativeUrlActionForWebListItem(SPWeb web, SPList list, SPListItem listItem)
	{
		return ServerRelativeUrlFromTokenizedUrl(UrlAction, web, list, listItem);
	}

	int IComparable<SPCustomActionElement>.CompareTo(SPCustomActionElement caOtherElement)
	{
		int sequence = caOtherElement.Sequence;
		return Sequence - sequence;
	}

	internal static string ServerRelativeUrlFromTokenizedUrl(string sTokenizedUrl, SPWeb web, SPList list, SPListItem listItem, bool bClientRender = false)
	{
		string text = ReplaceUrlTokens(sTokenizedUrl, web, list, listItem, bClientRender);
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

	internal void RegisterCommandUIWithRibbon(SPWeb web, SPList list, SPListItem item, SPRibbon ribbon, string webPartId, bool showInRibbonIfV3CustomAction)
	{
		XmlDocument xmlDocument = null;
		string id = base.Id;
		string commandUIExtension = CommandUIExtension;
		if (!string.IsNullOrEmpty(commandUIExtension) && Location.StartsWith("CommandUI.Ribbon", StringComparison.Ordinal))
		{
			xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(commandUIExtension)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlNodeList xmlNodeList = xmlDocument.SelectNodes("//@Image16by16");
			foreach (XmlAttribute item2 in xmlNodeList)
			{
				item2.Value = ServerRelativeUrlFromTokenizedUrl(item2.Value, web, list, item);
			}
			XmlNodeList xmlNodeList2 = xmlDocument.SelectNodes("//@Image32by32");
			foreach (XmlAttribute item3 in xmlNodeList2)
			{
				item3.Value = ServerRelativeUrlFromTokenizedUrl(item3.Value, web, list, item);
			}
			ribbon.RegisterCommandUIExtension(web, list, item, shouldTokenize: true, webPartId, id, xmlDocument);
		}
		else if (!Location.StartsWith("CommandUI.Ribbon", StringComparison.Ordinal) && showInRibbonIfV3CustomAction)
		{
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
			string format = "<CommandUIExtension xmlns=\"http://schemas.microsoft.com/sharepoint/\"><CommandUIDefinitions><CommandUIDefinition Location=\"{0}\"> <Button Id=\"{1}\" Alt=\"{2}\" Sequence=\"{3}\" Command=\"{4}\" Image16by16=\"" + text + "\" Image16by16Top=\"" + (flag ? "-19" : "-32") + "\" Image16by16Left=\"" + (flag ? "-249" : "-176") + "\" Image32by32=\"" + text2 + "\" Image32by32Top=\"" + (flag ? "-409" : "-128") + "\" Image32by32Left=\"" + (flag ? "-137" : "-320") + "\" LabelText=\"{5}\" Description=\"{6}\" TemplateAlias=\"o1\"/></CommandUIDefinition></CommandUIDefinitions><CommandUIHandlers> <CommandUIHandler Command=\"{7}\"" + text3 + " CommandAction=\"{8}\"/></CommandUIHandlers></CommandUIExtension>";
			string rootAttrVal = GetRootAttrVal("Sequence");
			string text4 = SPHttpUtility.XmlValueEncode(Title);
			string text5 = SPHttpUtility.XmlValueEncode(Description);
			string text6 = (string.IsNullOrEmpty(text5) ? text4 : text5);
			string text7 = ribbon.GetCommandIdFromV3CommandUIExtensionId(id);
			if (text7 == null)
			{
				text7 = Guid.NewGuid().ToString("B");
			}
			string urlAction = UrlAction;
			urlAction = (string.IsNullOrEmpty(urlAction) ? "" : ((!urlAction.StartsWith("javascript:", StringComparison.Ordinal)) ? ServerRelativeUrlFromTokenizedUrl(urlAction, web, list, item) : ReplaceUrlTokens(urlAction, web, list, item)));
			urlAction = SPHttpUtility.XmlValueEncode(urlAction);
			string s = string.Format(CultureInfo.InvariantCulture, format, "Ribbon.CustomCommands.Commands.Controls._children", text7, string.IsNullOrEmpty(text6) ? "" : text6, string.IsNullOrEmpty(rootAttrVal) ? "" : rootAttrVal, text7, string.IsNullOrEmpty(text4) ? "" : text4, string.IsNullOrEmpty(text5) ? "" : text5, text7, urlAction);
			xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(s)))
			{
				xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader2);
			}
			ribbon.RegisterV3CommandUIExtension(id, text7, xmlDocument);
		}
	}

	internal override void ElementActivated(SPFeaturePropertyCollection props, SPSqlCommand sqlcmdAppendOnly, SPWebApplication webapp, SPSite site, SPWeb webNull, bool fForce)
	{
	}

	internal static void UpdateCustomActionsTable(SPFeature feature, SPSite site, SPWeb web, CultureInfo cultureInfo, bool fForce)
	{
		if (feature.FeatureDefinitionScope != SPFeatureDefinitionScope.Site && feature.FeatureDefinitionScope != SPFeatureDefinitionScope.Web)
		{
			return;
		}
		Verify.ArgumentNotNullTag(2154703u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, site, "site");
		DeleteCustomActionsForFeature(feature, site, web, fForce);
		if (!(null != feature.Definition))
		{
			return;
		}
		SPElementDefinitionCollection elementDefinitions = feature.Definition.GetElementDefinitions(cultureInfo);
		foreach (SPElementDefinition item in (IEnumerable)elementDefinitions)
		{
			if (item is SPCustomActionElement sPCustomActionElement)
			{
				try
				{
					sPCustomActionElement.AddCustomActionToDatabase(site, web);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2154704u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.High, "{0}", string.Format(CultureInfo.InvariantCulture, "The element{0} of type '{1}' for feature '{2}' (id: {3}) threw an exception during activation: {4}", (sPCustomActionElement.Id != null) ? (" '" + sPCustomActionElement.Id + "'") : null, sPCustomActionElement.ElementType, feature.Definition.DisplayName, feature.Definition.Id, ex.Message));
					feature.HandleProvisioningException(ex, fForce);
				}
			}
		}
	}

	internal static void DeleteCustomActionsForFeature(SPFeature feature, SPSite site, SPWeb web, bool fForce)
	{
		Verify.ArgumentNotNullTag(2154705u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, site, "site");
		if (feature.FeatureDefinitionScope != SPFeatureDefinitionScope.Site && feature.FeatureDefinitionScope != SPFeatureDefinitionScope.Web)
		{
			return;
		}
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_DeleteCustomActionsForFeature(site.ID, web?.ID ?? Guid.Empty, feature.DefinitionId, (int)feature.SolutionLevel, web?.ID ?? site.RootWeb.ID);
		try
		{
			SqlSession sqlSession = site.SqlSession;
			sqlSession.ExecuteNonQuery(sPSqlCommand);
			if (sPSqlCommand.ReturnValue != 0)
			{
				string output = "Can not delete SPUserCustomActions that belongs to FeatureId =" + feature.DefinitionId.ToString("B");
				ULS.SendTraceTag(2154706u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, output);
				SPUtility.ThrowSPExceptionWithTraceTag(2154707u, ULSCat.msoulscat_WSS_General, "SPUserCustomActionFailedToDelete", feature.DefinitionId.ToString("B"), sPSqlCommand.ReturnValue);
			}
		}
		catch (Exception ex)
		{
			string text = ((null != feature.Definition) ? feature.Definition.DisplayName : SPResource.GetString("Unknown"));
			ULSCat msoulscat_WSS_General = ULSCat.msoulscat_WSS_General;
			object[] array = new object[1];
			object[] array2 = new object[5] { "UserCustomAction", null, null, null, null };
			_ = feature.DefinitionId;
			array2[1] = string.Concat(" '", feature.DefinitionId, "'");
			array2[2] = text;
			array2[3] = feature.DefinitionId;
			array2[4] = ex.ToString();
			array[0] = SPResource.GetString("FailedDeactivationForCTElement", array2);
			ULS.SendTraceTag(2154708u, msoulscat_WSS_General, ULSTraceLevel.High, "{0}", array);
			if (!fForce)
			{
				throw;
			}
		}
	}

	private void AddCustomActionToDatabase(SPSite site, SPWeb webNull)
	{
		if (string.Compare(Location, "ScriptLink", StringComparison.OrdinalIgnoreCase) == 0 && (!string.IsNullOrEmpty(RegistrationId) || !string.IsNullOrEmpty(CommandUIExtension) || !string.IsNullOrEmpty(RegistrationId) || (!string.IsNullOrEmpty(RegistrationType) && string.Compare(RegistrationType, "None", StringComparison.OrdinalIgnoreCase) != 0)))
		{
			SPUtility.ThrowSPExceptionWithTraceTag(1714974056u, ULSCat.msoulscat_WSS_General, "InvalidCustomActionUseOfScriptLink");
		}
		if (base.FeatureDefinition.FeatureDefinitionScope != SPFeatureDefinitionScope.Site && base.FeatureDefinition.FeatureDefinitionScope != SPFeatureDefinitionScope.Web)
		{
			return;
		}
		Validate();
		SPWeb webBasedOnScope = GetWebBasedOnScope(site, webNull);
		if (RootWebOnly && !webBasedOnScope.IsRootWeb)
		{
			ULS.SendTraceTag(1718513713u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Custom Action {0} in Feature '{1}' was not activated because current web is not the root web.", base.Id, base.FeatureDefinition.Id.ToString("B"));
			return;
		}
		string registrationType = RegistrationType;
		string registrationId = RegistrationId;
		string rootAttrVal = GetRootAttrVal("FeatureId");
		SPUserCustomAction sPUserCustomAction = null;
		Guid newCustomActionId = Guid.NewGuid();
		string empty = string.Empty;
		if (!string.IsNullOrEmpty(registrationType) && string.Compare(registrationType, "list", StringComparison.OrdinalIgnoreCase) == 0)
		{
			if (string.IsNullOrEmpty(registrationId))
			{
				empty = SPResource.GetString("ImportUserCustomAction_EmptyRegId");
				ULS.SendTraceTag(963262836u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, empty);
				throw new InvalidOperationException(empty);
			}
			string urlFromListIdToken = GetUrlFromListIdToken(registrationId);
			Guid guid;
			if (!string.IsNullOrEmpty(urlFromListIdToken))
			{
				SPResourcePath serverRelativeUrlFromUrl = webBasedOnScope.GetServerRelativeUrlFromUrl(SPResourcePath.FromLegacyUrl(urlFromListIdToken), includeQueryString: true, canonicalizeUrl: false);
				SPList list = webBasedOnScope.GetList(serverRelativeUrlFromUrl);
				if (list == null)
				{
					empty = string.Format(webBasedOnScope.Locale, SPResource.GetString("ImportUserCustomAction_ListToken"), new object[1] { urlFromListIdToken });
					ULS.SendTraceTag(963262837u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, empty);
					throw new InvalidOperationException(empty);
				}
				if (list.UserCustomActions == null)
				{
					empty = SPResource.GetString("ImportUserCustomAction_ListCustomAction");
					ULS.SendTraceTag(963262838u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, empty);
					throw new InvalidOperationException(empty);
				}
				sPUserCustomAction = list.UserCustomActions.Add(newCustomActionId, base.XmlDefinition.OuterXml, base.FeatureDefinition.Version.ToString(), performFixUp: true);
			}
			else if (SPUtility.TryParseGuid(registrationId, out guid))
			{
				try
				{
					SPList byId = webBasedOnScope.Lists.GetById(guid);
					if (byId == null)
					{
						empty = string.Format(webBasedOnScope.Locale, SPResource.GetString("ImportUserCustomAction_GUID"), new object[1] { registrationId });
						ULS.SendTraceTag(963262839u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, empty);
						throw new InvalidOperationException(empty);
					}
					if (byId.UserCustomActions == null)
					{
						empty = SPResource.GetString("ImportUserCustomAction_ListCustomAction");
						ULS.SendTraceTag(963262840u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "regid is a GUID: " + empty);
						throw new InvalidOperationException(empty);
					}
					sPUserCustomAction = byId.UserCustomActions.Add(newCustomActionId, base.XmlDefinition.OuterXml, base.FeatureDefinition.Version.ToString(), performFixUp: true);
				}
				catch (Exception ex)
				{
					empty = string.Format(webBasedOnScope.Locale, SPResource.GetString("ImportUserCustomAction_CatchError"), new object[1] { registrationId });
					ULS.SendTraceTag(963262841u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, empty + ", exception=" + ex.ToString());
					throw new InvalidOperationException(empty, ex);
				}
			}
		}
		if (sPUserCustomAction == null)
		{
			switch (base.FeatureDefinition.Scope)
			{
			case SPFeatureScope.Web:
				sPUserCustomAction = webBasedOnScope.UserCustomActions.Add(newCustomActionId, base.XmlDefinition.OuterXml, base.FeatureDefinition.Version.ToString(), performFixUp: false);
				break;
			case SPFeatureScope.Site:
				if (webBasedOnScope.IsRootWeb)
				{
					sPUserCustomAction = site.UserCustomActions.Add(newCustomActionId, base.XmlDefinition.OuterXml, base.FeatureDefinition.Version.ToString(), performFixUp: false);
					break;
				}
				empty = SPResource.GetString("ImportUserCustomAction_SiteScope");
				ULS.SendTraceTag(963273009u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, empty);
				break;
			default:
				empty = string.Format(webBasedOnScope.Locale, SPResource.GetString("ImportUserCustomAction_RegType"), new object[1] { registrationType });
				ULS.SendTraceTag(963273010u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, empty);
				throw new InvalidOperationException(empty);
			}
		}
		if (sPUserCustomAction != null)
		{
			if (base.FeatureDefinition.SPFeatureDefinitionContext is SPWebFeatureDefinitionContext sPWebFeatureDefinitionContext)
			{
				sPUserCustomAction.FeatureId = base.FeatureDefinition.FeatureId;
				sPUserCustomAction.SolutionId = sPWebFeatureDefinitionContext.SolutionId;
				sPUserCustomAction.SolutionWebId = sPWebFeatureDefinitionContext.SolutionWebId;
				sPUserCustomAction.SolutionLevel = sPWebFeatureDefinitionContext.SolutionLevel;
			}
			else if (string.IsNullOrEmpty(rootAttrVal))
			{
				sPUserCustomAction.FeatureId = base.FeatureDefinition.FeatureId;
			}
			if (base.FeatureDefinition.SPFeatureDefinitionContext is SPUserCodeFeatureDefinitionContext { AppInstanceId: var appInstanceId } && appInstanceId.HasValue)
			{
				sPUserCustomAction.AppInstanceId = appInstanceId.Value;
			}
			sPUserCustomAction.Update();
			return;
		}
		empty = SPResource.GetString("ImportUserCustomAction_WebCustomAction");
		ULS.SendTraceTag(963273012u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "can not add customaction " + empty);
		throw new InvalidOperationException(empty);
	}

	private string GetUrlFromListIdToken(string listUrl)
	{
		if (listUrl.IndexOf(ListIdTokenPrefix, StringComparison.OrdinalIgnoreCase) < 0)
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

	private SPWeb GetWebBasedOnScope(SPSite site, SPWeb web)
	{
		if (site == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(963273013u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "site", typeof(ArgumentNullException));
		}
		if (SPFeatureScope.Site == base.FeatureDefinition.Scope)
		{
			return site.RootWeb;
		}
		if (SPFeatureScope.Web == base.FeatureDefinition.Scope)
		{
			if (web == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(963273014u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "web", typeof(ArgumentNullException));
			}
			return web;
		}
		string name = base.XmlDefinition.Name;
		string text = base.FeatureDefinition.Scope.ToString();
		ULS.SendTraceTag(963273015u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Element with type '{0}' occurring in Feature '{1}' (id '{2}'), manifest '{3}' has invalid scope '{4}'.", name, base.FeatureDefinition.DisplayName, base.FeatureDefinition.Id, base.ElementManifest.FeatureRelativePath, text);
		throw new InvalidOperationException(SPResource.GetString("InvalidFeatureElementScope", name, text));
	}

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
			string newValue = text;
			if (!string.IsNullOrEmpty(item.RecurrenceID))
			{
				newValue = item.RecurrenceID;
			}
			urlAction = urlAction.Replace("{RecurrenceId}", newValue);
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
		HttpContext current = HttpContext.Current;
		if (current != null && current.Request != null && !bClientRender)
		{
			string rawUrl = current.Request.RawUrl;
			Uri contextUri = SPAlternateUrl.ContextUri;
			if (!string.IsNullOrEmpty(rawUrl) && null != contextUri)
			{
				string text2 = null;
				text2 = (SPUtility.StsStartsWith(rawUrl, "/") ? (contextUri.GetLeftPart(UriPartial.Authority) + rawUrl) : (contextUri.GetLeftPart(UriPartial.Authority) + "/" + rawUrl));
				text2 = DeltaPage.RemoveDeltaQueryParameters(text2);
				urlAction = urlAction.Replace("{Source}", SPHttpUtility.UrlKeyValueEncode(text2));
			}
		}
		urlAction = SPUtility.GetServerRelativeUrlFromPrefixedUrl(urlAction);
		return urlAction;
	}

	internal void BuildToolbarButtonControl(TemplateControl tctlParent, SPWeb web, SPList list, SPListItem item, PAGETYPE pgtype, out Control newButtonControl, out bool isaCustomButtonControl)
	{
		newButtonControl = null;
		isaCustomButtonControl = false;
		if (!string.IsNullOrEmpty(ControlSrc) || !string.IsNullOrEmpty(ControlAssembly) || !string.IsNullOrEmpty(ControlClass))
		{
			if (!ValidControlAttributes())
			{
				string text = string.Format(CultureInfo.InvariantCulture, "CustomAction: Failed to build custom Toolbar button due to incorrectly specified Control attributes.  Feature '{0}' (id: {1}) control '{2}'.  ControlSrc \"{3}\", ControlAssembly \"{4}\", ControlClass \"{5}\".", base.FeatureDefinition.DisplayName, base.FeatureDefinition.Id, base.Id, ControlSrc, ControlAssembly, ControlClass);
				ULS.SendTraceTag(926246452u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", text);
				return;
			}
			try
			{
				newButtonControl = BuildCustomControl(tctlParent);
				isaCustomButtonControl = true;
				return;
			}
			catch (Exception ex)
			{
				string text2 = SPResource.GetString("FailedToCreateCustomControlForMenu", base.Id, base.FeatureDefinition.DisplayName, base.FeatureDefinition.Id, ControlSrc, ControlAssembly, ControlClass, ex.ToString());
				ULS.SendTraceTag(943221111u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}", text2);
				return;
			}
		}
		SPLinkButton sPLinkButton;
		if (pgtype == PAGETYPE.PAGE_DISPLAYFORM || pgtype == PAGETYPE.PAGE_EDITFORM || pgtype == PAGETYPE.PAGE_NEWFORM)
		{
			sPLinkButton = new FormButton();
		}
		else
		{
			sPLinkButton = new SPLinkButton();
			sPLinkButton.HoverCellActiveCssClass = "ms-buttonactivehover";
			sPLinkButton.HoverCellInActiveCssClass = "ms-buttoninactivehover";
		}
		string title = Title;
		string description = Description;
		if (title != null)
		{
			sPLinkButton.Text = title;
		}
		if (description != null)
		{
			sPLinkButton.ToolTip = description;
		}
		if (ImageUrl != null)
		{
			sPLinkButton.ImageUrl = GetServerRelativeImageUrlForWebListItem(web, list, item);
		}
		if (UrlAction != null)
		{
			if (SPUtilityInternal.StsStartsWith(UrlAction, "javascript:"))
			{
				sPLinkButton.OnClientClick = ReplaceUrlTokens(UrlAction, web, list, item);
			}
			else
			{
				sPLinkButton.NavigateUrl = GetServerRelativeUrlActionForWebListItem(web, list, item);
			}
		}
		newButtonControl = sPLinkButton;
	}

	internal Control BuildCustomControl(TemplateControl tctlParent)
	{
		return SPControlElement.BuildCustomControl(tctlParent, ControlAssembly, ControlClass, ControlSrc, base.XmlDefinition, base.FeatureDefinition, base.Id);
	}

	internal static string RenderECBItemsAsHtml(SPWeb web, SPList list)
	{
		string result = string.Empty;
		SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
		List<SPCustomActionElement> list2 = availableProvider.QueryForECBItems(web, list);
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
				string text = list.ID.ToString("B").ToLowerInvariant();
				string value = string.Format(CultureInfo.InvariantCulture, "<div id=\"ECBItems_{0}\" style=\"display:none\" height=\"0\" width=\"0\">", new object[1] { text });
				stringBuilder.Append(value);
			}
			int num = 0;
			foreach (SPCustomActionElement item in list2)
			{
				if (list is SPDocumentLibrary || (!(item.RegistrationType == "FileType") && !(item.RegistrationType == "ProgId")))
				{
					if (list != null && list.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary && (!string.IsNullOrEmpty(item.ScriptSrc) || !string.IsNullOrEmpty(item.ScriptBlock)))
					{
						num++;
					}
					stringBuilder.Append("<div><div>");
					stringBuilder.Append(SPHttpUtility.HtmlEncode(item.Title));
					stringBuilder.Append("</div><div>");
					string urlAttributeToEncode = SPUtility.UrlFromPrefixedUrlCore(item.ImageUrl, SPResourcePath.GetDecodedUrlOrDefault(web.ServerRelativePath), SPResourcePath.GetDecodedUrlOrDefault(site.ServerRelativePath));
					urlAttributeToEncode = SPHttpUtility.HtmlUrlAttributeEncode(urlAttributeToEncode);
					stringBuilder.Append(urlAttributeToEncode);
					stringBuilder.Append("</div><div>");
					string valueToEncode = SPUtility.UrlFromPrefixedUrlCore(item.UrlAction, SPResourcePath.GetDecodedUrlOrDefault(web.ServerRelativePath), SPResourcePath.GetDecodedUrlOrDefault(site.ServerRelativePath));
					valueToEncode = SPHttpUtility.HtmlEncode(valueToEncode);
					stringBuilder.Append(valueToEncode);
					GetRightsHexPair(item.RequireSiteAdministrator, (ulong)item.Rights, out var high, out var low);
					Guid? guid = null;
					stringBuilder.Append("</div><div>");
					stringBuilder.Append(high);
					stringBuilder.Append("</div><div>");
					stringBuilder.Append(low);
					stringBuilder.Append("</div><div>");
					stringBuilder.Append(SPHttpUtility.HtmlEncode(item.RegistrationType));
					stringBuilder.Append("</div><div>");
					stringBuilder.Append(SPHttpUtility.HtmlEncode(item.RegistrationId));
					stringBuilder.Append("</div><div>");
					stringBuilder.Append(Convert.ToString(item.Sequence, CultureInfo.InvariantCulture));
					stringBuilder.Append("</div><div>");
					stringBuilder.Append(SPHttpUtility.HtmlEncode(Convert.ToString((!guid.HasValue) ? "" : guid.Value.ToString("D", CultureInfo.InvariantCulture).ToLower(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture)));
					stringBuilder.Append("</div></div>");
				}
			}
			stringBuilder.Append("</div>");
			result = stringBuilder.ToString();
			if (num > 0)
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("CustomAction with JSLink Count", num);
				SPReliabilityMonitorBase.WriteUsageTag(9027787u, "OneDrive custom script count", null, default(Guid), dictionary);
			}
		}
		return result;
	}

	internal static string ConvertToMenuItems(List<SPCustomActionElement> lstca)
	{
		string text = "<table>";
		foreach (SPCustomActionElement item in lstca)
		{
			text += "<tr>";
			text += "<td>";
			text = text + "<img src=\"" + item.ImageUrl + "\">";
			text += "</td>";
			text += "<td>";
			text += SPHttpUtility.HtmlEncode(item.Title);
			text += "</td>";
			text += "</tr>";
		}
		return text + "</table>";
	}

	internal static void GetRightsHexPair(bool requireSiteAdministrator, ulong rights, out string high, out string low)
	{
		if (!requireSiteAdministrator)
		{
			SPUtility.ConvertULongToInt32HexPair(rights, out high, out low);
		}
		else
		{
			SPUtility.ConvertULongToInt32HexPair(9223372036854775807uL, out high, out low);
		}
	}

	internal static void AddCustomToolbarButtons(SPWeb web, SPList list, SPListItem item, SPContext renderContext, PAGETYPE pgtype, Microsoft.SharePoint.WebControls.ToolBar toolbarControl, System.Web.UI.WebControls.WebParts.WebPart webPart, Page page)
	{
		List<SPCustomActionElement> list2 = QueryForToolbarButtons(web, list, item, pgtype);
		foreach (SPCustomActionElement item2 in list2)
		{
			Control newButtonControl = null;
			bool isaCustomButtonControl = false;
			if (!item2.Location.StartsWith("CommandUI.Ribbon", StringComparison.Ordinal))
			{
				item2.BuildToolbarButtonControl(toolbarControl, web, list, item, pgtype, out newButtonControl, out isaCustomButtonControl);
				if (newButtonControl != null)
				{
					toolbarControl.Buttons.Controls.Add(newButtonControl);
					if (!isaCustomButtonControl)
					{
						item2.RegisterWithRibbon(web, list, item, renderContext, webPart, page, pgtype);
					}
				}
			}
			else
			{
				item2.RegisterWithRibbon(web, list, item, renderContext, webPart, page, pgtype);
			}
		}
	}

	internal void RegisterWithRibbon(SPWeb web, SPList list, SPListItem item, SPContext renderContext, System.Web.UI.WebControls.WebParts.WebPart webPart, Page page, PAGETYPE pageType)
	{
		SPViewContext sPViewContext = null;
		SPView sPView = null;
		bool showInRibbonIfV3CustomAction = true;
		string webPartId = null;
		if (web == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1668167027u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "web", typeof(ArgumentNullException));
		}
		if (renderContext == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(1668167028u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "renderContext", typeof(ArgumentNullException));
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
			sPViewContext = renderContext.ViewContext;
			if (sPViewContext != null)
			{
				sPView = sPViewContext.View;
			}
			if (sPViewContext == null || sPView == null)
			{
				return;
			}
			if (string.Compare("ShowToolbar", sPView.ToolbarType, StringComparison.OrdinalIgnoreCase) == 0)
			{
				showInRibbonIfV3CustomAction = false;
			}
		}
		else if (webPart != null && webPart is ListFormWebPart { ShowToolbarWithRibbon: not false })
		{
			showInRibbonIfV3CustomAction = false;
		}
		if (webPart != null)
		{
			webPartId = ((!(webPart is IListWebPart) || (PAGETYPE.PAGE_DISPLAYFORM != pageType && PAGETYPE.PAGE_EDITFORM != pageType && PAGETYPE.PAGE_NEWFORM != pageType)) ? SPWebPartManager.GetDomObjectID(webPart) : null);
		}
		RegisterCommandUIWithRibbon(web, list, item, current, webPartId, showInRibbonIfV3CustomAction);
	}

	internal static List<SPCustomActionElement> QueryForToolbarButtons(SPWeb web, SPList list, SPListItem item, PAGETYPE pgtype)
	{
		new List<SPCustomActionElement>();
		SPSite site = web.Site;
		SPWebApplication webApplication = site.WebApplication;
		SPWebService contentService = SPWebService.ContentService;
		List<SPFeatureDefinition> lstfeatdefs = new List<SPFeatureDefinition>();
		SPFeature.AddFeatureIdsToList(web.LanguageCulture, web.Site.CompatibilityLevel, contentService.Features, typeof(SPCustomActionElement), ref lstfeatdefs);
		SPFeature.AddFeatureIdsToList(web.LanguageCulture, web.Site.CompatibilityLevel, webApplication.Features, typeof(SPCustomActionElement), ref lstfeatdefs);
		SPFeature.AddFeatureIdsToList(web.LanguageCulture, web.Site.CompatibilityLevel, site.Features, typeof(SPCustomActionElement), ref lstfeatdefs);
		SPFeature.AddFeatureIdsToList(web.LanguageCulture, web.Site.CompatibilityLevel, web.Features, typeof(SPCustomActionElement), ref lstfeatdefs);
		string v3Location = null;
		string v4Location = null;
		switch (pgtype)
		{
		case PAGETYPE.PAGE_DISPLAYFORM:
			v3Location = "DisplayFormToolbar";
			v4Location = "CommandUI.Ribbon.DisplayForm";
			break;
		case PAGETYPE.PAGE_EDITFORM:
			v3Location = "EditFormToolbar";
			v4Location = "CommandUI.Ribbon.EditForm";
			break;
		case PAGETYPE.PAGE_NEWFORM:
			v3Location = "NewFormToolbar";
			v4Location = "CommandUI.Ribbon.NewForm";
			break;
		case PAGETYPE.PAGE_VIEW:
			v3Location = "ViewToolbar";
			v4Location = "CommandUI.Ribbon.ListView";
			break;
		}
		List<Dictionary<string, string>> list2 = new List<Dictionary<string, string>>();
		string value = ((int)list.BaseTemplate).ToString(CultureInfo.InvariantCulture);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		list2.Add(dictionary);
		dictionary.Add("RegistrationType", "List");
		dictionary.Add("RegistrationId", value);
		if (item != null)
		{
			SPFile file = item.File;
			if (file != null)
			{
				if (!string.IsNullOrEmpty(file.Name))
				{
					string text = Path.GetExtension(file.Name);
					if (!string.IsNullOrEmpty(text) && text.StartsWith("."))
					{
						text = text.Substring(1);
					}
					Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
					list2.Add(dictionary2);
					dictionary2.Add("RegistrationType", "FileType");
					dictionary2.Add("RegistrationId", text);
				}
				string value2 = (string)item["HTML_x0020_File_x0020_Type"];
				if (!string.IsNullOrEmpty(value2))
				{
					Dictionary<string, string> dictionary3 = new Dictionary<string, string>();
					list2.Add(dictionary3);
					dictionary3.Add("RegistrationType", "ProgId");
					dictionary3.Add("RegistrationId", value2);
				}
			}
			if (item.ParentList.AllowContentTypes && item.ContentTypeId != SPContentTypeId.Empty)
			{
				string value3 = item.ContentTypeId.ToString();
				Dictionary<string, string> dictionary4 = new Dictionary<string, string>();
				list2.Add(dictionary4);
				dictionary4.Add("RegistrationType", "ContentType");
				dictionary4.Add("RegistrationId", value3);
			}
		}
		else if (list.AllowContentTypes)
		{
			foreach (SPContentType contentType in list.ContentTypes)
			{
				Dictionary<string, string> dictionary5 = new Dictionary<string, string>();
				string value4 = contentType.Id.ToString();
				list2.Add(dictionary5);
				dictionary5.Add("RegistrationType", "ContentType");
				dictionary5.Add("RegistrationId", value4);
			}
		}
		if (list.HasListScopedUserCustomActions)
		{
			Dictionary<string, string> dictionary6 = new Dictionary<string, string>();
			dictionary6.Add("RegistrationType", "List");
			dictionary6.Add("RegistrationId", list.InternalName);
			list2.Add(dictionary6);
		}
		List<SPCustomActionElement> userCustomActionsFromScope = SPElementProvider.GetUserCustomActionsFromScope(site, web, list, null, Thread.CurrentThread.CurrentUICulture);
		List<SPCustomActionElement> lstPotentialActions = SPElementProvider.QueryForSortedElementsJoinOR(list2, lstfeatdefs, userCustomActionsFromScope, CultureInfo.CurrentUICulture, null, web.UIVersion);
		List<SPCustomActionElement> list3 = new List<SPCustomActionElement>();
		RightsAndLocationTrimCustomActions(lstPotentialActions, list3, web, list, item, v3Location, v4Location);
		return list3;
	}

	private static void RightsAndLocationTrimCustomActions(List<SPCustomActionElement> lstPotentialActions, List<SPCustomActionElement> lstActions, SPWeb web, SPList list, SPListItem item, string v3Location, string v4Location)
	{
		bool flag = web.CurrentUser != null && web.CurrentUser.IsSiteAuditor;
		foreach (SPCustomActionElement lstPotentialAction in lstPotentialActions)
		{
			if (!(lstPotentialAction.Location != v3Location) || !(lstPotentialAction.Location != v4Location) || !(lstPotentialAction.Location != "CommandUI.Ribbon"))
			{
				bool flag2 = flag;
				if (!flag2 && !lstPotentialAction.RequireSiteAdministrator)
				{
					SPBasePermissions rights = lstPotentialAction.Rights;
					flag2 = ((item == null || item.IsNew) ? list.DoesUserHavePermissions(rights) : item.DoesUserHavePermissions(rights));
				}
				if (flag2)
				{
					lstActions.Add(lstPotentialAction);
				}
			}
		}
	}

	private bool ValidControlAttributes()
	{
		bool result = true;
		if (string.IsNullOrEmpty(ControlAssembly) ^ string.IsNullOrEmpty(ControlClass))
		{
			result = false;
		}
		else if (!string.IsNullOrEmpty(ControlAssembly) && !string.IsNullOrEmpty(ControlSrc))
		{
			result = false;
		}
		return result;
	}

	internal static List<SPCustomActionElement> QueryForWOPI(List<SPCustomActionElement> lstCustomActionElement)
	{
		List<SPCustomActionElement> list = new List<SPCustomActionElement>();
		foreach (SPCustomActionElement item in lstCustomActionElement)
		{
			if (QueryForWOPI(item))
			{
				list.Add(item);
			}
		}
		return list;
	}

	private static bool QueryForWOPI(SPCustomActionElement ca)
	{
		if (ca.ShowIfWOPIProviderPresent)
		{
			return true;
		}
		string extension = string.Empty;
		string progId = string.Empty;
		SPWOPIAction spWopiAction = SPWOPIAction.View;
		if (ca.RegistrationType.Equals("FileType"))
		{
			extension = ca.RegistrationId;
		}
		else
		{
			if (!ca.RegistrationType.Equals("ProgId"))
			{
				ULS.SendTraceTag(1906376u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.VerboseEx, "Custom action RegistrationType {0} cannot be recognized by WOPI", ca.RegistrationType);
				return true;
			}
			progId = ca.RegistrationId;
		}
		if (SPBasePermissions.EditListItems == ca.Rights)
		{
			spWopiAction = SPWOPIAction.Edit;
		}
		if (SPWOPIHost.IsWOPIEnabled(extension, progId, spWopiAction))
		{
			return false;
		}
		return true;
	}
}
