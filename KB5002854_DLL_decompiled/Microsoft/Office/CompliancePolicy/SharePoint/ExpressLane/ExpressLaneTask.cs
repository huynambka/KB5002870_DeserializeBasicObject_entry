using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.CompliancePolicy.SharePoint.ExpressLane;

public abstract class ExpressLaneTask
{
	private SPContentDatabase contentDatabase;

	public SPContentDatabase ContentDatabase => contentDatabase;

	public Guid CorrelationId { get; set; }

	public Guid TenantId { get; set; }

	public ExpressLaneTask(SPContentDatabase contentDatabase)
	{
		this.contentDatabase = contentDatabase;
	}

	public abstract void Execute();
}
