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

namespace Microsoft.SharePoint
{
	// Token: 0x020013FA RID: 5114
	[SubsetCallableType]
	[ClientCallableType(Name = "FieldUser", ServerTypeId = "{EBD2FB89-E8A2-46c4-B317-9B2347121765}")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPFieldUser : SPFieldLookup
	{
		// Token: 0x0600CCC3 RID: 52419 RVA: 0x0051E108 File Offset: 0x0051C308
		internal SPFieldUser(SPFieldCollection fields, int index)
			: base(fields, index)
		{
		}

		// Token: 0x0600CCC4 RID: 52420 RVA: 0x0051E112 File Offset: 0x0051C312
		public SPFieldUser(SPFieldCollection fields, string fieldName)
			: base(fields, fieldName)
		{
		}

		// Token: 0x0600CCC5 RID: 52421 RVA: 0x0051E11C File Offset: 0x0051C31C
		public SPFieldUser(SPFieldCollection fields, string typeName, string displayName)
			: base(fields, typeName, displayName)
		{
			base.SetFieldAttributeValue("List", "UserInfo");
		}

		// Token: 0x17003DF5 RID: 15861
		// (get) Token: 0x0600CCC6 RID: 52422 RVA: 0x0051E138 File Offset: 0x0051C338
		public override Type FieldValueType
		{
			get
			{
				if (this.AllowMultipleValues)
				{
					return typeof(SPFieldUserValueCollection);
				}
				return typeof(SPFieldUserValue);
			}
		}

		// Token: 0x17003DF6 RID: 15862
		// (get) Token: 0x0600CCC7 RID: 52423 RVA: 0x0051E158 File Offset: 0x0051C358
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override BaseFieldControl FieldRenderingControl
		{
			get
			{
				return new UserField
				{
					FieldName = base.InternalName
				};
			}
		}

		// Token: 0x17003DF7 RID: 15863
		// (get) Token: 0x0600CCC8 RID: 52424 RVA: 0x0051E178 File Offset: 0x0051C378
		// (set) Token: 0x0600CCC9 RID: 52425 RVA: 0x0051E1AD File Offset: 0x0051C3AD
		[ClientCallable]
		public bool Presence
		{
			get
			{
				string fieldAttributeValue = base.GetFieldAttributeValue("Presence", 24);
				return (fieldAttributeValue == null || !(fieldAttributeValue == "FALSE")) && SPUtilityInternal.IsUserAuthenticated;
			}
			set
			{
				base.SetFieldAttributeValue("Presence", value ? "TRUE" : "FALSE");
			}
		}

		// Token: 0x0600CCCA RID: 52426 RVA: 0x0051E1CC File Offset: 0x0051C3CC
		protected internal override bool HasValue(object value)
		{
			bool flag = false;
			if (value != DBNull.Value && value != null)
			{
				if (this.AllowMultipleValues)
				{
					SPFieldUserValueCollection spfieldUserValueCollection = value as SPFieldUserValueCollection;
					if (spfieldUserValueCollection != null && spfieldUserValueCollection.Count > 0)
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

		// Token: 0x17003DF8 RID: 15864
		// (get) Token: 0x0600CCCB RID: 52427 RVA: 0x0051E208 File Offset: 0x0051C408
		// (set) Token: 0x0600CCCC RID: 52428 RVA: 0x0051E23A File Offset: 0x0051C43A
		[ClientCallable]
		public bool AllowDisplay
		{
			get
			{
				string text = base.GetFieldAttributeValue("ForcedDisplay");
				if (text == null)
				{
					text = string.Empty;
				}
				return text != "***";
			}
			set
			{
				base.SetFieldAttributeValue("ForcedDisplay", value ? string.Empty : "***");
			}
		}

		// Token: 0x17003DF9 RID: 15865
		// (get) Token: 0x0600CCCD RID: 52429 RVA: 0x0051E258 File Offset: 0x0051C458
		// (set) Token: 0x0600CCCE RID: 52430 RVA: 0x0051E290 File Offset: 0x0051C490
		[ClientCallable]
		public SPFieldUserSelectionMode SelectionMode
		{
			get
			{
				string fieldAttributeValue = base.GetFieldAttributeValue("UserSelectionMode");
				if (string.IsNullOrWhiteSpace(fieldAttributeValue))
				{
					return SPFieldUserSelectionMode.PeopleAndGroups;
				}
				return (SPFieldUserSelectionMode)Enum.Parse(typeof(SPFieldUserSelectionMode), fieldAttributeValue);
			}
			set
			{
				string text = value.ToString();
				base.SetFieldAttributeValue("UserSelectionMode", text);
			}
		}

		// Token: 0x17003DFA RID: 15866
		// (get) Token: 0x0600CCCF RID: 52431 RVA: 0x0051E2B6 File Offset: 0x0051C4B6
		// (set) Token: 0x0600CCD0 RID: 52432 RVA: 0x0051E2CD File Offset: 0x0051C4CD
		[ClientCallable]
		public int SelectionGroup
		{
			get
			{
				return Convert.ToInt32(base.GetFieldAttributeValue("UserSelectionScope"), CultureInfo.InvariantCulture);
			}
			set
			{
				base.SetFieldAttributeValue("UserSelectionScope", value.ToString(CultureInfo.InvariantCulture));
			}
		}

		// Token: 0x17003DFB RID: 15867
		// (get) Token: 0x0600CCD1 RID: 52433 RVA: 0x0051E2E7 File Offset: 0x0051C4E7
		internal override string InternalTypeForMultiValues
		{
			get
			{
				return "UserMulti";
			}
		}

		// Token: 0x17003DFC RID: 15868
		// (get) Token: 0x0600CCD2 RID: 52434 RVA: 0x0051E2EE File Offset: 0x0051C4EE
		internal override string InternalTypeForNonMultiValues
		{
			get
			{
				return "User";
			}
		}

		// Token: 0x17003DFD RID: 15869
		// (get) Token: 0x0600CCD3 RID: 52435 RVA: 0x0051E2F5 File Offset: 0x0051C4F5
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override Microsoft.SharePoint.MobileControls.SPMobileBaseFieldControl FieldRenderingMobileControl
		{
			get
			{
				if (this.AllowMultipleValues)
				{
					return new Microsoft.SharePoint.MobileControls.SPMobileMultiUserField();
				}
				return new Microsoft.SharePoint.MobileControls.SPMobileUserField();
			}
		}

		// Token: 0x17003DFE RID: 15870
		// (get) Token: 0x0600CCD4 RID: 52436 RVA: 0x0051E30A File Offset: 0x0051C50A
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override Microsoft.SharePoint.Mobile.WebControls.SPMobileBaseFieldControl FieldRenderingMobileWebControl
		{
			get
			{
				if (this.AllowMultipleValues)
				{
					return new Microsoft.SharePoint.Mobile.WebControls.SPMobileMultiUserField();
				}
				return new Microsoft.SharePoint.Mobile.WebControls.SPMobileUserField();
			}
		}

		// Token: 0x0600CCD5 RID: 52437 RVA: 0x0051E31F File Offset: 0x0051C51F
		public override object GetFieldValue(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return null;
			}
			if (this.AllowMultipleValues)
			{
				return new SPFieldUserValueCollection(base.Fields.Web, value);
			}
			return new SPFieldUserValue(base.Fields.Web, value);
		}

		// Token: 0x0600CCD6 RID: 52438 RVA: 0x0051E358 File Offset: 0x0051C558
		private SPFieldUserValueCollection GetTypedFieldValue(object value)
		{
			if (value == null)
			{
				return null;
			}
			SPFieldUserValueCollection spfieldUserValueCollection = value as SPFieldUserValueCollection;
			if (spfieldUserValueCollection != null)
			{
				return spfieldUserValueCollection;
			}
			spfieldUserValueCollection = new SPFieldUserValueCollection();
			if (value is string && !string.IsNullOrEmpty((string)value))
			{
				object fieldValue = this.GetFieldValue((string)value);
				if (this.AllowMultipleValues)
				{
					spfieldUserValueCollection = (SPFieldUserValueCollection)fieldValue;
				}
				else
				{
					spfieldUserValueCollection.Add((SPFieldUserValue)fieldValue);
				}
			}
			else
			{
				SPFieldUserValue spfieldUserValue = value as SPFieldUserValue;
				if (spfieldUserValue == null)
				{
					throw new ArgumentException();
				}
				spfieldUserValueCollection.Add(spfieldUserValue);
			}
			return spfieldUserValueCollection;
		}

		// Token: 0x0600CCD7 RID: 52439 RVA: 0x0051E3D7 File Offset: 0x0051C5D7
		public override string GetFieldValueAsHtml(object value)
		{
			if (value == null)
			{
				return string.Empty;
			}
			return this.GetFieldValueAsHtml(this.GetTypedFieldValue(value), 0, null);
		}

		// Token: 0x0600CCD8 RID: 52440 RVA: 0x0051E3F4 File Offset: 0x0051C5F4
		public override string GetFieldValueAsText(object value)
		{
			if (value == null)
			{
				return string.Empty;
			}
			SPFieldUserValueCollection spfieldUserValueCollection = value as SPFieldUserValueCollection;
			if (spfieldUserValueCollection == null)
			{
				spfieldUserValueCollection = this.GetTypedFieldValue(value);
			}
			if (spfieldUserValueCollection == null || spfieldUserValueCollection.Count == 0)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (spfieldUserValueCollection.Count == 1)
			{
				stringBuilder.Append(spfieldUserValueCollection[0].IsSecretFieldValue ? "***" : spfieldUserValueCollection[0].LookupValue);
			}
			else
			{
				bool flag = true;
				foreach (SPFieldUserValue spfieldUserValue in spfieldUserValueCollection)
				{
					if (flag)
					{
						flag = false;
					}
					else
					{
						stringBuilder.Append(";");
					}
					stringBuilder.Append(spfieldUserValue.IsSecretFieldValue ? "***" : spfieldUserValue.LookupValue);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x17003DFF RID: 15871
		// (get) Token: 0x0600CCD9 RID: 52441 RVA: 0x0051E4D8 File Offset: 0x0051C6D8
		internal bool DefaultRender
		{
			get
			{
				if (this.defaultRender != null)
				{
					return this.defaultRender.Value;
				}
				if (base.LookupField == "ImnName" || string.IsNullOrEmpty(base.LookupField))
				{
					this.defaultRender = new bool?(true);
				}
				else
				{
					this.defaultRender = new bool?(false);
				}
				return this.defaultRender.Value;
			}
		}

		// Token: 0x17003E00 RID: 15872
		// (get) Token: 0x0600CCDA RID: 52442 RVA: 0x0051E544 File Offset: 0x0051C744
		internal bool NameWithPresence
		{
			get
			{
				if (this.nameWithPresence != null)
				{
					return this.nameWithPresence.Value;
				}
				if (base.LookupField == "ImnName")
				{
					this.nameWithPresence = new bool?(true);
				}
				else
				{
					this.nameWithPresence = new bool?(false);
				}
				return this.nameWithPresence.Value;
			}
		}

		// Token: 0x17003E01 RID: 15873
		// (get) Token: 0x0600CCDB RID: 52443 RVA: 0x0051E5A4 File Offset: 0x0051C7A4
		internal bool WithPicture
		{
			get
			{
				if (this.withPicture != null)
				{
					return this.withPicture.Value;
				}
				if (this.WithPictureDetail)
				{
					this.withPicture = new bool?(true);
				}
				else if (this.PictureOnly)
				{
					this.withPicture = new bool?(true);
				}
				else if (base.LookupField == "NameWithPicture")
				{
					this.withPicture = new bool?(true);
				}
				else
				{
					this.withPicture = new bool?(false);
				}
				return this.withPicture.Value;
			}
		}

		// Token: 0x17003E02 RID: 15874
		// (get) Token: 0x0600CCDC RID: 52444 RVA: 0x0051E630 File Offset: 0x0051C830
		internal bool WithPictureDetail
		{
			get
			{
				if (this.withPictureDetail != null)
				{
					return this.withPictureDetail.Value;
				}
				if (base.LookupField == "NameWithPictureAndDetails")
				{
					this.withPictureDetail = new bool?(true);
				}
				else
				{
					this.withPictureDetail = new bool?(false);
				}
				return this.withPictureDetail.Value;
			}
		}

		// Token: 0x17003E03 RID: 15875
		// (get) Token: 0x0600CCDD RID: 52445 RVA: 0x0051E690 File Offset: 0x0051C890
		internal bool PictureOnly
		{
			get
			{
				if (this.pictureOnly != null)
				{
					return this.pictureOnly.Value;
				}
				if (base.LookupField.StartsWith("PictureOnly", StringComparison.OrdinalIgnoreCase))
				{
					this.pictureOnly = new bool?(true);
				}
				else
				{
					this.pictureOnly = new bool?(false);
				}
				return this.pictureOnly.Value;
			}
		}

		// Token: 0x17003E04 RID: 15876
		// (get) Token: 0x0600CCDE RID: 52446 RVA: 0x0051E6F0 File Offset: 0x0051C8F0
		// (set) Token: 0x0600CCDF RID: 52447 RVA: 0x0051E798 File Offset: 0x0051C998
		internal SPFieldUser.UserPictureSize PictureSize
		{
			get
			{
				if (this.pictureSize == SPFieldUser.UserPictureSize.None && base.LookupField.Contains("Size_"))
				{
					foreach (object obj in Enum.GetValues(typeof(SPFieldUser.UserPictureSize)))
					{
						SPFieldUser.UserPictureSize userPictureSize = (SPFieldUser.UserPictureSize)obj;
						if (base.LookupField.Contains(userPictureSize.ToString()))
						{
							this.pictureSize = userPictureSize;
							return this.pictureSize;
						}
					}
				}
				return this.pictureSize;
			}
			set
			{
				this.pictureSize = value;
			}
		}

		// Token: 0x17003E05 RID: 15877
		// (get) Token: 0x0600CCE0 RID: 52448 RVA: 0x0051E7A1 File Offset: 0x0051C9A1
		// (set) Token: 0x0600CCE1 RID: 52449 RVA: 0x0051E7A9 File Offset: 0x0051C9A9
		internal string RenderCallback
		{
			get
			{
				return this.renderCallback;
			}
			set
			{
				this.renderCallback = value;
			}
		}

		// Token: 0x17003E06 RID: 15878
		// (get) Token: 0x0600CCE2 RID: 52450 RVA: 0x0051E7B2 File Offset: 0x0051C9B2
		// (set) Token: 0x0600CCE3 RID: 52451 RVA: 0x0051E7BA File Offset: 0x0051C9BA
		internal string CustomDetail
		{
			get
			{
				return this.customDetail;
			}
			set
			{
				this.customDetail = value;
			}
		}

		// Token: 0x0600CCE4 RID: 52452 RVA: 0x0051E7C3 File Offset: 0x0051C9C3
		private void RenderJSONField(StringBuilder sb, string field, string value)
		{
			this.RenderJSONField(sb, field, value, false);
		}

		// Token: 0x0600CCE5 RID: 52453 RVA: 0x0051E7D0 File Offset: 0x0051C9D0
		private void RenderJSONField(StringBuilder sb, string field, string value, bool bLast)
		{
			sb.Append(base.JSonString(field));
			sb.Append(":");
			sb.Append(base.JSonString(value));
			if (bLast)
			{
				sb.Append("}");
				return;
			}
			sb.Append(",");
		}

		// Token: 0x0600CCE6 RID: 52454 RVA: 0x0051E824 File Offset: 0x0051CA24
		public override string RenderFieldValueAsJson(object value)
		{
			if (value == null)
			{
				return base.JSonString(string.Empty);
			}
			StringBuilder stringBuilder = new StringBuilder();
			SPFieldUserValueCollection typedFieldValue = this.GetTypedFieldValue(value);
			if (typedFieldValue == null || typedFieldValue.Count == 0)
			{
				return base.JSonString(string.Empty);
			}
			stringBuilder.Append("[");
			if (this.AllowMultipleValues)
			{
				bool flag = true;
				using (List<SPFieldUserValue>.Enumerator enumerator = typedFieldValue.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SPFieldUserValue spfieldUserValue = enumerator.Current;
						bool flag2 = spfieldUserValue.JobTitle != null || spfieldUserValue.Department != null;
						if (flag)
						{
							flag = false;
							stringBuilder.Append("{");
						}
						else
						{
							stringBuilder.Append(",{");
						}
						this.RenderJSONField(stringBuilder, "id", spfieldUserValue.LookupId.ToString(CultureInfo.InvariantCulture));
						this.RenderJSONField(stringBuilder, "value", spfieldUserValue.LookupValue);
						this.RenderJSONField(stringBuilder, "title", spfieldUserValue.Title);
						if (this.EffectivePresenceEnabled)
						{
							this.RenderJSONField(stringBuilder, "email", spfieldUserValue.Email);
							this.RenderJSONField(stringBuilder, "sip", spfieldUserValue.SipAddress);
						}
						this.RenderJSONField(stringBuilder, "picture", spfieldUserValue.Picture, !flag2);
						if (spfieldUserValue.JobTitle != null)
						{
							this.RenderJSONField(stringBuilder, "jobTitle", spfieldUserValue.JobTitle, spfieldUserValue.Department == null);
						}
						if (spfieldUserValue.Department != null)
						{
							this.RenderJSONField(stringBuilder, "department", spfieldUserValue.Department, true);
						}
					}
					goto IL_0343;
				}
			}
			stringBuilder.Append("{");
			string text = (string)this.m_listItems.ReadRawValue(this.m_fieldIndex, this.m_rowIndex);
			if (text == "***")
			{
				return base.JSonString("***");
			}
			string text2 = (string)this.m_listItems.ReadRawValue(this.m_fieldIndex + 3, this.m_rowIndex);
			if (string.IsNullOrEmpty(text2))
			{
				return base.JSonString(string.Empty);
			}
			bool flag3 = this.WithPictureDetail || this.WithPicture || this.PictureOnly || this.NameWithPresence;
			string text3 = (string)this.m_listItems.ReadRawValue(this.m_fieldIndex + 1, this.m_rowIndex);
			string text4 = (string)this.m_listItems.ReadRawValue(this.m_fieldIndex + 2, this.m_rowIndex);
			string text5 = (flag3 ? ((string)this.m_listItems.ReadRawValue(this.m_fieldIndex + 4, this.m_rowIndex)) : null);
			this.RenderJSONField(stringBuilder, "id", text);
			this.RenderJSONField(stringBuilder, "title", text2);
			if (this.EffectivePresenceEnabled)
			{
				this.RenderJSONField(stringBuilder, "email", text3);
				this.RenderJSONField(stringBuilder, "sip", text4);
			}
			this.RenderJSONField(stringBuilder, "picture", text5, !flag3);
			if (flag3)
			{
				string text6 = (flag3 ? ((string)this.m_listItems.ReadRawValue(this.m_fieldIndex + 5, this.m_rowIndex)) : null);
				string text7 = (flag3 ? ((string)this.m_listItems.ReadRawValue(this.m_fieldIndex + 6, this.m_rowIndex)) : null);
				this.RenderJSONField(stringBuilder, "jobTitle", text7);
				this.RenderJSONField(stringBuilder, "department", text6, true);
			}
			IL_0343:
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x0600CCE7 RID: 52455 RVA: 0x0051EBA4 File Offset: 0x0051CDA4
		internal string GetUserFieldValueAsHtml(SPListItemCollection listItems, int rowIndex, int fieldIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (this.AllowMultipleValues)
			{
				SPFieldUserValueCollection typedFieldValue = this.GetTypedFieldValue(listItems.ReadRawValue(fieldIndex, rowIndex));
				if (typedFieldValue == null || typedFieldValue.Count == 0)
				{
					return string.Empty;
				}
				if (this.DefaultRender)
				{
					stringBuilder.Append("<div class='ms-vb'>");
				}
				bool flag = true;
				foreach (SPFieldUserValue spfieldUserValue in typedFieldValue)
				{
					if (flag)
					{
						flag = false;
					}
					else if (this.DefaultRender)
					{
						stringBuilder.Append("</div><div class='ms-vb'>");
					}
					else if (!this.WithPicture && !this.WithPictureDetail && !this.PictureOnly)
					{
						stringBuilder.Append("; ");
					}
					this.RenderUser(spfieldUserValue.LookupId.ToString(CultureInfo.InvariantCulture), spfieldUserValue.LookupValue, spfieldUserValue.Email, spfieldUserValue.SipAddress, spfieldUserValue.Picture, spfieldUserValue.Title, spfieldUserValue.Department, spfieldUserValue.JobTitle, stringBuilder);
				}
				if (this.DefaultRender)
				{
					stringBuilder.Append("</div>");
				}
				return stringBuilder.ToString();
			}
			else
			{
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
				string text3 = (string)listItems.ReadRawValue(fieldIndex + 1, rowIndex);
				string text4 = (string)listItems.ReadRawValue(fieldIndex + 2, rowIndex);
				string text5 = (this.WithPicture ? ((string)listItems.ReadRawValue(fieldIndex + 4, rowIndex)) : null);
				string text6 = (this.WithPictureDetail ? ((string)listItems.ReadRawValue(fieldIndex + 5, rowIndex)) : null);
				string text7 = (this.WithPictureDetail ? ((string)listItems.ReadRawValue(fieldIndex + 6, rowIndex)) : null);
				this.EnsureFieldUrls();
				this.RenderUser(text, text2, text3, text4, text5, text2, text6, text7, stringBuilder);
				return stringBuilder.ToString();
			}
		}

		// Token: 0x17003E07 RID: 15879
		// (get) Token: 0x0600CCE8 RID: 52456 RVA: 0x0051EDB8 File Offset: 0x0051CFB8
		internal bool EffectivePresenceEnabled
		{
			get
			{
				if (this.m_presenceEnabled != null)
				{
					return this.m_presenceEnabled.Value;
				}
				SPWeb web = base.Fields.Web;
				this.m_presenceEnabled = new bool?(SPUtilityInternal.IsUserAuthenticated && this.Presence && web.EffectivePresenceEnabled);
				return this.m_presenceEnabled.Value;
			}
		}

		// Token: 0x0600CCE9 RID: 52457 RVA: 0x0051EE18 File Offset: 0x0051D018
		private void GetPresence(StringBuilder sb, string sip, string email)
		{
			if (this.EffectivePresenceEnabled && (this.DefaultRender || this.WithPicture || this.WithPictureDetail || this.PictureOnly))
			{
				if (this.alt == null)
				{
					this.alt = SPUtility.GetLocalizedString("$Resources:core,userinfo_schema_nopresenceinfo;", "core", (uint)Thread.CurrentThread.CurrentUICulture.LCID);
				}
				sb.Append(SPUtility.GetImnPawnHtml(sip, email, this.alt, this.PictureSize, false));
			}
		}

		// Token: 0x0600CCEA RID: 52458 RVA: 0x0051EE94 File Offset: 0x0051D094
		private void RenderUser(string lookupId, string lookupValue, string email, string sip, string picture, string title, string department, string jobTitle, StringBuilder sb)
		{
			if (this.WithPictureDetail)
			{
				if (SPUtility.IsCompatibilityLevel15Up)
				{
					this.PictureSize = SPFieldUser.UserPictureSize.Size_36px;
					sb.Append("<div class=\"ms-table ms-core-tableNoSpace\">");
					sb.Append("<div class=\"ms-tableRow\">");
					sb.Append("<div class=\"ms-tableCell\"><span class=\"ms-imnSpan\">");
					this.GetPresence(sb, sip, email);
					sb.Append("</span></div><div class=\"ms-tableCell ms-verticalAlignTop\"><div class=\"ms-peopleux-userImgDiv\">");
					this.RenderPicture(picture, lookupId, title, email, sip, sb);
					sb.Append("</div></div><div class=\"ms-tableCell ms-peopleux-userdetails ms-noList\"><ul class=\"ms-peopleux-detailsMaxWidth\"><li><div class=\"ms-noWrap\">");
					this.RenderUserTitle(lookupId, lookupValue, email, sip, sb);
					sb.Append("</div></li>");
					if (this.CustomDetail != null)
					{
						sb.Append("<li><div class=\"ms-metadata ms-textSmall ms-peopleux-detailuserline ms-noWrap\" title=\"" + SPHttpUtility.HtmlEncode(this.CustomDetail) + "\">");
						sb.Append(SPHttpUtility.HtmlEncode(this.CustomDetail));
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
					return;
				}
				sb.Append("<table cellpadding=\"0\" cellspacing=\"0\" border=\"0\"><tr><td valign=\"top\">");
				this.RenderPicture(picture, lookupId, title, email, sip, sb);
				sb.Append("</td><td valign=\"top\"><table><tr><td class=\"ms-descriptiontext\">");
				this.RenderVanillaUser(lookupId, lookupValue, email, sip, sb);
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
				return;
			}
			else
			{
				if (this.PictureOnly)
				{
					sb.Append("<div class=\"ms-table ms-core-tableNoSpace\"><div class=\"ms-tableRow\"><div class=\"ms-tableCell\"><span class=\"ms-imnSpan\">");
					this.GetPresence(sb, sip, email);
					sb.Append("</span></div><div class=\"ms-tableCell ms-verticalAlignTop\"><div class=\"ms-peopleux-userImgDiv\">");
					this.RenderPicture(picture, lookupId, title, email, sip, sb);
					sb.Append("</div></div></div></div>");
					return;
				}
				if (this.WithPicture)
				{
					sb.Append("<table cellpadding=\"0\" cellspacing=\"0\" border=\"0\"><tr><td>");
					this.RenderPicture(picture, lookupId, title, email, sip, sb);
					sb.Append("</td></tr><tr><td class=\"ms-descriptiontext\">");
					this.RenderVanillaUser(lookupId, lookupValue, email, sip, sb);
					sb.Append("</td></tr></table>");
					return;
				}
				this.PictureSize = SPFieldUser.UserPictureSize.None;
				this.RenderVanillaUser(lookupId, lookupValue, email, sip, sb);
				return;
			}
		}

		// Token: 0x0600CCEB RID: 52459 RVA: 0x0051F14C File Offset: 0x0051D34C
		private void AppendUserPhotoUrl(StringBuilder sb, string email, string sizeToRequest, string pictureUrl)
		{
			sb.Append("/");
			sb.Append(SPUrlUtility.CombineUrl(SPUtility.ContextLayoutsFolder, "userphoto.aspx"));
			sb.Append("?size=");
			sb.Append(SPHttpUtility.UrlPathEncode(sizeToRequest, false));
			if (!string.IsNullOrEmpty(email))
			{
				sb.Append("&accountname=");
				sb.Append(SPHttpUtility.UrlPathEncode(email, false));
			}
			if (!string.IsNullOrEmpty(pictureUrl))
			{
				sb.Append("&url=");
				sb.Append(SPHttpUtility.UrlPathEncode(pictureUrl, false));
				try
				{
					NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(new Uri(pictureUrl).Query);
					string text = nameValueCollection["t"];
					if (!string.IsNullOrEmpty(text))
					{
						sb.Append("&t=");
						sb.Append(SPHttpUtility.UrlPathEncode(text, false));
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2757442U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Medium, "GetCrossDomainUserPhotoUrl: pictureURL ({0}) could not be parsed: {1}", new object[]
					{
						pictureUrl,
						ex.ToString()
					});
				}
			}
		}

		// Token: 0x0600CCEC RID: 52460 RVA: 0x0051F260 File Offset: 0x0051D460
		private void RenderPicture(string picture, string lookupId, string title, string email, string sip, StringBuilder sb)
		{
			bool isCompatibilityLevel15Up = SPUtility.IsCompatibilityLevel15Up;
			if (isCompatibilityLevel15Up)
			{
				sb.Append("<span class=\"ms-imnSpan\">");
				sb.Append(SPUtility.GetImnPawnHtml(sip, email, string.Empty, SPFieldUser.UserPictureSize.None, true));
				if (this.HasUserLink)
				{
					sb.Append("<a class=\"ms-peopleux-imgUserLink\" onclick=\"GoToLinkOrDialogNewWindow(this);return false;\" href=\"");
					sb.Append(SPHttpUtility.HtmlEncode(this.userDispUrl));
					sb.Append("?ID=");
					sb.Append(SPHttpUtility.HtmlEncode(lookupId.ToString(CultureInfo.InvariantCulture)));
					sb.Append("\">");
				}
				else
				{
					sb.Append("<span class=\"ms-peopleux-imgUserLink\">");
				}
				if (this.PictureSize != SPFieldUser.UserPictureSize.None || this.PictureOnly)
				{
					string text = this.PictureSize.ToString().Substring(5);
					sb.AppendFormat("<span class=\"ms-peopleux-userImgWrapper\" style=\"width:{0}; height:{0}\">", text);
					sb.AppendFormat("<img class=\"ms-peopleux-userImg\" style=\"min-width:{0}; min-height:{0}; ", text);
					sb.AppendFormat("clip:rect(0px, {0}, {0}, 0px); max-width:{0};\" src=\"", text);
				}
			}
			else
			{
				sb.Append("<img style=\"width:62px; height:62px; border:none\" src=\"");
			}
			SPFieldUser.UserPictureSize userPictureSize = this.PictureSize;
			string text2;
			if (userPictureSize <= SPFieldUser.UserPictureSize.Size_48px)
			{
				if (userPictureSize == SPFieldUser.UserPictureSize.Size_36px)
				{
					text2 = "S";
					goto IL_013F;
				}
				if (userPictureSize != SPFieldUser.UserPictureSize.Size_48px)
				{
				}
			}
			else if (userPictureSize == SPFieldUser.UserPictureSize.Size_72px || userPictureSize == SPFieldUser.UserPictureSize.Size_300px)
			{
				text2 = "L";
				goto IL_013F;
			}
			text2 = "M";
			IL_013F:
			if (string.IsNullOrEmpty(picture))
			{
				if (base.Fields.Web.Site.WebApplication.CrossDomainPhotosEnabled)
				{
					this.AppendUserPhotoUrl(sb, email, text2, string.Empty);
				}
				else
				{
					sb.Append("/" + SPUrlUtility.CombineUrl(SPUtility.ContextLayoutsFolder, "images/person.gif"));
				}
				sb.Append("\" alt=\"");
				if (SPFieldUser.picturealt1 == null)
				{
					SPFieldUser.picturealt1 = SPUtility.GetLocalizedString("$Resources:core,userinfo_schema_pictureplaceholderalt;", "core", (uint)Thread.CurrentThread.CurrentUICulture.LCID);
				}
				sb.Append(SPHttpUtility.HtmlEncode(SPFieldUser.picturealt1));
				sb.Append(" ");
				sb.Append(SPHttpUtility.HtmlEncode(title));
				sb.Append("\" />");
			}
			else
			{
				bool flag = true;
				Uri uri = null;
				if (Uri.TryCreate(picture, UriKind.Absolute, out uri))
				{
					int num = Uri.Compare(uri, SPAlternateUrl.ContextUri, UriComponents.HostAndPort, UriFormat.UriEscaped, StringComparison.OrdinalIgnoreCase);
					flag = 0 == num;
				}
				if (!flag && base.Fields.Web.Site.WebApplication.CrossDomainPhotosEnabled)
				{
					this.AppendUserPhotoUrl(sb, email, text2, picture);
				}
				else
				{
					sb.Append(SPHttpUtility.UrlPathEncode(SPHttpUtility.UrlPathDecode(picture, false), false));
				}
				sb.Append("\" alt=\"");
				if (SPFieldUser.picturealt2 == null)
				{
					SPFieldUser.picturealt2 = SPUtility.GetLocalizedString("$Resources:core,userinfo_schema_picturealt;", "core", (uint)Thread.CurrentThread.CurrentUICulture.LCID);
				}
				sb.Append(SPHttpUtility.HtmlEncode(SPFieldUser.picturealt2));
				sb.Append(" ");
				sb.Append(SPHttpUtility.HtmlEncode(title));
				sb.Append("\" />");
			}
			if (isCompatibilityLevel15Up)
			{
				if (this.PictureSize != SPFieldUser.UserPictureSize.None || this.PictureOnly)
				{
					sb.Append("</span>");
				}
				if (this.HasUserLink)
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

		// Token: 0x17003E08 RID: 15880
		// (get) Token: 0x0600CCED RID: 52461 RVA: 0x0051F5AB File Offset: 0x0051D7AB
		internal bool HasUserLink
		{
			get
			{
				if (this.hasUserLink != null)
				{
					return this.hasUserLink.Value;
				}
				this.hasUserLink = new bool?(SPUtilityInternal.IsUserAuthenticated);
				return this.hasUserLink.Value;
			}
		}

		// Token: 0x0600CCEE RID: 52462 RVA: 0x0051F5E4 File Offset: 0x0051D7E4
		private void EnsureFieldUrls()
		{
			if (this.userDispUrl == null)
			{
				this.userDispUrl = base.Fields.Web.GetServerRelativeUrlFromUrl(SPUtility.GetLayoutsFolder(base.Fields.Web) + "/userdisp.aspx");
				this.userDispUrl = SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(this.userDispUrl, false));
			}
			if (this.listFormUrl == null)
			{
				this.listFormUrl = base.Fields.Web.GetServerRelativeUrlFromUrl(SPUtility.GetLayoutsFolder(base.Fields.Web) + "/listform.aspx");
				this.listFormUrl = SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(this.listFormUrl, false));
			}
		}

		// Token: 0x0600CCEF RID: 52463 RVA: 0x0051F690 File Offset: 0x0051D890
		private void RenderUserTitle(string lookupId, string lookupValue, string email, string sip, StringBuilder sb)
		{
			bool flag = SPUtility.ContextCompatibilityLevel >= 15;
			if (flag)
			{
				sb.Append("<span class=\"ms-noWrap ms-imnSpan\">");
				sb.Append(SPUtility.GetImnPawnHtml(sip, email, string.Empty, SPFieldUser.UserPictureSize.None, true));
			}
			if (this.HasUserLink)
			{
				sb.Append("<a class=\"ms-subtleLink\" onclick=\"GoToLinkOrDialogNewWindow(this);return false;\" href=\"");
				sb.Append(this.userDispUrl);
				sb.Append("?ID=");
				sb.Append(lookupId.ToString(CultureInfo.InvariantCulture));
				sb.Append("\">");
			}
			sb.Append(SPHttpUtility.HtmlEncode(lookupValue));
			if (this.HasUserLink)
			{
				sb.Append("</a>");
			}
			if (flag)
			{
				sb.Append("</span>");
			}
		}

		// Token: 0x0600CCF0 RID: 52464 RVA: 0x0051F754 File Offset: 0x0051D954
		private void RenderVanillaUser(string lookupId, string lookupValue, string email, string sip, StringBuilder sb)
		{
			this.EnsureFieldUrls();
			sb.Append("<span class=\"ms-noWrap\">");
			this.GetPresence(sb, sip, email);
			this.RenderUserTitle(lookupId, lookupValue, email, sip, sb);
			sb.Append("</span>");
		}

		// Token: 0x0600CCF1 RID: 52465 RVA: 0x0051F78E File Offset: 0x0051D98E
		internal string GetFieldValueAsHtml(object value, int versionNo)
		{
			return this.GetFieldValueAsHtml(value, versionNo, null);
		}

		// Token: 0x0600CCF2 RID: 52466 RVA: 0x0051F79C File Offset: 0x0051D99C
		internal string GetFieldValueAsHtml(object value, int versionNo, string source)
		{
			SPFieldUserValueCollection spfieldUserValueCollection = value as SPFieldUserValueCollection;
			if (spfieldUserValueCollection == null)
			{
				spfieldUserValueCollection = this.GetTypedFieldValue(value);
			}
			if (spfieldUserValueCollection == null || spfieldUserValueCollection.Count == 0)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder(1000);
			if (spfieldUserValueCollection.Count == 1)
			{
				this.RenderUser(spfieldUserValueCollection[0], source, stringBuilder);
			}
			else
			{
				stringBuilder.Append("<div class='ms-vb'>");
				bool flag = true;
				foreach (SPFieldUserValue spfieldUserValue in spfieldUserValueCollection)
				{
					if (flag)
					{
						flag = false;
					}
					else
					{
						stringBuilder.Append("</div><div class='ms-vb'>");
					}
					this.RenderUser(spfieldUserValue, source, stringBuilder);
				}
				stringBuilder.Append("<div>");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600CCF3 RID: 52467 RVA: 0x0051F868 File Offset: 0x0051DA68
		private void RenderUser(SPFieldUserValue user, string source, StringBuilder sb)
		{
			if (user.IsSecretFieldValue)
			{
				sb.Append("***");
				return;
			}
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				this.EnsureFieldUrls();
				this.RenderUser(user.LookupId.ToString(CultureInfo.InvariantCulture), user.LookupValue, user.Email, user.SipAddress, user.Picture, user.Title, user.Department, user.JobTitle, sb);
				return;
			}
			string text = base.Fields.Web.GetServerRelativeUrlFromUrl(SPUtility.GetLayoutsFolder(base.Fields.Web) + "/userdisp.aspx");
			text = SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(text, false));
			sb.Append("<span class=\"ms-peopleux-vanillaUser ms-noWrap ms-imnSpan\">");
			if (this.Presence)
			{
				sb.Append(SPUtility.GetImnPawnHtml(user.SipAddress, user.Email));
			}
			sb.Append("<a onclick=\"GoToLinkOrDialogNewWindow(this);return false;\" href=\"");
			sb.Append(text);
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

		// Token: 0x0600CCF4 RID: 52468 RVA: 0x0051F9D4 File Offset: 0x0051DBD4
		public override object ValidateAndParseValue(SPListItem item, string value)
		{
			List<PickerEntity> list = ClientPeoplePicker.LoadSerializedEntities(value);
			Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters queryParametersFromSPField = ClientPeoplePicker.GetQueryParametersFromSPField(this);
			List<PickerEntity> list2 = null;
			try
			{
				list2 = ClientPeoplePicker.ValidateEntities(queryParametersFromSPField, list, true);
			}
			catch (Exception)
			{
				throw;
			}
			return new SPFieldUserValueCollection(base.Fields.Web, list2);
		}

		// Token: 0x0600CCF5 RID: 52469 RVA: 0x0051FA20 File Offset: 0x0051DC20
		public override Dictionary<string, object> GetJsonClientFormFieldSchema(SPControlMode mode)
		{
			if (this.m_fieldSchema == null)
			{
				this.EnsureFieldUrls();
				this.m_fieldSchema = base.GetJsonClientFormFieldSchema(mode);
				this.m_fieldSchema["Presence"] = this.Presence;
				this.m_fieldSchema["WithPicture"] = this.WithPicture;
				this.m_fieldSchema["DefaultRender"] = this.DefaultRender;
				this.m_fieldSchema["WithPictureDetail"] = this.WithPictureDetail;
				this.m_fieldSchema["ListFormUrl"] = this.listFormUrl;
				this.m_fieldSchema["UserDisplayUrl"] = this.userDispUrl;
				this.m_fieldSchema["EntitySeparator"] = this.EntitySeparator;
				this.m_fieldSchema["PictureOnly"] = this.PictureOnly;
				this.m_fieldSchema["PictureSize"] = ((this.PictureSize != SPFieldUser.UserPictureSize.None) ? this.PictureSize.ToString() : null);
				if (this.DefaultRender || this.WithPicture)
				{
					Guid userInfoListId = base.Fields.Web.UserInfoListId;
					this.m_fieldSchema["UserInfoListId"] = base.Fields.Web.UserInfoListId.ToString("B");
				}
				if (this.RenderCallback != null)
				{
					this.m_fieldSchema["RenderCallback"] = this.RenderCallback;
				}
				if (mode == SPControlMode.New || mode == SPControlMode.Edit)
				{
					this.m_fieldSchema["SharePointGroupID"] = this.SelectionGroup;
					this.m_fieldSchema["AllowMultipleValues"] = this.AllowMultipleValues;
					this.m_fieldSchema["PrincipalAccountType"] = this.PrincipalAccountType;
					this.m_fieldSchema["SearchPrincipalSource"] = SPPrincipalSource.All;
					this.m_fieldSchema["ResolvePrincipalSource"] = SPPrincipalSource.All;
					this.m_fieldSchema["UserNoQueryPermission"] = !ClientPeoplePicker.DoesUserHavePermissions(base.Fields.Web, this.SelectionGroupObject);
				}
			}
			return this.m_fieldSchema;
		}

		// Token: 0x17003E09 RID: 15881
		// (get) Token: 0x0600CCF6 RID: 52470 RVA: 0x0051FC6C File Offset: 0x0051DE6C
		private char EntitySeparator
		{
			get
			{
				PeopleEditor peopleEditor = new PeopleEditor();
				char[] entitySeparators = peopleEditor.EntitySeparators;
				return (entitySeparators.Length > 0) ? entitySeparators[0] : ';';
			}
		}

		// Token: 0x17003E0A RID: 15882
		// (get) Token: 0x0600CCF7 RID: 52471 RVA: 0x0051FC98 File Offset: 0x0051DE98
		internal SPGroup SelectionGroupObject
		{
			get
			{
				if (this.m_selectionGroupObject != null)
				{
					return this.m_selectionGroupObject;
				}
				if (this.SelectionGroup != 0 && base.Fields.Web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo) && this.SelectionGroup > 0)
				{
					try
					{
						this.m_selectionGroupObject = base.Fields.Web.SiteGroups.GetByID(this.SelectionGroup);
					}
					catch
					{
					}
				}
				return this.m_selectionGroupObject;
			}
		}

		// Token: 0x17003E0B RID: 15883
		// (get) Token: 0x0600CCF8 RID: 52472 RVA: 0x0051FD1C File Offset: 0x0051DF1C
		internal string PrincipalAccountType
		{
			get
			{
				if (this.SelectionMode == SPFieldUserSelectionMode.PeopleOnly)
				{
					return "User";
				}
				SPGroup selectionGroupObject = this.SelectionGroupObject;
				if (selectionGroupObject == null || string.IsNullOrEmpty(selectionGroupObject.Name))
				{
					return "User,SecGroup,SPGroup";
				}
				return "User,SecGroup";
			}
		}

		// Token: 0x17003E0C RID: 15884
		// (get) Token: 0x0600CCF9 RID: 52473 RVA: 0x0051FD5C File Offset: 0x0051DF5C
		// (set) Token: 0x0600CCFA RID: 52474 RVA: 0x0051FD9C File Offset: 0x0051DF9C
		public override string JSLink
		{
			get
			{
				string jslink = base.JSLink;
				if (!string.IsNullOrEmpty(jslink))
				{
					return jslink;
				}
				if (base.GetType() == typeof(SPFieldUser))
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

		// Token: 0x0600CCFB RID: 52475 RVA: 0x0051FDA8 File Offset: 0x0051DFA8
		public override object GetFieldValueForClientRender(SPItem item, SPControlMode mode)
		{
			if (item == null || mode == SPControlMode.Invalid)
			{
				return string.Empty;
			}
			if (mode == SPControlMode.New)
			{
				if (this.DefaultValueTyped != null)
				{
					return this.DefaultValueTyped;
				}
				return string.Empty;
			}
			else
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
				SPFieldUserValueCollection spfieldUserValueCollection = obj as SPFieldUserValueCollection;
				if (spfieldUserValueCollection == null)
				{
					spfieldUserValueCollection = new SPFieldUserValueCollection(base.Fields.Web, obj as string);
				}
				if (spfieldUserValueCollection != null)
				{
					return ClientPeoplePicker.PickerEntityListFromUserCollection(spfieldUserValueCollection);
				}
				return obj.ToString();
			}
		}

		// Token: 0x04008378 RID: 33656
		private const string NameWithPictureAndDetails = "NameWithPictureAndDetails";

		// Token: 0x04008379 RID: 33657
		private const string NameWithPicture = "NameWithPicture";

		// Token: 0x0400837A RID: 33658
		private const string PhotoOnly = "PictureOnly";

		// Token: 0x0400837B RID: 33659
		internal const int JOBTITLE_INDEX = 6;

		// Token: 0x0400837C RID: 33660
		internal const int DEPARTMENT_INDEX = 5;

		// Token: 0x0400837D RID: 33661
		internal const int PICTURE_INDEX = 4;

		// Token: 0x0400837E RID: 33662
		internal const int TITLE_INDEX = 3;

		// Token: 0x0400837F RID: 33663
		internal const int SIP_INDEX = 2;

		// Token: 0x04008380 RID: 33664
		internal const int EMAIL_INDEX = 1;

		// Token: 0x04008381 RID: 33665
		private const string defaultLookupValue = "<div class=\"ms-peopleux-vanillauser\"> </div>";

		// Token: 0x04008382 RID: 33666
		private bool? defaultRender;

		// Token: 0x04008383 RID: 33667
		private bool? nameWithPresence;

		// Token: 0x04008384 RID: 33668
		private bool? withPicture;

		// Token: 0x04008385 RID: 33669
		private bool? withPictureDetail;

		// Token: 0x04008386 RID: 33670
		private bool? pictureOnly;

		// Token: 0x04008387 RID: 33671
		private SPFieldUser.UserPictureSize pictureSize;

		// Token: 0x04008388 RID: 33672
		private string renderCallback;

		// Token: 0x04008389 RID: 33673
		private string customDetail;

		// Token: 0x0400838A RID: 33674
		private string listFormUrl;

		// Token: 0x0400838B RID: 33675
		private string userDispUrl;

		// Token: 0x0400838C RID: 33676
		internal SPListItemCollection m_listItems;

		// Token: 0x0400838D RID: 33677
		internal int m_fieldIndex;

		// Token: 0x0400838E RID: 33678
		internal int m_rowIndex;

		// Token: 0x0400838F RID: 33679
		private bool? m_presenceEnabled;

		// Token: 0x04008390 RID: 33680
		private bool? hasUserLink;

		// Token: 0x04008391 RID: 33681
		private static string picturealt1;

		// Token: 0x04008392 RID: 33682
		private static string picturealt2;

		// Token: 0x04008393 RID: 33683
		private string alt;

		// Token: 0x04008394 RID: 33684
		private Dictionary<string, object> m_fieldSchema;

		// Token: 0x04008395 RID: 33685
		private SPGroup m_selectionGroupObject;

		// Token: 0x020013FB RID: 5115
		internal enum UserPictureSize
		{
			// Token: 0x04008397 RID: 33687
			None,
			// Token: 0x04008398 RID: 33688
			Size_36px = 36,
			// Token: 0x04008399 RID: 33689
			Size_48px = 48,
			// Token: 0x0400839A RID: 33690
			Size_72px = 72,
			// Token: 0x0400839B RID: 33691
			Size_300px = 300
		}
	}
}
