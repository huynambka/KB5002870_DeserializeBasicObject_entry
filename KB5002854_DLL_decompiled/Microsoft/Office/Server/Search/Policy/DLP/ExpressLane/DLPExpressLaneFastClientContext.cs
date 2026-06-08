using System;
using Microsoft.Office.Server.Search.DataLossPrevention.Common;

namespace Microsoft.Office.Server.Search.Policy.DLP.ExpressLane;

internal class DLPExpressLaneFastClientContext
{
	private static MsodsTenantIdGetter TenantIdMap = new MsodsTenantIdGetter();

	private Guid _subscriptionId = Guid.Empty;

	private Guid _tenantId = Guid.Empty;

	public string RecordPath { get; private set; }

	public Guid TenantId
	{
		get
		{
			if (_tenantId == Guid.Empty)
			{
				_tenantId = TenantIdMap.GetMsodsTenantId(_subscriptionId);
			}
			return _tenantId;
		}
	}

	public DLPExpressLaneFastClientContext(Guid subscriptionId, string recordPath)
	{
		_subscriptionId = subscriptionId;
		RecordPath = recordPath;
	}
}
