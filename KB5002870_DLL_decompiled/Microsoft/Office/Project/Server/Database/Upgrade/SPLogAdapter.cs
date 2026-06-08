using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Upgrade;

[CLSCompliant(false)]
public class SPLogAdapter : ISPLog
{
	private SPLog adaptedObjectInstance;

	private SPLog AdaptedObject
	{
		get
		{
			return adaptedObjectInstance;
		}
		set
		{
			adaptedObjectInstance = value;
		}
	}

	private SPLogAdapter(SPLog adaptedObject)
	{
		AdaptedObject = adaptedObject;
	}

	public static ISPLog GetInstance(SPLog adaptedObject)
	{
		return new SPLogAdapter(adaptedObject);
	}

	public virtual void WriteLog(string format, LogLevel level, params object[] args)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		AdaptedObject.WriteLog(format, level, args);
	}

	public virtual void WriteLogTag(uint tagID, string format, LogLevel level, params object[] args)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		AdaptedObject.WriteLogTag(tagID, format, level, args);
	}

	public virtual void WriteLog(string output, LogLevel level)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		AdaptedObject.WriteLog(output, level);
	}

	public virtual void WriteLogTag(uint tagID, string output, LogLevel level)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		AdaptedObject.WriteLogTag(tagID, output, level);
	}

	public virtual void WriteLog(string format, Exception exception, LogLevel level, params object[] args)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		AdaptedObject.WriteLog(format, exception, level, args);
	}

	public virtual void WriteLogTag(uint tagID, string format, Exception exception, LogLevel level, params object[] args)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		AdaptedObject.WriteLogTag(tagID, format, exception, level, args);
	}

	public virtual void WriteLog(string output, Exception exception, LogLevel level)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		AdaptedObject.WriteLog(output, exception, level);
	}

	public virtual void WriteLogTag(uint tagID, string output, Exception exception, LogLevel level)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		AdaptedObject.WriteLogTag(tagID, output, exception, level);
	}

	public virtual void Debug(string format, params object[] args)
	{
		AdaptedObject.Debug(format, args);
	}

	public virtual void DebugTag(uint tagID, string format, params object[] args)
	{
		AdaptedObject.DebugTag(tagID, format, args);
	}

	public virtual void Debug(string output)
	{
		AdaptedObject.Debug(output);
	}

	public virtual void DebugTag(uint tagID, string output)
	{
		AdaptedObject.DebugTag(tagID, output);
	}

	public virtual void Verbose(string format, params object[] args)
	{
		AdaptedObject.Verbose(format, args);
	}

	public virtual void VerboseTag(uint tagID, string format, params object[] args)
	{
		AdaptedObject.VerboseTag(tagID, format, args);
	}

	public virtual void Verbose(string output)
	{
		AdaptedObject.Verbose(output);
	}

	public virtual void VerboseTag(uint tagID, string output)
	{
		AdaptedObject.VerboseTag(tagID, output);
	}

	public virtual void Info(string format, params object[] args)
	{
		AdaptedObject.Info(format, args);
	}

	public virtual void InfoTag(uint tagID, string format, params object[] args)
	{
		AdaptedObject.InfoTag(tagID, format, args);
	}

	public virtual void Info(string output)
	{
		AdaptedObject.Info(output);
	}

	public virtual void InfoTag(uint tagID, string output)
	{
		AdaptedObject.InfoTag(tagID, output);
	}

	public virtual void Warning(string format, params object[] args)
	{
		AdaptedObject.Warning(format, args);
	}

	public virtual void WarningTag(uint tagID, string format, params object[] args)
	{
		AdaptedObject.WarningTag(tagID, format, args);
	}

	public virtual void Warning(string output)
	{
		AdaptedObject.Warning(output);
	}

	public virtual void WarningTag(uint tagID, string output)
	{
		AdaptedObject.WarningTag(tagID, output);
	}

	public virtual void Error(string format, params object[] args)
	{
		AdaptedObject.Error(format, args);
	}

	public virtual void ErrorTag(uint tagID, string format, params object[] args)
	{
		AdaptedObject.ErrorTag(tagID, format, args);
	}

	public virtual void Error(string output)
	{
		AdaptedObject.Error(output);
	}

	public virtual void ErrorTag(uint tagID, string output)
	{
		AdaptedObject.ErrorTag(tagID, output);
	}

	public virtual void Error(SPUpgradeSession session, string output)
	{
		AdaptedObject.Error(session, output);
	}

	public virtual void ErrorTag(uint tagID, SPUpgradeSession session, string output)
	{
		AdaptedObject.ErrorTag(tagID, session, output);
	}

	public virtual void Verbose(string format, Exception exception, params object[] args)
	{
		AdaptedObject.Verbose(format, exception, args);
	}

	public virtual void VerboseTag(uint tagID, string format, Exception exception, params object[] args)
	{
		AdaptedObject.VerboseTag(tagID, format, exception, args);
	}

	public virtual void Verbose(string output, Exception exception)
	{
		AdaptedObject.Verbose(output, exception);
	}

	public virtual void VerboseTag(uint tagID, string output, Exception exception)
	{
		AdaptedObject.VerboseTag(tagID, output, exception);
	}

	public virtual void Debug(string format, Exception exception, params object[] args)
	{
		AdaptedObject.Debug(format, exception, args);
	}

	public virtual void DebugTag(uint tagID, string format, Exception exception, params object[] args)
	{
		AdaptedObject.DebugTag(tagID, format, exception, args);
	}

	public virtual void Debug(string output, Exception exception)
	{
		AdaptedObject.Debug(output, exception);
	}

	public virtual void DebugTag(uint tagID, string output, Exception exception)
	{
		AdaptedObject.DebugTag(tagID, output, exception);
	}

	public virtual void Info(string format, Exception exception, params object[] args)
	{
		AdaptedObject.Info(format, exception, args);
	}

	public virtual void InfoTag(uint tagID, string format, Exception exception, params object[] args)
	{
		AdaptedObject.InfoTag(tagID, format, exception, args);
	}

	public virtual void Info(string output, Exception exception)
	{
		AdaptedObject.Info(output, exception);
	}

	public virtual void InfoTag(uint tagID, string output, Exception exception)
	{
		AdaptedObject.InfoTag(tagID, output, exception);
	}

	public virtual void Warning(string format, Exception exception, params object[] args)
	{
		AdaptedObject.Warning(format, exception, args);
	}

	public virtual void WarningTag(uint tagID, string format, Exception exception, params object[] args)
	{
		AdaptedObject.WarningTag(tagID, format, exception, args);
	}

	public virtual void Warning(string output, Exception exception)
	{
		AdaptedObject.Warning(output, exception);
	}

	public virtual void WarningTag(uint tagID, string output, Exception exception)
	{
		AdaptedObject.WarningTag(tagID, output, exception);
	}

	public virtual void Error(string format, Exception exception, params object[] args)
	{
		AdaptedObject.Error(format, exception, args);
	}

	public virtual void ErrorTag(uint tagID, string format, Exception exception, params object[] args)
	{
		AdaptedObject.ErrorTag(tagID, format, exception, args);
	}

	public virtual void Error(string output, Exception exception)
	{
		AdaptedObject.Error(output, exception);
	}

	public virtual void ErrorTag(uint tagID, string output, Exception exception)
	{
		AdaptedObject.ErrorTag(tagID, output, exception);
	}

	public virtual void WriteToConsole(string output, [Optional] bool overwrite)
	{
		AdaptedObject.WriteToConsole(output, overwrite);
	}
}
