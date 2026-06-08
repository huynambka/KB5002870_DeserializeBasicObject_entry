using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync;

internal class QuotaDataPoint : BaseTelemetryDataPoint
{
	public enum Key
	{
		UserName,
		ListID,
		QuotaState
	}

	protected override string DataPointName => "QuotaTelemetry";

	public void AddDataPoints(Key DataPointKey, string DataPointValue)
	{
		AddDataPoints(DataPointKey.ToString(), DataPointValue);
	}

	public void AddDataPoints(Dictionary<Key, string> DataPoints)
	{
		m_BaseDataPoints = DataPoints.ToDictionary((KeyValuePair<Key, string> k) => k.Key.ToString(), (KeyValuePair<Key, string> k) => k.Value);
	}

	public override void WriteDataPointToLog()
	{
		string output = BuildTelemetryLogEntry();
		ULS.SendTraceTag(4485205u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, output);
	}
}
