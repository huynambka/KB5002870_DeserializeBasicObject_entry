using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020025F0 RID: 9712
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileChoiceField : SPMobileBaseChoiceField
	{
		// Token: 0x170071DB RID: 29147
		// (get) Token: 0x06017A9D RID: 96925 RVA: 0x008FE172 File Offset: 0x008FC372
		protected override string OptionNumberLimitKey
		{
			get
			{
				return "mobile_choicefieldoptionnumberlimit";
			}
		}

		// Token: 0x170071DC RID: 29148
		// (get) Token: 0x06017A9E RID: 96926 RVA: 0x008FE179 File Offset: 0x008FC379
		protected override string OptionTextLengthLimitKey
		{
			get
			{
				return "mobile_choicefieldoptiontextlimit";
			}
		}

		// Token: 0x170071DD RID: 29149
		// (get) Token: 0x06017A9F RID: 96927 RVA: 0x008FE180 File Offset: 0x008FC380
		protected override string DisplaySelectionNumberLimitKey
		{
			get
			{
				return "mobile_multichoice_displaylimitforselectedchoices";
			}
		}

		// Token: 0x170071DE RID: 29150
		// (get) Token: 0x06017AA0 RID: 96928 RVA: 0x008FE187 File Offset: 0x008FC387
		public virtual SPFieldChoice ChoiceField
		{
			get
			{
				return this.Field as SPFieldChoice;
			}
		}

		// Token: 0x170071DF RID: 29151
		// (get) Token: 0x06017AA1 RID: 96929 RVA: 0x008FE194 File Offset: 0x008FC394
		protected virtual StringCollection ChoiceOptionTexts
		{
			get
			{
				if (this.ChoiceField == null)
				{
					throw new SPException(SPResource.GetString("FieldNotFound", new object[] { base.FieldName }));
				}
				return this.ChoiceField.Choices;
			}
		}

		// Token: 0x170071E0 RID: 29152
		// (get) Token: 0x06017AA2 RID: 96930 RVA: 0x008FE1D5 File Offset: 0x008FC3D5
		public virtual int OptionCount
		{
			get
			{
				return this.ChoiceOptionTexts.Count;
			}
		}

		// Token: 0x170071E1 RID: 29153
		// (get) Token: 0x06017AA3 RID: 96931 RVA: 0x008FE1E2 File Offset: 0x008FC3E2
		public override bool ReadOnly
		{
			get
			{
				return this.PageType == PAGETYPE.PAGE_EDITFORM && base.OptionNumberLimit > 0 && this.OptionCount > base.OptionNumberLimit;
			}
		}

		// Token: 0x06017AA4 RID: 96932 RVA: 0x008FE208 File Offset: 0x008FC408
		protected override MobileControl CreateControlForNew()
		{
			if (this.ReadOnly)
			{
				return this.CreateControlForDisplay();
			}
			return this.CreateChoiceControl();
		}

		// Token: 0x06017AA5 RID: 96933 RVA: 0x008FE220 File Offset: 0x008FC420
		protected override MobileControl CreateControlForDisplay()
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

		// Token: 0x06017AA6 RID: 96934 RVA: 0x008FE28C File Offset: 0x008FC48C
		protected override MobileControl CreateControlForView()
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

		// Token: 0x06017AA7 RID: 96935 RVA: 0x008FE2EC File Offset: 0x008FC4EC
		protected virtual MobileControl CreateChoiceControl()
		{
			StringCollection choiceOptionTexts = this.ChoiceOptionTexts;
			if (choiceOptionTexts == null)
			{
				return null;
			}
			this.SelectionListControl.Items.Clear();
			string fieldValueAsText = this.Field.GetFieldValueAsText(this.ItemFieldValue);
			if (string.IsNullOrEmpty(fieldValueAsText))
			{
				this.SelectionListControl.Items.Add(new MobileListItem(string.Empty, string.Empty));
			}
			int num = 0;
			while (num < choiceOptionTexts.Count && (base.OptionNumberLimit <= 0 || num < base.OptionNumberLimit))
			{
				string text = choiceOptionTexts[num];
				string ellipsisString = SPMobileUtility.GetEllipsisString(text, base.OptionTextLengthLimit);
				MobileListItem mobileListItem = new MobileListItem(ellipsisString, text);
				if (text.Equals(fieldValueAsText))
				{
					mobileListItem.Selected = true;
				}
				this.SelectionListControl.Items.Add(mobileListItem);
				num++;
			}
			this.SetFillInTextToChoiceField();
			return this.SelectionListControl;
		}

		// Token: 0x170071E2 RID: 29154
		// (get) Token: 0x06017AA8 RID: 96936 RVA: 0x008FE3C0 File Offset: 0x008FC5C0
		protected override bool NeedEllipsisRendering
		{
			get
			{
				return this.EllipsisEnabled && this.IsEllipsisRenderingPageType;
			}
		}

		// Token: 0x170071E3 RID: 29155
		// (get) Token: 0x06017AA9 RID: 96937 RVA: 0x008FE3D4 File Offset: 0x008FC5D4
		internal bool FillInChoice
		{
			get
			{
				SPFieldMultiChoice spfieldMultiChoice = this.Field as SPFieldMultiChoice;
				return spfieldMultiChoice != null && spfieldMultiChoice.FillInChoice;
			}
		}

		// Token: 0x170071E4 RID: 29156
		// (get) Token: 0x06017AAA RID: 96938 RVA: 0x008FE3F8 File Offset: 0x008FC5F8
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

		// Token: 0x170071E5 RID: 29157
		// (get) Token: 0x06017AAB RID: 96939 RVA: 0x008FE448 File Offset: 0x008FC648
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

		// Token: 0x06017AAC RID: 96940 RVA: 0x008FE4AC File Offset: 0x008FC6AC
		protected void SetFillInTextToChoiceField()
		{
			if (this.PageType == PAGETYPE.PAGE_EDITFORM)
			{
				if (this.SelectedFillInTextIndex < 0)
				{
					return;
				}
				SPMobileUtility.InsertAsFirstListItem(this.SelectionListControl, this.SelectedElements[this.SelectedFillInTextIndex], this.SelectedElements[this.SelectedFillInTextIndex], base.OptionTextLengthLimit);
				int count = this.SelectionListControl.Items.Count;
				if (base.OptionNumberLimit > 0 && base.OptionNumberLimit < count)
				{
					this.SelectionListControl.Items.RemoveAt(count - 1);
				}
			}
		}

		// Token: 0x170071E6 RID: 29158
		// (get) Token: 0x06017AAD RID: 96941 RVA: 0x008FE538 File Offset: 0x008FC738
		[Obsolete("Do not use this property since it is deprecated.")]
		protected virtual string WarningMessage
		{
			get
			{
				if (base.OptionNumberLimit > 0 && this.OptionCount > base.OptionNumberLimit)
				{
					CultureInfo invariantCulture = CultureInfo.InvariantCulture;
					string @string = SPResource.GetString("WarningMessageChoiceLimit", new object[0]);
					string text = Convert.ToString(base.OptionNumberLimit, invariantCulture);
					return string.Format(invariantCulture, @string, new object[] { text });
				}
				return string.Empty;
			}
		}

		// Token: 0x0400F296 RID: 62102
		private int m_selectedFillInTextIndex = -1;
	}
}
