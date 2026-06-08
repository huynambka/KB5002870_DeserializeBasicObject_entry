using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Workflow.ComponentModel;
using System.Workflow.ComponentModel.Design;

namespace Microsoft.SharePoint.WorkflowActions;

internal class InitToolbox
{
	public static void InitBox(Activity activity)
	{
		IToolboxService toolboxService = ((IComponent)activity).Site.GetService(typeof(IToolboxService)) as IToolboxService;
		ToolboxItemCollection toolboxItems = toolboxService.GetToolboxItems();
		Assembly assembly = typeof(InitToolbox).Assembly;
		Type[] types = assembly.GetTypes();
		Type[] array = types;
		foreach (Type type in array)
		{
			ActivityToolboxDisplayAttribute activityToolboxDisplayAttribute = (ActivityToolboxDisplayAttribute)Attribute.GetCustomAttribute(type, typeof(ActivityToolboxDisplayAttribute));
			if (null == activityToolboxDisplayAttribute || !activityToolboxDisplayAttribute.DisplayByDefault)
			{
				continue;
			}
			string text = SR.GetString(CultureInfo.CurrentUICulture, activityToolboxDisplayAttribute.ToolboxTabNameKey);
			if (null == text)
			{
				text = SR.GetString(CultureInfo.InvariantCulture, activityToolboxDisplayAttribute.ToolboxTabNameKey);
				if (null == text)
				{
					throw new MissingManifestResourceException();
				}
			}
			ActivityToolboxItem activityToolboxItem = new ActivityToolboxItem(type);
			if (!toolboxItems.Contains(activityToolboxItem))
			{
				toolboxService.AddToolboxItem(activityToolboxItem, text);
			}
		}
		toolboxService.Refresh();
	}
}
