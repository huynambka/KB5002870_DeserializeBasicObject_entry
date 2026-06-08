using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class EditIndexPage : LayoutsPageBase
{
	protected SPWeb m_web;

	protected SPList m_list;

	protected Guid m_indexId;

	protected Guid m_primaryField;

	protected Guid m_secondaryField;

	protected Button BtnCreate;

	protected Button BtnDelete;

	protected Button BtnCancel;

	protected DropDownList primaryColumnDropDown;

	protected DropDownList secondaryColumnDropDown;

	private bool? m_bDisableManageGradualIndexes;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)2048;

	protected string SourceUrl => "IndexedColumns.aspx?List=" + m_list.ID.ToString("B").ToUpper();

	protected Guid PrimaryField
	{
		get
		{
			if (string.IsNullOrEmpty(primaryColumnDropDown.SelectedValue))
			{
				return Guid.Empty;
			}
			return new Guid(primaryColumnDropDown.SelectedValue);
		}
	}

	protected Guid SecondaryField
	{
		get
		{
			if (string.IsNullOrEmpty(secondaryColumnDropDown.SelectedValue))
			{
				return Guid.Empty;
			}
			return new Guid(secondaryColumnDropDown.SelectedValue);
		}
	}

	protected bool IsManageGradualIndexesDisabled
	{
		get
		{
			if (!m_bDisableManageGradualIndexes.HasValue)
			{
				bool flag = SPKillSwitch.IsActivated(SPField.s_guidGradualIndex, "11/1/2017", "SNAP_GradualIndex");
				if (!flag)
				{
					flag = SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ManageGradualSPFieldIndexesUX);
				}
				m_bDisableManageGradualIndexes = flag;
			}
			return m_bDisableManageGradualIndexes.Value;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		m_web = SPControl.GetContextWeb(((Control)(object)this).Context);
		string valueCheckType = SPRequestParameterUtility.GetValueCheckType<Guid>(((Page)this).Request, "List");
		string text = SPRequestParameterUtility.TryGetValueCheckType<Guid>(((Page)this).Request, "Index");
		if (valueCheckType != null)
		{
			m_list = m_web.Lists[new Guid(valueCheckType)];
			((LayoutsPageBase)this).PageTarget = (ISecurableObject)(object)m_list;
			if (string.IsNullOrEmpty(text))
			{
				m_indexId = Guid.Empty;
				m_primaryField = Guid.Empty;
				m_secondaryField = Guid.Empty;
				BtnDelete.Visible = false;
				primaryColumnDropDown.Enabled = true;
				secondaryColumnDropDown.Enabled = true;
			}
			else
			{
				BtnCreate.Visible = false;
				m_indexId = new Guid(text);
				if (m_list.Fields.GetFieldById(m_indexId, false) != null)
				{
					m_primaryField = m_indexId;
					m_secondaryField = Guid.Empty;
				}
				else
				{
					try
					{
						SPFieldIndex val = m_list.FieldIndexes[m_indexId];
						m_primaryField = val.GetField(0);
						m_secondaryField = val.GetField(1);
					}
					catch (ArgumentException)
					{
						SPUtility.TransferToErrorPage((string)((TemplateControl)this).GetGlobalResourceObject("wss", "IndexedColumns_ErrorIndexNotFound"));
					}
				}
			}
		}
		else
		{
			SPUtility.TransferToErrorPage((string)((TemplateControl)this).GetGlobalResourceObject("wss", "IndexedColumns_ErrorInvalidParameter"));
		}
		if (!((Page)this).IsPostBack)
		{
			PopulateDropdown(fPrimary: true);
			PrimaryIndexChanged(null, null);
		}
	}

	protected void SetDefaultSelection(DropDownList ddl, Guid fieldGuid)
	{
		if (!(fieldGuid != Guid.Empty))
		{
			return;
		}
		for (int i = 0; i < ddl.Items.Count; i++)
		{
			if (fieldGuid.ToString().Equals(ddl.Items[i].Value, StringComparison.InvariantCultureIgnoreCase))
			{
				ddl.SelectedIndex = i;
				break;
			}
		}
	}

	protected void PrimaryIndexChanged(object sender, EventArgs e)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		Guid primaryField = PrimaryField;
		if ((int)m_list.Fields[primaryField].CompositeIndexable == 2)
		{
			secondaryColumnDropDown.Enabled = true;
			PopulateDropdown(fPrimary: false);
		}
		else
		{
			secondaryColumnDropDown.Enabled = false;
			secondaryColumnDropDown.SelectedValue = Guid.Empty.ToString();
		}
	}

	protected void PopulateDropdown(bool fPrimary)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		Guid guid = (fPrimary ? m_primaryField : m_secondaryField);
		DropDownList dropDownList = (fPrimary ? primaryColumnDropDown : secondaryColumnDropDown);
		List<SPField> list = new List<SPField>();
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (SPField item in (SPBaseCollection)m_list.Fields)
		{
			SPField val = item;
			if ((fPrimary || !(val.Id == PrimaryField)) && ((fPrimary && (val.Indexable || val.Id == m_primaryField)) || (int)val.CompositeIndexable != 0) && (!val.Hidden || !(val.Id != SPBuiltInFieldId.ContentTypeId) || !(val.Id != guid)))
			{
				list.Add(val);
				string fieldTitle = IndexedColumnsSettingsPage.GetFieldTitle(val);
				if (dictionary.ContainsKey(fieldTitle))
				{
					dictionary[fieldTitle]++;
				}
				else
				{
					dictionary.Add(fieldTitle, 1);
				}
			}
		}
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add(new DataColumn("Display"));
		dataTable.Columns.Add(new DataColumn("Internal"));
		list.Sort((SPField a, SPField b) => IndexedColumnsSettingsPage.GetFieldTitle(a).CompareTo(IndexedColumnsSettingsPage.GetFieldTitle(b)));
		if (!fPrimary)
		{
			DataRow dataRow = dataTable.NewRow();
			dataRow[0] = (string)((TemplateControl)this).GetGlobalResourceObject("wss", "listedit_none");
			dataRow[1] = Guid.Empty.ToString();
			dataTable.Rows.Add(dataRow);
		}
		foreach (SPField item2 in list)
		{
			DataRow dataRow2 = dataTable.NewRow();
			string fieldTitle2 = IndexedColumnsSettingsPage.GetFieldTitle(item2);
			bool flag = dictionary[fieldTitle2] > 1;
			dataRow2[0] = (flag ? string.Format(CultureInfo.InvariantCulture, "{0} ({1})", new object[2] { fieldTitle2, item2.InternalName }) : fieldTitle2);
			dataRow2[1] = item2.Id.ToString();
			dataTable.Rows.Add(dataRow2);
		}
		dropDownList.DataSource = dataTable;
		dropDownList.DataValueField = "Internal";
		dropDownList.DataTextField = "Display";
		dropDownList.DataBind();
		SetDefaultSelection(dropDownList, guid);
	}

	protected void DeleteIndex()
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Invalid comparison between Unknown and I4
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (m_indexId == Guid.Empty)
		{
			return;
		}
		if (m_secondaryField != Guid.Empty)
		{
			m_list.FieldIndexes.Delete(m_indexId);
			return;
		}
		SPField val = m_list.Fields[m_primaryField];
		SPFieldIndexStatus val2 = (SPFieldIndexStatus)0;
		try
		{
			if (IsManageGradualIndexesDisabled)
			{
				val.Indexed = false;
				val.Update();
			}
			else
			{
				val2 = val.IndexStatus;
				val.DisableIndex();
			}
		}
		catch (InvalidOperationException)
		{
			if ((int)val2 == 2)
			{
				SPUtility.TransferToErrorPage((string)((TemplateControl)this).GetGlobalResourceObject("wss", "IndexedColumns_ErrorIndexEnabling"));
				return;
			}
			throw;
		}
	}

	protected void CreateIndex(Guid primaryField, Guid secondaryField)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Invalid comparison between Unknown and I4
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (secondaryField == Guid.Empty)
		{
			SPField val = m_list.Fields[primaryField];
			SPFieldIndexStatus val2 = (SPFieldIndexStatus)0;
			try
			{
				if (IsManageGradualIndexesDisabled)
				{
					val.Indexed = true;
					val.Update();
				}
				else
				{
					val2 = val.IndexStatus;
					val.EnableIndex();
				}
				return;
			}
			catch (InvalidOperationException)
			{
				if ((int)val2 == 3)
				{
					SPUtility.TransferToErrorPage((string)((TemplateControl)this).GetGlobalResourceObject("wss", "IndexedColumns_ErrorIndexDisabling"));
					return;
				}
				throw;
			}
		}
		m_list.FieldIndexes.Add(m_list.Fields[primaryField], m_list.Fields[secondaryField]);
	}

	protected void RedirectBack()
	{
		SPUtility.Redirect(SourceUrl, (SPRedirectFlags)21, ((Control)(object)this).Context);
	}

	protected void BtnCancel_Click(object sender, EventArgs e)
	{
		RedirectBack();
	}

	protected void BtnCreate_Click(object sender, EventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		SPLongOperation val = new SPLongOperation((Page)(object)this);
		try
		{
			val.Begin();
			CreateIndex(PrimaryField, SecondaryField);
			val.End(SourceUrl, (SPRedirectFlags)21, ((Control)(object)this).Context, (string)null);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected void BtnDelete_Click(object sender, EventArgs e)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		if (m_indexId != Guid.Empty)
		{
			SPLongOperation val = new SPLongOperation((Page)(object)this);
			try
			{
				val.Begin();
				DeleteIndex();
				val.End(SourceUrl, (SPRedirectFlags)21, ((Control)(object)this).Context, (string)null);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		RedirectBack();
	}
}
