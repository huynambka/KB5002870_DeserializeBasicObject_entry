using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Turtle;

internal class RequestCollection
{
	private Dictionary<DDLType, Dictionary<ObjectType, List<DDLRequest>>> requests;

	internal DDLRequest ModelAlter { get; private set; }

	internal Dictionary<ObjectType, List<DDLRequest>> CreateRequests => requests[DDLType.Create];

	internal Dictionary<ObjectType, List<DDLRequest>> AlterRequests => requests[DDLType.Alter];

	internal Dictionary<ObjectType, List<DDLRequest>> RenameRequests => requests[DDLType.Rename];

	internal Dictionary<ObjectType, List<DDLRequest>> RefreshRequests => requests[DDLType.Refresh];

	internal RequestCollection()
	{
		requests = new Dictionary<DDLType, Dictionary<ObjectType, List<DDLRequest>>>();
		requests.Add(DDLType.Create, new Dictionary<ObjectType, List<DDLRequest>>());
		requests.Add(DDLType.Alter, new Dictionary<ObjectType, List<DDLRequest>>());
		requests.Add(DDLType.Rename, new Dictionary<ObjectType, List<DDLRequest>>());
		requests.Add(DDLType.Refresh, new Dictionary<ObjectType, List<DDLRequest>>());
	}

	internal void Add(DDLRequest req)
	{
		if (req.objectType == ObjectType.Model && req.ddlType == DDLType.Alter)
		{
			Util.Verify(ModelAlter == null);
			ModelAlter = req;
			return;
		}
		if (!requests[req.ddlType].TryGetValue(req.objectType, out var value))
		{
			value = new List<DDLRequest>();
			requests[req.ddlType].Add(req.objectType, value);
		}
		value.Add(req);
	}
}
