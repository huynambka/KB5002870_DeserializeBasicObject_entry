using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022AC RID: 8876
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class MultipleLookupField : LookupField
	{
		// Token: 0x170067A9 RID: 26537
		// (get) Token: 0x06015CB5 RID: 89269 RVA: 0x0085980A File Offset: 0x00857A0A
		protected override string DefaultTemplateName
		{
			get
			{
				return "MultipleLookupField";
			}
		}

		// Token: 0x170067AA RID: 26538
		// (get) Token: 0x06015CB6 RID: 89270 RVA: 0x00859814 File Offset: 0x00857A14
		protected override IList<int> ItemIds
		{
			get
			{
				if (this.m_ids == null)
				{
					SPFieldLookupValueCollection spfieldLookupValueCollection;
					if (this.m_value == null)
					{
						spfieldLookupValueCollection = new SPFieldLookupValueCollection();
					}
					else
					{
						if (!(this.m_value is SPFieldLookupValueCollection))
						{
							if (this.m_value is string)
							{
								try
								{
									spfieldLookupValueCollection = new SPFieldLookupValueCollection((string)this.m_value);
									goto IL_0065;
								}
								catch (ArgumentException)
								{
									spfieldLookupValueCollection = new SPFieldLookupValueCollection();
									goto IL_0065;
								}
							}
							throw new ArgumentException();
						}
						spfieldLookupValueCollection = (SPFieldLookupValueCollection)this.m_value;
					}
					IL_0065:
					this.m_ids = new List<int>(spfieldLookupValueCollection.Count);
					foreach (SPFieldLookupValue spfieldLookupValue in spfieldLookupValueCollection)
					{
						this.m_ids.Add(spfieldLookupValue.LookupId);
					}
				}
				return this.m_ids;
			}
		}

		// Token: 0x170067AB RID: 26539
		// (get) Token: 0x06015CB7 RID: 89271 RVA: 0x008598F4 File Offset: 0x00857AF4
		// (set) Token: 0x06015CB8 RID: 89272 RVA: 0x00859973 File Offset: 0x00857B73
		public override object Value
		{
			get
			{
				this.EnsureChildControls();
				this.m_picker = (GroupedItemPicker)this.TemplateContainer.FindControl("MultiLookupPicker");
				if (this.m_picker == null)
				{
					return this.m_value;
				}
				SPFieldLookupValueCollection spfieldLookupValueCollection = new SPFieldLookupValueCollection();
				string[] selectedTokens = this.m_picker.SelectedTokens;
				for (int i = 0; i < selectedTokens.Length; i += 2)
				{
					string text = selectedTokens[i] + ";#" + selectedTokens[i + 1];
					spfieldLookupValueCollection.Add(new SPFieldLookupValue(text));
				}
				return spfieldLookupValueCollection;
			}
			set
			{
				this.EnsureChildControls();
				this.SetFieldControlValue(value);
			}
		}

		// Token: 0x06015CB9 RID: 89273 RVA: 0x00859982 File Offset: 0x00857B82
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Focus()
		{
			if (base.InDesign)
			{
				return;
			}
			this.EnsureChildControls();
			this.m_selectFrom = (HtmlSelect)this.TemplateContainer.FindControl("SelectCandidate");
			if (this.m_selectFrom != null)
			{
				this.m_selectFrom.Focus();
			}
		}

		// Token: 0x170067AC RID: 26540
		// (get) Token: 0x06015CBA RID: 89274 RVA: 0x008599C4 File Offset: 0x00857BC4
		internal IComparer<PickerItem> ValueComparer
		{
			get
			{
				SPFieldLookup spfieldLookup = (SPFieldLookup)this.Field;
				if (base.LookupList == null)
				{
					return null;
				}
				SPField field;
				try
				{
					field = base.LookupList.Fields.GetField(spfieldLookup.LookupField);
				}
				catch (ArgumentException)
				{
					return null;
				}
				Type fieldValueType = field.FieldValueType;
				if (spfieldLookup.PrependId)
				{
					return new IdChoiceComparer();
				}
				if (fieldValueType == typeof(int) || field.Type == SPFieldType.Counter)
				{
					return new TextAsNumberChoiceComparer();
				}
				return null;
			}
		}

		// Token: 0x06015CBB RID: 89275 RVA: 0x00859A50 File Offset: 0x00857C50
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (base.IsFieldValueCached)
			{
				base.CreateChildControls();
				return;
			}
			if (this.Field == null)
			{
				return;
			}
			base.CreateChildControls();
			if (base.ControlMode == SPControlMode.Display)
			{
				return;
			}
			this.SetFieldControlValue(this.Page.IsPostBack ? this.Value : this.ItemFieldValue);
		}

		// Token: 0x06015CBC RID: 89276 RVA: 0x00859AA8 File Offset: 0x00857CA8
		private void SetFieldControlValue(object value)
		{
			this.m_picker = (GroupedItemPicker)this.TemplateContainer.FindControl("MultiLookupPicker");
			if (this.m_picker == null)
			{
				return;
			}
			HtmlSelect htmlSelect = null;
			if (this.m_picker.GroupControlId != null)
			{
				htmlSelect = this.m_picker.FindControl(this.m_picker.GroupControlId) as HtmlSelect;
			}
			SPHtmlSelect sphtmlSelect = this.m_picker.FindControl(this.m_picker.CandidateControlId) as SPHtmlSelect;
			SPHtmlSelect sphtmlSelect2 = this.m_picker.FindControl(this.m_picker.ResultControlId) as SPHtmlSelect;
			string title = this.Field.Title;
			if (sphtmlSelect != null && sphtmlSelect2 != null)
			{
				sphtmlSelect.Attributes.Add("title", SPResource.GetString("MvlPossibleValuesTitle", new object[] { title }));
				sphtmlSelect2.Attributes.Add("title", SPHttpUtility.HtmlEncode(SPResource.GetString("MvlSelectedValuesTitle", new object[] { title })));
			}
			if (htmlSelect != null)
			{
				htmlSelect.Attributes.Add("title", SPHttpUtility.HtmlEncode(SPResource.GetString("MvlGroupTitle", new object[] { title })));
			}
			if (this.m_value == value && this.m_hasValueSet)
			{
				return;
			}
			this.Clear();
			this.m_value = value;
			this.m_hasValueSet = true;
			if (this.DataSource == null)
			{
				return;
			}
			IComparer<PickerItem> valueComparer = this.ValueComparer;
			if (valueComparer != null)
			{
				this.m_picker.Comparer = valueComparer;
			}
			this.m_picker.Clear();
			DataView dataView = this.DataSource as DataView;
			Dictionary<int, string> dictionary = new Dictionary<int, string>(this.ItemIds.Count);
			if (dataView != null)
			{
				foreach (object obj in dataView)
				{
					DataRowView dataRowView = (DataRowView)obj;
					int num = (int)dataRowView["ValueField"];
					string text = num.ToString(SPCodeReader.FormatProvider);
					if (!DBNull.Value.Equals(dataRowView["TextField"]))
					{
						string text2 = (string)dataRowView["TextField"];
						if (text2.Length != 0)
						{
							if ((this.Field as SPFieldLookup).PrependId)
							{
								text2 = SPResource.GetString("PrependIdFormat", new object[] { text, text2 });
							}
							string text3 = " ";
							string text4 = " ";
							if (dataRowView.DataView.Table.Columns.Contains("DescField") && !dataRowView.Row.IsNull("DescField"))
							{
								text3 = (string)dataRowView["DescField"];
							}
							if (dataRowView.DataView.Table.Columns.Contains("GroupField") && !dataRowView.Row.IsNull("GroupField"))
							{
								text4 = (string)dataRowView["GroupField"];
							}
							this.m_picker.AddItem(text, text2, text3, text4);
							if (this.ItemIds.Contains(num))
							{
								dictionary[num] = text2;
							}
						}
					}
				}
			}
			for (int i = 0; i < this.ItemIds.Count; i++)
			{
				int num2 = this.ItemIds[i];
				if (dictionary.ContainsKey(num2))
				{
					this.m_picker.AddSelectedItem(num2.ToString(SPCodeReader.FormatProvider), dictionary[num2]);
				}
			}
		}

		// Token: 0x06015CBD RID: 89277 RVA: 0x00859E50 File Offset: 0x00858050
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Validate()
		{
			if (base.ControlMode == SPControlMode.Display || !base.IsValid)
			{
				return;
			}
			base.Validate();
			if (this.Field.Required && (this.Value as SPFieldLookupValueCollection).Count == 0)
			{
				base.ErrorMessage = SPResource.GetString("MissingRequiredField", new object[0]);
				base.IsValid = false;
				return;
			}
			if (base.List.BaseType == SPBaseType.DocumentLibrary && this.Field is SPFieldLookup && !(this.Field as SPFieldLookup).UnlimitedLengthInDocumentLibrary && this.Value != null && (long)this.Value.ToString().Length > 255L)
			{
				base.ErrorMessage = SPResource.GetString("InputLengthGreaterThanMaxLength", new object[] { 255L });
				base.IsValid = false;
			}
		}

		// Token: 0x06015CBE RID: 89278 RVA: 0x00859F2D File Offset: 0x0085812D
		private void Clear()
		{
			this.m_ids = null;
		}

		// Token: 0x0400E04A RID: 57418
		protected const string strDescField = "DescField";

		// Token: 0x0400E04B RID: 57419
		protected const string strGroupField = "GroupField";

		// Token: 0x0400E04C RID: 57420
		private GroupedItemPicker m_picker;

		// Token: 0x0400E04D RID: 57421
		private HtmlSelect m_selectFrom;

		// Token: 0x0400E04E RID: 57422
		private List<int> m_ids;

		// Token: 0x0400E04F RID: 57423
		private object m_value;

		// Token: 0x0400E050 RID: 57424
		private bool m_hasValueSet;
	}
}
