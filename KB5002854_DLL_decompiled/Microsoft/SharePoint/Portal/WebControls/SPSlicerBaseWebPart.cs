using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Designer(typeof(SPControlDesigner))]
[Guid("4D2E429A-1457-4a02-9E65-853B53D95165")]
[ParseChildren(true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:SPSlicerBaseWebPart")]
public abstract class SPSlicerBaseWebPart : WebPart, IWebEditable, ITransformableFilterValues, IDefaultFilterValue, IDesignerEventAccessor
{
	protected const string SetApplyFiltersActiveScriptName = "SetApplyFiltersToActiveIfPresent";

	protected const string SetApplyFiltersActiveScriptCall = "SetApplyFiltersToActiveIfPresent();";

	private string filterName = string.Empty;

	private MessagePanel messagePanel;

	private FilterProviderInfoBar infoBar;

	private Panel filterPanel = new Panel();

	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public virtual bool AllowMultipleValues
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return false;
		}
	}

	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public virtual bool AllowAllValue
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return true;
		}
	}

	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public virtual bool AllowEmptyValue
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return false;
		}
	}

	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public virtual string ParameterName
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return filterName;
		}
	}

	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public virtual ReadOnlyCollection<string> ParameterValues
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			string[] filterValues = GetFilterValues();
			if (filterValues != null && filterValues.Length != 0)
			{
				return new ReadOnlyCollection<string>(filterValues);
			}
			return null;
		}
	}

	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	string IDefaultFilterValue.DefaultValue
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			ReadOnlyCollection<string> parameterValues = ParameterValues;
			if (parameterValues != null && parameterValues.Count != 0)
			{
				return parameterValues[0];
			}
			return null;
		}
	}

	public ControlCollection Controls
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return filterPanel.Controls;
		}
	}

	public virtual bool FilterConfigured => !string.IsNullOrEmpty(filterName);

	public bool FilterConnected
	{
		get
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Expected O, but got Unknown
			bool result = false;
			if (WebPartManager != null)
			{
				foreach (SPWebPartConnection item in (CollectionBase)(object)WebPartManager.SPWebPartConnections)
				{
					SPWebPartConnection val = item;
					if (val.IsActive)
					{
						Type interfaceType = val.ProviderConnectionPoint.InterfaceType;
						if ((object)val.Provider == this && (typeof(ITransformableFilterValues).IsAssignableFrom(interfaceType) || typeof(IScorecardFilterValues).IsAssignableFrom(interfaceType)))
						{
							result = true;
							break;
						}
					}
				}
			}
			return result;
		}
	}

	public bool FilterConnectedToNonAdvancedConsumer
	{
		get
		{
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Expected O, but got Unknown
			if (WebPartManager != null)
			{
				foreach (SPWebPartConnection item in (CollectionBase)(object)WebPartManager.SPWebPartConnections)
				{
					SPWebPartConnection val = item;
					Type interfaceType = val.ConsumerConnectionPoint.InterfaceType;
					if ((object)val.Provider == this && !typeof(IFilterValues).IsAssignableFrom(interfaceType) && !typeof(IDefaultFilterValue).IsAssignableFrom(interfaceType))
					{
						return true;
					}
				}
			}
			return false;
		}
	}

	[DefaultValue("")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string FilterName
	{
		get
		{
			return filterName;
		}
		set
		{
			filterName = value;
		}
	}

	protected MessagePanel MessagePanel
	{
		get
		{
			((Control)(object)this).EnsureChildControls();
			return messagePanel;
		}
	}

	protected SPWebPartManager WebPartManager
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected O, but got Unknown
			if (((Control)(object)this).Page != null)
			{
				return (SPWebPartManager)System.Web.UI.WebControls.WebParts.WebPartManager.GetCurrentWebPartManager(((Control)(object)this).Page);
			}
			return null;
		}
	}

	protected string ModifyWebPartHtml
	{
		get
		{
			if (((WebPart)this).Zone == null)
			{
				return WCUtil.Text(LocStringId.SlicerBase_ConfigureFilterOutsideZone_Text);
			}
			return string.Format(CultureInfo.CurrentCulture, "<a id=\"{0}\" href=\"#\" onclick=\"{1}\">{2}</a>{3}", "FilterWebPart_OpenToolPane_" + ((Control)(object)this).ClientID, ToolPane.GetShowToolPaneEvent((WebPart)(object)this, System.Web.UI.WebControls.WebParts.WebPartManager.EditDisplayMode), WCUtil.Text(LocStringId.SlicerBase_OpenToolPane_Text), WCUtil.Text(LocStringId.SlicerBase_ConfigureFilter_Text));
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IDesignerEventAccessor.OnDesignerLoad(EventArgs e)
	{
		((Control)(object)this).OnLoad(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IDesignerEventAccessor.OnDesignerPreRender(EventArgs e)
	{
		((Control)(object)this).OnPreRender(e);
	}

	public virtual void ClearCachedState()
	{
		((Control)this).ClearChildState();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override EditorPartCollection CreateEditorParts()
	{
		CustomEditorPart customEditorPart = new CustomEditorPart();
		customEditorPart.Title = StringResourceManager.GetString(LocStringId.SlicerBaseToolpart_Title_Text);
		AddCustomEditorControls(customEditorPart);
		customEditorPart.ID = ((Control)(object)this).ClientID + "_FilterBaseEditorPart";
		return new EditorPartCollection(new CustomEditorPart[1] { customEditorPart });
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override ToolPart[] GetToolParts()
	{
		ToolPart[] toolParts = ((WebPart)this).GetToolParts();
		ToolPart[] array = toolParts;
		foreach (ToolPart val in array)
		{
			WebPartToolPart val2 = (WebPartToolPart)(object)((val is WebPartToolPart) ? val : null);
			if (val2 != null)
			{
				val2.Hide((Properties)7);
			}
		}
		return toolParts;
	}

	protected abstract string[] GetFilterValues();

	[LocalizableConnectionProvider("Filters_FilterValuesConnectionLabel", "ITransformableFilterValues", typeof(FilterProviderConnectionPoint), AllowsMultipleConnections = true)]
	public ITransformableFilterValues GetTransformableFilterValuesProvider()
	{
		return (ITransformableFilterValues)(object)this;
	}

	[LocalizableConnectionProvider("Filters_DefaultFilterValueConnectionLabel", "IDefaultFilterValueProvider", typeof(FilterProviderConnectionPoint), AllowsMultipleConnections = true)]
	public IDefaultFilterValue GetDefaultFilterValueProvider()
	{
		return (IDefaultFilterValue)(object)this;
	}

	internal static string GetValueString(object rawValue)
	{
		if (rawValue == null)
		{
			return null;
		}
		if (rawValue is DateTime)
		{
			return FilterConversions.DateToString((DateTime)rawValue);
		}
		return Convert.ToString(rawValue, CultureInfo.InvariantCulture);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void AfterDeserialize()
	{
		((WebPart)this).AfterDeserialize();
		if (string.IsNullOrEmpty(FilterName))
		{
			FilterName = ((Part)(object)this).Title;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		((Control)this).OnLoad(e);
		string text = "SetApplyFiltersToActiveWrapper";
		if (!SPPageContentManager.IsClientScriptBlockRegistered(((Control)(object)this).Page, ((object)this).GetType(), text))
		{
			string text2 = "\r\nfunction SetApplyFiltersToActiveIfPresent()\r\n{\r\n    if (typeof(" + ApplyFiltersWebPart.SetApplyFiltersActiveScriptName + ") == 'function')\r\n    {\r\n\r\n        " + ApplyFiltersWebPart.SetApplyFiltersActiveScriptName + "();\r\n    }\r\n\r\n}\r\n";
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), text, text2);
		}
	}

	protected virtual void AddCustomEditorControls(ICustomEditorPart customEditorPart)
	{
		ControlCollection controlCollection = customEditorPart.EnsureGrouping(string.Empty);
		controlCollection.Add(new FilterHelpLinkControl());
		controlCollection.Add(new FilterNameEditor());
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		((Control)this).CreateChildControls();
		infoBar = new FilterProviderInfoBar();
		infoBar.ProviderFilterTypes.Add(typeof(IScorecardFilterValues));
		((Part)this).Controls.Add((Control)(object)infoBar);
		filterPanel.Style[HtmlTextWriterStyle.Padding] = "5px 3px 0px";
		((Part)this).Controls.Add(filterPanel);
		messagePanel = new MessagePanel();
		messagePanel.ID = "msg";
		messagePanel.SuppressNonErrorMessagesInViewMode = true;
		((Part)this).Controls.Add(messagePanel);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		((Control)(object)this).EnsureChildControls();
		filterPanel.Visible = true;
		if (!FilterConfigured && !((Control)this).DesignMode && WebPartManager != null && !((WebPartManager)(object)WebPartManager).DisplayMode.AllowPageDesign)
		{
			((WebPart)(object)this).Hidden = true;
		}
		else if (!FilterConfigured)
		{
			filterPanel.Visible = false;
			MessagePanel.AddMessage(MessageKind.Informative, htmlEncode: false, ModifyWebPartHtml);
		}
		else if (!FilterConnected && WebPartManager != null)
		{
			MessagePanel.AddMessage(MessageKind.Warning, htmlEncode: false, LocStringId.SlicerBase_NotConnectedSummary, LocStringId.SlicerBase_NotConnected);
		}
		((WebPart)this).OnPreRender(e);
	}
}
