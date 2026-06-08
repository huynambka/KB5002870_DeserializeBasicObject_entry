using System;
using System.Xml;

namespace Microsoft.AnalysisServices.Core;

internal class TraceBody : MajorObjectBody
{
	public string logFileName;

	public bool logFileAppend = true;

	public long logFileSize;

	public bool audit;

	public bool logFileRollover;

	public bool autoRestart;

	public DateTime stopTime = DateTime.MaxValue;

	public XmlNode filter;

	public XmlNode xEvent;

	public TraceBody(Trace trace)
		: base(trace)
	{
	}
}
