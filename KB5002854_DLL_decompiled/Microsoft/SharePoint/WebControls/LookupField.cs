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

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class LookupField : BaseFieldControl
{
	protected const string strValueField = "ValueField";

	protected const string strTextField = "TextField";

	private DropDownList m_dropList;

	private int m_selectedValueIndex = -1;

	private SPWeb m_webForeign;

	private List<int> m_ids;

	private object m_value;

	private bool m_hasValueSet;

	private SPListItemCollection m_ListItems;

	private bool m_throttled;

	internal DataView m_dataSource;

	public override object Value
	{
		get
		{
			EnsureChildControls();
			if (m_dropList == null)
			{
				return m_value;
			}
			if (m_dropList.SelectedValue == 0.ToString(CultureInfo.InvariantCulture))
			{
				return null;
			}
			return m_dropList.SelectedValue;
		}
		set
		{
			EnsureChildControls();
			SetFieldControlValue(value);
		}
	}

	protected virtual IList<int> ItemIds
	{
		get
		{
			if (m_ids == null)
			{
				SPFieldLookupValue sPFieldLookupValue;
				if (m_value == null)
				{
					sPFieldLookupValue = new SPFieldLookupValue();
				}
				else if (m_value is SPFieldLookupValue)
				{
					sPFieldLookupValue = (SPFieldLookupValue)m_value;
				}
				else
				{
					if (!(m_value is string))
					{
						throw new ArgumentException();
					}
					try
					{
						sPFieldLookupValue = new SPFieldLookupValue((string)m_value);
					}
					catch (ArgumentException)
					{
						return new List<int>();
					}
				}
				int lookupId = sPFieldLookupValue.LookupId;
				m_ids = new List<int>(1);
				m_ids.Add(lookupId);
			}
			return m_ids;
		}
	}

	internal SPList LookupList => SPUtility.GetLookupList(Web, (SPFieldLookup)Field, ref m_webForeign);

	private bool Throttled
	{
		get
		{
			if (!m_throttled && SPUtility.CurrentListThrottled(Web, LookupList))
			{
				m_throttled = true;
			}
			return m_throttled;
		}
	}

	internal SPListItemCollection LookupListItems
	{
		get
		{
			if (m_ListItems == null && !m_throttled && LookupList != null)
			{
				if (SPUtility.CurrentListThrottled(Web, LookupList))
				{
					m_throttled = true;
				}
				else
				{
					SPFieldLookup sPFieldLookup = (SPFieldLookup)Field;
					if (sPFieldLookup == null)
					{
						return null;
					}
					m_ListItems = SPUtility.GetLookupListItems(LookupList, sPFieldLookup.LookupField);
				}
			}
			return m_ListItems;
		}
	}

	internal virtual ICollection DataSource
	{
		get
		{
			if (m_dataSource == null)
			{
				int num = 0;
				SPFieldLookup sPFieldLookup = (SPFieldLookup)Field;
				if (sPFieldLookup == null)
				{
					return null;
				}
				string text = sPFieldLookup.LookupField;
				if (string.IsNullOrEmpty(text))
				{
					text = "Title";
				}
				int num2 = ((ItemIds.Count > 0) ? ItemIds[0] : 0);
				DataTable dataTable = new DataTable();
				dataTable.Locale = CultureInfo.InvariantCulture;
				dataTable.Columns.Add(new DataColumn("ValueField", typeof(int)));
				dataTable.Columns.Add(new DataColumn("TextField", typeof(string)));
				if (!sPFieldLookup.Required && !sPFieldLookup.AllowMultipleValues)
				{
					DataRow dataRow = dataTable.NewRow();
					dataRow[0] = 0;
					dataRow[1] = SPResource.GetString("LookupFieldNoneOption");
					dataTable.Rows.Add(dataRow);
					if ((int)dataRow[0] == num2)
					{
						m_selectedValueIndex = num;
					}
					num++;
				}
				SPList lookupList = LookupList;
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
				if (LookupListItems != null)
				{
					for (int i = 0; i < LookupListItems.Count; i++)
					{
						string fieldValueAsText = field.GetFieldValueAsText(m_ListItems[i][text]);
						if (!string.IsNullOrEmpty(fieldValueAsText))
						{
							DataRow dataRow2 = dataTable.NewRow();
							dataRow2[0] = LookupListItems[i].ID;
							dataRow2[1] = fieldValueAsText;
							dataTable.Rows.Add(dataRow2);
							if ((int)dataRow2[0] == num2)
							{
								m_selectedValueIndex = num;
							}
							num++;
						}
					}
				}
				m_dataSource = new DataView(dataTable);
			}
			return m_dataSource;
		}
	}

	private string HiddenFieldName => "SP" + Field.InternalName + "_Hidden";

	private string Choices
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = true;
			foreach (DataRowView item in DataSource)
			{
				string text = (item["TextField"] as string).Replace("|", "||");
				if (flag)
				{
					stringBuilder.Append(text);
					flag = false;
					stringBuilder.AppendFormat("|{0}", item["ValueField"]);
				}
				else
				{
					stringBuilder.AppendFormat("|{0}", text);
					stringBuilder.AppendFormat("|{0}", item["ValueField"]);
				}
			}
			return stringBuilder.ToString();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.CanCacheRenderedFieldValue = false;
		base.OnInit(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Focus()
	{
		if (!base.InDesign)
		{
			EnsureChildControls();
			if (m_dropList != null)
			{
				m_dropList.Focus();
			}
		}
	}

	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
	}

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (base.IsFieldValueCached)
		{
			base.CreateChildControls();
		}
		else
		{
			if (Field == null)
			{
				return;
			}
			base.CreateChildControls();
			if (base.ControlMode == SPControlMode.Display)
			{
				return;
			}
			SPFieldLookup sPFieldLookup = (SPFieldLookup)Field;
			if (sPFieldLookup.AllowMultipleValues)
			{
				return;
			}
			Controls.Clear();
			if (Throttled)
			{
				uint maxItemsPerThrottledOperation = Web.Site.WebApplication.MaxItemsPerThrottledOperation;
				string valueToEncode = ((!Field.Required) ? SPResource.GetString("LookupThrottleMessage", maxItemsPerThrottledOperation.ToString(CultureInfo.InvariantCulture)) : SPResource.GetString("RequiredLookupThrottleMessage", maxItemsPerThrottledOperation.ToString(CultureInfo.InvariantCulture)));
				Literal literal = new Literal();
				literal.Text = SPHttpUtility.HtmlEncode(valueToEncode);
				Literal literal2 = new Literal();
				literal2.Text = "<span style=\"vertical-align:middle\">";
				Literal literal3 = new Literal();
				literal3.Text = "</span>";
				Controls.Add(literal2);
				Controls.Add(literal);
				Controls.Add(literal3);
				return;
			}
			m_dropList = new DropDownList();
			m_dropList.ID = "Lookup";
			m_dropList.TabIndex = TabIndex;
			m_dropList.DataSource = DataSource;
			m_dropList.DataValueField = "ValueField";
			m_dropList.DataTextField = "TextField";
			m_dropList.ToolTip = SPHttpUtility.NoEncode(base.FieldTitle);
			m_dropList.DataBind();
			Controls.Add(m_dropList);
			if (m_webForeign != null)
			{
				m_webForeign.Close();
				m_webForeign = null;
			}
			Controls.Add(new LiteralControl("<br/>"));
			object fieldControlValue = ItemFieldValue;
			if (Page != null && Page.IsPostBack)
			{
				object value = Value;
				if (value != null)
				{
					fieldControlValue = value.ToString();
				}
			}
			SetFieldControlValue(fieldControlValue);
		}
	}

	private void SetFieldControlValue(object value)
	{
		if (m_value == value && m_hasValueSet)
		{
			return;
		}
		Clear();
		m_value = value;
		m_hasValueSet = true;
		if (DataSource != null && m_dropList != null)
		{
			if (m_selectedValueIndex >= 0)
			{
				m_dropList.SelectedIndex = m_selectedValueIndex;
			}
			else
			{
				m_dropList.SelectedIndex = -1;
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Validate()
	{
		if (base.ControlMode == SPControlMode.Display || !base.IsValid || !m_throttled)
		{
			return;
		}
		int num = 0;
		if (!m_throttled)
		{
			base.Validate();
			object value = Value;
			if (value != null)
			{
				num = (int)value;
			}
		}
		if (num <= 0 && Field.Required)
		{
			base.IsValid = false;
			base.ErrorMessage = SPResource.GetString("MissingRequiredField");
		}
	}

	private void Clear()
	{
		m_ids = null;
		m_dataSource = null;
		m_selectedValueIndex = -1;
	}
}
