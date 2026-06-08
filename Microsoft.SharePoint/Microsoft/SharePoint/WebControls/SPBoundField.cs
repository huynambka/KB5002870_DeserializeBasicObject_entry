using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200238E RID: 9102
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SPBoundField : DataControlField
	{
		// Token: 0x17006A74 RID: 27252
		// (get) Token: 0x060164A7 RID: 91303 RVA: 0x00888FB0 File Offset: 0x008871B0
		// (set) Token: 0x060164A8 RID: 91304 RVA: 0x00888FDD File Offset: 0x008871DD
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
				this.OnFieldChanged();
			}
		}

		// Token: 0x060164AA RID: 91306 RVA: 0x00889000 File Offset: 0x00887200
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void InitializeCell(DataControlFieldCell cell, DataControlCellType cellType, DataControlRowState rowState, int rowIndex)
		{
			base.InitializeCell(cell, cellType, rowState, rowIndex);
			if (cellType == DataControlCellType.DataCell)
			{
				Control childControlInstance = this.GetChildControlInstance();
				cell.Controls.Add(childControlInstance);
				if ((rowState & DataControlRowState.Insert) == DataControlRowState.Normal && !string.IsNullOrEmpty(this.DataField))
				{
					childControlInstance.DataBinding += this.DataBindingEventHandler;
				}
			}
		}

		// Token: 0x060164AB RID: 91307 RVA: 0x00889053 File Offset: 0x00887253
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override DataControlField CreateField()
		{
			return new SPBoundField();
		}

		// Token: 0x060164AC RID: 91308 RVA: 0x0088905C File Offset: 0x0088725C
		private void DataBindingEventHandler(object sender, EventArgs e)
		{
			Control control = (Control)sender;
			if (control.NamingContainer == null)
			{
				throw new ArgumentException(SPResource.GetString("BoundFieldNoNamingContainer", new object[0]));
			}
			object dataItem = DataBinder.GetDataItem(control.NamingContainer);
			if (dataItem == null && !base.DesignMode)
			{
				throw new ArgumentException(SPResource.GetString("BoundFieldDataItemNotFound", new object[0]));
			}
			if (this.dataFieldPropertyDescriptor == null)
			{
				PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(dataItem);
				this.dataFieldPropertyDescriptor = DataBoundFieldHelpers.GetProperty(properties, this.DataField, base.DesignMode);
			}
			this.ChildControlDataBinding(control, dataItem, this.dataFieldPropertyDescriptor);
		}

		// Token: 0x060164AD RID: 91309 RVA: 0x008890F0 File Offset: 0x008872F0
		protected virtual Control GetChildControlInstance()
		{
			return new Label();
		}

		// Token: 0x060164AE RID: 91310 RVA: 0x008890F8 File Offset: 0x008872F8
		protected virtual void ChildControlDataBinding(Control childControl, object dataItem, MemberDescriptor dataFieldPropertyDescriptor)
		{
			Label label = (Label)childControl;
			string propertyValueAsHtml = this.GetPropertyValueAsHtml(dataItem, dataFieldPropertyDescriptor.Name);
			if (!string.IsNullOrEmpty(propertyValueAsHtml))
			{
				label.Text = SPHttpUtility.NoEncode(propertyValueAsHtml);
			}
		}

		// Token: 0x060164AF RID: 91311 RVA: 0x0088912E File Offset: 0x0088732E
		protected string GetPropertyValue(object dataItem, string dataFieldName)
		{
			return DataBoundFieldHelpers.GetPropertyValue(dataItem, dataFieldName, string.Empty, base.DesignMode, false);
		}

		// Token: 0x060164B0 RID: 91312 RVA: 0x00889143 File Offset: 0x00887343
		protected string GetPropertyValueAsHtml(object dataItem, string dataFieldName)
		{
			return DataBoundFieldHelpers.GetPropertyValue(dataItem, dataFieldName, string.Empty, base.DesignMode, true);
		}

		// Token: 0x0400E3EB RID: 58347
		private PropertyDescriptor dataFieldPropertyDescriptor;
	}
}
