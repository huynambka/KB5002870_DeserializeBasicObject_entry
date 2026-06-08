using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002550 RID: 9552
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileMultiChoiceField : SPMobileChoiceField
	{
		// Token: 0x17007037 RID: 28727
		// (get) Token: 0x060176DB RID: 95963 RVA: 0x008EF4B9 File Offset: 0x008ED6B9
		public SPFieldMultiChoice MultiChoiceField
		{
			get
			{
				return this.Field as SPFieldMultiChoice;
			}
		}

		// Token: 0x17007038 RID: 28728
		// (get) Token: 0x060176DC RID: 95964 RVA: 0x008EF4C8 File Offset: 0x008ED6C8
		protected override StringCollection ChoiceOptionTexts
		{
			get
			{
				if (this.MultiChoiceField == null)
				{
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "FieldNotFound", new object[] { base.FieldName }));
				}
				return this.MultiChoiceField.Choices;
			}
		}

		// Token: 0x17007039 RID: 28729
		// (get) Token: 0x060176DD RID: 95965 RVA: 0x008EF510 File Offset: 0x008ED710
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

		// Token: 0x1700703A RID: 28730
		// (get) Token: 0x060176DE RID: 95966 RVA: 0x008EF541 File Offset: 0x008ED741
		public override bool SPReadOnly
		{
			get
			{
				if (this.PageType == PAGETYPE.PAGE_EDITFORM && base.SelectedFillInTextIndex > 0)
				{
					return base.OptionNumberLimit > 0 && this.OptionCount >= base.OptionNumberLimit;
				}
				return base.SPReadOnly;
			}
		}

		// Token: 0x060176DF RID: 95967 RVA: 0x008EF578 File Offset: 0x008ED778
		protected override Control CreateChoiceControl()
		{
			StringCollection choiceOptionTexts = this.ChoiceOptionTexts;
			if (choiceOptionTexts == null)
			{
				return null;
			}
			base.SelectType = SPMobileBaseChoiceField.ListSelectType.CheckBox;
			this.SelectionListControl.Items.Clear();
			int num = 0;
			while (num < choiceOptionTexts.Count && (base.OptionNumberLimit <= 0 || num < base.OptionNumberLimit))
			{
				string text = choiceOptionTexts[num];
				string ellipsisString = SPMobileUtility.GetEllipsisString(text, base.OptionTextLengthLimit);
				ListItem listItem = new ListItem(SPHttpUtility.HtmlEncode(ellipsisString), text);
				if (!this.Page.IsPostBack && base.SelectedElements.Contains(text))
				{
					listItem.Selected = true;
				}
				this.SelectionListControl.Items.Add(listItem);
				num++;
			}
			base.SetFillInTextToChoiceField();
			return this.SelectionListControl;
		}

		// Token: 0x1700703B RID: 28731
		// (get) Token: 0x060176E0 RID: 95968 RVA: 0x008EF630 File Offset: 0x008ED830
		public override object Value
		{
			get
			{
				List<string> list = new List<string>();
				foreach (object obj in this.SelectionListControl.Items)
				{
					ListItem listItem = (ListItem)obj;
					if (listItem.Selected)
					{
						list.Add(listItem.Value);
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
