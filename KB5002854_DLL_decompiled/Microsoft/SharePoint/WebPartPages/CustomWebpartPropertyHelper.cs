using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal class CustomWebpartPropertyHelper
{
	private WebPart _wp;

	private bool _bClientRender;

	private List<CustomWebPartProperty> _customWebPartProps;

	public CustomWebpartPropertyHelper(WebPart webpart, List<CustomWebPartProperty> props, bool bClientRender)
	{
		_wp = webpart;
		_customWebPartProps = props;
		_bClientRender = bClientRender;
	}

	public List<SPEditorPartProperty> GetToolPaneCustomProperties(bool excludeSharedProperties)
	{
		if (excludeSharedProperties && SPUtility.ContextCompatibilityLevel < 15)
		{
			return null;
		}
		List<SPEditorPartProperty> list = new List<SPEditorPartProperty>();
		foreach (CustomWebPartProperty customWebPartProp in _customWebPartProps)
		{
			if ((customWebPartProp.IsCSROnly && !_bClientRender) || (customWebPartProp.V14Hidden && !SPUtility.IsCompatibilityLevel15Up))
			{
				continue;
			}
			string text = WebPartPageResource.GetString(customWebPartProp.PropertyName);
			if (string.IsNullOrEmpty(text))
			{
				text = WebPartPageResource.GetString(customWebPartProp.PropertyName + "Literal");
			}
			SPEditorPartProperty sPEditorPartProperty;
			if (customWebPartProp.propertyType == SPClientWebPartElement.ClientWebPartPropertyType.Boolean)
			{
				sPEditorPartProperty = new SPEditorPartBoolProperty(customWebPartProp.PropertyName, text, customWebPartProp.RequiresDesignerPermission);
			}
			else if (customWebPartProp.propertyType == SPClientWebPartElement.ClientWebPartPropertyType.Enum)
			{
				List<SPEditorPartChoicePropertyItem> list2 = new List<SPEditorPartChoicePropertyItem>();
				int num = 0;
				string[] array = customWebPartProp.customEnum.resourceStrings;
				if (array != null && array.Length != Enum.GetNames(customWebPartProp.customEnum.enumType).Length)
				{
					array = null;
					ULS.SendTraceTag(2171168u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "{0}", "Resource strings size mismatch for webpart ToolPane custom enum: " + customWebPartProp.customEnum);
				}
				foreach (object value in Enum.GetValues(customWebPartProp.customEnum.enumType))
				{
					string text2 = Enum.GetName(customWebPartProp.customEnum.enumType, value);
					if (array != null)
					{
						text2 = WebPartPageResource.GetString(array[num++], text2);
					}
					list2.Add(new SPEditorPartChoicePropertyItem(text2, value.ToString()));
				}
				sPEditorPartProperty = new SPEditorPartChoiceProperty(customWebPartProp.PropertyName, text, customWebPartProp.RequiresDesignerPermission, list2.ToArray());
			}
			else
			{
				sPEditorPartProperty = new SPEditorPartStringProperty(customWebPartProp.PropertyName, text, customWebPartProp.RequiresDesignerPermission);
			}
			sPEditorPartProperty.Description = WebPartPageResource.GetString(customWebPartProp.PropertyDescription);
			sPEditorPartProperty.Category = WebPartPageResource.GetString(customWebPartProp.Catetory);
			sPEditorPartProperty.SyncChanges += ToolPane_OnSyncChanges;
			sPEditorPartProperty.ApplyChanges += ToolPane_OnApply;
			list.Add(sPEditorPartProperty);
		}
		return list;
	}

	private void ToolPane_OnSyncChanges(SPEditorPartProperty psp, SPEditorPartPropertySyncChangesEventArgs syncData)
	{
		foreach (CustomWebPartProperty customWebPartProp in _customWebPartProps)
		{
			if (psp.Name == customWebPartProp.PropertyName)
			{
				Type type = _wp.GetType();
				object obj = type.InvokeMember(customWebPartProp.PropertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.GetProperty, null, _wp, null);
				if (customWebPartProp.propertyType == SPClientWebPartElement.ClientWebPartPropertyType.Boolean)
				{
					syncData.Value = (bool)obj;
				}
				else if (customWebPartProp.propertyType == SPClientWebPartElement.ClientWebPartPropertyType.Enum)
				{
					syncData.Value = Enum.Parse(customWebPartProp.customEnum.enumType, obj.ToString());
				}
				else
				{
					syncData.Value = ((obj == null) ? string.Empty : obj.ToString());
				}
				break;
			}
		}
		syncData.Enabled = true;
	}

	private bool ToolPane_OnApply(SPEditorPartProperty partProperty, SPEditorPartPropertyApplyChangesEventArgs eventArgs)
	{
		foreach (CustomWebPartProperty customWebPartProp in _customWebPartProps)
		{
			if (partProperty.Name == customWebPartProp.PropertyName)
			{
				object obj = eventArgs.Value;
				if (customWebPartProp.propertyType == SPClientWebPartElement.ClientWebPartPropertyType.Enum)
				{
					obj = Enum.ToObject(customWebPartProp.customEnum.enumType, obj);
				}
				Type type = _wp.GetType();
				type.InvokeMember(customWebPartProp.PropertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.SetProperty, null, _wp, new object[1] { obj }, CultureInfo.InvariantCulture);
				break;
			}
		}
		return true;
	}
}
