using System.Reflection;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.States;

[Obfuscation(Exclude = true, Feature = "all", StripAfterObfuscation = true, ApplyToMembers = true)]
internal class AssetPickerContainerState : AssetPickerBaseState
{
	public override void Configure(SMObjectList objectlist)
	{
		base.SelectionFormatMask = "<input type=\"checkbox\" Name=\"SMItem\" ID=\"{0}\" Value=\"{0}\" style=\"DISPLAY: NONE\">";
		base.HideSelectAllFormatMask = true;
		ULS.SendTraceTag(913275233u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Configuring the object list in AssetPickerContainerState");
		base.Configure(objectlist);
		if (objectlist != null)
		{
			objectlist.DataSource.ViewName = "ContainerView";
			InitGridView((GridView)(object)objectlist.ObjectGridView);
			((BaseDataBoundControl)(object)objectlist.ObjectGridView).DataSourceID = objectlist.DataSource.ID;
			columnVisibility((GridView)(object)objectlist.ObjectGridView);
			InitGridViewStyle((GridView)(object)objectlist.ObjectGridView);
		}
	}

	protected override void InitGridView(GridView grid)
	{
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Invalid comparison between Unknown and I4
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Invalid comparison between Unknown and I4
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Expected I4, but got Unknown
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
		SmtAssetPickerImageTemplate itemTemplate = new SmtAssetPickerImageTemplate();
		SmtTypeImageHeaderTemplate smtTypeImageHeaderTemplate = new SmtTypeImageHeaderTemplate();
		sMObjectList.DataSource.ColumnDefinitions = new SmtContainerColumnDefinitionCollection();
		for (int i = sMObjectList.DataSource.ColumnDefinitions.MandatoryColumnCount; i < sMObjectList.DataSource.ColumnDefinitions.Count; i = checked(i + 1))
		{
			string text = sMObjectList.DataSource.ColumnDefinitions[i];
			string internalName = sMObjectList.DataSource.ColumnDefinitions.GetInternalName(text);
			if (internalName.Equals("TypeImage"))
			{
				TemplateField templateField = new TemplateField();
				templateField.HeaderText = text;
				smtTypeImageHeaderTemplate.Text = text;
				templateField.HeaderTemplate = smtTypeImageHeaderTemplate;
				templateField.ItemTemplate = itemTemplate;
				templateField.ShowHeader = true;
				templateField.FooterText = string.Empty;
				grid.Columns.Add(templateField);
				continue;
			}
			BoundField boundField = new BoundField();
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
					goto IL_0149;
				}
			}
			boundField.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
			goto IL_0149;
			IL_0149:
			boundField.ItemStyle.VerticalAlign = VerticalAlign.Bottom;
			boundField.NullDisplayText = string.Empty;
			boundField.ReadOnly = false;
			boundField.ShowHeader = true;
			boundField.FooterText = string.Empty;
			boundField.HtmlEncode = true;
			grid.Columns.Add(boundField);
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
		}
	}
}
