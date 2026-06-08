using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.Search;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Guid("FB208A22-9E5C-47CD-909A-247648310DD0")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:SearchBoxEx")]
public class PeopleSearchBoxEx : SearchBoxEx, INamingContainer
{
	internal class PropertyDetail
	{
		private string _Name;

		private string _DisplayName;

		private string _PropertyUri;

		private string _ManagedSearchPropertyName;

		public List<PropertyDetail> EffectiveProperties = new List<PropertyDetail>();

		public bool HasEffectiveProperties => EffectiveProperties.Count > 0;

		public string Name
		{
			get
			{
				return _Name;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					throw new ArgumentOutOfRangeException("Name");
				}
				_Name = value;
			}
		}

		public string DisplayName
		{
			get
			{
				return _DisplayName;
			}
			set
			{
				_DisplayName = value;
			}
		}

		public string Uri
		{
			get
			{
				return _PropertyUri;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					throw new ArgumentOutOfRangeException("PropertyUri");
				}
				_PropertyUri = value;
			}
		}

		public string ManagedName
		{
			get
			{
				return _ManagedSearchPropertyName;
			}
			set
			{
				_ManagedSearchPropertyName = value;
			}
		}

		public PropertyDetail(string Name, string DisplayName, string PropertyUri, string ManagedName)
		{
			this.Name = Name;
			this.DisplayName = DisplayName;
			Uri = PropertyUri;
			this.ManagedName = ManagedName;
			if (string.IsNullOrEmpty(this.ManagedName))
			{
				this.ManagedName = Name;
			}
		}
	}

	private const string SearchOptionsShowLinkID = "PSB_Show";

	private const string SearchOptionsHideLinkID = "PSB_Hide";

	private const string DefaultPropertiesXml = "\r\n<Properties>\r\n   <Property Name=\"LastName\" ManagedName=\"LastName\" ProfileURI=\"urn:schemas-microsoft-com:sharepoint:portal:profile:LastName\"/>\r\n   <Property Name=\"FirstName\" ManagedName=\"FirstName\" ProfileURI=\"urn:schemas-microsoft-com:sharepoint:portal:profile:FirstName\"/>\r\n   <Property Name=\"JobTitle\" ManagedName=\"JobTitle\" ProfileURI=\"urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-JobTitle\"/>\r\n   <Property Name=\"PersonKeywords\" ManagedName=\"PersonKeywords\" ProfileURI=\"urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-PersonKeywords\">\r\n      <EffectiveProperty Name=\"Responsibility\" ManagedName=\"Responsibility\" ProfileURI=\"urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-Responsibility\"/>\r\n      <EffectiveProperty Name=\"Skills\" ManagedName=\"Skills\" ProfileURI=\"urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-Skills\"/>\r\n      <EffectiveProperty Name=\"Interests\" ManagedName=\"Interests\" ProfileURI=\"urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-Interests\"/>\r\n   </Property>\r\n</Properties>";

	private const string PropertyControlIDPrefix = "PSB_ProfProp_";

	private const string PropertyLabelControlIDPrefix = "PSB_LabelProfProp_";

	private ArrayList alPropValueClientIds = new ArrayList();

	private List<PropertyDetail> alPropDetail = new List<PropertyDetail>();

	private bool blnshowSearchOptions = true;

	private Dictionary<string, PropertyDetail> PropertiesDictionary = new Dictionary<string, PropertyDetail>();

	private HtmlGenericControl ShowSearchOptionsLink;

	private HtmlGenericControl HideSearchOptionsLink;

	private Dictionary<string, string> displayNameMapping;

	private string mPropertiesXml = string.Empty;

	private bool honorUseSiteDefaults;

	private Dictionary<string, string> DisplayNameMapping
	{
		get
		{
			if (displayNameMapping == null)
			{
				displayNameMapping = new Dictionary<string, string>(22, StringComparer.OrdinalIgnoreCase);
				displayNameMapping.Add("urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-PersonKeywords", StringResourceManager.GetString((LocStringId)7674));
				displayNameMapping.Add("urn:schemas-microsoft-com:sharepoint:portal:profile:QuickLinks", StringResourceManager.GetString((LocStringId)6578));
				displayNameMapping.Add("urn:schemas-microsoft-com:sharepoint:portal:profile:AccountName", StringResourceManager.GetString("ProfileDBLoc_Property_AccountName"));
				displayNameMapping.Add("urn:schemas-microsoft-com:sharepoint:portal:profile:FirstName", StringResourceManager.GetString("ProfileDBLoc_Property_FirstName"));
				displayNameMapping.Add("urn:schemas-microsoft-com:sharepoint:portal:profile:LastName", StringResourceManager.GetString("ProfileDBLoc_Property_LastName"));
				displayNameMapping.Add("urn:schemas-microsoft-com:sharepoint:portal:profile:PreferredName", StringResourceManager.GetString("ProfileDBLoc_Property_PreferredName"));
				displayNameMapping.Add("urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-PhoneticDisplayName", StringResourceManager.GetString("ProfileDBLoc_Property_PhoneticDisplayName"));
				displayNameMapping.Add("urn:schemas-microsoft-com:sharepoint:portal:profile:WorkPhone", StringResourceManager.GetString("ProfileDBLoc_Property_WorkPhone"));
				displayNameMapping.Add("urn:schemas-microsoft-com:sharepoint:portal:profile:WorkEmail", StringResourceManager.GetString("ProfileDBLoc_Property_WorkEmail"));
				displayNameMapping.Add("urn:schemas-microsoft-com:sharepoint:portal:profile:Office", StringResourceManager.GetString("ProfileDBLoc_Property_Office"));
				displayNameMapping.Add("urn:schemas-microsoft-com:sharepoint:portal:profile:Title", StringResourceManager.GetString("ProfileDBLoc_Property_Title"));
				displayNameMapping.Add("urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-JobTitle", StringResourceManager.GetString("ProfileDBLoc_Property_JobTitle"));
				displayNameMapping.Add("urn:schemas-microsoft-com:sharepoint:portal:profile:Department", StringResourceManager.GetString("ProfileDBLoc_Property_Department"));
				displayNameMapping.Add("urn:schemas-microsoft-com:sharepoint:portal:profile:AboutMe", StringResourceManager.GetString("ProfileDBLoc_Property_AboutMe"));
				displayNameMapping.Add("urn:schemas-microsoft-com:sharepoint:portal:profile:UserName", StringResourceManager.GetString("ProfileDBLoc_Property_UserName"));
				displayNameMapping.Add("urn:schemas-microsoft-com:sharepoint:portal:profile:CellPhone", StringResourceManager.GetString("ProfileDBLoc_Property_CellPhone"));
				displayNameMapping.Add("urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-PastProjects", StringResourceManager.GetString("ProfileDBLoc_Property_PastProjects"));
				displayNameMapping.Add("urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-School", StringResourceManager.GetString("ProfileDBLoc_Property_School"));
				displayNameMapping.Add("urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-Responsibility", StringResourceManager.GetString("ProfileDBLoc_Property_Responsibility"));
				displayNameMapping.Add("urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-Skills", StringResourceManager.GetString("ProfileDBLoc_Property_Skills"));
				displayNameMapping.Add("urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-Interests", StringResourceManager.GetString("ProfileDBLoc_Property_Interests"));
				displayNameMapping.Add("urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-Location", StringResourceManager.GetString("ProfileDBLoc_Property_Location"));
				displayNameMapping.Add("urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-SipAddress", StringResourceManager.GetString("ProfileDBLoc_Property_SIP"));
			}
			return displayNameMapping;
		}
	}

	protected override string DefaultResultsPage
	{
		get
		{
			if (SPUtility.ContextCompatibilityLevel >= 15)
			{
				return "14/PeopleResults.aspx";
			}
			return "PeopleResults.aspx";
		}
	}

	[Browsable(true)]
	[Resources("PeopleSearchBoxExToolPart_ShowSearchOptions_Text", "", "PeopleSearchBoxExToolPart_ShowSearchOptions_Text")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool ShowSearchOptions
	{
		get
		{
			return blnshowSearchOptions;
		}
		set
		{
			blnshowSearchOptions = value;
		}
	}

	[Browsable(true)]
	[Resources("PeopleSearchBoxExToolPart_Properties_Text", "", "PeopleSearchBoxExToolPart_Properties_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string Properties
	{
		get
		{
			return mPropertiesXml;
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				ValidatePropertiesXml(value);
				mPropertiesXml = value;
			}
		}
	}

	[Browsable(false)]
	[DefaultValue(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool HonorUseSiteDefaults
	{
		get
		{
			return honorUseSiteDefaults;
		}
		set
		{
			honorUseSiteDefaults = value;
		}
	}

	[Browsable(false)]
	[DefaultValue(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool UseSiteDefaults
	{
		get
		{
			return ((SearchBoxEx)this).UseSiteDefaults;
		}
		set
		{
			((SearchBoxEx)this).UseSiteDefaults = value;
		}
	}

	protected override void OnInit(object sender, EventArgs e)
	{
		((SearchBoxEx)this).OnInit(sender, e);
		if (!HonorUseSiteDefaults && !(((Control)(object)this).Page is IPersonalPage) && SPContext.Current != null)
		{
			((SearchBoxEx)this).UseSiteDefaults = true;
			SPWeb web = SPContext.Current.Web;
			if (!SearchCommon.IsLayoutsRequest() && web != null && (string.Compare(web.WebTemplate, "SRCHCEN", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(web.WebTemplate, "SRCHCENTERLITE", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(web.WebTemplate, "SRCHCENTERFAST", StringComparison.OrdinalIgnoreCase) == 0))
			{
				((SearchBoxEx)this).UseSiteDefaults = false;
			}
		}
	}

	protected override void OnPreRender(object sender, EventArgs e)
	{
		((SearchBoxEx)this).OnPreRender(sender, e);
		if (SPContext.Current.Web.UIVersion >= 4)
		{
			CssRegistration.Register("Themable/search.css");
		}
		else
		{
			CssRegistration.Register("Themable/portal.css");
		}
		if (!ShowSearchOptions)
		{
			return;
		}
		string text = "\r\n                function TabToElement(ev, toElmId)\r\n                {\r\n                    var k = ev.keyCode ? ev.keyCode : ev.rawEvent.keyCode;\r\n                    if (k == Sys.UI.Key.tab)\r\n                    {\r\n                        var toElm = $get(toElmId);\r\n                        if (toElm)\r\n                        {\r\n                            toElm.focus();\r\n                            ev.cancelBubble = true;     \r\n                            ev.returnValue = false;\r\n                            return false;\r\n                        }\r\n                    }\r\n                }\r\n\r\n                function ToggleTeaser(curID, otherID, divID, firstCtrlID, show)\r\n                {\r\n                    var qb = document.getElementById(divID);\r\n                    if(show)\r\n                    {                        \r\n                        var srchBox = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(base.m_searchKeyWordTextBox.ClientID) + "');\r\n                        var preSibID = '';\r\n                        if (qb.previousSibling)\r\n                        {\r\n                            preSibID = qb.previousSibling.id;\r\n                        }\r\n                        if (preSibID != srchBox.id)\r\n                        {\r\n                            var parent = srchBox.parentNode;\r\n                            if (parent)\r\n                            {                                \r\n                                var parentSibling = parent.nextSibling;\r\n                                if (parentSibling)\r\n                                {                                    \r\n                                    qb.style.width = parent.offsetWidth + parentSibling.offsetWidth + 'px';\r\n                                }\r\n                                else\r\n                                {\r\n                                    qb.style.width = parent.offsetWidth + 'px';\r\n                                }                                \r\n                                parent.insertBefore(qb, srchBox.nextSibling);        \r\n                            }\r\n                        }\r\n                        qb.style.display = 'block';\r\n                        document.getElementById('__IsSearchOptionsExpanded__').value = '1';\r\n                    }\r\n                    else\r\n                    {\r\n                        qb.style.display = 'none';\r\n                        document.getElementById('__IsSearchOptionsExpanded__').value = '';\r\n                    }\r\n                    var currentElem = document.getElementById(curID);\r\n                    if(currentElem != null)\r\n                    {\r\n                        currentElem.style.display = 'none';\r\n                    }\r\n                    var otherElem = document.getElementById(otherID);\r\n                    if(otherElem != null)\r\n                    {\r\n                        otherElem.style.display = '';\r\n                        otherElem.focus();\r\n                    }\r\n                    if(show)\r\n                    {\r\n                        var firstCtrl = document.getElementById(firstCtrlID);\r\n                        if(firstCtrl != null)\r\n                        {\r\n                            firstCtrl.focus();\r\n                        }\r\n                    }                    \r\n                }\r\n                \r\n                function AddSearchoptionsToQuery()\r\n                {\r\n                    var q = '';\r\n                    var ctrl;";
		IEnumerator enumerator = alPropDetail.GetEnumerator();
		if (enumerator != null)
		{
			foreach (string alPropValueClientId in alPropValueClientIds)
			{
				if (!enumerator.MoveNext())
				{
					ULS.SendTraceTag(926508908u, ULSCat.msoulscat_searchboxex_cs, ULSTraceLevel.High, "For all controls in the teaser UI, there should be a corresponding entry in the alPropDetail array list for the property name");
				}
				else if (!(enumerator.Current is PropertyDetail propertyDetail) || string.IsNullOrEmpty(propertyDetail.ManagedName))
				{
					ULS.SendTraceTag(926508909u, ULSCat.msoulscat_searchboxex_cs, ULSTraceLevel.High, "For all controls in the teaser UI, there should be a non null and non empty property name. This should not happen.");
				}
				else if (propertyDetail.HasEffectiveProperties && propertyDetail.EffectiveProperties != null)
				{
					string text3 = "(";
					int num = 0;
					foreach (PropertyDetail effectiveProperty in propertyDetail.EffectiveProperties)
					{
						if (effectiveProperty != null)
						{
							if (num != 0)
							{
								text3 += " OR ";
							}
							num = checked(num + 1);
							text3 = text3 + SPHttpUtility.EcmaScriptStringLiteralEncode(effectiveProperty.ManagedName) + ":\"' + ctrlValue + '\"";
						}
					}
					text3 += ")";
					string text4 = text;
					text = text4 + "\r\n                    ctrl = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(alPropValueClientId) + "');\r\n                    if(ctrl != null && ctrl.value != null)\r\n                    {\r\n                        var ctrlValue = ctrl.value.replace(/\"/g, '');\r\n                        ctrlValue = ctrlValue.trim();\r\n                        if (ctrlValue.length > 0)\r\n                        {\r\n                            if(q == '')\r\n                            {               \r\n                                q = '" + text3 + "';\r\n                            }\r\n                            else\r\n                            {\r\n                                q += ' " + text3 + "';                             \r\n                            }\r\n                            ctrl.value = '';\r\n                        }\r\n                    }\r\n                    ";
				}
				else
				{
					string text5 = text;
					text = text5 + "\r\n                    ctrl = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(alPropValueClientId) + "');\r\n                    if(ctrl != null && ctrl.value != null)\r\n                    {\r\n                        var ctrlValue = ctrl.value.replace(/\"/g, '');\r\n                        ctrlValue = ctrlValue.trim();\r\n\r\n                        if (ctrlValue.length > 0)\r\n                        {\r\n                            if(q == '')\r\n                            {               \r\n                                q = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(propertyDetail.ManagedName) + ":\"' + ctrlValue + '\"';\r\n                            }\r\n                            else\r\n                            {\r\n                                q += ' " + SPHttpUtility.EcmaScriptStringLiteralEncode(propertyDetail.ManagedName) + ":\"' + ctrlValue + '\"';\r\n                            }\r\n                            ctrl.value = '';\r\n                        }\r\n                    }\r\n                    ";
				}
			}
		}
		string format = "\r\n                 var searchbox = document.getElementById('{0}');\r\n                 if(q != null && q != '')\r\n                 {{\r\n                    if(searchbox != null && searchbox.value != '')\r\n                       searchbox.value += ' ' + q;\r\n                    else\r\n                       searchbox.value = q;\r\n                 }}";
		text += string.Format(CultureInfo.InvariantCulture, format, new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(base.m_searchKeyWordTextBox.ClientID) });
		text += "\r\n                }\r\n            ";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "__SearchTeaserUI__", text);
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "__IsSearchOptionsExpanded__", "");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("PeopleSearchBoxEx.CreateChildControls");
		try
		{
			((SearchBoxEx)this).CreateChildControls();
			if (!ShowSearchOptions)
			{
				return;
			}
			string text = string.Empty;
			string empty = string.Empty;
			TableRow tableRow = null;
			bool flag = false;
			if (SPContext.Current != null && !SPContext.Current.IsDesignTime && ((Control)(object)this).Page.IsPostBack && !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "__IsSearchOptionsExpanded__", (SPRequestParameterSource)1)))
			{
				flag = true;
			}
			HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
			((Control)(object)this).Controls.Add(htmlGenericControl);
			htmlGenericControl.ID = "PSB_OptionsOuterContainer";
			htmlGenericControl.Attributes.Add("class", "psrch-OptionsOuterContainer");
			if (!flag)
			{
				htmlGenericControl.Attributes.Add("style", "display:none;");
			}
			empty = htmlGenericControl.ClientID;
			HtmlGenericControl htmlGenericControl2 = new HtmlGenericControl("div");
			htmlGenericControl.Controls.Add(htmlGenericControl2);
			htmlGenericControl2.ID = "PSB_OptionsContainer";
			htmlGenericControl2.Attributes.Add("class", "psrch-OptionsContainer");
			Table table = new Table();
			htmlGenericControl2.Controls.Add(table);
			table.Attributes.Add("class", "psrch-OptionsLayoutTable");
			table.Attributes.Add("cellpadding", "0px");
			table.Attributes.Add("cellspacing", "0px");
			tableRow = new TableRow();
			table.Controls.Add(tableRow);
			TableCell tableCell = new TableCell();
			tableRow.Controls.Add(tableCell);
			tableCell.Attributes.Add("class", "psrch-OptionsTitle");
			tableCell.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6579));
			TableCell tableCell2 = new TableCell();
			tableRow.Controls.Add(tableCell2);
			tableCell2.Attributes.Add("class", "psrch-OptionsClose");
			IEnumerable renderedProps = GetRenderedProps();
			bool flag2 = true;
			Control control = null;
			foreach (string item in renderedProps)
			{
				string labelText = string.Empty;
				TableCell tableCell3 = null;
				TableCell tableCell4 = null;
				Label label = null;
				PropertyDetail propertyDetail = PropertiesDictionary[item];
				SearchFeaturesUtility.ConfirmNotNull(propertyDetail, "propDetail");
				tableRow = new TableRow();
				table.Controls.Add(tableRow);
				tableCell3 = new TableCell();
				tableRow.Cells.Add(tableCell3);
				tableCell3.Attributes.Add("class", "psrch-OptionsLabelField");
				tableCell4 = new TableCell();
				tableRow.Cells.Add(tableCell4);
				tableCell4.Attributes.Add("class", "psrch-OptionsValueField");
				label = GetPropertyLabel(propertyDetail, out labelText);
				tableCell3.Controls.Add(label);
				control = GetPropertyValueControl(propertyDetail, labelText);
				tableCell4.Controls.Add(control);
				if (control is TextBoxLoc)
				{
					label.AssociatedControlID = control.ID;
				}
				if (flag2)
				{
					text = control.ClientID;
					flag2 = false;
				}
				alPropValueClientIds.Add(control.ClientID);
			}
			if (control is WebControl webControl && base.m_searchKeyWordTextBox != null)
			{
				webControl.Attributes.Add("onkeydown", "TabToElement(event, '" + SPHttpUtility.EcmaScriptStringLiteralEncode(base.m_searchKeyWordTextBox.ClientID) + "')");
			}
			if (ShowSearchOptionsLink != null && HideSearchOptionsLink != null)
			{
				string format = "javascript:ToggleTeaser('{0}','{1}', '{2}','{3}',{4});";
				string value = string.Format(CultureInfo.InvariantCulture, format, SPHttpUtility.EcmaScriptStringLiteralEncode(ShowSearchOptionsLink.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(HideSearchOptionsLink.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(empty), SPHttpUtility.EcmaScriptStringLiteralEncode(text), "true");
				string value2 = string.Format(CultureInfo.InvariantCulture, format, SPHttpUtility.EcmaScriptStringLiteralEncode(HideSearchOptionsLink.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(ShowSearchOptionsLink.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(empty), SPHttpUtility.EcmaScriptStringLiteralEncode(text), "false");
				ShowSearchOptionsLink.Attributes.Add("href", value);
				HideSearchOptionsLink.Attributes.Add("href", value2);
				HtmlGenericControl htmlGenericControl3 = new HtmlGenericControl("a");
				htmlGenericControl3.ID = "PSB_OptionsClose";
				htmlGenericControl3.InnerHtml = "<img src=\"/_layouts/images/close_rest_dark.gif\" alt=\"" + HttpEncodingUtility.HtmlAttributeEncode(StringResourceManager.GetString((LocStringId)5785)) + "\" />";
				htmlGenericControl3.Attributes.Add("title", StringResourceManager.GetString((LocStringId)5785));
				htmlGenericControl3.Attributes.Add("href", value2);
				tableCell2.Controls.Add(htmlGenericControl3);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal override void CreateAdvanceSearchLink(TableRow row, string keyword, ref int colsRest)
	{
		if (!ShowSearchOptions && !((SearchBoxEx)this).ShowPerferenceLink)
		{
			return;
		}
		TableCell tableCell = new TableCell();
		tableCell.Attributes.Add("class", "ms-sbcell ms-sblink");
		row.Cells.Add(tableCell);
		if (((SearchBoxEx)this).ShowPerferenceLink)
		{
			string text = "/_layouts/EditUserPref.aspx?Source=";
			if (SPContext.Current != null)
			{
				SPWeb web = SPContext.Current.Web;
				if (web != null && string.CompareOrdinal("/", web.ServerRelativeUrl) != 0)
				{
					text = web.ServerRelativeUrl + "/_layouts/EditUserPref.aspx?Source=";
				}
			}
			HyperLink hyperLink = new HyperLink();
			string locResourceString = SearchCommon.GetLocResourceString((LocStringId)975);
			hyperLink.NavigateUrl = text + SPHttpUtility.UrlKeyValueEncode(SPAlternateUrl.ContextUri.OriginalString);
			hyperLink.ToolTip = locResourceString;
			hyperLink.Text = SPHttpUtility.HtmlEncode(locResourceString);
			hyperLink.ID = ((SearchBoxEx)this).PrefixPartSpecificID("PreferencesLink");
			HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
			htmlGenericControl.Controls.Add(hyperLink);
			tableCell.Controls.Add(htmlGenericControl);
		}
		if (ShowSearchOptions)
		{
			bool flag = false;
			if (SPContext.Current != null && !SPContext.Current.IsDesignTime && ((Control)(object)this).Page.IsPostBack && !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "__IsSearchOptionsExpanded__", (SPRequestParameterSource)1)))
			{
				flag = true;
			}
			HtmlGenericControl htmlGenericControl2 = new HtmlGenericControl("a");
			htmlGenericControl2.Attributes.Add("title", StringResourceManager.GetString((LocStringId)6576));
			if (!flag)
			{
				htmlGenericControl2.Attributes.Add("style", "display: none;");
			}
			else
			{
				htmlGenericControl2.Attributes.Add("style", "display:;");
			}
			htmlGenericControl2.ID = "PSB_Hide";
			htmlGenericControl2.InnerHtml = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6576));
			HtmlGenericControl htmlGenericControl3 = new HtmlGenericControl("a");
			htmlGenericControl3.Attributes.Add("title", StringResourceManager.GetString((LocStringId)6575));
			if (!flag)
			{
				htmlGenericControl3.Attributes.Add("style", "display:;");
			}
			else
			{
				htmlGenericControl3.Attributes.Add("style", "display: none;");
			}
			htmlGenericControl3.ID = "PSB_Show";
			htmlGenericControl3.InnerHtml = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6575));
			HtmlGenericControl htmlGenericControl4 = new HtmlGenericControl("div");
			tableCell.Controls.Add(htmlGenericControl4);
			htmlGenericControl4.Controls.Add(htmlGenericControl3);
			htmlGenericControl4.Controls.Add(htmlGenericControl2);
			ShowSearchOptionsLink = htmlGenericControl3;
			HideSearchOptionsLink = htmlGenericControl2;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override ToolPart[] GetToolParts()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		WebPartToolPart val = new WebPartToolPart();
		CustomPropertyToolPart val2 = new CustomPropertyToolPart();
		return (ToolPart[])(object)new ToolPart[2]
		{
			(ToolPart)val2,
			(ToolPart)val
		};
	}

	private string GetDisplayNameByUri(string uri)
	{
		try
		{
			string value = string.Empty;
			DisplayNameMapping.TryGetValue(uri, out value);
			return value;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1718838068u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Looking up localized property names failes: {0}", ex.GetType());
			return string.Empty;
		}
	}

	private IEnumerable GetRenderedProps()
	{
		if (PropertiesDictionary.Count == 0)
		{
			Properties = "\r\n<Properties>\r\n   <Property Name=\"LastName\" ManagedName=\"LastName\" ProfileURI=\"urn:schemas-microsoft-com:sharepoint:portal:profile:LastName\"/>\r\n   <Property Name=\"FirstName\" ManagedName=\"FirstName\" ProfileURI=\"urn:schemas-microsoft-com:sharepoint:portal:profile:FirstName\"/>\r\n   <Property Name=\"JobTitle\" ManagedName=\"JobTitle\" ProfileURI=\"urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-JobTitle\"/>\r\n   <Property Name=\"PersonKeywords\" ManagedName=\"PersonKeywords\" ProfileURI=\"urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-PersonKeywords\">\r\n      <EffectiveProperty Name=\"Responsibility\" ManagedName=\"Responsibility\" ProfileURI=\"urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-Responsibility\"/>\r\n      <EffectiveProperty Name=\"Skills\" ManagedName=\"Skills\" ProfileURI=\"urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-Skills\"/>\r\n      <EffectiveProperty Name=\"Interests\" ManagedName=\"Interests\" ProfileURI=\"urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-Interests\"/>\r\n   </Property>\r\n</Properties>";
		}
		return PropertiesDictionary.Keys;
	}

	private LabelLoc GetPropertyLabel(PropertyDetail propDetail, out string labelText)
	{
		string iD = "PSB_LabelProfProp_" + FixPropertyNameID(propDetail.Name);
		labelText = propDetail.DisplayName;
		if (string.IsNullOrEmpty(labelText))
		{
			labelText = GetDisplayNameByUri(propDetail.Uri);
			if (string.IsNullOrEmpty(labelText))
			{
				labelText = propDetail.Name;
			}
		}
		LabelLoc labelLoc = new LabelLoc();
		labelLoc.Text = labelText;
		labelLoc.ID = iD;
		return labelLoc;
	}

	private string FixPropertyNameID(string propName)
	{
		return propName.Replace("-", "_Minus_").Replace("+", "_Plus_");
	}

	private Control GetPropertyValueControl(PropertyDetail propDetail, string altText)
	{
		string iD = "PSB_ProfProp_" + FixPropertyNameID(propDetail.Name);
		alPropDetail.Add(propDetail);
		if (propDetail.HasEffectiveProperties)
		{
			TextBoxLoc textBoxLoc = new TextBoxLoc();
			textBoxLoc.MaxLength = 250;
			textBoxLoc.ID = "PSB_ProfProp_" + propDetail.Name;
			textBoxLoc.Attributes.Add("onkeypress", string.Format(CultureInfo.InvariantCulture, "javascript:return {0}(event);", new object[1] { ((SearchBoxEx)this).PrefixPartSpecificID("OSBEK") }));
			textBoxLoc.ToolTip = altText;
			return textBoxLoc;
		}
		TextBoxLoc textBoxLoc2 = new TextBoxLoc();
		textBoxLoc2.MaxLength = 250;
		textBoxLoc2.ID = iD;
		textBoxLoc2.Attributes.Add("onkeypress", string.Format(CultureInfo.InvariantCulture, "javascript:return {0}(event);", new object[1] { ((SearchBoxEx)this).PrefixPartSpecificID("OSBEK") }));
		if (string.Compare(propDetail.Uri, "urn:schemas-microsoft-com:sharepoint:portal:profile:FirstName", StringComparison.OrdinalIgnoreCase) == 0)
		{
			textBoxLoc2.ToolTip = SearchCommon.GetLocResourceString((LocStringId)3347);
		}
		else if (string.Compare(propDetail.Uri, "urn:schemas-microsoft-com:sharepoint:portal:profile:LastName", StringComparison.OrdinalIgnoreCase) == 0)
		{
			textBoxLoc2.ToolTip = SearchCommon.GetLocResourceString((LocStringId)3348);
		}
		else
		{
			textBoxLoc2.ToolTip = altText;
		}
		return textBoxLoc2;
	}

	private void ValidatePropertiesXml(string propertiesXml)
	{
		if (!string.IsNullOrEmpty(propertiesXml))
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(propertiesXml)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			ParsePropertyInfo(xmlDocument);
		}
	}

	private void ParsePropertyInfo(XmlDocument propertiesDoc)
	{
		PropertiesDictionary.Clear();
		XmlNodeList elementsByTagName = propertiesDoc.GetElementsByTagName("Property");
		if (elementsByTagName == null || elementsByTagName.Count <= 0)
		{
			return;
		}
		foreach (XmlElement item in elementsByTagName)
		{
			if (item == null)
			{
				continue;
			}
			PropertyDetail propertyDetailFromXML = GetPropertyDetailFromXML(item);
			if (propertyDetailFromXML == null)
			{
				continue;
			}
			XmlNodeList elementsByTagName2 = item.GetElementsByTagName("EffectiveProperty");
			if (elementsByTagName2 != null && elementsByTagName2.Count > 0)
			{
				foreach (XmlElement item2 in elementsByTagName2)
				{
					PropertyDetail propertyDetailFromXML2 = GetPropertyDetailFromXML(item2);
					if (propertyDetailFromXML2 != null)
					{
						propertyDetailFromXML.EffectiveProperties.Add(propertyDetailFromXML2);
					}
				}
				if (propertyDetailFromXML.EffectiveProperties.Count == 1)
				{
					PropertyDetail propertyDetail = propertyDetailFromXML.EffectiveProperties[0];
					propertyDetailFromXML.DisplayName = propertyDetail.DisplayName;
					propertyDetailFromXML.ManagedName = propertyDetail.ManagedName;
					propertyDetailFromXML.Name = propertyDetail.Name;
					propertyDetailFromXML.Uri = propertyDetail.Uri;
					propertyDetailFromXML.EffectiveProperties = new List<PropertyDetail>();
				}
			}
			if (!string.IsNullOrEmpty(propertyDetailFromXML.Uri))
			{
				PropertiesDictionary.Add(propertyDetailFromXML.Uri.ToUpperInvariant(), propertyDetailFromXML);
			}
		}
	}

	private static PropertyDetail GetPropertyDetailFromXML(XmlElement property)
	{
		if (property == null)
		{
			ULS.SendTraceTag(929593966u, ULSCat.msoulscat_searchboxex_cs, ULSTraceLevel.High, "Property is null while enumerating the properties for PeopleSearchBox.");
			return null;
		}
		string attribute = property.GetAttribute("Name");
		if (string.IsNullOrEmpty(attribute))
		{
			ULS.SendTraceTag(929593967u, ULSCat.msoulscat_searchboxex_cs, ULSTraceLevel.High, "PeopleSearchBox: Name attribute of property is null or empty. Skipping property");
			return null;
		}
		string attribute2 = property.GetAttribute("ProfileURI");
		if (string.IsNullOrEmpty(attribute2))
		{
			ULS.SendTraceTag(929593968u, ULSCat.msoulscat_searchboxex_cs, ULSTraceLevel.High, "PeopleSearchBox: ProfileURI attribute of property is null or empty. Skipping property");
			return null;
		}
		string attribute3 = property.GetAttribute("ManagedName");
		string attribute4 = property.GetAttribute("DisplayName");
		return new PropertyDetail(attribute, attribute4, attribute2, attribute3);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string LoadResource(string strId)
	{
		string text = StringResourceManager.GetStringByStringId(strId);
		if (string.IsNullOrEmpty(text))
		{
			text = ((SearchBoxEx)this).LoadResource(strId);
		}
		return text;
	}
}
