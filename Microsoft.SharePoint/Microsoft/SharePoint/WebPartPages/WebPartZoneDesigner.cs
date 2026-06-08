using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.Design;
using System.Web.UI.Design.WebControls.WebParts;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FCA RID: 12234
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	internal sealed class WebPartZoneDesigner : WebPartZoneDesigner
	{
		// Token: 0x17009857 RID: 38999
		// (get) Token: 0x0601D9F2 RID: 121330 RVA: 0x00A355F1 File Offset: 0x00A337F1
		private WebPartZone WebPartZone
		{
			get
			{
				return base.Component as WebPartZone;
			}
		}

		// Token: 0x17009858 RID: 39000
		// (get) Token: 0x0601D9F3 RID: 121331 RVA: 0x00A355FE File Offset: 0x00A337FE
		protected override bool UsePreviewControl
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0601D9F4 RID: 121332 RVA: 0x00A35604 File Offset: 0x00A33804
		public override string GetDesignTimeHtml(DesignerRegionCollection regions)
		{
			if (regions != null)
			{
				DesignerRegionCollection designerRegionCollection = new DesignerRegionCollection();
				string designTimeHtml = base.GetDesignTimeHtml(designerRegionCollection);
				foreach (object obj in designerRegionCollection)
				{
					DesignerRegion designerRegion = (DesignerRegion)obj;
					TemplatedEditableDesignerRegion templatedEditableDesignerRegion = designerRegion as TemplatedEditableDesignerRegion;
					if (templatedEditableDesignerRegion != null)
					{
						regions.Add(new WebPartZoneDesigner.WebPartEditableDesignerRegion(this.WebPartZone, templatedEditableDesignerRegion.TemplateDefinition));
					}
					else
					{
						regions.Add(designerRegion);
					}
				}
				return designTimeHtml;
			}
			return base.GetDesignTimeHtml(null);
		}

		// Token: 0x02002FCB RID: 12235
		private sealed class WebPartEditableDesignerRegion : TemplatedEditableDesignerRegion
		{
			// Token: 0x0601D9F6 RID: 121334 RVA: 0x00A356A8 File Offset: 0x00A338A8
			public WebPartEditableDesignerRegion(WebPartZone zone, TemplateDefinition templateDefinition)
				: base(templateDefinition)
			{
				base.Properties[typeof(Control)] = zone;
				this._zone = zone;
			}

			// Token: 0x0601D9F7 RID: 121335 RVA: 0x00A356D0 File Offset: 0x00A338D0
			private string GetChildDesignTimeHtml(Control control, ref DesignerRegionCollection regions)
			{
				IDesignTimeHtmlProvider designTimeHtmlProvider = control as IDesignTimeHtmlProvider;
				if (designTimeHtmlProvider != null)
				{
					Type type = control.GetType();
					while (type != typeof(object))
					{
						object[] customAttributes = type.GetCustomAttributes(typeof(DesignerAttribute), false);
						if (customAttributes != null && customAttributes.Length > 0)
						{
							break;
						}
						type = type.BaseType;
					}
					if (type != null && typeof(IDesignTimeHtmlProvider).IsAssignableFrom(type))
					{
						designTimeHtmlProvider = null;
					}
				}
				string text;
				if (designTimeHtmlProvider != null)
				{
					text = designTimeHtmlProvider.GetDesignTimeHtml();
					regions = new DesignerRegionCollection();
				}
				else
				{
					ViewRendering viewRendering = ControlDesigner.GetViewRendering(control);
					text = viewRendering.Content;
					regions = viewRendering.Regions;
				}
				return text;
			}

			// Token: 0x0601D9F8 RID: 121336 RVA: 0x00A35770 File Offset: 0x00A33970
			public override ViewRendering GetChildViewRendering(Control control)
			{
				if (control == null)
				{
					throw new ArgumentNullException();
				}
				WebPart webPart = control as WebPart;
				if (webPart == null)
				{
					throw new ArgumentException();
				}
				DesignerRegionCollection designerRegionCollection = null;
				string childDesignTimeHtml = this.GetChildDesignTimeHtml(control, ref designerRegionCollection);
				SPWebPartManager spwebPartManager = WebPartManager.GetCurrentWebPartManager(webPart.Page) as SPWebPartManager;
				SPChrome.SPChromeHelper spchromeHelper = new SPChrome.SPChromeHelper(this._zone, spwebPartManager, SPContext.Current.Web, true);
				spchromeHelper.SetupForRender(webPart);
				StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
				HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
				spchromeHelper.RenderHeader(htmlTextWriter);
				htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Id, "WebPartContent");
				if (string.IsNullOrEmpty(childDesignTimeHtml))
				{
					htmlTextWriter.AddAttribute("PreviewAvailable", "false");
				}
				htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Div);
				if (!string.IsNullOrEmpty(childDesignTimeHtml))
				{
					htmlTextWriter.Write(childDesignTimeHtml);
				}
				htmlTextWriter.RenderEndTag();
				spchromeHelper.RenderFooter(htmlTextWriter);
				return new ViewRendering(stringWriter.ToString(), designerRegionCollection);
			}

			// Token: 0x04018C69 RID: 101481
			private WebPartZone _zone;
		}
	}
}
