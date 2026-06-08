using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class StaticScopeValue : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor
{
	private const string NullValueText = "{The value was null}";

	private string valueDescription = string.Empty;

	private string valueName = string.Empty;

	private object staticValue;

	private bool valueIsExcessive;

	public string Description => valueDescription;

	public string Name => valueName;

	public object Value
	{
		get
		{
			return staticValue;
		}
		set
		{
			staticValue = value ?? null;
		}
	}

	public bool ValueIsExcessive => valueIsExcessive;

	public StaticScopeValue(string name, object value)
	{
		valueName = name ?? string.Empty;
		staticValue = value ?? null;
	}

	public StaticScopeValue(string name, object value, string description)
		: this(name, value)
	{
		valueDescription = description ?? string.Empty;
	}

	public StaticScopeValue(string name, object value, string description, bool displayAsExcessive)
		: this(name, value, description)
	{
		valueIsExcessive = displayAsExcessive;
	}

	public string RenderValueForWeb()
	{
		string text = ((Value != null) ? Value.ToString() : "{The value was null}");
		return SPEncode.ScriptEncode(SPEncode.HtmlEncode(text));
	}

	public void Dispose()
	{
	}
}
