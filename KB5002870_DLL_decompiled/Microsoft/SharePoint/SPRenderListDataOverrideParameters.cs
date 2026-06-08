using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "AD0885E6-0F16-4694-9397-058C65376FB7", ValueObject = true, Name = "RenderListDataOverrideParameters")]
public class SPRenderListDataOverrideParameters
{
	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string CascDelWarnMessage { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string DrillDown { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string GroupString { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string HasOverrideSelectCommand { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string Field { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FieldInternalName { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string Filter { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterData { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterData1 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterData2 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterData3 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterData4 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterData5 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterData6 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterData7 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterData8 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterData9 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterData10 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterField { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterField1 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterField2 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterField3 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterField4 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterField5 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterField6 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterField7 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterField8 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterField9 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterField10 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterFields { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterFields1 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterFields2 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterFields3 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterFields4 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterFields5 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterFields6 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterFields7 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterFields8 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterFields9 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterFields10 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterValue { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterValue1 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterValue2 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterValue3 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterValue4 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterValue5 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterValue6 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterValue7 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterValue8 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterValue9 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterValue10 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterValues { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterValues1 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterValues2 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterValues3 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterValues4 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterValues5 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterValues6 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterValues7 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterValues8 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterValues9 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterValues10 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterLookupId { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterLookupId1 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterLookupId2 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterLookupId3 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterLookupId4 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterLookupId5 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterLookupId6 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterLookupId7 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterLookupId8 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterLookupId9 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterLookupId10 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterOp { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterOp1 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterOp2 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterOp3 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterOp4 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterOp5 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterOp6 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterOp7 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterOp8 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterOp9 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string FilterOp10 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string ID { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string InplaceSearchQuery { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string InplaceFullListSearch { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string IsCSR { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string CustomAction { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string IsGroupRender { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string IsXslView { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	[PoundPercentUnsafe(ID = "4824f412-31d0-4068-80f1-6102269c6205", AlternateNotImplemented = true)]
	public string ListViewPageUrl { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string OverrideScope { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string OverrideSelectCommand { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string PageFirstRow { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string PageLastRow { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string RootFolder { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string SortField { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string SortField1 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string SortField2 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string SortField3 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string SortField4 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string SortField5 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string SortField6 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string SortField7 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string SortField8 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string SortField9 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string SortField10 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string SortDir { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string SortDir1 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string SortDir2 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string SortDir3 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string SortDir4 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string SortDir5 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string SortDir6 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string SortDir7 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string SortDir8 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string SortDir9 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string SortDir10 { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string View { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string ViewPath { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string ViewCount { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string ViewId { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string WebPartId { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string SortFields { get; set; }

	[ClientCallableProperty(RESTfulUseRawQueryStringValue = true)]
	public string SortFieldValues { get; set; }
}
