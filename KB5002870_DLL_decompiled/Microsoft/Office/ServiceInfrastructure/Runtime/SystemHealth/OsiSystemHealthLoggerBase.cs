using System;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.SystemHealth;

internal abstract class OsiSystemHealthLoggerBase : ISystemHealthLogger2, ISystemHealthLogger
{
	private readonly LogCategory _osiLogCategory;

	private readonly uint _tag;

	private readonly uint _initializeTag;

	private readonly uint _cancelTag;

	private readonly SystemHealthType _type;

	protected OsiSystemHealthLoggerBase(LogCategory osiLogCategory, uint tag, uint initializeTag, uint cancelTag, SystemHealthType type)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		_osiLogCategory = osiLogCategory;
		_tag = tag;
		_initializeTag = initializeTag;
		_cancelTag = cancelTag;
		_type = type;
	}

	public void LogSystemHealth(Dictionary<string, string> message)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Log.TraceTag(_tag, _osiLogCategory, Log.Level.Info, new JavaScriptSerializer().Serialize(message));
	}

	public void LogInitialized(string activityName)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Log.TraceTag(_initializeTag, _osiLogCategory, Log.Level.Verbose, "Initialized activity: {0}", activityName);
		OsiSystemHealthEventSource.ActivityStarted(activityName, _osiLogCategory, _type);
	}

	public void LogCanceled(string activityName)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Log.TraceTag(_cancelTag, _osiLogCategory, Log.Level.Verbose, "Canceled activity: {0}", activityName);
	}

	public void LogSystemHealth(string activityName, SystemHealthCompletionType completionType, TimeSpan duration, Dictionary<string, string> message)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		OsiSystemHealthEventSource.ActivityCompleted(activityName, _osiLogCategory, _type, completionType, duration);
	}
}
