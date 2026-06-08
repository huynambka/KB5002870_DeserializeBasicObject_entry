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

namespace Microsoft.SharePoint
{
	// Token: 0x020013F8 RID: 5112
	[SubsetCallableType]
	[ClientCallableType(Name = "FieldLookup", ServerTypeId = "{EE47FF61-3260-43a9-BE22-829A1FA85B44}", PublicServerStub = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPFieldLookup : SPField
	{
		// Token: 0x0600CC83 RID: 52355 RVA: 0x0051C781 File Offset: 0x0051A981
		public SPFieldLookup(SPFieldCollection fields, string fieldName)
			: base(fields, fieldName)
		{
		}

		// Token: 0x0600CC84 RID: 52356 RVA: 0x0051C7BF File Offset: 0x0051A9BF
		public SPFieldLookup(SPFieldCollection fields, string typeName, string displayName)
			: base(fields, typeName, displayName)
		{
		}

		// Token: 0x0600CC85 RID: 52357 RVA: 0x0051C7FE File Offset: 0x0051A9FE
		internal SPFieldLookup(SPFieldCollection fields, int index)
			: base(fields, index)
		{
		}

		// Token: 0x0600CC86 RID: 52358 RVA: 0x0051C83C File Offset: 0x0051AA3C
		protected internal override void OnInitFieldNode()
		{
			this.m_initialIsRelationshipValue = base.GetFieldAttributeValue("IsRelationship");
			if (base.ParentList != null)
			{
				base.RemoveFieldAttributeValue("IsRelationship");
			}
		}

		// Token: 0x0600CC87 RID: 52359 RVA: 0x0051C864 File Offset: 0x0051AA64
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override void AnnotateField(XmlNode fieldRefNode)
		{
			base.AnnotateField(fieldRefNode);
			if (this.IsClientRender)
			{
				if (this.RenderAsText)
				{
					SPField.AddAttributeNode(fieldRefNode, "RenderAsText", "TRUE");
				}
				if (this.HasPrefix)
				{
					SPField.AddAttributeNode(fieldRefNode, "HasPrefix", "TRUE");
				}
				if (this.AllowMultipleValues)
				{
					SPField.AddAttributeNode(fieldRefNode, "AllowMultipleValues", "TRUE");
				}
				if (!base.TypeAsString.Equals("TaxonomyFieldType", StringComparison.InvariantCulture) && !base.TypeAsString.Equals("TaxonomyFieldTypeMulti", StringComparison.InvariantCulture) && !(this is SPFieldUser) && (this.AllowMultipleValues || this.HasPrefix) && !string.IsNullOrEmpty(this.DispFormUrl))
				{
					SPField.AddAttributeNode(fieldRefNode, "DispFormUrl", this.DispFormUrl);
					return;
				}
			}
			else if (!this.RenderAsText && (this.AllowMultipleValues || this.HasPrefix))
			{
				SPField.AddAttributeNode(fieldRefNode, "Encoded", "TRUE");
			}
		}

		// Token: 0x17003DD9 RID: 15833
		// (get) Token: 0x0600CC88 RID: 52360 RVA: 0x0051C950 File Offset: 0x0051AB50
		// (set) Token: 0x0600CC89 RID: 52361 RVA: 0x0051C958 File Offset: 0x0051AB58
		internal bool IsClientRender { get; set; }

		// Token: 0x17003DDA RID: 15834
		// (get) Token: 0x0600CC8A RID: 52362 RVA: 0x0051C964 File Offset: 0x0051AB64
		internal string DispFormUrl
		{
			get
			{
				if (this.m_dispFormUrl == null)
				{
					Guid guid;
					if (!SPUtility.TryParseGuid(this.LookupList, out guid))
					{
						this.m_dispFormUrl = string.Empty;
						return string.Empty;
					}
					SPWeb spweb = base.Fields.Web;
					if (this.LookupWebId != Guid.Empty && this.LookupWebId != spweb.ID)
					{
						using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
						{
							try
							{
								SPList splist = base.Fields.Web.Lists[this.LookupListId];
								spweb = splist.ParentWeb;
							}
							catch (UnauthorizedAccessException)
							{
								this.m_dispFormUrl = string.Empty;
								return this.m_dispFormUrl;
							}
						}
					}
					this.m_dispFormUrl = SPUtility.GetListItemDisplayFormPrefix(spweb) + "4&ListId=" + this.LookupList;
				}
				return this.m_dispFormUrl;
			}
		}

		// Token: 0x0600CC8B RID: 52363 RVA: 0x0051CA5C File Offset: 0x0051AC5C
		protected internal override bool HasValue(object value)
		{
			bool flag = false;
			if (value != DBNull.Value && value != null)
			{
				if (this.AllowMultipleValues)
				{
					SPFieldLookupValueCollection spfieldLookupValueCollection = value as SPFieldLookupValueCollection;
					if (spfieldLookupValueCollection != null && spfieldLookupValueCollection.Count > 0)
					{
						flag = true;
					}
				}
				else
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x17003DDB RID: 15835
		// (get) Token: 0x0600CC8C RID: 52364 RVA: 0x0051CA98 File Offset: 0x0051AC98
		public override Type FieldValueType
		{
			get
			{
				if (!this.AllowMultipleValues)
				{
					return typeof(SPFieldLookupValue);
				}
				return typeof(SPFieldLookupValueCollection);
			}
		}

		// Token: 0x17003DDC RID: 15836
		// (get) Token: 0x0600CC8D RID: 52365 RVA: 0x0051CAB8 File Offset: 0x0051ACB8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override BaseFieldControl FieldRenderingControl
		{
			get
			{
				BaseFieldControl baseFieldControl;
				if (this.CountRelated)
				{
					baseFieldControl = new ComputedField();
				}
				else if (this.AllowMultipleValues)
				{
					baseFieldControl = new MultipleLookupField();
				}
				else
				{
					baseFieldControl = new LookupField();
				}
				baseFieldControl.FieldName = base.InternalName;
				return baseFieldControl;
			}
		}

		// Token: 0x17003DDD RID: 15837
		// (get) Token: 0x0600CC8E RID: 52366 RVA: 0x0051CAFC File Offset: 0x0051ACFC
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override Microsoft.SharePoint.MobileControls.SPMobileBaseFieldControl FieldRenderingMobileControl
		{
			get
			{
				Microsoft.SharePoint.MobileControls.SPMobileBaseFieldControl spmobileBaseFieldControl;
				if (this.AllowMultipleValues)
				{
					spmobileBaseFieldControl = new Microsoft.SharePoint.MobileControls.SPMobileMultipleLookupField();
				}
				else
				{
					spmobileBaseFieldControl = new Microsoft.SharePoint.MobileControls.SPMobileLookupField();
				}
				return spmobileBaseFieldControl;
			}
		}

		// Token: 0x17003DDE RID: 15838
		// (get) Token: 0x0600CC8F RID: 52367 RVA: 0x0051CB24 File Offset: 0x0051AD24
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override Microsoft.SharePoint.Mobile.WebControls.SPMobileBaseFieldControl FieldRenderingMobileWebControl
		{
			get
			{
				Microsoft.SharePoint.Mobile.WebControls.SPMobileBaseFieldControl spmobileBaseFieldControl;
				if (this.AllowMultipleValues)
				{
					spmobileBaseFieldControl = new Microsoft.SharePoint.Mobile.WebControls.SPMobileMultipleLookupField();
				}
				else
				{
					spmobileBaseFieldControl = new Microsoft.SharePoint.Mobile.WebControls.SPMobileLookupField();
				}
				return spmobileBaseFieldControl;
			}
		}

		// Token: 0x17003DDF RID: 15839
		// (set) Token: 0x0600CC90 RID: 52368 RVA: 0x0051CB4A File Offset: 0x0051AD4A
		[ClientCallable]
		public override bool Indexed
		{
			set
			{
				if (this.IsDependentLookup)
				{
					SPUtility.ThrowSPExceptionWithTraceTag(895629104U, ULSCat.msoulscat_WSS_General, "IndexNotAvailOnDependentLookup", new object[0]);
					return;
				}
				base.Indexed = value;
			}
		}

		// Token: 0x17003DE0 RID: 15840
		// (get) Token: 0x0600CC91 RID: 52369 RVA: 0x0051CB78 File Offset: 0x0051AD78
		// (set) Token: 0x0600CC92 RID: 52370 RVA: 0x0051CBDC File Offset: 0x0051ADDC
		[ClientCallable]
		public Guid LookupWebId
		{
			[ClientCallableExceptionConstraint(FixedId = "1", Condition = "When the property is read and the list that this field belongs to is an external list.", ErrorType = typeof(NotSupportedException))]
			get
			{
				if (this.lookupWebIdSet)
				{
					return this.lookupWebId;
				}
				string fieldAttributeValue = base.GetFieldAttributeValue("WebId");
				if (fieldAttributeValue == null || fieldAttributeValue.Length == 0)
				{
					this.lookupWebId = base.Fields.Web.ID;
				}
				else
				{
					this.lookupWebId = new Guid(fieldAttributeValue);
				}
				this.lookupWebIdSet = true;
				return this.lookupWebId;
			}
			set
			{
				if (base.Fields != null && base.Fields.Web != null && base.Fields.Web.ID != value && base.Fields.Web.Site != null)
				{
					using (SPWeb spweb = base.Fields.Web.Site.OpenWeb(value))
					{
						spweb.DoesUserHavePermissions(SPBasePermissions.Open);
					}
				}
				this.lookupWebIdSet = true;
				this.lookupWebId = value;
				base.SetFieldAttributeValue("WebId", value.ToString());
			}
		}

		// Token: 0x17003DE1 RID: 15841
		// (get) Token: 0x0600CC93 RID: 52371 RVA: 0x0051CC90 File Offset: 0x0051AE90
		// (set) Token: 0x0600CC94 RID: 52372 RVA: 0x0051CCC8 File Offset: 0x0051AEC8
		private Guid LookupListId
		{
			get
			{
				if (this.m_lookupListId == Guid.Empty && !SPUtility.TryParseGuid(this.LookupList, out this.m_lookupListId))
				{
					this.m_lookupListId = Guid.Empty;
				}
				return this.m_lookupListId;
			}
			set
			{
				this.m_lookupListId = value;
			}
		}

		// Token: 0x17003DE2 RID: 15842
		// (get) Token: 0x0600CC95 RID: 52373 RVA: 0x0051CCD4 File Offset: 0x0051AED4
		// (set) Token: 0x0600CC96 RID: 52374 RVA: 0x0051CDFC File Offset: 0x0051AFFC
		[ClientCallable]
		public string LookupList
		{
			[ClientCallableExceptionConstraint(FixedId = "0", Condition = "When the property is read and the list that this field belongs to is an external list.", ErrorType = typeof(NotSupportedException))]
			get
			{
				if (this.lookupListSet)
				{
					return this.lookupList;
				}
				if (base.Node != null)
				{
					this.lookupList = base.GetFieldAttributeValue("List");
					this.lookupListAttrVal = this.lookupList;
					if (this.lookupList == "Self" && base.ParentList != null)
					{
						this.lookupList = base.ParentList.ID.ToString("B");
					}
					else if (this.lookupList == "Docs")
					{
						this.lookupList = string.Empty;
					}
					else if ((this.lookupList == "UserInfo" || (string.IsNullOrEmpty(this.lookupList) && this is SPFieldUser)) && base.Fields != null && base.Fields.Web != null && base.Fields.Web.UserInfoListId != Guid.Empty)
					{
						this.lookupList = base.Fields.Web.UserInfoListId.ToString("B");
					}
				}
				this.lookupListSet = true;
				return this.lookupList;
			}
			set
			{
				if (string.IsNullOrEmpty(base.GetFieldAttributeValue("List")) || base.GetFieldAttributeValue("List") == value || base.Fields.Web.Site.Upgrading)
				{
					this.lookupListSet = true;
					this.lookupList = value;
					this.lookupListAttrVal = this.lookupList;
					base.SetFieldAttributeValue("List", value);
					return;
				}
				throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "CannotChangeLookupList", new object[0]));
			}
		}

		// Token: 0x17003DE3 RID: 15843
		// (get) Token: 0x0600CC97 RID: 52375 RVA: 0x0051CE87 File Offset: 0x0051B087
		internal string LookupListAttribute
		{
			get
			{
				return this.lookupListAttrVal;
			}
		}

		// Token: 0x17003DE4 RID: 15844
		// (get) Token: 0x0600CC98 RID: 52376 RVA: 0x0051CE8F File Offset: 0x0051B08F
		internal string LookupListInternal
		{
			get
			{
				if (this.lookupListInternalSet)
				{
					return this.lookupListInternal;
				}
				if (base.Node != null)
				{
					this.lookupListInternal = base.GetFieldAttributeValue("ListInternal");
				}
				this.lookupListInternalSet = true;
				return this.lookupListInternal;
			}
		}

		// Token: 0x17003DE5 RID: 15845
		// (get) Token: 0x0600CC99 RID: 52377 RVA: 0x0051CEC8 File Offset: 0x0051B0C8
		// (set) Token: 0x0600CC9A RID: 52378 RVA: 0x0051CF22 File Offset: 0x0051B122
		[ClientCallable]
		public string LookupField
		{
			[ClientCallableExceptionConstraint(FixedId = "1", Condition = "When the property is read and the list that this field belongs to is an external list.", ErrorType = typeof(NotSupportedException))]
			get
			{
				if (this.bShowFieldSet)
				{
					return this.m_strShowField;
				}
				if (this.m_strShowField == null)
				{
					string fieldAttributeValue = base.GetFieldAttributeValue("ShowField", 32);
					this.m_strShowField = SPUtility.GetLocalizedString(fieldAttributeValue, "core", (uint)CultureInfo.CurrentUICulture.LCID);
				}
				this.bShowFieldSet = true;
				return this.m_strShowField;
			}
			set
			{
				this.bShowFieldSet = true;
				this.m_strShowField = value;
				base.SetFieldAttributeValue("ShowField", value);
			}
		}

		// Token: 0x17003DE6 RID: 15846
		// (get) Token: 0x0600CC9B RID: 52379 RVA: 0x0051CF40 File Offset: 0x0051B140
		// (set) Token: 0x0600CC9C RID: 52380 RVA: 0x0051CF78 File Offset: 0x0051B178
		[ClientCallable]
		public SPRelationshipDeleteBehavior RelationshipDeleteBehavior
		{
			[ClientCallableExceptionConstraint(FixedId = "1", Condition = "When the property is read and the list that this field belongs to is an external list.", ErrorType = typeof(NotSupportedException))]
			get
			{
				string fieldAttributeValue = base.GetFieldAttributeValue("RelationshipDeleteBehavior");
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
				base.SetFieldAttributeValue("RelationshipDeleteBehavior", Convert.ToString(value, CultureInfo.InvariantCulture));
			}
		}

		// Token: 0x17003DE7 RID: 15847
		// (get) Token: 0x0600CC9D RID: 52381 RVA: 0x0051CFA4 File Offset: 0x0051B1A4
		// (set) Token: 0x0600CC9E RID: 52382 RVA: 0x0051CFF6 File Offset: 0x0051B1F6
		[ClientCallable]
		public bool IsRelationship
		{
			[ClientCallableExceptionConstraint(FixedId = "1", Condition = "When the property is read and the list that this field belongs to is an external list.", ErrorType = typeof(NotSupportedException))]
			get
			{
				string text = base.GetFieldAttributeValue("IsRelationship");
				if (string.IsNullOrEmpty(text))
				{
					text = this.m_initialIsRelationshipValue;
				}
				if (!string.IsNullOrEmpty(text))
				{
					return !(text == "FALSE");
				}
				this.EnsureIsRelationshipValue();
				return this.m_IsRelationship.Value;
			}
			set
			{
				base.SetFieldBoolValue("IsRelationship", value);
			}
		}

		// Token: 0x17003DE8 RID: 15848
		// (get) Token: 0x0600CC9F RID: 52383 RVA: 0x0051D005 File Offset: 0x0051B205
		[ClientCallable]
		public bool IsDependentLookup
		{
			get
			{
				return !string.IsNullOrEmpty(this.PrimaryFieldId) && SPUtility.IsGuid(this.PrimaryFieldId);
			}
		}

		// Token: 0x0600CCA0 RID: 52384 RVA: 0x0051D021 File Offset: 0x0051B221
		public override void OnUpdated()
		{
			base.OnUpdated();
			this.m_IsRelationship = null;
		}

		// Token: 0x0600CCA1 RID: 52385 RVA: 0x0051D038 File Offset: 0x0051B238
		internal void EnsureIsRelationshipValue()
		{
			if (this.m_IsRelationship == null)
			{
				if (!SPUtility.DoesFieldSupportIsRelationship(this) || base.Fields.List == null)
				{
					this.m_IsRelationship = new bool?(false);
					return;
				}
				SPWeb web = base.Fields.Web;
				SPSite site = web.Site;
				SqlSession sqlSession = site.SqlSession;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_IsFieldALookupRelationship(new Guid?(site.ID), new Guid?(base.Fields.List.ID), new Guid?(base.Id)))
				{
					sqlSession.ExecuteNonQuery(spsqlCommand);
					this.m_IsRelationship = new bool?(spsqlCommand.ReturnValue == 1);
				}
			}
		}

		// Token: 0x0600CCA2 RID: 52386 RVA: 0x0051D104 File Offset: 0x0051B304
		public override object GetFieldValue(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return null;
			}
			if (this.AllowMultipleValues)
			{
				return new SPFieldLookupValueCollection(value);
			}
			return new SPFieldLookupValue(value);
		}

		// Token: 0x0600CCA3 RID: 52387 RVA: 0x0051D128 File Offset: 0x0051B328
		public override string RenderFieldValueAsJson(object value)
		{
			if (value == null)
			{
				return base.JSonString(string.Empty);
			}
			string text;
			if (!this.RenderAsText)
			{
				if (this.HasPrefix)
				{
					value = this.ReformatFieldValue(value);
				}
				if (this.AllowMultipleValues || this.HasPrefix)
				{
					SPFieldLookupValueCollection spfieldLookupValueCollection = new SPFieldLookupValueCollection(value.ToString());
					if (spfieldLookupValueCollection != null)
					{
						return Serializer.Shared.SerializeToJson(spfieldLookupValueCollection);
					}
				}
				text = value as string;
				if (text == null)
				{
					text = Convert.ToString(value, CultureInfo.InvariantCulture);
				}
				if (this.HasPrefix || this.isProjectedField)
				{
					int num = SPUtility.StsBinaryCompareIndexOf(text, ";#");
					if (num > 0)
					{
						text = text.Substring(num + 2);
					}
				}
				return base.JSonString(text);
			}
			value = this.ReformatFieldValue(value);
			text = this.RenderSpecialLookupField(value);
			if (text != null)
			{
				return base.JSonString(text);
			}
			if (value is SPFieldLookupValueCollection)
			{
				SPFieldLookupValueCollection spfieldLookupValueCollection2 = new SPFieldLookupValueCollection(value.ToString());
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < spfieldLookupValueCollection2.Count; i++)
				{
					if (i != 0)
					{
						stringBuilder.Append("; ");
					}
					stringBuilder.Append(spfieldLookupValueCollection2[i].LookupValue);
				}
				return base.JSonString(stringBuilder.ToString());
			}
			text = Convert.ToString(value, CultureInfo.InvariantCulture);
			int num2 = SPUtility.StsBinaryCompareIndexOf(text, ";#");
			if (num2 > 0)
			{
				text = text.Substring(num2 + 2);
			}
			return base.JSonString(text);
		}

		// Token: 0x0600CCA4 RID: 52388 RVA: 0x0051D280 File Offset: 0x0051B480
		private string RenderSpecialLookupField(object value)
		{
			if (base.InternalName == "Last_x0020_Modified" || base.InternalName == "Created_x0020_Date")
			{
				DateTime dateTime;
				if (value is DateTime)
				{
					dateTime = (DateTime)value;
				}
				else
				{
					dateTime = SPUtility.CreateSystemDateTimeFromXmlDataDateTimeFormat(value as string);
				}
				return SPFieldDateTime.GetFieldValueAsText(dateTime, base.Fields.Web, SPDateFormat.DateTime);
			}
			return null;
		}

		// Token: 0x0600CCA5 RID: 52389 RVA: 0x0051D2E4 File Offset: 0x0051B4E4
		public override string GetFieldValueAsText(object value)
		{
			if (value == null)
			{
				return string.Empty;
			}
			value = this.ReformatFieldValue(value);
			if (this.AllowMultipleValues)
			{
				SPFieldLookupValueCollection spfieldLookupValueCollection = new SPFieldLookupValueCollection(value.ToString());
				if (spfieldLookupValueCollection != null)
				{
					StringBuilder stringBuilder = new StringBuilder();
					for (int i = 0; i < spfieldLookupValueCollection.Count; i++)
					{
						if (i > 0)
						{
							stringBuilder.Append("; ");
						}
						stringBuilder.Append(spfieldLookupValueCollection[i].LookupValue);
					}
					return stringBuilder.ToString();
				}
				return string.Empty;
			}
			else
			{
				string text = this.RenderSpecialLookupField(value);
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
		}

		// Token: 0x17003DE9 RID: 15849
		// (get) Token: 0x0600CCA6 RID: 52390 RVA: 0x0051D398 File Offset: 0x0051B598
		[ClientCallable(IsBeta = true)]
		internal List<string> DependentLookupInternalNames
		{
			get
			{
				return this.GetDependentLookupInternalNames();
			}
		}

		// Token: 0x0600CCA7 RID: 52391 RVA: 0x0051D3A0 File Offset: 0x0051B5A0
		public List<string> GetDependentLookupInternalNames()
		{
			List<string> list = new List<string>();
			if (!this.IsDependentLookup)
			{
				foreach (object obj in base.Fields)
				{
					SPField spfield = (SPField)obj;
					SPFieldLookup spfieldLookup = spfield as SPFieldLookup;
					Guid guid;
					if (spfieldLookup != null && spfieldLookup.IsDependentLookup && SPUtility.TryParseGuid(spfieldLookup.PrimaryFieldId, out guid) && guid == base.Id)
					{
						list.Add(spfield.InternalName);
					}
				}
			}
			return list;
		}

		// Token: 0x0600CCA8 RID: 52392 RVA: 0x0051D444 File Offset: 0x0051B644
		public override string GetFieldValueAsHtml(object value)
		{
			if (this.RenderAsText)
			{
				return this.GetFieldValueAsText(value);
			}
			if (value == null)
			{
				return string.Empty;
			}
			if (this.HasPrefix)
			{
				value = this.ReformatFieldValue(value);
			}
			if (!this.AllowMultipleValues)
			{
				if (!this.HasPrefix)
				{
					string text = ((value is string) ? ((string)value) : Convert.ToString(value, CultureInfo.InvariantCulture));
					if (this.HasPrefix || this.isProjectedField)
					{
						int num = SPUtility.StsBinaryCompareIndexOf(text, ";#");
						if (num > 0)
						{
							text = text.Substring(num + 2);
						}
					}
					return text;
				}
			}
			try
			{
				SPFieldLookupValueCollection spfieldLookupValueCollection = new SPFieldLookupValueCollection(value.ToString());
				if (spfieldLookupValueCollection != null)
				{
					if (string.IsNullOrEmpty(this.DispFormUrl))
					{
						return string.Empty;
					}
					StringBuilder stringBuilder = new StringBuilder();
					for (int i = 0; i < spfieldLookupValueCollection.Count; i++)
					{
						if (i > 0)
						{
							stringBuilder.Append("; ");
						}
						StringBuilder stringBuilder2 = new StringBuilder();
						stringBuilder2.Append(this.DispFormUrl);
						stringBuilder2.Append("&ID=");
						stringBuilder2.Append(spfieldLookupValueCollection[i].LookupId);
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
						stringBuilder.Append(SPHttpUtility.HtmlEncode(spfieldLookupValueCollection[i].LookupValue));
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

		// Token: 0x0600CCA9 RID: 52393 RVA: 0x0051D654 File Offset: 0x0051B854
		internal SPField GetShowField(SPWeb curWeb, string showFldName)
		{
			if (curWeb == null || string.IsNullOrEmpty(showFldName))
			{
				return null;
			}
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				SPWeb spweb = null;
				try
				{
					if (this._showField == null)
					{
						if (this.LookupWebId != curWeb.ID)
						{
							Guid webIdOfList = curWeb.GetWebIdOfList(this.LookupListId);
							spweb = curWeb.Site.OpenWeb(webIdOfList);
						}
						else
						{
							spweb = curWeb;
						}
						SPList listById = spweb.Lists.GetListById(this.LookupListId, false);
						if (listById != null)
						{
							this._showField = listById.Fields.GetField(showFldName, false);
						}
					}
				}
				catch (UnauthorizedAccessException)
				{
					this._showField = null;
				}
				catch
				{
				}
				finally
				{
					if (spweb != null && spweb != curWeb)
					{
						spweb.Close();
					}
				}
			}
			return this._showField;
		}

		// Token: 0x0600CCAA RID: 52394 RVA: 0x0051D740 File Offset: 0x0051B940
		internal object ReformatFieldValue(object value)
		{
			if (value == null || string.IsNullOrEmpty(value.ToString()))
			{
				return string.Empty;
			}
			SPWeb spweb = ((base.ParentList != null) ? base.ParentList.ParentWeb : SPControl.GetContextWeb(HttpContext.Current));
			if (this.LookupListId == Guid.Empty)
			{
				return value;
			}
			SPField showField = this.GetShowField(spweb, this.LookupField);
			if (showField == null)
			{
				return value;
			}
			SPFieldLookupValueCollection spfieldLookupValueCollection = null;
			if (this.AllowMultipleValues)
			{
				spfieldLookupValueCollection = new SPFieldLookupValueCollection(value.ToString());
			}
			else
			{
				spfieldLookupValueCollection = new SPFieldLookupValueCollection();
				spfieldLookupValueCollection.Add(new SPFieldLookupValue(value.ToString()));
			}
			if (spfieldLookupValueCollection.Count == 0)
			{
				return value;
			}
			SPFieldLookupValueCollection spfieldLookupValueCollection2 = new SPFieldLookupValueCollection();
			if (showField is SPFieldNumber)
			{
				for (int i = 0; i < spfieldLookupValueCollection.Count; i++)
				{
					string text;
					if (base.IsXLVWPConnection)
					{
						text = spfieldLookupValueCollection[i].LookupValue;
					}
					else
					{
						text = (showField as SPFieldNumber).GetFieldValueForEdit(spfieldLookupValueCollection[i].LookupValue);
						if (!string.IsNullOrEmpty(text) && (showField as SPFieldNumber).ShowAsPercentage)
						{
							text += "%";
						}
					}
					spfieldLookupValueCollection2.Add(new SPFieldLookupValue(spfieldLookupValueCollection[i].LookupId, text));
				}
				return spfieldLookupValueCollection2;
			}
			if (showField is SPFieldDateTime)
			{
				for (int j = 0; j < spfieldLookupValueCollection.Count; j++)
				{
					string text2 = spfieldLookupValueCollection[j].LookupValue;
					if (!string.IsNullOrEmpty(text2) && !base.IsXLVWPConnection && !base.IsXLVWPGroupRendering)
					{
						if (base.ParentList != null)
						{
							if (base.ParentList.IsXLVWPGroupRendering)
							{
								goto IL_0221;
							}
						}
						try
						{
							DateTime dateTime;
							if (base.IsXLVWPRendering)
							{
								dateTime = SPFieldDateTime.GetFieldValueInternal(spweb, text2, SPDateFormat.DateTime, false);
							}
							else
							{
								dateTime = DateTime.Parse(text2, CultureInfo.InvariantCulture);
							}
							if (dateTime != DateTime.MaxValue && dateTime != DateTime.MinValue)
							{
								text2 = SPUtility.FormatDate(spweb, dateTime, ((showField as SPFieldDateTime).DisplayFormat == SPDateTimeFieldFormatType.DateTime) ? SPDateFormat.DateTime : SPDateFormat.DateOnly, !SPKillSwitch.IsActivated(SPFieldLookup.s_guidFixLookupDateTime, "01/23/2018", "ValidateAndParseValueKillSwitch") && base.ParentList != null && base.ParentList.ModernGroupInUTC);
							}
						}
						catch (ArgumentNullException)
						{
						}
						catch (FormatException)
						{
						}
					}
					IL_0221:
					if (text2 == null)
					{
						text2 = string.Empty;
					}
					spfieldLookupValueCollection2.Add(new SPFieldLookupValue(spfieldLookupValueCollection[j].LookupId, text2));
				}
				return spfieldLookupValueCollection2;
			}
			return spfieldLookupValueCollection;
		}

		// Token: 0x17003DEA RID: 15850
		// (get) Token: 0x0600CCAB RID: 52395 RVA: 0x0051D9C8 File Offset: 0x0051BBC8
		// (set) Token: 0x0600CCAC RID: 52396 RVA: 0x0051D9D0 File Offset: 0x0051BBD0
		internal bool HasPrefix
		{
			get
			{
				return this._hasPrefix;
			}
			set
			{
				this._hasPrefix = value;
			}
		}

		// Token: 0x17003DEB RID: 15851
		// (get) Token: 0x0600CCAD RID: 52397 RVA: 0x0051D9D9 File Offset: 0x0051BBD9
		// (set) Token: 0x0600CCAE RID: 52398 RVA: 0x0051D9E1 File Offset: 0x0051BBE1
		internal bool RenderAsText
		{
			get
			{
				return this._renderAsText;
			}
			set
			{
				this._renderAsText = value;
			}
		}

		// Token: 0x17003DEC RID: 15852
		// (get) Token: 0x0600CCAF RID: 52399 RVA: 0x0051D9EA File Offset: 0x0051BBEA
		internal virtual string InternalTypeForMultiValues
		{
			get
			{
				return "LookupMulti";
			}
		}

		// Token: 0x17003DED RID: 15853
		// (get) Token: 0x0600CCB0 RID: 52400 RVA: 0x0051D9F1 File Offset: 0x0051BBF1
		internal virtual string InternalTypeForNonMultiValues
		{
			get
			{
				return "Lookup";
			}
		}

		// Token: 0x17003DEE RID: 15854
		// (get) Token: 0x0600CCB1 RID: 52401 RVA: 0x0051D9F8 File Offset: 0x0051BBF8
		// (set) Token: 0x0600CCB2 RID: 52402 RVA: 0x0051DA38 File Offset: 0x0051BC38
		[ClientCallable]
		public virtual bool AllowMultipleValues
		{
			get
			{
				if (this.allowMultipleValues != null)
				{
					return this.allowMultipleValues.Value;
				}
				this.allowMultipleValues = new bool?(base.GetFieldBoolValue("Mult", 15));
				return this.allowMultipleValues.Value;
			}
			set
			{
				if (this.AllowMultipleValues == value)
				{
					return;
				}
				if (!this.AllowMultipleValues && value)
				{
					base.SetFieldBoolValue("Mult", true);
					base.SetFieldBoolValue("Sortable", false);
					string text = base.GetFieldAttributeValue("Type");
					if (string.IsNullOrEmpty(text) || text == this.InternalTypeForNonMultiValues || text == this.InternalTypeForMultiValues)
					{
						text = this.InternalTypeForMultiValues;
					}
					base.SetFieldAttributeValue("Type", text);
				}
				else
				{
					base.SetFieldBoolValue("Mult", false);
					base.Node.Attributes.RemoveNamedItem("Sortable");
					base.SetFieldAttributeValue("Type", this.InternalTypeForNonMultiValues);
				}
				this.allowMultipleValues = new bool?(value);
			}
		}

		// Token: 0x17003DEF RID: 15855
		// (get) Token: 0x0600CCB3 RID: 52403 RVA: 0x0051DAFB File Offset: 0x0051BCFB
		// (set) Token: 0x0600CCB4 RID: 52404 RVA: 0x0051DB08 File Offset: 0x0051BD08
		[ClientCallable]
		public bool UnlimitedLengthInDocumentLibrary
		{
			get
			{
				return base.GetFieldBoolValue("UnlimitedLengthInDocumentLibrary");
			}
			set
			{
				base.SetFieldBoolValue("UnlimitedLengthInDocumentLibrary", value);
			}
		}

		// Token: 0x17003DF0 RID: 15856
		// (get) Token: 0x0600CCB5 RID: 52405 RVA: 0x0051DB17 File Offset: 0x0051BD17
		// (set) Token: 0x0600CCB6 RID: 52406 RVA: 0x0051DB28 File Offset: 0x0051BD28
		public virtual bool CountRelated
		{
			get
			{
				return base.GetFieldBoolValue("CountRelated", 36);
			}
			set
			{
				if (this.CountRelated == value)
				{
					return;
				}
				if (!this.CountRelated && value)
				{
					base.SetFieldBoolValue("CountRelated", true);
					if (!base.ReadOnlyField)
					{
						base.AllowDeletion = new bool?(true);
						base.ReadOnlyField = true;
						return;
					}
				}
				else
				{
					base.Node.Attributes.RemoveNamedItem("CountRelated");
					base.ReadOnlyField = false;
				}
			}
		}

		// Token: 0x17003DF1 RID: 15857
		// (get) Token: 0x0600CCB7 RID: 52407 RVA: 0x0051DB90 File Offset: 0x0051BD90
		// (set) Token: 0x0600CCB8 RID: 52408 RVA: 0x0051DBE0 File Offset: 0x0051BDE0
		public bool PrependId
		{
			get
			{
				if (!this.AllowMultipleValues)
				{
					throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "PrependIdOnlyMVL", new object[0]));
				}
				return !SPUtility.StsCompareStrings(this.LookupField, "ID") && base.GetFieldBoolValue("PrependId");
			}
			set
			{
				if (!this.AllowMultipleValues)
				{
					throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "PrependIdOnlyMVL", new object[0]));
				}
				if (!SPUtility.StsCompareStrings(this.LookupField, "ID"))
				{
					throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "PrependIdOnlyMVL", new object[0]));
				}
				if (this.PrependId == value)
				{
					return;
				}
				if (value)
				{
					base.SetFieldBoolValue("PrependId", true);
					return;
				}
				base.Node.Attributes.RemoveNamedItem("PrependId");
			}
		}

		// Token: 0x17003DF2 RID: 15858
		// (get) Token: 0x0600CCB9 RID: 52409 RVA: 0x0051DC6E File Offset: 0x0051BE6E
		// (set) Token: 0x0600CCBA RID: 52410 RVA: 0x0051DC80 File Offset: 0x0051BE80
		[ClientCallableProperty]
		public string PrimaryFieldId
		{
			[ClientCallableExceptionConstraint(FixedId = "1", Condition = "When the list that this field belongs to is an external list.", ErrorType = typeof(NotSupportedException))]
			get
			{
				return base.GetFieldAttributeValue("FieldRef", 27);
			}
			set
			{
				string fieldAttributeValue = base.GetFieldAttributeValue("FieldRef");
				string fieldAttributeValue2 = base.GetFieldAttributeValue("ColName");
				if (!string.IsNullOrEmpty(fieldAttributeValue) || fieldAttributeValue2 != null)
				{
					throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "CannotChangePrimaryFieldId", new object[0]));
				}
				if (!SPUtility.IsGuid(value))
				{
					throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "GuidNotValid", new object[0]));
				}
				base.SetFieldAttributeValue("FieldRef", value);
			}
		}

		// Token: 0x0600CCBB RID: 52411 RVA: 0x0051DCFB File Offset: 0x0051BEFB
		internal override bool IsOperationSupported(SPDataCompOp op)
		{
			return op == SPDataCompOp.Eq || op == SPDataCompOp.Neq || op == SPDataCompOp.Gt || op == SPDataCompOp.Lt || op == SPDataCompOp.Geq || op == SPDataCompOp.Leq || op == SPDataCompOp.IsNull || op == SPDataCompOp.IsNotNull;
		}

		// Token: 0x17003DF3 RID: 15859
		// (get) Token: 0x0600CCBC RID: 52412 RVA: 0x0051DD2B File Offset: 0x0051BF2B
		internal override bool IsMultiValued
		{
			get
			{
				return this.AllowMultipleValues;
			}
		}

		// Token: 0x17003DF4 RID: 15860
		// (get) Token: 0x0600CCBD RID: 52413 RVA: 0x0051DD34 File Offset: 0x0051BF34
		// (set) Token: 0x0600CCBE RID: 52414 RVA: 0x0051DD90 File Offset: 0x0051BF90
		public override string JSLink
		{
			get
			{
				string jslink = base.JSLink;
				if (!string.IsNullOrEmpty(jslink))
				{
					return jslink;
				}
				if (base.GetType() == typeof(SPFieldLookup) && this.FieldRenderingControl.GetType() != typeof(ComputedField))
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

		// Token: 0x0600CCBF RID: 52415 RVA: 0x0051DD9C File Offset: 0x0051BF9C
		public override Dictionary<string, object> GetJsonClientFormFieldSchema(SPControlMode mode)
		{
			if (this.m_fieldSchema == null)
			{
				this.m_fieldSchema = base.GetJsonClientFormFieldSchema(mode);
				this.m_fieldSchema["DependentLookup"] = this.IsDependentLookup;
				this.m_fieldSchema["AllowMultipleValues"] = this.AllowMultipleValues;
				if (SPFarm.Local.UseMinWidthForHtmlPicker)
				{
					this.m_fieldSchema["UseMinWidth"] = true;
				}
				if (base.GetType() == typeof(SPFieldUser) || this.IsDependentLookup)
				{
					return this.m_fieldSchema;
				}
				SPWeb spweb = null;
				SPList splist = SPUtility.GetLookupList(base.Fields.Web, this, ref spweb);
				if (splist != null)
				{
					this.m_fieldSchema["BaseDisplayFormUrl"] = SPUtility.GetListItemDisplayFormPrefix(splist.ParentWeb) + "4";
					SPWeb web = base.Fields.Web;
					bool flag = SPUtility.CurrentListThrottled(web, splist);
					this.m_fieldSchema["Throttled"] = flag;
					this.m_fieldSchema["LookupListId"] = splist.ID.ToString("D");
					if (flag)
					{
						this.m_fieldSchema["MaxQueryResult"] = web.Site.WebApplication.MaxItemsPerThrottledOperation.ToString(CultureInfo.InvariantCulture);
						goto IL_026C;
					}
					try
					{
						string lookupField = this.LookupField;
						SPField field = splist.Fields.GetField(lookupField);
						SPListItemCollection lookupListItems = SPUtility.GetLookupListItems(splist, lookupField);
						if (lookupListItems != null)
						{
							int count = lookupListItems.Count;
							this.m_fieldSchema["ChoiceCount"] = count;
							List<SPFieldLookupValue> list = new List<SPFieldLookupValue>();
							for (int i = 0; i < count; i++)
							{
								SPListItem splistItem = lookupListItems[i];
								string fieldValueAsText = field.GetFieldValueAsText(splistItem[lookupField]);
								if (!string.IsNullOrEmpty(fieldValueAsText))
								{
									SPFieldLookupValue spfieldLookupValue = new SPFieldLookupValue(splistItem.ID, fieldValueAsText);
									list.Add(spfieldLookupValue);
								}
							}
							this.m_fieldSchema["Choices"] = list;
						}
						goto IL_026C;
					}
					catch (Exception)
					{
						goto IL_026C;
					}
				}
				this.m_fieldSchema["Throttled"] = false;
				this.m_fieldSchema["LookupListId"] = Guid.Empty;
				this.m_fieldSchema["ChoiceCount"] = 0;
				this.m_fieldSchema["Choices"] = new List<SPFieldLookupValue>();
				IL_026C:
				if (spweb != null)
				{
					spweb.Close();
				}
			}
			return this.m_fieldSchema;
		}

		// Token: 0x0600CCC0 RID: 52416 RVA: 0x0051E034 File Offset: 0x0051C234
		public override object GetFieldValueForClientRender(SPItem item, SPControlMode mode)
		{
			if (item == null || mode == SPControlMode.Invalid)
			{
				return string.Empty;
			}
			if (mode == SPControlMode.New)
			{
				return string.Empty;
			}
			if (this.IsDependentLookup && mode == SPControlMode.Edit)
			{
				return string.Empty;
			}
			object obj2;
			try
			{
				object obj = this.ReformatFieldValue(item[base.InternalName]);
				obj2 = ((obj == null) ? string.Empty : obj.ToString());
			}
			catch (ArgumentException)
			{
				obj2 = string.Empty;
			}
			return obj2;
		}

		// Token: 0x0600CCC1 RID: 52417 RVA: 0x0051E0AC File Offset: 0x0051C2AC
		public override object ValidateAndParseValue(SPListItem item, string value)
		{
			this.CheckRequiredValue(value);
			if (string.IsNullOrEmpty(value))
			{
				return null;
			}
			if (this.AllowMultipleValues)
			{
				SPFieldLookupValueCollection spfieldLookupValueCollection = new SPFieldLookupValueCollection(value);
				if (spfieldLookupValueCollection.Count > 0)
				{
					return spfieldLookupValueCollection;
				}
			}
			else
			{
				SPFieldLookupValue spfieldLookupValue = new SPFieldLookupValue(value);
				if (spfieldLookupValue.LookupId > 0)
				{
					return spfieldLookupValue;
				}
			}
			return null;
		}

		// Token: 0x04008360 RID: 33632
		private bool? m_IsRelationship = null;

		// Token: 0x04008361 RID: 33633
		private string m_initialIsRelationshipValue;

		// Token: 0x04008362 RID: 33634
		internal bool lookupWebIdSet;

		// Token: 0x04008363 RID: 33635
		internal Guid lookupWebId = Guid.Empty;

		// Token: 0x04008364 RID: 33636
		private Guid m_lookupListId;

		// Token: 0x04008365 RID: 33637
		internal bool lookupListSet;

		// Token: 0x04008366 RID: 33638
		internal string lookupList = string.Empty;

		// Token: 0x04008367 RID: 33639
		private string lookupListAttrVal;

		// Token: 0x04008368 RID: 33640
		private bool lookupListInternalSet;

		// Token: 0x04008369 RID: 33641
		private string lookupListInternal = string.Empty;

		// Token: 0x0400836A RID: 33642
		internal string m_strShowField;

		// Token: 0x0400836B RID: 33643
		internal bool bShowFieldSet;

		// Token: 0x0400836C RID: 33644
		private string m_dispFormUrl;

		// Token: 0x0400836D RID: 33645
		internal bool isProjectedField;

		// Token: 0x0400836E RID: 33646
		private SPField _showField;

		// Token: 0x0400836F RID: 33647
		private static Guid s_guidFixLookupDateTime = new Guid("{C5E3267D-F922-4494-8621-42C95E39DD9E}");

		// Token: 0x04008370 RID: 33648
		private bool _hasPrefix = true;

		// Token: 0x04008371 RID: 33649
		private bool _renderAsText;

		// Token: 0x04008372 RID: 33650
		private bool? allowMultipleValues;

		// Token: 0x04008373 RID: 33651
		private Dictionary<string, object> m_fieldSchema;
	}
}
