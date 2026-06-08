using System;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal;

internal class WikiPageBuilder : HtmlTextWriter
{
	private int nColumns;

	private SPFile page;

	private SPLimitedWebPartManager lwpm;

	public SPLimitedWebPartManager LimitedWebPartManager
	{
		get
		{
			if (lwpm == null)
			{
				lwpm = page.GetLimitedWebPartManager(PersonalizationScope.Shared);
			}
			return lwpm;
		}
	}

	public WikiPageBuilder(SPFile page)
		: base(new StringWriter(CultureInfo.CurrentCulture))
	{
		if (page == null)
		{
			throw new ArgumentNullException("page");
		}
		this.page = page;
	}

	public void Init()
	{
		Write(CommunitiesConstants.WikiPageHtmlTableStart);
	}

	public void StartColumn(string style)
	{
		Write(CommunitiesConstants.WikiPageHtmlColumStart, (nColumns != 0) ? "class=\"ms-wiki-columnSpacing\"" : "", style);
		checked
		{
			nColumns++;
			Write(CommunitiesConstants.WikiPageHtmlDivStart);
		}
	}

	public void CloseColumn()
	{
		Write(CommunitiesConstants.WikiPageHtmlDivEnd);
		Write(CommunitiesConstants.WikiPageHtmlColumEnd);
	}

	public void AddNewParagraph()
	{
		Write(CommunitiesConstants.WikiPageHtmlParaBreak);
	}

	public void AddWebPart(WebPart webpart)
	{
		if (webpart == null)
		{
			throw new ArgumentNullException("webpart");
		}
		string text = Guid.NewGuid().ToString();
		webpart.ID = "g_" + text.Replace('-', '_');
		LimitedWebPartManager.AddWebPart(webpart, CommunitiesConstants.WikiPageWebPartZoneId, 0);
		Write(CommunitiesConstants.WikiPageHtmlWebPartDivFormat, text);
	}

	public void AddListViewWebPart(SPList list, SPView view, string webPartName = null, bool? isCSR = null)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		WebPart val = SPWebPartManager.CreateWebPartFromList(list);
		if (webPartName != null)
		{
			((Part)(object)val).Title = webPartName;
		}
		XsltListViewWebPart val2 = (XsltListViewWebPart)(object)((val is XsltListViewWebPart) ? val : null);
		if (val2 != null)
		{
			((BaseXsltListWebPart)val2).ViewGuid = view.ID.ToString();
			if (isCSR.HasValue)
			{
				((BaseXsltListWebPart)val2).IsClientRender = isCSR.Value;
			}
		}
		((Part)(object)val).ChromeType = PartChromeType.None;
		AddWebPart((WebPart)(object)val);
	}

	public void Save()
	{
		Write(CommunitiesConstants.WikiPageHtmlTableEnd, nColumns);
		Flush();
		SPListItem listItem = page.GetListItem(new string[1] { CommunitiesConstants.WikiFieldName });
		((SPItem)listItem)[CommunitiesConstants.WikiFieldName] = base.InnerWriter.ToString();
		listItem.UpdateOverwriteVersion();
	}

	protected override void Dispose(bool disposing)
	{
		if (lwpm != null)
		{
			lwpm.Dispose();
			lwpm = null;
		}
		page = null;
	}
}
