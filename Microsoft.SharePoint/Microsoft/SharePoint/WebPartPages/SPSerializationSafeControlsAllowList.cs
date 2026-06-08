using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x0200301A RID: 12314
	public class SPSerializationSafeControlsAllowList
	{
		// Token: 0x04018F86 RID: 102278
		public static readonly HashSet<string> allowList = new HashSet<string>
		{
			"Microsoft.Office.Project.PWA.GridStructs.XmlGridSortColumn", "Microsoft.Office.Server.Internal.Charting.Data.ChartDataBindingCollection", "Microsoft.Office.Server.Internal.Charting.Data.DataBinding", "Microsoft.Office.Server.Internal.Charting.Data.DataParameter", "Microsoft.Office.Server.Internal.Charting.Data.DataParameterCollection", "Microsoft.Office.Server.Internal.Charting.Data.DataSourceBdc", "Microsoft.Office.Server.Internal.Charting.Data.DataSourceExcelService", "Microsoft.Office.Server.Internal.Charting.Data.DataSourceWebList", "Microsoft.Office.Server.Internal.Charting.Data.DataSourceWebPartTable", "Microsoft.Office.Server.Search.WebControls.ServerIncludeScript",
			"Microsoft.Office.Server.WebControls.ChartDataBinding", "Microsoft.Office.Server.WebControls.SeriesDataBinding", "Microsoft.Office.Server.WebControls.SeriesDataBindingCollection", "Microsoft.PerformancePoint.Scorecards.ProviderConsumerTransformations", "Microsoft.PerformancePoint.Scorecards.TransformerConfigurationRecord", "Microsoft.PerformancePoint.Scorecards.TransformConditionalVisibilityRecord", "Microsoft.PerformancePoint.Scorecards.TransformProviderConsumerRecord", "Microsoft.SharePoint.Portal.WebControls.Filter", "Microsoft.SharePoint.Portal.WebControls.FilterValuePairCollection", "Microsoft.SharePoint.Portal.WebControls.ProjectSummaryPanelConfig",
			"Microsoft.SharePoint.Portal.WebControls.View", "Microsoft.SharePoint.Publishing.WebControls.VideoRendition", "Microsoft.SharePoint.SPFieldLookupValue", "Microsoft.SharePoint.WebPartPages.SPConnectionsAttachedPropertyData", "System.Collections.Generic.Dictionary`2[System.String,<>f__AnonymousType42`4[System.String,System.String,System.String,System.Boolean]]", "System.Collections.Generic.Dictionary`2[System.String,System.Int32]", "System.Collections.Generic.Dictionary`2[System.String,System.Object]", "System.Collections.Generic.Dictionary`2[System.String,System.String]", "System.Collections.Generic.GenericEqualityComparer`1[System.String]", "System.Collections.Generic.IDictionary`2[System.String,System.String]",
			"System.Collections.Generic.KeyValuePair`2[System.String,<>f__AnonymousType42`4[System.String,System.String,System.String,System.Boolean]]", "System.Collections.Generic.KeyValuePair`2[System.String,System.Int32]", "System.Collections.Generic.KeyValuePair`2[System.String,System.Object]", "System.Collections.Generic.KeyValuePair`2[System.String,System.String]", "System.Collections.Generic.List`1[Microsoft.Office.Server.Search.WebControls.ServerIncludeScript]", "System.Collections.Generic.List`1[Microsoft.PerformancePoint.Scorecards.TransformProviderConsumerRecord]", "System.Collections.Generic.List`1[Microsoft.SharePoint.Portal.WebControls.Filter]", "System.Collections.Generic.List`1[Microsoft.SharePoint.Portal.WebControls.ProjectSummaryPanelConfig]", "System.Collections.Generic.List`1[Microsoft.SharePoint.Publishing.WebControls.VideoRendition]", "System.Collections.Generic.List`1[Microsoft.SharePoint.SPFieldLookupValue]",
			"System.Collections.Generic.List`1[System.String]", "System.Collections.ICollection", "System.Collections.IComparer", "System.Collections.IHashCodeProvider", "System.Collections.Specialized.StringDictionary", "System.Int64", "System.UInt16", "System.UInt32", "System.Uri", "System.Web.UI.WebControls.WebParts.IWebPartTable"
		};

		// Token: 0x04018F87 RID: 102279
		public static ReadOnlyCollection<string> customizedAllowList = SPFarm.Local.GetGenericAllowedListValues(SPFarm.SPSerializationCustomizedAllowListListName);
	}
}
