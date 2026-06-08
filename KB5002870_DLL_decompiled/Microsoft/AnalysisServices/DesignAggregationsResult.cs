using System.Runtime.InteropServices;
using System.Xml;

namespace Microsoft.AnalysisServices;

[Guid("6B4FFA32-01BF-45C7-9D10-D6BB10EB21AF")]
public sealed class DesignAggregationsResult
{
	private int steps;

	private long time;

	private double optimization;

	private long storage;

	private long aggregationCount;

	private bool lastStep;

	public int Steps => steps;

	public long Time => time;

	public double Optimization => optimization;

	public long Storage => storage;

	public long AggregationCount => aggregationCount;

	public bool LastStep => lastStep;

	internal DesignAggregationsResult(XmlReader reader)
	{
		reader.ReadStartElement("row", "urn:schemas-microsoft-com:xml-analysis:rowset");
		reader.ReadStartElement("Steps");
		steps = reader.ReadContentAsInt();
		reader.ReadEndElement();
		reader.ReadStartElement("Time");
		time = reader.ReadContentAsLong();
		reader.ReadEndElement();
		reader.ReadStartElement("Optimization");
		optimization = reader.ReadContentAsDouble();
		reader.ReadEndElement();
		reader.ReadStartElement("Storage");
		storage = (long)reader.ReadContentAsDouble();
		reader.ReadEndElement();
		reader.ReadStartElement("Aggregations");
		aggregationCount = reader.ReadContentAsLong();
		reader.ReadEndElement();
		reader.ReadStartElement("LastStep");
		lastStep = reader.ReadContentAsBoolean();
		reader.ReadEndElement();
		reader.ReadEndElement();
	}
}
