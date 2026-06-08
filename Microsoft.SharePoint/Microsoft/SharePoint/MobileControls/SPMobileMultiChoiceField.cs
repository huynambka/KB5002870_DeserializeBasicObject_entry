using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002606 RID: 9734
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileMultiChoiceField : SPMobileChoiceField
	{
		// Token: 0x17007219 RID: 29209
		// (get) Token: 0x06017B1F RID: 97055 RVA: 0x008FFDF1 File Offset: 0x008FDFF1
		public SPFieldMultiChoice MultiChoiceField
		{
			get
			{
				return this.Field as SPFieldMultiChoice;
			}
		}

		// Token: 0x1700721A RID: 29210
		// (get) Token: 0x06017B20 RID: 97056 RVA: 0x008FFE00 File Offset: 0x008FE000
		protected override StringCollection ChoiceOptionTexts
		{
			get
			{
				if (this.MultiChoiceField == null)
				{
					throw new SPException(SPResource.GetString("FieldNotFound", new object[] { base.FieldName }));
				}
				return this.MultiChoiceField.Choices;
			}
		}

		// Token: 0x1700721B RID: 29211
		// (get) Token: 0x06017B21 RID: 97057 RVA: 0x008FFE44 File Offset: 0x008FE044
		public override int OptionCount
		{
			get
			{
				SPFieldMultiChoice multiChoiceField = this.MultiChoiceField;
				if (multiChoiceField != null && multiChoiceField.Choices != null)
				{
					return multiChoiceField.Choices.Count;
				}
				return base.OptionCount;
			}
		}

		// Token: 0x1700721C RID: 29212
		// (get) Token: 0x06017B22 RID: 97058 RVA: 0x008FFE75 File Offset: 0x008FE075
		public override bool ReadOnly
		{
			get
			{
				if (this.PageType == PAGETYPE.PAGE_EDITFORM && base.SelectedFillInTextIndex > 0)
				{
					return base.OptionNumberLimit > 0 && this.OptionCount >= base.OptionNumberLimit;
				}
				return base.ReadOnly;
			}
		}

		// Token: 0x06017B23 RID: 97059 RVA: 0x008FFEAC File Offset: 0x008FE0AC
		protected override MobileControl CreateChoiceControl()
		{
			StringCollection choiceOptionTexts = this.ChoiceOptionTexts;
			if (choiceOptionTexts == null)
			{
				return null;
			}
			this.SelectionListControl.Items.Clear();
			this.SelectionListControl.SelectType = ListSelectType.MultiSelectListBox;
			int num = 0;
			while (num < choiceOptionTexts.Count && (base.OptionNumberLimit <= 0 || num < base.OptionNumberLimit))
			{
				string text = choiceOptionTexts[num];
				string ellipsisString = SPMobileUtility.GetEllipsisString(text, base.OptionTextLengthLimit);
				MobileListItem mobileListItem = new MobileListItem(ellipsisString, text);
				if (!this.Page.IsPostBack && base.SelectedElements.Contains(text))
				{
					mobileListItem.Selected = true;
				}
				this.SelectionListControl.Items.Add(mobileListItem);
				num++;
			}
			base.SetFillInTextToChoiceField();
			return this.SelectionListControl;
		}

		// Token: 0x1700721D RID: 29213
		// (get) Token: 0x06017B24 RID: 97060 RVA: 0x008FFF64 File Offset: 0x008FE164
		public override object Value
		{
			get
			{
				List<string> list = new List<string>();
				foreach (object obj in this.SelectionListControl.Items)
				{
					MobileListItem mobileListItem = (MobileListItem)obj;
					if (mobileListItem.Selected)
					{
						list.Add(mobileListItem.Value);
					}
				}
				if (list != null && list.Count > 0)
				{
					string text = ";#";
					foreach (string text2 in list)
					{
						text = text + text2 + ";#";
					}
					return text;
				}
				return null;
			}
		}
	}
}
