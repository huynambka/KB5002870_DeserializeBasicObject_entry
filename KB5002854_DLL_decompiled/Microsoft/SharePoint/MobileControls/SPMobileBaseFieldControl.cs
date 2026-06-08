using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.Mobile;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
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

	private SPMobileLink m_LinkControl;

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
					BreakAfter = false
				};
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
					ErrorMessage = SPResource.GetString("HasDuplicatesFormErrorMessage"),
					BreakAfter = false
				};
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

	public virtual bool ReadOnly => NeedEllipsisRendering;

	public override bool BreakAfter
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (!m_BreakAfterInitialized)
			{
				m_BreakAfter = false;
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

	protected virtual Label LabelControl
	{
		get
		{
			if (m_LabelControl == null)
			{
				m_LabelControl = new SPMobileLabel();
				m_LabelControl.Direction = SPMobileUtility.GetFieldDirection(List, Field);
				if (IsForm && PageType != PAGETYPE.PAGE_DISPLAYFORM)
				{
					m_LabelControl.ID = Field.InternalName + "_Label";
				}
			}
			return m_LabelControl;
		}
	}

	protected virtual Link LinkControl
	{
		get
		{
			if (m_LinkControl == null)
			{
				m_LinkControl = new SPMobileLink();
				m_LinkControl.Direction = SPMobileUtility.GetFieldDirection(List, Field);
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
		if (PageType != PAGETYPE.PAGE_EDITFORM || ListItem == null)
		{
			return;
		}
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		string key = "_ListSchemaVersion_" + List.ID.ToString("B");
		string value = List.Version.ToString(invariantCulture);
		if (!Page.IsPostBack)
		{
			base.MobilePage.HiddenVariables[key] = value;
			return;
		}
		object obj = base.MobilePage.HiddenVariables[key];
		string text = Convert.ToString(obj, invariantCulture);
		if (string.IsNullOrEmpty(text))
		{
			base.MobilePage.HiddenVariables[key] = value;
		}
		else if (!text.Equals(value))
		{
			throw new SPException(SPResource.GetString("ListSchemaChangedDuringOperation"));
		}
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
		if (ListItem != null && !ReadOnly)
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
		MobileControl mobileControl = null;
		switch (ControlMode)
		{
		case SPControlMode.New:
			mobileControl = CreateControlForNew();
			break;
		case SPControlMode.Edit:
			mobileControl = CreateControlForEdit();
			break;
		case SPControlMode.Display:
			if (!IsView)
			{
				mobileControl = CreateControlForDisplay();
				break;
			}
			switch (SPMobileUtility.GetViewMode())
			{
			case SPMobilePageViewMode.Simple:
				mobileControl = CreateControlForSimpleView();
				break;
			case SPMobilePageViewMode.Detail:
				mobileControl = CreateControlForView();
				break;
			case SPMobilePageViewMode.Thumbnail:
				mobileControl = CreateControlForThumbnailView();
				break;
			}
			break;
		default:
			mobileControl = CreateControlForDisplay();
			break;
		}
		if (mobileControl != null)
		{
			mobileControl.BreakAfter = BreakAfter;
			Controls.Add(mobileControl);
		}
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

	protected virtual MobileControl CreateControlForNew()
	{
		return CreateControlForDisplay();
	}

	protected virtual MobileControl CreateControlForEdit()
	{
		return CreateControlForDisplay();
	}

	protected virtual MobileControl CreateControlForDisplay()
	{
		return CreateControlForView();
	}

	protected virtual MobileControl CreateControlForSimpleView()
	{
		if (Field == null)
		{
			return null;
		}
		string text = Field.GetFieldValueAsText(ItemFieldValue);
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text.Trim()))
		{
			text = SPResource.GetString("MobileListItemNoTitle");
		}
		else if (NeedEllipsisRendering)
		{
			text = GetEllipsisString(text);
		}
		string dispFormUrl = SPMobileUtility.GetDispFormUrl(View, Item, SharePointContext);
		LinkControl.Text = text;
		LinkControl.NavigateUrl = SPMobileUtility.TryAppendFilterQueryStringsFromCurrentUrl(dispFormUrl);
		return LinkControl;
	}

	protected virtual MobileControl CreateControlForThumbnailView()
	{
		string thumbnailUrl = SPMobileUtility.GetThumbnailUrl(ListItem);
		if (!string.IsNullOrEmpty(thumbnailUrl))
		{
			string absoluteFileUrl = SPMobileUtility.GetAbsoluteFileUrl(ListItem.File, Web);
			Image image = new Image();
			image.AlternateText = ListItem.File.Name;
			image.ImageUrl = thumbnailUrl;
			image.NavigateUrl = absoluteFileUrl;
			return image;
		}
		return null;
	}

	protected virtual MobileControl CreateControlForView()
	{
		MobileControl result = null;
		if (Item != null && Field != null)
		{
			result = ((!NeedLinkRendering()) ? CreateControlAsLabel() : CreateControlAsLink());
		}
		return result;
	}

	protected virtual MobileControl CreateControlAsLabel()
	{
		string text = Field.GetFieldValueAsText(ItemFieldValue);
		if (NeedEllipsisRendering)
		{
			text = GetEllipsisString(text);
		}
		LabelControl.Text = text;
		return LabelControl;
	}

	protected virtual MobileControl CreateControlAsLink()
	{
		string text = Field.GetFieldValueAsText(ItemFieldValue);
		if (NeedEllipsisRendering)
		{
			text = GetEllipsisString(text);
		}
		LinkControl.Text = (string.IsNullOrEmpty(text) ? SPResource.GetString("NoTitle") : text);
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

	internal MobileControl TryCreateMailToOrPhoneCallLink(string fieldValue)
	{
		if (!string.IsNullOrEmpty(fieldValue))
		{
			PhoneCall phoneCall = (EnablePhoneCallLink ? (SPMobileUtility.CreatePhoneCallControl(fieldValue, TextLengthLimit) as PhoneCall) : null);
			if (phoneCall != null)
			{
				phoneCall.BreakAfter = BreakAfter;
				return phoneCall;
			}
			MobileCapabilities capability = (MobileCapabilities)base.MobilePage.Request.Browser;
			if (SPMobileUtility.CreateMailToControl(fieldValue, capability) is SPMobileLink sPMobileLink)
			{
				sPMobileLink.BreakAfter = BreakAfter;
				return sPMobileLink;
			}
		}
		return null;
	}
}
