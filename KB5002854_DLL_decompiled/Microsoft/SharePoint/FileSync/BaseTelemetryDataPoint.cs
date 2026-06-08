using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Microsoft.SharePoint.FileSync;

internal abstract class BaseTelemetryDataPoint : ISyncTelementry
{
	protected const string DataPointBeginDelimitor = "[";

	protected const string DataPointEndDelimitor = "]";

	protected const string ValueDelimitor = ":";

	protected Dictionary<string, string> m_BaseDataPoints;

	protected abstract string DataPointName { get; }

	protected virtual void AddDataPoints(Dictionary<string, string> DataPoints)
	{
		m_BaseDataPoints = DataPoints;
	}

	protected virtual void AddDataPoints(string DataPointKey, string DataPointValue)
	{
		if (m_BaseDataPoints == null)
		{
			m_BaseDataPoints = new Dictionary<string, string>();
		}
		m_BaseDataPoints[DataPointKey] = DataPointValue;
	}

	public virtual string UserName()
	{
		return TelemetryHelper.UserName();
	}

	public abstract void WriteDataPointToLog();

	protected virtual string BuildTelemetryLogEntry()
	{
		string value = DataPointName + ":";
		List<string> list = m_BaseDataPoints.Keys.ToList();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(value);
		foreach (string item in list)
		{
			stringBuilder.Append("[");
			stringBuilder.Append(item.ToString());
			stringBuilder.Append(":");
			stringBuilder.Append(m_BaseDataPoints[item]);
			stringBuilder.Append("]");
		}
		return stringBuilder.ToString();
	}
}
