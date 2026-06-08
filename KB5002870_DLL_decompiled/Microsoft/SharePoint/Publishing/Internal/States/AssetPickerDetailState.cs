using System.IO;
using System.Reflection;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.States;

[Obfuscation(Exclude = true, Feature = "all", StripAfterObfuscation = true, ApplyToMembers = true)]
internal class AssetPickerDetailState : AssetPickerBaseState
{
	public override void Configure(SMObjectList objectlist)
	{
		if (objectlist != null && objectlist.Visible)
		{
			base.SelectionFormatMask = "<input type=\"checkbox\" Name=\"SMItem\" ID=\"{0}\" Value=\"{0}\" style=\"DISPLAY: NONE\">";
			base.HideSelectAllFormatMask = true;
			base.Configure(objectlist);
			ULS.SendTraceTag(913275237u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Configuring the object list in AssetPickerDetailState");
			try
			{
				objectlist.DataSource.ViewName = "ListItemView";
				InitGridView((GridView)(object)objectlist.ObjectGridView);
				initToolbar(objectlist.ObjectToolbar);
				InitGridViewStyle((GridView)(object)objectlist.ObjectGridView);
				columnVisibility((GridView)(object)objectlist.ObjectGridView);
			}
			catch (InvalidDataException ex)
			{
				HandleErrors(objectlist, ex);
			}
			((BaseDataBoundControl)(object)objectlist.ObjectGridView).DataSourceID = objectlist.DataSource.ID;
		}
	}

	protected override void InitGridView(GridView grid)
	{
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Invalid comparison between Unknown and I4
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Invalid comparison between Unknown and I4
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Invalid comparison between Unknown and I4
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Expected I4, but got Unknown
		if (grid == null)
		{
			return;
		}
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
			sMObjectList.ExplicitViewName = AssetPickerPictureState.DefaultPickerView(HttpContext.Current);
		}
		if (((SPBaseCollection)val.Views[text].ViewFields).Count == 0)
		{
			throw new InvalidDataException(Resources.GetFormattedString("SmtViewHasNoFields", text, val.Title));
		}
		SmtColumnDefinitionCollection smtColumnDefinitionCollection = ((!("AssetPickerDefaultDetailsExplicitView" == sMObjectList.ExplicitViewName) || !SmtAssetPickerDefaultColumnDefinitionCollection.CanSupportDocumentDetails(val)) ? ((SmtColumnDefinitionCollection)new SmtListColumnDefinitionCollection(val, text)) : ((SmtColumnDefinitionCollection)new SmtAssetPickerDefaultColumnDefinitionCollection(val, AssetPickerHelpers.IsSelectingImages(HttpContext.Current))));
		sMObjectList.DataSource.ColumnDefinitions = smtColumnDefinitionCollection;
		SmtAssetPickerImageTemplate itemTemplate = new SmtAssetPickerImageTemplate();
		SmtTypeImageHeaderTemplate smtTypeImageHeaderTemplate = new SmtTypeImageHeaderTemplate();
		for (int i = sMObjectList.DataSource.ColumnDefinitions.MandatoryColumnCount; i < sMObjectList.DataSource.ColumnDefinitions.Count; i = checked(i + 1))
		{
			string text2 = sMObjectList.DataSource.ColumnDefinitions[i];
			string internalName = sMObjectList.DataSource.ColumnDefinitions.GetInternalName(text2);
			if (internalName.Equals("TypeImage") || internalName.Equals("DocIcon"))
			{
				TemplateField templateField = new TemplateField();
				templateField.HeaderText = text2;
				smtTypeImageHeaderTemplate.Text = text2;
				templateField.HeaderTemplate = smtTypeImageHeaderTemplate;
				templateField.ItemTemplate = itemTemplate;
				templateField.ShowHeader = true;
				templateField.FooterText = string.Empty;
				grid.Columns.Add(templateField);
				continue;
			}
			BoundField boundField = new BoundField();
			boundField.HeaderText = text2;
			boundField.DataField = internalName;
			boundField.SortExpression = internalName;
			boundField.NullDisplayText = string.Empty;
			boundField.ReadOnly = false;
			boundField.ShowHeader = true;
			SPFieldType columnType = sMObjectList.DataSource.ColumnDefinitions.GetColumnType(text2);
			if ((int)columnType != 1 && (int)columnType != 5)
			{
				switch (columnType - 9)
				{
				case 0:
				case 1:
					break;
				default:
					goto IL_0270;
				}
			}
			boundField.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
			goto IL_0270;
			IL_0270:
			boundField.FooterText = string.Empty;
			boundField.HtmlEncode = false;
			if ((int)smtColumnDefinitionCollection.GetColumnType(text2) == 2)
			{
				boundField.HtmlEncode = true;
			}
			grid.Columns.Add(boundField);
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
		}
	}
}
