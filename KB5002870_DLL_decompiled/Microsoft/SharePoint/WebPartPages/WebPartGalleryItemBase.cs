using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class WebPartGalleryItemBase : WebPartGalleryItem
{
	private string m_strWebPartContent;

	private readonly WebPartGallerySource source;

	private readonly Page page;

	public override WebPartGallerySource Source => source;

	public override string V3PickerKey => string.Empty;

	internal override string ListTemplate => null;

	public override string RibbonCommand => null;

	public override bool IsSafeAgainstScript => false;

	public override string WebPartContent
	{
		get
		{
			return m_strWebPartContent;
		}
		set
		{
			m_strWebPartContent = value;
		}
	}

	public override string OnClientAdd => null;

	public override SPWeb CurrentWeb => SPContext.Current.Web;

	internal sealed override bool SafeControlCheckEnabled
	{
		get
		{
			SPWebPartManager sPWebPartManager = (SPWebPartManager)WebPartManager.GetCurrentWebPartManager(page);
			if (sPWebPartManager != null)
			{
				return !sPWebPartManager.DisableSafeControlsCheck;
			}
			return true;
		}
	}

	protected WebPartGalleryItemBase(WebPartGallerySource source, Page page)
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		if (page == null)
		{
			throw new ArgumentNullException("page");
		}
		this.source = source;
		this.page = page;
	}

	internal override bool IsSafeToAdd()
	{
		return true;
	}

	public abstract System.Web.UI.WebControls.WebParts.WebPart Instantiate();

	public override string GetPreviewHtml()
	{
		SPContext.Current.SetDesignTimeContext(SPContext.Current.Web, null);
		System.Web.UI.WebControls.WebParts.WebPart webPart = Instantiate();
		WebPart webPart2 = webPart as WebPart;
		if (webPart2 != null)
		{
			webPart2.SuppressWebPartChrome = true;
			webPart2.RenderMode = RenderMode.Preview;
		}
		page.Controls.Add(webPart);
		try
		{
			if (webPart is IDesignerEventAccessor designerEventAccessor)
			{
				designerEventAccessor.OnDesignerPreRender(EventArgs.Empty);
			}
			else
			{
				CallWithReflection(webPart, "OnPreRender", EventArgs.Empty);
			}
			if (webPart is IDesignTimeHtmlProvider designTimeHtmlProvider)
			{
				return designTimeHtmlProvider.GetDesignTimeHtml();
			}
			StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
			HtmlTextWriter arg = new HtmlTextWriter(stringWriter);
			if (!CallWithReflection(webPart, "Render", arg))
			{
				stringWriter = new StringWriter(CultureInfo.CurrentCulture);
				arg = new HtmlTextWriter(stringWriter);
				webPart.RenderBeginTag(arg);
				webPart.RenderControl(arg);
				webPart.RenderEndTag(arg);
			}
			return stringWriter.ToString();
		}
		finally
		{
			if (webPart2 != null)
			{
				webPart2.SaveProperties = false;
				webPart2.SaveSomeProperties = false;
			}
			page.Controls.Remove(webPart);
		}
	}

	protected System.Web.UI.WebControls.WebParts.WebPart InstantiateFromXml(XmlDocument webPartXml)
	{
		return InstantiateFromXml(new XmlNodeReader(webPartXml.DocumentElement));
	}

	protected System.Web.UI.WebControls.WebParts.WebPart InstantiateFromXml(string webPartXml)
	{
		XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(webPartXml));
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		return InstantiateFromXml(xmlTextReader);
	}

	private System.Web.UI.WebControls.WebParts.WebPart InstantiateFromXml(XmlReader reader)
	{
		SPWebPartManager manager = (SPWebPartManager)WebPartManager.GetCurrentWebPartManager(page);
		WebPartImporter webPartImporter = WebPartImporter.Import(manager, reader, clearConnections: true, SPContext.Current.Web);
		if (webPartImporter.ImportedWebPart == null)
		{
			throw new WebPartPageUserException(webPartImporter.ErrorMessage);
		}
		return webPartImporter.ImportedWebPart;
	}

	private static bool CallWithReflection(System.Web.UI.WebControls.WebParts.WebPart part, string pageEvent, object arg)
	{
		try
		{
			MethodInfo method = part.GetType().GetMethod(pageEvent, BindingFlags.Instance | BindingFlags.NonPublic, null, new Type[1] { arg.GetType() }, null);
			if (method != null)
			{
				method.Invoke(part, new object[1] { arg });
				return true;
			}
		}
		catch
		{
		}
		return false;
	}
}
