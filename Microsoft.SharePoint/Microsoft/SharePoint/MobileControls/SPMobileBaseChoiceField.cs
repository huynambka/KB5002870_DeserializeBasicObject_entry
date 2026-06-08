using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020025EF RID: 9711
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileBaseChoiceField : SPMobileBaseFieldControl
	{
		// Token: 0x170071D0 RID: 29136
		// (get) Token: 0x06017A8F RID: 96911 RVA: 0x008FDEE3 File Offset: 0x008FC0E3
		protected virtual string OptionNumberLimitKey
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x170071D1 RID: 29137
		// (get) Token: 0x06017A90 RID: 96912 RVA: 0x008FDEEA File Offset: 0x008FC0EA
		protected virtual string ValidationControlId
		{
			get
			{
				return this.m_selectionListControl.ID;
			}
		}

		// Token: 0x170071D2 RID: 29138
		// (get) Token: 0x06017A91 RID: 96913 RVA: 0x008FDEF8 File Offset: 0x008FC0F8
		protected virtual RequiredFieldValidator RequiredFieldValidatorControl
		{
			get
			{
				if (base.Required && this.m_RequiredFieldValidatorControl == null)
				{
					this.m_RequiredFieldValidatorControl = new RequiredFieldValidator();
					this.m_RequiredFieldValidatorControl.ControlToValidate = this.ValidationControlId;
					this.m_RequiredFieldValidatorControl.ErrorMessage = SPResource.GetString("MissingRequiredField", new object[0]);
				}
				return this.m_RequiredFieldValidatorControl;
			}
		}

		// Token: 0x06017A92 RID: 96914 RVA: 0x008FDF54 File Offset: 0x008FC154
		protected override BaseValidator[] CreateValidators()
		{
			if (this.Field == null || this.ReadOnly)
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

		// Token: 0x170071D3 RID: 29139
		// (get) Token: 0x06017A93 RID: 96915 RVA: 0x008FE044 File Offset: 0x008FC244
		public int OptionNumberLimit
		{
			get
			{
				string optionNumberLimitKey = this.OptionNumberLimitKey;
				return SPMobileUtility.GetMobileConfigValueAsInt(this.Web, optionNumberLimitKey);
			}
		}

		// Token: 0x170071D4 RID: 29140
		// (get) Token: 0x06017A94 RID: 96916 RVA: 0x008FE064 File Offset: 0x008FC264
		protected virtual string OptionTextLengthLimitKey
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x170071D5 RID: 29141
		// (get) Token: 0x06017A95 RID: 96917 RVA: 0x008FE06C File Offset: 0x008FC26C
		public int OptionTextLengthLimit
		{
			get
			{
				string optionTextLengthLimitKey = this.OptionTextLengthLimitKey;
				return SPMobileUtility.GetMobileConfigValueAsInt(this.Web, optionTextLengthLimitKey);
			}
		}

		// Token: 0x170071D6 RID: 29142
		// (get) Token: 0x06017A96 RID: 96918 RVA: 0x008FE08C File Offset: 0x008FC28C
		protected virtual string DisplaySelectionNumberLimitKey
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x170071D7 RID: 29143
		// (get) Token: 0x06017A97 RID: 96919 RVA: 0x008FE094 File Offset: 0x008FC294
		public int DisplaySelectionNumberLimit
		{
			get
			{
				string displaySelectionNumberLimitKey = this.DisplaySelectionNumberLimitKey;
				return SPMobileUtility.GetMobileConfigValueAsInt(this.Web, displaySelectionNumberLimitKey);
			}
		}

		// Token: 0x170071D8 RID: 29144
		// (get) Token: 0x06017A98 RID: 96920 RVA: 0x008FE0B4 File Offset: 0x008FC2B4
		public override object Value
		{
			get
			{
				object obj = null;
				if (this.SelectionListControl.Selection != null)
				{
					obj = this.SelectionListControl.Selection.Value;
				}
				return obj;
			}
		}

		// Token: 0x06017A99 RID: 96921 RVA: 0x008FE0E4 File Offset: 0x008FC2E4
		protected override MobileControl CreateControlForEdit()
		{
			MobileControl mobileControl = null;
			if (this.Item != null)
			{
				mobileControl = this.CreateControlForNew();
			}
			return mobileControl;
		}

		// Token: 0x170071D9 RID: 29145
		// (get) Token: 0x06017A9A RID: 96922 RVA: 0x008FE104 File Offset: 0x008FC304
		internal virtual SPMobileSafeSelectionList SelectionListControl
		{
			get
			{
				if (this.m_selectionListControl == null)
				{
					this.m_selectionListControl = new SPMobileSafeSelectionList();
					this.m_selectionListControl.BreakAfter = false;
					if (this.IsForm && this.PageType != PAGETYPE.PAGE_DISPLAYFORM)
					{
						this.m_selectionListControl.ID = this.Field.InternalName + "_SelectionList";
					}
				}
				return this.m_selectionListControl;
			}
		}

		// Token: 0x170071DA RID: 29146
		// (get) Token: 0x06017A9B RID: 96923 RVA: 0x008FE167 File Offset: 0x008FC367
		internal override bool IsViewFilterField
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0400F294 RID: 62100
		private RequiredFieldValidator m_RequiredFieldValidatorControl;

		// Token: 0x0400F295 RID: 62101
		private SPMobileSafeSelectionList m_selectionListControl;
	}
}
