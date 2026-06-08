using System;
using System.Globalization;

namespace Microsoft.SharePoint.WorkflowActions;

[AttributeUsage(AttributeTargets.Class)]
public class ActivityToolboxDisplayAttribute : Attribute
{
	private string _toolboxTabNameKey;

	private bool _displayByDefault;

	public virtual string ToolboxTabNameKey => _toolboxTabNameKey;

	public virtual bool DisplayByDefault => _displayByDefault;

	public virtual string IntlToolboxTabName => SR.GetString(CultureInfo.CurrentUICulture, _toolboxTabNameKey);

	public ActivityToolboxDisplayAttribute(string toolboxTabNameKey, bool display)
	{
		_toolboxTabNameKey = toolboxTabNameKey;
		_displayByDefault = display;
	}
}
