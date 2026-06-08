using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.SharePoint.JSGrid;

namespace Microsoft.Office.Project.Server.BusinessLayer.PortfolioAnalysis;

internal abstract class PlannerNonViewQueryInfo : TableQueryInfo
{
	private IEnumerable<FieldDataElement> gridFields;

	private string serverCurrency;

	private TextConverter textConverter;

	public override string CostCustomFieldCurrency => serverCurrency;

	public override string CustomFieldTableName => Name;

	public override FieldOrderCollection DefaultSort => new FieldOrderCollection((IEnumerable<string>)new string[1] { Planner.RoleNameColumnName });

	protected override IEnumerable<Entity> Entities => new List<Entity>();

	public sealed override IEnumerable<FieldDataElement> Fields
	{
		get
		{
			if (gridFields == null)
			{
				gridFields = BuildFields();
			}
			return gridFields;
		}
	}

	public override bool GanttEnabled => false;

	public override bool HierarchyEnabled => false;

	public override bool LinksEnabled => false;

	public TextConverter TextConverter => textConverter;

	protected override IEnumerable<string> TableNames => new List<string>();

	public PlannerNonViewQueryInfo(IPlatformContext context)
		: base(context, DataStoreEnum.PublishedStore)
	{
		serverCurrency = new Admin(base.Context).GetServerCurrency();
		textConverter = new TextConverter(context);
		textConverter.SetCurrency(serverCurrency);
		textConverter.Cost.MultiplierEnabled = false;
	}

	protected abstract IEnumerable<FieldDataElement> BuildFields();

	public override TextConverter GetTextConvForRecord(DataRow row)
	{
		return textConverter;
	}

	protected abstract IEnumerable<GridColumn> InitializeGridColumns();

	public virtual GridSerializer InitializeGridSerializer(FieldOrderCollection sortOrder, ViewPropertyGroup viewProperties)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (sortOrder == null || ((List<FieldOrder>)(object)sortOrder).Count == 0)
		{
			sortOrder = ((viewProperties != null && !string.IsNullOrEmpty(viewProperties.SortBy)) ? new FieldOrderCollection((IEnumerable<string>)new string[1] { viewProperties.SortBy }, (IEnumerable<bool>)new bool[1] { viewProperties.SortByOrder > 0 }) : new FieldOrderCollection());
		}
		JsGridSerializerArguments jsGridSerializerArguments = new JsGridSerializerArguments();
		jsGridSerializerArguments.SortColumnNames = ((IEnumerable<FieldOrder>)sortOrder).Select((FieldOrder item) => item.FieldKey).ToArray();
		jsGridSerializerArguments.SortColumnOrders = ((IEnumerable<FieldOrder>)sortOrder).Select((FieldOrder item) => item.IsDescending).ToArray();
		jsGridSerializerArguments.SerializeStyles = true;
		jsGridSerializerArguments.SerializeUnfilteredHierarchy = false;
		jsGridSerializerArguments.SerializeLookupTableInfo = false;
		jsGridSerializerArguments.ShowTimeWithDates = false;
		jsGridSerializerArguments.RowFilterXml = null;
		JsGridSerializerArguments gridSerializerArgs = jsGridSerializerArguments;
		ProjectGridSerializerPopulator projectGridSerializerPopulator = new ProjectGridSerializerPopulator(this, viewProperties, gridSerializerArgs);
		projectGridSerializerPopulator.PopulateSerializer();
		GridSerializer serializer = projectGridSerializerPopulator.Serializer;
		serializer.GridColumns = InitializeGridColumns();
		return serializer;
	}
}
