using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Web.UI;
using System.Web.UI.Design;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Spx.WebSite.Controls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Spx.WebSite.ApplicationPages;

public sealed class ControlManager
{
	private ControlManager()
	{
	}

	public static string GetDesignTimeHtml(string outerHtml)
	{
		try
		{
			using DesignSurface designSurface = new DesignSurface();
			ElementDesigner elementDesigner = GetElementDesigner(designSurface, outerHtml);
			ViewRendering viewRendering = elementDesigner.Designer.GetViewRendering();
			return viewRendering.Content;
		}
		catch (Exception ex)
		{
			return ex.Message;
		}
	}

	private static ElementDesigner GetElementDesigner(DesignSurface designSurface, string outerHtml)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Expected O, but got Unknown
		IDesignerHost designerHost = designSurface.GetService(typeof(IDesignerHost)) as IDesignerHost;
		ITypeResolutionService typeResolutionService = new TypeResolutionService();
		designerHost.AddService(typeof(ITypeResolutionService), typeResolutionService);
		IResourceUrlGenerator serviceInstance = new ResourceUrlGenerator();
		designerHost.AddService(typeof(IResourceUrlGenerator), serviceInstance);
		Page page = new Page();
		Type typeFromHandle = typeof(PageDesigner);
		TypeDescriptor.AddAttributes(page, new DesignerAttribute(typeFromHandle, typeof(IRootDesigner)));
		designerHost.Container.Add(page);
		PageDesigner pageDesigner = designerHost.GetDesigner(page) as PageDesigner;
		pageDesigner.InitializeInternal(typeResolutionService);
		try
		{
			if (SPContext.IsCurrentContextInitialized && SPContext.Current.Web != null)
			{
				if (!SPUtility.CheckMarkupForSafeControls(SPContext.Current.Web, designerHost.ToString()))
				{
					throw new InvalidOperationException();
				}
			}
			else
			{
				ULS.SendTraceTag(539066783u, ULSCat.msoulscat_spx_general, ULSTraceLevel.Medium, "GetElementDesigner not calling CheckMarkupForSafeControls as currnet context check fail");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(539067358u, ULSCat.msoulscat_spx_general, ULSTraceLevel.Medium, "GetElementDesigner catch exception on CheckMarkupForSafeControls Exception: {0}", ex);
		}
		AllowUnsafeControlsOverride val = new AllowUnsafeControlsOverride();
		Control control;
		try
		{
			control = ControlParser.ParseControl(designerHost, outerHtml);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		if (control == null || control.GetType().Assembly != typeof(FloatableControl).Assembly)
		{
			throw new ArgumentException("Unexpected control type");
		}
		ElementDesigner elementDesigner = new ElementDesigner(control, designerHost, page, outerHtml);
		designerHost.Container.Add(control);
		elementDesigner.Initialize();
		return elementDesigner;
	}
}
