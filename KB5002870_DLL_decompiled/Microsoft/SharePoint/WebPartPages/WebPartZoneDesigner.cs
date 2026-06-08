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

namespace Microsoft.SharePoint.WebPartPages;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class WebPartZoneDesigner : System.Web.UI.Design.WebControls.WebParts.WebPartZoneDesigner
{
	private sealed class WebPartEditableDesignerRegion : TemplatedEditableDesignerRegion
	{
		private WebPartZone _zone;

		public WebPartEditableDesignerRegion(WebPartZone zone, TemplateDefinition templateDefinition)
			: base(templateDefinition)
		{
			base.Properties[typeof(Control)] = zone;
			_zone = zone;
		}

		private string GetChildDesignTimeHtml(Control control, ref DesignerRegionCollection regions)
		{
			IDesignTimeHtmlProvider designTimeHtmlProvider = control as IDesignTimeHtmlProvider;
			if (designTimeHtmlProvider != null)
			{
				Type type = control.GetType();
				while (type != typeof(object))
				{
					object[] customAttributes = type.GetCustomAttributes(typeof(DesignerAttribute), inherit: false);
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
			string text = null;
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

		public override ViewRendering GetChildViewRendering(Control control)
		{
			if (control == null)
			{
				throw new ArgumentNullException();
			}
			if (!(control is System.Web.UI.WebControls.WebParts.WebPart webPart))
			{
				throw new ArgumentException();
			}
			string text = null;
			DesignerRegionCollection regions = null;
			text = GetChildDesignTimeHtml(control, ref regions);
			SPWebPartManager webPartManager = WebPartManager.GetCurrentWebPartManager(webPart.Page) as SPWebPartManager;
			SPChrome.SPChromeHelper sPChromeHelper = new SPChrome.SPChromeHelper(_zone, webPartManager, SPContext.Current.Web, designTimeHtml: true);
			sPChromeHelper.SetupForRender(webPart);
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
			sPChromeHelper.RenderHeader(htmlTextWriter);
			htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Id, "WebPartContent");
			if (string.IsNullOrEmpty(text))
			{
				htmlTextWriter.AddAttribute("PreviewAvailable", "false");
			}
			htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Div);
			if (!string.IsNullOrEmpty(text))
			{
				htmlTextWriter.Write(text);
			}
			htmlTextWriter.RenderEndTag();
			sPChromeHelper.RenderFooter(htmlTextWriter);
			return new ViewRendering(stringWriter.ToString(), regions);
		}
	}

	private WebPartZone WebPartZone => base.Component as WebPartZone;

	protected override bool UsePreviewControl => false;

	public override string GetDesignTimeHtml(DesignerRegionCollection regions)
	{
		if (regions != null)
		{
			DesignerRegionCollection designerRegionCollection = new DesignerRegionCollection();
			string designTimeHtml = base.GetDesignTimeHtml(designerRegionCollection);
			{
				foreach (DesignerRegion item in designerRegionCollection)
				{
					if (item is TemplatedEditableDesignerRegion templatedEditableDesignerRegion)
					{
						regions.Add(new WebPartEditableDesignerRegion(WebPartZone, templatedEditableDesignerRegion.TemplateDefinition));
					}
					else
					{
						regions.Add(item);
					}
				}
				return designTimeHtml;
			}
		}
		return base.GetDesignTimeHtml((DesignerRegionCollection)null);
	}
}
