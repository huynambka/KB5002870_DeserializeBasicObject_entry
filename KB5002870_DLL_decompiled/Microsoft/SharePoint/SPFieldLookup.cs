using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FieldLookup", ServerTypeId = "{EE47FF61-3260-43a9-BE22-829A1FA85B44}", PublicServerStub = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPFieldLookup : SPField
{
	private bool? m_IsRelationship = null;

	private string m_initialIsRelationshipValue;

	internal bool lookupWebIdSet;

	internal Guid lookupWebId = Guid.Empty;

	private Guid m_lookupListId;

	internal bool lookupListSet;

	internal string lookupList = string.Empty;

	private string lookupListAttrVal;

	private bool lookupListInternalSet;

	private string lookupListInternal = string.Empty;

	internal string m_strShowField;

	internal bool bShowFieldSet;

	private string m_dispFormUrl;

	internal bool isProjectedField;

	private SPField _showField;

	private static Guid s_guidFixLookupDateTime = new Guid("{C5E3267D-F922-4494-8621-42C95E39DD9E}");

	private bool _hasPrefix = true;

	private bool _renderAsText;

	private bool? allowMultipleValues;

	private Dictionary<string, object> m_fieldSchema;

	internal bool IsClientRender { get; set; }

	internal string DispFormUrl
	{
		get
		{
			if (m_dispFormUrl == null)
			{
				if (!SPUtility.TryParseGuid(LookupList, out var _))
				{
					m_dispFormUrl = string.Empty;
					return string.Empty;
				}
				SPWeb sPWeb = base.Fields.Web;
				if (LookupWebId != Guid.Empty && LookupWebId != sPWeb.ID)
				{
					using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
					{
						try
						{
							SPList sPList = base.Fields.Web.Lists[LookupListId];
							sPWeb = sPList.ParentWeb;
						}
						catch (UnauthorizedAccessException)
						{
							m_dispFormUrl = string.Empty;
							return m_dispFormUrl;
						}
					}
				}
				m_dispFormUrl = SPUtility.GetListItemDisplayFormPrefix(sPWeb) + "4&ListId=" + LookupList;
			}
			return m_dispFormUrl;
		}
	}

	public override Type FieldValueType
	{
		get
		{
			if (!AllowMultipleValues)
			{
				return typeof(SPFieldLookupValue);
			}
			return typeof(SPFieldLookupValueCollection);
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override BaseFieldControl FieldRenderingControl
	{
		get
		{
			BaseFieldControl baseFieldControl = null;
			baseFieldControl = (CountRelated ? ((BaseFieldControl)new ComputedField()) : ((BaseFieldControl)((!AllowMultipleValues) ? new LookupField() : new MultipleLookupField())));
			baseFieldControl.FieldName = base.InternalName;
			return baseFieldControl;
		}
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override Microsoft.SharePoint.MobileControls.SPMobileBaseFieldControl FieldRenderingMobileControl
	{
		get
		{
			Microsoft.SharePoint.MobileControls.SPMobileBaseFieldControl sPMobileBaseFieldControl = null;
			if (AllowMultipleValues)
			{
				return new Microsoft.SharePoint.MobileControls.SPMobileMultipleLookupField();
			}
			return new Microsoft.SharePoint.MobileControls.SPMobileLookupField();
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override Microsoft.SharePoint.Mobile.WebControls.SPMobileBaseFieldControl FieldRenderingMobileWebControl
	{
		get
		{
			Microsoft.SharePoint.Mobile.WebControls.SPMobileBaseFieldControl sPMobileBaseFieldControl = null;
			if (AllowMultipleValues)
			{
				return new Microsoft.SharePoint.Mobile.WebControls.SPMobileMultipleLookupField();
			}
			return new Microsoft.SharePoint.Mobile.WebControls.SPMobileLookupField();
		}
	}

	[ClientCallable]
	public override bool Indexed
	{
		set
		{
			if (IsDependentLookup)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(895629104u, ULSCat.msoulscat_WSS_General, "IndexNotAvailOnDependentLookup");
			}
			else
			{
				base.Indexed = value;
			}
		}
	}

	[ClientCallable]
	public Guid LookupWebId
	{
		[ClientCallableExceptionConstraint(FixedId = "1", Condition = "When the property is read and the list that this field belongs to is an external list.", ErrorType = typeof(NotSupportedException))]
		get
		{
			if (lookupWebIdSet)
			{
				return lookupWebId;
			}
			string fieldAttributeValue = GetFieldAttributeValue("WebId");
			if (fieldAttributeValue == null || fieldAttributeValue.Length == 0)
			{
				lookupWebId = base.Fields.Web.ID;
			}
			else
			{
				lookupWebId = new Guid(fieldAttributeValue);
			}
			lookupWebIdSet = true;
			return lookupWebId;
		}
		set
		{
			if (base.Fields != null && base.Fields.Web != null && base.Fields.Web.ID != value && base.Fields.Web.Site != null)
			{
				using SPWeb sPWeb = base.Fields.Web.Site.OpenWeb(value);
				sPWeb.DoesUserHavePermissions(SPBasePermissions.Open);
			}
			lookupWebIdSet = true;
			lookupWebId = value;
			SetFieldAttributeValue("WebId", value.ToString());
		}
	}

	private Guid LookupListId
	{
		get
		{
			if (m_lookupListId == Guid.Empty && !SPUtility.TryParseGuid(LookupList, out m_lookupListId))
			{
				m_lookupListId = Guid.Empty;
			}
			return m_lookupListId;
		}
		set
		{
			m_lookupListId = value;
		}
	}

	[ClientCallable]
	public string LookupList
	{
		[ClientCallableExceptionConstraint(FixedId = "0", Condition = "When the property is read and the list that this field belongs to is an external list.", ErrorType = typeof(NotSupportedException))]
		get
		{
			if (lookupListSet)
			{
				return lookupList;
			}
			if (base.Node != null)
			{
				lookupList = GetFieldAttributeValue("List");
				lookupListAttrVal = lookupList;
				if (lookupList == "Self" && base.ParentList != null)
				{
					lookupList = base.ParentList.ID.ToString("B");
				}
				else if (lookupList == "Docs")
				{
					lookupList = string.Empty;
				}
				else if ((lookupList == "UserInfo" || (string.IsNullOrEmpty(lookupList) && this is SPFieldUser)) && base.Fields != null && base.Fields.Web != null && base.Fields.Web.UserInfoListId != Guid.Empty)
				{
					lookupList = base.Fields.Web.UserInfoListId.ToString("B");
				}
			}
			lookupListSet = true;
			return lookupList;
		}
		set
		{
			if (string.IsNullOrEmpty(GetFieldAttributeValue("List")) || GetFieldAttributeValue("List") == value || base.Fields.Web.Site.Upgrading)
			{
				lookupListSet = true;
				lookupList = value;
				lookupListAttrVal = lookupList;
				SetFieldAttributeValue("List", value);
				return;
			}
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "CannotChangeLookupList"));
		}
	}

	internal string LookupListAttribute => lookupListAttrVal;

	internal string LookupListInternal
	{
		get
		{
			if (lookupListInternalSet)
			{
				return lookupListInternal;
			}
			if (base.Node != null)
			{
				lookupListInternal = GetFieldAttributeValue("ListInternal");
			}
			lookupListInternalSet = true;
			return lookupListInternal;
		}
	}

	[ClientCallable]
	public string LookupField
	{
		[ClientCallableExceptionConstraint(FixedId = "1", Condition = "When the property is read and the list that this field belongs to is an external list.", ErrorType = typeof(NotSupportedException))]
		get
		{
			if (bShowFieldSet)
			{
				return m_strShowField;
			}
			if (m_strShowField == null)
			{
				string fieldAttributeValue = GetFieldAttributeValue("ShowField", 32);
				m_strShowField = SPUtility.GetLocalizedString(fieldAttributeValue, "core", (uint)CultureInfo.CurrentUICulture.LCID);
			}
			bShowFieldSet = true;
			return m_strShowField;
		}
		set
		{
			bShowFieldSet = true;
			m_strShowField = value;
			SetFieldAttributeValue("ShowField", value);
		}
	}

	[ClientCallable]
	public SPRelationshipDeleteBehavior RelationshipDeleteBehavior
	{
		[ClientCallableExceptionConstraint(FixedId = "1", Condition = "When the property is read and the list that this field belongs to is an external list.", ErrorType = typeof(NotSupportedException))]
		get
		{
			string fieldAttributeValue = GetFieldAttributeValue("RelationshipDeleteBehavior");
			if (!string.IsNullOrEmpty(fieldAttributeValue))
			{
				return (SPRelationshipDeleteBehavior)Enum.Parse(typeof(SPRelationshipDeleteBehavior), fieldAttributeValue);
			}
			return SPRelationshipDeleteBehavior.None;
		}
		set
		{
			if (value < SPRelationshipDeleteBehavior.None || value > SPRelationshipDeleteBehavior.Restrict)
			{
				throw new ArgumentOutOfRangeException();
			}
			SetFieldAttributeValue("RelationshipDeleteBehavior", Convert.ToString(value, CultureInfo.InvariantCulture));
		}
	}

	[ClientCallable]
	public bool IsRelationship
	{
		[ClientCallableExceptionConstraint(FixedId = "1", Condition = "When the property is read and the list that this field belongs to is an external list.", ErrorType = typeof(NotSupportedException))]
		get
		{
			string text = GetFieldAttributeValue("IsRelationship");
			if (string.IsNullOrEmpty(text))
			{
				text = m_initialIsRelationshipValue;
			}
			if (!string.IsNullOrEmpty(text))
			{
				if (text == "FALSE")
				{
					return false;
				}
				return true;
			}
			EnsureIsRelationshipValue();
			return m_IsRelationship.Value;
		}
		set
		{
			SetFieldBoolValue("IsRelationship", value);
		}
	}

	[ClientCallable]
	public bool IsDependentLookup
	{
		get
		{
			if (!string.IsNullOrEmpty(PrimaryFieldId))
			{
				return SPUtility.IsGuid(PrimaryFieldId);
			}
			return false;
		}
	}

	[ClientCallable(IsBeta = true)]
	internal List<string> DependentLookupInternalNames => GetDependentLookupInternalNames();

	internal bool HasPrefix
	{
		get
		{
			return _hasPrefix;
		}
		set
		{
			_hasPrefix = value;
		}
	}

	internal bool RenderAsText
	{
		get
		{
			return _renderAsText;
		}
		set
		{
			_renderAsText = value;
		}
	}

	internal virtual string InternalTypeForMultiValues => "LookupMulti";

	internal virtual string InternalTypeForNonMultiValues => "Lookup";

	[ClientCallable]
	public virtual bool AllowMultipleValues
	{
		get
		{
			if (allowMultipleValues.HasValue)
			{
				return allowMultipleValues.Value;
			}
			allowMultipleValues = GetFieldBoolValue("Mult", 15);
			return allowMultipleValues.Value;
		}
		set
		{
			if (AllowMultipleValues == value)
			{
				return;
			}
			if (!AllowMultipleValues && value)
			{
				SetFieldBoolValue("Mult", attrValue: true);
				SetFieldBoolValue("Sortable", attrValue: false);
				string text = GetFieldAttributeValue("Type");
				if (string.IsNullOrEmpty(text) || text == InternalTypeForNonMultiValues || text == InternalTypeForMultiValues)
				{
					text = InternalTypeForMultiValues;
				}
				SetFieldAttributeValue("Type", text);
			}
			else
			{
				SetFieldBoolValue("Mult", attrValue: false);
				base.Node.Attributes.RemoveNamedItem("Sortable");
				SetFieldAttributeValue("Type", InternalTypeForNonMultiValues);
			}
			allowMultipleValues = value;
		}
	}

	[ClientCallable]
	public bool UnlimitedLengthInDocumentLibrary
	{
		get
		{
			return GetFieldBoolValue("UnlimitedLengthInDocumentLibrary");
		}
		set
		{
			SetFieldBoolValue("UnlimitedLengthInDocumentLibrary", value);
		}
	}

	public virtual bool CountRelated
	{
		get
		{
			return GetFieldBoolValue("CountRelated", 36);
		}
		set
		{
			if (CountRelated == value)
			{
				return;
			}
			if (!CountRelated && value)
			{
				SetFieldBoolValue("CountRelated", attrValue: true);
				if (!base.ReadOnlyField)
				{
					base.AllowDeletion = true;
					base.ReadOnlyField = true;
				}
			}
			else
			{
				base.Node.Attributes.RemoveNamedItem("CountRelated");
				base.ReadOnlyField = false;
			}
		}
	}

	public bool PrependId
	{
		get
		{
			if (!AllowMultipleValues)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "PrependIdOnlyMVL"));
			}
			if (SPUtility.StsCompareStrings(LookupField, "ID"))
			{
				return false;
			}
			return GetFieldBoolValue("PrependId");
		}
		set
		{
			if (!AllowMultipleValues)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "PrependIdOnlyMVL"));
			}
			if (!SPUtility.StsCompareStrings(LookupField, "ID"))
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "PrependIdOnlyMVL"));
			}
			if (PrependId != value)
			{
				if (value)
				{
					SetFieldBoolValue("PrependId", attrValue: true);
				}
				else
				{
					base.Node.Attributes.RemoveNamedItem("PrependId");
				}
			}
		}
	}

	[ClientCallableProperty]
	public string PrimaryFieldId
	{
		[ClientCallableExceptionConstraint(FixedId = "1", Condition = "When the list that this field belongs to is an external list.", ErrorType = typeof(NotSupportedException))]
		get
		{
			return GetFieldAttributeValue("FieldRef", 27);
		}
		set
		{
			string fieldAttributeValue = GetFieldAttributeValue("FieldRef");
			string fieldAttributeValue2 = GetFieldAttributeValue("ColName");
			if (string.IsNullOrEmpty(fieldAttributeValue) && fieldAttributeValue2 == null)
			{
				if (!SPUtility.IsGuid(value))
				{
					throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "GuidNotValid"));
				}
				SetFieldAttributeValue("FieldRef", value);
				return;
			}
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "CannotChangePrimaryFieldId"));
		}
	}

	internal override bool IsMultiValued => AllowMultipleValues;

	public override string JSLink
	{
		get
		{
			string jSLink = base.JSLink;
			if (!string.IsNullOrEmpty(jSLink))
			{
				return jSLink;
			}
			if (GetType() == typeof(SPFieldLookup) && FieldRenderingControl.GetType() != typeof(ComputedField))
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

	public SPFieldLookup(SPFieldCollection fields, string fieldName)
		: base(fields, fieldName)
	{
	}

	public SPFieldLookup(SPFieldCollection fields, string typeName, string displayName)
		: base(fields, typeName, displayName)
	{
	}

	internal SPFieldLookup(SPFieldCollection fields, int index)
		: base(fields, index)
	{
	}

	protected internal override void OnInitFieldNode()
	{
		m_initialIsRelationshipValue = GetFieldAttributeValue("IsRelationship");
		if (base.ParentList != null)
		{
			RemoveFieldAttributeValue("IsRelationship");
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override void AnnotateField(XmlNode fieldRefNode)
	{
		base.AnnotateField(fieldRefNode);
		if (IsClientRender)
		{
			if (RenderAsText)
			{
				SPField.AddAttributeNode(fieldRefNode, "RenderAsText", "TRUE");
			}
			if (HasPrefix)
			{
				SPField.AddAttributeNode(fieldRefNode, "HasPrefix", "TRUE");
			}
			if (AllowMultipleValues)
			{
				SPField.AddAttributeNode(fieldRefNode, "AllowMultipleValues", "TRUE");
			}
			if (!base.TypeAsString.Equals("TaxonomyFieldType", StringComparison.InvariantCulture) && !base.TypeAsString.Equals("TaxonomyFieldTypeMulti", StringComparison.InvariantCulture) && !(this is SPFieldUser) && (AllowMultipleValues || HasPrefix) && !string.IsNullOrEmpty(DispFormUrl))
			{
				SPField.AddAttributeNode(fieldRefNode, "DispFormUrl", DispFormUrl);
			}
		}
		else if (!RenderAsText && (AllowMultipleValues || HasPrefix))
		{
			SPField.AddAttributeNode(fieldRefNode, "Encoded", "TRUE");
		}
	}

	protected internal override bool HasValue(object value)
	{
		bool result = false;
		if (value != DBNull.Value && value != null)
		{
			if (AllowMultipleValues)
			{
				if (value is SPFieldLookupValueCollection { Count: >0 })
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

	public override void OnUpdated()
	{
		base.OnUpdated();
		m_IsRelationship = null;
	}

	internal void EnsureIsRelationshipValue()
	{
		if (m_IsRelationship.HasValue)
		{
			return;
		}
		if (!SPUtility.DoesFieldSupportIsRelationship(this) || base.Fields.List == null)
		{
			m_IsRelationship = false;
			return;
		}
		SPWeb web = base.Fields.Web;
		SPSite site = web.Site;
		SqlSession sqlSession = site.SqlSession;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_IsFieldALookupRelationship(site.ID, base.Fields.List.ID, base.Id);
		sqlSession.ExecuteNonQuery(sPSqlCommand);
		m_IsRelationship = sPSqlCommand.ReturnValue == 1;
	}

	public override object GetFieldValue(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return null;
		}
		if (AllowMultipleValues)
		{
			return new SPFieldLookupValueCollection(value);
		}
		return new SPFieldLookupValue(value);
	}

	public override string RenderFieldValueAsJson(object value)
	{
		if (value == null)
		{
			return JSonString(string.Empty);
		}
		string text;
		if (RenderAsText)
		{
			value = ReformatFieldValue(value);
			text = RenderSpecialLookupField(value);
			if (text != null)
			{
				return JSonString(text);
			}
			if (value is SPFieldLookupValueCollection)
			{
				SPFieldLookupValueCollection sPFieldLookupValueCollection = new SPFieldLookupValueCollection(value.ToString());
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < sPFieldLookupValueCollection.Count; i++)
				{
					if (i != 0)
					{
						stringBuilder.Append("; ");
					}
					stringBuilder.Append(sPFieldLookupValueCollection[i].LookupValue);
				}
				return JSonString(stringBuilder.ToString());
			}
			text = Convert.ToString(value, CultureInfo.InvariantCulture);
			int num = SPUtility.StsBinaryCompareIndexOf(text, ";#");
			if (num > 0)
			{
				text = text.Substring(num + 2);
			}
			return JSonString(text);
		}
		if (HasPrefix)
		{
			value = ReformatFieldValue(value);
		}
		if (AllowMultipleValues || HasPrefix)
		{
			SPFieldLookupValueCollection sPFieldLookupValueCollection2 = new SPFieldLookupValueCollection(value.ToString());
			if (sPFieldLookupValueCollection2 != null)
			{
				return Serializer.Shared.SerializeToJson(sPFieldLookupValueCollection2);
			}
		}
		text = value as string;
		if (text == null)
		{
			text = Convert.ToString(value, CultureInfo.InvariantCulture);
		}
		if (HasPrefix || isProjectedField)
		{
			int num2 = SPUtility.StsBinaryCompareIndexOf(text, ";#");
			if (num2 > 0)
			{
				text = text.Substring(num2 + 2);
			}
		}
		return JSonString(text);
	}

	private string RenderSpecialLookupField(object value)
	{
		if (base.InternalName == "Last_x0020_Modified" || base.InternalName == "Created_x0020_Date")
		{
			DateTime data = ((!(value is DateTime)) ? SPUtility.CreateSystemDateTimeFromXmlDataDateTimeFormat(value as string) : ((DateTime)value));
			return SPFieldDateTime.GetFieldValueAsText(data, base.Fields.Web, SPDateFormat.DateTime);
		}
		return null;
	}

	public override string GetFieldValueAsText(object value)
	{
		if (value == null)
		{
			return string.Empty;
		}
		value = ReformatFieldValue(value);
		if (AllowMultipleValues)
		{
			SPFieldLookupValueCollection sPFieldLookupValueCollection = new SPFieldLookupValueCollection(value.ToString());
			if (sPFieldLookupValueCollection != null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < sPFieldLookupValueCollection.Count; i++)
				{
					if (i > 0)
					{
						stringBuilder.Append("; ");
					}
					stringBuilder.Append(sPFieldLookupValueCollection[i].LookupValue);
				}
				return stringBuilder.ToString();
			}
			return string.Empty;
		}
		string text = RenderSpecialLookupField(value);
		if (text != null)
		{
			return text;
		}
		text = Convert.ToString(value, CultureInfo.InvariantCulture);
		int num = SPUtility.StsBinaryCompareIndexOf(text, ";#");
		if (num > 0)
		{
			text = text.Substring(num + 2);
		}
		return text;
	}

	public List<string> GetDependentLookupInternalNames()
	{
		List<string> list = new List<string>();
		if (!IsDependentLookup)
		{
			foreach (SPField field in base.Fields)
			{
				if (field is SPFieldLookup { IsDependentLookup: not false } sPFieldLookup && SPUtility.TryParseGuid(sPFieldLookup.PrimaryFieldId, out var guid) && guid == base.Id)
				{
					list.Add(field.InternalName);
				}
			}
		}
		return list;
	}

	public override string GetFieldValueAsHtml(object value)
	{
		if (RenderAsText)
		{
			return GetFieldValueAsText(value);
		}
		if (value == null)
		{
			return string.Empty;
		}
		if (HasPrefix)
		{
			value = ReformatFieldValue(value);
		}
		if (AllowMultipleValues || HasPrefix)
		{
			try
			{
				SPFieldLookupValueCollection sPFieldLookupValueCollection = new SPFieldLookupValueCollection(value.ToString());
				if (sPFieldLookupValueCollection != null)
				{
					if (string.IsNullOrEmpty(DispFormUrl))
					{
						return string.Empty;
					}
					StringBuilder stringBuilder = new StringBuilder();
					for (int i = 0; i < sPFieldLookupValueCollection.Count; i++)
					{
						if (i > 0)
						{
							stringBuilder.Append("; ");
						}
						StringBuilder stringBuilder2 = new StringBuilder();
						stringBuilder2.Append(DispFormUrl);
						stringBuilder2.Append("&ID=");
						stringBuilder2.Append(sPFieldLookupValueCollection[i].LookupId);
						stringBuilder2.Append("&RootFolder=*");
						stringBuilder.Append("<a ");
						if (base.Fields.Web.UIVersion > 3 && SPContext.Current != null && !SPContext.Current.IsPopUI)
						{
							stringBuilder.Append("onclick=\"OpenPopUpPage('");
							stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(stringBuilder2.ToString()));
							stringBuilder.Append("', RefreshPage); return false;\" ");
						}
						stringBuilder.Append("href=\"");
						stringBuilder.Append(SPHttpUtility.HtmlEncode(stringBuilder2.ToString()));
						stringBuilder.Append("\">");
						stringBuilder.Append(SPHttpUtility.HtmlEncode(sPFieldLookupValueCollection[i].LookupValue));
						stringBuilder.Append("</a>");
					}
					return stringBuilder.ToString();
				}
			}
			catch (ArgumentException)
			{
			}
			return string.Empty;
		}
		string text = ((value is string) ? ((string)value) : Convert.ToString(value, CultureInfo.InvariantCulture));
		if (HasPrefix || isProjectedField)
		{
			int num = SPUtility.StsBinaryCompareIndexOf(text, ";#");
			if (num > 0)
			{
				text = text.Substring(num + 2);
			}
		}
		return text;
	}

	internal SPField GetShowField(SPWeb curWeb, string showFldName)
	{
		if (curWeb == null || string.IsNullOrEmpty(showFldName))
		{
			return null;
		}
		using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
		{
			SPWeb sPWeb = null;
			try
			{
				if (_showField == null)
				{
					if (LookupWebId != curWeb.ID)
					{
						Guid webIdOfList = curWeb.GetWebIdOfList(LookupListId);
						sPWeb = curWeb.Site.OpenWeb(webIdOfList);
					}
					else
					{
						sPWeb = curWeb;
					}
					SPList listById = sPWeb.Lists.GetListById(LookupListId, bThrowException: false);
					if (listById != null)
					{
						_showField = listById.Fields.GetField(showFldName, bThrowException: false);
					}
				}
			}
			catch (UnauthorizedAccessException)
			{
				_showField = null;
			}
			catch
			{
			}
			finally
			{
				if (sPWeb != null && sPWeb != curWeb)
				{
					sPWeb.Close();
				}
			}
		}
		return _showField;
	}

	internal object ReformatFieldValue(object value)
	{
		if (value == null || string.IsNullOrEmpty(value.ToString()))
		{
			return string.Empty;
		}
		SPWeb sPWeb = ((base.ParentList != null) ? base.ParentList.ParentWeb : SPControl.GetContextWeb(HttpContext.Current));
		if (LookupListId == Guid.Empty)
		{
			return value;
		}
		SPField showField = GetShowField(sPWeb, LookupField);
		if (showField == null)
		{
			return value;
		}
		SPFieldLookupValueCollection sPFieldLookupValueCollection = null;
		if (AllowMultipleValues)
		{
			sPFieldLookupValueCollection = new SPFieldLookupValueCollection(value.ToString());
		}
		else
		{
			sPFieldLookupValueCollection = new SPFieldLookupValueCollection();
			sPFieldLookupValueCollection.Add(new SPFieldLookupValue(value.ToString()));
		}
		if (sPFieldLookupValueCollection.Count == 0)
		{
			return value;
		}
		SPFieldLookupValueCollection sPFieldLookupValueCollection2 = new SPFieldLookupValueCollection();
		if (showField is SPFieldNumber)
		{
			for (int i = 0; i < sPFieldLookupValueCollection.Count; i++)
			{
				string text;
				if (base.IsXLVWPConnection)
				{
					text = sPFieldLookupValueCollection[i].LookupValue;
				}
				else
				{
					text = (showField as SPFieldNumber).GetFieldValueForEdit(sPFieldLookupValueCollection[i].LookupValue);
					if (!string.IsNullOrEmpty(text) && (showField as SPFieldNumber).ShowAsPercentage)
					{
						text += "%";
					}
				}
				sPFieldLookupValueCollection2.Add(new SPFieldLookupValue(sPFieldLookupValueCollection[i].LookupId, text));
			}
			return sPFieldLookupValueCollection2;
		}
		if (showField is SPFieldDateTime)
		{
			for (int j = 0; j < sPFieldLookupValueCollection.Count; j++)
			{
				string text2 = sPFieldLookupValueCollection[j].LookupValue;
				if (!string.IsNullOrEmpty(text2) && !base.IsXLVWPConnection && !base.IsXLVWPGroupRendering && (base.ParentList == null || !base.ParentList.IsXLVWPGroupRendering))
				{
					try
					{
						DateTime dateTime = ((!base.IsXLVWPRendering) ? DateTime.Parse(text2, CultureInfo.InvariantCulture) : SPFieldDateTime.GetFieldValueInternal(sPWeb, text2, SPDateFormat.DateTime, bToUtc: false));
						if (dateTime != DateTime.MaxValue && dateTime != DateTime.MinValue)
						{
							text2 = SPUtility.FormatDate(sPWeb, dateTime, ((showField as SPFieldDateTime).DisplayFormat != SPDateTimeFieldFormatType.DateTime) ? SPDateFormat.DateOnly : SPDateFormat.DateTime, !SPKillSwitch.IsActivated(s_guidFixLookupDateTime, "01/23/2018", "ValidateAndParseValueKillSwitch") && base.ParentList != null && base.ParentList.ModernGroupInUTC);
						}
					}
					catch (ArgumentNullException)
					{
					}
					catch (FormatException)
					{
					}
				}
				if (text2 == null)
				{
					text2 = string.Empty;
				}
				sPFieldLookupValueCollection2.Add(new SPFieldLookupValue(sPFieldLookupValueCollection[j].LookupId, text2));
			}
			return sPFieldLookupValueCollection2;
		}
		return sPFieldLookupValueCollection;
	}

	internal override bool IsOperationSupported(SPDataCompOp op)
	{
		if (op != SPDataCompOp.Eq && op != SPDataCompOp.Neq && op != SPDataCompOp.Gt && op != SPDataCompOp.Lt && op != SPDataCompOp.Geq && op != SPDataCompOp.Leq && op != SPDataCompOp.IsNull)
		{
			return op == SPDataCompOp.IsNotNull;
		}
		return true;
	}

	public override Dictionary<string, object> GetJsonClientFormFieldSchema(SPControlMode mode)
	{
		if (m_fieldSchema == null)
		{
			m_fieldSchema = base.GetJsonClientFormFieldSchema(mode);
			m_fieldSchema["DependentLookup"] = IsDependentLookup;
			m_fieldSchema["AllowMultipleValues"] = AllowMultipleValues;
			if (SPFarm.Local.UseMinWidthForHtmlPicker)
			{
				m_fieldSchema["UseMinWidth"] = true;
			}
			if (GetType() == typeof(SPFieldUser) || IsDependentLookup)
			{
				return m_fieldSchema;
			}
			SPWeb externalWeb = null;
			SPList sPList = SPUtility.GetLookupList(base.Fields.Web, this, ref externalWeb);
			if (sPList != null)
			{
				m_fieldSchema["BaseDisplayFormUrl"] = SPUtility.GetListItemDisplayFormPrefix(sPList.ParentWeb) + "4";
				SPWeb web = base.Fields.Web;
				bool flag = SPUtility.CurrentListThrottled(web, sPList);
				m_fieldSchema["Throttled"] = flag;
				m_fieldSchema["LookupListId"] = sPList.ID.ToString("D");
				if (flag)
				{
					m_fieldSchema["MaxQueryResult"] = web.Site.WebApplication.MaxItemsPerThrottledOperation.ToString(CultureInfo.InvariantCulture);
				}
				else
				{
					try
					{
						string lookupField = LookupField;
						SPField field = sPList.Fields.GetField(lookupField);
						SPListItemCollection lookupListItems = SPUtility.GetLookupListItems(sPList, lookupField);
						if (lookupListItems != null)
						{
							int count = lookupListItems.Count;
							m_fieldSchema["ChoiceCount"] = count;
							List<SPFieldLookupValue> list = new List<SPFieldLookupValue>();
							for (int i = 0; i < count; i++)
							{
								SPListItem sPListItem = lookupListItems[i];
								string fieldValueAsText = field.GetFieldValueAsText(sPListItem[lookupField]);
								if (!string.IsNullOrEmpty(fieldValueAsText))
								{
									SPFieldLookupValue item = new SPFieldLookupValue(sPListItem.ID, fieldValueAsText);
									list.Add(item);
								}
							}
							m_fieldSchema["Choices"] = list;
						}
					}
					catch (Exception)
					{
					}
				}
			}
			else
			{
				m_fieldSchema["Throttled"] = false;
				m_fieldSchema["LookupListId"] = Guid.Empty;
				m_fieldSchema["ChoiceCount"] = 0;
				m_fieldSchema["Choices"] = new List<SPFieldLookupValue>();
			}
			externalWeb?.Close();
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
				return string.Empty;
			default:
				if (IsDependentLookup && mode == SPControlMode.Edit)
				{
					return string.Empty;
				}
				try
				{
					object obj = ReformatFieldValue(item[base.InternalName]);
					return (obj == null) ? string.Empty : obj.ToString();
				}
				catch (ArgumentException)
				{
					return string.Empty;
				}
			}
		}
		return string.Empty;
	}

	public override object ValidateAndParseValue(SPListItem item, string value)
	{
		CheckRequiredValue(value);
		if (string.IsNullOrEmpty(value))
		{
			return null;
		}
		if (AllowMultipleValues)
		{
			SPFieldLookupValueCollection sPFieldLookupValueCollection = new SPFieldLookupValueCollection(value);
			if (sPFieldLookupValueCollection.Count > 0)
			{
				return sPFieldLookupValueCollection;
			}
		}
		else
		{
			SPFieldLookupValue sPFieldLookupValue = new SPFieldLookupValue(value);
			if (sPFieldLookupValue.LookupId > 0)
			{
				return sPFieldLookupValue;
			}
		}
		return null;
	}
}
