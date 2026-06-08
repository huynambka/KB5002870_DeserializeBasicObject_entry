using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PictureLibrarySlideshowWebPart : System.Web.UI.WebControls.WebParts.WebPart
{
	private enum ErrorType
	{
		NoError,
		FirstTime,
		LibraryError,
		ViewError
	}

	public struct ImageInfo
	{
		public int width;

		public int height;

		public string src;

		public string fullImageSrc;

		public string title;

		public string descrption;

		public string cdnSrc;

		public string cdnFullImageSrc;
	}

	internal const int DEFAULT_DURATION = 15;

	internal const int MAX_DURATION = 3600;

	private const int BATCH_SIZE = 300;

	private const int minImageSize = 50;

	private const int marginAdjust = 20;

	private const int titleTextHeight = 75;

	private const int titleTextWidth = 100;

	private const int toolbarHeight = 27;

	private ErrorType m_error;

	private int m_maxWidth;

	private int m_maxHeight;

	private ImageInfo[] m_ImageInfoArray;

	private Guid m_libraryGuid;

	private Guid m_viewGuid;

	private int m_speed;

	private SPPictureLibrarySlideshowDisplayStyle m_layout;

	private SPPictureLibrarySlideshowMode m_mode;

	private bool m_showToolbar;

	private bool SinglePictureMode
	{
		get
		{
			if (m_ImageInfoArray != null)
			{
				return m_ImageInfoArray.Length == 1;
			}
			return false;
		}
	}

	[DefaultValue(true)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public Guid LibraryGuid
	{
		get
		{
			return m_libraryGuid;
		}
		set
		{
			m_libraryGuid = value;
		}
	}

	[DefaultValue(true)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public Guid ViewGuid
	{
		get
		{
			return m_viewGuid;
		}
		set
		{
			m_viewGuid = value;
		}
	}

	[DefaultValue(true)]
	[Personalizable(PersonalizationScope.User)]
	[WebBrowsable(false)]
	public int Speed
	{
		get
		{
			return m_speed;
		}
		set
		{
			m_speed = value;
		}
	}

	[DefaultValue(true)]
	[Personalizable(PersonalizationScope.User)]
	[WebBrowsable(false)]
	public SPPictureLibrarySlideshowDisplayStyle Layout
	{
		get
		{
			return m_layout;
		}
		set
		{
			m_layout = value;
		}
	}

	[DefaultValue(true)]
	[Personalizable(PersonalizationScope.User)]
	[WebBrowsable(false)]
	public SPPictureLibrarySlideshowMode Mode
	{
		get
		{
			return m_mode;
		}
		set
		{
			m_mode = value;
		}
	}

	[DefaultValue(true)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool ShowToolbar
	{
		get
		{
			return m_showToolbar;
		}
		set
		{
			m_showToolbar = value;
		}
	}

	public PictureLibrarySlideshowWebPart()
	{
		if (string.IsNullOrEmpty(Title))
		{
			Title = WebPartPageResource.GetString("DefaultPictureLibrarySlideshowWebPartTitle");
		}
		if (string.IsNullOrEmpty(Description))
		{
			Description = WebPartPageResource.GetString("DefaultPictureLibrarySlideshowWebPartDescription");
		}
		m_speed = 15;
		m_layout = SPPictureLibrarySlideshowDisplayStyle.TitleBelow;
		m_mode = SPPictureLibrarySlideshowMode.Random;
		m_showToolbar = true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		m_error = ErrorType.NoError;
		using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
		{
			QueryPictureLibrary();
		}
		ScriptLink.RegisterOnDemand(Page, "imglib.js", !SPUtility.IsCompatibilityLevel15Up);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RenderControl(HtmlTextWriter writer)
	{
		if (writer != null)
		{
			switch (m_error)
			{
			case ErrorType.NoError:
				RenderControlInternal(writer);
				break;
			case ErrorType.FirstTime:
				writer.RenderBeginTag(HtmlTextWriterTag.P);
				writer.Write(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("PictureLibrarySlideshowWebPartFirstTimeMessage")));
				writer.RenderEndTag();
				break;
			case ErrorType.LibraryError:
				writer.RenderBeginTag(HtmlTextWriterTag.P);
				writer.Write(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("PictureLibrarySlideshowWebPartNoLibraryErrorMessage")));
				writer.RenderEndTag();
				break;
			case ErrorType.ViewError:
				writer.RenderBeginTag(HtmlTextWriterTag.P);
				writer.Write(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("PictureLibrarySlideshowWebPartNoViewErrorMessage")));
				writer.RenderEndTag();
				break;
			}
		}
	}

	private void QueryPictureLibrary()
	{
		SPWeb contextWeb = SPControl.GetContextWeb(Context);
		SPPictureLibrary sPPictureLibrary = null;
		if (m_libraryGuid == Guid.Empty)
		{
			m_error = ErrorType.FirstTime;
			return;
		}
		try
		{
			sPPictureLibrary = (SPPictureLibrary)contextWeb.Lists[m_libraryGuid];
		}
		catch (Exception ex)
		{
			m_error = ErrorType.LibraryError;
			ULS.SendTraceTag(3514978u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "Slideshow webpart: Error loading Picture Library.\nType: {0}.\nMessage: {1}\n{2}", ex.GetType().FullName, ex.Message, ex.StackTrace);
			return;
		}
		SPListItemCollection sPListItemCollection = null;
		try
		{
			if (sPPictureLibrary.ItemCount == 0)
			{
				m_error = ErrorType.LibraryError;
				return;
			}
			SPView view = sPPictureLibrary.Views[m_viewGuid];
			SPQuery sPQuery = new SPQuery(view);
			sPQuery.ViewFields = "<FieldRef Name='EncodedAbsWebImgUrl'></FieldRef>\r\n                    <FieldRef Name='Title'></FieldRef>\r\n                    <FieldRef Name='Description'></FieldRef>\r\n                    <FieldRef Name='ImageWidth'></FieldRef>\r\n                    <FieldRef Name='ImageHeight'></FieldRef>\r\n                    <FieldRef Name='EncodedAbsUrl'></FieldRef>";
			sPQuery.ViewAttributes = "Scope=\"FilesOnly\"";
			switch (m_mode)
			{
			case SPPictureLibrarySlideshowMode.Sequential:
				sPQuery.RowLimit = Math.Min(300u, contextWeb.Site.WebApplication.MaxItemsPerThrottledOperation);
				break;
			case SPPictureLibrarySlideshowMode.Random:
				sPQuery.RowLimit = Math.Min(1500u, contextWeb.Site.WebApplication.MaxItemsPerThrottledOperation);
				break;
			}
			sPListItemCollection = sPPictureLibrary.GetItems(sPQuery);
			if (sPListItemCollection.Count == 0)
			{
				m_error = ErrorType.ViewError;
				return;
			}
		}
		catch (Exception ex2)
		{
			m_error = ErrorType.LibraryError;
			ULS.SendTraceTag(3514979u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "Slideshow webpart: Error loading Picture Library.\nType: {0}.\nMessage: {1}\n{2}", ex2.GetType().FullName, ex2.Message, ex2.StackTrace);
			return;
		}
		m_maxWidth = 78;
		m_maxHeight = 78;
		int count = sPListItemCollection.Count;
		ImageInfo[] array = new ImageInfo[count];
		int num = 0;
		int webImageWidth = sPPictureLibrary.WebImageWidth;
		int webImageHeight = sPPictureLibrary.WebImageHeight;
		foreach (SPListItem item in sPListItemCollection)
		{
			if (item["ImageWidth"] != null && item["ImageHeight"] != null)
			{
				array[num].src = item["EncodedAbsWebImgUrl"].ToString();
				array[num].fullImageSrc = item["EncodedAbsUrl"].ToString();
				if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CDNPictureLibSlideShow))
				{
					_ = string.Empty;
					array[num].cdnSrc = string.Empty;
					array[num].cdnFullImageSrc = string.Empty;
				}
				string title = "";
				if (item["Title"] != null)
				{
					title = item["Title"].ToString();
					title = SPHttpUtility.HtmlEncode(title);
					title = title.Replace("\r\n", "<br />");
					title = title.Replace("\n", "<br />");
				}
				array[num].title = title;
				string descrption = "";
				if (item["Description"] != null)
				{
					descrption = item["Description"].ToString();
					descrption = SPHttpUtility.HtmlEncode(descrption);
					descrption = descrption.Replace("\r\n", "<br />");
					descrption = descrption.Replace("\n", "<br />");
				}
				array[num].descrption = descrption;
				double num2 = 1.0;
				double num3 = 1.0;
				double num4 = 1.0;
				int num5 = Convert.ToInt32(item["ImageWidth"].ToString(), CultureInfo.InvariantCulture);
				if (num5 > webImageWidth)
				{
					num2 = (double)num5 * 1.0 / (double)webImageWidth;
				}
				int num6 = Convert.ToInt32(item["ImageHeight"].ToString(), CultureInfo.InvariantCulture);
				if (num6 > webImageHeight)
				{
					num3 = (double)num6 * 1.0 / (double)webImageHeight;
				}
				num4 = ((num2 > num3) ? num2 : num3);
				array[num].width = (int)((double)num5 / num4);
				array[num].height = (int)((double)num6 / num4);
				if (m_maxWidth < array[num].width)
				{
					m_maxWidth = array[num].width;
				}
				if (m_maxHeight < array[num].height)
				{
					m_maxHeight = array[num].height;
				}
				num++;
			}
		}
		if (num == 0)
		{
			m_error = ErrorType.ViewError;
		}
		else if (m_mode == SPPictureLibrarySlideshowMode.Sequential)
		{
			if (num == count)
			{
				m_ImageInfoArray = array;
				return;
			}
			m_ImageInfoArray = new ImageInfo[num];
			Array.Copy(array, m_ImageInfoArray, num);
		}
		else if (m_mode == SPPictureLibrarySlideshowMode.Random)
		{
			int[] array2 = new int[num];
			for (int i = 0; i < num; i++)
			{
				array2[i] = i;
			}
			Random random = new Random();
			for (int num7 = array2.Length - 1; num7 > 0; num7--)
			{
				int num8 = random.Next(num7 + 1);
				int num9 = array2[num7];
				array2[num7] = array2[num8];
				array2[num8] = num9;
			}
			int num10 = Math.Min(300, num);
			m_ImageInfoArray = new ImageInfo[num10];
			for (int j = 0; j < num10; j++)
			{
				ref ImageInfo reference = ref m_ImageInfoArray[j];
				reference = array[array2[j]];
			}
		}
	}

	private void RenderControlInternal(HtmlTextWriter writer)
	{
		CalculateImageDisplaySize(out var height, out var width);
		string text = "MSOPictureLibrarySlideshowWebPart_" + ClientID + "_";
		writer.AddAttribute(HtmlTextWriterAttribute.Border, "0");
		writer.AddAttribute("style", "table-layout:fixed");
		writer.RenderBeginTag(HtmlTextWriterTag.Table);
		writer.WriteLine("<tr>");
		writer.WriteLine("<td style='width:" + (width + 1) + "px;height:" + (height + 1) + "px'>");
		writer.WriteLine("<div id='" + text + "cell' style='display:table-cell;vertical-align:middle;text-align:center;width:" + (width + 1) + "px;height:" + (height + 1) + "px'>");
		writer.WriteLine("<span style='vertical-align:middle;height:100%;display:inline-block'></span>");
		writer.WriteLine("<a id='" + text + "link' href='' target='_blank'>");
		if (SinglePictureMode)
		{
			writer.WriteLine("<img id='" + text + "curr' style='border:0px;vertical-align:middle'/>");
		}
		else
		{
			writer.WriteLine("<img id='" + text + "curr' style='filter:alpha(opacity=0);opacity:0;border:0px;vertical-align:middle'/>");
		}
		writer.WriteLine("</a></div>");
		writer.WriteLine("</td>");
		if (m_layout != SPPictureLibrarySlideshowDisplayStyle.NoTitleDesc)
		{
			int num = 100;
			int num2 = 75;
			if (m_layout == SPPictureLibrarySlideshowDisplayStyle.TitleBelow || m_layout == SPPictureLibrarySlideshowDisplayStyle.TitleDescBelow)
			{
				writer.WriteLine("</tr>\n<tr>\n<td style='height:" + num2 + "px'>");
				writer.WriteLine("<div style='height:" + num2 + "px' id='" + text + "text'>");
			}
			else if (m_layout == SPPictureLibrarySlideshowDisplayStyle.TitleDescSide)
			{
				writer.WriteLine("<td style='width:" + num + "px;'>");
				writer.WriteLine("<div id='" + text + "text' style='filter:alpha(opacity=0);opacity:0;display:table; width:" + num + "px; #position:relative;overflow:hidden'>");
			}
			writer.WriteLine("<span id='" + text + "title' class='ms-slideshow-title'></span><br/>");
			if (m_layout >= SPPictureLibrarySlideshowDisplayStyle.TitleDescBelow)
			{
				writer.WriteLine("<span id='" + text + "desc' class='ms-slideshow-description'></span>");
			}
			writer.WriteLine("</div>");
			writer.WriteLine("</td></tr>");
		}
		if (m_showToolbar && !SinglePictureMode)
		{
			writer.WriteLine("<tr>");
			if (m_layout == SPPictureLibrarySlideshowDisplayStyle.TitleDescSide)
			{
				writer.WriteLine("<th colspan='2'>");
			}
			else
			{
				writer.WriteLine("<td style='text-align:center'>");
			}
			string text2 = "plprev1.gif";
			string text3 = "plnext1.gif";
			string text4 = "plpause1.gif";
			if (Utility.IsBidiWeb())
			{
				text2 = "plnext1.gif";
				text3 = "plprev1.gif";
			}
			string text5 = "/" + SPUtility.ContextLayoutsFolder + "/images/";
			string text6 = "<img border='0' style='position:relative;cursor:hand' onmouseover='HiliteButton()' onmouseout='DemoteButton()' src='" + text5;
			string text7 = "<a onclick='NextPrevious(" + text + "slideshowObject, false);'>" + text6 + text2 + "' alt='" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("PictureLibrarySlideshowWebPartToolbarPrevButton")) + "' /></a> ";
			string text8 = "<a onclick='PlayPause(" + text + "slideshowObject);'>" + text6 + text4 + "' id='" + text + "playpause' alt='" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("PictureLibrarySlideshowWebPartToolbarPauseButton")) + "' /></a> ";
			string text9 = "<a onclick='NextPrevious(" + text + "slideshowObject, true);'>" + text6 + text3 + "' alt='" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("PictureLibrarySlideshowWebPartToolbarNextButton")) + "' /></a>";
			writer.WriteLine(text7 + text8 + text9);
			if (m_layout == SPPictureLibrarySlideshowDisplayStyle.TitleDescSide)
			{
				writer.WriteLine("</th>");
			}
			else
			{
				writer.WriteLine("</td>");
			}
			writer.WriteLine("</tr>");
		}
		writer.RenderEndTag();
		writer.WriteLine("<img id='" + text + "next' width='0' height='0' style='visibility:hidden' />");
		writer.WriteLine("<img id='" + text + "prev' width='0' height='0' style='visibility:hidden' />");
		writer.WriteLine("<img id='" + text + "pp'   width='0' height='0' style='visibility:hidden' />");
		if (Mode == SPPictureLibrarySlideshowMode.Random && m_ImageInfoArray != null)
		{
			Random random = new Random();
			for (int num3 = m_ImageInfoArray.Length - 1; num3 > 0; num3--)
			{
				int num4 = random.Next(num3 + 1);
				ImageInfo imageInfo = m_ImageInfoArray[num3];
				ref ImageInfo reference = ref m_ImageInfoArray[num3];
				reference = m_ImageInfoArray[num4];
				m_ImageInfoArray[num4] = imageInfo;
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("var " + text + "slideshowObject = null;");
		stringBuilder.AppendLine("(function(){");
		PrintImageInfos(stringBuilder, height, width);
		string text10 = "1.0";
		stringBuilder.Append("EnsureScriptFunc(\"imglib.js\", \"SlideshowObject\", function() {");
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CDNPictureLibSlideShow))
		{
			stringBuilder.AppendLine(text + "slideshowObject = new SlideshowObject('" + text + "', pictureArray, linkArray, titleArray, descriptionArray, heightArray, widthArray, " + m_speed.ToString(CultureInfo.InvariantCulture) + ", " + text10 + ", undefined, cdnPictureArray, cdnLinkArray);");
		}
		else
		{
			stringBuilder.AppendLine(text + "slideshowObject = new SlideshowObject('" + text + "', pictureArray, linkArray, titleArray, descriptionArray, heightArray, widthArray, " + m_speed.ToString(CultureInfo.InvariantCulture) + ", " + text10 + ");");
		}
		if (SinglePictureMode)
		{
			stringBuilder.AppendLine("ShowOnePic(" + text + "slideshowObject);");
		}
		else
		{
			stringBuilder.AppendLine("ChangePic(" + text + "slideshowObject);");
		}
		stringBuilder.AppendLine("});");
		stringBuilder.AppendLine("})();");
		SPPageContentManager.RegisterStartupScript(this, GetType(), "PictureLibrarySlideShow_" + ClientID, stringBuilder.ToString());
	}

	private void CalculateImageDisplaySize(out int height, out int width)
	{
		height = 0;
		width = 0;
		int num = 20;
		int num2 = 20;
		if (m_layout == SPPictureLibrarySlideshowDisplayStyle.TitleBelow || m_layout == SPPictureLibrarySlideshowDisplayStyle.TitleDescBelow)
		{
			num += 77;
		}
		else if (m_layout == SPPictureLibrarySlideshowDisplayStyle.TitleDescSide)
		{
			num2 += 102;
		}
		if (m_showToolbar && !SinglePictureMode)
		{
			num += 27;
		}
		height = GetSizeInPixels(Height);
		if (height - num > 50)
		{
			height -= num;
		}
		else
		{
			height = m_maxHeight;
		}
		width = GetSizeInPixels(Width);
		if (width - num2 > 50)
		{
			width -= num2;
		}
		else
		{
			width = m_maxWidth;
		}
		height -= 50;
		width -= 50;
	}

	private void PrintImageInfos(StringBuilder sb, int imageAreaHeight, int imageAreaWidth)
	{
		StringBuilder stringBuilder = new StringBuilder("var pictureArray = [");
		StringBuilder stringBuilder2 = new StringBuilder("var linkArray = [");
		StringBuilder stringBuilder3 = new StringBuilder("var titleArray = [");
		StringBuilder stringBuilder4 = new StringBuilder("var descriptionArray = [");
		StringBuilder stringBuilder5 = new StringBuilder("var heightArray = [");
		StringBuilder stringBuilder6 = new StringBuilder("var widthArray = [");
		StringBuilder stringBuilder7 = new StringBuilder("var cdnPictureArray = [");
		StringBuilder stringBuilder8 = new StringBuilder("var cdnLinkArray = [");
		if (m_ImageInfoArray != null)
		{
			for (int i = 0; i < m_ImageInfoArray.Length; i++)
			{
				double num = 1.0;
				double num2 = 1.0;
				double num3 = 1.0;
				if (imageAreaHeight < m_ImageInfoArray[i].height)
				{
					num = (double)imageAreaHeight * 1.0 / (double)m_ImageInfoArray[i].height;
				}
				if (imageAreaWidth < m_ImageInfoArray[i].width)
				{
					num2 = (double)imageAreaWidth * 1.0 / (double)m_ImageInfoArray[i].width;
				}
				num3 = ((num < num2) ? num : num2);
				if (i > 0)
				{
					stringBuilder.Append(',');
					stringBuilder2.Append(',');
					stringBuilder3.Append(',');
					stringBuilder4.Append(',');
					stringBuilder5.Append(',');
					stringBuilder6.Append(',');
					stringBuilder7.Append(',');
					stringBuilder8.Append(',');
				}
				stringBuilder.Append("'" + m_ImageInfoArray[i].src + "'");
				stringBuilder2.Append("'" + m_ImageInfoArray[i].fullImageSrc + "'");
				stringBuilder3.Append("'" + SPHttpUtility.EcmaScriptStringLiteralEncode(m_ImageInfoArray[i].title) + "'");
				stringBuilder4.Append("'" + SPHttpUtility.EcmaScriptStringLiteralEncode(m_ImageInfoArray[i].descrption) + "'");
				stringBuilder5.Append(string.Concat((int)((double)m_ImageInfoArray[i].height * num3 * 0.95)));
				stringBuilder6.Append(string.Concat((int)((double)m_ImageInfoArray[i].width * num3 * 0.95)));
				if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CDNPictureLibSlideShow))
				{
					stringBuilder7.Append("'" + m_ImageInfoArray[i].cdnSrc + "'");
					stringBuilder8.Append("'" + m_ImageInfoArray[i].cdnFullImageSrc + "'");
				}
				else
				{
					stringBuilder7.Append("null");
					stringBuilder8.Append("null");
				}
			}
		}
		stringBuilder.Append("];");
		stringBuilder2.Append("];");
		stringBuilder3.Append("];");
		stringBuilder4.Append("];");
		stringBuilder5.Append("];");
		stringBuilder6.Append("];");
		stringBuilder7.Append("];");
		stringBuilder8.Append("];");
		sb.AppendLine(stringBuilder.ToString());
		sb.AppendLine(stringBuilder2.ToString());
		sb.AppendLine(stringBuilder3.ToString());
		sb.AppendLine(stringBuilder4.ToString());
		sb.AppendLine(stringBuilder5.ToString());
		sb.AppendLine(stringBuilder6.ToString());
		sb.AppendLine(stringBuilder7.ToString());
		sb.AppendLine(stringBuilder8.ToString());
	}

	private static int GetSizeInPixels(Unit unit)
	{
		int result = 0;
		if (!unit.IsEmpty)
		{
			switch (unit.Type)
			{
			case UnitType.Pixel:
				result = (int)unit.Value;
				break;
			case UnitType.Point:
				result = (int)unit.Value / 72;
				break;
			case UnitType.Pica:
				result = (int)unit.Value / 6;
				break;
			case UnitType.Inch:
				result = (int)(unit.Value * 96.0);
				break;
			case UnitType.Mm:
				result = (int)(unit.Value * 3.75);
				break;
			case UnitType.Cm:
				result = (int)(unit.Value * 37.5);
				break;
			}
		}
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override EditorPartCollection CreateEditorParts()
	{
		ArrayList arrayList = new ArrayList();
		PictureLibrarySlideshowToolpart pictureLibrarySlideshowToolpart = new PictureLibrarySlideshowToolpart();
		pictureLibrarySlideshowToolpart.ID = ID + "_editorPart1";
		arrayList.Add(pictureLibrarySlideshowToolpart);
		return new EditorPartCollection(arrayList);
	}
}
