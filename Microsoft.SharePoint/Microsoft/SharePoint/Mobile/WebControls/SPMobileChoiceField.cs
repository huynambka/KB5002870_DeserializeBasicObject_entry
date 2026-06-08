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
	// Token: 0x0200254F RID: 9551
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileChoiceField : SPMobileBaseChoiceField
	{
		// Token: 0x1700702C RID: 28716
		// (get) Token: 0x060176CA RID: 95946 RVA: 0x008EF0FD File Offset: 0x008ED2FD
		protected override string OptionNumberLimitKey
		{
			get
			{
				return "mobile_choicefieldoptionnumberlimit";
			}
		}

		// Token: 0x1700702D RID: 28717
		// (get) Token: 0x060176CB RID: 95947 RVA: 0x008EF104 File Offset: 0x008ED304
		protected override string OptionTextLengthLimitKey
		{
			get
			{
				return "mobile_choicefieldoptiontextlimit";
			}
		}

		// Token: 0x1700702E RID: 28718
		// (get) Token: 0x060176CC RID: 95948 RVA: 0x008EF10B File Offset: 0x008ED30B
		protected override string DisplaySelectionNumberLimitKey
		{
			get
			{
				return "mobile_multichoice_displaylimitforselectedchoices";
			}
		}

		// Token: 0x1700702F RID: 28719
		// (get) Token: 0x060176CD RID: 95949 RVA: 0x008EF112 File Offset: 0x008ED312
		public virtual SPFieldChoice ChoiceField
		{
			get
			{
				return this.Field as SPFieldChoice;
			}
		}

		// Token: 0x17007030 RID: 28720
		// (get) Token: 0x060176CE RID: 95950 RVA: 0x008EF120 File Offset: 0x008ED320
		protected virtual StringCollection ChoiceOptionTexts
		{
			get
			{
				if (this.ChoiceField == null)
				{
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "FieldNotFound", new object[] { base.FieldName }));
				}
				return this.ChoiceField.Choices;
			}
		}

		// Token: 0x17007031 RID: 28721
		// (get) Token: 0x060176CF RID: 95951 RVA: 0x008EF166 File Offset: 0x008ED366
		public virtual int OptionCount
		{
			get
			{
				return this.ChoiceOptionTexts.Count;
			}
		}

		// Token: 0x17007032 RID: 28722
		// (get) Token: 0x060176D0 RID: 95952 RVA: 0x008EF173 File Offset: 0x008ED373
		public override bool SPReadOnly
		{
			get
			{
				return this.PageType == PAGETYPE.PAGE_EDITFORM && base.OptionNumberLimit > 0 && this.OptionCount > base.OptionNumberLimit;
			}
		}

		// Token: 0x060176D1 RID: 95953 RVA: 0x008EF199 File Offset: 0x008ED399
		protected override Control CreateControlForNew()
		{
			if (this.SPReadOnly)
			{
				return this.CreateControlForDisplay();
			}
			return this.CreateChoiceControl();
		}

		// Token: 0x060176D2 RID: 95954 RVA: 0x008EF1B0 File Offset: 0x008ED3B0
		protected override Control CreateControlForDisplay()
		{
			if (this.Item != null && this.Field != null)
			{
				int num = base.OptionTextLengthLimit;
				int num2 = base.DisplaySelectionNumberLimit;
				if (!this.NeedEllipsisRendering)
				{
					num2 = (num = 0);
				}
				string fieldValueAsText = this.Field.GetFieldValueAsText(this.ItemFieldValue);
				string text = SPMobileChoiceParser.Parse(fieldValueAsText, num);
				this.LabelControl.Text = SPMobileChoiceParser.ToDisplayText(text, num2);
			}
			return this.LabelControl;
		}

		// Token: 0x060176D3 RID: 95955 RVA: 0x008EF21C File Offset: 0x008ED41C
		protected override Control CreateControlForView()
		{
			if (this.Item != null && this.Field != null)
			{
				string text = Convert.ToString(this.ItemFieldValue, CultureInfo.InvariantCulture);
				string text2 = SPMobileChoiceParser.Parse(text, 0);
				int num = 0;
				if (this.NeedEllipsisRendering)
				{
					num = this.TextLengthLimit;
				}
				this.LabelControl.Text = SPMobileChoiceParser.ToViewText(text2, num);
			}
			return this.LabelControl;
		}

		// Token: 0x060176D4 RID: 95956 RVA: 0x008EF27C File Offset: 0x008ED47C
		protected virtual Control CreateChoiceControl()
		{
			StringCollection choiceOptionTexts = this.ChoiceOptionTexts;
			if (choiceOptionTexts == null)
			{
				return null;
			}
			base.SelectType = SPMobileBaseChoiceField.ListSelectType.DropDown;
			this.SelectionListControl.Items.Clear();
			string fieldValueAsText = this.Field.GetFieldValueAsText(this.ItemFieldValue);
			if (string.IsNullOrEmpty(fieldValueAsText))
			{
				this.SelectionListControl.Items.Add(new ListItem(string.Empty, string.Empty));
			}
			bool flag = false;
			int num = 0;
			while (num < choiceOptionTexts.Count && (base.OptionNumberLimit <= 0 || num < base.OptionNumberLimit))
			{
				string text = choiceOptionTexts[num];
				string ellipsisString = SPMobileUtility.GetEllipsisString(text, base.OptionTextLengthLimit);
				ListItem listItem = new ListItem(SPHttpUtility.HtmlEncode(ellipsisString), text);
				if (!flag && text.Equals(fieldValueAsText))
				{
					listItem.Selected = true;
					flag = true;
				}
				this.SelectionListControl.Items.Add(listItem);
				num++;
			}
			this.SetFillInTextToChoiceField();
			return this.SelectionListControl;
		}

		// Token: 0x17007033 RID: 28723
		// (get) Token: 0x060176D5 RID: 95957 RVA: 0x008EF367 File Offset: 0x008ED567
		protected override bool NeedEllipsisRendering
		{
			get
			{
				return this.EllipsisEnabled && this.IsEllipsisRenderingPageType;
			}
		}

		// Token: 0x17007034 RID: 28724
		// (get) Token: 0x060176D6 RID: 95958 RVA: 0x008EF37C File Offset: 0x008ED57C
		internal bool FillInChoice
		{
			get
			{
				SPFieldMultiChoice spfieldMultiChoice = this.Field as SPFieldMultiChoice;
				return spfieldMultiChoice != null && spfieldMultiChoice.FillInChoice;
			}
		}

		// Token: 0x17007035 RID: 28725
		// (get) Token: 0x060176D7 RID: 95959 RVA: 0x008EF3A0 File Offset: 0x008ED5A0
		internal List<string> SelectedElements
		{
			get
			{
				string text = Convert.ToString(this.ItemFieldValue, CultureInfo.InvariantCulture);
				SPFieldMultiChoiceValue spfieldMultiChoiceValue = new SPFieldMultiChoiceValue(text);
				List<string> list = new List<string>(spfieldMultiChoiceValue.Count);
				for (int i = 0; i < spfieldMultiChoiceValue.Count; i++)
				{
					list.Add(spfieldMultiChoiceValue[i]);
				}
				return list;
			}
		}

		// Token: 0x17007036 RID: 28726
		// (get) Token: 0x060176D8 RID: 95960 RVA: 0x008EF3F0 File Offset: 0x008ED5F0
		internal int SelectedFillInTextIndex
		{
			get
			{
				if (this.FillInChoice && this.m_selectedFillInTextIndex == -1)
				{
					StringCollection choiceOptionTexts = this.ChoiceOptionTexts;
					if (choiceOptionTexts == null)
					{
						return -1;
					}
					for (int i = 0; i < this.SelectedElements.Count; i++)
					{
						if (!choiceOptionTexts.Contains(this.SelectedElements[i]))
						{
							this.m_selectedFillInTextIndex = i;
							break;
						}
					}
				}
				return this.m_selectedFillInTextIndex;
			}
		}

		// Token: 0x060176D9 RID: 95961 RVA: 0x008EF454 File Offset: 0x008ED654
		protected void SetFillInTextToChoiceField()
		{
			if (this.PageType == PAGETYPE.PAGE_EDITFORM)
			{
				if (this.SelectedFillInTextIndex < 0)
				{
					return;
				}
				int count = this.SelectionListControl.Items.Count;
				if (base.OptionNumberLimit > 0 && base.OptionNumberLimit < count)
				{
					this.SelectionListControl.Items.RemoveAt(count - 1);
				}
			}
		}

		// Token: 0x0400F1B5 RID: 61877
		private int m_selectedFillInTextIndex = -1;
	}
}
