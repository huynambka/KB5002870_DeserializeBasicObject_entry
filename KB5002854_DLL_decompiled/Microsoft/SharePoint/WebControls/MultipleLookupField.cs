using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class MultipleLookupField : LookupField
{
	protected const string strDescField = "DescField";

	protected const string strGroupField = "GroupField";

	private GroupedItemPicker m_picker;

	private HtmlSelect m_selectFrom;

	private List<int> m_ids;

	private object m_value;

	private bool m_hasValueSet;

	protected override string DefaultTemplateName => "MultipleLookupField";

	protected override IList<int> ItemIds
	{
		get
		{
			if (m_ids == null)
			{
				SPFieldLookupValueCollection sPFieldLookupValueCollection;
				if (m_value == null)
				{
					sPFieldLookupValueCollection = new SPFieldLookupValueCollection();
				}
				else if (m_value is SPFieldLookupValueCollection)
				{
					sPFieldLookupValueCollection = (SPFieldLookupValueCollection)m_value;
				}
				else
				{
					if (!(m_value is string))
					{
						throw new ArgumentException();
					}
					try
					{
						sPFieldLookupValueCollection = new SPFieldLookupValueCollection((string)m_value);
					}
					catch (ArgumentException)
					{
						sPFieldLookupValueCollection = new SPFieldLookupValueCollection();
					}
				}
				m_ids = new List<int>(sPFieldLookupValueCollection.Count);
				foreach (SPFieldLookupValue item in sPFieldLookupValueCollection)
				{
					m_ids.Add(item.LookupId);
				}
			}
			return m_ids;
		}
	}

	public override object Value
	{
		get
		{
			EnsureChildControls();
			m_picker = (GroupedItemPicker)TemplateContainer.FindControl("MultiLookupPicker");
			if (m_picker == null)
			{
				return m_value;
			}
			SPFieldLookupValueCollection sPFieldLookupValueCollection = new SPFieldLookupValueCollection();
			int num = 0;
			string[] selectedTokens = m_picker.SelectedTokens;
			for (num = 0; num < selectedTokens.Length; num += 2)
			{
				string fieldValue = selectedTokens[num] + ";#" + selectedTokens[num + 1];
				sPFieldLookupValueCollection.Add(new SPFieldLookupValue(fieldValue));
			}
			return sPFieldLookupValueCollection;
		}
		set
		{
			EnsureChildControls();
			SetFieldControlValue(value);
		}
	}

	internal IComparer<PickerItem> ValueComparer
	{
		get
		{
			SPFieldLookup sPFieldLookup = (SPFieldLookup)Field;
			if (base.LookupList == null)
			{
				return null;
			}
			SPField field;
			try
			{
				field = base.LookupList.Fields.GetField(sPFieldLookup.LookupField);
			}
			catch (ArgumentException)
			{
				return null;
			}
			Type fieldValueType = field.FieldValueType;
			if (sPFieldLookup.PrependId)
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

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Focus()
	{
		if (!base.InDesign)
		{
			EnsureChildControls();
			m_selectFrom = (HtmlSelect)TemplateContainer.FindControl("SelectCandidate");
			if (m_selectFrom != null)
			{
				m_selectFrom.Focus();
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (base.IsFieldValueCached)
		{
			base.CreateChildControls();
		}
		else if (Field != null)
		{
			base.CreateChildControls();
			if (base.ControlMode != SPControlMode.Display)
			{
				SetFieldControlValue(Page.IsPostBack ? Value : ItemFieldValue);
			}
		}
	}

	private void SetFieldControlValue(object value)
	{
		m_picker = (GroupedItemPicker)TemplateContainer.FindControl("MultiLookupPicker");
		if (m_picker == null)
		{
			return;
		}
		HtmlSelect htmlSelect = null;
		if (m_picker.GroupControlId != null)
		{
			htmlSelect = m_picker.FindControl(m_picker.GroupControlId) as HtmlSelect;
		}
		SPHtmlSelect sPHtmlSelect = m_picker.FindControl(m_picker.CandidateControlId) as SPHtmlSelect;
		SPHtmlSelect sPHtmlSelect2 = m_picker.FindControl(m_picker.ResultControlId) as SPHtmlSelect;
		string title = Field.Title;
		if (sPHtmlSelect != null && sPHtmlSelect2 != null)
		{
			sPHtmlSelect.Attributes.Add("title", SPResource.GetString("MvlPossibleValuesTitle", title));
			sPHtmlSelect2.Attributes.Add("title", SPHttpUtility.HtmlEncode(SPResource.GetString("MvlSelectedValuesTitle", title)));
		}
		htmlSelect?.Attributes.Add("title", SPHttpUtility.HtmlEncode(SPResource.GetString("MvlGroupTitle", title)));
		if (m_value == value && m_hasValueSet)
		{
			return;
		}
		Clear();
		m_value = value;
		m_hasValueSet = true;
		if (DataSource == null)
		{
			return;
		}
		IComparer<PickerItem> valueComparer = ValueComparer;
		if (valueComparer != null)
		{
			m_picker.Comparer = valueComparer;
		}
		m_picker.Clear();
		DataView dataView = DataSource as DataView;
		Dictionary<int, string> dictionary = new Dictionary<int, string>(ItemIds.Count);
		if (dataView != null)
		{
			foreach (DataRowView item in dataView)
			{
				int num = (int)item["ValueField"];
				string text = num.ToString(SPCodeReader.FormatProvider);
				if (DBNull.Value.Equals(item["TextField"]))
				{
					continue;
				}
				string text2 = (string)item["TextField"];
				if (text2.Length != 0)
				{
					if ((Field as SPFieldLookup).PrependId)
					{
						text2 = SPResource.GetString("PrependIdFormat", text, text2);
					}
					string description = " ";
					string text3 = " ";
					if (item.DataView.Table.Columns.Contains("DescField") && !item.Row.IsNull("DescField"))
					{
						description = (string)item["DescField"];
					}
					if (item.DataView.Table.Columns.Contains("GroupField") && !item.Row.IsNull("GroupField"))
					{
						text3 = (string)item["GroupField"];
					}
					m_picker.AddItem(text, text2, description, text3);
					if (ItemIds.Contains(num))
					{
						dictionary[num] = text2;
					}
				}
			}
		}
		for (int i = 0; i < ItemIds.Count; i++)
		{
			int key = ItemIds[i];
			if (dictionary.ContainsKey(key))
			{
				m_picker.AddSelectedItem(key.ToString(SPCodeReader.FormatProvider), dictionary[key]);
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Validate()
	{
		if (base.ControlMode != SPControlMode.Display && base.IsValid)
		{
			base.Validate();
			if (Field.Required && (Value as SPFieldLookupValueCollection).Count == 0)
			{
				base.ErrorMessage = SPResource.GetString("MissingRequiredField");
				base.IsValid = false;
			}
			else if (base.List.BaseType == SPBaseType.DocumentLibrary && Field is SPFieldLookup && !(Field as SPFieldLookup).UnlimitedLengthInDocumentLibrary && Value != null && (long)Value.ToString().Length > 255L)
			{
				base.ErrorMessage = SPResource.GetString("InputLengthGreaterThanMaxLength", 255L);
				base.IsValid = false;
			}
		}
	}

	private void Clear()
	{
		m_ids = null;
	}
}
