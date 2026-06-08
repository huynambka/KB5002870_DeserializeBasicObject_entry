using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ListEditPage : LayoutsPageBase, IPostBackEventHandler
{
	private const int LargeListItemCount = 1000;

	protected SPWebApplication spWssWebApp;

	[Obsolete("This field is obsolete and will be removed in a future release.")]
	protected SPWebService spWebService;

	protected SPIncomingEmailService spIncomingEmailService;

	protected SPList spList;

	protected bool bFoundAtLeastOneView;

	protected SPBaseType iBaseType;

	protected SPListTemplateType iServerTemplate;

	protected string strDefaultViewUrl;

	protected string rowClass;

	protected string strDocTemplateURL;

	protected string strEmailSuffix;

	protected bool bEmailServiceEnabled;

	protected bool bShowThrottleMeter;

	protected HyperLink LnkGeneralSettings;

	protected FeatureLinks DocumentLibraryGeneralLinks;

	protected HyperLink LnkValidationSettings;

	protected HyperLink onetidListEdit1;

	protected HyperLink onetidListEdit10;

	protected HyperLink onetidListEdit11;

	protected HyperLink onetidListEdit9;

	protected HyperLink onetidListEdit2;

	protected HyperLink onetidListEdit10e;

	protected HyperLink onetidListEdit7;

	protected HyperLink onetidListEdit7i;

	protected HyperLink onetidListEditRelink;

	protected HyperLink onetidRssSettings;

	protected HyperLink onetidManageCheckedOutFiles;

	protected HyperLink onetidListEditTitleLink;

	protected HyperLink onetidManageTag;

	protected HyperLink LnkListMng;

	protected LinkSection LnksecCommunications;

	protected ArrayList spFields;

	protected ArrayList invalidFldsIntNames;

	protected ArrayList invalidFldsDispNames;

	protected string strListParam;

	protected string strHttpPath;

	protected string strNextUsing;

	protected string strField;

	private IList<SPContentType> m_cto;

	private StringBuilder m_sb = new StringBuilder(100);

	protected bool IsDocumentLibrary => (int)spList.BaseType == 1;

	protected bool IsUpLevelBrowser => SPUtility.IsUplevelBrowser(((Control)(object)this).Context);

	protected IList<SPContentType> ContentTypeOrder
	{
		get
		{
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Expected O, but got Unknown
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			if (m_cto == null)
			{
				IList<SPContentType> uniqueContentTypeOrder = spList.RootFolder.UniqueContentTypeOrder;
				IList<SPContentType> list = ((uniqueContentTypeOrder == null) ? new List<SPContentType>() : new List<SPContentType>(uniqueContentTypeOrder));
				foreach (SPContentType item in (SPBaseCollection)spList.ContentTypes)
				{
					SPContentType val = item;
					if (!val.IsAllowedInContentTypeOrder)
					{
						SPContentTypeId id = val.Id;
						if (!((SPContentTypeId)(ref id)).IsChildOf(SPBuiltInContentTypeId.UntypedDocument))
						{
							continue;
						}
					}
					bool flag = false;
					if (uniqueContentTypeOrder != null)
					{
						foreach (SPContentType item2 in uniqueContentTypeOrder)
						{
							if (val.Id == item2.Id)
							{
								flag = true;
								break;
							}
						}
					}
					if (!flag)
					{
						list.Add(val);
					}
				}
				m_cto = list;
			}
			return m_cto;
		}
	}

	public override RequestResources RequestResources => (RequestResources)(((UnsecuredLayoutsPageBase)this).RequestResources | 0x10);

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)6144;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreInit(EventArgs e)
	{
		((LayoutsPageBase)this).OnPreInit(e);
		((Page)this).EnableViewStateMac = true;
		((UnsecuredLayoutsPageBase)this).AllowDeferRenderModuleLink = true;
	}

	protected override object LoadPageStateFromPersistenceMedium()
	{
		return LoadViewStateHelper.LoadViewStateOrNull(() => ((Page)this).LoadPageStateFromPersistenceMedium());
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected O, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Invalid comparison between Unknown and I4
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Invalid comparison between Unknown and I4
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(e);
		Guid? guid = SPRequestParameterUtility.TryGetValue<Guid?>(((Page)this).Request, "List", (SPRequestParameterSource)2);
		if (!guid.HasValue)
		{
			throw new SPException(SPResource.GetString("MissingRequiredQueryString", new object[1] { "List" }));
		}
		spIncomingEmailService = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SPIncomingEmailService>("");
		spList = ((UnsecuredLayoutsPageBase)this).Web.Lists.GetList(guid.Value, true);
		((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)spList;
		spWssWebApp = ((UnsecuredLayoutsPageBase)this).Site.WebApplication;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)spWssWebApp)
		{
			spWebService = null;
		}
		else
		{
			spWebService = (SPWebService)((SPPersistedObject)spWssWebApp).Parent;
		}
		bFoundAtLeastOneView = false;
		iBaseType = spList.BaseType;
		iServerTemplate = spList.BaseTemplate;
		strDefaultViewUrl = spList.DefaultViewUrl;
		if ((int)iServerTemplate == 112)
		{
			if (((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl == "/")
			{
				strDefaultViewUrl = ((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl + SPUtility.ContextLayoutsFolder + "/people.aspx";
			}
			else
			{
				strDefaultViewUrl = ((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl + "/" + SPUtility.ContextLayoutsFolder + "/people.aspx";
			}
		}
		strDocTemplateURL = "";
		if ((int)iBaseType == 1)
		{
			strDocTemplateURL = ((SPDocumentLibrary)spList).DocumentTemplateUrl;
			if (DocumentLibraryGeneralLinks != null)
			{
				((Control)(object)DocumentLibraryGeneralLinks).Visible = true;
			}
		}
		if (!string.IsNullOrEmpty(strDocTemplateURL))
		{
			strDocTemplateURL = ((UnsecuredLayoutsPageBase)this).Web.Url + "/" + strDocTemplateURL;
		}
		SetSectionLinks();
		strListParam = "List=" + spList.ID.ToString("B").ToUpper();
		PopulateFieldTypes();
		strHttpPath = ((UnsecuredLayoutsPageBase)this).Web.Url + "/_vti_bin/owssvr.dll?";
		strNextUsing = ((UnsecuredLayoutsPageBase)this).Web.Url + "/" + SPUtility.ContextLayoutsFolder + "/ListEdit.aspx?";
		strNextUsing += strListParam;
		bShowThrottleMeter = spList.ItemCount > spWssWebApp.MaxItemsPerThrottledOperationWarningLevel;
	}

	private void PopulateFieldTypes()
	{
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Invalid comparison between Unknown and I4
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Invalid comparison between Unknown and I4
		bool flag = false;
		int num = 0;
		try
		{
			num = ((SPBaseCollection)spList.Fields).Count;
			flag = true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(942831714u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, string.Format(CultureInfo.InvariantCulture, "Exception occurred when determining the field set for list '{0}' (ID: '{1}'): {2}", new object[3]
			{
				spList.Title,
				spList.ID,
				ex.ToString()
			}));
		}
		spFields = new ArrayList(num);
		invalidFldsIntNames = new ArrayList();
		invalidFldsDispNames = new ArrayList();
		if (!flag)
		{
			return;
		}
		spFields = new ArrayList(num);
		int num2 = 0;
		SPField val = null;
		string text = default(string);
		string value = default(string);
		for (int i = 0; i < num; i++)
		{
			try
			{
				val = spList.Fields[i];
				if (!val.ReadOnlyField || (int)val.Type != 20)
				{
					spFields.Add(val);
				}
				num2++;
			}
			catch
			{
				spList.Fields.GetInternalAndDisplayNamesByIndex(i, ref text, ref value);
				if (text != string.Empty)
				{
					invalidFldsIntNames.Add(text);
					invalidFldsDispNames.Add(value);
				}
			}
		}
		if (spList.ContentTypesEnabled)
		{
			spFields.Sort(new FieldNameComparer());
		}
		for (int j = 0; j < num; j++)
		{
			try
			{
				val = spList.Fields[j];
				if (val.ReadOnlyField && (int)val.Type == 20)
				{
					spFields.Add(val);
				}
				num2++;
			}
			catch
			{
			}
		}
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		if (eventArgument == "Delete")
		{
			if (spWssWebApp.RecycleBinEnabled)
			{
				spList.Recycle();
			}
			else
			{
				spList.Delete();
			}
			SPUtility.Redirect("viewlsts.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
		}
	}

	protected string GetUsedIn(SPField field)
	{
		if (!spList.ContentTypesEnabled)
		{
			return string.Empty;
		}
		m_sb.Remove(0, m_sb.Length);
		foreach (SPContentType item in ContentTypeOrder)
		{
			if (item.FieldLinks[field.Id] != null)
			{
				if (m_sb.Length != 0)
				{
					m_sb.Append(", ");
				}
				m_sb.Append(item.Name);
			}
		}
		return m_sb.ToString();
	}

	private string GetEditPage()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		string result = "LstSetng.aspx";
		SPListTemplateCollection listTemplates = ((UnsecuredLayoutsPageBase)this).Web.ListTemplates;
		if (listTemplates != null)
		{
			foreach (SPListTemplate item in (SPBaseCollection)listTemplates)
			{
				SPListTemplate val = item;
				if (val.Type == spList.BaseTemplate)
				{
					string editPage = val.EditPage;
					if (editPage != null && editPage != string.Empty)
					{
						result = editPage;
					}
					break;
				}
			}
		}
		return result;
	}

	private string GetListTitleFromWebAndList(Guid webId, Guid listId, out bool userHasPermissions)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		string result = string.Empty;
		userHasPermissions = false;
		SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
		try
		{
			if (webId == spList.ParentWeb.ID)
			{
				SPList list = spList.ParentWeb.Lists.GetList(listId, false, true, false);
				userHasPermissions = list.DoesUserHavePermissionsForUI((SPBasePermissions)1);
				result = list.Title;
			}
			else
			{
				SPWeb val2 = spList.ParentWeb.Site.OpenWeb(webId);
				try
				{
					if (val2 != null)
					{
						SPList list2 = val2.Lists.GetList(listId, false, true, false);
						userHasPermissions = list2.DoesUserHavePermissionsForUI((SPBasePermissions)1);
						result = list2.Title;
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
		}
		catch (UnauthorizedAccessException)
		{
			result = string.Empty;
			userHasPermissions = false;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return result;
	}

	protected string GetRelatedLists()
	{
		//IL_009c: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Expected O, but got Unknown
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		SPRelatedFieldCollection relatedFields = spList.GetRelatedFields();
		IDictionary<Guid, Pair> dictionary = new Dictionary<Guid, Pair>(((SPBaseCollection)relatedFields).Count);
		for (int i = 0; i < ((SPBaseCollection)relatedFields).Count; i++)
		{
			try
			{
				SPRelatedField val = relatedFields[i];
				Guid listId = val.ListId;
				if ((int)val.RelationshipDeleteBehavior != 0 && !dictionary.ContainsKey(listId) && !(listId == spList.ID))
				{
					bool userHasPermissions = false;
					string listTitleFromWebAndList = GetListTitleFromWebAndList(val.WebId, val.ListId, out userHasPermissions);
					dictionary.Add(new KeyValuePair<Guid, Pair>(listId, new Pair(listTitleFromWebAndList, userHasPermissions)));
				}
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				ULS.SendTraceTag(1668101487u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "SPException occurred while looping over related fields for list '{0}' (ID: '{1}'). Index of the related field for which exception occured is {2}, check to see if the field is installed correctly or defined correctly. Exception message: {3}", new object[4]
				{
					spList.Title,
					spList.ID,
					i,
					((object)ex2).ToString()
				});
			}
		}
		try
		{
			foreach (SPField item in (SPBaseCollection)spList.Fields)
			{
				SPField val2 = item;
				SPFieldLookup val3 = (SPFieldLookup)(object)((val2 is SPFieldLookup) ? val2 : null);
				if (val3 != null && (int)val3.RelationshipDeleteBehavior != 0)
				{
					Guid empty = Guid.Empty;
					if (SPUtility.TryParseGuid(val3.LookupList, ref empty) && !(empty == Guid.Empty) && !dictionary.ContainsKey(empty) && !(empty == spList.ID))
					{
						Guid lookupWebId = val3.LookupWebId;
						bool userHasPermissions2 = false;
						string listTitleFromWebAndList2 = GetListTitleFromWebAndList(lookupWebId, empty, out userHasPermissions2);
						dictionary.Add(new KeyValuePair<Guid, Pair>(empty, new Pair(listTitleFromWebAndList2, userHasPermissions2)));
					}
				}
			}
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(1701863737u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, string.Format(CultureInfo.InvariantCulture, "Exception occurred when determining the field set for list '{0}' (ID: '{1}'): {2}", new object[3]
			{
				spList.Title,
				spList.ID,
				ex3.ToString()
			}));
		}
		if (dictionary.Count > 0)
		{
			List<string> list = new List<string>(dictionary.Count);
			foreach (Pair value in dictionary.Values)
			{
				if ((bool)value.Second)
				{
					list.Add((string)value.First);
				}
			}
			if (list.Count > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(list[0]);
				for (int j = 1; j < list.Count; j++)
				{
					stringBuilder.Append(", ");
					stringBuilder.Append(list[j]);
				}
				return SPResource.GetString("ParentListDeletePromptPart1", new object[1] { stringBuilder.ToString() });
			}
			return SPResource.GetString("ParentListDeletePromptPart1_SomeRelatedLists", new object[0]);
		}
		return string.Empty;
	}

	protected virtual void SetSectionLinks()
	{
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Invalid comparison between Unknown and I4
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Invalid comparison between Unknown and I4
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Invalid comparison between Unknown and I4
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Invalid comparison between Unknown and I4
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Invalid comparison between Unknown and I4
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Invalid comparison between Unknown and I4
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Invalid comparison between Unknown and I4
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_041f: Invalid comparison between Unknown and I4
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Invalid comparison between Unknown and I4
		//IL_052b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0532: Invalid comparison between Unknown and I4
		//IL_04f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f7: Invalid comparison between Unknown and I4
		//IL_053a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0541: Invalid comparison between Unknown and I4
		string text = SPHttpUtility.UrlKeyValueEncode(spList.ID.ToString("B").ToUpper());
		LnkGeneralSettings.NavigateUrl = "ListGeneralSettings.aspx?List=" + text;
		LnkGeneralSettings.Text = ((UnsecuredLayoutsPageBase)this).GetVersionedResourceString15("listedit_changegeneralsettings", new object[0]);
		LnkValidationSettings.NavigateUrl = "VldSetng.aspx?List=" + text;
		onetidListEdit1.NavigateUrl = GetEditPage() + "?List=" + text;
		onetidListEdit10.NavigateUrl = "advsetng.aspx?List=" + text;
		onetidListEdit11.NavigateUrl = "WrkSetng.aspx?List=" + text;
		onetidListEdit9.NavigateUrl = "savetmpl.aspx?List=" + text;
		onetidListEdit2.NavigateUrl = "javascript:DeleteList()";
		onetidListEdit10e.NavigateUrl = "EmailSettings.aspx?List=" + text;
		Guid guid = Guid.Empty;
		SPWeb parentWeb = spList.ParentWeb;
		if (parentWeb.Site.SiteSubscription != null)
		{
			guid = parentWeb.Site.SiteSubscription.Id.Id;
		}
		if (!SPIrmSettingsHelper.IsRMSSettingsUIEnabled(guid) || ((UnsecuredLayoutsPageBase)this).Site.CompatibilityLevel < 15)
		{
			onetidListEdit7i.NavigateUrl = "irm.aspx?List=" + text;
		}
		else
		{
			onetidListEdit7i.NavigateUrl = "rms.aspx?List=" + text;
			onetidListEdit7i.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("listedit_changerms", new object[0]));
		}
		onetidListEditRelink.NavigateUrl = ((UnsecuredLayoutsPageBase)this).Web.Url + "/" + SPHttpUtility.UrlKeyValueEncode(spList.RootFolder.Url) + "/Forms/Repair.aspx";
		onetidRssSettings.NavigateUrl = "listsyndication.aspx?List=" + text;
		onetidManageCheckedOutFiles.NavigateUrl = "ManageCheckedOutFiles.aspx?List=" + text;
		if (((UnsecuredLayoutsPageBase)this).Web.UIVersion < 15)
		{
			onetidListEditTitleLink.NavigateUrl = SPHttpUtility.UrlPathEncode(strDefaultViewUrl, true);
			onetidListEditTitleLink.Text = SPHttpUtility.HtmlEncode(spList.Title);
		}
		if ((int)iServerTemplate == 112 || (int)spList.BaseTemplate == 113 || spList.HasExternalDataSource)
		{
			onetidListEdit1.Visible = false;
		}
		if ((int)iBaseType == 1 && (int)spList.BaseTemplate != 113)
		{
			onetidListEdit7.NavigateUrl = "user.aspx?obj=" + text + ",doclib&List=" + text;
			onetidManageCheckedOutFiles.Visible = true;
		}
		else
		{
			onetidListEdit7.NavigateUrl = "user.aspx?obj=" + text + ",list&List=" + text;
		}
		if (parentWeb.SiteSubscriptionSettingsCache.TenantTagPolicyEnabled && onetidManageTag != null)
		{
			onetidManageTag.NavigateUrl = "Hold.aspx?Tag=true&List=" + text;
			onetidManageTag.Visible = true;
		}
		if ((int)iBaseType == 4)
		{
			onetidListEdit1.Visible = false;
		}
		if (!spList.DoesUserHavePermissionsForUI((SPBasePermissions)4611686018427387904L) || spList.HasExternalDataSource)
		{
			LnkValidationSettings.Visible = false;
		}
		if (spList.HasExternalDataSource)
		{
			onetidListEdit10.Visible = false;
		}
		if ((int)iBaseType != 4 && spList.DoesUserHavePermissionsForUI((SPBasePermissions)2048))
		{
			SPListTemplateType val = (SPListTemplateType)107;
			SPListTemplateType val2 = (SPListTemplateType)140;
			SPFeatureCollection features = spList.ParentWeb.Features;
			if ((int)spList.BaseTemplate != 140 && (int)spList.BaseTemplate != 117 && !spList.HasExternalDataSource && features[new Guid(LegacyListTemplate.LookupAssociatedFeatureId(ref val))] != null && features[new Guid(LegacyListTemplate.LookupAssociatedFeatureId(ref val2))] != null)
			{
				onetidListEdit11.Visible = true;
			}
		}
		if (spList.AllowDeletion && !spList.HasExternalDataSource && (int)spList.BaseTemplate != 119 && ((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).DoesUserHavePermissions((SPBasePermissions)264194))
		{
			onetidListEdit9.Visible = true;
		}
		if (spList.AllowDeletion)
		{
			onetidListEdit2.Visible = true;
		}
		if ((SPPersistedObject)null != (SPPersistedObject)(object)spIncomingEmailService && spIncomingEmailService.Enabled && spList.CanReceiveEmail)
		{
			bEmailServiceEnabled = true;
			strEmailSuffix = spIncomingEmailService.ServerDisplayAddress;
			onetidListEdit10e.Visible = true;
		}
		else
		{
			bEmailServiceEnabled = false;
		}
		if (!((UnsecuredLayoutsPageBase)this).Web.HasExternalSecurityProvider && spList.DoesUserHavePermissionsForUI((SPBasePermissions)4611686018427387904L))
		{
			onetidListEdit7.Visible = true;
		}
		if (SPIrmSettingsHelper.IsSiteSubscriptionIrmEnabled(((UnsecuredLayoutsPageBase)this).Site) && (int)spList.BaseTemplate != 109 && !((UnsecuredLayoutsPageBase)this).Web.HasExternalSecurityProvider && spList.DoesUserHavePermissionsForUI((SPBasePermissions)33554432))
		{
			onetidListEdit7i.Visible = true;
		}
		if ((int)spList.BaseTemplate == 101 || (int)spList.BaseTemplate == 115)
		{
			Guid guid2 = new Guid("{11851948-B05E-41be-9D9F-BC3BF55D1DE3}");
			for (int i = 0; i < ((SPBaseCollection)spList.ContentTypes).Count; i++)
			{
				try
				{
					if (spList.ContentTypes[i].Fields.GetFieldById(guid2, false) != null)
					{
						onetidListEditRelink.Visible = true;
						break;
					}
				}
				catch
				{
				}
			}
		}
		if (!spList.HasExternalDataSource && spWssWebApp.SyndicationEnabled && ((UnsecuredLayoutsPageBase)this).Site.SyndicationEnabled && ((UnsecuredLayoutsPageBase)this).Web.SyndicationEnabled)
		{
			onetidRssSettings.Visible = true;
		}
		if (spList.HasExternalDataSource)
		{
			((Control)(object)LnksecCommunications).Visible = false;
		}
		onetidListEdit9.Text = SPHttpUtility.HtmlEncode(SPUtility.FormatStringWithListType(((UnsecuredLayoutsPageBase)this).GetResourceString("listedit_saveastemplate", new object[0]), spList, true));
		onetidListEdit2.Text = SPHttpUtility.HtmlEncode(SPUtility.FormatStringWithListType(((UnsecuredLayoutsPageBase)this).GetResourceString("listedit_deletethis", new object[0]), spList, true));
		onetidListEdit7.Text = SPHttpUtility.HtmlEncode(SPUtility.FormatStringWithListType(((UnsecuredLayoutsPageBase)this).GetResourceString("listedit_changeperm", new object[0]), spList, true));
	}
}
