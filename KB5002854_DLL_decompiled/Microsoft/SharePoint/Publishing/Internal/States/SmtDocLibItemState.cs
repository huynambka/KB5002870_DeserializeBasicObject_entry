using System;
using System.IO;
using System.Reflection;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.States;

[Obfuscation(Exclude = true, Feature = "all", StripAfterObfuscation = true, ApplyToMembers = true)]
internal class SmtDocLibItemState : SmtState
{
	public override void Configure(SMObjectList objectlist)
	{
		//IL_0090: Expected O, but got Unknown
		ULS.SendTraceTag(876114788u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Verbose, "SmtDocLibItemState.Configure");
		if (objectlist != null)
		{
			base.Configure(objectlist);
			try
			{
				objectlist.ListViewName = SmtState.NewListViewName(objectlist);
				initToolbar(objectlist.ObjectToolbar);
				InitGridView((GridView)(object)objectlist.ObjectGridView);
				InitGridViewStyle((GridView)(object)objectlist.ObjectGridView);
				columnVisibility((GridView)(object)objectlist.ObjectGridView);
				objectlist.DataSource.ViewName = "ListItemView";
			}
			catch (InvalidDataException ex)
			{
				HandleErrors(objectlist, ex);
				((BaseDataBoundControl)(object)objectlist.ObjectGridView).DataSourceID = objectlist.DataSource.ID;
			}
			catch (SPException ex2)
			{
				SPException ex3 = ex2;
				HandleErrors(objectlist, (Exception)(object)ex3);
			}
			catch (NullReferenceException ex4)
			{
				HandleErrors(objectlist, ex4);
			}
			catch (ArgumentException ex5)
			{
				HandleErrors(objectlist, ex5);
			}
			((BaseDataBoundControl)(object)objectlist.ObjectGridView).DataSourceID = objectlist.DataSource.ID;
		}
	}

	private void initToolbar(Toolbar toolbar)
	{
		if (toolbar == null || toolbar.Initialized)
		{
			return;
		}
		SMObjectList cachedObjectListControl = base.CachedObjectListControl;
		if (cachedObjectListControl != null)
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
			if (((SPSecurableObject)objectSerializer.List).DoesUserHavePermissions((SPBasePermissions)2))
			{
				AddButton(toolbar, "UpLoadFile");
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
		SPList contextList = SmtState.GetContextList(cachedObjectListControl);
		string listViewName = cachedObjectListControl.ListViewName;
		if (contextList == null)
		{
			throw new InvalidDataException("Null List Context");
		}
		if (((SPBaseCollection)contextList.Views[listViewName].ViewFields).Count == 0)
		{
			throw new InvalidDataException(Resources.GetFormattedString("SmtViewHasNoFields", listViewName, contextList.Title));
		}
		SmtTypeImageTemplate itemTemplate = new SmtTypeImageTemplate();
		SmtListColumnDefinitionCollection columnDefinitions = new SmtListColumnDefinitionCollection(contextList, listViewName);
		cachedObjectListControl.DataSource.ColumnDefinitions = columnDefinitions;
		for (int i = cachedObjectListControl.DataSource.ColumnDefinitions.MandatoryColumnCount; i < cachedObjectListControl.DataSource.ColumnDefinitions.Count; i = checked(i + 1))
		{
			string text = cachedObjectListControl.DataSource.ColumnDefinitions[i];
			string internalName = cachedObjectListControl.DataSource.ColumnDefinitions.GetInternalName(text);
			if (internalName.Equals("TypeImage") || internalName.Equals("DocIcon"))
			{
				TemplateField templateField = new TemplateField();
				templateField.HeaderText = text;
				templateField.SortExpression = internalName;
				templateField.ItemTemplate = itemTemplate;
				templateField.ShowHeader = true;
				templateField.FooterText = string.Empty;
				grid.Columns.Add(templateField);
			}
			else
			{
				SmtState.AddBoundField(grid, internalName, text, cachedObjectListControl.DataSource.ColumnDefinitions);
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
			else if (grid.Columns[i].HeaderText.Equals(Resources.GetString("SmtOLContainerTypeId")))
			{
				grid.Columns[i].Visible = false;
			}
		}
	}
}
