using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebPartPages;

internal sealed class WhatsNewToolPart : FrameworkClassesToolPart
{
	private delegate void ConsumeValueDelegate(int value);

	private const string ID_DataMaxDaysRetrieve = "DataMaxDaysRetrieve";

	private const string ID_DataMaxPersonal = "DataMaxPersonal";

	private const string ID_DataMaxShared = "DataMaxShared";

	private const string ID_ShowDetails = "ShowDetails";

	private const string ID_InvalidDaysMax = "InvalidDaysMax";

	private const string ID_InvalidPersonal = "InvalidPersonal";

	private const string ID_InvalidShared = "InvalidShared";

	private const string PARAM_NUMITEMS = "wnwp_lists_numitems";

	private const string PARAM_LIST = "wnwp_list_";

	private const string PARAM_FIELD = "wnwp_filter_field_";

	private const string LISTITEM = "{{\"DN\":\"{0}\",\"GUID\":\"{1}\",\"FLD\":{2}}}";

	private const string FIELDITEM = "{{\"DN\":\"{0}\",\"IN\":\"{1}\"}}";

	private WhatsNewToolPartControl toolpartCtrl;

	public WhatsNewToolPart()
	{
		Title = WebPartPageResource.GetString("WhatsNewToolPartCaption");
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		WhatsNewWebPart whatsNewWebPart = (WhatsNewWebPart)base.ParentToolPane.SelectedAspWebPart;
		toolpartCtrl = new WhatsNewToolPartControl();
		Controls.Add(toolpartCtrl);
		TextBox textBox = (TextBox)toolpartCtrl.TemplateContainer.FindControl("DataMaxDaysRetrieve");
		if (textBox != null)
		{
			textBox.Text = whatsNewWebPart.MaxDaysRetrieve.ToString(CultureInfo.InvariantCulture);
		}
		textBox = (TextBox)toolpartCtrl.TemplateContainer.FindControl("DataMaxPersonal");
		if (textBox != null)
		{
			textBox.Text = whatsNewWebPart.NumItemsPerson.ToString(CultureInfo.InvariantCulture);
		}
		textBox = (TextBox)toolpartCtrl.TemplateContainer.FindControl("DataMaxShared");
		if (textBox != null)
		{
			textBox.Text = whatsNewWebPart.NumItemsShared.ToString(CultureInfo.InvariantCulture);
		}
		CheckBox checkBox = (CheckBox)toolpartCtrl.TemplateContainer.FindControl("ShowDetails");
		if (checkBox != null)
		{
			checkBox.Checked = whatsNewWebPart.ShowDetails;
		}
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(WhatsNewToolPart), "WhatsNewListFieldItems", GetListFieldsJSON());
		base.CreateChildControls();
	}

	private string GetInitScript()
	{
		WhatsNewWebPart whatsNewWebPart = (WhatsNewWebPart)base.ParentToolPane.SelectedAspWebPart;
		WhatsNewTargetConfig whatsNewTargetConfig = new WhatsNewTargetConfig(base.Web, whatsNewWebPart.TargetConfig);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("if (document.getElementById('wnwp_lists_table') != undefined){");
		if (whatsNewTargetConfig.Count != 0)
		{
			for (int i = 0; i < whatsNewTargetConfig.Count; i++)
			{
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "wnwp_setup_item({0});", new object[1] { whatsNewTargetConfig.GetLine(i) }));
			}
		}
		else
		{
			stringBuilder.Append("wnwp_setup_item('','');");
		}
		stringBuilder.Append("}");
		return stringBuilder.ToString();
	}

	private string GetListFieldsJSON()
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		stringBuilder.Append("var wnwp_fieldlistdic = [");
		foreach (SPList list in base.Web.Lists)
		{
			if (list.Hidden || list.BaseTemplate == SPListTemplateType.Survey)
			{
				continue;
			}
			SPField fieldByInternalName = list.Fields.GetFieldByInternalName("Modified", bThrowException: false);
			if (fieldByInternalName == null || !fieldByInternalName.Indexed)
			{
				continue;
			}
			string text = null;
			string text2 = null;
			StringBuilder stringBuilder2 = new StringBuilder("[");
			foreach (SPField field in list.Fields)
			{
				if (!field.Hidden && (field.Type == SPFieldType.User || (list.BaseTemplate == SPListTemplateType.CallTrack && field.InternalName == "V4CallTo") || (list.BaseTemplate == SPListTemplateType.Circulation && field.InternalName == "V4SendTo")))
				{
					string text3 = Utility.FakeHTMLEllipsis(field.Title, 25);
					switch (field.InternalName)
					{
					case "Editor":
						text2 = text3;
						continue;
					case "Author":
						text = text3;
						continue;
					case "ExpandedCallTo":
						continue;
					}
					stringBuilder2.Append(string.Format(CultureInfo.InvariantCulture, "{{\"DN\":\"{0}\",\"IN\":\"{1}\"}}", new object[2]
					{
						SPHttpUtility.EcmaScriptStringLiteralEncode(text3),
						field.InternalName
					}));
					stringBuilder2.Append(',');
				}
			}
			if (text != null)
			{
				stringBuilder2.Append(string.Format(CultureInfo.InvariantCulture, "{{\"DN\":\"{0}\",\"IN\":\"{1}\"}}", new object[2]
				{
					SPHttpUtility.HtmlEncode(text),
					"Author"
				}));
				stringBuilder2.Append(',');
			}
			if (text2 != null)
			{
				stringBuilder2.Append(string.Format(CultureInfo.InvariantCulture, "{{\"DN\":\"{0}\",\"IN\":\"{1}\"}}", new object[2]
				{
					SPHttpUtility.HtmlEncode(text2),
					"Editor"
				}));
				stringBuilder2.Append(',');
			}
			if (stringBuilder2.Length > 1)
			{
				stringBuilder2.Remove(stringBuilder2.Length - 1, 1);
			}
			stringBuilder2.Append("]");
			if (num++ > 0)
			{
				stringBuilder.Append(",");
			}
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "{{\"DN\":\"{0}\",\"GUID\":\"{1}\",\"FLD\":{2}}}", new object[3]
			{
				SPHttpUtility.EcmaScriptStringLiteralEncode(Utility.FakeHTMLEllipsis(list.Title, 25)),
				list.ID.ToString("D"),
				stringBuilder2.ToString()
			}));
		}
		stringBuilder.Append("];");
		return stringBuilder.ToString();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		SPPageContentManager.RegisterStartupScript(Page, typeof(WhatsNewToolPart), "WhatsNewSettingsStartup", GetInitScript());
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void ApplyChanges()
	{
		WhatsNewWebPart webPart = (WhatsNewWebPart)base.ParentToolPane.SelectedAspWebPart;
		NameValueCollection nameValueCollection = Context.Request.Params;
		string text = nameValueCollection.Get("wnwp_lists_numitems");
		if (!string.IsNullOrEmpty(text))
		{
			WhatsNewTargetConfig whatsNewTargetConfig = new WhatsNewTargetConfig(base.Web);
			int num = int.Parse(text, NumberFormatInfo.InvariantInfo);
			for (int i = 1; i <= num && i < 1000; i++)
			{
				whatsNewTargetConfig.Add(nameValueCollection.Get("wnwp_list_" + i), nameValueCollection.Get("wnwp_filter_field_" + i));
			}
			webPart.TargetConfig = whatsNewTargetConfig.GetConfig();
			bool flag = false;
			flag |= TryConsumeValue(delegate(int value)
			{
				webPart.NumItemsPerson = value;
			}, "DataMaxPersonal", "InvalidPersonal");
			flag |= TryConsumeValue(delegate(int value)
			{
				webPart.NumItemsShared = value;
			}, "DataMaxShared", "InvalidShared");
			if (flag | TryConsumeValue(delegate(int value)
			{
				webPart.MaxDaysRetrieve = value;
			}, "DataMaxDaysRetrieve", "InvalidDaysMax"))
			{
				throw new WebPartPageUserException();
			}
			CheckBox checkBox = (CheckBox)toolpartCtrl.TemplateContainer.FindControl("ShowDetails");
			webPart.ShowDetails = checkBox.Checked;
		}
	}

	private bool TryConsumeValue(ConsumeValueDelegate func, string controlID, string errorLabelID)
	{
		TextBox textBox = (TextBox)toolpartCtrl.TemplateContainer.FindControl(controlID);
		bool flag = false;
		try
		{
			int value = int.Parse(textBox.Text, NumberFormatInfo.InvariantInfo);
			func(value);
		}
		catch (FormatException)
		{
			flag = true;
		}
		catch (WebPartPageUserException)
		{
			flag = true;
		}
		Control control = toolpartCtrl.TemplateContainer.FindControl(errorLabelID);
		Control control2 = toolpartCtrl.TemplateContainer.FindControl(errorLabelID + "Div");
		control.Visible = flag;
		control2.Visible = flag;
		return flag;
	}
}
