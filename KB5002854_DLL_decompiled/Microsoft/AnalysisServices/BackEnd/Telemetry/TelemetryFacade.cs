using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Microsoft.Win32;

namespace Microsoft.AnalysisServices.BackEnd.Telemetry;

public class TelemetryFacade
{
	private static string PowerPivotSettingsKey = "HKEY_CURRENT_USER\\Software\\Microsoft\\Office\\16.0\\PowerPivot\\Settings";

	private static string EnableTelemetryObfucationParameterName = "EnableTelemetryObfuscation";

	private static string EnableTelemetryParameterName = "EnableTelemetry";

	private static bool? obfuscateSensitiveData;

	private static bool? enableTelemetry;

	private static bool enableCallsOnMainThread = true;

	private static bool EnableTelemetry
	{
		get
		{
			if (enableTelemetry.HasValue)
			{
				return enableTelemetry.Value;
			}
			try
			{
				enableTelemetry = (int)Registry.GetValue(PowerPivotSettingsKey, EnableTelemetryParameterName, 1) != 0;
			}
			catch (Exception)
			{
				enableTelemetry = true;
			}
			return enableTelemetry.Value;
		}
	}

	public static bool EnableCallsOnMainThread
	{
		get
		{
			return enableCallsOnMainThread;
		}
		set
		{
			enableCallsOnMainThread = value;
		}
	}

	private static bool ObfuscateSensitiveData(DataModelingSandbox sandbox)
	{
		if (obfuscateSensitiveData.HasValue)
		{
			return obfuscateSensitiveData.Value;
		}
		if (!enableCallsOnMainThread)
		{
			return true;
		}
		try
		{
			if (DataModelingSandboxConnection.InvokeActionMainThread == null)
			{
				return true;
			}
			if (sandbox.SandboxConnection == null)
			{
				return true;
			}
			obfuscateSensitiveData = (int)Registry.GetValue(PowerPivotSettingsKey, EnableTelemetryObfucationParameterName, 1) != 0;
		}
		catch (Exception)
		{
			return true;
		}
		return obfuscateSensitiveData.Value;
	}

	public static void AddContextToTelemetryScope(Func<DataModelingSandbox> getSandbox, string name, Func<object> getValue, ITelemetryScope scope, bool sensitive = true)
	{
		AddContextToTelemetryScopeInternal(getSandbox, name, getValue, scope, sensitive);
	}

	public static void AddContextToTelemetryScope(Func<string> getWorkbookName, string name, Func<object> getValue, ITelemetryScope scope, bool sensitive = true)
	{
		AddContextToTelemetryScopeInternal(() => DataModelingSandboxManager.FromWorkbookFullName(getWorkbookName()), name, getValue, scope, sensitive);
	}

	public static ITelemetryScope CreateTelemetryScope(Func<DataModelingSandbox> getSandbox, string scopeName)
	{
		return CreateTelemetryScopeInternal(getSandbox, scopeName);
	}

	public static ITelemetryScope CreateTelemetryScope(Func<string> getWorkbookName, string scopeName)
	{
		return CreateTelemetryScopeInternal(delegate
		{
			string text = getWorkbookName();
			return string.IsNullOrEmpty(text) ? null : DataModelingSandboxManager.FromWorkbookFullName(text);
		}, scopeName);
	}

	public static string ObfuscateValue(DataModelingSandbox sandbox, string value)
	{
		if (!ObfuscateSensitiveData(sandbox))
		{
			return value;
		}
		return value.GetHashCode().ToString("X2");
	}

	private static void AddContextToTelemetryScopeInternal(Func<DataModelingSandbox> getSandbox, string name, Func<object> getValue, ITelemetryScope scope, bool sensitive)
	{
		if (!EnableTelemetry)
		{
			return;
		}
		try
		{
			if (scope == null || scope.GetType() != typeof(DummyTelemetryScope))
			{
				DataModelingSandbox dataModelingSandbox = getSandbox();
				if (dataModelingSandbox != null && dataModelingSandbox.AddinInterface != null)
				{
					object obj = ConvertValue(dataModelingSandbox, getValue(), sensitive);
					dataModelingSandbox.AddinInterface.InvokeMethod("AddContextToActivityScope", new object[3]
					{
						scope,
						name,
						(obj != null) ? obj : "<<null>>"
					}, out var _);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private static ITelemetryScope CreateTelemetryScopeInternal(Func<DataModelingSandbox> getSandbox, string scopeName)
	{
		if (!EnableTelemetry)
		{
			return new DummyTelemetryScope();
		}
		try
		{
			DataModelingSandbox sandbox = getSandbox();
			if (sandbox == null)
			{
				return new DummyTelemetryScope();
			}
			if (sandbox.AddinInterface == null)
			{
				return new DummyTelemetryScope();
			}
			ITelemetryScope telemetryScope = sandbox.AddinInterface.CreateTelemertyScope(scopeName);
			if (telemetryScope == null)
			{
				return new DummyTelemetryScope();
			}
			try
			{
				AddContextToTelemetryScope(() => sandbox, "ThreadId", () => (!string.IsNullOrEmpty(Thread.CurrentThread.Name)) ? Thread.CurrentThread.Name : Thread.CurrentThread.ManagedThreadId.ToString(), telemetryScope, sensitive: false);
			}
			catch (Exception)
			{
				telemetryScope.Dispose();
				return new DummyTelemetryScope();
			}
			return telemetryScope;
		}
		catch (Exception)
		{
			return new DummyTelemetryScope();
		}
	}

	private static object ConvertValue(DataModelingSandbox sandbox, object value, bool sensitive)
	{
		if (value == null)
		{
			return null;
		}
		if (value is int || value is bool)
		{
			return value;
		}
		if (value is Enum)
		{
			return value.ToString();
		}
		IEnumerable<string> enumerable;
		if (value is IEnumerable<object>)
		{
			enumerable = ((IEnumerable<object>)value).Select((object x) => x.ToString());
		}
		else if (value != null && value.GetType().IsArray)
		{
			enumerable = from object x in (IEnumerable)value
				select x.ToString();
		}
		else
		{
			_ = value is string;
			enumerable = new List<string>();
			((IList<string>)enumerable).Add(value.ToString());
		}
		if (!sensitive || !ObfuscateSensitiveData(sandbox))
		{
			return string.Join(";", enumerable.ToArray());
		}
		IList<string> list = new List<string>();
		foreach (string item in enumerable)
		{
			list.Add(ObfuscateValue(sandbox, item));
		}
		return string.Join(";", list.ToArray());
	}
}
