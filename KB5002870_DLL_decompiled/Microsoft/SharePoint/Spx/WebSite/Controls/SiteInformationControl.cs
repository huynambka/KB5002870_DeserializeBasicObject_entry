using System;
using System.ComponentModel;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.Security.Application;
using Microsoft.SharePoint.Spx.WebsiteCore;

namespace Microsoft.SharePoint.Spx.WebSite.Controls;

[DefaultProperty("InfoType")]
[ToolboxData("<{0}:SiteInformationControl runat=\"server\" />")]
public class SiteInformationControl : FloatableControl, INamingContainer
{
	private string infoType;

	private string cultureName;

	[Category("Misc")]
	[DefaultValue("")]
	[Description("This attribute is required and must contain either of the three values, Title, Description or FooterText")]
	[Localizable(false)]
	public string InfoType
	{
		get
		{
			return infoType;
		}
		set
		{
			if (value != null)
			{
				value = value.Trim();
			}
			infoType = value;
		}
	}

	[Category("Misc")]
	[DefaultValue("en-US")]
	[Description("A string representing the name for the culture that is used to identify the local and language in which to render results.  The default value for the property is \"en-US\".")]
	[Localizable(false)]
	public string CultureName
	{
		get
		{
			if (cultureName != null && cultureName.Length != 0)
			{
				return cultureName;
			}
			return SPContext.Current.Web.Locale.Name;
		}
		set
		{
			cultureName = value;
			if (cultureName != null)
			{
				cultureName = cultureName.Trim();
			}
		}
	}

	public override ControlCollection Controls
	{
		get
		{
			EnsureChildControls();
			return base.Controls;
		}
	}

	public SiteInformationControl()
		: base(HtmlTextWriterTag.Span)
	{
	}

	public override void RenderBeginTag(HtmlTextWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		base.RenderBeginTag(writer);
		if (!Unit.Empty.Equals(Width) && !base.DesignMode && Page != null && Page.Request.Browser.Browser.Contains("Firefox"))
		{
			writer.AddStyleAttribute(HtmlTextWriterStyle.Width, Width.ToString());
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
		}
	}

	public override void RenderEndTag(HtmlTextWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (!Unit.Empty.Equals(Width) && !base.DesignMode && Page != null && Page.Request.Browser.Browser.Contains("Firefox"))
		{
			writer.RenderEndTag();
		}
		base.RenderEndTag(writer);
	}

	public override void DataBind()
	{
		OnDataBinding(EventArgs.Empty);
		EnsureChildControls();
		DataBindChildren();
	}

	protected virtual void RecreateChildControls()
	{
		base.ChildControlsCreated = false;
		EnsureChildControls();
	}

	protected override void Render(HtmlTextWriter writer)
	{
		if (base.DesignMode)
		{
			EnsureChildControls();
		}
		base.Render(writer);
	}

	protected override void AddAttributesToRender(HtmlTextWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		base.AddAttributesToRender(writer);
		if (!Unit.Empty.Equals(Width) && !Unit.Empty.Equals(Height))
		{
			if (!base.DesignMode && Page != null && Page.Request.Browser.Browser.Contains("Firefox"))
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "-moz-inline-box");
			}
			else
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "inline-block");
			}
		}
	}

	protected override void RenderContents(HtmlTextWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (string.IsNullOrEmpty(InfoType))
		{
			return;
		}
		try
		{
			SPWeb web = SPContext.Current.Web;
			string property = PublicSite.GetProperty(web, InfoType);
			writer.RenderBeginTag(HtmlTextWriterTag.Span);
			if (!string.IsNullOrEmpty(property))
			{
				property = "<Text>" + property + "</Text>";
				using XmlReader reader = XmlReader.Create(new StringReader(property));
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.XmlResolver = null;
				xmlDocument.Load(reader);
				writer.Write(AntiXss.HtmlEncode(xmlDocument.InnerText));
			}
			writer.RenderEndTag();
		}
		catch (XmlException)
		{
		}
	}
}
