using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.Design;
using System.Web.UI.Design.WebControls.WebParts;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class DataFormWebPartDesigner : WebPartDesigner
{
	internal sealed class DataFormWebPartDesignerRegion : TemplatedEditableDesignerRegion
	{
		private sealed class TemplateObject
		{
			private ITemplate _templateProperty;

			internal ITemplate TemplateProperty
			{
				get
				{
					return _templateProperty;
				}
				set
				{
					_templateProperty = value;
				}
			}
		}

		internal DataFormWebPartDesignerRegion(DataFormWebPartDesigner designer)
			: base(new TemplateDefinition(designer, "Region", new TemplateObject(), "TemplateProperty"))
		{
			base.Properties[typeof(Control)] = designer.Component;
			IsSingleInstanceTemplate = false;
		}
	}

	private bool _isPreRendered;

	public DataFormWebPartDesigner()
	{
		SetViewFlags(ViewFlags.DesignTimeHtmlRequiresLoadComplete, setFlag: true);
	}

	public override string GetDesignTimeHtml(DesignerRegionCollection regions)
	{
		regions.Add(new DataFormWebPartDesignerRegion(this));
		if (base.Component is DataFormWebPart)
		{
			DataFormWebPart dataFormWebPart = base.Component as DataFormWebPart;
			if (!_isPreRendered && !dataFormWebPart.AllowXSLTEditing)
			{
				if (dataFormWebPart is IDesignerEventAccessor designerEventAccessor)
				{
					designerEventAccessor.OnDesignerPreRender(EventArgs.Empty);
				}
				_isPreRendered = true;
			}
			PartChromeType chromeType = dataFormWebPart.ChromeType;
			dataFormWebPart.ChromeType = PartChromeType.None;
			string fullDesignTimeHtml = dataFormWebPart.GetFullDesignTimeHtml();
			dataFormWebPart.ChromeType = chromeType;
			return fullDesignTimeHtml;
		}
		return string.Empty;
	}

	public override void Initialize(IComponent component)
	{
		base.Initialize(component);
		if (component.Site.GetService(typeof(IDesignerHost)) is IDesignerHost designerHost && designerHost.GetDesigner(designerHost.RootComponent) is WebFormsRootDesigner webFormsRootDesigner)
		{
			webFormsRootDesigner.LoadComplete += OnLoadComplete;
		}
	}

	public void OnLoadComplete(object sender, EventArgs e)
	{
		Control control = base.Component as Control;
		if (!(base.Component is DataFormWebPart dataFormWebPart))
		{
			return;
		}
		if (!dataFormWebPart.AllowXSLTEditing && dataFormWebPart is IDesignerEventAccessor designerEventAccessor)
		{
			designerEventAccessor.OnDesignerLoad(e);
		}
		if (SPContext.Current != null && SPContext.Current.IsRemoteAuthoringTime && dataFormWebPart.DataSource is Control control2)
		{
			IDesignerHost host = base.Component.Site.GetService(typeof(IDesignerHost)) as IDesignerHost;
			foreach (Control control5 in control.Controls)
			{
				if (!(control5 is IDataSource))
				{
					continue;
				}
				if (control2.ID == control5.ID && !string.IsNullOrEmpty(control2.ID))
				{
					dataFormWebPart.DataSource = (IDataSource)control5;
					break;
				}
				if (string.IsNullOrEmpty(control2.ID) && string.IsNullOrEmpty(control5.ID))
				{
					string text = ControlPersister.PersistControl(control5, host);
					string text2 = ControlPersister.PersistControl(control2, host);
					if (text == text2)
					{
						dataFormWebPart.DataSource = (IDataSource)control5;
						break;
					}
				}
			}
		}
		SPDataSource sPDataSource = dataFormWebPart.DataSource as SPDataSource;
		if (control == null || sPDataSource == null)
		{
			return;
		}
		foreach (Control control6 in control.Controls)
		{
			SetSPContext(control6, sPDataSource);
		}
	}

	internal void SetSPContext(Control control, SPDataSource spDataSource)
	{
		if (!(base.Component is DataFormWebPart))
		{
			return;
		}
		DataFormWebPart dataFormWebPart = base.Component as DataFormWebPart;
		if (spDataSource == null || dataFormWebPart.Web == null)
		{
			return;
		}
		if (spDataSource.DataSourceMode == SPDataSourceMode.ListItem)
		{
			SPContext sPContext = null;
			string text = spDataSource.ListItemID.ToString(CultureInfo.InvariantCulture);
			if (dataFormWebPart.FormContexts.ContainsKey(text))
			{
				sPContext = dataFormWebPart.FormContexts[text];
			}
			else
			{
				sPContext = SPContext.GetContext(dataFormWebPart.CurrentContext, text, ((IListWebPart)dataFormWebPart).ListId, dataFormWebPart.CurrentWeb);
				dataFormWebPart.FormContexts[text] = sPContext;
			}
			dataFormWebPart.RecursivelyAddFormFieldContext(control, sPContext);
		}
		else
		{
			dataFormWebPart.RecursivelyAddFormFieldContext(control, null);
		}
	}
}
