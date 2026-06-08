using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ListSyndicationSettings : RssFeedPage
{
	protected RadioButton EnabledTrue;

	protected RadioButton EnabledFalse;

	protected RadioButton LimDescTrue;

	protected RadioButton LimDescFalse;

	protected RadioButton FileEnclosureTrue;

	protected RadioButton FileEnclosureFalse;

	protected RadioButton FileLinkTrue;

	protected RadioButton FileLinkFalse;

	protected TextBox TxtChannelTitle;

	protected TextBox TxtChannelDescription;

	protected TextBox TxtChannelImageUrl;

	protected TextBox TxtItemLimit;

	protected TextBox TxtDayLimit;

	protected HtmlInputHidden HdnSelectedCols;

	protected HtmlInputHidden HdnColSortOrder;

	protected HtmlInputHidden HdnColNames;

	protected InputFormSection EnclosuresSection;

	protected override void OnLoad(EventArgs e)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(e);
		ListPageBase.ThrowIfNoListQueryString();
		Guid value;
		try
		{
			value = SPRequestParameterUtility.GetValue<Guid?>(((Page)(object)this).Request, "List", (SPRequestParameterSource)2).Value;
		}
		catch (Exception)
		{
			string text = "MissingRequiredQueryString";
			string text2 = SPResource.GetString(text, new object[1] { "List" });
			throw new SPException(text2);
		}
		m_spList = ((UnsecuredLayoutsPageBase)this).Web.Lists.GetList(value, true);
		((SPSecurableObject)m_spList).CheckPermissions((SPBasePermissions)2048);
		((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)m_spList;
		if (!((Page)(object)this).IsPostBack)
		{
			if (!((UnsecuredLayoutsPageBase)this).Web.AllowRssFeeds)
			{
				throw new SPException((string)((TemplateControl)(object)this).GetGlobalResourceObject("wss", "listsyndication_exception_rssdisabled"));
			}
			if (m_spList.Views.GetViewByDisplayName("RssView", false) == null)
			{
				InitializeListRssSettings(m_spList);
			}
			LoadControls();
		}
	}

	protected void ApplyListSyndicationSettings(object sender, EventArgs e)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Invalid comparison between Unknown and I4
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnsecuredLayoutsPageBase)this).Web.AllowRssFeeds)
		{
			throw new SPException((string)((TemplateControl)(object)this).GetGlobalResourceObject("wss", "listsyndication_exception_rssdisabled"));
		}
		if (!SPUrlUtility.IsProtocolAllowed(TxtChannelImageUrl.Text))
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidUrl", new object[1] { TxtChannelImageUrl.Text }));
		}
		ReadControls();
		ApplyColumnSettings();
		string text = (((int)m_spList.BaseType == 4) ? "survedit" : "listedit");
		string text2 = text + ".aspx?List={" + m_spList.ID.ToString().ToUpper() + "}";
		SPUtility.Redirect(text2, (SPRedirectFlags)5, ((Control)(object)this).Context);
	}

	private void ApplyColumnSettings()
	{
		SPView val = m_spList.Views["RssView"];
		SPViewFieldCollection viewFields = val.ViewFields;
		string value = HdnSelectedCols.Value;
		int length = value.Length;
		string value2 = HdnColSortOrder.Value;
		string[] array = value2.Split(',');
		string value3 = HdnColNames.Value;
		string[] array2 = value3.Split(',');
		viewFields.DeleteAll();
		for (int i = 0; i < length; i++)
		{
			for (int j = 0; j < length; j++)
			{
				int num = Convert.ToInt32(array[j]);
				if (num == i && value[j] == '1')
				{
					string text = array2[j];
					string fieldName = SPHttpUtility.HtmlDecode(text);
					AddField(viewFields, fieldName);
					break;
				}
			}
		}
		val.Update();
	}

	private void LoadControls()
	{
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Invalid comparison between Unknown and I4
		bool enableSyndication = m_spList.EnableSyndication;
		object obj = GetListProperty("LimitDescriptionLength");
		object obj2 = GetListProperty("ChannelTitle");
		object obj3 = GetListProperty("ChannelDescription");
		object obj4 = GetListProperty("ChannelImageUrl");
		object obj5 = GetListProperty("ItemLimit");
		object obj6 = GetListProperty("DayLimit");
		if (obj == null)
		{
			obj = base.DefaultLimitDescriptionLength;
		}
		if (obj2 == null)
		{
			obj2 = base.DefaultListChannelTitle;
		}
		if (obj3 == null)
		{
			obj3 = base.DefaultListChannelDescription;
		}
		if (obj4 == null)
		{
			obj4 = base.DefaultImageUrl;
		}
		if (obj5 == null)
		{
			obj5 = base.DefaultMaxItems;
		}
		if (obj6 == null)
		{
			obj6 = base.DefaultMaxDays;
		}
		EnabledTrue.Checked = enableSyndication;
		EnabledFalse.Checked = !enableSyndication;
		LimDescTrue.Checked = (int)obj == 1;
		LimDescFalse.Checked = (int)obj != 1;
		TxtChannelTitle.Text = (string)obj2;
		TxtChannelDescription.Text = (string)obj3;
		TxtChannelImageUrl.Text = (string)obj4;
		TxtItemLimit.Text = ((int)obj5).ToString();
		TxtDayLimit.Text = ((int)obj6).ToString();
		if ((int)m_spList.BaseType == 1)
		{
			if (GetIntListProperty("DocumentAsEnclosure") == 1)
			{
				FileEnclosureTrue.Checked = true;
			}
			else
			{
				FileEnclosureFalse.Checked = true;
			}
			if (GetIntListProperty("DocumentAsLink") == 1)
			{
				FileLinkTrue.Checked = true;
			}
			else
			{
				FileLinkFalse.Checked = true;
			}
		}
		else
		{
			((Control)(object)EnclosuresSection).Visible = false;
		}
	}

	private void ReadControls()
	{
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Invalid comparison between Unknown and I4
		bool enableSyndication = EnabledTrue.Checked;
		bool flag = LimDescTrue.Checked;
		string text = TxtChannelImageUrl.Text;
		string text2 = TxtItemLimit.Text;
		string text3 = TxtDayLimit.Text;
		string empty = string.Empty;
		string empty2 = string.Empty;
		empty = TxtChannelTitle.Text;
		empty2 = TxtChannelDescription.Text;
		m_spList.EnableSyndication = enableSyndication;
		m_spList.Update();
		SetListProperty("LimitDescriptionLength", flag ? 1 : 0);
		SetListProperty("ChannelTitle", empty);
		SetListProperty("ChannelDescription", empty2);
		SetListProperty("ChannelImageUrl", text);
		SetListProperty("ItemLimit", Convert.ToInt32(text2));
		SetListProperty("DayLimit", Convert.ToInt32(text3));
		if ((int)m_spList.BaseType == 1)
		{
			SetListProperty("DocumentAsEnclosure", FileEnclosureTrue.Checked ? 1 : 0);
			SetListProperty("DocumentAsLink", FileLinkTrue.Checked ? 1 : 0);
		}
		UpdateListProperties();
	}

	private void AddField(SPViewFieldCollection fields, string fieldName)
	{
		fields.Add(m_spList.Fields.GetFieldByInternalName(fieldName));
	}
}
