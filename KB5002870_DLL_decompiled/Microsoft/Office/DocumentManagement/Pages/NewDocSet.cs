using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.DocumentManagement.DocumentSets;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.RecordsRepository;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.DocumentManagement.Pages;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class NewDocSet : LayoutsPageBase
{
	private static Guid s_guidUseSPResourcePath = new Guid("{55345273-4A82-4996-968F-D81B6B6B70DD}");

	protected PlaceHolder ListFormWebPartPlaceHolder;

	protected SPPageStatusSetter PageStatus;

	protected Literal windowTitleLiteral;

	protected Literal dlgTitleLiteral;

	protected InputFormCustomValidator ExistingDocSetValidator;

	protected Button btnOK;

	private SPWeb m_web;

	private SPList m_list;

	protected override void OnInit(EventArgs e)
	{
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Invalid comparison between Unknown and I4
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		m_web = SPControl.GetContextWeb(((Control)(object)this).Context);
		((SPSecurableObject)m_web).CheckPermissions((SPBasePermissions)4096);
		m_list = SPContext.Current.List;
		if (m_list == null)
		{
			m_list = m_web.Lists.GetList(new Guid(((Page)this).Request.QueryString.GetValues("List")[0]), true);
		}
		string text = ((Page)this).Request.QueryString.GetValues("ContentTypeId")[0];
		SPContentType val = null;
		string text2 = null;
		try
		{
			SPContentTypeId val2 = new SPContentTypeId(text);
			val = m_list.ContentTypes[val2];
			text2 = string.Format(CultureInfo.CurrentUICulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSetNew_Title, CultureInfo.CurrentUICulture), new object[1] { val.Name });
		}
		catch (ArgumentException)
		{
			text2 = (string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "DocSetNewPage_Title");
		}
		dlgTitleLiteral.Text = SPHttpUtility.HtmlEncode(text2);
		windowTitleLiteral.Text = SPHttpUtility.HtmlEncode(text2);
		if ((int)m_list.BaseType != 1 || m_list.TemplateFeatureId == DlcFeatureIds.TranslationManagement)
		{
			throw new SPException(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSetException_CreateOnlyInDocLib, CultureInfo.CurrentUICulture));
		}
		PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(m_web);
		if (publishingWeb != null && publishingWeb.PagesListId.Equals(m_list.ID))
		{
			throw new SPException(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSetException_DontCreateInPages, CultureInfo.CurrentUICulture));
		}
		AddListFormWebPart();
		EcmDocumentRoutingWeb ecmDocumentRoutingWeb = new EcmDocumentRoutingWeb(m_web);
		if (ecmDocumentRoutingWeb.IsRoutingEnabled)
		{
			SPList list = SPContext.Current.List;
			if ((ecmDocumentRoutingWeb.DropOffZone != null && ecmDocumentRoutingWeb.DropOffZone.ID == SPContext.Current.ListId) || (ecmDocumentRoutingWeb.EnforceRouting && IsTargetLibraryElevated(list.RootFolder.ServerRelativeUrl, ecmDocumentRoutingWeb.ContextWeb)))
			{
				PageStatus.AddStatus(DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.NewDocSetInforBar_TitleWithColon, CultureInfo.CurrentUICulture), DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.NewDocSetInforBar_RoutingWarning, CultureInfo.CurrentUICulture));
			}
		}
	}

	protected override void OnLoadComplete(EventArgs e)
	{
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Expected O, but got Unknown
		((LayoutsPageBase)this).OnLoadComplete(e);
		if (((Control)(object)this).Page.IsPostBack)
		{
			return;
		}
		ArrayList fieldControlCollection = SPContext.Current.FormContext.FieldControlCollection;
		MetadataDefaults metadataDefaults = new MetadataDefaults(m_list);
		string text = ((Page)this).Request.QueryString.GetValues("RootFolder")[0];
		string text2 = ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "NewDocSet.OnLoadCompleteKillSwitchId")) ? m_web.GetFolder(text).ServerRelativeUrl : m_web.GetFolder(SPResourcePath.FromDecodedUrl(text)).ServerRelativeUrl);
		string value = m_list.RootFolder.ServerRelativeUrl.Substring(0, m_list.RootFolder.ServerRelativeUrl.LastIndexOf('/'));
		foreach (object item in fieldControlCollection)
		{
			BaseFieldControl val = (BaseFieldControl)((item is BaseFieldControl) ? item : null);
			if (val == null || val == null || ((FieldMetadata)val).Field == null || !((Control)(object)val).Visible)
			{
				continue;
			}
			string internalName = ((FieldMetadata)val).Field.InternalName;
			string text3 = null;
			string text4 = text2;
			do
			{
				text3 = metadataDefaults.GetFieldDefault(text4, internalName);
				text4 = text4.Substring(0, text4.LastIndexOf('/'));
			}
			while (!text4.Equals(value) && text3 == null);
			if (text3 == null)
			{
				continue;
			}
			if (((FieldMetadata)val).Field is TaxonomyField taxonomyField)
			{
				if (((SPFieldLookup)taxonomyField).AllowMultipleValues)
				{
					TaxonomyFieldValueCollection value2 = new TaxonomyFieldValueCollection(text3);
					val.Value = value2;
				}
				else
				{
					TaxonomyFieldValue value3 = new TaxonomyFieldValue(text3);
					val.Value = value3;
				}
			}
			else if (((FieldMetadata)val).Field.TypeAsString == "DateTime")
			{
				if (string.Compare(text3, "[Today]", StringComparison.OrdinalIgnoreCase) == 0)
				{
					SPTimeZone timeZone = SPContext.GetContext(m_web).RegionalSettings.TimeZone;
					DateTime dateTime = timeZone.UTCToLocalTime(DateTime.UtcNow);
					DateTime dateTime2 = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, 0, 0, new GregorianCalendar());
					val.Value = dateTime2;
					continue;
				}
				try
				{
					DateTime dateTime3 = SPUtility.CreateSystemDateTimeFromXmlDataDateTimeFormat(text3);
					SPTimeZone timeZone2 = SPContext.GetContext(m_web).RegionalSettings.TimeZone;
					val.Value = timeZone2.UTCToLocalTime(dateTime3);
				}
				catch (FormatException)
				{
				}
			}
			else
			{
				val.Value = ((FieldMetadata)val).Field.GetFieldValue(text3);
			}
		}
		string text5 = ((Page)this).Request.QueryString.GetValues("ContentTypeId")[0];
		SPContentType val2 = m_list.ContentTypes[new SPContentTypeId(text5)];
		if (val2 == null || SPContext.Current.FormContext.CSRDefaultValuesCollection == null)
		{
			return;
		}
		foreach (SPField item2 in (SPBaseCollection)val2.Fields)
		{
			SPField val3 = item2;
			string fieldDefault = metadataDefaults.GetFieldDefault(text2, val3.InternalName);
			if (fieldDefault != null)
			{
				SPContext.Current.FormContext.CSRDefaultValuesCollection[val3.InternalName] = fieldDefault;
			}
		}
	}

	private void AddListFormWebPart()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ListFormWebPart val = new ListFormWebPart();
		((Control)(object)val).ID = "idDocSetDisplayFormWebPart";
		((IListWebPart)val).ListId = m_list.ID;
		((IListWebPart)val).PageType = (PAGETYPE)8;
		((Part)(object)val).ChromeType = PartChromeType.None;
		SPContext.Current.FormContext.SetListFormWebPart(val);
		ListFormWebPartPlaceHolder.Controls.Add((Control)(object)val);
		val.EnsureFormPostback();
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("if (SPClientForms.ClientFormManager.SubmitClientForm('");
			stringBuilder.Append(((WebPart)val).Qualifier);
			stringBuilder.Append("')) return false;");
			btnOK.OnClientClick += stringBuilder.ToString();
		}
	}

	public void OKBtn_Click(object sender, EventArgs e)
	{
		//IL_050a: Expected O, but got Unknown
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Expected O, but got Unknown
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_0487: Unknown result type (might be due to invalid IL or missing references)
		//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_04af: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Expected O, but got Unknown
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Expected O, but got Unknown
		//IL_054d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0554: Expected O, but got Unknown
		//IL_05cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d6: Expected O, but got Unknown
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Expected O, but got Unknown
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Expected O, but got Unknown
		BeginStatefulOperation val = null;
		if (!((Control)(object)this).Page.IsValid)
		{
			return;
		}
		ArrayList cSRFieldValueCollection = SPContext.Current.FormContext.CSRFieldValueCollection;
		ArrayList fieldControlCollection = SPContext.Current.FormContext.FieldControlCollection;
		SPContentTypeId id = default(SPContentTypeId);
		((SPContentTypeId)(ref id))._002Ector(((Page)this).Request.QueryString.GetValues("ContentTypeId")[0]);
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		SPFolder parentFolder = ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "NewDocSet.OKBtn_ClickSwitchId")) ? contextWeb.GetFolder(((Page)this).Request.QueryString.GetValues("RootFolder")[0]) : contextWeb.GetFolder(SPResourcePath.FromDecodedUrl(((Page)this).Request.QueryString.GetValues("RootFolder")[0])));
		Hashtable hashtable = new Hashtable();
		Hashtable hashtable2 = new Hashtable();
		if (cSRFieldValueCollection != null)
		{
			foreach (object item in cSRFieldValueCollection)
			{
				if (item is Pair { First: not null, Second: not null } pair)
				{
					object first = pair.First;
					SPField val2 = (SPField)((first is SPField) ? first : null);
					object obj = null;
					object obj2 = null;
					if (val2 is SPFieldNumber || val2 is SPFieldCurrency || val2 is SPFieldDateTime)
					{
						obj = pair.Second;
						obj2 = pair.Second;
					}
					else
					{
						obj = ((!(val2.FieldValueType == typeof(TaxonomyFieldValue)) && !(val2.FieldValueType == typeof(TaxonomyFieldValueCollection))) ? pair.Second.ToString() : pair.Second);
						obj2 = pair.Second.ToString();
					}
					if (!hashtable.ContainsKey(val2.StaticName))
					{
						hashtable.Add(val2.StaticName, obj);
						hashtable2.Add(val2.StaticName, obj2);
					}
				}
			}
		}
		foreach (object item2 in fieldControlCollection)
		{
			if (!(item2 is BaseFieldControl))
			{
				continue;
			}
			BaseFieldControl val3 = (BaseFieldControl)item2;
			if (val3 == null || ((FieldMetadata)val3).Field == null || (val3.Value == null && !(val3 is BusinessDataFieldControl)) || !((Control)(object)val3).Visible)
			{
				continue;
			}
			if (val3 is BusinessDataFieldControl)
			{
				SPBusinessDataField val4 = (SPBusinessDataField)((FieldMetadata)val3).Field;
				BusinessDataFieldControl val5 = (BusinessDataFieldControl)val3;
				string[] secondaryFieldsNames = val4.GetSecondaryFieldsNames();
				string property = ((SPField)val4).GetProperty("SecondaryFieldWssNames");
				string[] array = BdcSplitStrings(property);
				if (secondaryFieldsNames == null || array == null || array.Length != secondaryFieldsNames.Length)
				{
					continue;
				}
				PickerEntity val6 = null;
				foreach (Control control in ((Control)(object)val5).Controls)
				{
					ItemPicker val7 = (ItemPicker)control;
					if (val7 != null)
					{
						if (((EntityEditor)val7).Entities.Count > 0)
						{
							val6 = (PickerEntity)((EntityEditor)val7).Entities[0];
						}
						break;
					}
				}
				if (val6 == null)
				{
					continue;
				}
				for (int i = 0; i < array.Length; i++)
				{
					string key = array[i];
					string key2 = HttpUtility.UrlDecode(secondaryFieldsNames[i]);
					hashtable.Add(key, val6.EntityData[key2]);
				}
				hashtable.Add(((SPField)val4).RelatedField, val6.Key);
				if (val3.Value == null || string.IsNullOrEmpty(val3.Value.ToString()))
				{
					hashtable.Add(((FieldMetadata)val3).Field.StaticName, "");
					hashtable2.Add(((FieldMetadata)val3).Field.StaticName, "");
				}
			}
			if (!hashtable.ContainsKey(((FieldMetadata)val3).Field.StaticName))
			{
				hashtable.Add(((FieldMetadata)val3).Field.StaticName, val3.Value);
				hashtable2.Add(((FieldMetadata)val3).Field.StaticName, val3.Value.ToString());
			}
		}
		EcmDocumentRoutingWeb routingWeb = new EcmDocumentRoutingWeb(contextWeb);
		SPFolder val8 = CheckForRedirection(routingWeb, hashtable2, id);
		if (val8 != null)
		{
			parentFolder = val8;
			m_list = contextWeb.Lists[val8.ParentListId];
			SPContentType val9 = contextWeb.AvailableContentTypes[((SPContentTypeId)(ref id)).Parent];
			id = m_list.ContentTypes[val9.Name].Id;
		}
		SPListItem listItem = null;
		try
		{
			if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "DocumentSet.CreateKillSwitch"))
			{
				SPResourcePath newDocSetPath = GetNewDocSetPath();
				listItem = DocumentSet.CreateListItem(parentFolder, newDocSetPath, hashtable, id, null);
			}
			else
			{
				string newDocSetName = GetNewDocSetName();
				listItem = DocumentSet.CreateListItem(parentFolder, newDocSetName, hashtable, id, null);
			}
		}
		catch (SPListDataValidationException ex)
		{
			SPListDataValidationException ex2 = ex;
			HandleListDataValidationException(ex2, SPContext.Current);
			return;
		}
		if (listItem == null)
		{
			return;
		}
		string text = ((Page)this).Request.QueryString["Sync"];
		if (text == "1")
		{
			SPLongOperation val10 = new SPLongOperation((Page)(object)this);
			try
			{
				val10.Begin();
				DocumentSet documentSet = DocumentSet.Provision(provisionDefaultContent: true, null, listItem);
				string welcomePageUrl = documentSet.WelcomePageUrl;
				if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
				{
					val10.EndScript("window.frameElement.navigateParent('" + SPHttpUtility.EcmaScriptStringLiteralEncode(welcomePageUrl) + "');");
				}
				val10.End(welcomePageUrl, (SPRedirectFlags)0, ((Control)(object)this).Context, (string)null);
				return;
			}
			finally
			{
				((IDisposable)val10)?.Dispose();
			}
		}
		string progressHtml = DocumentSet.ProgressHtml;
		if (val == null)
		{
			val = (BeginStatefulOperation)delegate(SPStatefulLongOperation longOperation)
			{
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0026: Expected O, but got Unknown
				DocumentSet docset = null;
				longOperation.Run((RunStatefulOperation)delegate(SPLongOperationState longOperationState)
				{
					string statusText = DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.DocSetCreateProgress_Create, CultureInfo.CurrentUICulture);
					if (longOperationState != null)
					{
						longOperationState.Status = string.Empty;
						DocumentSet.UpdateProgressText(longOperationState, statusText);
					}
					docset = DocumentSet.Provision(provisionDefaultContent: true, longOperationState, listItem);
				});
				string welcomePageUrl2 = docset.WelcomePageUrl;
				if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
				{
					((SPLongOperation)longOperation).EndScript("window.frameElement.navigateParent('" + SPHttpUtility.EcmaScriptStringLiteralEncode(welcomePageUrl2) + "');");
				}
				if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "2/28/2017", "DocumentSet.CreateKillSwitch"))
				{
					((SPLongOperation)longOperation).End(welcomePageUrl2, (SPRedirectFlags)64, ((Control)(object)this).Context, (string)null);
				}
				else
				{
					((SPLongOperation)longOperation).End(welcomePageUrl2, (SPRedirectFlags)0, ((Control)(object)this).Context, (string)null);
				}
			};
		}
		SPStatefulLongOperation.Begin("", progressHtml, val);
	}

	private static void HandleListDataValidationException(SPListDataValidationException ex, SPContext itemContext)
	{
		SPFormContext formContext = itemContext.FormContext;
		formContext.ShowFormValidationErrors(ex);
	}

	private static string[] BdcSplitStrings(string combinedEncoded)
	{
		char c = ' ';
		string[] array = null;
		ArrayList arrayList = new ArrayList();
		if ("0" == combinedEncoded)
		{
			array = new string[0];
		}
		else
		{
			try
			{
				string text = SPHttpUtility.UrlKeyValueDecode(combinedEncoded);
				string[] array2 = text.Split(new char[1] { c }, StringSplitOptions.None);
				int result = 0;
				if (array2 == null || !int.TryParse(array2[array2.Length - 1], NumberStyles.Integer, CultureInfo.InvariantCulture, out result))
				{
					throw new ArgumentException(string.Empty, "combinedEncoded");
				}
				int num = text.LastIndexOf(c);
				string text2 = text.Substring(result, num - result);
				int length = text2.Length;
				int num2 = 0;
				int num3 = 0;
				while (num3 < length)
				{
					string text3 = array2[num2];
					int result2 = 1;
					if (text3 != null && text3.Length == 0)
					{
						arrayList.Add(null);
					}
					else
					{
						if (!int.TryParse(text3, NumberStyles.Integer, CultureInfo.InvariantCulture, out result2))
						{
							throw new ArgumentException(string.Empty, "combinedEncoded");
						}
						arrayList.Add(text2.Substring(num3, result2 - 1));
					}
					num3 += result2;
					num2++;
				}
				array = new string[arrayList.Count];
				arrayList.CopyTo(array);
			}
			catch
			{
				array = null;
			}
		}
		return array;
	}

	private SPFolder CheckForRedirection(EcmDocumentRoutingWeb routingWeb, Hashtable properties, SPContentTypeId ctid)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		SPFolder val = null;
		if (routingWeb.IsRoutingEnabled)
		{
			SPList list = SPContext.Current.List;
			if ((routingWeb.DropOffZone != null && routingWeb.DropOffZone.ID == SPContext.Current.ListId) || (routingWeb.EnforceRouting && IsTargetLibraryElevated(list.RootFolder.ServerRelativeUrl, routingWeb.ContextWeb)))
			{
				string name = list.ContentTypes[ctid].Name;
				properties.Add("_ComparableContentTypeName", name);
				routingWeb.Router.GetFinalRoutingDestinationFolder(properties, out var resultProps);
				properties.Remove("_ComparableContentTypeName");
				if (resultProps.IsExternalRouter)
				{
					string text = (string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "DocSetNew_CannotCreateByExternalRouter");
					SPUtility.TransferToErrorPage(text);
					return null;
				}
				val = (resultProps.TargetFound ? resultProps.FolderFinal : null);
				if (val == null || string.Compare(val.Url, routingWeb.DropOffZone.RootFolder.Url, StringComparison.OrdinalIgnoreCase) == 0)
				{
					SPUtility.TransferToErrorPage((string)((TemplateControl)this).GetGlobalResourceObject("dlcdm", "DocSetNew_CannotCreateInDropOffList"));
					return null;
				}
			}
		}
		return val;
	}

	private static bool IsTargetLibraryElevated(string listUrl, SPWeb web)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		bool isTarget = false;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			SPSite val = new SPSite(web.Site.ID);
			try
			{
				SPWeb val2 = val.OpenWeb(web.ServerRelativeUrl);
				try
				{
					EcmDocumentRoutingWeb ecmDocumentRoutingWeb = new EcmDocumentRoutingWeb(val2);
					isTarget = ecmDocumentRoutingWeb.RoutingRuleCollection.IsTargetLibrary(listUrl);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		return isTarget;
	}

	private static SPResourcePath GetNewDocSetPath()
	{
		string newDocSetName = GetNewDocSetName();
		return SPResourcePath.FromLegacyUrl(newDocSetName);
	}

	private static string GetNewDocSetName()
	{
		string text = string.Empty;
		if (SPContext.Current.FormContext.CSRFieldValueCollection != null)
		{
			foreach (object item in SPContext.Current.FormContext.CSRFieldValueCollection)
			{
				if (item is Pair { First: not null } pair)
				{
					object first = pair.First;
					SPField val = (SPField)((first is SPField) ? first : null);
					if (val.InternalName.Equals("FileLeafRef", StringComparison.OrdinalIgnoreCase))
					{
						text = pair.Second as string;
					}
				}
			}
		}
		else
		{
			foreach (object item2 in SPContext.Current.FormContext.FieldControlCollection)
			{
				BaseFieldControl val2 = (BaseFieldControl)((item2 is BaseFieldControl) ? item2 : null);
				if (val2 != null && ((FieldMetadata)val2).Field != null && ((FieldMetadata)val2).Field.InternalName.Equals("FileLeafRef", StringComparison.OrdinalIgnoreCase))
				{
					text = val2.Value as string;
					if (!string.IsNullOrEmpty(text))
					{
						break;
					}
				}
			}
		}
		return text;
	}

	protected void ExistingDocumentSetValidation(object source, ServerValidateEventArgs args)
	{
		SPResourcePath newDocSetPath = GetNewDocSetPath();
		string decodedUrl = newDocSetPath.DecodedUrl;
		if (!SPResourcePath.IsNullOrEmpty(newDocSetPath))
		{
			SPFolder val = ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "NewDocSet.ExistingDocumentSetValidationSwitchId")) ? m_web.GetFolder(((Page)this).Request.QueryString.GetValues("RootFolder")[0]) : m_web.GetFolder(SPResourcePath.FromDecodedUrl(((Page)this).Request.QueryString.GetValues("RootFolder")[0])));
			SPFolder folder;
			if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(s_guidUseSPResourcePath, "12/31/2016", "NewDocSet.ExistingDocumentSetValidationSwitchId"))
			{
				args.IsValid = !SPFolderHierarchy.TryGetFolderByPath(m_web, SPUrlUtility.CombineUrl(val.ServerRelativePath, newDocSetPath), fCheckIfExists: true, out folder);
			}
			else
			{
				args.IsValid = !SPFolderHierarchy.TryGetFolderByUrl(m_web, SPUrlUtility.CombineUrl(val.ServerRelativeUrl, decodedUrl), fCheckIfExists: true, out folder);
			}
			if (!args.IsValid)
			{
				((BaseValidator)(object)ExistingDocSetValidator).ErrorMessage = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, DocumentManagementResourceManager.GetString(DocumentManagementResourceManager.Ids.NewDocSet_ErrorMessage_SetAlreadyExists, CultureInfo.CurrentUICulture), new object[1] { decodedUrl }));
			}
		}
	}
}
