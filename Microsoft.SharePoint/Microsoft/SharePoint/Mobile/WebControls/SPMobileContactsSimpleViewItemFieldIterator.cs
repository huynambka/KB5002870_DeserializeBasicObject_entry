using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002578 RID: 9592
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileContactsSimpleViewItemFieldIterator : SPMobileSimpleViewItemFieldIterator
	{
		// Token: 0x060177E7 RID: 96231 RVA: 0x008F377C File Offset: 0x008F197C
		protected override void CreateChildControlsForListView()
		{
			if (string.IsNullOrEmpty(this.NameText))
			{
				base.CreateChildControlsForListView();
				return;
			}
			string text = this.NameText;
			string fieldValueAsText = base.GetFieldValueAsText(this.AdditionalContactInfoField);
			if (!string.IsNullOrEmpty(fieldValueAsText))
			{
				string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "MobileContactsSimpleViewItemFormat", new object[0]);
				text = string.Format(CultureInfo.InvariantCulture, @string, new object[] { this.NameText, fieldValueAsText });
			}
			string dispFormUrl = SPMobileUtility.GetDispFormUrl(this.View, this.Item, this.SharePointContext);
			SPMobileStripLink navigationLink = base.GetNavigationLink(text, dispFormUrl);
			base.TryCreateFieldDirectionPanel((SPMobileTextDirection)SPMobileUtility.GetTextDirection(this.List.Direction));
			base.DirectionPanelChildren.Add(navigationLink);
		}

		// Token: 0x170070BC RID: 28860
		// (get) Token: 0x060177E8 RID: 96232 RVA: 0x008F383C File Offset: 0x008F1A3C
		private string NameText
		{
			get
			{
				string fieldValueAsText = base.GetFieldValueAsText(base.LinkTitleField);
				string fieldValueAsText2 = base.GetFieldValueAsText(this.FirstNameField);
				if (string.IsNullOrEmpty(fieldValueAsText) && string.IsNullOrEmpty(fieldValueAsText2))
				{
					return string.Empty;
				}
				if (!string.IsNullOrEmpty(fieldValueAsText) && !string.IsNullOrEmpty(fieldValueAsText2))
				{
					string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "MobileContactsSimpleViewNameFormat", new object[0]);
					return string.Format(CultureInfo.InvariantCulture, @string, new object[] { fieldValueAsText, fieldValueAsText2 });
				}
				if (string.IsNullOrEmpty(fieldValueAsText))
				{
					return fieldValueAsText2;
				}
				return fieldValueAsText;
			}
		}

		// Token: 0x170070BD RID: 28861
		// (get) Token: 0x060177E9 RID: 96233 RVA: 0x008F38C8 File Offset: 0x008F1AC8
		internal SPField FirstNameField
		{
			get
			{
				if (this.m_firstNameField == null && this.View != null)
				{
					string text = "FirstName";
					if (this.View.ViewFields.Exists(text))
					{
						this.m_firstNameField = this.List.Fields.GetFieldByInternalName(text);
					}
				}
				return this.m_firstNameField;
			}
		}

		// Token: 0x170070BE RID: 28862
		// (get) Token: 0x060177EA RID: 96234 RVA: 0x008F391C File Offset: 0x008F1B1C
		internal SPField AdditionalContactInfoField
		{
			get
			{
				if (this.m_additionalContactInfoField == null && this.View != null)
				{
					foreach (object obj in this.View.ViewFields)
					{
						string text = (string)obj;
						if (!string.IsNullOrEmpty(text) && !text.Equals("LinkTitle") && !text.Equals("LinkTitleNoMenu") && !text.Equals("FirstName"))
						{
							SPField fieldByInternalName = this.List.Fields.GetFieldByInternalName(text);
							if (!SPMobileUtility.IsViewFieldExcluded(fieldByInternalName))
							{
								this.m_additionalContactInfoField = fieldByInternalName;
								break;
							}
						}
					}
				}
				return this.m_additionalContactInfoField;
			}
		}

		// Token: 0x0400F200 RID: 61952
		private SPField m_firstNameField;

		// Token: 0x0400F201 RID: 61953
		private SPField m_additionalContactInfoField;
	}
}
