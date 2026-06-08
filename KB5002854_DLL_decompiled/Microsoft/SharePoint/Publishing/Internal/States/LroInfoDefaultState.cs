using System.Web.UI.WebControls;
using Microsoft.SharePoint.Publishing.Internal.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.States;

internal class LroInfoDefaultState : SmtState
{
	public override void Configure(SMObjectList objectlist)
	{
		base.Configure(objectlist);
		if (objectlist != null)
		{
			initToolbar(objectlist.ObjectToolbar);
			EnableMenu = false;
			objectlist.DataSource.ViewName = "QueryResultsView";
			objectlist.DataSource.OverrideAndShowErrorReport = true;
			InitGridView((GridView)(object)objectlist.ObjectGridView);
			InitGridViewStyle((GridView)(object)objectlist.ObjectGridView);
			columnVisibility((GridView)(object)objectlist.ObjectGridView);
			((BaseDataBoundControl)(object)objectlist.ObjectGridView).DataSourceID = objectlist.DataSource.ID;
		}
	}

	protected override void InitGridView(GridView grid)
	{
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Invalid comparison between Unknown and I4
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Invalid comparison between Unknown and I4
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Expected I4, but got Unknown
		base.InitGridView(grid);
		if (!(grid.Parent is SMObjectList sMObjectList))
		{
			return;
		}
		ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(sMObjectList.SiteContext, sMObjectList.SmtContext);
		if (objectSerializer == null)
		{
			return;
		}
		if (string.IsNullOrEmpty(sMObjectList.LROContext))
		{
			sMObjectList.DataSource.ColumnDefinitions = new LroInfoColumnDefinitionCollection();
		}
		else
		{
			sMObjectList.DataSource.ColumnDefinitions = new LroLogsColumnDefinitionCollection();
		}
		sMObjectList.DataSource.ErrorContext = sMObjectList.LROContext;
		BoundField boundField;
		for (int i = sMObjectList.DataSource.ColumnDefinitions.MandatoryColumnCount; i < sMObjectList.DataSource.ColumnDefinitions.Count; boundField.NullDisplayText = string.Empty, boundField.ReadOnly = false, boundField.ShowHeader = true, boundField.FooterText = string.Empty, boundField.HtmlEncode = true, grid.Columns.Add(boundField), i = checked(i + 1))
		{
			string text = sMObjectList.DataSource.ColumnDefinitions[i];
			string internalName = sMObjectList.DataSource.ColumnDefinitions.GetInternalName(text);
			boundField = new BoundField();
			boundField.HeaderText = text;
			boundField.DataField = internalName;
			boundField.SortExpression = internalName;
			SPFieldType columnType = sMObjectList.DataSource.ColumnDefinitions.GetColumnType(text);
			if ((int)columnType != 1 && (int)columnType != 5)
			{
				switch (columnType - 9)
				{
				case 0:
				case 1:
					break;
				default:
					continue;
				}
			}
			boundField.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
		}
	}

	protected override void InitGridViewStyle(GridView grid)
	{
		base.InitGridViewStyle(grid);
		PagerSettings pagerSettings = grid.PagerSettings;
		pagerSettings.Mode = PagerButtons.NextPrevious;
		pagerSettings.Position = PagerPosition.Top;
	}

	private void initToolbar(Toolbar toolbar)
	{
		if (toolbar != null && !toolbar.Initialized)
		{
			SMObjectList cachedObjectListControl = base.CachedObjectListControl;
			if (cachedObjectListControl != null)
			{
				AddDeleteListItemsButton(toolbar, null);
				toolbar.Visible = cachedObjectListControl.Visible;
				toolbar.Initialized = true;
			}
		}
	}

	private static void columnVisibility(GridView grid)
	{
		if (grid == null)
		{
			return;
		}
		for (int i = 1; i < grid.Columns.Count; i = checked(i + 1))
		{
			if (grid.Columns[i].HeaderText.Equals("Category"))
			{
				grid.Columns[i].Visible = false;
			}
		}
	}

	protected override int AddDeleteListItemsButton(Toolbar toolbar, string script)
	{
		SMObjectList cachedObjectListControl = base.CachedObjectListControl;
		if (cachedObjectListControl == null)
		{
			return -1;
		}
		if (string.IsNullOrEmpty(script))
		{
			script = "SmtDelete(null, '" + objectlistSelectionMode + "')";
		}
		string menuText = Resources.GetString("SmtDeleteTitle");
		string empty = string.Empty;
		string accessKey = Resources.GetString("SmtDeleteTitle").Substring(0, 1);
		string width = "120px";
		ToolbarButton toolbarButton = new ToolbarButton(cachedObjectListControl.ID + "SmtDelete", menuText, empty, accessKey, SMObjectList.IconDisabled, empty, null, width, displayState: true, enabledState: true, ToolbarButton.TriState.None);
		toolbarButton.AttachEvent("onclick", script);
		return toolbar.Add(toolbarButton);
	}
}
