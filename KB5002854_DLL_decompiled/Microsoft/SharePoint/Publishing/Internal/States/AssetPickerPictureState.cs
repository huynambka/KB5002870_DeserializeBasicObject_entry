using System;
using System.IO;
using System.Reflection;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.States;

[Obfuscation(Exclude = true, Feature = "all", StripAfterObfuscation = true, ApplyToMembers = true)]
internal class AssetPickerPictureState : AssetPickerBaseState
{
	public override void Configure(SMObjectList objectlist)
	{
		if (objectlist != null && objectlist.Visible)
		{
			base.Configure(objectlist);
			ULS.SendTraceTag(913275234u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Configuring the object list in AssetPickerPictureState");
			try
			{
				((GridView)(object)objectlist.ObjectGridView).PageSize = objectlist.ThumbnailRows;
				objectlist.DataSource.ThumbnailColumns = objectlist.ThumbnailColumns;
				objectlist.DataSource.ThumbnailRows = objectlist.ThumbnailRows;
				objectlist.ObjectGridView.ThumbnailColumns = objectlist.ThumbnailColumns;
				InitGridView((GridView)(object)objectlist.ObjectGridView);
				initToolbar(objectlist.ObjectToolbar);
				InitGridViewStyle((GridView)(object)objectlist.ObjectGridView);
				objectlist.DataSource.ViewName = "PictureLibraryView";
				SPPageContentManager.RegisterStartupScript(objectlist.Page, typeof(AssetPickerPictureState), "AssetPickerPictureState", "g_APD_usingThumbnailMode = true;");
			}
			catch (InvalidDataException ex)
			{
				HandleErrors(objectlist, ex);
			}
			catch (NullReferenceException ex2)
			{
				HandleErrors(objectlist, ex2);
			}
			catch (ArgumentException ex3)
			{
				HandleErrors(objectlist, ex3);
			}
			((BaseDataBoundControl)(object)objectlist.ObjectGridView).DataSourceID = objectlist.DataSource.ID;
		}
	}

	protected override void initToolbar(Toolbar toolbar)
	{
		base.initToolbar(toolbar);
		ToolbarViewSelectionDropdown toolbarViewSelectionDropdown = CreateToolbarSelectionButton(toolbar, string.Empty);
		toolbarViewSelectionDropdown.Text = toolbarViewSelectionDropdown.CurrentViewDisplayName;
		toolbarViewSelectionDropdown.ShowDropDownLabel = false;
		toolbarViewSelectionDropdown.ForceImageSize = false;
		toolbar.Add(toolbarViewSelectionDropdown);
	}

	protected override void InitGridView(GridView grid)
	{
		if (grid == null)
		{
			return;
		}
		grid.Columns.Clear();
		grid.AutoGenerateColumns = false;
		grid.AllowSorting = true;
		grid.AllowPaging = true;
		if (!(grid.Parent is SMObjectList sMObjectList))
		{
			return;
		}
		ObjectSerializer objectSerializer = ObjectSerializer.GetObjectSerializer(sMObjectList.SiteContext, sMObjectList.SmtContext);
		if (objectSerializer != null)
		{
			SPList val = null;
			val = ((!(objectSerializer.Type == "SPFolder")) ? objectSerializer.List : objectSerializer.Web.Lists[objectSerializer.Folder.ContainingDocumentLibrary]);
			string text = val.DefaultView.Title;
			if (!string.IsNullOrEmpty(sMObjectList.ListViewName))
			{
				text = sMObjectList.ListViewName;
			}
			else if (string.IsNullOrEmpty(sMObjectList.ExplicitViewName))
			{
				sMObjectList.ListViewName = string.Empty;
				sMObjectList.ExplicitViewName = DefaultPickerView(HttpContext.Current);
			}
			if (((SPBaseCollection)val.Views[text].ViewFields).Count == 0)
			{
				throw new InvalidDataException(Resources.GetFormattedString("SmtViewHasNoFields", text, val.Title));
			}
			SmtPictureLibraryColumnDefinitionCollection columnDefinitions = new SmtPictureLibraryColumnDefinitionCollection();
			sMObjectList.DataSource.ColumnDefinitions = columnDefinitions;
			SmtPictureLibraryTemplate itemTemplate = new SmtPictureLibraryTemplate();
			for (int i = sMObjectList.DataSource.ColumnDefinitions.MandatoryColumnCount; i < sMObjectList.DataSource.ColumnDefinitions.Count; i = checked(i + 1))
			{
				string externalName = sMObjectList.DataSource.ColumnDefinitions[i];
				string internalName = sMObjectList.DataSource.ColumnDefinitions.GetInternalName(externalName);
				TemplateField templateField = new TemplateField();
				templateField.HeaderText = internalName;
				templateField.ItemTemplate = itemTemplate;
				templateField.ShowHeader = false;
				templateField.FooterText = string.Empty;
				grid.Columns.Add(templateField);
			}
		}
	}

	protected override void InitGridViewStyle(GridView grid)
	{
		if (grid.Parent is SMObjectList sMObjectList)
		{
			grid.AutoGenerateSelectButton = false;
			grid.EnableSortingAndPagingCallbacks = false;
			grid.AllowPaging = true;
			grid.Attributes.Add("border", "0");
			grid.GridLines = GridLines.None;
			grid.BorderWidth = new Unit(0.0, UnitType.Pixel);
			grid.BorderStyle = BorderStyle.None;
			grid.Width = new Unit(100.0, UnitType.Percentage);
			grid.CellSpacing = 2;
			grid.CellPadding = 1;
			grid.Visible = sMObjectList.Visible;
			PagerSettings pagerSettings = ((GridView)(object)sMObjectList.ObjectGridView).PagerSettings;
			pagerSettings.NextPageImageUrl = CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/plplay1.gif");
			pagerSettings.PreviousPageImageUrl = CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/plplayr1.gif");
			pagerSettings.FirstPageImageUrl = CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/plprev1.gif");
			pagerSettings.LastPageImageUrl = CommonUtilities.PrependContextLayoutsFolderWithStartSlash("images/plnext1.gif");
			pagerSettings.Mode = PagerButtons.NextPreviousFirstLast;
			pagerSettings.Position = PagerPosition.Bottom;
			grid.ShowHeader = false;
			grid.RowStyle.CssClass = sMObjectList.DetailCssClass;
			grid.AlternatingRowStyle.CssClass = sMObjectList.DetailCssClass;
			grid.EmptyDataText = Resources.GetString("AssetPickerEmptyContainerText");
			grid.EmptyDataRowStyle.CssClass = "ms-assetpicker-emptydatatext";
			grid.ShowFooter = false;
		}
	}

	internal static string DefaultPickerView(HttpContext currentContext)
	{
		if (AssetPickerHelpers.IsSelectingImages(currentContext))
		{
			return "AssetPickerThumbnailsExplicitView";
		}
		return "AssetPickerDefaultDetailsExplicitView";
	}
}
