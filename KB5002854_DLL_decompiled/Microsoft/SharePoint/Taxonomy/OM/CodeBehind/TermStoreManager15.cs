using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.GlobalEnums;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Taxonomy.WebServices;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Taxonomy.OM.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class TermStoreManager15 : LayoutsPageBase
{
	internal class AlsoMemOfListColumns
	{
		internal const string Name = "Name";

		internal const string Description = "Description";

		internal const string ParentTerm = "ParentTerm";

		internal const string Source = "Source";

		internal const string TermSetId = "TermSetId";

		private AlsoMemOfListColumns()
		{
		}
	}

	internal const char UrlTSIdSeperator = '|';

	internal const char ItemSeperator = '|';

	internal const char SubItemSeperator = ';';

	internal const char PropertyItemSeperator = '|';

	internal const char PropertySubItemSeperator = ';';

	internal const string TermStoreChanged = "Term store changed";

	internal const string InvalidTermStoreId = "Invalid term store ID";

	internal const string SaveConflict = "Save conflict";

	internal const string MembershipSeperator = ";|;";

	internal const string PeoplePickerSeperator = "&&";

	private const string InternetExplorer = "IE";

	private const int ChangeBitIndex = 0;

	private const int LcidIndex = 1;

	private const int LabelCountIndex = 2;

	private const int DefaultLabelIndex = 3;

	private const int OtherLabelsIndex = 4;

	private const short LabelsUnchanged = 0;

	private const short DefaultLabelChanged = 1;

	private const short OtherLabelsChanged = 16;

	private const short DescriptionChanged = 256;

	protected HtmlGenericControl ServerTestPanel;

	protected TreeControl TermStoreTree;

	protected Panel showAllTermSetsPanel;

	protected HyperLink showAllTermSetsLink;

	protected MenuTemplate rootECBMenu;

	protected MenuTemplate groupECBMenu;

	protected MenuTemplate groupNoDeleteECBMenu;

	protected MenuTemplate termSetECBMenu;

	protected MenuTemplate termECBMenu;

	protected MenuTemplate leafTermECBMenu;

	protected MenuTemplate keywordECBMenu;

	protected MenuTemplate hashtagECBMenu;

	protected PeopleEditor adminPicker;

	protected DropDownList sharedAppSelector;

	protected TextBox groupName;

	protected HtmlTextArea groupDescription;

	protected PeopleEditor groupMgrPicker;

	protected PeopleEditor contributorPicker;

	protected HtmlTextArea siteCollectionUrlList;

	protected CheckBox termAvailableForTaggingCheckBox;

	protected HtmlTextArea termDescription;

	protected TextBox termDefaultLabel;

	protected HtmlGenericControl termLabelsList;

	protected TextBox termsetName;

	protected HtmlTextArea termsetDescription;

	protected PeopleEditor ownerPicker;

	protected TextBox termsetContact;

	protected PeopleEditor stakeholderPicker;

	protected RadioButton termsetPolicyClosed;

	protected RadioButton termsetPolicyOpen;

	protected CheckBox termsetAvailableForTaggingCheckBox;

	protected CheckBox termSetUseForSiteNavigationCheckBox;

	protected CheckBox termSetUseForFacetedNavigationCheckBox;

	private List<TermSetRoleMapping> termSetRoleMap;

	protected CheckBox keywordAvailableForTaggingCheckBox;

	protected Button submitProperties;

	protected HiddenField selectedTaxItemType;

	protected HiddenField selectedTaxItemGuid;

	protected HiddenField selectedTermSetGuid;

	protected HiddenField selectedTaxItemName;

	protected HiddenField selectedItemModifiedTime;

	protected HiddenField workingLanguage;

	protected HiddenField sourceTermGuid;

	protected HiddenField otherSubmitData;

	protected HiddenField errorMessage;

	protected HiddenField sharedAppId;

	protected HiddenField customSortData;

	protected HiddenField customProperties;

	protected HiddenField localCustomProperties;

	protected HiddenField hideFacetedNavigationTab;

	protected UpdatePanel submitPanel;

	protected TaxonomyWebTaggingControl keywordControl;

	protected HiddenField initialFocusNode;

	protected string importTermSetUrl;

	private Guid sspId = Guid.Empty;

	private static char[] siteCollectionUrlDelimiters = new char[1] { '\n' };

	private string functionGetTermSetId = "function getTermSetId()\r\n              {\r\n                return '";

	private string functionGetWebId = "function getWebId()\r\n              {\r\n                return '";

	private string functionGetListId = "function getListId()\r\n              {\r\n                return '";

	private string functionGetKeywordControlId = "function getKeywordControlId()\r\n            {\r\n                return '";

	private string functionIsRTL = "function isRTL()\r\n            {\r\n                return ";

	private string functionTrimPeoplePicker = "function trimPeoplePicker(text)\r\n            {\r\n                if (text != null) return text.replace(String.fromCharCode(160),'').replace(/[\\s ]/ig, '');\r\n                else return '';\r\n            }";

	private string functionEnd = "';\r\n              }";

	private readonly string scriptKey = "tsmtJavaScript";

	private static Guid unauthorizedGuid = new Guid("00000000-0000-0000-0000-000000000001");

	private Guid listId = Guid.Empty;

	private Guid webId = Guid.Empty;

	private Guid SSPId
	{
		get
		{
			return sspId;
		}
		set
		{
			sspId = value;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TaxonomyTermStoreImprovedPeoplePicker))
		{
			adminPicker.SelectionSet = "User,SecGroup";
			((EntityEditor)adminPicker).PreferContentEditableDiv = true;
			groupMgrPicker.SelectionSet = "User,SecGroup";
			((EntityEditor)groupMgrPicker).PreferContentEditableDiv = true;
			contributorPicker.SelectionSet = "User,SecGroup";
			((EntityEditor)contributorPicker).PreferContentEditableDiv = true;
		}
		if (((UnsecuredLayoutsPageBase)this).Web.WebTemplateId == 3)
		{
			adminPicker.ForceClaims = true;
			groupMgrPicker.ForceClaims = true;
			contributorPicker.ForceClaims = true;
			ownerPicker.ForceClaims = true;
			stakeholderPicker.ForceClaims = true;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Invalid comparison between Unknown and I4
		IncomingRequestQosEvent val = new IncomingRequestQosEvent(NullableEnum.op_Implicit((Enum)SPOperationId.SPOTenantAdmin_V1_TermStoreOnLoad), NullableEnum.op_Implicit((Enum)null), NullableEnum.op_Implicit((Enum)SPComponentId.SPOTenantAdmin), NullableEnum.op_Implicit((Enum)SPFeatureId.SPOTenantAdmin_V1), NullableEnum.op_Implicit((Enum)null), NullableEnum.op_Implicit((Enum)null), false, (string)null, default(Guid), default(Guid));
		((QosEventBase)val).SetResult((QosErrorType)0, (string)null, 0, (string)null);
		SPLogger.LogEvent(val, SPLogLevel.Information, "OnLoad", "d:\\dbs\\el\\zlt\\dev\\osrv\\Taxonomy\\OM\\CodeBehind\\termstoremanager.aspx.cs", 247);
		SPUserEngagement.WriteLog("Taxonomy_TermStoreManagerPageLoad", (Dictionary<string, object>)null);
		ULS.SendTraceTag(825505894u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "TermStoreManager.OnLoad");
		SPFeature val2 = SPContext.Current.Site.Features[FeatureIds.Taxonomy];
		if (val2 == null && !(SPContext.Current.Site.WebApplication is SPAdministrationWebApplication))
		{
			throw new InvalidOperationException(Resources.GetString("ErrorFeatureNotActivated"));
		}
		Guid guid = Guid.Empty;
		if (SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "SiteUrlAndTermSetId") != null)
		{
			string[] array = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "SiteUrlAndTermSetId").Split('|');
			if (array.Length == 3)
			{
				try
				{
					webId = new Guid(array[0]);
					if (!string.IsNullOrEmpty(array[1]))
					{
						listId = new Guid(array[1]);
					}
					guid = new Guid(array[2]);
				}
				catch (FormatException)
				{
				}
			}
		}
		if (!((Page)this).Request.Browser.Browser.StartsWith("IE", StringComparison.OrdinalIgnoreCase))
		{
			((Page)this).Response.Cache.SetNoStore();
		}
		if ((int)SPContext.Current.Site.AdministrationSiteType == 1)
		{
			EnsureFrameOptionsHeader(HttpContext.Current);
		}
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "sp.js", false);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "ScriptResources.resx", false, true);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "TreeControl.js", false);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "TermStoreManager.js", false);
		importTermSetUrl = SPUtility.GetServerRelativeUrlFromPrefixedUrl("~sitecollection" + CommonUtilities.LayoutsVersionUrl + CultureInfo.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture) + "/ImportTermSet.csv");
		if (!SPPageContentManager.IsClientScriptBlockRegistered(((Control)(object)this).Page, scriptKey))
		{
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), scriptKey, GetJavaScript(guid));
		}
		((LayoutsPageBase)this).OnLoad(e);
		if (((Page)this).Request.Browser.Browser.StartsWith("IE", StringComparison.OrdinalIgnoreCase))
		{
			submitProperties.UseSubmitBehavior = true;
		}
		else
		{
			submitProperties.UseSubmitBehavior = false;
		}
		if (!((Page)this).IsPostBack)
		{
			HookupEventHandlers();
			string text = "\r\n                \tif (FV4UI() == false)\r\n                    {\r\n                        var titleArea = document.getElementById('onetidPageTitleAreaFrame');\r\n                        if (titleArea != null)\r\n                            titleArea.className='ms-pagetitleareaframe';\r\n                    }\r\n                    ";
			SPPageContentManager.RegisterStartupScript((Page)(object)this, typeof(TermStoreManager15), "AddV3TitleStyle", text);
		}
		BindToSharedApplication();
		keywordControl.SSPList = SSPId.ToString();
		keywordControl.IsMulti = false;
		keywordControl.IsAddTerms = false;
		keywordControl.IsIgnoreFormatting = true;
		keywordControl.IsIncludeDeprecated = true;
		keywordControl.IsIncludeTermSetName = true;
		keywordControl.IsIncludeUnavailable = true;
		keywordControl.IsSpanTermSets = true;
		keywordControl.IsSpanTermStores = false;
		keywordControl.IsIncludePathData = true;
		keywordControl.IsDisplayPickerButton = false;
		if (SSPId == Guid.Empty)
		{
			keywordControl.IsSpanTermStores = true;
			keywordControl.Enabled = false;
		}
		else if (guid != Guid.Empty)
		{
			keywordControl.IsSpanTermSets = false;
			keywordControl.TermSetList = guid.ToString();
			showAllTermSetsPanel.Visible = true;
			showAllTermSetsLink.NavigateUrl = string.Concat(((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl, "/", SPUtility.ContextLayoutsFolder, "/termstoremanager.aspx?SiteUrlAndTermSetId=", webId, "|", listId, "|", Guid.Empty);
		}
		else
		{
			keywordControl.TermSetList = Guid.Empty.ToString();
		}
		keywordControl.WebServiceUrl = new Uri(SPContext.Current.Web.Url + "/_vti_bin/TaxonomyInternalService.json");
		keywordControl.SSPList = SSPId.ToString();
		termSetRoleMap = new List<TermSetRoleMapping>();
		termSetRoleMap.Add(new TermSetRoleMapping("_Sys_Nav_IsNavigationTermSet", termSetUseForSiteNavigationCheckBox));
		if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SearchPublicSitesFeatures))
		{
			hideFacetedNavigationTab.Value = "true";
		}
		else
		{
			termSetRoleMap.Add(new TermSetRoleMapping("_Sys_Facet_IsFacetedTermSet", termSetUseForFacetedNavigationCheckBox));
		}
	}

	private static void EnsureFrameOptionsHeader(HttpContext context)
	{
		if (context != null && context.Items != null && !context.Items.Contains("FrameOptionsHeaderSet"))
		{
			context.Response.AddHeader("X-FRAME-OPTIONS", "SAMEORIGIN");
			context.Items.Add("FrameOptionsHeaderSet", string.Empty);
		}
	}

	private void BindToSharedApplication()
	{
		using DisposableTaxonomySessionWrapper disposableTaxonomySessionWrapper = TaxonomyInternalService.GetTaxonomySession(SPContext.Current.Site, webId, listId, resetCache: false);
		TaxonomySession session = disposableTaxonomySessionWrapper.Session;
		string text = null;
		sharedAppId.Value = string.Empty;
		try
		{
			Guid? guid = SPRequestParameterUtility.TryGetValue<Guid?>(((Page)this).Request, "tsid");
			if (guid.HasValue)
			{
				SSPId = guid.Value;
				if (SSPId == Guid.Empty || SSPId == unauthorizedGuid)
				{
					sharedAppId.Value = SSPId.ToString();
				}
			}
			else
			{
				SSPId = Guid.Empty;
			}
			sharedAppSelector.Items.Clear();
			Guid guid2 = Guid.Empty;
			if (SPRequestParameterUtility.HasParameter(((Page)this).Request, "SiteUrlAndTermSetId"))
			{
				if (session.DefaultSiteCollectionTermStore != null)
				{
					guid2 = session.DefaultSiteCollectionTermStore.Id;
				}
			}
			else if (session.DefaultKeywordsTermStore != null)
			{
				guid2 = session.DefaultKeywordsTermStore.Id;
			}
			if (session.TermStores != null && session.TermStores.Count > 0)
			{
				foreach (TermStore termStore in session.TermStores)
				{
					sharedAppSelector.Items.Add(new ListItem(termStore.Name, termStore.Id.ToString("N")));
					if (SSPId == termStore.Id)
					{
						sharedAppId.Value = SSPId.ToString("N");
						sharedAppSelector.SelectedValue = sharedAppId.Value;
					}
					else if (termStore.Id == guid2)
					{
						text = termStore.Id.ToString("N");
					}
				}
				if (string.IsNullOrEmpty(sharedAppId.Value) || (session.OfflineTermStoreNames.Count == 0 && (sharedAppId.Value == Guid.Empty.ToString() || sharedAppId.Value == unauthorizedGuid.ToString())))
				{
					if (string.IsNullOrEmpty(text))
					{
						text = session.TermStores[0].Id.ToString("N");
					}
					sharedAppSelector.SelectedValue = text;
					sharedAppId.Value = text;
					SSPId = new Guid(sharedAppId.Value);
				}
			}
			EvaluateOfflineTermStores(session);
		}
		catch (FormatException)
		{
			ULS.SendTraceTag(1647719988u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "The Service Application or Service Proxy for this Term Store is currently not available.");
			return;
		}
		if (session.TermStores.Count == 0 && session.OfflineTermStoreNames.Count == 0 && SPContext.Current.Site.WebApplication.IsAdministrationWebApplication)
		{
			SetError("no connection");
		}
	}

	private void EvaluateOfflineTermStores(TaxonomySession session)
	{
		StringEnumerator enumerator = session.OfflineTermStoreNames.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				Guid empty = Guid.Empty;
				if (session.UnauthorizedTermStoreNames.Contains(current))
				{
					empty = unauthorizedGuid;
				}
				sharedAppSelector.Items.Add(new ListItem(current, empty.ToString()));
				if (sharedAppId.Value == empty.ToString())
				{
					sharedAppSelector.SelectedValue = sharedAppId.Value;
					SSPId = empty;
				}
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
	}

	protected override void CreateChildControls()
	{
		keywordControl.WidthCss = "tmt-displang";
		((UnsecuredLayoutsPageBase)this).CreateChildControls();
	}

	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		TaxonomyContext current = TaxonomyContext.Current;
		if (current.Term != null)
		{
			Term term = current.Term;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(term.Id.ToString());
			while (term.Parent != null)
			{
				term = term.Parent;
				stringBuilder.Insert(0, '|');
				stringBuilder.Insert(0, term.Id.ToString());
			}
			stringBuilder.Insert(0, '|');
			stringBuilder.Insert(0, term.TermSet.Id.ToString());
			stringBuilder.Insert(0, '|');
			stringBuilder.Insert(0, term.ParentGroup.Id.ToString());
			initialFocusNode.Value = stringBuilder.ToString();
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		if (string.IsNullOrEmpty(errorMessage.Value))
		{
			UpdatePropertyPanel();
		}
		((UnsecuredLayoutsPageBase)this).Render(writer);
	}

	protected void SubmitProperties_Click(object sender, EventArgs e)
	{
		ULS.SendTraceTag(1673226u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "TermStoreManager.SubmitProperties_Click");
		if (!ValidateFormDigest())
		{
			return;
		}
		submitProperties.Enabled = false;
		TreeNodeType type = TreeNodeType.MinRange;
		if (!TryGetSelectedItemType(out type))
		{
			return;
		}
		try
		{
			switch (type)
			{
			case TreeNodeType.Group:
			case TreeNodeType.GroupNoDelete:
			case TreeNodeType.SystemGroup:
				SaveGroupProperties();
				return;
			case TreeNodeType.Root:
				SaveRootProperties();
				return;
			case TreeNodeType.TermSet:
			case TreeNodeType.KeywordSet:
			case TreeNodeType.OrphanSet:
			case TreeNodeType.CustomDictionarySet:
				SaveTermSetProperties();
				return;
			case TreeNodeType.Term:
				SaveTermProperties();
				return;
			case TreeNodeType.Orphan:
				SaveOrphanProperties();
				return;
			case TreeNodeType.Keyword:
				SaveKeywordProperties();
				return;
			}
			ULS.SendTraceTag(825505895u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Data corruption from the client for hiddenfield 'selectedTaxItemType': {0}.", selectedTaxItemType.Value);
			SetError(Resources.GetString("TSMTDataCorruption"));
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(20813701u, ULSCat.msoulscat_OSRV_Taxonomy, ex, "Exception while saving properties.");
			SetError(TaxonomyInternalService.HandleException(ex));
		}
	}

	private bool ValidateFormDigest()
	{
		//IL_0011: Expected O, but got Unknown
		bool flag = false;
		string text = string.Empty;
		try
		{
			flag = SPUtility.ValidateFormDigest();
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			text = ((Exception)(object)ex2).Message;
		}
		if (!flag)
		{
			if (string.IsNullOrEmpty(text))
			{
				text = Resources.GetString("TSMTDataCorruption");
			}
			SetError(text);
		}
		return flag;
	}

	private void HookupEventHandlers()
	{
		submitProperties.Click += SubmitProperties_Click;
	}

	private void UpdatePropertyPanel()
	{
		using DisposableTaxonomySessionWrapper disposableTaxonomySessionWrapper = TaxonomyInternalService.GetTaxonomySession(SPContext.Current.Site, webId, listId, resetCache: true);
		TaxonomySession session = disposableTaxonomySessionWrapper.Session;
		if (((Page)this).IsPostBack || !(SSPId != Guid.Empty))
		{
			return;
		}
		try
		{
			TermStore termStore = GetTermStore(session, SSPId);
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TaxonomyTermStoreImprovedPeoplePicker))
			{
				if (termStore.DoesUserHavePermissions(TaxonomyRights.AddManageTermStorePermissions))
				{
					otherSubmitData.Value = CreateEntitiesXml(termStore.TermStoreAdministrators, (EntityEditor)(object)adminPicker);
				}
				else
				{
					otherSubmitData.Value = string.Empty;
				}
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (termStore.DoesUserHavePermissions(TaxonomyRights.AddManageTermStorePermissions))
				{
					SPAcl<TaxonomyRights> termStoreAdministrators = termStore.TermStoreAdministrators;
					foreach (SPAce<TaxonomyRights> item in termStoreAdministrators)
					{
						if (stringBuilder.Length != 0)
						{
							stringBuilder.Append(";");
						}
						stringBuilder.Append(item.PrincipalName);
					}
				}
				otherSubmitData.Value = stringBuilder.ToString();
			}
			((EntityEditor)ownerPicker).MultiSelect = false;
		}
		catch (TermStoreOperationException ex)
		{
			SetError(ex.Message);
		}
	}

	private bool TryGetSelectedItemGuids(out Guid termId, out Guid termSetId)
	{
		bool result = false;
		termId = Guid.Empty;
		termSetId = Guid.Empty;
		if (selectedTaxItemGuid != null && !string.IsNullOrEmpty(selectedTaxItemGuid.Value) && selectedTermSetGuid != null && !string.IsNullOrEmpty(selectedTermSetGuid.Value))
		{
			try
			{
				termId = new Guid(selectedTaxItemGuid.Value);
				termSetId = new Guid(selectedTermSetGuid.Value);
				if (!(termId != Guid.Empty) || !(termSetId != Guid.Empty))
				{
					throw new ArgumentNullException("termId");
				}
				result = true;
			}
			catch (FormatException)
			{
				ULS.SendTraceTag(1664365110u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Try to get termId:{0} and termSetId:{1} contains invalid data.", selectedTaxItemType.Value, selectedTermSetGuid.Value);
			}
			catch (OverflowException)
			{
				ULS.SendTraceTag(1664365111u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Try to get termId:{0} and termSetId:{1} contains invalid data.", selectedTaxItemType.Value, selectedTermSetGuid.Value);
			}
			catch (ArgumentNullException)
			{
				ULS.SendTraceTag(1664365112u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Try to get termId:{0} and termSetId:{1} contains invalid data.", selectedTaxItemType.Value, selectedTermSetGuid.Value);
			}
		}
		return result;
	}

	private bool TryGetSelectedItemGuid(out Guid termId)
	{
		bool result = false;
		termId = Guid.Empty;
		if (selectedTaxItemGuid != null && !string.IsNullOrEmpty(selectedTaxItemGuid.Value))
		{
			try
			{
				termId = new Guid(selectedTaxItemGuid.Value);
				if (!(termId != Guid.Empty))
				{
					throw new ArgumentNullException("termId");
				}
				result = true;
			}
			catch (FormatException)
			{
				ULS.SendTraceTag(1664365113u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Try to get termId:{0} contains invalid data.", selectedTaxItemType.Value);
			}
			catch (OverflowException)
			{
				ULS.SendTraceTag(1664365153u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Try to get termId:{0} contains invalid data.", selectedTaxItemType.Value);
			}
			catch (ArgumentNullException)
			{
				ULS.SendTraceTag(1664365154u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Try to get termId:{0} contains invalid data.", selectedTaxItemType.Value);
			}
		}
		return result;
	}

	private bool TryGetSelectedItemType(out TreeNodeType type)
	{
		bool result = false;
		type = TreeNodeType.MinRange;
		if (int.TryParse(selectedTaxItemType.Value, out var result2) && result2 > -1 && result2 < 13)
		{
			result = true;
			type = (TreeNodeType)result2;
		}
		return result;
	}

	public static void IfNullRaiseStoreChangeExp(object item)
	{
		if (item == null)
		{
			throw new InvalidOperationException("Term store changed");
		}
	}

	public static TermStore GetTermStore(TaxonomySession session, Guid sspId)
	{
		CommonUtilities.ConfirmNotNull(session, "session");
		CommonUtilities.ConfirmNotNull(sspId, "sspId");
		TermStore termStore = null;
		try
		{
			return session.TermStores[sspId];
		}
		catch (ArgumentOutOfRangeException innerException)
		{
			throw new TermStoreOperationException("Invalid term store ID", innerException);
		}
	}

	private void CheckSaveConflict(TaxonomyItem item)
	{
		bool flag = true;
		errorMessage.Value = string.Empty;
		if (string.IsNullOrEmpty(selectedItemModifiedTime.Value))
		{
			return;
		}
		try
		{
			if (item != null)
			{
				flag = item.LastModifiedDate.Ticks > long.Parse(selectedItemModifiedTime.Value, CultureInfo.InstalledUICulture.NumberFormat);
				if (flag)
				{
					ULS.SendTraceTag(1454546u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Conflict discovered on item {0} (selected){1}.  Item time - {2}, Selected Item time - {3}", item.Name, selectedTaxItemName.Value, item.LastModifiedDate.Ticks, selectedItemModifiedTime.Value);
				}
			}
		}
		catch (ArgumentException)
		{
			ULS.SendTraceTag(1647719989u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Incorrect DateTime format of last modified of item {0}.", item.Id);
		}
		catch (FormatException)
		{
			ULS.SendTraceTag(1647719990u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Incorrect DateTime format of last modified of item {0}.", item.Id);
		}
		catch (OverflowException)
		{
			ULS.SendTraceTag(1647719991u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Incorrect DateTime format of last modified of item {0}.", item.Id);
		}
		if (flag)
		{
			SetError("Save conflict");
			throw new InvalidOperationException(string.Empty);
		}
	}

	private void UpdateSelectedItem(TaxonomyItem item)
	{
		ULS.SendTraceTag(1673227u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Updated selectedItemModifiedTime for {0} to be {1}.", item.Name, item.LastModifiedDate.Ticks.ToString(CultureInfo.InstalledUICulture.NumberFormat));
		selectedTaxItemName.Value = item.Name;
		selectedItemModifiedTime.Value = item.LastModifiedDate.Ticks.ToString(CultureInfo.InstalledUICulture.NumberFormat);
	}

	private void SaveGroupProperties()
	{
		ULS.SendTraceTag(1673228u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "TermStoreManager.SaveGroupProperties");
		using DisposableTaxonomySessionWrapper disposableTaxonomySessionWrapper = TaxonomyInternalService.GetTaxonomySession(SPContext.Current.Site, webId, listId, resetCache: true);
		TaxonomySession session = disposableTaxonomySessionWrapper.Session;
		session.IsSetFromUI = true;
		if (TryGetSelectedItemGuid(out var termId))
		{
			TermStore termStore = GetTermStore(session, SSPId);
			Group obj = termStore.GetGroup(termId);
			IfNullRaiseStoreChangeExp(obj);
			CheckSaveConflict(obj);
			if (groupName != null && groupName.Text != obj.Name)
			{
				obj.Name = groupName.Text;
			}
			if (groupDescription != null && groupDescription.Value != obj.Description)
			{
				obj.Description = groupDescription.Value;
			}
			otherSubmitData.Value = string.Empty;
			if ((!obj.DoesUserHavePermissions(TaxonomyRights.ManageTermStore) || SaveGroupManagerPermissions(obj)) && (!obj.DoesUserHavePermissions(TaxonomyRights.AddTermSetEditPermissions) || SaveContributorPermissions(obj)) && ((!obj.DoesUserHavePermissions(TaxonomyRights.ManageTermStore) && !obj.DoesUserHavePermissions(TaxonomyRights.GroupManager)) || SaveSiteCollectionAccess(obj)))
			{
				termStore.CommitAll();
				UpdateSelectedItem(obj);
			}
		}
	}

	private bool SaveGroupManagerPermissions(Group group)
	{
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(group, "group");
		PeopleEditor val = groupMgrPicker;
		checked
		{
			if (val != null)
			{
				((EntityEditor)val).Validate();
				otherSubmitData.Value = ((Control)(object)val).ClientID + "&&" + GeneratePeoplePickerCallbackData((EntityEditor)(object)val);
				if (!((EntityEditor)val).IsValid)
				{
					ULS.SendTraceTag(909473329u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Group property panel group manager is invalid");
					SetError("Error");
					return false;
				}
				SPAcl<TaxonomyRights> groupManagers = group.GroupManagers;
				string[] array = new string[groupManagers.Count];
				int num = 0;
				foreach (SPAce<TaxonomyRights> item in groupManagers)
				{
					array[num++] = item.PrincipalName;
				}
				foreach (PickerEntity resolvedEntity in ((EntityEditor)val).ResolvedEntities)
				{
					PickerEntity val2 = resolvedEntity;
					int num2 = 0;
					for (num2 = 0; num2 < array.Length; num2++)
					{
						if (val2.Key.Equals(array[num2], StringComparison.OrdinalIgnoreCase))
						{
							array[num2] = null;
							break;
						}
					}
					if (num2 == array.Length)
					{
						group.AddGroupManager(val2.Key);
					}
				}
				for (num = 0; num < array.Length; num++)
				{
					if (array[num] != null)
					{
						try
						{
							group.DeleteGroupManager(array[num]);
						}
						catch (ArgumentException ex)
						{
							throw new TermStoreOperationException(ex.Message, ex);
						}
					}
				}
			}
			return true;
		}
	}

	private bool SaveContributorPermissions(Group group)
	{
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(group, "group");
		PeopleEditor val = contributorPicker;
		checked
		{
			if (val != null)
			{
				((EntityEditor)val).Validate();
				HiddenField hiddenField = otherSubmitData;
				string value = hiddenField.Value;
				hiddenField.Value = value + "&&" + ((Control)(object)val).ClientID + "&&" + GeneratePeoplePickerCallbackData((EntityEditor)(object)val);
				if (!((EntityEditor)val).IsValid)
				{
					ULS.SendTraceTag(909473330u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Group property panel contributor is invalid");
					SetError("Error");
					return false;
				}
				SPAcl<TaxonomyRights> contributors = group.Contributors;
				string[] array = new string[contributors.Count];
				int num = 0;
				foreach (SPAce<TaxonomyRights> item in contributors)
				{
					array[num++] = item.PrincipalName;
				}
				foreach (PickerEntity resolvedEntity in ((EntityEditor)val).ResolvedEntities)
				{
					PickerEntity val2 = resolvedEntity;
					int num2 = 0;
					for (num2 = 0; num2 < array.Length; num2++)
					{
						if (val2.Key.Equals(array[num2], StringComparison.OrdinalIgnoreCase))
						{
							array[num2] = null;
							break;
						}
					}
					if (num2 == array.Length)
					{
						group.AddContributor(val2.Key);
					}
				}
				for (num = 0; num < array.Length; num++)
				{
					if (array[num] != null)
					{
						try
						{
							group.DeleteContributor(array[num]);
						}
						catch (ArgumentException ex)
						{
							throw new TermStoreOperationException(ex.Message, ex);
						}
					}
				}
			}
			return true;
		}
	}

	private bool SaveSiteCollectionAccess(Group group)
	{
		bool result = true;
		if (group.IsSiteCollectionGroup && !group.IsReadOnlySiteCollectionGroup && siteCollectionUrlList.Value != null)
		{
			string[] array = siteCollectionUrlList.Value.Split(siteCollectionUrlDelimiters, StringSplitOptions.RemoveEmptyEntries);
			group.ClearSiteCollectionReadOnlyAccess();
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (Group.IsValidSiteCollectionUrl(text))
				{
					group.AddSiteCollectionReadOnlyAccess(text);
					continue;
				}
				result = false;
				ULS.SendTraceTag(1110917u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Invalid site collection url list input from end user. {0}", siteCollectionUrlList.Value);
				SetError(Resources.GetString("ErrorInvalidUrlList"));
				break;
			}
		}
		return result;
	}

	private bool SaveAdminPermissions(TaxonomySession session)
	{
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(session, "session");
		PeopleEditor val = adminPicker;
		checked
		{
			if (val != null)
			{
				((EntityEditor)val).Validate();
				otherSubmitData.Value = ((Control)(object)val).ClientID + "&&" + GeneratePeoplePickerCallbackData((EntityEditor)(object)val);
				if (!((EntityEditor)val).IsValid)
				{
					ULS.SendTraceTag(909473331u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Root property panel term store admin is invalid");
					SetError("Error");
					return false;
				}
				TermStore termStore = GetTermStore(session, SSPId);
				SPAcl<TaxonomyRights> termStoreAdministrators = termStore.TermStoreAdministrators;
				string[] array = new string[termStoreAdministrators.Count];
				int num = 0;
				foreach (SPAce<TaxonomyRights> item in termStoreAdministrators)
				{
					array[num++] = item.PrincipalName;
				}
				foreach (PickerEntity resolvedEntity in ((EntityEditor)val).ResolvedEntities)
				{
					PickerEntity val2 = resolvedEntity;
					int num2 = 0;
					for (num2 = 0; num2 < array.Length; num2++)
					{
						if (val2.Key.Equals(array[num2], StringComparison.OrdinalIgnoreCase))
						{
							array[num2] = null;
							break;
						}
					}
					if (num2 == array.Length)
					{
						termStore.AddTermStoreAdministrator(val2.Key);
					}
				}
				for (num = 0; num < array.Length; num++)
				{
					if (array[num] != null)
					{
						try
						{
							termStore.DeleteTermStoreAdministrator(array[num]);
						}
						catch (ArgumentException ex)
						{
							throw new TermStoreOperationException(ex.Message, ex);
						}
					}
				}
			}
			return true;
		}
	}

	private bool SaveStakeHolders(TermSet termset)
	{
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Expected O, but got Unknown
		if (termset == null)
		{
			return false;
		}
		if (stakeholderPicker != null)
		{
			((EntityEditor)stakeholderPicker).Validate();
			otherSubmitData.Value = ((Control)(object)stakeholderPicker).ClientID + "&&" + GeneratePeoplePickerCallbackData((EntityEditor)(object)stakeholderPicker);
			if (!((EntityEditor)stakeholderPicker).IsValid)
			{
				ULS.SendTraceTag(909473332u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Termset property panel invalid stake holder value");
				SetError("Error");
				return false;
			}
			Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
			if (termset.Stakeholders != null)
			{
				foreach (string stakeholder in termset.Stakeholders)
				{
					if (!dictionary.ContainsKey(stakeholder))
					{
						dictionary.Add(stakeholder, value: false);
					}
				}
			}
			foreach (PickerEntity resolvedEntity in ((EntityEditor)stakeholderPicker).ResolvedEntities)
			{
				PickerEntity val = resolvedEntity;
				if (dictionary.ContainsKey(val.Key))
				{
					dictionary[val.Key] = true;
				}
				else
				{
					termset.AddStakeholder(val.Key);
				}
			}
			foreach (string key in dictionary.Keys)
			{
				if (!dictionary[key])
				{
					try
					{
						termset.DeleteStakeholder(key);
					}
					catch (ArgumentException ex)
					{
						throw new TermStoreOperationException(ex.Message, ex);
					}
				}
			}
		}
		return true;
	}

	private bool SaveTermSetOwner(TermSet termset)
	{
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected O, but got Unknown
		if (termset == null)
		{
			return false;
		}
		if (ownerPicker != null)
		{
			((EntityEditor)ownerPicker).Validate();
			HiddenField hiddenField = otherSubmitData;
			string value = hiddenField.Value;
			hiddenField.Value = value + "&&" + ((Control)(object)ownerPicker).ClientID + "&&" + GeneratePeoplePickerCallbackData((EntityEditor)(object)ownerPicker);
			if (!((EntityEditor)ownerPicker).IsValid)
			{
				ULS.SendTraceTag(909473333u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Termset property panel invalid owner picker value");
				SetError("Error");
				return false;
			}
			PickerEntity val = null;
			if (((EntityEditor)ownerPicker).ResolvedEntities != null && ((EntityEditor)ownerPicker).ResolvedEntities.Count > 0)
			{
				val = (PickerEntity)((EntityEditor)ownerPicker).ResolvedEntities[0];
			}
			if (val == null)
			{
				termset.Owner = string.Empty;
			}
			else
			{
				termset.Owner = GetValidPeoplePickerValue(val.Key, val.DisplayText);
			}
		}
		return true;
	}

	internal static string GetValidPeoplePickerValue(string principleName, string displayName)
	{
		if (SPClaimProviderManager.IsEncodedClaim(principleName))
		{
			SPClaim val = SPClaimProviderManager.Local.DecodeClaim(principleName);
			if (SPActiveDirectoryClaimProvider.IsSecurityGroupClaim(val))
			{
				return displayName;
			}
			return val.Value;
		}
		return principleName;
	}

	private static string GeneratePeoplePickerCallbackData(EntityEditor picker)
	{
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected O, but got Unknown
		if (picker == null)
		{
			return string.Empty;
		}
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TaxonomyTermStoreImprovedPeoplePicker))
		{
			return CreateEntitiesXml(picker, picker.Entities.Cast<PickerEntity>(), delegate(XmlWriter writer, PickerEntity entity)
			{
				writer.WriteRaw(entity.ToXmlData());
			});
		}
		ArrayList entities = picker.Entities;
		StringBuilder stringBuilder = new StringBuilder(256);
		char c = picker.EntitySeparators[0];
		int maximumHeight = picker.MaximumHeight;
		using (XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture)))
		{
			xmlTextWriter.WriteStartElement("Entities");
			xmlTextWriter.WriteAttributeString("Append", "False");
			xmlTextWriter.WriteAttributeString("Error", picker.ErrorMessage);
			if (c != 0)
			{
				xmlTextWriter.WriteAttributeString("Separator", c.ToString());
			}
			xmlTextWriter.WriteAttributeString("MaxHeight", maximumHeight.ToString(CultureInfo.InvariantCulture));
			foreach (PickerEntity item in entities)
			{
				PickerEntity val = item;
				xmlTextWriter.WriteRaw(val.ToXmlData());
			}
			xmlTextWriter.WriteEndElement();
		}
		return stringBuilder.ToString();
	}

	internal static string CreateEntitiesXml(SPAcl<TaxonomyRights> acl, EntityEditor picker = null)
	{
		return CreateEntitiesXml(picker, (IEnumerable<SPAce<TaxonomyRights>>)acl, delegate(XmlWriter writer, SPAce<TaxonomyRights> ace)
		{
			writer.WriteStartElement("Entity");
			writer.WriteAttributeString("Key", ace.PrincipalName);
			writer.WriteAttributeString("DisplayText", ace.DisplayName);
			writer.WriteAttributeString("IsResolved", "True");
			writer.WriteAttributeString("Description", ace.PrincipalName);
			writer.WriteEndElement();
		});
	}

	private static string CreateEntitiesXml<T>(EntityEditor picker, IEnumerable<T> entities, Action<XmlWriter, T> entityXmlGenerator)
	{
		int num = ((picker != null) ? picker.MaximumHeight : 3);
		string value = ((picker != null) ? picker.ErrorMessage : string.Empty);
		char c = ((picker != null) ? picker.EntitySeparators[0] : ';');
		StringBuilder stringBuilder = new StringBuilder(256);
		using (XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture)))
		{
			xmlTextWriter.WriteStartElement("Entities");
			xmlTextWriter.WriteAttributeString("Append", "False");
			xmlTextWriter.WriteAttributeString("Error", value);
			if (c != 0)
			{
				xmlTextWriter.WriteAttributeString("Separator", c.ToString(CultureInfo.InvariantCulture));
			}
			xmlTextWriter.WriteAttributeString("MaxHeight", num.ToString(CultureInfo.InvariantCulture));
			foreach (T entity in entities)
			{
				entityXmlGenerator(xmlTextWriter, entity);
			}
			xmlTextWriter.WriteEndElement();
		}
		return stringBuilder.ToString();
	}

	private void SaveRootProperties()
	{
		ULS.SendTraceTag(1673229u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "TermStoreManager.SaveRootProperties");
		using DisposableTaxonomySessionWrapper disposableTaxonomySessionWrapper = TaxonomyInternalService.GetTaxonomySession(SPContext.Current.Site, webId, listId, resetCache: true);
		TaxonomySession session = disposableTaxonomySessionWrapper.Session;
		session.IsSetFromUI = true;
		TermStore termStore = GetTermStore(session, SSPId);
		if (termStore.DoesUserHavePermissions(TaxonomyRights.ManageTermStore))
		{
			string[] array = otherSubmitData.Value.Split('|');
			if (array != null && array.Length >= 2)
			{
				if (int.TryParse(array[0], out var result) && result != termStore.DefaultLanguage)
				{
					termStore.DefaultLanguage = result;
				}
				string[] array2 = array[1].Split(';');
				List<int> list = new List<int>();
				if (array2 != null)
				{
					for (int i = 0; i < array2.Length; i = checked(i + 1))
					{
						if (int.TryParse(array2[i], out var result2))
						{
							list.Add(result2);
						}
					}
				}
				Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
				foreach (int language in termStore.Languages)
				{
					dictionary.Add(language, value: false);
				}
				foreach (int item in list)
				{
					if (dictionary.ContainsKey(item))
					{
						dictionary[item] = true;
					}
					else
					{
						termStore.AddLanguage(item);
					}
				}
				foreach (int key in dictionary.Keys)
				{
					if (!dictionary[key])
					{
						termStore.DeleteLanguage(key);
					}
				}
			}
		}
		if (SaveAdminPermissions(session))
		{
			termStore.CommitAll();
			selectedTaxItemName.Value = Resources.GetString("LabelRootName");
		}
	}

	private void SaveTermProperties()
	{
		ULS.SendTraceTag(1673230u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "TermStoreManager.SaveTermProperties");
		using DisposableTaxonomySessionWrapper disposableTaxonomySessionWrapper = TaxonomyInternalService.GetTaxonomySession(SPContext.Current.Site, webId, listId, resetCache: true);
		TaxonomySession session = disposableTaxonomySessionWrapper.Session;
		session.IsSetFromUI = true;
		TermStore termStore = GetTermStore(session, SSPId);
		int lcid = (termStore.WorkingLanguage = int.Parse(workingLanguage.Value, CultureInfo.InvariantCulture));
		if (!TryGetSelectedItemGuids(out var termId, out var termSetId))
		{
			return;
		}
		Term term = termStore.GetTerm(termSetId, termId);
		IfNullRaiseStoreChangeExp(term);
		CheckSaveConflict(term);
		if (termAvailableForTaggingCheckBox != null && termAvailableForTaggingCheckBox.Checked != term.IsAvailableForTagging)
		{
			term.IsAvailableForTagging = termAvailableForTaggingCheckBox.Checked;
		}
		SaveTermLabelsChange(term, otherSubmitData.Value);
		if (!string.IsNullOrEmpty(sourceTermGuid.Value))
		{
			Guid guid = new Guid(sourceTermGuid.Value);
			if (term.SourceTerm.TermSet.Id != guid)
			{
				if (term.TermSet.Id == guid)
				{
					try
					{
						term.SourceTerm.ReassignSourceTerm(term);
					}
					catch (ArgumentException ex)
					{
						throw new TermStoreOperationException(ex.Message, ex);
					}
				}
				else
				{
					foreach (Term reusedTerm in term.ReusedTerms)
					{
						if (reusedTerm.TermSet.Id == guid)
						{
							term.SourceTerm.ReassignSourceTerm(reusedTerm);
							break;
						}
					}
				}
			}
		}
		if (string.Compare(customSortData.Value, "unchanged", StringComparison.OrdinalIgnoreCase) != 0 && customSortData.Value != term.CustomSortOrder && (!string.IsNullOrEmpty(customSortData.Value) || !string.IsNullOrEmpty(term.CustomSortOrder)))
		{
			term.CustomSortOrder = customSortData.Value;
		}
		customSortData.Value = "unchanged";
		SaveTermCustomProperties(term, (customProperties == null) ? null : customProperties.Value, (localCustomProperties == null) ? null : localCustomProperties.Value);
		termStore.CommitAll();
		selectedItemModifiedTime.Value = term.LastModifiedDate.Ticks.ToString(CultureInfo.InstalledUICulture.NumberFormat);
		selectedTaxItemName.Value = term.GetDefaultLabel(lcid);
		sourceTermGuid.Value = "";
		ULS.SendTraceTag(1673231u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Setting changed values in SaveTermProperties to be item name {0} last modified time {1} ", selectedTaxItemName.Value, selectedItemModifiedTime.Value);
	}

	private void SaveTermLabelsChange(Term term, string labelString)
	{
		CommonUtilities.ConfirmNotNull(term, "term");
		if (string.IsNullOrEmpty(labelString))
		{
			return;
		}
		string[] array = labelString.Split('|');
		short num = short.Parse(array[0], CultureInfo.InvariantCulture);
		int lcid = int.Parse(array[1], CultureInfo.InvariantCulture);
		int num2 = int.Parse(array[2], CultureInfo.InvariantCulture);
		if (num != 0)
		{
			CheckDuplicateLabels(array, num2);
		}
		checked
		{
			try
			{
				Label label = null;
				if ((num & 1) != 0)
				{
					string input = array[3].Trim();
					string newDefault = CommonValidator.trimSpacesRegex.Replace(input, " ");
					label = SaveDefaultLabel(term, newDefault, lcid);
				}
				if ((num & 0x10) != 0 && num2 > 0)
				{
					LabelCollection allLabels = term.GetAllLabels(lcid);
					Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
					foreach (Label item in allLabels)
					{
						if (!item.IsDefaultForLanguage)
						{
							dictionary.Add(item.Value.ToUpperInvariant(), value: false);
						}
					}
					for (int i = 0; i < num2 - 1; i++)
					{
						string input2 = array[4 + i].Trim();
						string text = CommonValidator.trimSpacesRegex.Replace(input2, " ");
						if (dictionary.ContainsKey(text.ToUpperInvariant()))
						{
							dictionary[text.ToUpperInvariant()] = true;
							Label label2 = term.Labels[text];
							if (label2 != null && label2.Value != text)
							{
								label2.Value = text;
							}
						}
						else
						{
							term.CreateLabel(text, lcid, isDefault: false);
						}
					}
					foreach (string key in dictionary.Keys)
					{
						if (!dictionary[key])
						{
							allLabels[key].Delete();
						}
					}
				}
				label?.Delete();
			}
			catch (ArgumentException ex)
			{
				throw new TermStoreOperationException(ex.Message, ex);
			}
			int num3 = array.Length - 4 - num2;
			labelString = string.Empty;
			int num4 = 4 + num2 - 1;
			if ((num & 0x100) != 0)
			{
				num4++;
			}
			for (int j = 0; j < num3; j++)
			{
				labelString = (string.IsNullOrEmpty(labelString) ? array[num4 + j] : (labelString + '|' + array[num4 + j]));
			}
			if ((num & 0x100) != 0)
			{
				int num5 = int.Parse(array[4 + num2 - 1], CultureInfo.InvariantCulture);
				string text2 = labelString.Substring(0, num5);
				if (text2 != term.GetDescription(lcid))
				{
					term.SetDescription(text2, lcid);
				}
				SaveTermLabelsChange(term, labelString.Substring(num5));
			}
			else
			{
				SaveTermLabelsChange(term, labelString);
			}
		}
	}

	private static Label SaveDefaultLabel(Term term, string newDefault, int lcid)
	{
		CommonUtilities.ConfirmNotNull(term, "term");
		if (!string.IsNullOrEmpty(newDefault))
		{
			LabelCollection allLabels = term.GetAllLabels(lcid);
			try
			{
				Label label = allLabels[newDefault];
				if (label.Value != newDefault)
				{
					label.Value = newDefault;
				}
				if (!label.IsDefaultForLanguage)
				{
					label.SetAsDefaultForLanguage();
				}
			}
			catch (ArgumentOutOfRangeException)
			{
				string defaultLabel = term.GetDefaultLabel(lcid);
				term.CreateLabel(newDefault, lcid, isDefault: true);
				allLabels = term.GetAllLabels(lcid);
				if (!string.IsNullOrEmpty(defaultLabel))
				{
					Label label2 = allLabels[defaultLabel];
					label2.Delete();
				}
			}
		}
		else
		{
			LabelCollection allLabels2 = term.GetAllLabels(lcid);
			string defaultLabel2 = term.GetDefaultLabel(lcid);
			if (!string.IsNullOrEmpty(defaultLabel2))
			{
				return allLabels2[defaultLabel2];
			}
		}
		return null;
	}

	private static void CheckDuplicateLabels(string[] substrs, int lblcnt)
	{
		List<string> list = new List<string>();
		checked
		{
			for (int i = 0; i < lblcnt; i++)
			{
				string text = substrs[3 + i];
				if (!string.IsNullOrEmpty(text))
				{
					string item = text.ToUpperInvariant();
					if (list.Contains(item))
					{
						throw new ArgumentException(Resources.GetFormattedString("TSMTDuplicatedLabel", text));
					}
					list.Add(item);
				}
			}
		}
	}

	private void SaveKeywordProperties()
	{
		ULS.SendTraceTag(1673232u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "SaveKeywordProperties");
		using DisposableTaxonomySessionWrapper disposableTaxonomySessionWrapper = TaxonomyInternalService.GetTaxonomySession(SPContext.Current.Site, webId, listId, resetCache: true);
		TaxonomySession session = disposableTaxonomySessionWrapper.Session;
		session.IsSetFromUI = true;
		TermStore termStore = GetTermStore(session, SSPId);
		termStore.WorkingLanguage = int.Parse(workingLanguage.Value, CultureInfo.InvariantCulture);
		if (!TryGetSelectedItemGuid(out var termId))
		{
			return;
		}
		Term term = termStore.GetTerm(termId);
		IfNullRaiseStoreChangeExp(term);
		if (keywordAvailableForTaggingCheckBox != null)
		{
			if (keywordAvailableForTaggingCheckBox.Checked && !term.IsAvailableForTagging)
			{
				term.IsAvailableForTagging = true;
			}
			else if (!keywordAvailableForTaggingCheckBox.Checked && term.IsAvailableForTagging)
			{
				term.IsAvailableForTagging = false;
			}
		}
		termStore.CommitAll();
		selectedTaxItemName.Value = term.Name;
	}

	private void SaveOrphanProperties()
	{
		ULS.SendTraceTag(1673233u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "TermStoreManager.SaveOrphanProperties");
		using DisposableTaxonomySessionWrapper disposableTaxonomySessionWrapper = TaxonomyInternalService.GetTaxonomySession(SPContext.Current.Site, webId, listId, resetCache: true);
		TaxonomySession session = disposableTaxonomySessionWrapper.Session;
		session.IsSetFromUI = true;
		if (!TryGetSelectedItemGuids(out var termId, out var termSetId))
		{
			return;
		}
		TermStore termStore = GetTermStore(session, SSPId);
		Term term = termStore.GetTerm(termSetId, termId);
		IfNullRaiseStoreChangeExp(term);
		if (!string.IsNullOrEmpty(sourceTermGuid.Value))
		{
			Guid guid = new Guid(sourceTermGuid.Value);
			if (term.TermSet.Id != guid)
			{
				foreach (Term reusedTerm in term.ReusedTerms)
				{
					if (reusedTerm.TermSet.Id == guid)
					{
						term.ReassignSourceTerm(reusedTerm);
						break;
					}
				}
			}
		}
		termStore.CommitAll();
		sourceTermGuid.Value = "";
	}

	private void SaveTermSetProperties()
	{
		ULS.SendTraceTag(1673234u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "TermStoreManager.SaveTermSetProperties");
		using DisposableTaxonomySessionWrapper disposableTaxonomySessionWrapper = TaxonomyInternalService.GetTaxonomySession(SPContext.Current.Site, webId, listId, resetCache: true);
		TaxonomySession session = disposableTaxonomySessionWrapper.Session;
		session.IsSetFromUI = true;
		TermStore termStore = GetTermStore(session, SSPId);
		int num = int.Parse(workingLanguage.Value, CultureInfo.InvariantCulture);
		termStore.WorkingLanguage = num;
		if (!TryGetSelectedItemGuid(out var termId))
		{
			return;
		}
		TermSet termSet = termStore.GetTermSet(termId);
		IfNullRaiseStoreChangeExp(termSet);
		CheckSaveConflict(termSet);
		if (!SaveStakeHolders(termSet) || termSet.Type == TermSetType.Orphaned)
		{
			return;
		}
		if (termsetName != null && termsetName.Text != termSet.Name)
		{
			termSet.Name = termsetName.Text;
		}
		if (termsetDescription != null)
		{
			termSet.Description = termsetDescription.Value;
		}
		if (!SaveTermSetOwner(termSet))
		{
			return;
		}
		if (termsetPolicyClosed != null)
		{
			if (termsetPolicyClosed.Checked && termSet.IsOpenForTermCreation)
			{
				termSet.IsOpenForTermCreation = false;
			}
			else if (termsetPolicyOpen.Checked && !termSet.IsOpenForTermCreation)
			{
				termSet.IsOpenForTermCreation = true;
			}
		}
		SaveTermSetRoles(termSet);
		if (string.Compare(customSortData.Value, "unchanged", StringComparison.OrdinalIgnoreCase) != 0 && customSortData.Value != null && customSortData.Value != termSet.CustomSortOrder)
		{
			termSet.CustomSortOrder = customSortData.Value;
		}
		customSortData.Value = "unchanged";
		if (termsetContact != null && termsetContact.Text != termSet.Contact)
		{
			termSet.Contact = termsetContact.Text;
		}
		if (customProperties != null)
		{
			SaveTermSetCustomProperties(termSet, customProperties.Value);
		}
		termStore.CommitAll();
		UpdateSelectedItem(termSet);
	}

	private void SaveTermSetRoles(TermSet termSet)
	{
		if (termsetAvailableForTaggingCheckBox != null && termsetAvailableForTaggingCheckBox.Checked != termSet.IsAvailableForTagging)
		{
			termSet.IsAvailableForTagging = termsetAvailableForTaggingCheckBox.Checked;
		}
	}

	private static void SaveTermSetCustomProperties(TermSet termSet, string serializedProperties)
	{
		if (string.IsNullOrEmpty(serializedProperties))
		{
			return;
		}
		Dictionary<string, string> dictionary = CommonUtilities.JsonToDictionary(serializedProperties);
		if (dictionary.Count <= 0 && termSet.CustomProperties.Count <= 0)
		{
			return;
		}
		termSet.DeleteAllCustomProperties();
		foreach (KeyValuePair<string, string> item in dictionary)
		{
			termSet.SetCustomProperty(item.Key, item.Value);
		}
	}

	private static void SaveTermCustomProperties(Term term, string serializedProperties, string serializedLocalProperties)
	{
		if (!string.IsNullOrEmpty(serializedProperties) && !term.IsPinned && term.SourceTerm.DoesUserHavePermissions(TaxonomyRights.EditTerm))
		{
			Dictionary<string, string> dictionary = CommonUtilities.JsonToDictionary(serializedProperties);
			if (dictionary != null && (dictionary.Count > 0 || term.CustomProperties.Count > 0))
			{
				term.DeleteAllCustomProperties();
				foreach (KeyValuePair<string, string> item in dictionary)
				{
					term.SetCustomProperty(item.Key, item.Value);
				}
			}
		}
		if (string.IsNullOrEmpty(serializedLocalProperties))
		{
			return;
		}
		Dictionary<string, string> dictionary2 = CommonUtilities.JsonToDictionary(serializedLocalProperties);
		if (dictionary2 == null || (dictionary2.Count <= 0 && term.LocalCustomProperties.Count <= 0))
		{
			return;
		}
		term.DeleteAllLocalCustomProperties();
		foreach (KeyValuePair<string, string> item2 in dictionary2)
		{
			term.SetLocalCustomProperty(item2.Key, item2.Value);
		}
	}

	private void SetError(string error)
	{
		if (!string.IsNullOrEmpty(error) && errorMessage != null)
		{
			errorMessage.Value = error;
		}
	}

	private string GetJavaScript(Guid termSetId)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(functionGetTermSetId);
		stringBuilder.Append(termSetId);
		stringBuilder.Append(functionEnd);
		stringBuilder.Append(functionGetWebId);
		stringBuilder.Append(webId.ToString());
		stringBuilder.Append(functionEnd);
		stringBuilder.Append(functionGetListId);
		stringBuilder.Append(listId.ToString());
		stringBuilder.Append(functionEnd);
		stringBuilder.Append(functionGetKeywordControlId);
		stringBuilder.Append(keywordControl.ContainerId);
		stringBuilder.Append(functionEnd);
		stringBuilder.Append(functionIsRTL);
		stringBuilder.Append(SPRegionalSettings.IsRightToLeftLocale(CultureInfo.CurrentUICulture.LCID).ToString(CultureInfo.InvariantCulture).ToLowerInvariant());
		stringBuilder.Append(";}");
		stringBuilder.Append(functionTrimPeoplePicker);
		return stringBuilder.ToString();
	}
}
