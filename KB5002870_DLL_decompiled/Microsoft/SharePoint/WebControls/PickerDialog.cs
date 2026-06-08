using System;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PickerDialog : Control
{
	private const string strDialogTitle = "DIALOGTITLE";

	internal const string OnDialogCloseAttribute = "onmodaldialogclose";

	private const string strMultiSelect = "MULTISELECT";

	private const string strCustomProperty = "CUSTOMPROPERTY";

	private const string strButtonAddTitle = "BUTTONADDTITLE";

	private DataTable mResults;

	private SPProviderHierarchyTree[] mClaimsResults;

	private PickerQueryControlBase QueryControlValue;

	private PickerResultControlBase ResultControlValue;

	private EntityEditorWithPicker EditorControlValue;

	private Label DialogDescriptionLabel;

	private Label ErrorMessageLabel;

	private Label m_HtmlMessageLabel;

	private bool m_FResultTypeIsJson;

	private bool m_fHierarchyDisplay;

	private bool m_fDetailedViewEnabled;

	private bool m_fPeoplePicker;

	internal bool HierarchyDisplayEnabled
	{
		get
		{
			return m_fHierarchyDisplay;
		}
		set
		{
			m_fHierarchyDisplay = value;
		}
	}

	internal bool DetailedViewEnabled
	{
		get
		{
			return m_fDetailedViewEnabled;
		}
		set
		{
			m_fDetailedViewEnabled = value;
		}
	}

	internal bool ResultTypeIsJson
	{
		get
		{
			return m_FResultTypeIsJson;
		}
		set
		{
			m_FResultTypeIsJson = value;
		}
	}

	public string DialogTitle
	{
		get
		{
			if (ViewState["DIALOGTITLE"] == null)
			{
				return SPResource.GetString("PickerDialogDefaultTitle");
			}
			return (string)ViewState["DIALOGTITLE"];
		}
		set
		{
			if (value != null && string.Compare(value, "Select People and Groups", ignoreCase: true) == 0)
			{
				SPResource.GetString("SelectPeopleAndGroup");
			}
			ViewState["DIALOGTITLE"] = value;
		}
	}

	internal static string DefaultTreeName => SPResource.GetString("AllSearch");

	public bool MultiSelect
	{
		get
		{
			if (ViewState["MULTISELECT"] == null)
			{
				return true;
			}
			return (bool)ViewState["MULTISELECT"];
		}
		set
		{
			ViewState["MULTISELECT"] = value;
		}
	}

	public string GetSelectedClientSideFunctionName => "getSelected";

	public string CustomProperty
	{
		get
		{
			if (ViewState["CUSTOMPROPERTY"] == null)
			{
				return string.Empty;
			}
			return (string)ViewState["CUSTOMPROPERTY"];
		}
		set
		{
			ViewState["CUSTOMPROPERTY"] = value;
		}
	}

	public string ButtonAddTitle
	{
		get
		{
			if (ViewState["BUTTONADDTITLE"] == null)
			{
				return SPResource.GetString("PickerDialogDefaultAddButtonName");
			}
			return (string)ViewState["BUTTONADDTITLE"];
		}
		set
		{
			ViewState["BUTTONADDTITLE"] = value;
		}
	}

	public string Description
	{
		get
		{
			object obj = ViewState["Description"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["Description"] = value;
			if (value != null)
			{
				DescriptionLabel.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(value);
			}
		}
	}

	public Label DescriptionLabel => DialogDescriptionLabel;

	public Label ErrorLabel => ErrorMessageLabel;

	public Label HtmlMessageLabel => m_HtmlMessageLabel;

	internal SPProviderHierarchyTree[] ClaimsResults => mClaimsResults;

	public DataTable Results
	{
		get
		{
			return mResults;
		}
		set
		{
			mResults = value;
		}
	}

	public PickerQueryControlBase QueryControl => QueryControlValue;

	public PickerResultControlBase ResultControl => ResultControlValue;

	public EntityEditorWithPicker EditorControl => EditorControlValue;

	public string ErrorMessage
	{
		get
		{
			object obj = ViewState["ErrorMessage"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["ErrorMessage"] = value;
			if (value != null)
			{
				ErrorMessageLabel.Text = SPHttpUtility.HtmlEncode(value);
			}
		}
	}

	public string HtmlMessage
	{
		get
		{
			object obj = ViewState["HtmlMessage"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["HtmlMessage"] = value;
			if (value != null)
			{
				m_HtmlMessageLabel.Text = SPHttpUtility.NoEncode(value);
			}
		}
	}

	internal bool PeoplePickingEnabled => m_fPeoplePicker;

	public PickerDialog(PickerQueryControlBase query, PickerResultControlBase result, EntityEditorWithPicker editor, bool fPeoplePicker)
		: this(query, result, editor)
	{
		m_fPeoplePicker = fPeoplePicker;
	}

	public PickerDialog(PickerQueryControlBase query, PickerResultControlBase result, EntityEditorWithPicker editor)
	{
		DialogDescriptionLabel = new Label();
		ErrorMessageLabel = new Label();
		m_HtmlMessageLabel = new Label();
		QueryControlValue = query;
		ResultControlValue = result;
		EditorControlValue = editor;
		ResultControl.PickerDialog = this;
		EditorControl.PickerDialog = this;
		QueryControl.PickerDialog = this;
		if (EditorControl != null)
		{
			EditorControl.ShowButtons = false;
			EditorControl.AllowTypeIn = false;
			EditorControl.Rows = 1;
		}
	}

	public void SetResults(SPProviderHierarchyTree[] results)
	{
		mClaimsResults = results;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		DescriptionLabel.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(Description);
		ErrorMessageLabel.Text = SPHttpUtility.HtmlEncode(ErrorMessage);
		m_HtmlMessageLabel.Text = HtmlMessage;
	}

	public static void RegisterPickerReturnValueHiddenFields(Page page)
	{
		if (page != null)
		{
			SPPageContentManager.RegisterHiddenField(page, "__spPickerHasReturnValue", "");
			SPPageContentManager.RegisterHiddenField(page, "__spPickerReturnValueHolder", "");
		}
	}

	public static string GetPickerDialogPage(EntityEditorWithPicker ee, string dialogTitle, string defaultSearch, string imageName)
	{
		if (ee == null)
		{
			return null;
		}
		return GetPickerDialogPage(ee, ee.PickerDialogType, dialogTitle, defaultSearch, imageName);
	}

	internal static string GetPickerDialogPage(EntityEditorWithPicker ee, Type dialogType, string dialogTitle, string defaultSearch, string imageName)
	{
		if (ee == null)
		{
			return null;
		}
		string text = "Picker.aspx?MultiSelect=" + SPHttpUtility.UrlKeyValueEncode(ee.MultiSelect.ToString()) + "&CustomProperty=" + SPHttpUtility.UrlKeyValueEncode(ee.CustomProperty);
		if (!string.IsNullOrEmpty(dialogTitle))
		{
			text = text + "&DialogTitle=" + SPHttpUtility.UrlKeyValueEncode(dialogTitle);
		}
		if (!string.IsNullOrEmpty(defaultSearch))
		{
			text = text + "&DefaultSearch=" + SPHttpUtility.UrlKeyValueEncode(defaultSearch);
		}
		text += (string.IsNullOrEmpty(imageName) ? "" : ("&DialogImage=" + SPHttpUtility.UrlKeyValueEncode(imageName)));
		text = text + "&PickerDialogType=" + SPHttpUtility.UrlKeyValueEncode(dialogType.AssemblyQualifiedName);
		if (dialogType == typeof(PeoplePickerDialog))
		{
			PeopleEditor peopleEditor = (PeopleEditor)ee;
			text = text + "&ForceClaims=" + SPHttpUtility.UrlKeyValueEncode(peopleEditor.ForceClaims.ToString());
			text = text + "&DisableClaims=" + SPHttpUtility.UrlKeyValueEncode(peopleEditor.IsClaimsDisabled.ToString());
			text = text + "&EnabledClaimProviders=" + SPHttpUtility.UrlKeyValueEncode(peopleEditor.EnabledClaimProviders);
		}
		if (ee.EntitySeparators[0] != 0)
		{
			text = text + "&EntitySeparator=" + SPHttpUtility.UrlKeyValueEncode(new string(ee.EntitySeparators));
		}
		return text;
	}

	private static string GetPickerDialogPage(EntityEditorWithPicker ee, string dialogTitle, string imageName)
	{
		return GetPickerDialogPage(ee, ee.PickerDialogType, dialogTitle, null, imageName);
	}

	public static string PickerActivateScript(EntityEditorWithPicker entityEditor, string serverOrPageRelativeUrl, string title, string imageName)
	{
		if (entityEditor == null)
		{
			throw new ArgumentNullException("entityEditor");
		}
		if (serverOrPageRelativeUrl == null)
		{
			throw new ArgumentNullException("serverOrPageRelativeUrl");
		}
		string format = "resizable: yes; status: no; scroll: no; help: no; center: yes; dialogWidth : {0}px; dialogHeight : {1}px; zoominherit : 1";
		if (!entityEditor.IsIE55Plus())
		{
			format = "resizable=yes,status=no,scrollbars=no,menubar=no,directories=no,location=no,width={0}px,height={1}px";
		}
		format = string.Format(CultureInfo.InvariantCulture, format, new object[2]
		{
			entityEditor.DialogWidth.ToString(CultureInfo.InvariantCulture),
			entityEditor.DialogHeight.ToString(CultureInfo.InvariantCulture)
		});
		string text = serverOrPageRelativeUrl;
		if (!text.EndsWith("/"))
		{
			text += "/";
		}
		text = SPHttpUtility.UrlPathEncode(text, allowHashParameter: false);
		bool flag = SPUtility.ContextCompatibilityLevel > 14;
		string text2 = "var sFeatures='" + format + "';\r\n                var rv=commonShowModalDialog(sDialogUrl, sFeatures, CallbackWrapper" + entityEditor.ClientID + "); ";
		if (flag)
		{
			text2 = "\r\n                    var dialogWidth = " + entityEditor.DialogWidth.ToString(CultureInfo.InvariantCulture) + ";\r\n                    var dialogHeight = " + entityEditor.DialogHeight.ToString(CultureInfo.InvariantCulture) + ";\r\n                    var options = { title: \"" + title + "\", width: dialogWidth, height: dialogHeight, resizeable: true, url: sDialogUrl, dialogReturnValueCallback: CallbackWrapper" + entityEditor.ClientID + " };\r\n                    var rv = EnsureScriptParams(\"SP.UI.Dialog.js\", \"SP.UI.ModalDialog.showModalDialog\", options); ";
		}
		return "\r\n                function CallbackWrapper" + entityEditor.ClientID + (flag ? "(dialogResult, xml)" : "(xml)") + "\r\n                {\r\n                    if (xml){\r\n                        var ctx = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(entityEditor.ClientID) + "';\r\n                        EntityEditorCallback(xml,ctx);\r\n                        // run the custom script\r\n                        RunCustomScriptSetForPickerControl(ctx);\r\n                    }\r\n\r\n                    var element = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(entityEditor.ClientID) + "');\r\n                    element && element.attributes['onmodaldialogclose'] && eval(element.getAttribute('onmodaldialogclose'));\r\n                }\r\n                function __Dialog__" + entityEditor.ClientID + "(defaultSearch)\r\n                    {\r\n                        var sDialogUrl = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text + SPUtility.ContextLayoutsFolder + "/" + GetPickerDialogPage(entityEditor, title, imageName)) + "';\r\n                        sDialogUrl = sDialogUrl + '&DefaultSearch=' + escapeProperly(defaultSearch || '');" + text2 + "\r\n                    }";
	}
}
