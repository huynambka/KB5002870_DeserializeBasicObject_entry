using System;
using Microsoft.Office.Project.DataEdit.Contours;

namespace Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency;

internal interface IResourceNodeConsistency
{
	bool IsDirty { get; set; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Resource, 0, "guid", "RES_UID")]
	Guid guid { get; set; }

	Guid entRscGuid { get; set; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Resource, 1, "dtFrom", "RES_AVAIL_FROM")]
	DateTime dtFrom { get; set; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Resource, 2, "dtTo", "RES_AVAIL_TO")]
	DateTime dtTo { get; set; }

	double costRegular { get; set; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Resource, 3, "fCostIsValid", "RES_COST_IS_VALID")]
	bool fCostIsValid { get; set; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Resource, 4, "bookingType", "RES_BOOKING_TYPE")]
	short bookingType { get; set; }

	CturRate rateTableA { get; set; }

	CturRate rateTableB { get; set; }

	CturRate rateTableC { get; set; }

	CturRate rateTableD { get; set; }

	CturRate rateTableE { get; set; }

	string name { get; set; }

	bool isEnt { get; set; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Resource, 5, "isTeam", "RES_IS_TEAM")]
	bool isTeam { get; set; }

	[NodeConsistencyData(NodeConsistencyDataTypes.Resource, 6, "defaultOwnerGuid", "RES_DEF_ASSN_OWNER")]
	Guid defaultOwnerGuid { get; set; }
}
