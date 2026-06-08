using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002549 RID: 9545
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileBaseChoiceField : SPMobileBaseFieldControl
	{
		// Token: 0x17007018 RID: 28696
		// (get) Token: 0x060176A9 RID: 95913 RVA: 0x008EE97B File Offset: 0x008ECB7B
		protected virtual string OptionNumberLimitKey
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17007019 RID: 28697
		// (get) Token: 0x060176AA RID: 95914 RVA: 0x008EE982 File Offset: 0x008ECB82
		protected virtual string ValidationControlId
		{
			get
			{
				return this.m_selectionListControl.ID;
			}
		}

		// Token: 0x1700701A RID: 28698
		// (get) Token: 0x060176AB RID: 95915 RVA: 0x008EE990 File Offset: 0x008ECB90
		protected virtual RequiredFieldValidator RequiredFieldValidatorControl
		{
			get
			{
				if (base.Required && this.m_RequiredFieldValidatorControl == null)
				{
					this.m_RequiredFieldValidatorControl = new RequiredFieldValidator();
					this.m_RequiredFieldValidatorControl.ControlToValidate = this.ValidationControlId;
					this.m_RequiredFieldValidatorControl.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "MissingRequiredField", new object[0]);
					this.m_RequiredFieldValidatorControl.CssClass = "mb-form-required-validate";
					this.m_RequiredFieldValidatorControl.Attributes.Add("style", "font-size:12px; color:red;");
					this.m_RequiredFieldValidatorControl.Display = ValidatorDisplay.Dynamic;
				}
				return this.m_RequiredFieldValidatorControl;
			}
		}

		// Token: 0x060176AC RID: 95916 RVA: 0x008EEA28 File Offset: 0x008ECC28
		protected override BaseValidator[] CreateValidators()
		{
			if (this.Field == null || this.SPReadOnly || this.SelectType == SPMobileBaseChoiceField.ListSelectType.CheckBox)
			{
				return null;
			}
			ArrayList arrayList = new ArrayList();
			if (this.RequiredFieldValidatorControl != null)
			{
				arrayList.Add(this.RequiredFieldValidatorControl);
			}
			if (base.ListDataValidatorControl != null)
			{
				base.ListDataValidatorControl.ControlToValidate = this.ValidationControlId;
				arrayList.Add(base.ListDataValidatorControl);
			}
			if (base.UniqueFieldValidatorControl != null)
			{
				base.UniqueFieldValidatorControl.ControlToValidate = this.ValidationControlId;
				arrayList.Add(base.UniqueFieldValidatorControl);
			}
			BaseValidator[] array = null;
			if (arrayList.Count > 0)
			{
				array = new BaseValidator[arrayList.Count];
			}
			int num = 0;
			foreach (object obj in arrayList)
			{
				BaseValidator baseValidator = (BaseValidator)obj;
				array[num++] = baseValidator;
			}
			return array;
		}

		// Token: 0x1700701B RID: 28699
		// (get) Token: 0x060176AD RID: 95917 RVA: 0x008EEB20 File Offset: 0x008ECD20
		public int OptionNumberLimit
		{
			get
			{
				string optionNumberLimitKey = this.OptionNumberLimitKey;
				return SPMobileUtility.GetMobileConfigValueAsInt(this.Web, optionNumberLimitKey);
			}
		}

		// Token: 0x1700701C RID: 28700
		// (get) Token: 0x060176AE RID: 95918 RVA: 0x008EEB40 File Offset: 0x008ECD40
		protected virtual string OptionTextLengthLimitKey
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x1700701D RID: 28701
		// (get) Token: 0x060176AF RID: 95919 RVA: 0x008EEB48 File Offset: 0x008ECD48
		public int OptionTextLengthLimit
		{
			get
			{
				string optionTextLengthLimitKey = this.OptionTextLengthLimitKey;
				return SPMobileUtility.GetMobileConfigValueAsInt(this.Web, optionTextLengthLimitKey);
			}
		}

		// Token: 0x1700701E RID: 28702
		// (get) Token: 0x060176B0 RID: 95920 RVA: 0x008EEB68 File Offset: 0x008ECD68
		protected virtual string DisplaySelectionNumberLimitKey
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x1700701F RID: 28703
		// (get) Token: 0x060176B1 RID: 95921 RVA: 0x008EEB70 File Offset: 0x008ECD70
		public int DisplaySelectionNumberLimit
		{
			get
			{
				string displaySelectionNumberLimitKey = this.DisplaySelectionNumberLimitKey;
				return SPMobileUtility.GetMobileConfigValueAsInt(this.Web, displaySelectionNumberLimitKey);
			}
		}

		// Token: 0x17007020 RID: 28704
		// (get) Token: 0x060176B2 RID: 95922 RVA: 0x008EEB90 File Offset: 0x008ECD90
		public override object Value
		{
			get
			{
				object obj = null;
				if (this.SelectionListControl.SelectedItem != null)
				{
					obj = this.SelectionListControl.SelectedItem.Value;
				}
				return obj;
			}
		}

		// Token: 0x17007021 RID: 28705
		// (get) Token: 0x060176B3 RID: 95923 RVA: 0x008EEBBE File Offset: 0x008ECDBE
		// (set) Token: 0x060176B4 RID: 95924 RVA: 0x008EEBC6 File Offset: 0x008ECDC6
		protected SPMobileBaseChoiceField.ListSelectType SelectType
		{
			get
			{
				return this.m_ListType;
			}
			set
			{
				this.m_ListType = value;
			}
		}

		// Token: 0x060176B5 RID: 95925 RVA: 0x008EEBD0 File Offset: 0x008ECDD0
		protected override Control CreateControlForEdit()
		{
			Control control = null;
			if (this.Item != null)
			{
				control = this.CreateControlForNew();
			}
			return control;
		}

		// Token: 0x17007022 RID: 28706
		// (get) Token: 0x060176B6 RID: 95926 RVA: 0x008EEBF0 File Offset: 0x008ECDF0
		internal virtual ListControl SelectionListControl
		{
			get
			{
				if (this.m_selectionListControl == null)
				{
					switch (this.SelectType)
					{
					case SPMobileBaseChoiceField.ListSelectType.CheckBox:
						this.m_selectionListControl = new SPMobileSelectionList();
						break;
					case SPMobileBaseChoiceField.ListSelectType.DropDown:
						this.m_selectionListControl = new SPMobileDropDownList();
						break;
					case SPMobileBaseChoiceField.ListSelectType.ListBox:
						this.m_selectionListControl = new ListBox();
						break;
					}
					if (this.IsForm && this.PageType != PAGETYPE.PAGE_DISPLAYFORM)
					{
						this.m_selectionListControl.ID = this.Field.InternalName + "_SelectionList";
					}
					this.m_selectionListControl.CssClass = "mb-field";
				}
				return this.m_selectionListControl;
			}
		}

		// Token: 0x17007023 RID: 28707
		// (get) Token: 0x060176B7 RID: 95927 RVA: 0x008EEC8F File Offset: 0x008ECE8F
		internal override bool IsViewFilterField
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0400F1AD RID: 61869
		private RequiredFieldValidator m_RequiredFieldValidatorControl;

		// Token: 0x0400F1AE RID: 61870
		private SPMobileBaseChoiceField.ListSelectType m_ListType = SPMobileBaseChoiceField.ListSelectType.NotSet;

		// Token: 0x0400F1AF RID: 61871
		private ListControl m_selectionListControl;

		// Token: 0x0200254A RID: 9546
		protected enum ListSelectType
		{
			// Token: 0x0400F1B1 RID: 61873
			NotSet = -1,
			// Token: 0x0400F1B2 RID: 61874
			CheckBox,
			// Token: 0x0400F1B3 RID: 61875
			DropDown,
			// Token: 0x0400F1B4 RID: 61876
			ListBox
		}
	}
}
