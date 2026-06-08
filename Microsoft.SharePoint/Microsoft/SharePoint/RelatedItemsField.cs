using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x0200140E RID: 5134
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class RelatedItemsField : SPFieldMultiLineText
	{
		// Token: 0x0600CDE8 RID: 52712 RVA: 0x00523AD4 File Offset: 0x00521CD4
		public RelatedItemsField(SPFieldCollection fields, string fieldName)
			: base(fields, fieldName)
		{
		}

		// Token: 0x0600CDE9 RID: 52713 RVA: 0x00523ADE File Offset: 0x00521CDE
		public RelatedItemsField(SPFieldCollection fields, string typeName, string displayName)
			: base(fields, typeName, displayName)
		{
		}

		// Token: 0x0600CDEA RID: 52714 RVA: 0x00523AEC File Offset: 0x00521CEC
		public override string GetValidatedString(object value)
		{
			if (base.Required && (value == null || string.IsNullOrEmpty(value.ToString())))
			{
				throw new SPFieldValidationException(SPResource.GetString("AccessRequestsPermissionLevelFieldRequired", new object[] { base.Title }));
			}
			return base.GetValidatedString(value);
		}

		// Token: 0x0600CDEB RID: 52715 RVA: 0x00523B3C File Offset: 0x00521D3C
		public override object GetFieldValueForClientRender(SPItem item, SPControlMode mode)
		{
			if (item == null || mode == SPControlMode.Invalid)
			{
				return string.Empty;
			}
			string text;
			if (mode == SPControlMode.New)
			{
				text = this.GetFieldValueForEdit(this.DefaultValueTyped);
			}
			else
			{
				text = this.GetFieldValueForEdit(item[base.InternalName]);
			}
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			return string.Empty;
		}

		// Token: 0x0600CDEC RID: 52716 RVA: 0x00523B8C File Offset: 0x00521D8C
		public override string RenderFieldValueAsJson(object value)
		{
			if (value == null)
			{
				return base.JSonString(string.Empty);
			}
			return base.JSonString(this.GetFieldValueAsText(value));
		}

		// Token: 0x0600CDED RID: 52717 RVA: 0x00523BAC File Offset: 0x00521DAC
		public string GetFieldValueForExport(object value)
		{
			string text = SPHttpUtility.HtmlDecode(value.ToString());
			List<SerializedRelatedItem> list = RelatedItemManager.DeserializeRelatedItems(text);
			SPWeb parentWeb = base.ParentList.ParentWeb;
			if (parentWeb == null)
			{
				return text;
			}
			Guid id = parentWeb.ID;
			foreach (SerializedRelatedItem serializedRelatedItem in list)
			{
				if ((serializedRelatedItem.ListId != null || serializedRelatedItem.WebId != null) && serializedRelatedItem.WebId == id.ToString())
				{
					serializedRelatedItem.WebId = null;
				}
			}
			return RelatedItemManager.SerializeRelatedItems(list);
		}

		// Token: 0x0600CDEE RID: 52718 RVA: 0x00523C5C File Offset: 0x00521E5C
		public string GetFieldValueForImport(string value)
		{
			List<SerializedRelatedItem> list = RelatedItemManager.DeserializeRelatedItems(value);
			SPWeb parentWeb = base.ParentList.ParentWeb;
			if (parentWeb == null)
			{
				return value;
			}
			Guid id = parentWeb.ID;
			foreach (SerializedRelatedItem serializedRelatedItem in list)
			{
				if ((serializedRelatedItem.ListId != null || serializedRelatedItem.WebId != null) && serializedRelatedItem.WebId == null)
				{
					serializedRelatedItem.WebId = id.ToString();
				}
			}
			return RelatedItemManager.SerializeRelatedItems(list);
		}

		// Token: 0x17003E63 RID: 15971
		// (get) Token: 0x0600CDEF RID: 52719 RVA: 0x00523CF4 File Offset: 0x00521EF4
		public override Type FieldValueType
		{
			get
			{
				return typeof(string);
			}
		}

		// Token: 0x17003E64 RID: 15972
		// (get) Token: 0x0600CDF0 RID: 52720 RVA: 0x00523D00 File Offset: 0x00521F00
		public override bool Filterable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17003E65 RID: 15973
		// (get) Token: 0x0600CDF1 RID: 52721 RVA: 0x00523D03 File Offset: 0x00521F03
		public override bool Sortable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600CDF2 RID: 52722 RVA: 0x00523D06 File Offset: 0x00521F06
		public override string GetFieldValueAsHtml(object value)
		{
			return this.GetFieldValueAsText(value);
		}

		// Token: 0x0600CDF3 RID: 52723 RVA: 0x00523D10 File Offset: 0x00521F10
		public override string GetFieldValueAsText(object value)
		{
			if (value == null)
			{
				return string.Empty;
			}
			string text = SPHttpUtility.HtmlDecode(value.ToString());
			List<SerializedRelatedItem> list = RelatedItemManager.DeserializeRelatedItems(text);
			if (list.Count == 0)
			{
				return string.Empty;
			}
			return string.Format(CultureInfo.CurrentCulture, SPLocUtility.GetLocalizedCountValue(SPResource.GetString("RelatedItems_ColumnText", new object[0]), SPResource.GetString("RelatedItems_ColumnTextIntervals", new object[0]), list.Count), new object[] { list.Count });
		}

		// Token: 0x17003E66 RID: 15974
		// (get) Token: 0x0600CDF4 RID: 52724 RVA: 0x00523D94 File Offset: 0x00521F94
		public override BaseFieldControl FieldRenderingControl
		{
			get
			{
				return new RelatedItemsFieldControl
				{
					FieldName = base.InternalName
				};
			}
		}

		// Token: 0x17003E67 RID: 15975
		// (get) Token: 0x0600CDF5 RID: 52725 RVA: 0x00523DB4 File Offset: 0x00521FB4
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override Microsoft.SharePoint.MobileControls.SPMobileBaseFieldControl FieldRenderingMobileControl
		{
			get
			{
				return new Microsoft.SharePoint.MobileControls.SPMobileRelatedItemsField();
			}
		}

		// Token: 0x17003E68 RID: 15976
		// (get) Token: 0x0600CDF6 RID: 52726 RVA: 0x00523DBB File Offset: 0x00521FBB
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
		public override Microsoft.SharePoint.Mobile.WebControls.SPMobileBaseFieldControl FieldRenderingMobileWebControl
		{
			get
			{
				return new Microsoft.SharePoint.Mobile.WebControls.SPMobileRelatedItemsField();
			}
		}

		// Token: 0x17003E69 RID: 15977
		// (get) Token: 0x0600CDF7 RID: 52727 RVA: 0x00523DC2 File Offset: 0x00521FC2
		public override string JSLink
		{
			get
			{
				return "sp.ui.relateditems.js";
			}
		}
	}
}
