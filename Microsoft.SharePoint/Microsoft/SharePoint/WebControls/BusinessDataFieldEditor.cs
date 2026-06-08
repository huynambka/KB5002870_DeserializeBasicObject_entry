using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02003565 RID: 13669
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class BusinessDataFieldEditor : UserControl, IFieldEditor
	{
		// Token: 0x1700A359 RID: 41817
		// (get) Token: 0x0601FCDA RID: 130266 RVA: 0x00B041E0 File Offset: 0x00B023E0
		public bool DisplayAsNewSection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0601FCDB RID: 130267 RVA: 0x00B041E4 File Offset: 0x00B023E4
		public void InitializeWithField(SPField field)
		{
			if (field != null && !(field is SPBusinessDataField))
			{
				throw new ArgumentException(SPResource.GetString("Exception_BusinessDataFieldEditor_ascx_cs0", new object[0]));
			}
			SPBusinessDataField spbusinessDataField = null;
			try
			{
				if (!this.Page.IsPostBack)
				{
					spbusinessDataField = (SPBusinessDataField)field;
					if (spbusinessDataField != null)
					{
						this.ActionMenuCheck.Checked = spbusinessDataField.HasActions;
						this.ProfileCheck.Checked = !string.IsNullOrEmpty(spbusinessDataField.Profile);
						this.EntityPicker.Enabled = false;
					}
					else
					{
						this.ActionMenuCheck.Checked = true;
						this.ProfileCheck.Checked = true;
					}
					try
					{
						this.PopulateEntityBox(spbusinessDataField);
						this.PopulateFieldLists(spbusinessDataField);
						goto IL_01B2;
					}
					catch (Exception ex)
					{
						this.EntityPicker.Enabled = false;
						this.ErrorLabel.Text = BdcClientUtil.ConstructErrorMessage(ex, string.Empty, string.Empty, true, null, true);
						goto IL_01B2;
					}
				}
				if (field == null)
				{
					this.EntityPicker.AddBdcAccessorMatchValidator(new BdcAccessor.Validator(BdcAccessor.BdcAccessorMatchValidators.ValidateEntitySecurity));
					this.EntityPicker.AddBdcAccessorMatchValidator(new BdcAccessor.Validator(BdcAccessor.BdcAccessorMatchValidators.ValidateFindSpecificExistence));
					string text = null;
					if (this.EntityPicker != null && !this.EntityPicker.PickedValue.IsEmpty)
					{
						text = BdcClientUtil.CombineStrings(new string[]
						{
							this.EntityPicker.PickedValue.First.Name,
							this.EntityPicker.PickedValue.Second.Name,
							this.EntityPicker.PickedValue.Second.Namespace
						});
					}
					if (text != (string)this.ViewState["SelectedEntity"])
					{
						this.EntityTypeChanged(null, null);
					}
				}
				IL_01B2:;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(892498275U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Exception thrown while initializing the BusinessDataFieldEditor " + ex2.ToString());
				string text2 = ((spbusinessDataField != null) ? spbusinessDataField.SystemInstanceName : string.Empty);
				string text3 = ((spbusinessDataField != null) ? spbusinessDataField.EntityName : string.Empty);
				string text4 = ((spbusinessDataField != null) ? spbusinessDataField.EntityNamespace : string.Empty);
				string localizedName = BdcClientUtil.GetLocalizedName(BdcClientUtil.GetEntity(BdcClientUtil.MetadataCatalog, text4, text3));
				this.ErrorLabel.Text = BdcClientUtil.ConstructErrorMessage(ex2, text2, localizedName, false);
				this.DisableControls();
			}
		}

		// Token: 0x0601FCDC RID: 130268 RVA: 0x00B04468 File Offset: 0x00B02668
		public void OnSaveChange(SPField field, bool bNewField)
		{
			if (!(field is SPBusinessDataField))
			{
				throw new ArgumentException(SPResource.GetString("Exception_BusinessDataFieldEditor_ascx_cs0", new object[0]));
			}
			if (this.EntityPicker.PickedValue.IsEmpty)
			{
				return;
			}
			SPBusinessDataField spbusinessDataField = (SPBusinessDataField)field;
			if (spbusinessDataField == null)
			{
				throw new ArgumentNullException("field");
			}
			ILobSystemInstance first = this.EntityPicker.PickedValue.First;
			IEntity second = this.EntityPicker.PickedValue.Second;
			string name = second.Name;
			string @namespace = second.Namespace;
			string name2 = first.Name;
			spbusinessDataField.SystemInstanceName = name2;
			spbusinessDataField.EntityName = name;
			spbusinessDataField.EntityNamespace = @namespace;
			spbusinessDataField.BdcFieldName = this.PrimaryFieldList.SelectedItem.Value;
			if (this.ProfileCheck.Checked)
			{
				spbusinessDataField.Profile = BdcClientUtil.BuildActionRedirectorUrl(@namespace, name, name2, null, null, true);
			}
			else
			{
				spbusinessDataField.Profile = string.Empty;
			}
			spbusinessDataField.HasActions = this.ActionMenuCheck.Checked;
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < this.SecondaryFieldsList.Items.Count; i++)
			{
				if (this.SecondaryFieldsList.Items[i].Selected)
				{
					arrayList.Add(this.SecondaryFieldsList.Items[i].Value);
				}
			}
			spbusinessDataField.SetSecondaryFieldsNames((string[])arrayList.ToArray(typeof(string)));
		}

		// Token: 0x0601FCDD RID: 130269 RVA: 0x00B045E8 File Offset: 0x00B027E8
		protected override void OnLoad(EventArgs e)
		{
			this.EntityPicker.MultiSelect = false;
			this.EntityPicker.AutoPostBack = true;
			if (this.ViewState["SelectedEntity"] != null)
			{
				string[] array = BdcClientUtil.SplitStrings((string)this.ViewState["SelectedEntity"]);
				string text = array[0];
				string text2 = array[1];
				string text3 = array[2];
				try
				{
					Pair<ILobSystemInstance, IEntity> pair = new Pair<ILobSystemInstance, IEntity>(BdcClientUtil.GetLobSystemInstance(BdcClientUtil.MetadataCatalog, text3, text2, text), BdcClientUtil.GetEntity(BdcClientUtil.MetadataCatalog, text3, text2));
					this.EntityPicker.PickedValue = pair;
				}
				catch (MetadataObjectNotFoundException)
				{
					this.ViewState["SelectedEntity"] = null;
				}
			}
			this.ActionMenuCheck.Text = SPResource.GetString("BusinessDataFieldEditor_HasActions_Text", new object[0]);
			this.ProfileCheck.Text = SPResource.GetString("BusinessDataFieldEditor_LinkToProfile_Text", new object[0]);
			base.OnLoad(e);
		}

		// Token: 0x0601FCDE RID: 130270 RVA: 0x00B046D8 File Offset: 0x00B028D8
		private void DisableControls()
		{
			this.EntityPicker.Enabled = false;
			this.PrimaryFieldList.Enabled = false;
			this.ActionMenuCheck.Enabled = false;
			this.ProfileCheck.Enabled = false;
			this.SecondaryFieldsList.Enabled = false;
		}

		// Token: 0x0601FCDF RID: 130271 RVA: 0x00B04718 File Offset: 0x00B02918
		private void SaveFieldsSelection()
		{
			string text = (string)this.ViewState["SelectedEntity"];
			if (this.SecondaryFieldsList.Items.Count > 0 && !string.IsNullOrEmpty(text))
			{
				ArrayList arrayList = new ArrayList();
				for (int i = 0; i < this.SecondaryFieldsList.Items.Count; i++)
				{
					if (this.SecondaryFieldsList.Items[i].Selected)
					{
						arrayList.Add(this.SecondaryFieldsList.Items[i].Value);
					}
				}
				this.ViewState["SecondaryFieldsSelectionState" + text] = arrayList;
			}
			if (!this.EntityPicker.PickedValue.IsEmpty)
			{
				ILobSystemInstance first = this.EntityPicker.PickedValue.First;
				IEntity second = this.EntityPicker.PickedValue.Second;
				this.ViewState["SelectedEntity"] = BdcClientUtil.CombineStrings(new string[] { first.Name, second.Name, second.Namespace });
				return;
			}
			this.ViewState["SelectedEntity"] = null;
		}

		// Token: 0x0601FCE0 RID: 130272 RVA: 0x00B04858 File Offset: 0x00B02A58
		private string[] LoadFieldsSelection(SPBusinessDataField bizDataField)
		{
			string[] array = new string[0];
			string text = "SecondaryFieldsSelectionState" + BdcClientUtil.CombineStrings(new string[]
			{
				this.EntityPicker.PickedValue.Second.Name,
				this.EntityPicker.PickedValue.First.Name
			});
			if (this.ViewState[text] != null)
			{
				ArrayList arrayList = (ArrayList)this.ViewState[text];
				array = (string[])arrayList.ToArray(typeof(string));
			}
			if (bizDataField != null && !this.Page.IsPostBack)
			{
				array = bizDataField.GetSecondaryFieldsNames();
			}
			return array;
		}

		// Token: 0x0601FCE1 RID: 130273 RVA: 0x00B0490C File Offset: 0x00B02B0C
		private void PopulateFieldLists(SPBusinessDataField bizDataField)
		{
			this.EnsureChildControls();
			this.SaveFieldsSelection();
			this.PrimaryFieldList.Items.Clear();
			this.SecondaryFieldsList.Items.Clear();
			if (this.EntityPicker.PickedValue.IsEmpty)
			{
				this.PrimaryFieldList.Enabled = false;
				this.ActionMenuCheck.Enabled = false;
				this.ProfileCheck.Enabled = false;
				this.SecondaryFieldsSection.Visible = false;
				return;
			}
			this.PrimaryFieldList.Enabled = true;
			this.ActionMenuCheck.Enabled = true;
			this.ProfileCheck.Enabled = true;
			this.SecondaryFieldsSection.Visible = true;
			this.EntityPicker.PickedValue.First.GetLobSystem();
			IEntity second = this.EntityPicker.PickedValue.Second;
			IView defaultSpecificFinderView = second.GetDefaultSpecificFinderView();
			string text = null;
			INamedPropertyDictionary properties = second.GetProperties();
			if (properties.ContainsKey("Title"))
			{
				text = (string)properties["Title"];
			}
			string text2 = null;
			if (bizDataField != null)
			{
				text2 = bizDataField.BdcFieldName;
			}
			string[] array = this.LoadFieldsSelection(bizDataField);
			SortedList sortedList = new SortedList();
			foreach (IField field in defaultSpecificFinderView.Fields)
			{
				ITypeDescriptor typeDescriptor = field.TypeDescriptor;
				Type dotNetType = typeDescriptor.GetParameter().TypeReflector.GetDotNetType(typeDescriptor);
				if (!dotNetType.IsArray)
				{
					sortedList.Add(BdcClientUtil.GetLocalizedName(field), field.Name);
				}
			}
			foreach (object obj in sortedList)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				string text3 = (string)dictionaryEntry.Value;
				string text4 = (string)dictionaryEntry.Key;
				this.PrimaryFieldList.Items.Add(new ListItem(text4, text3));
				if (text3 == text2)
				{
					this.PrimaryFieldList.SelectedIndex = this.PrimaryFieldList.Items.Count - 1;
				}
				if (bizDataField == null && text == text3)
				{
					this.PrimaryFieldList.SelectedIndex = this.PrimaryFieldList.Items.Count - 1;
				}
				ListItem listItem = new ListItem(SPHttpUtility.HtmlEncode(text4), text3);
				listItem.Selected = false;
				listItem.Attributes.Add("onclick", "UpdateSelectAllCheckBox('" + SPHttpUtility.NoEncode(this.SecondaryFieldsList.ClientID) + "');");
				foreach (string text5 in array)
				{
					if (text5 == text3)
					{
						listItem.Selected = true;
						break;
					}
				}
				this.SecondaryFieldsList.Items.Add(listItem);
			}
		}

		// Token: 0x0601FCE2 RID: 130274 RVA: 0x00B04C2C File Offset: 0x00B02E2C
		private void PopulateEntityBox(SPBusinessDataField bizDataField)
		{
			if (bizDataField != null)
			{
				string systemInstanceName = bizDataField.SystemInstanceName;
				string entityNamespace = bizDataField.EntityNamespace;
				string entityName = bizDataField.EntityName;
				try
				{
					ILobSystemInstance lobSystemInstance = BdcClientUtil.GetLobSystemInstance(BdcClientUtil.MetadataCatalog, entityNamespace, entityName, systemInstanceName);
					IEntity entity = BdcClientUtil.MetadataCatalog.GetEntity(entityNamespace, entityName);
					if (entity != null && lobSystemInstance != null)
					{
						Pair<ILobSystemInstance, IEntity> pair = new Pair<ILobSystemInstance, IEntity>(lobSystemInstance, entity);
						this.EntityPicker.PickedValue = pair;
					}
				}
				catch (MetadataObjectNotFoundException)
				{
				}
			}
		}

		// Token: 0x0601FCE3 RID: 130275 RVA: 0x00B04CA8 File Offset: 0x00B02EA8
		protected void EntityTypeChanged(object sender, EventArgs e)
		{
			try
			{
				this.PopulateFieldLists(null);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(892498481U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Exception thrown while switching entities in BusinessDataFieldEditor " + ex.ToString());
				this.ErrorLabel.Text = SPHttpUtility.NoEncode(BdcClientUtil.ConstructErrorMessage(ex, string.Empty, string.Empty, false));
				this.DisableControls();
			}
			this.Page.SetFocus(this.PrimaryFieldList);
		}

		// Token: 0x04019F78 RID: 106360
		internal const string c_strSecondaryFieldsSelectionState = "SecondaryFieldsSelectionState";

		// Token: 0x04019F79 RID: 106361
		internal const string c_strSelectedEntity = "SelectedEntity";

		// Token: 0x04019F7A RID: 106362
		private Guid c_PremiumSpsFeatureId = new Guid("0806D127-06E6-447A-980E-2E90B03101B8");

		// Token: 0x04019F7B RID: 106363
		protected Label ErrorLabel;

		// Token: 0x04019F7C RID: 106364
		protected Label EntityTypeLabel;

		// Token: 0x04019F7D RID: 106365
		protected EntityPicker EntityPicker;

		// Token: 0x04019F7E RID: 106366
		protected DropDownList PrimaryFieldList;

		// Token: 0x04019F7F RID: 106367
		protected InputFormControl SecondaryFieldsSection;

		// Token: 0x04019F80 RID: 106368
		protected CheckBox ActionMenuCheck;

		// Token: 0x04019F81 RID: 106369
		protected CheckBox ProfileCheck;

		// Token: 0x04019F82 RID: 106370
		protected CheckBoxList SecondaryFieldsList;
	}
}
