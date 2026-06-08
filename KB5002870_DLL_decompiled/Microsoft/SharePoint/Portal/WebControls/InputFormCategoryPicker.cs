using System;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This control is obsolete.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class InputFormCategoryPicker : Control, IValidator
{
	private InputFormLabel LabelCurLocDesc = new InputFormLabel();

	private InputFormCustomValidator Validator = new InputFormCustomValidator();

	private CategoryPicker Picker = new CategoryPicker();

	private bool m_fIsValid = true;

	public HorizontalAlign HorizontalAlign;

	public bool ReverseHorizontalAlignIfRTL;

	public bool ValidatorEnabled
	{
		get
		{
			if (ViewState["ValidatorEnabled"] == null)
			{
				ViewState["ValidatorEnabled"] = true;
				return true;
			}
			return (bool)ViewState["ValidatorEnabled"];
		}
		set
		{
			ViewState["ValidatorEnabled"] = value;
		}
	}

	public bool Enabled
	{
		get
		{
			return Picker.Enabled;
		}
		set
		{
			Picker.Enabled = value;
		}
	}

	public bool PurposeMoveCat
	{
		get
		{
			return Picker.PurposeMoveCat;
		}
		set
		{
			Picker.PurposeMoveCat = value;
		}
	}

	public string InitialSelectedID
	{
		get
		{
			return Picker.InitialSelectedID;
		}
		set
		{
			Picker.InitialSelectedID = value;
		}
	}

	internal Guid[] InitialSelectedIDs
	{
		get
		{
			return Picker.InitialSelectedIDs;
		}
		set
		{
			Picker.InitialSelectedIDs = value;
		}
	}

	public bool ParseUrlForID
	{
		get
		{
			return Picker.ParseUrlForID;
		}
		set
		{
			Picker.ParseUrlForID = value;
		}
	}

	public bool IsValid
	{
		get
		{
			if (ValidatorEnabled)
			{
				return m_fIsValid;
			}
			return true;
		}
		set
		{
			m_fIsValid = value;
		}
	}

	public string ErrorMessage
	{
		get
		{
			return Validator.ErrorMessage;
		}
		set
		{
			Validator.ErrorMessage = value;
		}
	}

	public LocStringId CurrentLocationDescriptionLocId
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return LabelCurLocDesc.LabelTextLocId;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			LabelCurLocDesc.LabelTextLocId = value;
		}
	}

	public LocStringId ErrorMessageLocId
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return Validator.ErrorMessageLocId;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			Validator.ErrorMessageLocId = value;
		}
	}

	public bool MultiSelect
	{
		get
		{
			return Picker.MultiSelect;
		}
		set
		{
			Picker.MultiSelect = value;
		}
	}

	public LocStringId PickerTextLocId
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return Picker.TextLocId;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			Picker.TextLocId = value;
		}
	}

	public LocStringId PickerAccessKeyLocId
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return Picker.AccessKeyLocId;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			Picker.AccessKeyLocId = value;
		}
	}

	public string Mode
	{
		get
		{
			return Picker.Mode;
		}
		set
		{
			Picker.Mode = value;
		}
	}

	public string AnchorID
	{
		get
		{
			return Picker.AnchorID;
		}
		set
		{
			Picker.AnchorID = value;
		}
	}

	public Guid[] SelectedCategories => Picker.SelectedCategories;

	public string[] SelectedCategoryPathes => Picker.SelectedCategoryPathes;

	public bool AutoPostBack
	{
		get
		{
			return Picker.AutoPostBack;
		}
		set
		{
			Picker.AutoPostBack = value;
		}
	}

	public void Validate()
	{
		m_fIsValid = true;
	}

	protected override void Render(HtmlTextWriter writer)
	{
		SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7184), (TextWriter)writer);
	}
}
