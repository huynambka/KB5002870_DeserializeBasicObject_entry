using System;
using System.Reflection;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.States;

[Obfuscation(Exclude = true, Feature = "all", StripAfterObfuscation = true, ApplyToMembers = true)]
internal class SmtContainerState : SmtState
{
	public override void Configure(SMObjectList objectlist)
	{
		//IL_0063: Expected O, but got Unknown
		ULS.SendTraceTag(876114786u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SmtContainerState.Configure");
		base.Configure(objectlist);
		if (objectlist != null)
		{
			try
			{
				initToolbar(objectlist.ObjectToolbar);
				objectlist.DataSource.ViewName = "ContainerView";
				InitGridView((GridView)(object)objectlist.ObjectGridView);
				InitGridViewStyle((GridView)(object)objectlist.ObjectGridView);
				columnVisibility((GridView)(object)objectlist.ObjectGridView);
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				HandleErrors(objectlist, (Exception)(object)ex2);
			}
			catch (NullReferenceException ex3)
			{
				HandleErrors(objectlist, ex3);
			}
			catch (ArgumentException ex4)
			{
				HandleErrors(objectlist, ex4);
			}
			((BaseDataBoundControl)(object)objectlist.ObjectGridView).DataSourceID = objectlist.DataSource.ID;
		}
	}

	protected override void InitGridView(GridView grid)
	{
		if (grid == null)
		{
			return;
		}
		base.InitGridView(grid);
		SMObjectList cachedObjectListControl = base.CachedObjectListControl;
		if (cachedObjectListControl == null)
		{
			return;
		}
		ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(cachedObjectListControl.SiteContext, cachedObjectListControl.SmtContext);
		if (objectSerializer == null)
		{
			return;
		}
		SmtTypeImageTemplate itemTemplate = new SmtTypeImageTemplate();
		cachedObjectListControl.DataSource.ColumnDefinitions = new SmtContainerColumnDefinitionCollection();
		for (int i = cachedObjectListControl.DataSource.ColumnDefinitions.MandatoryColumnCount; i < cachedObjectListControl.DataSource.ColumnDefinitions.Count; i = checked(i + 1))
		{
			string text = cachedObjectListControl.DataSource.ColumnDefinitions[i];
			string internalName = cachedObjectListControl.DataSource.ColumnDefinitions.GetInternalName(text);
			if (internalName.Equals("TypeImage"))
			{
				TemplateField templateField = new TemplateField();
				templateField.ItemTemplate = itemTemplate;
				templateField.ShowHeader = true;
				templateField.HeaderText = text;
				templateField.SortExpression = internalName;
				templateField.FooterText = string.Empty;
				grid.Columns.Add(templateField);
			}
			else
			{
				SmtState.AddBoundField(grid, internalName, text, cachedObjectListControl.DataSource.ColumnDefinitions);
			}
		}
	}

	private void initToolbar(Toolbar toolbar)
	{
		SMObjectList cachedObjectListControl = base.CachedObjectListControl;
		if (cachedObjectListControl != null && !toolbar.Initialized)
		{
			objectlistSelectionMode = ((cachedObjectListControl.SecondaryPurpose == "SmtViewRelatedSource" && cachedObjectListControl.IsParentPageInRelatedMode) ? "SMRadioItem" : "SMItem");
			ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(cachedObjectListControl.SiteContext, cachedObjectListControl.SmtContext);
			if (!objectSerializer.IsAtRoot)
			{
				AddButton(toolbar, "Up");
			}
			if (string.IsNullOrEmpty(cachedObjectListControl.SourceParameter))
			{
				cachedObjectListControl.SourceParameter = cachedObjectListControl.SmtContextManager.BuildSourceQuery(cachedObjectListControl.SmtContext, smtContextExpanded: true);
			}
			SPWeb web = objectSerializer.Web;
			if (((SPSecurableObject)web).DoesUserHavePermissions((SPBasePermissions)8390656))
			{
				AddButton(toolbar, "NewContainer");
			}
			ToolBarDropDownItem toolBarDropDownItem = new ToolBarDropDownItem();
			toolBarDropDownItem.ID = "_Move";
			toolBarDropDownItem.Text = Resources.GetString("SmtMoveTitle");
			toolBarDropDownItem.ImageUrl = SMObjectList.IconMove;
			toolBarDropDownItem.Description = Resources.GetString("SmtMoveDescription");
			toolBarDropDownItem.ClientOnClickScript = "SmtToolbarMove('" + cachedObjectListControl.UniqueID + "' , '" + objectlistSelectionMode + "')";
			base.ActionItems.Add(toolBarDropDownItem);
			AddButton(toolbar, "SmtAction");
			AddButton(toolbar, "Settings");
			AddButton(toolbar, "ViewRelated");
			AddButton(toolbar, "ViewSelection");
			toolbar.Visible = cachedObjectListControl.Visible;
			toolbar.Initialized = true;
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
			if (grid.Columns[i].HeaderText.Equals(Resources.GetString("SmtOLContainerTypeId")))
			{
				grid.Columns[i].Visible = false;
			}
			else if (grid.Columns[i].HeaderText.Equals("Category"))
			{
				grid.Columns[i].Visible = false;
			}
			else if (grid.Columns[i].HeaderText.Equals("CreatedBy"))
			{
				grid.Columns[i].Visible = false;
			}
		}
	}
}
