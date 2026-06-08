using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileBaseFieldControl : SPMobileFieldMetaData
{
	private CustomValidator m_listDataValidatorControl;

	private CustomValidator m_uniqueFieldValidatorControl;

	private string m_FieldValueSeparator = "; ";

	private bool m_BreakAfterInitialized;

	private bool m_BreakAfter;

	private SPMobileLabel m_LabelControl;

	private SPMobileStripLink m_LinkControl;

	public override string ID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return InternalName;
		}
	}

	protected CustomValidator ListDataValidatorControl
	{
		get
		{
			if (m_listDataValidatorControl == null)
			{
				m_listDataValidatorControl = new CustomValidator
				{
					CssClass = "mb-form-field-validate"
				};
				m_listDataValidatorControl.Attributes.Add("style", "font-size:12px; color:red;");
				m_listDataValidatorControl.Display = ValidatorDisplay.Dynamic;
			}
			return m_listDataValidatorControl;
		}
	}

	protected CustomValidator UniqueFieldValidatorControl
	{
		get
		{
			if (m_uniqueFieldValidatorControl == null)
			{
				m_uniqueFieldValidatorControl = new CustomValidator
				{
					ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "HasDuplicatesFormErrorMessage"),
					CssClass = "mb-form-unique-validate"
				};
				m_uniqueFieldValidatorControl.Attributes.Add("style", "font-size:12px; color:red;");
				m_uniqueFieldValidatorControl.Display = ValidatorDisplay.Dynamic;
			}
			return m_uniqueFieldValidatorControl;
		}
	}

	public virtual object ItemFieldValue
	{
		get
		{
			if (Field == null)
			{
				return null;
			}
			object obj = null;
			obj = ((ControlMode == SPControlMode.New) ? Field.DefaultValueTyped : ((Item == null) ? null : Item[InternalName]));
			if (obj != null && obj is string && string.IsNullOrEmpty(Convert.ToString(obj, CultureInfo.InvariantCulture)))
			{
				obj = null;
			}
			return obj;
		}
		set
		{
			if (Item != null)
			{
				Item[InternalName] = value;
			}
		}
	}

	public virtual object Value
	{
		get
		{
			return ItemFieldValue;
		}
		set
		{
		}
	}

	public virtual object PostValue => Value;

	public virtual string FieldValueSeparator
	{
		get
		{
			return m_FieldValueSeparator;
		}
		set
		{
			m_FieldValueSeparator = value;
		}
	}

	protected virtual string TextLengthLimitKeyForView
	{
		get
		{
			if (PageType == PAGETYPE.PAGE_VIEW)
			{
				return "mobile_fieldtextlimitforview";
			}
			return base.TextLengthLimitKey;
		}
	}

	public override int TextLengthLimit
	{
		get
		{
			if (PageType == PAGETYPE.PAGE_VIEW)
			{
				return SPMobileUtility.GetMobileConfigValueAsInt(Web, TextLengthLimitKeyForView);
			}
			return base.TextLengthLimit;
		}
	}

	protected override bool IsEllipsisRenderingText
	{
		get
		{
			string text = string.Empty;
			try
			{
				text = Field.GetFieldValueAsText(ItemFieldValue);
			}
			catch (ArgumentException)
			{
			}
			return !string.IsNullOrEmpty(text) && TextLengthLimit > 0 && text.Length > TextLengthLimit;
		}
	}

	public virtual bool SPReadOnly => NeedEllipsisRendering;

	public override bool BreakAfter
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (!m_BreakAfterInitialized)
			{
				m_BreakAfter = true;
				m_BreakAfterInitialized = true;
			}
			return m_BreakAfter;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			m_BreakAfterInitialized = true;
			m_BreakAfter = value;
		}
	}

	protected virtual Microsoft.SharePoint.Mobile.Controls.Label LabelControl
	{
		get
		{
			if (m_LabelControl == null)
			{
				m_LabelControl = new SPMobileLabel();
				m_LabelControl.BreakAfter = BreakAfter;
				m_LabelControl.Direction = (SPMobileTextDirection)SPMobileUtility.GetFieldDirection(List, Field);
				if (IsForm && PageType != PAGETYPE.PAGE_DISPLAYFORM)
				{
					m_LabelControl.ID = Field.InternalName + "_Label";
				}
			}
			return m_LabelControl;
		}
	}

	protected virtual SPMobileStripLink LinkControl
	{
		get
		{
			if (m_LinkControl == null)
			{
				m_LinkControl = new SPMobileStripLink();
			}
			return m_LinkControl;
		}
	}

	internal virtual bool EnablePhoneCallLink => false;

	internal virtual bool IsViewFilterField => Field.IsOperationSupported(SPDataCompOp.Contains);

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (!IsForm || PageType == PAGETYPE.PAGE_DISPLAYFORM)
		{
			return;
		}
		ICollection<SPListDataValidationException.SPFailure> fieldValidationFailures = SharePointContext.FormContext.FieldValidationFailures;
		if (fieldValidationFailures != null)
		{
			foreach (SPListDataValidationException.SPFailure item in fieldValidationFailures)
			{
				if (string.CompareOrdinal(InternalName, item.Name) == 0)
				{
					ListDataValidatorControl.ErrorMessage = item.Message;
					ListDataValidatorControl.IsValid = false;
					break;
				}
			}
		}
		IList<Guid> uniqueFieldsWithDuplicateValues = SharePointContext.FormContext.UniqueFieldsWithDuplicateValues;
		if (uniqueFieldsWithDuplicateValues == null || uniqueFieldsWithDuplicateValues.Count <= 0)
		{
			return;
		}
		foreach (Guid item2 in uniqueFieldsWithDuplicateValues)
		{
			if (item2 == Field.Id)
			{
				UniqueFieldValidatorControl.IsValid = false;
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (Field != null && IsForm)
		{
			RegisterFieldControl();
		}
	}

	protected virtual void RegisterFieldControl()
	{
		FieldControlCollection.Add(this);
	}

	public virtual bool TrySaveFieldValue()
	{
		if (ListItem != null && !SPReadOnly)
		{
			ListItem[InternalName] = PostValue;
			return true;
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		Control control = null;
		switch (ControlMode)
		{
		case SPControlMode.New:
			control = CreateControlForNew();
			break;
		case SPControlMode.Edit:
			control = CreateControlForEdit();
			break;
		case SPControlMode.Display:
			if (!IsView)
			{
				control = CreateControlForDisplay();
				break;
			}
			switch ((SPMobilePageViewMode)SPMobileUtility.GetViewMode())
			{
			case SPMobilePageViewMode.Simple:
				control = CreateControlForSimpleView();
				break;
			case SPMobilePageViewMode.Detail:
				control = CreateControlForView();
				break;
			case SPMobilePageViewMode.Thumbnail:
				control = CreateControlForThumbnailView();
				break;
			}
			break;
		default:
			control = CreateControlForDisplay();
			break;
		}
		if (control == null)
		{
			return;
		}
		Controls.Add(control);
		BaseValidator[] array = null;
		if (ControlMode == SPControlMode.New || ControlMode == SPControlMode.Edit)
		{
			array = CreateValidators();
		}
		if (array == null || array.Length <= 0)
		{
			return;
		}
		BaseValidator[] array2 = array;
		foreach (BaseValidator baseValidator in array2)
		{
			if (baseValidator != null)
			{
				Controls.Add(baseValidator);
			}
		}
	}

	protected virtual Control CreateControlForNew()
	{
		return CreateControlForDisplay();
	}

	protected virtual Control CreateControlForEdit()
	{
		return CreateControlForDisplay();
	}

	protected virtual Control CreateControlForDisplay()
	{
		return CreateControlForView();
	}

	protected virtual Control CreateControlForSimpleView()
	{
		if (Field == null)
		{
			return null;
		}
		if (InternalName.Equals("LinkTitle") || InternalName.Equals("LinkTitleNoMenu") || InternalName.Equals("Title"))
		{
			LinkControl.ID = "Field_Name_" + InternalName + UniqueID.ToString(CultureInfo.InvariantCulture);
		}
		else
		{
			LinkControl.ID = "Field_" + InternalName + "_" + UniqueID.ToString(CultureInfo.InvariantCulture);
		}
		string text = Field.GetFieldValueAsText(ItemFieldValue);
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text.Trim()))
		{
			text = SPResource.GetString(CultureInfo.CurrentCulture, "MobileListItemNoTitle");
		}
		else if (NeedEllipsisRendering)
		{
			text = GetEllipsisString(text);
		}
		string dispFormUrl = SPMobileUtility.GetDispFormUrl(View, Item, SharePointContext);
		LinkControl.Text = text;
		LinkControl.NavigateUrl = dispFormUrl;
		return LinkControl;
	}

	protected virtual Control CreateControlForThumbnailView()
	{
		string thumbnailUrl = SPMobileUtility.GetThumbnailUrl(ListItem);
		if (!string.IsNullOrEmpty(thumbnailUrl))
		{
			string absoluteFileUrl = SPMobileUtility.GetAbsoluteFileUrl(ListItem.File, Web);
			Microsoft.SharePoint.Mobile.Controls.Image image = new Microsoft.SharePoint.Mobile.Controls.Image();
			image.AlternateText = ListItem.File.Name;
			image.BorderStyle = BorderStyle.None;
			image.ImageUrl = thumbnailUrl;
			image.NavigateUrl = absoluteFileUrl;
			image.Width = 145;
			return image;
		}
		if (ListItem.Folder != null)
		{
			Microsoft.SharePoint.Mobile.Controls.Image image2 = new Microsoft.SharePoint.Mobile.Controls.Image();
			image2.AlternateText = ListItem.Folder.Name;
			image2.BorderStyle = BorderStyle.None;
			image2.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/256_folder.png";
			image2.NavigateUrl = SPMobileUtility.AppendViewModeQueryString(Web.Url + ListItem.Folder.ServerRelativeUrl, SPMobilePageViewMode.Thumbnail);
			image2.Width = 145;
			return image2;
		}
		return null;
	}

	protected virtual Control CreateControlForView()
	{
		Control result = null;
		if (Item != null && Field != null)
		{
			result = ((!NeedLinkRendering()) ? CreateControlAsLabel() : CreateControlAsLink());
		}
		return result;
	}

	protected virtual Microsoft.SharePoint.Mobile.Controls.Label CreateControlAsLabel()
	{
		string text = Field.GetFieldValueAsText(ItemFieldValue);
		if (NeedEllipsisRendering)
		{
			text = GetEllipsisString(text);
		}
		LabelControl.Text = text;
		LabelControl.ID = "Field_" + InternalName + "_" + UniqueID.ToString(CultureInfo.InvariantCulture);
		return LabelControl;
	}

	protected virtual Control CreateControlAsLink()
	{
		string text = Field.GetFieldValueAsText(ItemFieldValue);
		if (NeedEllipsisRendering)
		{
			text = GetEllipsisString(text);
		}
		LinkControl.Text = (string.IsNullOrEmpty(text) ? SPResource.GetString(CultureInfo.CurrentUICulture, "NoTitle") : text);
		LinkControl.NavigateUrl = SPMobileUtility.GetDispFormUrl(View, Item, SharePointContext);
		return LinkControl;
	}

	protected virtual BaseValidator[] CreateValidators()
	{
		return null;
	}

	protected virtual bool NeedLinkRendering()
	{
		return false;
	}

	internal Control TryCreateMailToOrPhoneCallLink(string fieldValue)
	{
		if (!string.IsNullOrEmpty(fieldValue))
		{
			string input = fieldValue;
			SPMobileLabel sPMobileLabel = null;
			if (EnablePhoneCallLink)
			{
				input = Regex.Replace(input, "\r\n", string.Empty);
				SPMobileLabel sPMobileLabel2 = new SPMobileLabel();
				sPMobileLabel2.Text = SPMobileUtility.GetEllipsisString(input, TextLengthLimit);
				sPMobileLabel = sPMobileLabel2;
			}
			if (sPMobileLabel != null)
			{
				sPMobileLabel.BreakAfter = BreakAfter;
				return sPMobileLabel;
			}
			string text = "mailto:";
			string urlAttributeToEncode = SPHttpUtility.UrlPathEncode(text + fieldValue, allowHashParameter: true, encodeUnicodeCharacters: true);
			SPMobileLink sPMobileLink = new SPMobileLink();
			sPMobileLink.Text = fieldValue;
			sPMobileLink.NavigateUrl = SPHttpUtility.HtmlUrlAttributeEncode(urlAttributeToEncode);
			SPMobileLink sPMobileLink2 = sPMobileLink;
			if (sPMobileLink2 != null)
			{
				sPMobileLink2.BreakAfter = BreakAfter;
				return sPMobileLink2;
			}
		}
		return null;
	}
}
