using System;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000D6B RID: 3435
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class PickerDialog : Control
	{
		// Token: 0x17002C71 RID: 11377
		// (get) Token: 0x06009405 RID: 37893 RVA: 0x003F93DC File Offset: 0x003F75DC
		// (set) Token: 0x06009406 RID: 37894 RVA: 0x003F93E4 File Offset: 0x003F75E4
		internal bool HierarchyDisplayEnabled
		{
			get
			{
				return this.m_fHierarchyDisplay;
			}
			set
			{
				this.m_fHierarchyDisplay = value;
			}
		}

		// Token: 0x17002C72 RID: 11378
		// (get) Token: 0x06009407 RID: 37895 RVA: 0x003F93ED File Offset: 0x003F75ED
		// (set) Token: 0x06009408 RID: 37896 RVA: 0x003F93F5 File Offset: 0x003F75F5
		internal bool DetailedViewEnabled
		{
			get
			{
				return this.m_fDetailedViewEnabled;
			}
			set
			{
				this.m_fDetailedViewEnabled = value;
			}
		}

		// Token: 0x17002C73 RID: 11379
		// (get) Token: 0x06009409 RID: 37897 RVA: 0x003F93FE File Offset: 0x003F75FE
		// (set) Token: 0x0600940A RID: 37898 RVA: 0x003F9406 File Offset: 0x003F7606
		internal bool ResultTypeIsJson
		{
			get
			{
				return this.m_FResultTypeIsJson;
			}
			set
			{
				this.m_FResultTypeIsJson = value;
			}
		}

		// Token: 0x17002C74 RID: 11380
		// (get) Token: 0x0600940B RID: 37899 RVA: 0x003F940F File Offset: 0x003F760F
		// (set) Token: 0x0600940C RID: 37900 RVA: 0x003F9449 File Offset: 0x003F7649
		public string DialogTitle
		{
			get
			{
				if (this.ViewState["DIALOGTITLE"] == null)
				{
					return SPResource.GetString("PickerDialogDefaultTitle", new object[0]);
				}
				return (string)this.ViewState["DIALOGTITLE"];
			}
			set
			{
				if (value != null && string.Compare(value, "Select People and Groups", true) == 0)
				{
					SPResource.GetString("SelectPeopleAndGroup", new object[0]);
				}
				this.ViewState["DIALOGTITLE"] = value;
			}
		}

		// Token: 0x17002C75 RID: 11381
		// (get) Token: 0x0600940D RID: 37901 RVA: 0x003F947E File Offset: 0x003F767E
		internal static string DefaultTreeName
		{
			get
			{
				return SPResource.GetString("AllSearch", new object[0]);
			}
		}

		// Token: 0x17002C76 RID: 11382
		// (get) Token: 0x0600940E RID: 37902 RVA: 0x003F9490 File Offset: 0x003F7690
		// (set) Token: 0x0600940F RID: 37903 RVA: 0x003F94BB File Offset: 0x003F76BB
		public bool MultiSelect
		{
			get
			{
				return this.ViewState["MULTISELECT"] == null || (bool)this.ViewState["MULTISELECT"];
			}
			set
			{
				this.ViewState["MULTISELECT"] = value;
			}
		}

		// Token: 0x17002C77 RID: 11383
		// (get) Token: 0x06009410 RID: 37904 RVA: 0x003F94D3 File Offset: 0x003F76D3
		public string GetSelectedClientSideFunctionName
		{
			get
			{
				return "getSelected";
			}
		}

		// Token: 0x17002C78 RID: 11384
		// (get) Token: 0x06009411 RID: 37905 RVA: 0x003F94DA File Offset: 0x003F76DA
		// (set) Token: 0x06009412 RID: 37906 RVA: 0x003F9509 File Offset: 0x003F7709
		public string CustomProperty
		{
			get
			{
				if (this.ViewState["CUSTOMPROPERTY"] == null)
				{
					return string.Empty;
				}
				return (string)this.ViewState["CUSTOMPROPERTY"];
			}
			set
			{
				this.ViewState["CUSTOMPROPERTY"] = value;
			}
		}

		// Token: 0x17002C79 RID: 11385
		// (get) Token: 0x06009413 RID: 37907 RVA: 0x003F951C File Offset: 0x003F771C
		// (set) Token: 0x06009414 RID: 37908 RVA: 0x003F9556 File Offset: 0x003F7756
		public string ButtonAddTitle
		{
			get
			{
				if (this.ViewState["BUTTONADDTITLE"] == null)
				{
					return SPResource.GetString("PickerDialogDefaultAddButtonName", new object[0]);
				}
				return (string)this.ViewState["BUTTONADDTITLE"];
			}
			set
			{
				this.ViewState["BUTTONADDTITLE"] = value;
			}
		}

		// Token: 0x17002C7A RID: 11386
		// (get) Token: 0x06009415 RID: 37909 RVA: 0x003F956C File Offset: 0x003F776C
		// (set) Token: 0x06009416 RID: 37910 RVA: 0x003F9599 File Offset: 0x003F7799
		public string Description
		{
			get
			{
				object obj = this.ViewState["Description"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["Description"] = value;
				if (value != null)
				{
					this.DescriptionLabel.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(value);
				}
			}
		}

		// Token: 0x17002C7B RID: 11387
		// (get) Token: 0x06009417 RID: 37911 RVA: 0x003F95C0 File Offset: 0x003F77C0
		public Label DescriptionLabel
		{
			get
			{
				return this.DialogDescriptionLabel;
			}
		}

		// Token: 0x17002C7C RID: 11388
		// (get) Token: 0x06009418 RID: 37912 RVA: 0x003F95C8 File Offset: 0x003F77C8
		public Label ErrorLabel
		{
			get
			{
				return this.ErrorMessageLabel;
			}
		}

		// Token: 0x17002C7D RID: 11389
		// (get) Token: 0x06009419 RID: 37913 RVA: 0x003F95D0 File Offset: 0x003F77D0
		public Label HtmlMessageLabel
		{
			get
			{
				return this.m_HtmlMessageLabel;
			}
		}

		// Token: 0x17002C7E RID: 11390
		// (get) Token: 0x0600941A RID: 37914 RVA: 0x003F95D8 File Offset: 0x003F77D8
		internal SPProviderHierarchyTree[] ClaimsResults
		{
			get
			{
				return this.mClaimsResults;
			}
		}

		// Token: 0x17002C7F RID: 11391
		// (get) Token: 0x0600941B RID: 37915 RVA: 0x003F95E0 File Offset: 0x003F77E0
		// (set) Token: 0x0600941C RID: 37916 RVA: 0x003F95E8 File Offset: 0x003F77E8
		public DataTable Results
		{
			get
			{
				return this.mResults;
			}
			set
			{
				this.mResults = value;
			}
		}

		// Token: 0x17002C80 RID: 11392
		// (get) Token: 0x0600941D RID: 37917 RVA: 0x003F95F1 File Offset: 0x003F77F1
		public PickerQueryControlBase QueryControl
		{
			get
			{
				return this.QueryControlValue;
			}
		}

		// Token: 0x17002C81 RID: 11393
		// (get) Token: 0x0600941E RID: 37918 RVA: 0x003F95F9 File Offset: 0x003F77F9
		public PickerResultControlBase ResultControl
		{
			get
			{
				return this.ResultControlValue;
			}
		}

		// Token: 0x17002C82 RID: 11394
		// (get) Token: 0x0600941F RID: 37919 RVA: 0x003F9601 File Offset: 0x003F7801
		public EntityEditorWithPicker EditorControl
		{
			get
			{
				return this.EditorControlValue;
			}
		}

		// Token: 0x17002C83 RID: 11395
		// (get) Token: 0x06009420 RID: 37920 RVA: 0x003F960C File Offset: 0x003F780C
		// (set) Token: 0x06009421 RID: 37921 RVA: 0x003F9639 File Offset: 0x003F7839
		public string ErrorMessage
		{
			get
			{
				object obj = this.ViewState["ErrorMessage"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["ErrorMessage"] = value;
				if (value != null)
				{
					this.ErrorMessageLabel.Text = SPHttpUtility.HtmlEncode(value);
				}
			}
		}

		// Token: 0x17002C84 RID: 11396
		// (get) Token: 0x06009422 RID: 37922 RVA: 0x003F9660 File Offset: 0x003F7860
		// (set) Token: 0x06009423 RID: 37923 RVA: 0x003F968D File Offset: 0x003F788D
		public string HtmlMessage
		{
			get
			{
				object obj = this.ViewState["HtmlMessage"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["HtmlMessage"] = value;
				if (value != null)
				{
					this.m_HtmlMessageLabel.Text = SPHttpUtility.NoEncode(value);
				}
			}
		}

		// Token: 0x06009424 RID: 37924 RVA: 0x003F96B4 File Offset: 0x003F78B4
		public PickerDialog(PickerQueryControlBase query, PickerResultControlBase result, EntityEditorWithPicker editor, bool fPeoplePicker)
			: this(query, result, editor)
		{
			this.m_fPeoplePicker = fPeoplePicker;
		}

		// Token: 0x06009425 RID: 37925 RVA: 0x003F96C8 File Offset: 0x003F78C8
		public PickerDialog(PickerQueryControlBase query, PickerResultControlBase result, EntityEditorWithPicker editor)
		{
			this.DialogDescriptionLabel = new Label();
			this.ErrorMessageLabel = new Label();
			this.m_HtmlMessageLabel = new Label();
			this.QueryControlValue = query;
			this.ResultControlValue = result;
			this.EditorControlValue = editor;
			this.ResultControl.PickerDialog = this;
			this.EditorControl.PickerDialog = this;
			this.QueryControl.PickerDialog = this;
			if (this.EditorControl != null)
			{
				this.EditorControl.ShowButtons = false;
				this.EditorControl.AllowTypeIn = false;
				this.EditorControl.Rows = 1;
			}
		}

		// Token: 0x06009426 RID: 37926 RVA: 0x003F9761 File Offset: 0x003F7961
		public void SetResults(SPProviderHierarchyTree[] results)
		{
			this.mClaimsResults = results;
		}

		// Token: 0x17002C85 RID: 11397
		// (get) Token: 0x06009427 RID: 37927 RVA: 0x003F976A File Offset: 0x003F796A
		internal bool PeoplePickingEnabled
		{
			get
			{
				return this.m_fPeoplePicker;
			}
		}

		// Token: 0x06009428 RID: 37928 RVA: 0x003F9774 File Offset: 0x003F7974
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			this.DescriptionLabel.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(this.Description);
			this.ErrorMessageLabel.Text = SPHttpUtility.HtmlEncode(this.ErrorMessage);
			this.m_HtmlMessageLabel.Text = this.HtmlMessage;
		}

		// Token: 0x06009429 RID: 37929 RVA: 0x003F97C5 File Offset: 0x003F79C5
		public static void RegisterPickerReturnValueHiddenFields(Page page)
		{
			if (page == null)
			{
				return;
			}
			SPPageContentManager.RegisterHiddenField(page, "__spPickerHasReturnValue", "");
			SPPageContentManager.RegisterHiddenField(page, "__spPickerReturnValueHolder", "");
		}

		// Token: 0x0600942A RID: 37930 RVA: 0x003F97EB File Offset: 0x003F79EB
		public static string GetPickerDialogPage(EntityEditorWithPicker ee, string dialogTitle, string defaultSearch, string imageName)
		{
			if (ee == null)
			{
				return null;
			}
			return PickerDialog.GetPickerDialogPage(ee, ee.PickerDialogType, dialogTitle, defaultSearch, imageName);
		}

		// Token: 0x0600942B RID: 37931 RVA: 0x003F9804 File Offset: 0x003F7A04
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
			if (ee.EntitySeparators[0] != '\0')
			{
				text = text + "&EntitySeparator=" + SPHttpUtility.UrlKeyValueEncode(new string(ee.EntitySeparators));
			}
			return text;
		}

		// Token: 0x0600942C RID: 37932 RVA: 0x003F994D File Offset: 0x003F7B4D
		private static string GetPickerDialogPage(EntityEditorWithPicker ee, string dialogTitle, string imageName)
		{
			return PickerDialog.GetPickerDialogPage(ee, ee.PickerDialogType, dialogTitle, null, imageName);
		}

		// Token: 0x0600942D RID: 37933 RVA: 0x003F9960 File Offset: 0x003F7B60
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
			string text = "resizable: yes; status: no; scroll: no; help: no; center: yes; dialogWidth : {0}px; dialogHeight : {1}px; zoominherit : 1";
			if (!entityEditor.IsIE55Plus())
			{
				text = "resizable=yes,status=no,scrollbars=no,menubar=no,directories=no,location=no,width={0}px,height={1}px";
			}
			text = string.Format(CultureInfo.InvariantCulture, text, new object[]
			{
				entityEditor.DialogWidth.ToString(CultureInfo.InvariantCulture),
				entityEditor.DialogHeight.ToString(CultureInfo.InvariantCulture)
			});
			string text2 = serverOrPageRelativeUrl;
			if (!text2.EndsWith("/"))
			{
				text2 += "/";
			}
			text2 = SPHttpUtility.UrlPathEncode(text2, false);
			bool flag = SPUtility.ContextCompatibilityLevel > 14;
			string text3 = string.Concat(new string[] { "var sFeatures='", text, "';\r\n                var rv=commonShowModalDialog(sDialogUrl, sFeatures, CallbackWrapper", entityEditor.ClientID, "); " });
			if (flag)
			{
				text3 = string.Concat(new string[]
				{
					"\r\n                    var dialogWidth = ",
					entityEditor.DialogWidth.ToString(CultureInfo.InvariantCulture),
					";\r\n                    var dialogHeight = ",
					entityEditor.DialogHeight.ToString(CultureInfo.InvariantCulture),
					";\r\n                    var options = { title: \"",
					title,
					"\", width: dialogWidth, height: dialogHeight, resizeable: true, url: sDialogUrl, dialogReturnValueCallback: CallbackWrapper",
					entityEditor.ClientID,
					" };\r\n                    var rv = EnsureScriptParams(\"SP.UI.Dialog.js\", \"SP.UI.ModalDialog.showModalDialog\", options); "
				});
			}
			return string.Concat(new string[]
			{
				"\r\n                function CallbackWrapper",
				entityEditor.ClientID,
				flag ? "(dialogResult, xml)" : "(xml)",
				"\r\n                {\r\n                    if (xml){\r\n                        var ctx = '",
				SPHttpUtility.EcmaScriptStringLiteralEncode(entityEditor.ClientID),
				"';\r\n                        EntityEditorCallback(xml,ctx);\r\n                        // run the custom script\r\n                        RunCustomScriptSetForPickerControl(ctx);\r\n                    }\r\n\r\n                    var element = document.getElementById('",
				SPHttpUtility.EcmaScriptStringLiteralEncode(entityEditor.ClientID),
				"');\r\n                    element && element.attributes['onmodaldialogclose'] && eval(element.getAttribute('onmodaldialogclose'));\r\n                }\r\n                function __Dialog__",
				entityEditor.ClientID,
				"(defaultSearch)\r\n                    {\r\n                        var sDialogUrl = '",
				SPHttpUtility.EcmaScriptStringLiteralEncode(text2 + SPUtility.ContextLayoutsFolder + "/" + PickerDialog.GetPickerDialogPage(entityEditor, title, imageName)),
				"';\r\n                        sDialogUrl = sDialogUrl + '&DefaultSearch=' + escapeProperly(defaultSearch || '');",
				text3,
				"\r\n                    }"
			});
		}

		// Token: 0x04005251 RID: 21073
		private const string strDialogTitle = "DIALOGTITLE";

		// Token: 0x04005252 RID: 21074
		internal const string OnDialogCloseAttribute = "onmodaldialogclose";

		// Token: 0x04005253 RID: 21075
		private const string strMultiSelect = "MULTISELECT";

		// Token: 0x04005254 RID: 21076
		private const string strCustomProperty = "CUSTOMPROPERTY";

		// Token: 0x04005255 RID: 21077
		private const string strButtonAddTitle = "BUTTONADDTITLE";

		// Token: 0x04005256 RID: 21078
		private DataTable mResults;

		// Token: 0x04005257 RID: 21079
		private SPProviderHierarchyTree[] mClaimsResults;

		// Token: 0x04005258 RID: 21080
		private PickerQueryControlBase QueryControlValue;

		// Token: 0x04005259 RID: 21081
		private PickerResultControlBase ResultControlValue;

		// Token: 0x0400525A RID: 21082
		private EntityEditorWithPicker EditorControlValue;

		// Token: 0x0400525B RID: 21083
		private Label DialogDescriptionLabel;

		// Token: 0x0400525C RID: 21084
		private Label ErrorMessageLabel;

		// Token: 0x0400525D RID: 21085
		private Label m_HtmlMessageLabel;

		// Token: 0x0400525E RID: 21086
		private bool m_FResultTypeIsJson;

		// Token: 0x0400525F RID: 21087
		private bool m_fHierarchyDisplay;

		// Token: 0x04005260 RID: 21088
		private bool m_fDetailedViewEnabled;

		// Token: 0x04005261 RID: 21089
		private bool m_fPeoplePicker;
	}
}
