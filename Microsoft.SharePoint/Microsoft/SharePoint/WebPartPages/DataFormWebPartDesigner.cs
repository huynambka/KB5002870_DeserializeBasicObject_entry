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

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DC1 RID: 11713
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	internal sealed class DataFormWebPartDesigner : WebPartDesigner
	{
		// Token: 0x0601C68D RID: 116365 RVA: 0x009B1B5B File Offset: 0x009AFD5B
		public DataFormWebPartDesigner()
		{
			base.SetViewFlags(ViewFlags.DesignTimeHtmlRequiresLoadComplete, true);
		}

		// Token: 0x0601C68E RID: 116366 RVA: 0x009B1B6C File Offset: 0x009AFD6C
		public override string GetDesignTimeHtml(DesignerRegionCollection regions)
		{
			regions.Add(new DataFormWebPartDesigner.DataFormWebPartDesignerRegion(this));
			if (base.Component is DataFormWebPart)
			{
				DataFormWebPart dataFormWebPart = base.Component as DataFormWebPart;
				if (!this._isPreRendered && !dataFormWebPart.AllowXSLTEditing)
				{
					IDesignerEventAccessor designerEventAccessor = dataFormWebPart as IDesignerEventAccessor;
					if (designerEventAccessor != null)
					{
						designerEventAccessor.OnDesignerPreRender(EventArgs.Empty);
					}
					this._isPreRendered = true;
				}
				PartChromeType chromeType = dataFormWebPart.ChromeType;
				dataFormWebPart.ChromeType = PartChromeType.None;
				string fullDesignTimeHtml = dataFormWebPart.GetFullDesignTimeHtml();
				dataFormWebPart.ChromeType = chromeType;
				return fullDesignTimeHtml;
			}
			return string.Empty;
		}

		// Token: 0x0601C68F RID: 116367 RVA: 0x009B1BF0 File Offset: 0x009AFDF0
		public override void Initialize(IComponent component)
		{
			base.Initialize(component);
			IDesignerHost designerHost = component.Site.GetService(typeof(IDesignerHost)) as IDesignerHost;
			if (designerHost != null)
			{
				WebFormsRootDesigner webFormsRootDesigner = designerHost.GetDesigner(designerHost.RootComponent) as WebFormsRootDesigner;
				if (webFormsRootDesigner != null)
				{
					webFormsRootDesigner.LoadComplete += this.OnLoadComplete;
				}
			}
		}

		// Token: 0x0601C690 RID: 116368 RVA: 0x009B1C4C File Offset: 0x009AFE4C
		public void OnLoadComplete(object sender, EventArgs e)
		{
			Control control = base.Component as Control;
			DataFormWebPart dataFormWebPart = base.Component as DataFormWebPart;
			if (dataFormWebPart != null)
			{
				if (!dataFormWebPart.AllowXSLTEditing)
				{
					IDesignerEventAccessor designerEventAccessor = dataFormWebPart as IDesignerEventAccessor;
					if (designerEventAccessor != null)
					{
						designerEventAccessor.OnDesignerLoad(e);
					}
				}
				if (SPContext.Current != null && SPContext.Current.IsRemoteAuthoringTime)
				{
					Control control2 = dataFormWebPart.DataSource as Control;
					if (control2 != null)
					{
						IDesignerHost designerHost = base.Component.Site.GetService(typeof(IDesignerHost)) as IDesignerHost;
						foreach (object obj in control.Controls)
						{
							Control control3 = (Control)obj;
							if (control3 is IDataSource)
							{
								if (control2.ID == control3.ID && !string.IsNullOrEmpty(control2.ID))
								{
									dataFormWebPart.DataSource = (IDataSource)control3;
									break;
								}
								if (string.IsNullOrEmpty(control2.ID) && string.IsNullOrEmpty(control3.ID))
								{
									string text = ControlPersister.PersistControl(control3, designerHost);
									string text2 = ControlPersister.PersistControl(control2, designerHost);
									if (text == text2)
									{
										dataFormWebPart.DataSource = (IDataSource)control3;
										break;
									}
								}
							}
						}
					}
				}
				SPDataSource spdataSource = dataFormWebPart.DataSource as SPDataSource;
				if (control != null && spdataSource != null)
				{
					foreach (object obj2 in control.Controls)
					{
						Control control4 = (Control)obj2;
						this.SetSPContext(control4, spdataSource);
					}
				}
			}
		}

		// Token: 0x0601C691 RID: 116369 RVA: 0x009B1E1C File Offset: 0x009B001C
		internal void SetSPContext(Control control, SPDataSource spDataSource)
		{
			if (base.Component is DataFormWebPart)
			{
				DataFormWebPart dataFormWebPart = base.Component as DataFormWebPart;
				if (spDataSource != null && dataFormWebPart.Web != null)
				{
					if (spDataSource.DataSourceMode == SPDataSourceMode.ListItem)
					{
						string text = spDataSource.ListItemID.ToString(CultureInfo.InvariantCulture);
						SPContext spcontext;
						if (dataFormWebPart.FormContexts.ContainsKey(text))
						{
							spcontext = dataFormWebPart.FormContexts[text];
						}
						else
						{
							spcontext = SPContext.GetContext(dataFormWebPart.CurrentContext, text, ((IListWebPart)dataFormWebPart).ListId, dataFormWebPart.CurrentWeb);
							dataFormWebPart.FormContexts[text] = spcontext;
						}
						dataFormWebPart.RecursivelyAddFormFieldContext(control, spcontext);
						return;
					}
					dataFormWebPart.RecursivelyAddFormFieldContext(control, null);
				}
			}
		}

		// Token: 0x040179F6 RID: 96758
		private bool _isPreRendered;

		// Token: 0x02002DC2 RID: 11714
		internal sealed class DataFormWebPartDesignerRegion : TemplatedEditableDesignerRegion
		{
			// Token: 0x0601C692 RID: 116370 RVA: 0x009B1EC3 File Offset: 0x009B00C3
			internal DataFormWebPartDesignerRegion(DataFormWebPartDesigner designer)
				: base(new TemplateDefinition(designer, "Region", new DataFormWebPartDesigner.DataFormWebPartDesignerRegion.TemplateObject(), "TemplateProperty"))
			{
				base.Properties[typeof(Control)] = designer.Component;
				this.IsSingleInstanceTemplate = false;
			}

			// Token: 0x02002DC3 RID: 11715
			private sealed class TemplateObject
			{
				// Token: 0x170093BC RID: 37820
				// (get) Token: 0x0601C693 RID: 116371 RVA: 0x009B1F02 File Offset: 0x009B0102
				// (set) Token: 0x0601C694 RID: 116372 RVA: 0x009B1F0A File Offset: 0x009B010A
				internal ITemplate TemplateProperty
				{
					get
					{
						return this._templateProperty;
					}
					set
					{
						this._templateProperty = value;
					}
				}

				// Token: 0x040179F7 RID: 96759
				private ITemplate _templateProperty;
			}
		}
	}
}
