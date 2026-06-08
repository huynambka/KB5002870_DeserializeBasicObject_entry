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

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020025E6 RID: 9702
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileBaseFieldControl : SPMobileFieldMetaData
	{
		// Token: 0x170071A6 RID: 29094
		// (get) Token: 0x06017A32 RID: 96818 RVA: 0x008FC6A9 File Offset: 0x008FA8A9
		public override string ID
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.InternalName;
			}
		}

		// Token: 0x06017A33 RID: 96819 RVA: 0x008FC6B4 File Offset: 0x008FA8B4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (this.PageType == PAGETYPE.PAGE_EDITFORM && this.ListItem != null)
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				string text = "_ListSchemaVersion_" + this.List.ID.ToString("B");
				string text2 = this.List.Version.ToString(invariantCulture);
				if (!this.Page.IsPostBack)
				{
					base.MobilePage.HiddenVariables[text] = text2;
					return;
				}
				object obj = base.MobilePage.HiddenVariables[text];
				string text3 = Convert.ToString(obj, invariantCulture);
				if (string.IsNullOrEmpty(text3))
				{
					base.MobilePage.HiddenVariables[text] = text2;
					return;
				}
				if (!text3.Equals(text2))
				{
					throw new SPException(SPResource.GetString("ListSchemaChangedDuringOperation", new object[0]));
				}
			}
		}

		// Token: 0x06017A34 RID: 96820 RVA: 0x008FC798 File Offset: 0x008FA998
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.IsForm && this.PageType != PAGETYPE.PAGE_DISPLAYFORM)
			{
				ICollection<SPListDataValidationException.SPFailure> fieldValidationFailures = this.SharePointContext.FormContext.FieldValidationFailures;
				if (fieldValidationFailures != null)
				{
					foreach (SPListDataValidationException.SPFailure spfailure in fieldValidationFailures)
					{
						if (string.CompareOrdinal(this.InternalName, spfailure.Name) == 0)
						{
							this.ListDataValidatorControl.ErrorMessage = spfailure.Message;
							this.ListDataValidatorControl.IsValid = false;
							break;
						}
					}
				}
				IList<Guid> uniqueFieldsWithDuplicateValues = this.SharePointContext.FormContext.UniqueFieldsWithDuplicateValues;
				if (uniqueFieldsWithDuplicateValues != null && uniqueFieldsWithDuplicateValues.Count > 0)
				{
					foreach (Guid guid in uniqueFieldsWithDuplicateValues)
					{
						if (guid == this.Field.Id)
						{
							this.UniqueFieldValidatorControl.IsValid = false;
						}
					}
				}
			}
		}

		// Token: 0x170071A7 RID: 29095
		// (get) Token: 0x06017A35 RID: 96821 RVA: 0x008FC8B4 File Offset: 0x008FAAB4
		protected CustomValidator ListDataValidatorControl
		{
			get
			{
				if (this.m_listDataValidatorControl == null)
				{
					this.m_listDataValidatorControl = new CustomValidator
					{
						BreakAfter = false
					};
				}
				return this.m_listDataValidatorControl;
			}
		}

		// Token: 0x170071A8 RID: 29096
		// (get) Token: 0x06017A36 RID: 96822 RVA: 0x008FC8E4 File Offset: 0x008FAAE4
		protected CustomValidator UniqueFieldValidatorControl
		{
			get
			{
				if (this.m_uniqueFieldValidatorControl == null)
				{
					this.m_uniqueFieldValidatorControl = new CustomValidator
					{
						ErrorMessage = SPResource.GetString("HasDuplicatesFormErrorMessage", new object[0]),
						BreakAfter = false
					};
				}
				return this.m_uniqueFieldValidatorControl;
			}
		}

		// Token: 0x170071A9 RID: 29097
		// (get) Token: 0x06017A37 RID: 96823 RVA: 0x008FC92C File Offset: 0x008FAB2C
		// (set) Token: 0x06017A38 RID: 96824 RVA: 0x008FC99A File Offset: 0x008FAB9A
		public virtual object ItemFieldValue
		{
			get
			{
				if (this.Field == null)
				{
					return null;
				}
				object obj;
				if (this.ControlMode == SPControlMode.New)
				{
					obj = this.Field.DefaultValueTyped;
				}
				else if (this.Item != null)
				{
					obj = this.Item[this.InternalName];
				}
				else
				{
					obj = null;
				}
				if (obj != null && obj is string && string.IsNullOrEmpty(Convert.ToString(obj, CultureInfo.InvariantCulture)))
				{
					obj = null;
				}
				return obj;
			}
			set
			{
				if (this.Item != null)
				{
					this.Item[this.InternalName] = value;
				}
			}
		}

		// Token: 0x170071AA RID: 29098
		// (get) Token: 0x06017A39 RID: 96825 RVA: 0x008FC9B6 File Offset: 0x008FABB6
		// (set) Token: 0x06017A3A RID: 96826 RVA: 0x008FC9BE File Offset: 0x008FABBE
		public virtual object Value
		{
			get
			{
				return this.ItemFieldValue;
			}
			set
			{
			}
		}

		// Token: 0x170071AB RID: 29099
		// (get) Token: 0x06017A3B RID: 96827 RVA: 0x008FC9C0 File Offset: 0x008FABC0
		public virtual object PostValue
		{
			get
			{
				return this.Value;
			}
		}

		// Token: 0x170071AC RID: 29100
		// (get) Token: 0x06017A3C RID: 96828 RVA: 0x008FC9C8 File Offset: 0x008FABC8
		// (set) Token: 0x06017A3D RID: 96829 RVA: 0x008FC9D0 File Offset: 0x008FABD0
		public virtual string FieldValueSeparator
		{
			get
			{
				return this.m_FieldValueSeparator;
			}
			set
			{
				this.m_FieldValueSeparator = value;
			}
		}

		// Token: 0x170071AD RID: 29101
		// (get) Token: 0x06017A3E RID: 96830 RVA: 0x008FC9D9 File Offset: 0x008FABD9
		protected virtual string TextLengthLimitKeyForView
		{
			get
			{
				if (this.PageType == PAGETYPE.PAGE_VIEW)
				{
					return "mobile_fieldtextlimitforview";
				}
				return base.TextLengthLimitKey;
			}
		}

		// Token: 0x170071AE RID: 29102
		// (get) Token: 0x06017A3F RID: 96831 RVA: 0x008FC9F0 File Offset: 0x008FABF0
		public override int TextLengthLimit
		{
			get
			{
				if (this.PageType == PAGETYPE.PAGE_VIEW)
				{
					return SPMobileUtility.GetMobileConfigValueAsInt(this.Web, this.TextLengthLimitKeyForView);
				}
				return base.TextLengthLimit;
			}
		}

		// Token: 0x170071AF RID: 29103
		// (get) Token: 0x06017A40 RID: 96832 RVA: 0x008FCA14 File Offset: 0x008FAC14
		protected override bool IsEllipsisRenderingText
		{
			get
			{
				string text = string.Empty;
				try
				{
					text = this.Field.GetFieldValueAsText(this.ItemFieldValue);
				}
				catch (ArgumentException)
				{
				}
				return !string.IsNullOrEmpty(text) && this.TextLengthLimit > 0 && text.Length > this.TextLengthLimit;
			}
		}

		// Token: 0x170071B0 RID: 29104
		// (get) Token: 0x06017A41 RID: 96833 RVA: 0x008FCA74 File Offset: 0x008FAC74
		public virtual bool ReadOnly
		{
			get
			{
				return this.NeedEllipsisRendering;
			}
		}

		// Token: 0x170071B1 RID: 29105
		// (get) Token: 0x06017A42 RID: 96834 RVA: 0x008FCA7C File Offset: 0x008FAC7C
		// (set) Token: 0x06017A43 RID: 96835 RVA: 0x008FCA9A File Offset: 0x008FAC9A
		public override bool BreakAfter
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (!this.m_BreakAfterInitialized)
				{
					this.m_BreakAfter = false;
					this.m_BreakAfterInitialized = true;
				}
				return this.m_BreakAfter;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				this.m_BreakAfterInitialized = true;
				this.m_BreakAfter = value;
			}
		}

		// Token: 0x06017A44 RID: 96836 RVA: 0x008FCAAA File Offset: 0x008FACAA
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (this.Field != null && this.IsForm)
			{
				this.RegisterFieldControl();
			}
		}

		// Token: 0x06017A45 RID: 96837 RVA: 0x008FCAC9 File Offset: 0x008FACC9
		protected virtual void RegisterFieldControl()
		{
			this.FieldControlCollection.Add(this);
		}

		// Token: 0x06017A46 RID: 96838 RVA: 0x008FCAD8 File Offset: 0x008FACD8
		public virtual bool TrySaveFieldValue()
		{
			if (this.ListItem != null && !this.ReadOnly)
			{
				this.ListItem[this.InternalName] = this.PostValue;
				return true;
			}
			return false;
		}

		// Token: 0x06017A47 RID: 96839 RVA: 0x008FCB04 File Offset: 0x008FAD04
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			MobileControl mobileControl = null;
			switch (this.ControlMode)
			{
			case SPControlMode.Display:
				if (!this.IsView)
				{
					mobileControl = this.CreateControlForDisplay();
				}
				else
				{
					switch (SPMobileUtility.GetViewMode())
					{
					case SPMobilePageViewMode.Simple:
						mobileControl = this.CreateControlForSimpleView();
						break;
					case SPMobilePageViewMode.Detail:
						mobileControl = this.CreateControlForView();
						break;
					case SPMobilePageViewMode.Thumbnail:
						mobileControl = this.CreateControlForThumbnailView();
						break;
					}
				}
				break;
			case SPControlMode.Edit:
				mobileControl = this.CreateControlForEdit();
				break;
			case SPControlMode.New:
				mobileControl = this.CreateControlForNew();
				break;
			default:
				mobileControl = this.CreateControlForDisplay();
				break;
			}
			if (mobileControl != null)
			{
				mobileControl.BreakAfter = this.BreakAfter;
				this.Controls.Add(mobileControl);
			}
			BaseValidator[] array = null;
			if (this.ControlMode == SPControlMode.New || this.ControlMode == SPControlMode.Edit)
			{
				array = this.CreateValidators();
			}
			if (array != null && array.Length > 0)
			{
				foreach (BaseValidator baseValidator in array)
				{
					if (baseValidator != null)
					{
						this.Controls.Add(baseValidator);
					}
				}
			}
		}

		// Token: 0x06017A48 RID: 96840 RVA: 0x008FCC06 File Offset: 0x008FAE06
		protected virtual MobileControl CreateControlForNew()
		{
			return this.CreateControlForDisplay();
		}

		// Token: 0x06017A49 RID: 96841 RVA: 0x008FCC0E File Offset: 0x008FAE0E
		protected virtual MobileControl CreateControlForEdit()
		{
			return this.CreateControlForDisplay();
		}

		// Token: 0x06017A4A RID: 96842 RVA: 0x008FCC16 File Offset: 0x008FAE16
		protected virtual MobileControl CreateControlForDisplay()
		{
			return this.CreateControlForView();
		}

		// Token: 0x06017A4B RID: 96843 RVA: 0x008FCC20 File Offset: 0x008FAE20
		protected virtual MobileControl CreateControlForSimpleView()
		{
			if (this.Field == null)
			{
				return null;
			}
			string text = this.Field.GetFieldValueAsText(this.ItemFieldValue);
			if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text.Trim()))
			{
				text = SPResource.GetString("MobileListItemNoTitle", new object[0]);
			}
			else if (this.NeedEllipsisRendering)
			{
				text = this.GetEllipsisString(text);
			}
			string dispFormUrl = SPMobileUtility.GetDispFormUrl(this.View, this.Item, this.SharePointContext);
			this.LinkControl.Text = text;
			this.LinkControl.NavigateUrl = SPMobileUtility.TryAppendFilterQueryStringsFromCurrentUrl(dispFormUrl);
			return this.LinkControl;
		}

		// Token: 0x06017A4C RID: 96844 RVA: 0x008FCCBC File Offset: 0x008FAEBC
		protected virtual MobileControl CreateControlForThumbnailView()
		{
			string thumbnailUrl = SPMobileUtility.GetThumbnailUrl(this.ListItem);
			if (!string.IsNullOrEmpty(thumbnailUrl))
			{
				string absoluteFileUrl = SPMobileUtility.GetAbsoluteFileUrl(this.ListItem.File, this.Web);
				return new Image
				{
					AlternateText = this.ListItem.File.Name,
					ImageUrl = thumbnailUrl,
					NavigateUrl = absoluteFileUrl
				};
			}
			return null;
		}

		// Token: 0x06017A4D RID: 96845 RVA: 0x008FCD24 File Offset: 0x008FAF24
		protected virtual MobileControl CreateControlForView()
		{
			MobileControl mobileControl = null;
			if (this.Item != null && this.Field != null)
			{
				if (this.NeedLinkRendering())
				{
					mobileControl = this.CreateControlAsLink();
				}
				else
				{
					mobileControl = this.CreateControlAsLabel();
				}
			}
			return mobileControl;
		}

		// Token: 0x06017A4E RID: 96846 RVA: 0x008FCD5C File Offset: 0x008FAF5C
		protected virtual MobileControl CreateControlAsLabel()
		{
			string text = this.Field.GetFieldValueAsText(this.ItemFieldValue);
			if (this.NeedEllipsisRendering)
			{
				text = this.GetEllipsisString(text);
			}
			this.LabelControl.Text = text;
			return this.LabelControl;
		}

		// Token: 0x06017A4F RID: 96847 RVA: 0x008FCDA0 File Offset: 0x008FAFA0
		protected virtual MobileControl CreateControlAsLink()
		{
			string text = this.Field.GetFieldValueAsText(this.ItemFieldValue);
			if (this.NeedEllipsisRendering)
			{
				text = this.GetEllipsisString(text);
			}
			this.LinkControl.Text = (string.IsNullOrEmpty(text) ? SPResource.GetString("NoTitle", new object[0]) : text);
			this.LinkControl.NavigateUrl = SPMobileUtility.GetDispFormUrl(this.View, this.Item, this.SharePointContext);
			return this.LinkControl;
		}

		// Token: 0x06017A50 RID: 96848 RVA: 0x008FCE1D File Offset: 0x008FB01D
		protected virtual BaseValidator[] CreateValidators()
		{
			return null;
		}

		// Token: 0x06017A51 RID: 96849 RVA: 0x008FCE20 File Offset: 0x008FB020
		protected virtual bool NeedLinkRendering()
		{
			return false;
		}

		// Token: 0x170071B2 RID: 29106
		// (get) Token: 0x06017A52 RID: 96850 RVA: 0x008FCE24 File Offset: 0x008FB024
		protected virtual Label LabelControl
		{
			get
			{
				if (this.m_LabelControl == null)
				{
					this.m_LabelControl = new SPMobileLabel();
					this.m_LabelControl.Direction = SPMobileUtility.GetFieldDirection(this.List, this.Field);
					if (this.IsForm && this.PageType != PAGETYPE.PAGE_DISPLAYFORM)
					{
						this.m_LabelControl.ID = this.Field.InternalName + "_Label";
					}
				}
				return this.m_LabelControl;
			}
		}

		// Token: 0x170071B3 RID: 29107
		// (get) Token: 0x06017A53 RID: 96851 RVA: 0x008FCE97 File Offset: 0x008FB097
		protected virtual Link LinkControl
		{
			get
			{
				if (this.m_LinkControl == null)
				{
					this.m_LinkControl = new SPMobileLink();
					this.m_LinkControl.Direction = SPMobileUtility.GetFieldDirection(this.List, this.Field);
				}
				return this.m_LinkControl;
			}
		}

		// Token: 0x06017A54 RID: 96852 RVA: 0x008FCED0 File Offset: 0x008FB0D0
		internal MobileControl TryCreateMailToOrPhoneCallLink(string fieldValue)
		{
			if (!string.IsNullOrEmpty(fieldValue))
			{
				PhoneCall phoneCall = (this.EnablePhoneCallLink ? (SPMobileUtility.CreatePhoneCallControl(fieldValue, this.TextLengthLimit) as PhoneCall) : null);
				if (phoneCall != null)
				{
					phoneCall.BreakAfter = this.BreakAfter;
					return phoneCall;
				}
				MobileCapabilities mobileCapabilities = (MobileCapabilities)base.MobilePage.Request.Browser;
				SPMobileLink spmobileLink = SPMobileUtility.CreateMailToControl(fieldValue, mobileCapabilities) as SPMobileLink;
				if (spmobileLink != null)
				{
					spmobileLink.BreakAfter = this.BreakAfter;
					return spmobileLink;
				}
			}
			return null;
		}

		// Token: 0x170071B4 RID: 29108
		// (get) Token: 0x06017A55 RID: 96853 RVA: 0x008FCF48 File Offset: 0x008FB148
		internal virtual bool EnablePhoneCallLink
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170071B5 RID: 29109
		// (get) Token: 0x06017A56 RID: 96854 RVA: 0x008FCF4B File Offset: 0x008FB14B
		internal virtual bool IsViewFilterField
		{
			get
			{
				return this.Field.IsOperationSupported(SPDataCompOp.Contains);
			}
		}

		// Token: 0x0400F286 RID: 62086
		private CustomValidator m_listDataValidatorControl;

		// Token: 0x0400F287 RID: 62087
		private CustomValidator m_uniqueFieldValidatorControl;

		// Token: 0x0400F288 RID: 62088
		private string m_FieldValueSeparator = "; ";

		// Token: 0x0400F289 RID: 62089
		private bool m_BreakAfterInitialized;

		// Token: 0x0400F28A RID: 62090
		private bool m_BreakAfter;

		// Token: 0x0400F28B RID: 62091
		private SPMobileLabel m_LabelControl;

		// Token: 0x0400F28C RID: 62092
		private SPMobileLink m_LinkControl;
	}
}
