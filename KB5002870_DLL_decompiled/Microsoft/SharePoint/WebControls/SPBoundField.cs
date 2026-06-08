using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPBoundField : DataControlField
{
	private PropertyDescriptor dataFieldPropertyDescriptor;

	public string DataField
	{
		get
		{
			object obj = base.ViewState["DataField"];
			if (obj != null)
			{
				return (string)obj;
			}
			return string.Empty;
		}
		set
		{
			base.ViewState["DataField"] = value;
			OnFieldChanged();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void InitializeCell(DataControlFieldCell cell, DataControlCellType cellType, DataControlRowState rowState, int rowIndex)
	{
		base.InitializeCell(cell, cellType, rowState, rowIndex);
		if (cellType == DataControlCellType.DataCell)
		{
			Control childControlInstance = GetChildControlInstance();
			cell.Controls.Add(childControlInstance);
			if ((rowState & DataControlRowState.Insert) == 0 && !string.IsNullOrEmpty(DataField))
			{
				childControlInstance.DataBinding += DataBindingEventHandler;
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override DataControlField CreateField()
	{
		return new SPBoundField();
	}

	private void DataBindingEventHandler(object sender, EventArgs e)
	{
		Control control = (Control)sender;
		if (control.NamingContainer == null)
		{
			throw new ArgumentException(SPResource.GetString("BoundFieldNoNamingContainer"));
		}
		object dataItem = DataBinder.GetDataItem(control.NamingContainer);
		if (dataItem == null && !base.DesignMode)
		{
			throw new ArgumentException(SPResource.GetString("BoundFieldDataItemNotFound"));
		}
		if (dataFieldPropertyDescriptor == null)
		{
			PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(dataItem);
			dataFieldPropertyDescriptor = DataBoundFieldHelpers.GetProperty(properties, DataField, base.DesignMode);
		}
		ChildControlDataBinding(control, dataItem, dataFieldPropertyDescriptor);
	}

	protected virtual Control GetChildControlInstance()
	{
		return new Label();
	}

	protected virtual void ChildControlDataBinding(Control childControl, object dataItem, MemberDescriptor dataFieldPropertyDescriptor)
	{
		Label label = (Label)childControl;
		string propertyValueAsHtml = GetPropertyValueAsHtml(dataItem, dataFieldPropertyDescriptor.Name);
		if (!string.IsNullOrEmpty(propertyValueAsHtml))
		{
			label.Text = SPHttpUtility.NoEncode(propertyValueAsHtml);
		}
	}

	protected string GetPropertyValue(object dataItem, string dataFieldName)
	{
		return DataBoundFieldHelpers.GetPropertyValue(dataItem, dataFieldName, string.Empty, base.DesignMode, htmlEncode: false);
	}

	protected string GetPropertyValueAsHtml(object dataItem, string dataFieldName)
	{
		return DataBoundFieldHelpers.GetPropertyValue(dataItem, dataFieldName, string.Empty, base.DesignMode, htmlEncode: true);
	}
}
