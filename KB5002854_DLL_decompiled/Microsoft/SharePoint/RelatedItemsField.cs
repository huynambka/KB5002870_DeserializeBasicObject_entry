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

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class RelatedItemsField : SPFieldMultiLineText
{
	public override Type FieldValueType => typeof(string);

	public override bool Filterable => false;

	public override bool Sortable => false;

	public override BaseFieldControl FieldRenderingControl
	{
		get
		{
			BaseFieldControl baseFieldControl = new RelatedItemsFieldControl();
			baseFieldControl.FieldName = base.InternalName;
			return baseFieldControl;
		}
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override Microsoft.SharePoint.MobileControls.SPMobileBaseFieldControl FieldRenderingMobileControl => new Microsoft.SharePoint.MobileControls.SPMobileRelatedItemsField();

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override Microsoft.SharePoint.Mobile.WebControls.SPMobileBaseFieldControl FieldRenderingMobileWebControl => new Microsoft.SharePoint.Mobile.WebControls.SPMobileRelatedItemsField();

	public override string JSLink => "sp.ui.relateditems.js";

	public RelatedItemsField(SPFieldCollection fields, string fieldName)
		: base(fields, fieldName)
	{
	}

	public RelatedItemsField(SPFieldCollection fields, string typeName, string displayName)
		: base(fields, typeName, displayName)
	{
	}

	public override string GetValidatedString(object value)
	{
		if (base.Required && (value == null || string.IsNullOrEmpty(value.ToString())))
		{
			throw new SPFieldValidationException(SPResource.GetString("AccessRequestsPermissionLevelFieldRequired", base.Title));
		}
		return base.GetValidatedString(value);
	}

	public override object GetFieldValueForClientRender(SPItem item, SPControlMode mode)
	{
		if (item == null || mode == SPControlMode.Invalid)
		{
			return string.Empty;
		}
		string text = null;
		text = ((mode != SPControlMode.New) ? GetFieldValueForEdit(item[base.InternalName]) : GetFieldValueForEdit(DefaultValueTyped));
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return string.Empty;
	}

	public override string RenderFieldValueAsJson(object value)
	{
		if (value == null)
		{
			return JSonString(string.Empty);
		}
		return JSonString(GetFieldValueAsText(value));
	}

	public string GetFieldValueForExport(object value)
	{
		string text = SPHttpUtility.HtmlDecode(value.ToString());
		List<SerializedRelatedItem> list = RelatedItemManager.DeserializeRelatedItems(text);
		SPWeb parentWeb = base.ParentList.ParentWeb;
		if (parentWeb == null)
		{
			return text;
		}
		Guid iD = parentWeb.ID;
		foreach (SerializedRelatedItem item in list)
		{
			if ((item.ListId != null || item.WebId != null) && item.WebId == iD.ToString())
			{
				item.WebId = null;
			}
		}
		return RelatedItemManager.SerializeRelatedItems(list);
	}

	public string GetFieldValueForImport(string value)
	{
		List<SerializedRelatedItem> list = RelatedItemManager.DeserializeRelatedItems(value);
		SPWeb parentWeb = base.ParentList.ParentWeb;
		if (parentWeb == null)
		{
			return value;
		}
		Guid iD = parentWeb.ID;
		foreach (SerializedRelatedItem item in list)
		{
			if ((item.ListId != null || item.WebId != null) && item.WebId == null)
			{
				item.WebId = iD.ToString();
			}
		}
		return RelatedItemManager.SerializeRelatedItems(list);
	}

	public override string GetFieldValueAsHtml(object value)
	{
		return GetFieldValueAsText(value);
	}

	public override string GetFieldValueAsText(object value)
	{
		if (value == null)
		{
			return string.Empty;
		}
		string relatedLinksJson = SPHttpUtility.HtmlDecode(value.ToString());
		List<SerializedRelatedItem> list = RelatedItemManager.DeserializeRelatedItems(relatedLinksJson);
		if (list.Count == 0)
		{
			return string.Empty;
		}
		return string.Format(CultureInfo.CurrentCulture, SPLocUtility.GetLocalizedCountValue(SPResource.GetString("RelatedItems_ColumnText"), SPResource.GetString("RelatedItems_ColumnTextIntervals"), list.Count), new object[1] { list.Count });
	}
}
