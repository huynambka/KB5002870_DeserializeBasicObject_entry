using System;
using System.Security;
using System.Security.Policy;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages;

internal class PropertyGridTable : Panel, INamingContainer
{
	private static readonly Unit TableWidth = Unit.Percentage(100.0);

	private static readonly Unit TableBorderWidth = Unit.Pixel(0);

	private PropertySheetRow.UpdatePropertyRowDelegate UpdateProperties;

	private Table propTable;

	protected System.Web.UI.WebControls.WebParts.WebPart _targetWebPart;

	public bool Empty
	{
		get
		{
			EnsureChildControls();
			foreach (TableRow row in propTable.Rows)
			{
				if (row.Visible)
				{
					return false;
				}
			}
			return true;
		}
	}

	public TableRowCollection Rows
	{
		get
		{
			if (propTable == null)
			{
				return null;
			}
			return propTable.Rows;
		}
	}

	public void EnsureExpanded()
	{
		TPPanel tPPanel = Parent as TPPanel;
		tPPanel.Expanded = true;
	}

	public PropertyGridTable(System.Web.UI.WebControls.WebParts.WebPart targetPart, string id)
	{
		_targetWebPart = targetPart;
		base.Attributes["id"] = id;
		CssClass = "ms-propGridTable";
		base.EnableViewState = false;
		base.PreRender += PropertyGridTablePreRender;
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		EnsurePropTable();
	}

	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		EnsurePropTable();
	}

	private void EnsurePropTable()
	{
		if (propTable == null)
		{
			propTable = new Table();
			propTable.BorderWidth = TableBorderWidth;
			propTable.CellSpacing = 0;
			propTable.Width = TableWidth;
			Controls.Add(propTable);
		}
	}

	private void PropertyGridTablePreRender(object sender, EventArgs eventArgs)
	{
		for (int num = Rows.Count; num > 0; num--)
		{
			if (Rows[num - 1].Visible)
			{
				if (Rows[num - 1] is PropertySheetRow)
				{
					((PropertySheetRow)Rows[num - 1]).ShowDivider = false;
				}
				break;
			}
		}
	}

	public void Commit()
	{
		bool flag = false;
		for (int i = 0; i < propTable.Rows.Count; i++)
		{
			if (!(propTable.Rows[i] is PropertySheetRow))
			{
				continue;
			}
			PropertySheetRow propertySheetRow = (PropertySheetRow)propTable.Rows[i];
			if (!propertySheetRow.Enabled || !propertySheetRow.Visible)
			{
				continue;
			}
			try
			{
				propertySheetRow.Commit();
			}
			catch (Exception ex)
			{
				if (ex is SecurityException || ex is PolicyException)
				{
					throw;
				}
				flag = true;
			}
		}
		if (flag)
		{
			throw new Exception();
		}
	}

	private void AddUpdatePropertiesDelegate(PropertySheetRow row)
	{
		if (UpdateProperties == null)
		{
			UpdateProperties = row.UpdateUI;
		}
		else
		{
			UpdateProperties = (PropertySheetRow.UpdatePropertyRowDelegate)Delegate.Combine(UpdateProperties, new PropertySheetRow.UpdatePropertyRowDelegate(row.UpdateUI));
		}
	}

	internal PropertySheetRow AddRow(SPEditorPartProperty psp)
	{
		EnsurePropTable();
		PropertySheetRow propertySheetRow = PropertySheetRow.CreatePropertyRow(psp);
		AddRow(propertySheetRow);
		return propertySheetRow;
	}

	internal void AddRow(PropertySheetRow row)
	{
		EnsurePropTable();
		propTable.Rows.Add(row);
		AddUpdatePropertiesDelegate(row);
	}

	internal void UpdateUI(ref bool succeeded)
	{
		if (UpdateProperties != null)
		{
			UpdateProperties(ref succeeded);
		}
	}
}
