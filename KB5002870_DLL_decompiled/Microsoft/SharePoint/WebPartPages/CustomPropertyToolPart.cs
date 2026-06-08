using System;
using System.Collections.Generic;
using System.Reflection;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public sealed class CustomPropertyToolPart : ToolPart, IPropertySheetPropertiesFilter
{
	private System.Web.UI.WebControls.WebParts.WebPart _targetWebPart;

	private bool? _showAllProperties;

	private PropertyToolPartHelper _helper;

	private Dictionary<string, ExtendedPropertyInfo> m_propsCol;

	private System.Web.UI.WebControls.WebParts.WebPart TargetWebPart
	{
		get
		{
			if (_targetWebPart == null)
			{
				if (base.ParentToolPane == null || base.ParentToolPane.SelectedAspWebPart == null)
				{
					throw new InvalidOperationException();
				}
				_targetWebPart = base.ParentToolPane.SelectedAspWebPart;
			}
			return _targetWebPart;
		}
	}

	private bool ShowAllPropeties
	{
		get
		{
			if (!_showAllProperties.HasValue)
			{
				if (base.WebPartManager is SPWebPartManager sPWebPartManager)
				{
					_showAllProperties = sPWebPartManager.IsAllowedToScript(TargetWebPart);
				}
				else
				{
					_showAllProperties = true;
				}
			}
			return _showAllProperties.Value;
		}
	}

	public CustomPropertyToolPart()
	{
		_helper = new PropertyToolPartHelper(this);
		base.PreRender += PropertySheetPreRender;
		base.Title = WebPartPageResource.GetString("Properties");
		ChromeType = PartChromeType.None;
	}

	public void Expand(int categoryIndex)
	{
		_helper.Expand(categoryIndex);
	}

	public void Expand(string categoryName)
	{
		_helper.Expand(categoryName);
	}

	public bool ShouldAddProperty(PropertyInfo pi)
	{
		if (pi != null)
		{
			return ExtendedPropertyInfo.GetIsCustom(pi, _targetWebPart.GetType());
		}
		return false;
	}

	public bool ShouldMakeExtraChecks()
	{
		return true;
	}

	protected override void OnInit(EventArgs e)
	{
		EnsureChildControls();
		base.OnInit(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void ApplyChanges()
	{
		_helper.ApplyChanges();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void SyncChanges()
	{
		_helper.SyncChanges();
	}

	private void PropertySheetPreRender(object sender, EventArgs eventArgs)
	{
		bool inCustomizationMode;
		bool inPersonalizationMode;
		if (base.WebPartManager is SPWebPartManager sPWebPartManager)
		{
			inCustomizationMode = sPWebPartManager.CustomizationMode;
			inPersonalizationMode = sPWebPartManager.PersonalizationMode;
		}
		else
		{
			inCustomizationMode = false;
			inPersonalizationMode = false;
		}
		_helper.PreRender(inCustomizationMode, inPersonalizationMode);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		_helper.CreateChildControls();
		bool flag = base.WebPartManager is SPWebPartManager sPWebPartManager && sPWebPartManager.PersonalizationMode;
		m_propsCol = PropertySheetProperty.GetProperties(TargetWebPart, flag, this);
		if (ShowAllPropeties)
		{
			List<SPEditorPartProperty> list = new List<SPEditorPartProperty>();
			if (m_propsCol.Count != 0)
			{
				foreach (ExtendedPropertyInfo value in m_propsCol.Values)
				{
					SPEditorPartProperty sPEditorPartProperty = PropertySheetProperty.CreatePropertySheetProperty(TargetWebPart, value, useDefaultUI: true, null, null);
					sPEditorPartProperty.SyncChanges += OnSyncChanges;
					sPEditorPartProperty.ApplyChanges += OnApply;
					if (SPWebPartManager.CanUserScript(base.Web) || !sPEditorPartProperty.RequiresDesignerPermission)
					{
						list.Add(sPEditorPartProperty);
					}
				}
			}
			if (TargetWebPart is IWebPartToolPaneCustomProperties webPartToolPaneCustomProperties)
			{
				List<SPEditorPartProperty> toolPaneCustomProperties = webPartToolPaneCustomProperties.GetToolPaneCustomProperties(flag && TargetWebPart.IsShared);
				if (toolPaneCustomProperties != null)
				{
					foreach (SPEditorPartProperty item in toolPaneCustomProperties)
					{
						if (SPWebPartManager.CanUserScript(base.Web) || !item.RequiresDesignerPermission)
						{
							list.Add(item);
						}
					}
				}
			}
			if (list.Count != 0)
			{
				_helper.CreatePropertyGrid(list.ToArray(), Controls, TargetWebPart, base.Qualifier, m_propsCol);
			}
		}
		base.ChildControlsCreated = true;
	}

	private void OnSyncChanges(SPEditorPartProperty psp, SPEditorPartPropertySyncChangesEventArgs syncData)
	{
		if (base.WebPartManager is SPWebPartManager manager && m_propsCol.TryGetValue(psp.Name, out var value))
		{
			object propertyValue = PropertySheetProperty.GetPropertyValue(psp, manager, TargetWebPart, value);
			syncData.Value = propertyValue;
			syncData.Enabled = value.CanWrite;
		}
	}

	private bool OnApply(SPEditorPartProperty psp, SPEditorPartPropertyApplyChangesEventArgs eventArgs)
	{
		if (base.WebPartManager is SPWebPartManager manager && m_propsCol.TryGetValue(psp.Name, out var value))
		{
			object value2 = eventArgs.Value;
			if (TargetWebPart is XsltListViewWebPart && value.Name == "XmlDefinition" && value2 is string text && text != ((XsltListViewWebPart)TargetWebPart).XmlDefinition)
			{
				((XsltListViewWebPart)TargetWebPart).xmlDefinitionUpdated = true;
			}
			PropertySheetProperty.SetPropertyValue(psp, manager, TargetWebPart, value, value2);
		}
		return true;
	}
}
