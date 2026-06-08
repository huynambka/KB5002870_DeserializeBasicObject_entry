using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002530 RID: 9520
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileBaseFieldControl : SPMobileFieldMetaData
	{
		// Token: 0x17006FDA RID: 28634
		// (get) Token: 0x06017610 RID: 95760 RVA: 0x008EC442 File Offset: 0x008EA642
		public override string ID
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.InternalName;
			}
		}

		// Token: 0x06017611 RID: 95761 RVA: 0x008EC44A File Offset: 0x008EA64A
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
		}

		// Token: 0x06017612 RID: 95762 RVA: 0x008EC454 File Offset: 0x008EA654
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

		// Token: 0x17006FDB RID: 28635
		// (get) Token: 0x06017613 RID: 95763 RVA: 0x008EC570 File Offset: 0x008EA770
		protected CustomValidator ListDataValidatorControl
		{
			get
			{
				if (this.m_listDataValidatorControl == null)
				{
					this.m_listDataValidatorControl = new CustomValidator
					{
						CssClass = "mb-form-field-validate"
					};
					this.m_listDataValidatorControl.Attributes.Add("style", "font-size:12px; color:red;");
					this.m_listDataValidatorControl.Display = ValidatorDisplay.Dynamic;
				}
				return this.m_listDataValidatorControl;
			}
		}

		// Token: 0x17006FDC RID: 28636
		// (get) Token: 0x06017614 RID: 95764 RVA: 0x008EC5CC File Offset: 0x008EA7CC
		protected CustomValidator UniqueFieldValidatorControl
		{
			get
			{
				if (this.m_uniqueFieldValidatorControl == null)
				{
					this.m_uniqueFieldValidatorControl = new CustomValidator
					{
						ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "HasDuplicatesFormErrorMessage", new object[0]),
						CssClass = "mb-form-unique-validate"
					};
					this.m_uniqueFieldValidatorControl.Attributes.Add("style", "font-size:12px; color:red;");
					this.m_uniqueFieldValidatorControl.Display = ValidatorDisplay.Dynamic;
				}
				return this.m_uniqueFieldValidatorControl;
			}
		}

		// Token: 0x17006FDD RID: 28637
		// (get) Token: 0x06017615 RID: 95765 RVA: 0x008EC640 File Offset: 0x008EA840
		// (set) Token: 0x06017616 RID: 95766 RVA: 0x008EC6AE File Offset: 0x008EA8AE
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

		// Token: 0x17006FDE RID: 28638
		// (get) Token: 0x06017617 RID: 95767 RVA: 0x008EC6CA File Offset: 0x008EA8CA
		// (set) Token: 0x06017618 RID: 95768 RVA: 0x008EC6D2 File Offset: 0x008EA8D2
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

		// Token: 0x17006FDF RID: 28639
		// (get) Token: 0x06017619 RID: 95769 RVA: 0x008EC6D4 File Offset: 0x008EA8D4
		public virtual object PostValue
		{
			get
			{
				return this.Value;
			}
		}

		// Token: 0x17006FE0 RID: 28640
		// (get) Token: 0x0601761A RID: 95770 RVA: 0x008EC6DC File Offset: 0x008EA8DC
		// (set) Token: 0x0601761B RID: 95771 RVA: 0x008EC6E4 File Offset: 0x008EA8E4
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

		// Token: 0x17006FE1 RID: 28641
		// (get) Token: 0x0601761C RID: 95772 RVA: 0x008EC6ED File Offset: 0x008EA8ED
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

		// Token: 0x17006FE2 RID: 28642
		// (get) Token: 0x0601761D RID: 95773 RVA: 0x008EC704 File Offset: 0x008EA904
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

		// Token: 0x17006FE3 RID: 28643
		// (get) Token: 0x0601761E RID: 95774 RVA: 0x008EC728 File Offset: 0x008EA928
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

		// Token: 0x17006FE4 RID: 28644
		// (get) Token: 0x0601761F RID: 95775 RVA: 0x008EC788 File Offset: 0x008EA988
		public virtual bool SPReadOnly
		{
			get
			{
				return this.NeedEllipsisRendering;
			}
		}

		// Token: 0x17006FE5 RID: 28645
		// (get) Token: 0x06017620 RID: 95776 RVA: 0x008EC790 File Offset: 0x008EA990
		// (set) Token: 0x06017621 RID: 95777 RVA: 0x008EC7AE File Offset: 0x008EA9AE
		public override bool BreakAfter
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (!this.m_BreakAfterInitialized)
				{
					this.m_BreakAfter = true;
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

		// Token: 0x06017622 RID: 95778 RVA: 0x008EC7BE File Offset: 0x008EA9BE
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (this.Field != null && this.IsForm)
			{
				this.RegisterFieldControl();
			}
		}

		// Token: 0x06017623 RID: 95779 RVA: 0x008EC7DD File Offset: 0x008EA9DD
		protected virtual void RegisterFieldControl()
		{
			this.FieldControlCollection.Add(this);
		}

		// Token: 0x06017624 RID: 95780 RVA: 0x008EC7EC File Offset: 0x008EA9EC
		public virtual bool TrySaveFieldValue()
		{
			if (this.ListItem != null && !this.SPReadOnly)
			{
				this.ListItem[this.InternalName] = this.PostValue;
				return true;
			}
			return false;
		}

		// Token: 0x06017625 RID: 95781 RVA: 0x008EC818 File Offset: 0x008EAA18
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			Control control = null;
			switch (this.ControlMode)
			{
			case SPControlMode.Display:
				if (!this.IsView)
				{
					control = this.CreateControlForDisplay();
				}
				else
				{
					switch (SPMobileUtility.GetViewMode())
					{
					case SPMobilePageViewMode.Simple:
						control = this.CreateControlForSimpleView();
						break;
					case SPMobilePageViewMode.Detail:
						control = this.CreateControlForView();
						break;
					case SPMobilePageViewMode.Thumbnail:
						control = this.CreateControlForThumbnailView();
						break;
					}
				}
				break;
			case SPControlMode.Edit:
				control = this.CreateControlForEdit();
				break;
			case SPControlMode.New:
				control = this.CreateControlForNew();
				break;
			default:
				control = this.CreateControlForDisplay();
				break;
			}
			if (control != null)
			{
				this.Controls.Add(control);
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
		}

		// Token: 0x06017626 RID: 95782 RVA: 0x008EC90E File Offset: 0x008EAB0E
		protected virtual Control CreateControlForNew()
		{
			return this.CreateControlForDisplay();
		}

		// Token: 0x06017627 RID: 95783 RVA: 0x008EC916 File Offset: 0x008EAB16
		protected virtual Control CreateControlForEdit()
		{
			return this.CreateControlForDisplay();
		}

		// Token: 0x06017628 RID: 95784 RVA: 0x008EC91E File Offset: 0x008EAB1E
		protected virtual Control CreateControlForDisplay()
		{
			return this.CreateControlForView();
		}

		// Token: 0x06017629 RID: 95785 RVA: 0x008EC928 File Offset: 0x008EAB28
		protected virtual Control CreateControlForSimpleView()
		{
			if (this.Field == null)
			{
				return null;
			}
			if (this.InternalName.Equals("LinkTitle") || this.InternalName.Equals("LinkTitleNoMenu") || this.InternalName.Equals("Title"))
			{
				this.LinkControl.ID = "Field_Name_" + this.InternalName + this.UniqueID.ToString(CultureInfo.InvariantCulture);
			}
			else
			{
				this.LinkControl.ID = "Field_" + this.InternalName + "_" + this.UniqueID.ToString(CultureInfo.InvariantCulture);
			}
			string text = this.Field.GetFieldValueAsText(this.ItemFieldValue);
			if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text.Trim()))
			{
				text = SPResource.GetString(CultureInfo.CurrentCulture, "MobileListItemNoTitle", new object[0]);
			}
			else if (this.NeedEllipsisRendering)
			{
				text = this.GetEllipsisString(text);
			}
			string dispFormUrl = SPMobileUtility.GetDispFormUrl(this.View, this.Item, this.SharePointContext);
			this.LinkControl.Text = text;
			this.LinkControl.NavigateUrl = dispFormUrl;
			return this.LinkControl;
		}

		// Token: 0x0601762A RID: 95786 RVA: 0x008ECA58 File Offset: 0x008EAC58
		protected virtual Control CreateControlForThumbnailView()
		{
			string thumbnailUrl = SPMobileUtility.GetThumbnailUrl(this.ListItem);
			if (!string.IsNullOrEmpty(thumbnailUrl))
			{
				string absoluteFileUrl = SPMobileUtility.GetAbsoluteFileUrl(this.ListItem.File, this.Web);
				return new Microsoft.SharePoint.Mobile.Controls.Image
				{
					AlternateText = this.ListItem.File.Name,
					BorderStyle = BorderStyle.None,
					ImageUrl = thumbnailUrl,
					NavigateUrl = absoluteFileUrl,
					Width = 145
				};
			}
			if (this.ListItem.Folder != null)
			{
				return new Microsoft.SharePoint.Mobile.Controls.Image
				{
					AlternateText = this.ListItem.Folder.Name,
					BorderStyle = BorderStyle.None,
					ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/256_folder.png",
					NavigateUrl = SPMobileUtility.AppendViewModeQueryString(this.Web.Url + this.ListItem.Folder.ServerRelativeUrl, SPMobilePageViewMode.Thumbnail),
					Width = 145
				};
			}
			return null;
		}

		// Token: 0x0601762B RID: 95787 RVA: 0x008ECB5C File Offset: 0x008EAD5C
		protected virtual Control CreateControlForView()
		{
			Control control = null;
			if (this.Item != null && this.Field != null)
			{
				if (this.NeedLinkRendering())
				{
					control = this.CreateControlAsLink();
				}
				else
				{
					control = this.CreateControlAsLabel();
				}
			}
			return control;
		}

		// Token: 0x0601762C RID: 95788 RVA: 0x008ECB94 File Offset: 0x008EAD94
		protected virtual Microsoft.SharePoint.Mobile.Controls.Label CreateControlAsLabel()
		{
			string text = this.Field.GetFieldValueAsText(this.ItemFieldValue);
			if (this.NeedEllipsisRendering)
			{
				text = this.GetEllipsisString(text);
			}
			this.LabelControl.Text = text;
			this.LabelControl.ID = "Field_" + this.InternalName + "_" + this.UniqueID.ToString(CultureInfo.InvariantCulture);
			return this.LabelControl;
		}

		// Token: 0x0601762D RID: 95789 RVA: 0x008ECC08 File Offset: 0x008EAE08
		protected virtual Control CreateControlAsLink()
		{
			string text = this.Field.GetFieldValueAsText(this.ItemFieldValue);
			if (this.NeedEllipsisRendering)
			{
				text = this.GetEllipsisString(text);
			}
			this.LinkControl.Text = (string.IsNullOrEmpty(text) ? SPResource.GetString(CultureInfo.CurrentUICulture, "NoTitle", new object[0]) : text);
			this.LinkControl.NavigateUrl = SPMobileUtility.GetDispFormUrl(this.View, this.Item, this.SharePointContext);
			return this.LinkControl;
		}

		// Token: 0x0601762E RID: 95790 RVA: 0x008ECC8A File Offset: 0x008EAE8A
		protected virtual BaseValidator[] CreateValidators()
		{
			return null;
		}

		// Token: 0x0601762F RID: 95791 RVA: 0x008ECC8D File Offset: 0x008EAE8D
		protected virtual bool NeedLinkRendering()
		{
			return false;
		}

		// Token: 0x17006FE6 RID: 28646
		// (get) Token: 0x06017630 RID: 95792 RVA: 0x008ECC90 File Offset: 0x008EAE90
		protected virtual Microsoft.SharePoint.Mobile.Controls.Label LabelControl
		{
			get
			{
				if (this.m_LabelControl == null)
				{
					this.m_LabelControl = new SPMobileLabel();
					this.m_LabelControl.BreakAfter = this.BreakAfter;
					this.m_LabelControl.Direction = (SPMobileTextDirection)SPMobileUtility.GetFieldDirection(this.List, this.Field);
					if (this.IsForm && this.PageType != PAGETYPE.PAGE_DISPLAYFORM)
					{
						this.m_LabelControl.ID = this.Field.InternalName + "_Label";
					}
				}
				return this.m_LabelControl;
			}
		}

		// Token: 0x17006FE7 RID: 28647
		// (get) Token: 0x06017631 RID: 95793 RVA: 0x008ECD14 File Offset: 0x008EAF14
		protected virtual SPMobileStripLink LinkControl
		{
			get
			{
				if (this.m_LinkControl == null)
				{
					this.m_LinkControl = new SPMobileStripLink();
				}
				return this.m_LinkControl;
			}
		}

		// Token: 0x06017632 RID: 95794 RVA: 0x008ECD30 File Offset: 0x008EAF30
		internal Control TryCreateMailToOrPhoneCallLink(string fieldValue)
		{
			if (!string.IsNullOrEmpty(fieldValue))
			{
				SPMobileLabel spmobileLabel = null;
				if (this.EnablePhoneCallLink)
				{
					string text = Regex.Replace(fieldValue, "\r\n", string.Empty);
					spmobileLabel = new SPMobileLabel
					{
						Text = SPMobileUtility.GetEllipsisString(text, this.TextLengthLimit)
					};
				}
				if (spmobileLabel != null)
				{
					spmobileLabel.BreakAfter = this.BreakAfter;
					return spmobileLabel;
				}
				string text2 = "mailto:";
				string text3 = SPHttpUtility.UrlPathEncode(text2 + fieldValue, true, true);
				SPMobileLink spmobileLink = new SPMobileLink
				{
					Text = fieldValue,
					NavigateUrl = SPHttpUtility.HtmlUrlAttributeEncode(text3)
				};
				if (spmobileLink != null)
				{
					spmobileLink.BreakAfter = this.BreakAfter;
					return spmobileLink;
				}
			}
			return null;
		}

		// Token: 0x17006FE8 RID: 28648
		// (get) Token: 0x06017633 RID: 95795 RVA: 0x008ECDE1 File Offset: 0x008EAFE1
		internal virtual bool EnablePhoneCallLink
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17006FE9 RID: 28649
		// (get) Token: 0x06017634 RID: 95796 RVA: 0x008ECDE4 File Offset: 0x008EAFE4
		internal virtual bool IsViewFilterField
		{
			get
			{
				return this.Field.IsOperationSupported(SPDataCompOp.Contains);
			}
		}

		// Token: 0x0400F192 RID: 61842
		private CustomValidator m_listDataValidatorControl;

		// Token: 0x0400F193 RID: 61843
		private CustomValidator m_uniqueFieldValidatorControl;

		// Token: 0x0400F194 RID: 61844
		private string m_FieldValueSeparator = "; ";

		// Token: 0x0400F195 RID: 61845
		private bool m_BreakAfterInitialized;

		// Token: 0x0400F196 RID: 61846
		private bool m_BreakAfter;

		// Token: 0x0400F197 RID: 61847
		private SPMobileLabel m_LabelControl;

		// Token: 0x0400F198 RID: 61848
		private SPMobileStripLink m_LinkControl;
	}
}
