using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:sharepoint:portal:privacyitemviewer")]
public class PrivacyItemViewer : WebPart, IDesignTimeHtmlProvider
{
	protected string _TextForNoResults;

	protected LinkProvider _Provider;

	protected string _ResultListID;

	protected string _ExpandGroupString;

	protected string _CollapseGroupString;

	protected string _ID;

	protected int _GroupColumns = 1;

	private int _DisplayRows = 10;

	[DefaultValue(1)]
	[Resources("QueryBase_DisplayColumns_Text", "PrivacyItemViewer_DisplayProperties", "QueryBase_DisplayColumns_Text")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public virtual int DisplayColumns
	{
		get
		{
			return _GroupColumns;
		}
		set
		{
			if (value < 1)
			{
				value = 1;
			}
			if (value > 5)
			{
				value = 5;
			}
			_GroupColumns = value;
		}
	}

	[DefaultValue(10)]
	[Resources("QueryBase_DisplayRows_Text", "PrivacyItemViewer_DisplayProperties", "QueryBase_DisplayRows_Text")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public int DisplayRows
	{
		get
		{
			return _DisplayRows;
		}
		set
		{
			if (value < 1)
			{
				value = 1;
			}
			if (value > 100)
			{
				value = 100;
			}
			_DisplayRows = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public override string LoadResource(string strId)
	{
		return StringResourceManager.GetStringByStringId(strId);
	}

	public PrivacyItemViewer()
	{
	}

	public PrivacyItemViewer(LinkProvider provider)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_Provider = provider;
		_ExpandGroupString = StringResourceManager.GetString(_Provider.ExpandGroupLocId);
		_CollapseGroupString = StringResourceManager.GetString(_Provider.CollapseGroupLocId);
		((Control)this).Init += OnInit;
		((Control)this).Load += OnLoad;
		((Control)this).PreRender += OnPreRender;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	protected virtual void OnInit(object sender, EventArgs e)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	protected virtual void OnLoad(object sender, EventArgs e)
	{
		if (_Provider != null)
		{
			try
			{
				_Provider.OnInit(RetrieveUserProfile());
			}
			catch (PrivacyPolicyNotFoundException ex)
			{
				ULS.SendTraceTag(959473765u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Critical Error retrieving privacy policy: {0}", ex);
				ErrorUtility.RedirectToStandardErrorPage(StringResourceManager.GetString((LocStringId)7216));
			}
			if (_Provider.IsFeatureDisabled)
			{
				((WebPart)(object)this).Hidden = true;
			}
			string detailLink = _Provider.GetDetailLink();
			if (detailLink != null)
			{
				((WebPart)(object)this).TitleUrl = detailLink;
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		_ID = _ResultListID + "SRCHRES";
		writer.AddAttribute(HtmlTextWriterAttribute.Id, _ID);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-qrblinks");
		writer.AddAttribute(HtmlTextWriterAttribute.Border, "0");
		writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
		writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
		writer.AddAttribute(HtmlTextWriterAttribute.Style, "margin: 0px 1px 0px 1px;");
		writer.AddAttribute(HtmlTextWriterAttribute.Width, "100%");
		writer.RenderBeginTag(HtmlTextWriterTag.Table);
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		string strA = null;
		List<GroupInfo> list = new List<GroupInfo>();
		GroupInfo groupInfo = null;
		PrivacyItem[] items = _Provider.GetItems(((Control)(object)this).Page);
		PrivacyItem[] array = items;
		checked
		{
			foreach (PrivacyItem privacyItem in array)
			{
				if (string.Compare(strA, privacyItem.Group, StringComparison.OrdinalIgnoreCase) != 0)
				{
					groupInfo = new GroupInfo();
					groupInfo.GroupName = privacyItem.Group;
					groupInfo.ItemsInGroup = 0;
					list.Add(groupInfo);
					strA = privacyItem.Group;
				}
				groupInfo.ItemsInGroup++;
				num3++;
			}
			if (num3 == 0)
			{
				RenderNoItems(writer);
			}
			else
			{
				strA = null;
				PrivacyItem[] array2 = items;
				foreach (PrivacyItem privacyItem2 in array2)
				{
					if (string.Compare(strA, privacyItem2.Group, StringComparison.OrdinalIgnoreCase) != 0)
					{
						if (strA != null)
						{
							if (RenderEmptyCells(num2, writer))
							{
								writer.RenderEndTag();
							}
							if (ShouldRenderMoreLink(num4, list[num - 1]))
							{
								RenderShowMoreLink(num, num2, writer);
							}
						}
						RenderGroupRow(privacyItem2.Group, writer);
						strA = privacyItem2.Group;
						num2 = 0;
						num4 = 0;
						num++;
					}
					if (unchecked(num2 % DisplayColumns) == 0)
					{
						if (ShouldRenderMoreLink(num4, list[num - 1]))
						{
							writer.AddAttribute(HtmlTextWriterAttribute.Class, "groupHide");
							if (!list[num - 1].Expanded && IsHighlighted(privacyItem2))
							{
								list[num - 1].Expanded = true;
								string text = num.ToString(CultureInfo.CurrentCulture) + _ID + "_Link";
								string text2 = string.Format(CultureInfo.CurrentCulture, "setTimeout('AutoExpand(\"{0}\")', 0);", new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(text) });
								SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "__AutoExpand__" + text, text2);
							}
						}
						writer.AddAttribute(HtmlTextWriterAttribute.Id, num.ToString(CultureInfo.CurrentCulture) + _ID);
						writer.RenderBeginTag(HtmlTextWriterTag.Tr);
					}
					string padding = "3px 1px 3px 1px";
					if (privacyItem2 is Colleague)
					{
						padding = "1px 5px 1px 5px";
					}
					RenderItem(num.ToString(CultureInfo.CurrentCulture) + _ID + num2.ToString(CultureInfo.CurrentCulture), padding, privacyItem2, writer);
					num2++;
					if (unchecked(num2 % DisplayColumns) == 0)
					{
						writer.RenderEndTag();
						num4++;
					}
				}
				if (RenderEmptyCells(num2, writer))
				{
					writer.RenderEndTag();
				}
				if (ShouldRenderMoreLink(num4, list[num - 1]))
				{
					RenderShowMoreLink(num, num2, writer);
				}
			}
			RenderFooter(num3, writer);
			writer.RenderEndTag();
		}
	}

	private bool ShouldRenderMoreLink(int rows, GroupInfo info)
	{
		if (rows >= DisplayRows)
		{
			return info.ItemsInGroup > checked(DisplayColumns * (DisplayRows + 1));
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	protected virtual void OnPreRender(object sender, EventArgs args)
	{
		ScriptLink.Register(((Control)(object)this).Page, "portal.js", false, true);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected void RenderNoItems(HtmlTextWriter writer)
	{
		if (writer != null)
		{
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			writer.AddAttribute(HtmlTextWriterAttribute.Colspan, DisplayColumns.ToString(CultureInfo.CurrentCulture));
			writer.AddAttribute(HtmlTextWriterAttribute.Style, "padding:5px 5px 5px 5px;");
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-descriptiontext");
			writer.RenderBeginTag(HtmlTextWriterTag.Span);
			writer.Write(_TextForNoResults);
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected void RenderShowMoreLink(int groupNumber, int count, HtmlTextWriter writer)
	{
		if (writer != null)
		{
			string text = groupNumber.ToString(CultureInfo.CurrentCulture) + _ID + "_Link";
			string newValue = checked(count - DisplayRows * DisplayColumns).ToString(CultureInfo.CurrentCulture);
			string text2 = _ExpandGroupString.Replace("%1", newValue);
			string text3 = _CollapseGroupString.Replace("%1", newValue);
			string value = string.Format(CultureInfo.CurrentCulture, "javascript:ShowHidePrivacyRow('{0}','{1}', '{2}', '{3}', '{4}');", SPHttpUtility.EcmaScriptStringLiteralEncode(_ID), SPHttpUtility.EcmaScriptStringLiteralEncode(groupNumber.ToString(CultureInfo.CurrentCulture)), SPHttpUtility.EcmaScriptStringLiteralEncode(text), SPHttpUtility.EcmaScriptStringLiteralEncode(text3), SPHttpUtility.EcmaScriptStringLiteralEncode(text2));
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			writer.AddAttribute(HtmlTextWriterAttribute.Colspan, DisplayColumns.ToString(CultureInfo.CurrentCulture));
			writer.AddAttribute(HtmlTextWriterAttribute.Style, "padding: 0px 5px 0px 5px;");
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-vb");
			writer.AddAttribute(HtmlTextWriterAttribute.Href, value);
			writer.AddAttribute(HtmlTextWriterAttribute.Id, text);
			writer.RenderBeginTag(HtmlTextWriterTag.A);
			writer.AddAttribute(HtmlTextWriterAttribute.Src, "/_layouts/images/downarrow.png");
			writer.AddAttribute("align", "absmiddle");
			writer.AddAttribute(HtmlTextWriterAttribute.Id, text + "_icon");
			writer.RenderBeginTag(HtmlTextWriterTag.Img);
			writer.RenderEndTag();
			writer.WriteEncodedText(text2);
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
		}
	}

	private bool RenderEmptyCells(int itemCounter, HtmlTextWriter writer)
	{
		int num = itemCounter % DisplayColumns;
		if (num == 0)
		{
			return false;
		}
		checked
		{
			for (int i = 0; i < DisplayColumns - num; i++)
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				writer.RenderEndTag();
			}
			return true;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected void RenderGroupRow(string groupName, HtmlTextWriter writer)
	{
		if (writer != null)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Id, "M_" + _ResultListID);
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			writer.AddAttribute(HtmlTextWriterAttribute.Style, "padding:5px 1px 3px 1px;");
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-wpsubheading");
			writer.AddAttribute(HtmlTextWriterAttribute.Colspan, DisplayColumns.ToString(CultureInfo.CurrentCulture));
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			writer.WriteEncodedText(groupName);
			writer.RenderEndTag();
			writer.RenderEndTag();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	protected virtual void RenderItemImage(PrivacyItem item, HtmlTextWriter writer)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	protected virtual void RenderItemLink(PrivacyItem item, HtmlTextWriter writer)
	{
		writer.WriteEncodedText(item.Title);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	protected virtual bool IsHighlighted(PrivacyItem item)
	{
		return false;
	}

	private void RenderItem(string id, string padding, PrivacyItem item, HtmlTextWriter writer)
	{
		int num = 100 / DisplayColumns;
		writer.AddAttribute(HtmlTextWriterAttribute.Id, id);
		writer.AddAttribute(HtmlTextWriterAttribute.Width, num.ToString(CultureInfo.CurrentCulture) + "%");
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-vb");
		writer.AddAttribute(HtmlTextWriterAttribute.Style, "padding: " + padding + ";");
		writer.RenderBeginTag(HtmlTextWriterTag.Td);
		bool flag = IsHighlighted(item);
		if (flag)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-diffchange");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
		}
		RenderItemImage(item, writer);
		writer.Write("&nbsp;");
		RenderItemLink(item, writer);
		if (flag)
		{
			writer.RenderEndTag();
		}
		writer.RenderEndTag();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected UserProfile RetrieveUserProfile()
	{
		if (((Control)(object)this).Page is IPersonalPage)
		{
			if (!((IPersonalPage)((Control)(object)this).Page).IsPersonal && ((IPersonalPage)((Control)(object)this).Page).IsProfileError)
			{
				((WebPart)(object)this).Hidden = true;
				return null;
			}
			return ((IPersonalPage)((Control)(object)this).Page).Profile;
		}
		return PersonalSpaceGlobal2.GetUserProfileNotPersonalPage(((Control)(object)this).Page);
	}

	private void RenderFooter(int items, HtmlTextWriter writer)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		if (!(((Control)(object)this).Page is IPersonalPage personalPage) || !personalPage.Profile.IsSelf || !personalPage.Profile.CanPersonalize)
		{
			return;
		}
		SPServiceContext current = SPServiceContext.Current;
		UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(current);
		string mySitePortalUrl = proxy.GetMySitePortalUrl(ServerApplication.CurrentUrlZone, current);
		bool flag = mySitePortalUrl != null && _Provider.ShowNewLink;
		bool flag2 = items > 0;
		if (flag2 || flag)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Style, "height:5px;");
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			writer.AddAttribute(HtmlTextWriterAttribute.Style, "height:5px;");
			writer.AddAttribute(HtmlTextWriterAttribute.Colspan, DisplayColumns.ToString(CultureInfo.CurrentCulture));
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-partline");
			writer.AddAttribute(HtmlTextWriterAttribute.Style, "height:1px;");
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			writer.AddAttribute(HtmlTextWriterAttribute.Style, "height:1px;");
			writer.AddAttribute(HtmlTextWriterAttribute.Colspan, DisplayColumns.ToString(CultureInfo.CurrentCulture));
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			writer.AddAttribute(HtmlTextWriterAttribute.Src, SafeGetResourceFilePath(ResourceFileContext.SharedImage, "blank.gif"));
			writer.AddAttribute(HtmlTextWriterAttribute.Alt, string.Empty);
			writer.AddAttribute(HtmlTextWriterAttribute.Width, "1");
			writer.AddAttribute(HtmlTextWriterAttribute.Height, "1");
			writer.RenderBeginTag(HtmlTextWriterTag.Img);
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
			if (flag)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Style, "padding-top:5px;");
				writer.RenderBeginTag(HtmlTextWriterTag.Tr);
				writer.AddAttribute(HtmlTextWriterAttribute.Colspan, DisplayColumns.ToString(CultureInfo.CurrentCulture));
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-addnew");
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				writer.Write("&nbsp;");
				writer.AddAttribute(HtmlTextWriterAttribute.Src, SafeGetResourceFilePath(ResourceFileContext.SharedImage, "rect.gif"));
				writer.AddAttribute(HtmlTextWriterAttribute.Alt, string.Empty);
				writer.RenderBeginTag(HtmlTextWriterTag.Img);
				writer.RenderEndTag();
				writer.Write("&nbsp;");
				string value = PersonalSpaceGlobal.EnsureTrailingSlash(mySitePortalUrl) + "_layouts/QuickLinks.aspx?Mode=" + _Provider.LinkMode;
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-addnew");
				writer.AddAttribute(HtmlTextWriterAttribute.Href, value);
				writer.AddAttribute(HtmlTextWriterAttribute.Id, _ID + "Add");
				writer.RenderBeginTag(HtmlTextWriterTag.A);
				writer.Write(SPHttpUtility.HtmlEncode(StringResourceManager.GetString(_Provider.CreateNewLocId)));
				writer.RenderEndTag();
				writer.RenderEndTag();
				writer.RenderEndTag();
			}
			if (flag2)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Style, "padding-top:5px;");
				writer.RenderBeginTag(HtmlTextWriterTag.Tr);
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-addnew");
				writer.AddAttribute(HtmlTextWriterAttribute.Colspan, DisplayColumns.ToString(CultureInfo.CurrentCulture));
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				writer.Write("&nbsp;");
				writer.AddAttribute(HtmlTextWriterAttribute.Src, SafeGetResourceFilePath(ResourceFileContext.SharedImage, "rect.gif"));
				writer.AddAttribute(HtmlTextWriterAttribute.Alt, string.Empty);
				writer.RenderBeginTag(HtmlTextWriterTag.Img);
				writer.RenderEndTag();
				writer.Write("&nbsp;");
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-addnew");
				writer.AddAttribute(HtmlTextWriterAttribute.Href, SPHttpUtility.UrlPathEncode(_Provider.GetDetailLink(), true));
				writer.AddAttribute(HtmlTextWriterAttribute.Id, _ID + "Manage");
				writer.RenderBeginTag(HtmlTextWriterTag.A);
				writer.Write(SPHttpUtility.HtmlEncode(StringResourceManager.GetString(_Provider.AdminPageLocId)));
				writer.RenderEndTag();
				writer.RenderEndTag();
				writer.RenderEndTag();
			}
		}
	}

	protected static string SafeGetResourceFilePath(ResourceFileContext rfcFile, string strFileName)
	{
		try
		{
			return ResourceFilePath.GetResourceFileUrl(rfcFile, strFileName);
		}
		catch (Exception)
		{
			return string.Empty;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public virtual string GetDesignTimeHtml()
	{
		StringBuilder stringBuilder = new StringBuilder(512);
		StringWriter writer = new StringWriter(stringBuilder, CultureInfo.CurrentCulture);
		HtmlTextWriter writer2 = new HtmlTextWriter(writer);
		((Control)(object)this).Render(writer2);
		return stringBuilder.ToString();
	}
}
