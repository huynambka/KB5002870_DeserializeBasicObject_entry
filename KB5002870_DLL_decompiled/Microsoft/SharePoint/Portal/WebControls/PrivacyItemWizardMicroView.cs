using System;
using System.Collections;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PrivacyItemWizardMicroView : PrivacyItemView
{
	protected const string strWizEditWorkgroupPrefixId = "editWkgrp_";

	protected const string strWizEditPrivacyPrefixId = "editPriv_";

	private const string linksEnabledForEditId = "linksEnabledForEdit";

	private Hashtable m_htLinksEnabledForEdit = new Hashtable();

	public PrivacyItemWizardMicroView(LinkProvider linkProvider)
		: base(linkProvider)
	{
	}

	public static PrivacyItemWizardMicroView GetInstance(Control ctrl)
	{
		if (ctrl == null)
		{
			return null;
		}
		if (ctrl is PrivacyItemWizardMicroView)
		{
			return (PrivacyItemWizardMicroView)(object)ctrl;
		}
		foreach (Control control in ctrl.Controls)
		{
			PrivacyItemWizardMicroView instance = GetInstance(control);
			if (instance != null)
			{
				return instance;
			}
		}
		return null;
	}

	public void SaveChanges()
	{
		UserProfile userProfile = GetUserProfile();
		m_LinkProvider.OnInit(userProfile);
		foreach (PrivacyItem item in m_LinkProvider.GetEnumerable())
		{
			string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "editWkgrp_" + item.ID.ToString(CultureInfo.CurrentCulture), (SPRequestParameterSource)1);
			string value2 = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "editPriv_" + item.ID.ToString(CultureInfo.CurrentCulture), (SPRequestParameterSource)1);
			try
			{
				bool flag = false;
				if (item is Colleague)
				{
					Colleague colleague = (Colleague)item;
					if (value != null)
					{
						bool flag2 = value == "1";
						if (colleague.IsInWorkGroup != flag2)
						{
							colleague.IsInWorkGroup = flag2;
							flag = true;
						}
					}
				}
				if (item.Policy.UserOverridePrivacy && item.IsPrivacyLevelEditable && value2 != null)
				{
					Privacy privacy = (Privacy)int.Parse(value2, NumberFormatInfo.CurrentInfo);
					if (item.PrivacyLevel != privacy)
					{
						item.PrivacyLevel = privacy;
						flag = true;
					}
				}
				if (flag)
				{
					item.Commit();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(929593965u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Silently ignored: failed to commit privacy item for '{0}': {1}.", (string)userProfile["AccountName"].Value, ex);
			}
		}
	}

	internal override string GenerateHtmlResultFooter()
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		StringBuilder stringBuilder = ((DataResultBase)this).AcquireStringBuilder(512);
		stringBuilder.Append("<tr><td colspan='");
		stringBuilder.Append(HttpEncodingUtility.HtmlAttributeEncode(checked(((DataResultBase)this).TotalColumnNumber - 1).ToString(NumberFormatInfo.CurrentInfo)));
		stringBuilder.Append("'></td><td class=' ms-addnew'>");
		stringBuilder.Append("<img src='/_layouts/images/rect.gif' alt=''>&nbsp;");
		stringBuilder.Append("<a id='mngLink' class='ms-addnew' href='");
		stringBuilder.Append(SPHttpUtility.HtmlUrlAttributeEncode(m_LinkProvider.GetDetailLink()));
		stringBuilder.Append("'>");
		stringBuilder.Append(SPHttpUtility.HtmlEncode(StringResourceManager.GetString(m_LinkProvider.AdminPageLocId)));
		stringBuilder.Append("</a>");
		stringBuilder.Append("</td></tr>");
		string result = stringBuilder.ToString();
		((DataResultBase)this).ReleaseStringBuilder(stringBuilder);
		return result;
	}

	protected override void OnInit(object sender, EventArgs e)
	{
		((DataResultBase)this).SupportGroupBy = false;
		((DataResultBase)this).GroupByList = null;
		((DataResultBase)this).SupportSortBy = false;
		((DataResultBase)this).SupportActionsMenu = false;
		((DataResultBase)this).SpacingStyleSheetID = 41;
		((DataResultBase)this).MaxMatchingItemsNumber = 0;
		((DataResultBase)this).IncludeManagementControls = false;
		((DataResultBase)this).SupportItemIcon = false;
		GenerateJavascriptForEditButton();
		GetLinksEnabledForEdit();
		((QueryResultBase)this).OnInit(sender, e);
	}

	protected void GenerateJavascriptForEditButton()
	{
		string text = "\r\nfunction enableEdit(linkId)\r\n{\r\n    var enabled = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode("linksEnabledForEdit") + "');\r\n    if (enabled != null)\r\n    {\r\n        enabled.value = enabled.value + ',' + linkId;\r\n    }\r\n\r\n    var privT = document.getElementById('t_" + SPHttpUtility.EcmaScriptStringLiteralEncode("editPriv_") + "' + linkId);\r\n    var privD = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode("editPriv_") + "' + linkId);\r\n    var wkgT = document.getElementById('t_" + SPHttpUtility.EcmaScriptStringLiteralEncode("editWkgrp_") + "' + linkId);\r\n    var wkgD = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode("editWkgrp_") + "' + linkId);\r\n    if (wkgD != null)\r\n    {\r\n        wkgD.style.display = '';\r\n        if (wkgT != null)\r\n            wkgT.style.display = 'none';\r\n    }\r\n    if (privD != null)\r\n    {\r\n        privD.style.display = '';\r\n        privD.focus();\r\n        if (privT != null)\r\n            privT.style.display = 'none';\r\n    } \r\n}\r\n";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "__EDITBTNSCRIPT__", text);
	}

	protected override void GenerateHtmlForRowColumn(DataRow oneDataRow, StringBuilder strbColumnHtml, int iColumn)
	{
		if (iColumn == 0)
		{
			object dataRowColumnValue = ((DataResultBase)this).GetDataRowColumnValue((object)oneDataRow, (object)((DataResultBase)this).m_rgColumnURIs[iColumn]);
			string text = dataRowColumnValue as string;
			if (string.IsNullOrEmpty(text))
			{
				text = StringResourceManager.GetString((LocStringId)5489);
			}
			strbColumnHtml.Append(SPHttpUtility.HtmlEncode(text));
		}
		else
		{
			((QueryResultBase)this).GenerateHtmlForRowColumn(oneDataRow, strbColumnHtml, iColumn);
		}
	}

	protected void GenerateHtmlForPrivacyEdit(DataRow oneDataRow, StringBuilder strbColumnHtml)
	{
		int num = (int)oneDataRow["LinkID"];
		Privacy privacy = (Privacy)oneDataRow["ItemSecurity"];
		Guid policyId = (Guid)oneDataRow["PolicyId"];
		IPrivacyPolicyItem privacyPolicyItem = PrivacyPolicyManager.GetInstance()[policyId];
		string text = "editPriv_" + num.ToString(NumberFormatInfo.CurrentInfo);
		int? num2 = SPRequestParameterUtility.TryGetValue<int?>(((Control)(object)this).Page.Request, text, (SPRequestParameterSource)1, 0, (IFormatProvider)NumberFormatInfo.CurrentInfo);
		if (num2.HasValue)
		{
			try
			{
				privacy = (Privacy)num2.Value;
				_ = "edit" + num;
			}
			catch
			{
			}
		}
		strbColumnHtml.Append("<div id='t_");
		strbColumnHtml.Append(HttpEncodingUtility.HtmlAttributeEncode(text));
		strbColumnHtml.Append("'>");
		strbColumnHtml.Append(UserProfileGlobal.GetPublicOrPrivateLocalizedString(privacy));
		strbColumnHtml.Append("</div>");
		if (privacyPolicyItem.UserOverridePrivacy)
		{
			strbColumnHtml.Append("<select name='");
			strbColumnHtml.Append(HttpEncodingUtility.HtmlAttributeEncode(text));
			strbColumnHtml.Append("' id='");
			strbColumnHtml.Append(HttpEncodingUtility.HtmlAttributeEncode(text));
			strbColumnHtml.Append("' style='display:none'>");
			GenerateHtmlForPrivacyLevel(strbColumnHtml, Privacy.Public, privacy, privacyPolicyItem.DefaultPrivacy);
			GenerateHtmlForPrivacyLevel(strbColumnHtml, Privacy.Private, privacy, privacyPolicyItem.DefaultPrivacy);
			strbColumnHtml.Append("</select>");
		}
	}

	protected void GenerateHtmlForEditButton(DataRow oneDataRow, StringBuilder strbColumnHtml, string editMode)
	{
		int num = (int)oneDataRow["LinkID"];
		_ = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.LayoutsPageWithSubWeb, "QuickLinks.aspx") + "?Mode=" + editMode + "&LinkID=" + num;
		string attributeToEncode = "edit" + num;
		Guid policyId = (Guid)oneDataRow["PolicyId"];
		IPrivacyPolicyItem privacyPolicyItem = PrivacyPolicyManager.GetInstance()[policyId];
		strbColumnHtml.Append("<a id='");
		strbColumnHtml.Append(HttpEncodingUtility.HtmlAttributeEncode(attributeToEncode));
		strbColumnHtml.Append("' href='javascript:enableEdit(");
		strbColumnHtml.Append(num);
		strbColumnHtml.Append(",");
		strbColumnHtml.Append(privacyPolicyItem.UserOverridePrivacy ? "1" : "0");
		strbColumnHtml.Append(");'>");
		strbColumnHtml.Append(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)1815)));
		strbColumnHtml.Append("</a>");
	}

	protected virtual void GetLinksEnabledForEdit()
	{
		string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "linksEnabledForEdit", (SPRequestParameterSource)1);
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "linksEnabledForEdit", (string)null);
		if (value != null)
		{
			string[] array = value.Split(',');
			foreach (string text in array)
			{
				if (!string.IsNullOrEmpty(text))
				{
					int num = int.MinValue;
					try
					{
						num = int.Parse(text, NumberFormatInfo.CurrentInfo);
					}
					catch
					{
					}
					m_htLinksEnabledForEdit[num] = null;
				}
			}
		}
		StringBuilder stringBuilder = ((DataResultBase)this).AcquireStringBuilder(512);
		foreach (int key in m_htLinksEnabledForEdit.Keys)
		{
			stringBuilder.Append("enableEdit(");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(key.ToString(NumberFormatInfo.CurrentInfo)));
			stringBuilder.Append(");");
		}
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "__ENABLELINKSFOREDIT__", stringBuilder.ToString());
		((DataResultBase)this).ReleaseStringBuilder(stringBuilder);
	}
}
