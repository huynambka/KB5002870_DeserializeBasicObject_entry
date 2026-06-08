using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationPages.ClientPickerQuery;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FieldUser", ServerTypeId = "{EBD2FB89-E8A2-46c4-B317-9B2347121765}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPFieldUser : SPFieldLookup
{
	internal enum UserPictureSize
	{
		None = 0,
		Size_36px = 36,
		Size_48px = 48,
		Size_72px = 72,
		Size_300px = 300
	}

	private const string NameWithPictureAndDetails = "NameWithPictureAndDetails";

	private const string NameWithPicture = "NameWithPicture";

	private const string PhotoOnly = "PictureOnly";

	internal const int JOBTITLE_INDEX = 6;

	internal const int DEPARTMENT_INDEX = 5;

	internal const int PICTURE_INDEX = 4;

	internal const int TITLE_INDEX = 3;

	internal const int SIP_INDEX = 2;

	internal const int EMAIL_INDEX = 1;

	private const string defaultLookupValue = "<div class=\"ms-peopleux-vanillauser\"> </div>";

	private bool? defaultRender;

	private bool? nameWithPresence;

	private bool? withPicture;

	private bool? withPictureDetail;

	private bool? pictureOnly;

	private UserPictureSize pictureSize;

	private string renderCallback;

	private string customDetail;

	private string listFormUrl;

	private string userDispUrl;

	internal SPListItemCollection m_listItems;

	internal int m_fieldIndex;

	internal int m_rowIndex;

	private bool? m_presenceEnabled;

	private bool? hasUserLink;

	private static string picturealt1;

	private static string picturealt2;

	private string alt;

	private Dictionary<string, object> m_fieldSchema;

	private SPGroup m_selectionGroupObject;

	public override Type FieldValueType
	{
		get
		{
			if (AllowMultipleValues)
			{
				return typeof(SPFieldUserValueCollection);
			}
			return typeof(SPFieldUserValue);
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override BaseFieldControl FieldRenderingControl
	{
		get
		{
			BaseFieldControl baseFieldControl = new UserField();
			baseFieldControl.FieldName = base.InternalName;
			return baseFieldControl;
		}
	}

	[ClientCallable]
	public bool Presence
	{
		get
		{
			string fieldAttributeValue = GetFieldAttributeValue("Presence", 24);
			if ((fieldAttributeValue != null && fieldAttributeValue == "FALSE") || !SPUtilityInternal.IsUserAuthenticated)
			{
				return false;
			}
			return true;
		}
		set
		{
			SetFieldAttributeValue("Presence", value ? "TRUE" : "FALSE");
		}
	}

	[ClientCallable]
	public bool AllowDisplay
	{
		get
		{
			string text = GetFieldAttributeValue("ForcedDisplay");
			if (text == null)
			{
				text = string.Empty;
			}
			if (!(text != "***"))
			{
				return false;
			}
			return true;
		}
		set
		{
			SetFieldAttributeValue("ForcedDisplay", value ? string.Empty : "***");
		}
	}

	[ClientCallable]
	public SPFieldUserSelectionMode SelectionMode
	{
		get
		{
			string fieldAttributeValue = GetFieldAttributeValue("UserSelectionMode");
			if (string.IsNullOrWhiteSpace(fieldAttributeValue))
			{
				return SPFieldUserSelectionMode.PeopleAndGroups;
			}
			return (SPFieldUserSelectionMode)Enum.Parse(typeof(SPFieldUserSelectionMode), fieldAttributeValue);
		}
		set
		{
			string attrValue = value.ToString();
			SetFieldAttributeValue("UserSelectionMode", attrValue);
		}
	}

	[ClientCallable]
	public int SelectionGroup
	{
		get
		{
			return Convert.ToInt32(GetFieldAttributeValue("UserSelectionScope"), CultureInfo.InvariantCulture);
		}
		set
		{
			SetFieldAttributeValue("UserSelectionScope", value.ToString(CultureInfo.InvariantCulture));
		}
	}

	internal override string InternalTypeForMultiValues => "UserMulti";

	internal override string InternalTypeForNonMultiValues => "User";

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override Microsoft.SharePoint.MobileControls.SPMobileBaseFieldControl FieldRenderingMobileControl
	{
		get
		{
			if (AllowMultipleValues)
			{
				return new Microsoft.SharePoint.MobileControls.SPMobileMultiUserField();
			}
			return new Microsoft.SharePoint.MobileControls.SPMobileUserField();
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override Microsoft.SharePoint.Mobile.WebControls.SPMobileBaseFieldControl FieldRenderingMobileWebControl
	{
		get
		{
			if (AllowMultipleValues)
			{
				return new Microsoft.SharePoint.Mobile.WebControls.SPMobileMultiUserField();
			}
			return new Microsoft.SharePoint.Mobile.WebControls.SPMobileUserField();
		}
	}

	internal bool DefaultRender
	{
		get
		{
			if (defaultRender.HasValue)
			{
				return defaultRender.Value;
			}
			if (base.LookupField == "ImnName" || string.IsNullOrEmpty(base.LookupField))
			{
				defaultRender = true;
			}
			else
			{
				defaultRender = false;
			}
			return defaultRender.Value;
		}
	}

	internal bool NameWithPresence
	{
		get
		{
			if (nameWithPresence.HasValue)
			{
				return nameWithPresence.Value;
			}
			if (base.LookupField == "ImnName")
			{
				nameWithPresence = true;
			}
			else
			{
				nameWithPresence = false;
			}
			return nameWithPresence.Value;
		}
	}

	internal bool WithPicture
	{
		get
		{
			if (withPicture.HasValue)
			{
				return withPicture.Value;
			}
			if (WithPictureDetail)
			{
				withPicture = true;
			}
			else if (PictureOnly)
			{
				withPicture = true;
			}
			else if (base.LookupField == "NameWithPicture")
			{
				withPicture = true;
			}
			else
			{
				withPicture = false;
			}
			return withPicture.Value;
		}
	}

	internal bool WithPictureDetail
	{
		get
		{
			if (withPictureDetail.HasValue)
			{
				return withPictureDetail.Value;
			}
			if (base.LookupField == "NameWithPictureAndDetails")
			{
				withPictureDetail = true;
			}
			else
			{
				withPictureDetail = false;
			}
			return withPictureDetail.Value;
		}
	}

	internal bool PictureOnly
	{
		get
		{
			if (pictureOnly.HasValue)
			{
				return pictureOnly.Value;
			}
			if (base.LookupField.StartsWith("PictureOnly", StringComparison.OrdinalIgnoreCase))
			{
				pictureOnly = true;
			}
			else
			{
				pictureOnly = false;
			}
			return pictureOnly.Value;
		}
	}

	internal UserPictureSize PictureSize
	{
		get
		{
			if (pictureSize == UserPictureSize.None && base.LookupField.Contains("Size_"))
			{
				foreach (UserPictureSize value in Enum.GetValues(typeof(UserPictureSize)))
				{
					if (base.LookupField.Contains(value.ToString()))
					{
						pictureSize = value;
						return pictureSize;
					}
				}
			}
			return pictureSize;
		}
		set
		{
			pictureSize = value;
		}
	}

	internal string RenderCallback
	{
		get
		{
			return renderCallback;
		}
		set
		{
			renderCallback = value;
		}
	}

	internal string CustomDetail
	{
		get
		{
			return customDetail;
		}
		set
		{
			customDetail = value;
		}
	}

	internal bool EffectivePresenceEnabled
	{
		get
		{
			if (m_presenceEnabled.HasValue)
			{
				return m_presenceEnabled.Value;
			}
			SPWeb web = base.Fields.Web;
			m_presenceEnabled = SPUtilityInternal.IsUserAuthenticated && Presence && web.EffectivePresenceEnabled;
			return m_presenceEnabled.Value;
		}
	}

	internal bool HasUserLink
	{
		get
		{
			if (hasUserLink.HasValue)
			{
				return hasUserLink.Value;
			}
			hasUserLink = SPUtilityInternal.IsUserAuthenticated;
			return hasUserLink.Value;
		}
	}

	private char EntitySeparator
	{
		get
		{
			PeopleEditor peopleEditor = new PeopleEditor();
			char[] entitySeparators = peopleEditor.EntitySeparators;
			return (entitySeparators.Length > 0) ? entitySeparators[0] : ';';
		}
	}

	internal SPGroup SelectionGroupObject
	{
		get
		{
			if (m_selectionGroupObject != null)
			{
				return m_selectionGroupObject;
			}
			if (SelectionGroup != 0 && base.Fields.Web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo) && SelectionGroup > 0)
			{
				try
				{
					m_selectionGroupObject = base.Fields.Web.SiteGroups.GetByID(SelectionGroup);
				}
				catch
				{
				}
			}
			return m_selectionGroupObject;
		}
	}

	internal string PrincipalAccountType
	{
		get
		{
			if (SelectionMode == SPFieldUserSelectionMode.PeopleOnly)
			{
				return "User";
			}
			SPGroup selectionGroupObject = SelectionGroupObject;
			if (selectionGroupObject == null || string.IsNullOrEmpty(selectionGroupObject.Name))
			{
				return "User,SecGroup,SPGroup";
			}
			return "User,SecGroup";
		}
	}

	public override string JSLink
	{
		get
		{
			string jSLink = base.JSLink;
			if (!string.IsNullOrEmpty(jSLink))
			{
				return jSLink;
			}
			if (GetType() == typeof(SPFieldUser))
			{
				return "clienttemplates.js";
			}
			return string.Empty;
		}
		set
		{
			base.JSLink = value;
		}
	}

	internal SPFieldUser(SPFieldCollection fields, int index)
		: base(fields, index)
	{
	}

	public SPFieldUser(SPFieldCollection fields, string fieldName)
		: base(fields, fieldName)
	{
	}

	public SPFieldUser(SPFieldCollection fields, string typeName, string displayName)
		: base(fields, typeName, displayName)
	{
		SetFieldAttributeValue("List", "UserInfo");
	}

	protected internal override bool HasValue(object value)
	{
		bool result = false;
		if (value != DBNull.Value && value != null)
		{
			if (AllowMultipleValues)
			{
				if (value is SPFieldUserValueCollection { Count: >0 })
				{
					result = true;
				}
			}
			else
			{
				result = true;
			}
		}
		return result;
	}

	public override object GetFieldValue(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return null;
		}
		if (AllowMultipleValues)
		{
			return new SPFieldUserValueCollection(base.Fields.Web, value);
		}
		return new SPFieldUserValue(base.Fields.Web, value);
	}

	private SPFieldUserValueCollection GetTypedFieldValue(object value)
	{
		if (value == null)
		{
			return null;
		}
		if (value is SPFieldUserValueCollection result)
		{
			return result;
		}
		SPFieldUserValueCollection sPFieldUserValueCollection = new SPFieldUserValueCollection();
		if (value is string && !string.IsNullOrEmpty((string)value))
		{
			object fieldValue = GetFieldValue((string)value);
			if (AllowMultipleValues)
			{
				sPFieldUserValueCollection = (SPFieldUserValueCollection)fieldValue;
			}
			else
			{
				sPFieldUserValueCollection.Add((SPFieldUserValue)fieldValue);
			}
		}
		else
		{
			if (!(value is SPFieldUserValue item))
			{
				throw new ArgumentException();
			}
			sPFieldUserValueCollection.Add(item);
		}
		return sPFieldUserValueCollection;
	}

	public override string GetFieldValueAsHtml(object value)
	{
		if (value == null)
		{
			return string.Empty;
		}
		return GetFieldValueAsHtml(GetTypedFieldValue(value), 0, null);
	}

	public override string GetFieldValueAsText(object value)
	{
		if (value == null)
		{
			return string.Empty;
		}
		SPFieldUserValueCollection sPFieldUserValueCollection = value as SPFieldUserValueCollection;
		if (sPFieldUserValueCollection == null)
		{
			sPFieldUserValueCollection = GetTypedFieldValue(value);
		}
		if (sPFieldUserValueCollection == null || sPFieldUserValueCollection.Count == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (sPFieldUserValueCollection.Count == 1)
		{
			stringBuilder.Append(sPFieldUserValueCollection[0].IsSecretFieldValue ? "***" : sPFieldUserValueCollection[0].LookupValue);
		}
		else
		{
			bool flag = true;
			foreach (SPFieldUserValue item in sPFieldUserValueCollection)
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					stringBuilder.Append(";");
				}
				stringBuilder.Append(item.IsSecretFieldValue ? "***" : item.LookupValue);
			}
		}
		return stringBuilder.ToString();
	}

	private void RenderJSONField(StringBuilder sb, string field, string value)
	{
		RenderJSONField(sb, field, value, bLast: false);
	}

	private void RenderJSONField(StringBuilder sb, string field, string value, bool bLast)
	{
		sb.Append(JSonString(field));
		sb.Append(":");
		sb.Append(JSonString(value));
		if (bLast)
		{
			sb.Append("}");
		}
		else
		{
			sb.Append(",");
		}
	}

	public override string RenderFieldValueAsJson(object value)
	{
		if (value == null)
		{
			return JSonString(string.Empty);
		}
		StringBuilder stringBuilder = new StringBuilder();
		SPFieldUserValueCollection typedFieldValue = GetTypedFieldValue(value);
		if (typedFieldValue == null || typedFieldValue.Count == 0)
		{
			return JSonString(string.Empty);
		}
		stringBuilder.Append("[");
		if (AllowMultipleValues)
		{
			bool flag = true;
			foreach (SPFieldUserValue item in typedFieldValue)
			{
				bool flag2 = item.JobTitle != null || item.Department != null;
				if (flag)
				{
					flag = false;
					stringBuilder.Append("{");
				}
				else
				{
					stringBuilder.Append(",{");
				}
				RenderJSONField(stringBuilder, "id", item.LookupId.ToString(CultureInfo.InvariantCulture));
				RenderJSONField(stringBuilder, "value", item.LookupValue);
				RenderJSONField(stringBuilder, "title", item.Title);
				if (EffectivePresenceEnabled)
				{
					RenderJSONField(stringBuilder, "email", item.Email);
					RenderJSONField(stringBuilder, "sip", item.SipAddress);
				}
				RenderJSONField(stringBuilder, "picture", item.Picture, !flag2);
				if (item.JobTitle != null)
				{
					RenderJSONField(stringBuilder, "jobTitle", item.JobTitle, item.Department == null);
				}
				if (item.Department != null)
				{
					RenderJSONField(stringBuilder, "department", item.Department, bLast: true);
				}
			}
		}
		else
		{
			stringBuilder.Append("{");
			string text = (string)m_listItems.ReadRawValue(m_fieldIndex, m_rowIndex);
			if (text == "***")
			{
				return JSonString("***");
			}
			string value2 = (string)m_listItems.ReadRawValue(m_fieldIndex + 3, m_rowIndex);
			if (string.IsNullOrEmpty(value2))
			{
				return JSonString(string.Empty);
			}
			bool flag3 = WithPictureDetail || WithPicture || PictureOnly || NameWithPresence;
			string value3 = (string)m_listItems.ReadRawValue(m_fieldIndex + 1, m_rowIndex);
			string value4 = (string)m_listItems.ReadRawValue(m_fieldIndex + 2, m_rowIndex);
			string value5 = (flag3 ? ((string)m_listItems.ReadRawValue(m_fieldIndex + 4, m_rowIndex)) : null);
			RenderJSONField(stringBuilder, "id", text);
			RenderJSONField(stringBuilder, "title", value2);
			if (EffectivePresenceEnabled)
			{
				RenderJSONField(stringBuilder, "email", value3);
				RenderJSONField(stringBuilder, "sip", value4);
			}
			RenderJSONField(stringBuilder, "picture", value5, !flag3);
			if (flag3)
			{
				string value6 = (flag3 ? ((string)m_listItems.ReadRawValue(m_fieldIndex + 5, m_rowIndex)) : null);
				string value7 = (flag3 ? ((string)m_listItems.ReadRawValue(m_fieldIndex + 6, m_rowIndex)) : null);
				RenderJSONField(stringBuilder, "jobTitle", value7);
				RenderJSONField(stringBuilder, "department", value6, bLast: true);
			}
		}
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}

	internal string GetUserFieldValueAsHtml(SPListItemCollection listItems, int rowIndex, int fieldIndex)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (AllowMultipleValues)
		{
			SPFieldUserValueCollection typedFieldValue = GetTypedFieldValue(listItems.ReadRawValue(fieldIndex, rowIndex));
			if (typedFieldValue == null || typedFieldValue.Count == 0)
			{
				return string.Empty;
			}
			if (DefaultRender)
			{
				stringBuilder.Append("<div class='ms-vb'>");
			}
			bool flag = true;
			foreach (SPFieldUserValue item in typedFieldValue)
			{
				if (flag)
				{
					flag = false;
				}
				else if (DefaultRender)
				{
					stringBuilder.Append("</div><div class='ms-vb'>");
				}
				else if (!WithPicture && !WithPictureDetail && !PictureOnly)
				{
					stringBuilder.Append("; ");
				}
				RenderUser(item.LookupId.ToString(CultureInfo.InvariantCulture), item.LookupValue, item.Email, item.SipAddress, item.Picture, item.Title, item.Department, item.JobTitle, stringBuilder);
			}
			if (DefaultRender)
			{
				stringBuilder.Append("</div>");
			}
			return stringBuilder.ToString();
		}
		string text = (string)listItems.ReadRawValue(fieldIndex, rowIndex);
		if (text == "***")
		{
			return "***";
		}
		string text2 = (string)listItems.ReadRawValue(fieldIndex + 3, rowIndex);
		if (string.IsNullOrEmpty(text2))
		{
			return "<div class=\"ms-peopleux-vanillauser\"> </div>";
		}
		string email = (string)listItems.ReadRawValue(fieldIndex + 1, rowIndex);
		string sip = (string)listItems.ReadRawValue(fieldIndex + 2, rowIndex);
		string picture = (WithPicture ? ((string)listItems.ReadRawValue(fieldIndex + 4, rowIndex)) : null);
		string department = (WithPictureDetail ? ((string)listItems.ReadRawValue(fieldIndex + 5, rowIndex)) : null);
		string jobTitle = (WithPictureDetail ? ((string)listItems.ReadRawValue(fieldIndex + 6, rowIndex)) : null);
		EnsureFieldUrls();
		RenderUser(text, text2, email, sip, picture, text2, department, jobTitle, stringBuilder);
		return stringBuilder.ToString();
	}

	private void GetPresence(StringBuilder sb, string sip, string email)
	{
		if (EffectivePresenceEnabled && (DefaultRender || WithPicture || WithPictureDetail || PictureOnly))
		{
			if (alt == null)
			{
				alt = SPUtility.GetLocalizedString("$Resources:core,userinfo_schema_nopresenceinfo;", "core", (uint)Thread.CurrentThread.CurrentUICulture.LCID);
			}
			sb.Append(SPUtility.GetImnPawnHtml(sip, email, alt, PictureSize, fHideImage: false));
		}
	}

	private void RenderUser(string lookupId, string lookupValue, string email, string sip, string picture, string title, string department, string jobTitle, StringBuilder sb)
	{
		if (WithPictureDetail)
		{
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				PictureSize = UserPictureSize.Size_36px;
				sb.Append("<div class=\"ms-table ms-core-tableNoSpace\">");
				sb.Append("<div class=\"ms-tableRow\">");
				sb.Append("<div class=\"ms-tableCell\"><span class=\"ms-imnSpan\">");
				GetPresence(sb, sip, email);
				sb.Append("</span></div><div class=\"ms-tableCell ms-verticalAlignTop\"><div class=\"ms-peopleux-userImgDiv\">");
				RenderPicture(picture, lookupId, title, email, sip, sb);
				sb.Append("</div></div><div class=\"ms-tableCell ms-peopleux-userdetails ms-noList\"><ul class=\"ms-peopleux-detailsMaxWidth\"><li><div class=\"ms-noWrap\">");
				RenderUserTitle(lookupId, lookupValue, email, sip, sb);
				sb.Append("</div></li>");
				if (CustomDetail != null)
				{
					sb.Append("<li><div class=\"ms-metadata ms-textSmall ms-peopleux-detailuserline ms-noWrap\" title=\"" + SPHttpUtility.HtmlEncode(CustomDetail) + "\">");
					sb.Append(SPHttpUtility.HtmlEncode(CustomDetail));
					sb.Append("</div></li>");
				}
				else if (!string.IsNullOrEmpty(jobTitle))
				{
					string text = jobTitle;
					if (!string.IsNullOrEmpty(department))
					{
						text = text + ", " + department;
					}
					sb.Append("<li><div class=\"ms-metadata ms-textSmall ms-peopleux-detailuserline ms-noWrap\" title=\"" + SPHttpUtility.HtmlEncode(text) + "\">");
					sb.Append(SPHttpUtility.HtmlEncode(text));
					sb.Append("</div></li>");
				}
				sb.Append("</ul></div></div></div>");
			}
			else
			{
				sb.Append("<table cellpadding=\"0\" cellspacing=\"0\" border=\"0\"><tr><td valign=\"top\">");
				RenderPicture(picture, lookupId, title, email, sip, sb);
				sb.Append("</td><td valign=\"top\"><table><tr><td class=\"ms-descriptiontext\">");
				RenderVanillaUser(lookupId, lookupValue, email, sip, sb);
				sb.Append("</td></tr>");
				if (!string.IsNullOrEmpty(jobTitle))
				{
					sb.Append("<tr><td class=\"ms-descriptiontext\">");
					sb.Append(SPHttpUtility.HtmlEncode(jobTitle));
					sb.Append("</td></tr>");
				}
				if (!string.IsNullOrEmpty(department))
				{
					sb.Append("<tr><td class=\"ms-descriptiontext\">");
					sb.Append(SPHttpUtility.HtmlEncode(department));
					sb.Append("</td></tr>");
				}
				sb.Append("</table></td></tr></table>");
			}
		}
		else if (PictureOnly)
		{
			sb.Append("<div class=\"ms-table ms-core-tableNoSpace\"><div class=\"ms-tableRow\"><div class=\"ms-tableCell\"><span class=\"ms-imnSpan\">");
			GetPresence(sb, sip, email);
			sb.Append("</span></div><div class=\"ms-tableCell ms-verticalAlignTop\"><div class=\"ms-peopleux-userImgDiv\">");
			RenderPicture(picture, lookupId, title, email, sip, sb);
			sb.Append("</div></div></div></div>");
		}
		else if (WithPicture)
		{
			sb.Append("<table cellpadding=\"0\" cellspacing=\"0\" border=\"0\"><tr><td>");
			RenderPicture(picture, lookupId, title, email, sip, sb);
			sb.Append("</td></tr><tr><td class=\"ms-descriptiontext\">");
			RenderVanillaUser(lookupId, lookupValue, email, sip, sb);
			sb.Append("</td></tr></table>");
		}
		else
		{
			PictureSize = UserPictureSize.None;
			RenderVanillaUser(lookupId, lookupValue, email, sip, sb);
		}
	}

	private void AppendUserPhotoUrl(StringBuilder sb, string email, string sizeToRequest, string pictureUrl)
	{
		sb.Append("/");
		sb.Append(SPUrlUtility.CombineUrl(SPUtility.ContextLayoutsFolder, "userphoto.aspx"));
		sb.Append("?size=");
		sb.Append(SPHttpUtility.UrlPathEncode(sizeToRequest, allowHashParameter: false));
		if (!string.IsNullOrEmpty(email))
		{
			sb.Append("&accountname=");
			sb.Append(SPHttpUtility.UrlPathEncode(email, allowHashParameter: false));
		}
		if (string.IsNullOrEmpty(pictureUrl))
		{
			return;
		}
		sb.Append("&url=");
		sb.Append(SPHttpUtility.UrlPathEncode(pictureUrl, allowHashParameter: false));
		try
		{
			NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(new Uri(pictureUrl).Query);
			string text = nameValueCollection["t"];
			if (!string.IsNullOrEmpty(text))
			{
				sb.Append("&t=");
				sb.Append(SPHttpUtility.UrlPathEncode(text, allowHashParameter: false));
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2757442u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Medium, "GetCrossDomainUserPhotoUrl: pictureURL ({0}) could not be parsed: {1}", pictureUrl, ex.ToString());
		}
	}

	private void RenderPicture(string picture, string lookupId, string title, string email, string sip, StringBuilder sb)
	{
		bool isCompatibilityLevel15Up = SPUtility.IsCompatibilityLevel15Up;
		if (isCompatibilityLevel15Up)
		{
			sb.Append("<span class=\"ms-imnSpan\">");
			sb.Append(SPUtility.GetImnPawnHtml(sip, email, string.Empty, UserPictureSize.None, fHideImage: true));
			if (HasUserLink)
			{
				sb.Append("<a class=\"ms-peopleux-imgUserLink\" onclick=\"GoToLinkOrDialogNewWindow(this);return false;\" href=\"");
				sb.Append(SPHttpUtility.HtmlEncode(userDispUrl));
				sb.Append("?ID=");
				sb.Append(SPHttpUtility.HtmlEncode(lookupId.ToString(CultureInfo.InvariantCulture)));
				sb.Append("\">");
			}
			else
			{
				sb.Append("<span class=\"ms-peopleux-imgUserLink\">");
			}
			if (PictureSize != UserPictureSize.None || PictureOnly)
			{
				string arg = PictureSize.ToString().Substring(5);
				sb.AppendFormat("<span class=\"ms-peopleux-userImgWrapper\" style=\"width:{0}; height:{0}\">", arg);
				sb.AppendFormat("<img class=\"ms-peopleux-userImg\" style=\"min-width:{0}; min-height:{0}; ", arg);
				sb.AppendFormat("clip:rect(0px, {0}, {0}, 0px); max-width:{0};\" src=\"", arg);
			}
		}
		else
		{
			sb.Append("<img style=\"width:62px; height:62px; border:none\" src=\"");
		}
		string text = null;
		switch (PictureSize)
		{
		case UserPictureSize.Size_36px:
			text = "S";
			break;
		case UserPictureSize.Size_72px:
		case UserPictureSize.Size_300px:
			text = "L";
			break;
		default:
			text = "M";
			break;
		}
		if (string.IsNullOrEmpty(picture))
		{
			if (base.Fields.Web.Site.WebApplication.CrossDomainPhotosEnabled)
			{
				AppendUserPhotoUrl(sb, email, text, string.Empty);
			}
			else
			{
				sb.Append("/" + SPUrlUtility.CombineUrl(SPUtility.ContextLayoutsFolder, "images/person.gif"));
			}
			sb.Append("\" alt=\"");
			if (picturealt1 == null)
			{
				picturealt1 = SPUtility.GetLocalizedString("$Resources:core,userinfo_schema_pictureplaceholderalt;", "core", (uint)Thread.CurrentThread.CurrentUICulture.LCID);
			}
			sb.Append(SPHttpUtility.HtmlEncode(picturealt1));
			sb.Append(" ");
			sb.Append(SPHttpUtility.HtmlEncode(title));
			sb.Append("\" />");
		}
		else
		{
			bool flag = true;
			Uri result = null;
			if (Uri.TryCreate(picture, UriKind.Absolute, out result))
			{
				int num = Uri.Compare(result, SPAlternateUrl.ContextUri, UriComponents.HostAndPort, UriFormat.UriEscaped, StringComparison.OrdinalIgnoreCase);
				flag = 0 == num;
			}
			if (!flag && base.Fields.Web.Site.WebApplication.CrossDomainPhotosEnabled)
			{
				AppendUserPhotoUrl(sb, email, text, picture);
			}
			else
			{
				sb.Append(SPHttpUtility.UrlPathEncode(SPHttpUtility.UrlPathDecode(picture, allowHashParameter: false), allowHashParameter: false));
			}
			sb.Append("\" alt=\"");
			if (picturealt2 == null)
			{
				picturealt2 = SPUtility.GetLocalizedString("$Resources:core,userinfo_schema_picturealt;", "core", (uint)Thread.CurrentThread.CurrentUICulture.LCID);
			}
			sb.Append(SPHttpUtility.HtmlEncode(picturealt2));
			sb.Append(" ");
			sb.Append(SPHttpUtility.HtmlEncode(title));
			sb.Append("\" />");
		}
		if (isCompatibilityLevel15Up)
		{
			if (PictureSize != UserPictureSize.None || PictureOnly)
			{
				sb.Append("</span>");
			}
			if (HasUserLink)
			{
				sb.Append("</a>");
			}
			else
			{
				sb.Append("</span>");
			}
			sb.Append("</span>");
		}
	}

	private void EnsureFieldUrls()
	{
		if (userDispUrl == null)
		{
			userDispUrl = base.Fields.Web.GetServerRelativeUrlFromUrl(SPUtility.GetLayoutsFolder(base.Fields.Web) + "/userdisp.aspx");
			userDispUrl = SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(userDispUrl, allowHashParameter: false));
		}
		if (listFormUrl == null)
		{
			listFormUrl = base.Fields.Web.GetServerRelativeUrlFromUrl(SPUtility.GetLayoutsFolder(base.Fields.Web) + "/listform.aspx");
			listFormUrl = SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(listFormUrl, allowHashParameter: false));
		}
	}

	private void RenderUserTitle(string lookupId, string lookupValue, string email, string sip, StringBuilder sb)
	{
		bool flag = SPUtility.ContextCompatibilityLevel >= 15;
		if (flag)
		{
			sb.Append("<span class=\"ms-noWrap ms-imnSpan\">");
			sb.Append(SPUtility.GetImnPawnHtml(sip, email, string.Empty, UserPictureSize.None, fHideImage: true));
		}
		if (HasUserLink)
		{
			sb.Append("<a class=\"ms-subtleLink\" onclick=\"GoToLinkOrDialogNewWindow(this);return false;\" href=\"");
			sb.Append(userDispUrl);
			sb.Append("?ID=");
			sb.Append(lookupId.ToString(CultureInfo.InvariantCulture));
			sb.Append("\">");
		}
		sb.Append(SPHttpUtility.HtmlEncode(lookupValue));
		if (HasUserLink)
		{
			sb.Append("</a>");
		}
		if (flag)
		{
			sb.Append("</span>");
		}
	}

	private void RenderVanillaUser(string lookupId, string lookupValue, string email, string sip, StringBuilder sb)
	{
		EnsureFieldUrls();
		sb.Append("<span class=\"ms-noWrap\">");
		GetPresence(sb, sip, email);
		RenderUserTitle(lookupId, lookupValue, email, sip, sb);
		sb.Append("</span>");
	}

	internal string GetFieldValueAsHtml(object value, int versionNo)
	{
		return GetFieldValueAsHtml(value, versionNo, null);
	}

	internal string GetFieldValueAsHtml(object value, int versionNo, string source)
	{
		SPFieldUserValueCollection sPFieldUserValueCollection = value as SPFieldUserValueCollection;
		if (sPFieldUserValueCollection == null)
		{
			sPFieldUserValueCollection = GetTypedFieldValue(value);
		}
		if (sPFieldUserValueCollection == null || sPFieldUserValueCollection.Count == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder(1000);
		if (sPFieldUserValueCollection.Count == 1)
		{
			RenderUser(sPFieldUserValueCollection[0], source, stringBuilder);
		}
		else
		{
			stringBuilder.Append("<div class='ms-vb'>");
			bool flag = true;
			foreach (SPFieldUserValue item in sPFieldUserValueCollection)
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					stringBuilder.Append("</div><div class='ms-vb'>");
				}
				RenderUser(item, source, stringBuilder);
			}
			stringBuilder.Append("<div>");
		}
		return stringBuilder.ToString();
	}

	private void RenderUser(SPFieldUserValue user, string source, StringBuilder sb)
	{
		if (user.IsSecretFieldValue)
		{
			sb.Append("***");
			return;
		}
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			EnsureFieldUrls();
			RenderUser(user.LookupId.ToString(CultureInfo.InvariantCulture), user.LookupValue, user.Email, user.SipAddress, user.Picture, user.Title, user.Department, user.JobTitle, sb);
			return;
		}
		string serverRelativeUrlFromUrl = base.Fields.Web.GetServerRelativeUrlFromUrl(SPUtility.GetLayoutsFolder(base.Fields.Web) + "/userdisp.aspx");
		serverRelativeUrlFromUrl = SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(serverRelativeUrlFromUrl, allowHashParameter: false));
		sb.Append("<span class=\"ms-peopleux-vanillaUser ms-noWrap ms-imnSpan\">");
		if (Presence)
		{
			sb.Append(SPUtility.GetImnPawnHtml(user.SipAddress, user.Email));
		}
		sb.Append("<a onclick=\"GoToLinkOrDialogNewWindow(this);return false;\" href=\"");
		sb.Append(serverRelativeUrlFromUrl);
		sb.Append("?ID=");
		sb.Append(user.LookupId.ToString(CultureInfo.InvariantCulture));
		if (!string.IsNullOrEmpty(source))
		{
			sb.Append("&Source=");
			sb.Append(SPHttpUtility.UrlKeyValueEncode(source));
		}
		sb.Append("\">");
		sb.Append(SPHttpUtility.HtmlEncode(user.LookupValue));
		sb.Append("</a>");
		sb.Append("</span>");
	}

	public override object ValidateAndParseValue(SPListItem item, string value)
	{
		List<PickerEntity> unresolvedEntities = ClientPeoplePicker.LoadSerializedEntities(value);
		ClientPeoplePickerQueryParameters queryParametersFromSPField = ClientPeoplePicker.GetQueryParametersFromSPField(this);
		List<PickerEntity> list = null;
		try
		{
			list = ClientPeoplePicker.ValidateEntities(queryParametersFromSPField, unresolvedEntities, bThrowOnValidationError: true);
		}
		catch (Exception)
		{
			throw;
		}
		return new SPFieldUserValueCollection(base.Fields.Web, list);
	}

	public override Dictionary<string, object> GetJsonClientFormFieldSchema(SPControlMode mode)
	{
		if (m_fieldSchema == null)
		{
			EnsureFieldUrls();
			m_fieldSchema = base.GetJsonClientFormFieldSchema(mode);
			m_fieldSchema["Presence"] = Presence;
			m_fieldSchema["WithPicture"] = WithPicture;
			m_fieldSchema["DefaultRender"] = DefaultRender;
			m_fieldSchema["WithPictureDetail"] = WithPictureDetail;
			m_fieldSchema["ListFormUrl"] = listFormUrl;
			m_fieldSchema["UserDisplayUrl"] = userDispUrl;
			m_fieldSchema["EntitySeparator"] = EntitySeparator;
			m_fieldSchema["PictureOnly"] = PictureOnly;
			m_fieldSchema["PictureSize"] = ((PictureSize != UserPictureSize.None) ? PictureSize.ToString() : null);
			if (DefaultRender || WithPicture)
			{
				_ = base.Fields.Web.UserInfoListId;
				m_fieldSchema["UserInfoListId"] = base.Fields.Web.UserInfoListId.ToString("B");
			}
			if (RenderCallback != null)
			{
				m_fieldSchema["RenderCallback"] = RenderCallback;
			}
			if (mode == SPControlMode.New || mode == SPControlMode.Edit)
			{
				m_fieldSchema["SharePointGroupID"] = SelectionGroup;
				m_fieldSchema["AllowMultipleValues"] = AllowMultipleValues;
				m_fieldSchema["PrincipalAccountType"] = PrincipalAccountType;
				m_fieldSchema["SearchPrincipalSource"] = SPPrincipalSource.All;
				m_fieldSchema["ResolvePrincipalSource"] = SPPrincipalSource.All;
				m_fieldSchema["UserNoQueryPermission"] = !ClientPeoplePicker.DoesUserHavePermissions(base.Fields.Web, SelectionGroupObject);
			}
		}
		return m_fieldSchema;
	}

	public override object GetFieldValueForClientRender(SPItem item, SPControlMode mode)
	{
		if (item != null)
		{
			switch (mode)
			{
			case SPControlMode.Invalid:
				break;
			case SPControlMode.New:
				if (DefaultValueTyped != null)
				{
					return DefaultValueTyped;
				}
				return string.Empty;
			default:
			{
				object obj = item[base.InternalName];
				if (obj == null)
				{
					return string.Empty;
				}
				if (mode == SPControlMode.Display)
				{
					return obj.ToString();
				}
				SPFieldUserValueCollection sPFieldUserValueCollection = obj as SPFieldUserValueCollection;
				if (sPFieldUserValueCollection == null)
				{
					sPFieldUserValueCollection = new SPFieldUserValueCollection(base.Fields.Web, obj as string);
				}
				if (sPFieldUserValueCollection != null)
				{
					return ClientPeoplePicker.PickerEntityListFromUserCollection(sPFieldUserValueCollection);
				}
				return obj.ToString();
			}
			}
		}
		return string.Empty;
	}
}
