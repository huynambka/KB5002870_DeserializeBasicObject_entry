using System;
using System.Diagnostics;
using System.Globalization;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.Util;

internal class RoundTripTimeMonitoredScope : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor
{
	private Stopwatch _stopWatch;

	private long _roundTripMaxTime;

	private bool _isExcessive;

	private string[] _parameters = new string[1] { string.Empty };

	private RoundTripType _roundTripType;

	internal Solution Solution { get; set; }

	public string Description => "RoundTripMonitoredScope";

	public string Name => "RoundTripTimeMonitoredScope";

	public object Value => _stopWatch.ElapsedMilliseconds;

	public bool ValueIsExcessive => _isExcessive;

	internal RoundTripTimeMonitoredScope(RoundTripType type)
	{
		_stopWatch = new Stopwatch();
		_stopWatch.Start();
		_roundTripType = type;
		if (type == RoundTripType.FormLoad)
		{
			_roundTripMaxTime = FormsServiceHelper.MaxFormLoadTime;
		}
		if (type == RoundTripType.DataConnection)
		{
			_roundTripMaxTime = FormsServiceHelper.MaxDataConnectionRoundTrip;
		}
	}

	internal RoundTripTimeMonitoredScope(RoundTripType type, string[] parameters)
		: this(type)
	{
		_parameters = parameters;
	}

	internal RoundTripTimeMonitoredScope(RoundTripType type, string parameter)
		: this(type)
	{
		_parameters = new string[1] { parameter };
	}

	public void Dispose()
	{
		_stopWatch.Stop();
		long elapsedMilliseconds = _stopWatch.ElapsedMilliseconds;
		if (elapsedMilliseconds > _roundTripMaxTime)
		{
			if (_roundTripType == RoundTripType.DataConnection)
			{
				ULS.SendTraceTag(1831958069u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.MaxDataConnectionRoundtrip), new object[1] { _parameters[0] }));
			}
			if (_roundTripType == RoundTripType.FormLoad)
			{
				ULS.SendTraceTag(1831958070u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.MaxFormLoadRoundtrip), new object[1] { _parameters[0] }));
			}
			_isExcessive = true;
		}
	}

	public string RenderValueForWeb()
	{
		return "RoundTripMonitoredScope";
	}
}
