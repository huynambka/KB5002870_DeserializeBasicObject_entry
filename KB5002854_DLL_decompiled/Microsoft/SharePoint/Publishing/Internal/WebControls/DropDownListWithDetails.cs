using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[DefaultProperty("Text")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class DropDownListWithDetails : WebControl, INamingContainer
{
	[Serializable]
	public struct ItemInfo
	{
		private string description;

		private string previewimageurl;

		private string name;

		private string value;

		public string DescriptionHtml
		{
			get
			{
				return description;
			}
			set
			{
				description = value;
			}
		}

		public string PreviewImageUrl
		{
			get
			{
				return previewimageurl;
			}
			set
			{
				previewimageurl = value;
			}
		}

		public string Name
		{
			get
			{
				return name;
			}
			set
			{
				name = value;
			}
		}

		public string Value
		{
			get
			{
				return value;
			}
			set
			{
				this.value = value;
			}
		}

		internal ItemInfo(PageLayout layout, SPSite site)
		{
			CommonUtilities.ConfirmNotNull(site, "site");
			description = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(layout.Description);
			name = layout.UIDisplayName;
			string previewImageUrl = layout.PreviewImageUrl;
			if (!string.IsNullOrEmpty(previewImageUrl))
			{
				previewimageurl = previewImageUrl;
			}
			else
			{
				previewimageurl = CommonUtilities.GetDefaultPageLayoutPreviewImageUrl(site);
			}
			value = ((SPItem)layout.ListItem).ID.ToString(CultureInfo.InvariantCulture);
		}

		internal static ItemInfo[] PopulateDataList(PageLayout[] layouts, SPSite site)
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			if (layouts.Length <= 0)
			{
				throw new SPException(Resources.GetString("ErrorMissingLayoutFilesForPageUI"));
			}
			ItemInfo[] array = new ItemInfo[layouts.Length];
			for (int i = 0; i < layouts.Length; i = checked(i + 1))
			{
				ref ItemInfo reference = ref array[i];
				reference = new ItemInfo(layouts[i], site);
			}
			return array;
		}
	}

	private ITemplate templateControl;

	private DropDownListDetailTemplateContainer templateControlContainer;

	private DropDownList dropDownList;

	private string clientCallbackOnDescriptionChanged = "setInnerHTML";

	private string clientCallbackOnPreviewImageChanged = "setSrcAttribute";

	private string clientCallbackOnNameChanged = "null";

	private ItemInfo[] dataList;

	private string dropDownListId = "ChromeSelectDropdownList";

	private bool showImage = true;

	public override Unit Width
	{
		get
		{
			return dropDownList.Width;
		}
		set
		{
			dropDownList.Width = value;
		}
	}

	[Bindable(true)]
	[Category("Behavior")]
	[DefaultValue("")]
	public bool ShowImage
	{
		get
		{
			return showImage;
		}
		set
		{
			showImage = value;
		}
	}

	[Bindable(true)]
	[Category("Behavior")]
	[DefaultValue("")]
	public string ClientCallbackOnDescriptionChanged
	{
		get
		{
			return clientCallbackOnDescriptionChanged;
		}
		set
		{
			clientCallbackOnDescriptionChanged = value;
		}
	}

	[Bindable(true)]
	[Category("Behavior")]
	[DefaultValue("")]
	public string ClientCallbackOnNameChanged
	{
		get
		{
			return clientCallbackOnNameChanged;
		}
		set
		{
			clientCallbackOnNameChanged = value;
		}
	}

	[Bindable(true)]
	[Category("Behavior")]
	[DefaultValue("")]
	public string ClientCallbackOnPreviewImageChanged
	{
		get
		{
			return clientCallbackOnPreviewImageChanged;
		}
		set
		{
			clientCallbackOnPreviewImageChanged = value;
		}
	}

	[Bindable(true)]
	[Category("Appearance")]
	[DefaultValue("")]
	public string Name => CurrentItem.Name;

	[Bindable(true)]
	[Category("Behavior")]
	[DefaultValue("")]
	public string DescriptionHtml => CurrentItem.DescriptionHtml;

	[Bindable(true)]
	[Category("Behavior")]
	[DefaultValue("")]
	public string PreviewImageUrl => CurrentItem.PreviewImageUrl;

	[Bindable(false)]
	protected DropDownListDetailTemplateContainer TemplateControlContainer
	{
		get
		{
			EnsureChildControls();
			return templateControlContainer;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[TemplateContainer(typeof(DropDownListDetailTemplateContainer))]
	[TemplateInstance(TemplateInstance.Single)]
	public ITemplate Template_Control
	{
		get
		{
			return templateControl;
		}
		set
		{
			templateControl = value;
		}
	}

	public ItemInfo[] DataList
	{
		get
		{
			if (dataList == null)
			{
				dataList = ViewState["DataList"] as ItemInfo[];
			}
			return dataList;
		}
		set
		{
			ViewState["DataList"] = value;
			EnsureChildControls();
			DropDownList.Items.Clear();
			ItemInfo[] array = DataList;
			for (int i = 0; i < array.Length; i++)
			{
				ItemInfo itemInfo = array[i];
				DropDownList.Items.Add(new ListItem(itemInfo.Name, itemInfo.Value));
			}
		}
	}

	public string SelectedValue => DropDownList.SelectedValue;

	public string DropDownListId
	{
		get
		{
			return dropDownListId;
		}
		set
		{
			dropDownListId = value;
		}
	}

	private DropDownList DropDownList
	{
		get
		{
			EnsureChildControls();
			return dropDownList;
		}
	}

	private ItemInfo CurrentItem => DataList[DropDownList.SelectedIndex];

	public bool SetSelectionByValue(string value)
	{
		int num = 0;
		ItemInfo[] array = DataList;
		foreach (ItemInfo itemInfo in array)
		{
			if (string.Compare(itemInfo.Value, value, StringComparison.OrdinalIgnoreCase) == 0)
			{
				DropDownList.SelectedIndex = num;
				return true;
			}
			num = checked(num + 1);
		}
		return false;
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
	}

	protected override void CreateChildControls()
	{
		Controls.Clear();
		templateControlContainer = new DropDownListDetailTemplateContainer(this);
		ITemplate template_Control = Template_Control;
		if (template_Control != null)
		{
			template_Control.InstantiateIn(templateControlContainer);
			Controls.Add(templateControlContainer);
			dropDownList = templateControlContainer.FindControl(dropDownListId) as DropDownList;
		}
		else
		{
			templateControlContainer.Controls.Add(new LiteralControl("<table>\r\n                    <tr>\r\n                        <td colspan=\"2\">"));
			dropDownList = new DropDownList();
			if (!string.IsNullOrEmpty(dropDownListId))
			{
				dropDownList.ID = dropDownListId;
			}
			templateControlContainer.Controls.Add(dropDownList);
			templateControlContainer.Controls.Add(new LiteralControl("</td>\r\n                    </tr>\r\n                    <tr>\r\n                        <td  valign=\"top\">"));
			if (ShowImage)
			{
				templateControlContainer.Controls.Add(new LiteralControl("<img style=\"width: 3in;\" id=\"previewImageTarget\" alt=\"\" />\r\n                            <br>"));
			}
			templateControlContainer.Controls.Add(new LiteralControl("<div id=\"descriptionTarget\" class=\"ms-vb\" />\r\n                        </td>\r\n                    </tr>\r\n                </table>"));
			Controls.Add(templateControlContainer);
		}
		dropDownList.ToolTip = ToolTip;
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		checked
		{
			if (DataList != null && DataList.Length != 0)
			{
				Type type = GetType();
				ScriptLink.Register(Page, "SelectorControls.js", SPUtility.ContextCompatibilityLevel < 15);
				string text = "layoutState_" + ClientID;
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("var " + text + "= new LayoutSelectionControl(new Array(");
				for (int i = 0; i < DataList.Length; i++)
				{
					bool flag = i == DataList.Length - 1;
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "new LayoutInfo('{0}','{1}', '{2}'){3}", SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(DataList[i].Name)), SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.NoEncode(DataList[i].DescriptionHtml)), SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.NoEncode(DataList[i].PreviewImageUrl)), flag ? "" : ",");
				}
				string text2 = FindId(TemplateControlContainer, "nameTarget");
				string text3 = FindId(TemplateControlContainer, "descriptionTarget");
				string text4 = FindId(TemplateControlContainer, "previewImageTarget");
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "), {0}, {1}, {2}, '{3}', '{4}', '{5}', '{6}', '{7}');", ClientCallbackOnNameChanged, ClientCallbackOnDescriptionChanged, ClientCallbackOnPreviewImageChanged, ClientID, text2, text3, text4, dropDownList.ClientID);
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}.OnInit({1});", new object[2] { text, dropDownList.SelectedIndex });
				SPPageContentManager.RegisterStartupScript(Page, type, ClientID, stringBuilder.ToString());
				dropDownList.Attributes.Add("onchange", text + ".OnSelectionChanged(this)");
			}
		}
	}

	private static string FindId(Control container, string id)
	{
		Control control = container.FindControl(id);
		if (control == null)
		{
			return id;
		}
		return control.ClientID;
	}
}
