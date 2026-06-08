using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.Database.Upgrade;

[CLSCompliant(false)]
public interface ISPLog
{
	void WriteLog(string format, LogLevel level, params object[] args);

	void WriteLogTag(uint tagID, string format, LogLevel level, params object[] args);

	void WriteLog(string output, LogLevel level);

	void WriteLogTag(uint tagID, string output, LogLevel level);

	void WriteLog(string format, Exception exception, LogLevel level, params object[] args);

	void WriteLogTag(uint tagID, string format, Exception exception, LogLevel level, params object[] args);

	void WriteLog(string output, Exception exception, LogLevel level);

	void WriteLogTag(uint tagID, string output, Exception exception, LogLevel level);

	void Debug(string format, params object[] args);

	void DebugTag(uint tagID, string format, params object[] args);

	void Debug(string output);

	void DebugTag(uint tagID, string output);

	void Verbose(string format, params object[] args);

	void VerboseTag(uint tagID, string format, params object[] args);

	void Verbose(string output);

	void VerboseTag(uint tagID, string output);

	void Info(string format, params object[] args);

	void InfoTag(uint tagID, string format, params object[] args);

	void Info(string output);

	void InfoTag(uint tagID, string output);

	void Warning(string format, params object[] args);

	void WarningTag(uint tagID, string format, params object[] args);

	void Warning(string output);

	void WarningTag(uint tagID, string output);

	void Error(string format, params object[] args);

	void ErrorTag(uint tagID, string format, params object[] args);

	void Error(string output);

	void ErrorTag(uint tagID, string output);

	void Error(SPUpgradeSession session, string output);

	void ErrorTag(uint tagID, SPUpgradeSession session, string output);

	void Verbose(string format, Exception exception, params object[] args);

	void VerboseTag(uint tagID, string format, Exception exception, params object[] args);

	void Verbose(string output, Exception exception);

	void VerboseTag(uint tagID, string output, Exception exception);

	void Debug(string format, Exception exception, params object[] args);

	void DebugTag(uint tagID, string format, Exception exception, params object[] args);

	void Debug(string output, Exception exception);

	void DebugTag(uint tagID, string output, Exception exception);

	void Info(string format, Exception exception, params object[] args);

	void InfoTag(uint tagID, string format, Exception exception, params object[] args);

	void Info(string output, Exception exception);

	void InfoTag(uint tagID, string output, Exception exception);

	void Warning(string format, Exception exception, params object[] args);

	void WarningTag(uint tagID, string format, Exception exception, params object[] args);

	void Warning(string output, Exception exception);

	void WarningTag(uint tagID, string output, Exception exception);

	void Error(string format, Exception exception, params object[] args);

	void ErrorTag(uint tagID, string format, Exception exception, params object[] args);

	void Error(string output, Exception exception);

	void ErrorTag(uint tagID, string output, Exception exception);

	void WriteToConsole(string output, [Optional] bool overwrite);
}
