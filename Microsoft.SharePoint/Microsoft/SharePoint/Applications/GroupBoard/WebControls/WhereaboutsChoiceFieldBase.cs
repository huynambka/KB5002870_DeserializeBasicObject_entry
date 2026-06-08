using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls
{
	// Token: 0x02003571 RID: 13681
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class WhereaboutsChoiceFieldBase : RadioButtonChoiceField
	{
		// Token: 0x1700A379 RID: 41849
		// (get) Token: 0x0601FD48 RID: 130376 RVA: 0x00B088B4 File Offset: 0x00B06AB4
		// (set) Token: 0x0601FD49 RID: 130377 RVA: 0x00B08939 File Offset: 0x00B06B39
		public override object Value
		{
			get
			{
				this.EnsureChildControls();
				for (int i = 0; i < base.NumberOfChoices; i++)
				{
					if (this.m_radioButtonCollection[i].Checked)
					{
						return SPHttpUtility.HtmlDecode(this.m_radioButtonCollection[i].Text);
					}
				}
				SPFieldChoice spfieldChoice = (SPFieldChoice)this.Field;
				if (spfieldChoice == null)
				{
					return null;
				}
				if (spfieldChoice.FillInChoice && this.m_radioButtonCollection[base.NumberOfChoices].Checked)
				{
					return base.FillInTextBoxControl.Text.Trim();
				}
				return null;
			}
			set
			{
				this.EnsureChildControls();
				this.SetFieldControlValue(value);
			}
		}

		// Token: 0x0601FD4A RID: 130378 RVA: 0x00B08948 File Offset: 0x00B06B48
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Focus()
		{
			if (base.InDesign)
			{
				return;
			}
			this.EnsureChildControls();
			this.m_radioButtonCollection[0].Focus();
		}

		// Token: 0x0601FD4B RID: 130379 RVA: 0x00B08968 File Offset: 0x00B06B68
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (base.IsFieldValueCached)
			{
				base.CreateChildControls();
				return;
			}
			SPFieldChoice spfieldChoice = (SPFieldChoice)this.Field;
			if (spfieldChoice == null)
			{
				return;
			}
			if (base.ControlMode == SPControlMode.Display)
			{
				base.CreateChildControls();
				return;
			}
			this.Controls.Clear();
			this.m_radioButtonCollection = new RadioButton[base.NumberOfChoices + 1];
			for (int i = 0; i < base.NumberOfChoices; i++)
			{
				string text = spfieldChoice.Choices[i];
				RadioButton radioButton = new RadioButton();
				radioButton.Text = SPHttpUtility.HtmlEncode(text);
				radioButton.ToolTip = text;
				radioButton.CssClass = "ms-RadioText";
				radioButton.GroupName = "RadioButtons";
				this.Controls.Add(radioButton);
				this.m_radioButtonCollection[i] = radioButton;
			}
			if (spfieldChoice.FillInChoice)
			{
				string text = this.FillInOptionText;
				RadioButton radioButton2 = new RadioButton();
				radioButton2.Text = SPHttpUtility.HtmlEncode(text);
				radioButton2.ToolTip = text;
				radioButton2.CssClass = "ms-RadioText";
				radioButton2.GroupName = "RadioButtons";
				this.Controls.Add(radioButton2);
				this.m_radioButtonCollection[base.NumberOfChoices] = radioButton2;
				this.Controls.Add(base.FillInTextBoxControl);
			}
			this.SetFieldControlValue(this.ItemFieldValue);
		}

		// Token: 0x0601FD4C RID: 130380 RVA: 0x00B08AA0 File Offset: 0x00B06CA0
		private void SetFieldControlValue(object value)
		{
			if (this.m_value == value && this.m_hasValueSet)
			{
				return;
			}
			this.m_value = value;
			this.m_hasValueSet = true;
			bool flag = true;
			SPFieldChoice spfieldChoice = (SPFieldChoice)this.Field;
			if (spfieldChoice == null)
			{
				return;
			}
			for (int i = 0; i < base.NumberOfChoices; i++)
			{
				string text = spfieldChoice.Choices[i];
				if (text == (string)this.ItemFieldValue)
				{
					this.m_radioButtonCollection[i].Checked = true;
					flag = false;
				}
			}
			if (spfieldChoice.FillInChoice && flag)
			{
				this.m_radioButtonCollection[base.NumberOfChoices].Checked = true;
				base.FillInTextBoxControl.Text = (string)this.ItemFieldValue;
			}
		}

		// Token: 0x04019FB9 RID: 106425
		protected RadioButton[] m_radioButtonCollection;

		// Token: 0x04019FBA RID: 106426
		protected object m_value;

		// Token: 0x04019FBB RID: 106427
		protected bool m_hasValueSet;
	}
}
