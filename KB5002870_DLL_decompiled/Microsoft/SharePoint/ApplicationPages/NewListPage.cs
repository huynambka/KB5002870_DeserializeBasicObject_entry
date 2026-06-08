using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Applications.GroupBoard;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class NewListPage : StorefrontDialogBase
{
	private SPListTemplate m_ltForList;

	private SPBaseType m_btForList;

	private SPListTemplateType m_lttForList = (SPListTemplateType)100;

	private bool m_fWebTemplateMPS;

	private bool m_fProvisionFromListTemplate;

	private string m_sDirection;

	protected EntityPicker entpick;

	protected Panel mainPanel;

	protected PlaceHolder ResourcePlaceHolder;

	protected RadioButton RadEnableResourceSelectorYes;

	protected RadioButton RadEnableResourceSelectorNo;

	protected SPIncomingEmailService m_EmailService;

	protected string CustomTemplate => SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "CustomTemplate", (SPRequestParameterSource)1);

	protected bool ProvisionFromListTemplate => m_fProvisionFromListTemplate;

	protected bool IsCustomTemplate => !string.IsNullOrEmpty(CustomTemplate);

	protected bool WebTemplateMPS
	{
		get
		{
			return m_fWebTemplateMPS;
		}
		set
		{
			m_fWebTemplateMPS = value;
		}
	}

	protected string PageDirection
	{
		get
		{
			return m_sDirection;
		}
		set
		{
			m_sDirection = value;
		}
	}

	protected string ListTemplateAsString
	{
		get
		{
			string text = null;
			if (((Page)(object)this).IsPostBack)
			{
				return SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "ListTemplate", (SPRequestParameterSource)1);
			}
			return SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "ListTemplate");
		}
	}

	protected SPListTemplateType ServerTemplate
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return m_lttForList;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			m_lttForList = value;
		}
	}

	protected SPBaseType BaseType
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return m_btForList;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			m_btForList = value;
		}
	}

	protected bool DefaultDocumentContentTypeHasTemplate
	{
		get
		{
			SPContentType val = null;
			SPListTemplate listTemplate = ListTemplate;
			if (listTemplate != null)
			{
				val = listTemplate.GetDefaultDocumentContentType(((UnsecuredLayoutsPageBase)this).Web);
			}
			if (val != null)
			{
				return !string.IsNullOrEmpty(val.DocumentTemplateString);
			}
			return false;
		}
	}

	protected SPListTemplate ListTemplate
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Expected I4, but got Unknown
			if (m_ltForList == null)
			{
				SPListTemplateType listTemplate = SPContext.Current.ListTemplate;
				Guid templateFeatureId = TemplateFeatureId;
				SPWeb web = SPContext.Current.Web;
				m_ltForList = web.ListTemplates.FindServerTemplate(templateFeatureId, (int)listTemplate);
			}
			return m_ltForList;
		}
	}

	protected bool IsVersioningEnabledFromTemplate
	{
		get
		{
			XmlDocument xmlDocument = null;
			if (ListTemplate.FeatureId != Guid.Empty)
			{
				xmlDocument = ListTemplate.SchemaXmlDocument;
			}
			if (xmlDocument == null)
			{
				return false;
			}
			XmlElement documentElement = xmlDocument.DocumentElement;
			return SPGlobal.GetNamedBoolItem((XmlNode)documentElement, "VersioningEnabled");
		}
	}

	private Guid TemplateFeatureId
	{
		get
		{
			string templateFeatureIdAsString = TemplateFeatureIdAsString;
			Guid result = Guid.Empty;
			if (!string.IsNullOrEmpty(templateFeatureIdAsString))
			{
				result = new Guid(templateFeatureIdAsString);
			}
			return result;
		}
	}

	protected string TemplateFeatureIdAsString
	{
		get
		{
			string text = null;
			if (((Page)(object)this).IsPostBack)
			{
				return SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "FeatureId", (SPRequestParameterSource)1);
			}
			return SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "FeatureId");
		}
	}

	protected XmlNode DocumentTemplatesXml
	{
		get
		{
			SPWeb web = SPContext.Current.Web;
			SPDocTemplateCollection docTemplates = web.DocTemplates;
			string schemaXml = docTemplates.SchemaXml;
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(schemaXml)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			return xmlDocument.SelectSingleNode("/DocumentTemplates");
		}
	}

	protected bool OnQuickLaunch
	{
		get
		{
			bool result = true;
			if (ListTemplate != null)
			{
				result = ListTemplate.OnQuickLaunch;
			}
			return result;
		}
	}

	private SPList ResourceList
	{
		get
		{
			SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
			ULS.SendTraceTag(3441476u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "NewListPage::ResourceList_get() Begin getting facilities list in Web: {0}", new object[1] { contextWeb.Url });
			SPList val = (from SPList list in (IEnumerable)contextWeb.Lists
				where (int)list.BaseTemplate == 402
				select list).FirstOrDefault();
			if (val == null)
			{
				ULS.SendTraceTag(3441477u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "NewListPage::ResourceList_get() failed to get facility list in web {0}", new object[1] { contextWeb.Url });
			}
			else
			{
				ULS.SendTraceTag(3441478u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "NewListPage::ResourceList_get() successfully retrieved facility list with ID {0}", new object[1] { val.ID });
			}
			ULS.SendTraceTag(3441479u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "NewListPage::ResourceList_get() End getting facilities list. Found = {0}", new object[1] { val == null });
			return val;
		}
	}

	protected bool CreatingExternalList
	{
		get
		{
			if (ListTemplateAsString == 600.ToString(CultureInfo.InvariantCulture) && TemplateFeatureId == SPExternalList.TemplateFeatureId)
			{
				return true;
			}
			return false;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected O, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected O, but got Unknown
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(e);
		WebTemplateMPS = ((UnsecuredLayoutsPageBase)this).Web != null && string.Compare(((UnsecuredLayoutsPageBase)this).Web.WebTemplate, "MPS", ignoreCase: true) == 0;
		m_EmailService = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SPIncomingEmailService>("");
		((Control)(object)entpick).Visible = CreatingExternalList;
		if (CreatingExternalList)
		{
			entpick.AddBdcAccessorMatchValidator(new Validator(BdcAccessorMatchValidators.ValidateEntitySecurity));
			entpick.AddBdcAccessorMatchValidator(new Validator(BdcAccessorMatchValidators.ValidateFindSpecificExistence));
			entpick.AddBdcAccessorMatchValidator(new Validator(BdcAccessorMatchValidators.ValidateDefaultFindSpecificWithFinderExistence));
		}
		if (!((Page)(object)this).IsPostBack)
		{
			if (ListTemplateAsString != "SpreadsheetImport")
			{
				if (ListTemplate != null)
				{
					BaseType = ListTemplate.BaseType;
				}
				ServerTemplate = (SPListTemplateType)Convert.ToInt32(ListTemplateAsString);
				m_fProvisionFromListTemplate = true;
			}
			PageDirection = "none";
			if (((UnsecuredLayoutsPageBase)this).Web.RegionalSettings.IsUIRightToLeft)
			{
				PageDirection = "rtl";
			}
			if (((UnsecuredLayoutsPageBase)this).Web.Site.CompatibilityLevel >= 15)
			{
				switch (ListTemplateAsString)
				{
				case "SpreadsheetImport":
					mainPanel.DefaultButton = "onetidCreateSpreadsheetList";
					break;
				case "102":
					mainPanel.DefaultButton = (((UnsecuredLayoutsPageBase)this).IsDialogMode ? "onetidAddSurvey" : "onetidCreateSurvey");
					break;
				default:
					mainPanel.DefaultButton = "onetidCreateList";
					break;
				}
			}
		}
		NameValueCollection form = ((Page)(object)this).Request.Form;
		string[] values = ((Page)(object)this).Request.Form.GetValues("enableGroupCalendar");
		if (values != null && values[0] == "FALSE")
		{
			form = new NameValueCollection(form);
			form["enablePeopleSelector"] = "FALSE";
		}
		SPFeatureActivationManager.ProvisionFieldsAndContentTypes(((Control)(object)this).Context);
	}

	protected void BtnOk_Click(object sender, EventArgs args)
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Invalid comparison between Unknown and I4
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Invalid comparison between Unknown and I4
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Invalid comparison between Unknown and I4
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Invalid comparison between Unknown and I4
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Invalid comparison between Unknown and I4
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Invalid comparison between Unknown and I4
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Invalid comparison between Unknown and I4
		bool flag = false;
		if (SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "enableEmail", (SPRequestParameterSource)3) == "TRUE")
		{
			flag = true;
		}
		string text = null;
		string[] values = ((Page)(object)this).Request.Form.GetValues("emailAlias");
		if (values != null)
		{
			text = m_EmailService.AliasPrefix + values[0];
		}
		if (flag && (text == null || text.Length == 0))
		{
			throw new SPException(SPResource.GetString("MissingEmailAlias", new object[0]));
		}
		NameValueCollection nameValueCollection = ((Page)(object)this).Request.Form;
		if (((Control)(object)entpick).Visible)
		{
			nameValueCollection = AddEntityPickerParams(((Page)(object)this).Request.Form);
		}
		Uri uri = default(Uri);
		SPList val = ((UnsecuredLayoutsPageBase)this).Web.Lists.CreateListFromRpc(nameValueCollection, ref uri);
		if ((int)val.BaseTemplate == 106)
		{
			ULS.SendTraceTag(3441472u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "NewListPage::BtnOk_Click() Begin ResourcesValueEnabling for Events List.");
			val.EnablePeopleSelector = val.EnablePeopleSelector;
			if (RadEnableResourceSelectorYes.Enabled && RadEnableResourceSelectorYes.Checked)
			{
				SPList resourceList = ResourceList;
				if (resourceList != null)
				{
					val.ResourceListId = resourceList.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture);
					val.EnableResourceSelector = true;
					ULS.SendTraceTag(3441473u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "NewListPage::BtnOk_Click() Calendar(Events) list is resource enabled. Resource list id: {0}", new object[1] { resourceList.ID });
				}
				else
				{
					ULS.SendTraceTag(3441474u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "NewListPage::BtnOk_Click() Calendar(Events) list cannot be resource enabled since we didn't find a resources(facility) list");
				}
			}
			val.Update();
			ULS.SendTraceTag(3441475u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "NewListPage::BtnOk_Click() End ResourcesValueEnabling for Events List.");
		}
		if ((int)val.BaseTemplate == 119 && string.IsNullOrEmpty(CustomTemplate))
		{
			string text2 = SPUtility.AddDefaultWikiContent(val);
			string uriString = ((UnsecuredLayoutsPageBase)this).Web.Site.MakeFullUrl(text2);
			uri = new Uri(uriString);
		}
		string text3;
		string text4;
		if ((int)val.BaseType == 1)
		{
			text3 = (((int)val.BaseTemplate != 119) ? "Ribbon.Library" : "Ribbon.WikiPageTab");
			text4 = "WSSListAndLibrary";
		}
		else if ((int)val.BaseTemplate == 106)
		{
			text3 = "Ribbon.Calendar.Events";
			text4 = "WSSListAndLibrary";
		}
		else if ((int)val.BaseTemplate == 171)
		{
			text3 = "Ribbon.TasksList";
			text4 = "WSSListAndLibrary";
		}
		else
		{
			text3 = "Ribbon.List";
			text4 = "WSSListAndLibrary";
		}
		string text5 = uri.ToString();
		if (((UnsecuredLayoutsPageBase)this).Web.UIVersion > 3 && (int)val.BaseTemplate != 119)
		{
			text5 = SPUtilityInternal.AppendQueryStringParameterToUrl(text5, "InitialTabId", text3);
			text5 = SPUtilityInternal.AppendQueryStringParameterToUrl(text5, "VisibilityContext", text4);
		}
		if (flag)
		{
			try
			{
				val.EmailAlias = text;
				val.Update();
			}
			catch (Exception ex)
			{
				string text6 = ((!text5.StartsWith(((UnsecuredLayoutsPageBase)this).Web.Url, ignoreCase: true, CultureInfo.InvariantCulture)) ? string.Empty : text5.Substring(((UnsecuredLayoutsPageBase)this).Web.Url.Length));
				SPUtility.TransferToSuccessPage(SPResource.GetString("ListCreateSucceededButEmailFailed", new object[1] { SPUtility.EscapeForStringFormat(ex.Message) }), text6, (string)null, (string)null);
			}
		}
		if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<script type='text/javascript'>");
			stringBuilder.Append("window.frameElement.commonModalDialogClose(1, '");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncode(text5, false)));
			stringBuilder.Append("');");
			stringBuilder.Append("</script>");
			((Control)(object)this).Context.Response.Write(stringBuilder);
			((Control)(object)this).Context.Response.Flush();
			((Control)(object)this).Context.Response.End();
		}
		else
		{
			SPUtility.Redirect(text5, (SPRedirectFlags)0, ((Control)(object)this).Context);
		}
	}

	private NameValueCollection AddEntityPickerParams(NameValueCollection nvcollOriginal)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		NameValueCollection nameValueCollection = new NameValueCollection(nvcollOriginal);
		_ = entpick.PickedValue;
		if (entpick.PickedValue.Second == null || entpick.PickedValue.First == null)
		{
			throw new SPException(SPResource.GetString("MissingExternalContentType", new object[0]));
		}
		ILobSystemInstance first = entpick.PickedValue.First;
		IEntity second = entpick.PickedValue.Second;
		if (first != null && second != null)
		{
			IMethodInstance defaultMethod = BdcClientUtil.GetDefaultMethod(second, (MethodInstanceType)2);
			if (defaultMethod != null)
			{
				nameValueCollection["LobSystemInstance"] = ((IMetadataStruct)first).Name;
				nameValueCollection["EntityNamespace"] = ((IDataClass)second).Namespace;
				nameValueCollection["Entity"] = ((IMetadataStruct)second).Name;
				nameValueCollection["SpecificFinder"] = ((IMetadataStruct)defaultMethod).Name;
			}
		}
		return nameValueCollection;
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		if (!((Page)(object)this).IsPostBack && ListTemplate != null && (int)ListTemplate.Type == 106)
		{
			Guid guid = new Guid(GbwListFeatures.LookupId((SPListTemplateType)402));
			if (((UnsecuredLayoutsPageBase)this).Web.Features[guid] == null)
			{
				ULS.SendTraceTag(3441480u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "NewListPage::OnInit() Facilities list feature[{0}] not enabled on this web.", new object[1] { guid });
				ResourcePlaceHolder.Visible = false;
			}
			SPList resourceList = ResourceList;
			if (resourceList == null)
			{
				RadEnableResourceSelectorYes.Enabled = false;
				RadEnableResourceSelectorNo.Enabled = false;
			}
		}
		((UnsecuredLayoutsPageBase)this).OnInit(e);
	}
}
