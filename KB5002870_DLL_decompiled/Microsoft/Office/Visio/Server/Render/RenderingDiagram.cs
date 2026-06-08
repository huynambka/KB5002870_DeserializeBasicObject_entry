using System.Collections.Generic;
using Microsoft.Office.Visio.Server.Common;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.Render;

internal sealed class RenderingDiagram : RObject
{
	private RenderingPageCollection renderingPages;

	private Document document;

	private bool processMultiplePages;

	internal Document Document
	{
		get
		{
			return document;
		}
		set
		{
			document = value;
		}
	}

	internal RenderingDiagram(Document document)
	{
		this.document = document;
		renderingPages = new RenderingPageCollection();
	}

	private void ReleaseDocument()
	{
		document = null;
	}

	public void Render(IRenderingObserver observer, bool firstPageOnly)
	{
		Logger.Current.StartMethodTag(1624218u, LogCategory.RDM, "RenderingDiagram.Render");
		processMultiplePages = !firstPageOnly;
		for (int i = 0; i < Document.Pages.Count; i = checked(i + 1))
		{
			Page page = Document.Pages[i];
			if (page.IsRenderable)
			{
				Translate(page, observer);
				if (firstPageOnly)
				{
					break;
				}
			}
		}
		processMultiplePages = false;
	}

	private RenderingPage Translate(Page page, IRenderingObserver observer)
	{
		Logger.Current.StartMethodTag(1624219u, LogCategory.RDM, "RenderingDiagram.Translate(Page, IRenderingObserver");
		RenderingPage renderingPage = new RenderingPage(page.Name);
		HighContrastSettings hcSettings = new HighContrastSettings(isHc: false, "", "");
		renderingPage.Translate(page, observer, hcSettings);
		renderingPages.Add(page.Name, renderingPage);
		if (!processMultiplePages)
		{
			ReleaseDocument();
		}
		return renderingPage;
	}

	public void Rasterize()
	{
		Logger.Current.StartMethodTag(1624220u, LogCategory.RDM, "RenderingDiagram.Rasterize");
		foreach (KeyValuePair<string, RenderingPage> item in renderingPages.Dic)
		{
			item.Value.Rasterize();
		}
	}

	public void SavePngToFile(string folder, string pngFilePrefix)
	{
		foreach (KeyValuePair<string, RenderingPage> item in renderingPages.Dic)
		{
			item.Value.SavePngToFile(folder, pngFilePrefix);
		}
	}
}
