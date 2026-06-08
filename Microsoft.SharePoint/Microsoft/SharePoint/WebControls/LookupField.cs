using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022AB RID: 8875
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class LookupField : BaseFieldControl
	{
		// Token: 0x06015CA4 RID: 89252 RVA: 0x00858FD1 File Offset: 0x008571D1
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.CanCacheRenderedFieldValue = false;
			base.OnInit(e);
		}

		// Token: 0x170067A1 RID: 26529
		// (get) Token: 0x06015CA5 RID: 89253 RVA: 0x00858FE4 File Offset: 0x008571E4
		// (set) Token: 0x06015CA6 RID: 89254 RVA: 0x00859033 File Offset: 0x00857233
		public override object Value
		{
			get
			{
				this.EnsureChildControls();
				if (this.m_dropList == null)
				{
					return this.m_value;
				}
				if (this.m_dropList.SelectedValue == 0.ToString(CultureInfo.InvariantCulture))
				{
					return null;
				}
				return this.m_dropList.SelectedValue;
			}
			set
			{
				this.EnsureChildControls();
				this.SetFieldControlValue(value);
			}
		}

		// Token: 0x170067A2 RID: 26530
		// (get) Token: 0x06015CA7 RID: 89255 RVA: 0x00859044 File Offset: 0x00857244
		protected virtual IList<int> ItemIds
		{
			get
			{
				if (this.m_ids == null)
				{
					SPFieldLookupValue spfieldLookupValue;
					if (this.m_value == null)
					{
						spfieldLookupValue = new SPFieldLookupValue();
					}
					else
					{
						if (!(this.m_value is SPFieldLookupValue))
						{
							if (this.m_value is string)
							{
								try
								{
									spfieldLookupValue = new SPFieldLookupValue((string)this.m_value);
									goto IL_0064;
								}
								catch (ArgumentException)
								{
									return new List<int>();
								}
							}
							throw new ArgumentException();
						}
						spfieldLookupValue = (SPFieldLookupValue)this.m_value;
					}
					IL_0064:
					int lookupId = spfieldLookupValue.LookupId;
					this.m_ids = new List<int>(1);
					this.m_ids.Add(lookupId);
				}
				return this.m_ids;
			}
		}

		// Token: 0x170067A3 RID: 26531
		// (get) Token: 0x06015CA8 RID: 89256 RVA: 0x008590EC File Offset: 0x008572EC
		internal SPList LookupList
		{
			get
			{
				return SPUtility.GetLookupList(this.Web, (SPFieldLookup)this.Field, ref this.m_webForeign);
			}
		}

		// Token: 0x170067A4 RID: 26532
		// (get) Token: 0x06015CA9 RID: 89257 RVA: 0x0085910A File Offset: 0x0085730A
		private bool Throttled
		{
			get
			{
				if (!this.m_throttled && SPUtility.CurrentListThrottled(this.Web, this.LookupList))
				{
					this.m_throttled = true;
				}
				return this.m_throttled;
			}
		}

		// Token: 0x170067A5 RID: 26533
		// (get) Token: 0x06015CAA RID: 89258 RVA: 0x00859134 File Offset: 0x00857334
		internal SPListItemCollection LookupListItems
		{
			get
			{
				if (this.m_ListItems == null && !this.m_throttled && this.LookupList != null)
				{
					if (SPUtility.CurrentListThrottled(this.Web, this.LookupList))
					{
						this.m_throttled = true;
					}
					else
					{
						SPFieldLookup spfieldLookup = (SPFieldLookup)this.Field;
						if (spfieldLookup == null)
						{
							return null;
						}
						this.m_ListItems = SPUtility.GetLookupListItems(this.LookupList, spfieldLookup.LookupField);
					}
				}
				return this.m_ListItems;
			}
		}

		// Token: 0x170067A6 RID: 26534
		// (get) Token: 0x06015CAB RID: 89259 RVA: 0x008591A4 File Offset: 0x008573A4
		internal virtual ICollection DataSource
		{
			get
			{
				if (this.m_dataSource == null)
				{
					int num = 0;
					SPFieldLookup spfieldLookup = (SPFieldLookup)this.Field;
					if (spfieldLookup == null)
					{
						return null;
					}
					string text = spfieldLookup.LookupField;
					if (string.IsNullOrEmpty(text))
					{
						text = "Title";
					}
					int num2;
					if (this.ItemIds.Count > 0)
					{
						num2 = this.ItemIds[0];
					}
					else
					{
						num2 = 0;
					}
					DataTable dataTable = new DataTable();
					dataTable.Locale = CultureInfo.InvariantCulture;
					dataTable.Columns.Add(new DataColumn("ValueField", typeof(int)));
					dataTable.Columns.Add(new DataColumn("TextField", typeof(string)));
					if (!spfieldLookup.Required && !spfieldLookup.AllowMultipleValues)
					{
						DataRow dataRow = dataTable.NewRow();
						dataRow[0] = 0;
						dataRow[1] = SPResource.GetString("LookupFieldNoneOption", new object[0]);
						dataTable.Rows.Add(dataRow);
						if ((int)dataRow[0] == num2)
						{
							this.m_selectedValueIndex = num;
						}
						num++;
					}
					SPList lookupList = this.LookupList;
					if (lookupList == null)
					{
						return null;
					}
					SPField field;
					try
					{
						field = lookupList.Fields.GetField(text);
					}
					catch (ArgumentException)
					{
						return null;
					}
					if (this.LookupListItems != null)
					{
						for (int i = 0; i < this.LookupListItems.Count; i++)
						{
							string fieldValueAsText = field.GetFieldValueAsText(this.m_ListItems[i][text]);
							if (!string.IsNullOrEmpty(fieldValueAsText))
							{
								DataRow dataRow2 = dataTable.NewRow();
								dataRow2[0] = this.LookupListItems[i].ID;
								dataRow2[1] = fieldValueAsText;
								dataTable.Rows.Add(dataRow2);
								if ((int)dataRow2[0] == num2)
								{
									this.m_selectedValueIndex = num;
								}
								num++;
							}
						}
					}
					this.m_dataSource = new DataView(dataTable);
				}
				return this.m_dataSource;
			}
		}

		// Token: 0x06015CAC RID: 89260 RVA: 0x008593B8 File Offset: 0x008575B8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Focus()
		{
			if (base.InDesign)
			{
				return;
			}
			this.EnsureChildControls();
			if (this.m_dropList != null)
			{
				this.m_dropList.Focus();
			}
		}

		// Token: 0x06015CAD RID: 89261 RVA: 0x008593DC File Offset: 0x008575DC
		[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
		}

		// Token: 0x06015CAE RID: 89262 RVA: 0x008593E8 File Offset: 0x008575E8
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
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
			SPFieldLookup spfieldLookup = (SPFieldLookup)this.Field;
			if (spfieldLookup.AllowMultipleValues)
			{
				return;
			}
			this.Controls.Clear();
			if (this.Throttled)
			{
				uint maxItemsPerThrottledOperation = this.Web.Site.WebApplication.MaxItemsPerThrottledOperation;
				string text;
				if (this.Field.Required)
				{
					text = SPResource.GetString("RequiredLookupThrottleMessage", new object[] { maxItemsPerThrottledOperation.ToString(CultureInfo.InvariantCulture) });
				}
				else
				{
					text = SPResource.GetString("LookupThrottleMessage", new object[] { maxItemsPerThrottledOperation.ToString(CultureInfo.InvariantCulture) });
				}
				Literal literal = new Literal();
				literal.Text = SPHttpUtility.HtmlEncode(text);
				Literal literal2 = new Literal();
				literal2.Text = "<span style=\"vertical-align:middle\">";
				Literal literal3 = new Literal();
				literal3.Text = "</span>";
				this.Controls.Add(literal2);
				this.Controls.Add(literal);
				this.Controls.Add(literal3);
				return;
			}
			this.m_dropList = new DropDownList();
			this.m_dropList.ID = "Lookup";
			this.m_dropList.TabIndex = this.TabIndex;
			this.m_dropList.DataSource = this.DataSource;
			this.m_dropList.DataValueField = "ValueField";
			this.m_dropList.DataTextField = "TextField";
			this.m_dropList.ToolTip = SPHttpUtility.NoEncode(base.FieldTitle);
			this.m_dropList.DataBind();
			this.Controls.Add(this.m_dropList);
			if (this.m_webForeign != null)
			{
				this.m_webForeign.Close();
				this.m_webForeign = null;
			}
			this.Controls.Add(new LiteralControl("<br/>"));
			object obj = this.ItemFieldValue;
			if (this.Page != null && this.Page.IsPostBack)
			{
				object value = this.Value;
				if (value != null)
				{
					obj = value.ToString();
				}
			}
			this.SetFieldControlValue(obj);
		}

		// Token: 0x06015CAF RID: 89263 RVA: 0x00859610 File Offset: 0x00857810
		private void SetFieldControlValue(object value)
		{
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
			if (this.m_dropList != null)
			{
				if (this.m_selectedValueIndex >= 0)
				{
					this.m_dropList.SelectedIndex = this.m_selectedValueIndex;
					return;
				}
				this.m_dropList.SelectedIndex = -1;
			}
		}

		// Token: 0x06015CB0 RID: 89264 RVA: 0x0085967C File Offset: 0x0085787C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Validate()
		{
			if (base.ControlMode == SPControlMode.Display || !base.IsValid || !this.m_throttled)
			{
				return;
			}
			int num = 0;
			if (!this.m_throttled)
			{
				base.Validate();
				object value = this.Value;
				if (value != null)
				{
					num = (int)value;
				}
			}
			if (num <= 0 && this.Field.Required)
			{
				base.IsValid = false;
				base.ErrorMessage = SPResource.GetString("MissingRequiredField", new object[0]);
			}
		}

		// Token: 0x170067A7 RID: 26535
		// (get) Token: 0x06015CB1 RID: 89265 RVA: 0x008596F2 File Offset: 0x008578F2
		private string HiddenFieldName
		{
			get
			{
				return "SP" + this.Field.InternalName + "_Hidden";
			}
		}

		// Token: 0x170067A8 RID: 26536
		// (get) Token: 0x06015CB2 RID: 89266 RVA: 0x00859710 File Offset: 0x00857910
		private string Choices
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				bool flag = true;
				foreach (object obj in this.DataSource)
				{
					DataRowView dataRowView = (DataRowView)obj;
					string text = (dataRowView["TextField"] as string).Replace("|", "||");
					if (flag)
					{
						stringBuilder.Append(text);
						flag = false;
						stringBuilder.AppendFormat("|{0}", dataRowView["ValueField"]);
					}
					else
					{
						stringBuilder.AppendFormat("|{0}", text);
						stringBuilder.AppendFormat("|{0}", dataRowView["ValueField"]);
					}
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x06015CB3 RID: 89267 RVA: 0x008597E4 File Offset: 0x008579E4
		private void Clear()
		{
			this.m_ids = null;
			this.m_dataSource = null;
			this.m_selectedValueIndex = -1;
		}

		// Token: 0x0400E03F RID: 57407
		protected const string strValueField = "ValueField";

		// Token: 0x0400E040 RID: 57408
		protected const string strTextField = "TextField";

		// Token: 0x0400E041 RID: 57409
		private DropDownList m_dropList;

		// Token: 0x0400E042 RID: 57410
		private int m_selectedValueIndex = -1;

		// Token: 0x0400E043 RID: 57411
		private SPWeb m_webForeign;

		// Token: 0x0400E044 RID: 57412
		private List<int> m_ids;

		// Token: 0x0400E045 RID: 57413
		private object m_value;

		// Token: 0x0400E046 RID: 57414
		private bool m_hasValueSet;

		// Token: 0x0400E047 RID: 57415
		private SPListItemCollection m_ListItems;

		// Token: 0x0400E048 RID: 57416
		private bool m_throttled;

		// Token: 0x0400E049 RID: 57417
		internal DataView m_dataSource;
	}
}
