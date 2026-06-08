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

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002EAC RID: 11948
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class PictureLibrarySlideshowWebPart : WebPart
	{
		// Token: 0x170095A7 RID: 38311
		// (get) Token: 0x0601CE54 RID: 118356 RVA: 0x009DFB75 File Offset: 0x009DDD75
		private bool SinglePictureMode
		{
			get
			{
				return this.m_ImageInfoArray != null && this.m_ImageInfoArray.Length == 1;
			}
		}

		// Token: 0x170095A8 RID: 38312
		// (get) Token: 0x0601CE55 RID: 118357 RVA: 0x009DFB8C File Offset: 0x009DDD8C
		// (set) Token: 0x0601CE56 RID: 118358 RVA: 0x009DFB94 File Offset: 0x009DDD94
		[DefaultValue(true)]
		[Personalizable(PersonalizationScope.Shared)]
		[WebBrowsable(false)]
		public Guid LibraryGuid
		{
			get
			{
				return this.m_libraryGuid;
			}
			set
			{
				this.m_libraryGuid = value;
			}
		}

		// Token: 0x170095A9 RID: 38313
		// (get) Token: 0x0601CE57 RID: 118359 RVA: 0x009DFB9D File Offset: 0x009DDD9D
		// (set) Token: 0x0601CE58 RID: 118360 RVA: 0x009DFBA5 File Offset: 0x009DDDA5
		[WebBrowsable(false)]
		[DefaultValue(true)]
		[Personalizable(PersonalizationScope.Shared)]
		public Guid ViewGuid
		{
			get
			{
				return this.m_viewGuid;
			}
			set
			{
				this.m_viewGuid = value;
			}
		}

		// Token: 0x170095AA RID: 38314
		// (get) Token: 0x0601CE59 RID: 118361 RVA: 0x009DFBAE File Offset: 0x009DDDAE
		// (set) Token: 0x0601CE5A RID: 118362 RVA: 0x009DFBB6 File Offset: 0x009DDDB6
		[DefaultValue(true)]
		[Personalizable(PersonalizationScope.User)]
		[WebBrowsable(false)]
		public int Speed
		{
			get
			{
				return this.m_speed;
			}
			set
			{
				this.m_speed = value;
			}
		}

		// Token: 0x170095AB RID: 38315
		// (get) Token: 0x0601CE5B RID: 118363 RVA: 0x009DFBBF File Offset: 0x009DDDBF
		// (set) Token: 0x0601CE5C RID: 118364 RVA: 0x009DFBC7 File Offset: 0x009DDDC7
		[DefaultValue(true)]
		[Personalizable(PersonalizationScope.User)]
		[WebBrowsable(false)]
		public SPPictureLibrarySlideshowDisplayStyle Layout
		{
			get
			{
				return this.m_layout;
			}
			set
			{
				this.m_layout = value;
			}
		}

		// Token: 0x170095AC RID: 38316
		// (get) Token: 0x0601CE5D RID: 118365 RVA: 0x009DFBD0 File Offset: 0x009DDDD0
		// (set) Token: 0x0601CE5E RID: 118366 RVA: 0x009DFBD8 File Offset: 0x009DDDD8
		[WebBrowsable(false)]
		[DefaultValue(true)]
		[Personalizable(PersonalizationScope.User)]
		public SPPictureLibrarySlideshowMode Mode
		{
			get
			{
				return this.m_mode;
			}
			set
			{
				this.m_mode = value;
			}
		}

		// Token: 0x170095AD RID: 38317
		// (get) Token: 0x0601CE5F RID: 118367 RVA: 0x009DFBE1 File Offset: 0x009DDDE1
		// (set) Token: 0x0601CE60 RID: 118368 RVA: 0x009DFBE9 File Offset: 0x009DDDE9
		[Personalizable(PersonalizationScope.Shared)]
		[DefaultValue(true)]
		[WebBrowsable(false)]
		public bool ShowToolbar
		{
			get
			{
				return this.m_showToolbar;
			}
			set
			{
				this.m_showToolbar = value;
			}
		}

		// Token: 0x0601CE61 RID: 118369 RVA: 0x009DFBF4 File Offset: 0x009DDDF4
		public PictureLibrarySlideshowWebPart()
		{
			if (string.IsNullOrEmpty(this.Title))
			{
				this.Title = WebPartPageResource.GetString("DefaultPictureLibrarySlideshowWebPartTitle");
			}
			if (string.IsNullOrEmpty(this.Description))
			{
				this.Description = WebPartPageResource.GetString("DefaultPictureLibrarySlideshowWebPartDescription");
			}
			this.m_speed = 15;
			this.m_layout = SPPictureLibrarySlideshowDisplayStyle.TitleBelow;
			this.m_mode = SPPictureLibrarySlideshowMode.Random;
			this.m_showToolbar = true;
		}

		// Token: 0x0601CE62 RID: 118370 RVA: 0x009DFC60 File Offset: 0x009DDE60
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			this.m_error = PictureLibrarySlideshowWebPart.ErrorType.NoError;
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				this.QueryPictureLibrary();
			}
			ScriptLink.RegisterOnDemand(this.Page, "imglib.js", !SPUtility.IsCompatibilityLevel15Up);
		}

		// Token: 0x0601CE63 RID: 118371 RVA: 0x009DFCB4 File Offset: 0x009DDEB4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void RenderControl(HtmlTextWriter writer)
		{
			if (writer == null)
			{
				return;
			}
			switch (this.m_error)
			{
			case PictureLibrarySlideshowWebPart.ErrorType.NoError:
				this.RenderControlInternal(writer);
				return;
			case PictureLibrarySlideshowWebPart.ErrorType.FirstTime:
				writer.RenderBeginTag(HtmlTextWriterTag.P);
				writer.Write(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("PictureLibrarySlideshowWebPartFirstTimeMessage")));
				writer.RenderEndTag();
				return;
			case PictureLibrarySlideshowWebPart.ErrorType.LibraryError:
				writer.RenderBeginTag(HtmlTextWriterTag.P);
				writer.Write(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("PictureLibrarySlideshowWebPartNoLibraryErrorMessage")));
				writer.RenderEndTag();
				return;
			case PictureLibrarySlideshowWebPart.ErrorType.ViewError:
				writer.RenderBeginTag(HtmlTextWriterTag.P);
				writer.Write(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("PictureLibrarySlideshowWebPartNoViewErrorMessage")));
				writer.RenderEndTag();
				return;
			default:
				return;
			}
		}

		// Token: 0x0601CE64 RID: 118372 RVA: 0x009DFD58 File Offset: 0x009DDF58
		private void QueryPictureLibrary()
		{
			SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
			SPPictureLibrary sppictureLibrary = null;
			if (this.m_libraryGuid == Guid.Empty)
			{
				this.m_error = PictureLibrarySlideshowWebPart.ErrorType.FirstTime;
				return;
			}
			try
			{
				sppictureLibrary = (SPPictureLibrary)contextWeb.Lists[this.m_libraryGuid];
			}
			catch (Exception ex)
			{
				this.m_error = PictureLibrarySlideshowWebPart.ErrorType.LibraryError;
				ULS.SendTraceTag(3514978U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "Slideshow webpart: Error loading Picture Library.\nType: {0}.\nMessage: {1}\n{2}", new object[]
				{
					ex.GetType().FullName,
					ex.Message,
					ex.StackTrace
				});
				return;
			}
			SPListItemCollection splistItemCollection = null;
			try
			{
				if (sppictureLibrary.ItemCount == 0)
				{
					this.m_error = PictureLibrarySlideshowWebPart.ErrorType.LibraryError;
					return;
				}
				SPView spview = sppictureLibrary.Views[this.m_viewGuid];
				SPQuery spquery = new SPQuery(spview);
				spquery.ViewFields = "<FieldRef Name='EncodedAbsWebImgUrl'></FieldRef>\r\n                    <FieldRef Name='Title'></FieldRef>\r\n                    <FieldRef Name='Description'></FieldRef>\r\n                    <FieldRef Name='ImageWidth'></FieldRef>\r\n                    <FieldRef Name='ImageHeight'></FieldRef>\r\n                    <FieldRef Name='EncodedAbsUrl'></FieldRef>";
				spquery.ViewAttributes = "Scope=\"FilesOnly\"";
				switch (this.m_mode)
				{
				case SPPictureLibrarySlideshowMode.Sequential:
					spquery.RowLimit = Math.Min(300U, contextWeb.Site.WebApplication.MaxItemsPerThrottledOperation);
					break;
				case SPPictureLibrarySlideshowMode.Random:
					spquery.RowLimit = Math.Min(1500U, contextWeb.Site.WebApplication.MaxItemsPerThrottledOperation);
					break;
				}
				splistItemCollection = sppictureLibrary.GetItems(spquery);
				if (splistItemCollection.Count == 0)
				{
					this.m_error = PictureLibrarySlideshowWebPart.ErrorType.ViewError;
					return;
				}
			}
			catch (Exception ex2)
			{
				this.m_error = PictureLibrarySlideshowWebPart.ErrorType.LibraryError;
				ULS.SendTraceTag(3514979U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "Slideshow webpart: Error loading Picture Library.\nType: {0}.\nMessage: {1}\n{2}", new object[]
				{
					ex2.GetType().FullName,
					ex2.Message,
					ex2.StackTrace
				});
				return;
			}
			this.m_maxWidth = 78;
			this.m_maxHeight = 78;
			int count = splistItemCollection.Count;
			PictureLibrarySlideshowWebPart.ImageInfo[] array = new PictureLibrarySlideshowWebPart.ImageInfo[count];
			int num = 0;
			int webImageWidth = sppictureLibrary.WebImageWidth;
			int webImageHeight = sppictureLibrary.WebImageHeight;
			foreach (object obj in splistItemCollection)
			{
				SPListItem splistItem = (SPListItem)obj;
				if (splistItem["ImageWidth"] != null && splistItem["ImageHeight"] != null)
				{
					array[num].src = splistItem["EncodedAbsWebImgUrl"].ToString();
					array[num].fullImageSrc = splistItem["EncodedAbsUrl"].ToString();
					if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CDNPictureLibSlideShow))
					{
						string empty = string.Empty;
						array[num].cdnSrc = string.Empty;
						array[num].cdnFullImageSrc = string.Empty;
					}
					string text = "";
					if (splistItem["Title"] != null)
					{
						text = splistItem["Title"].ToString();
						text = SPHttpUtility.HtmlEncode(text);
						text = text.Replace("\r\n", "<br />");
						text = text.Replace("\n", "<br />");
					}
					array[num].title = text;
					string text2 = "";
					if (splistItem["Description"] != null)
					{
						text2 = splistItem["Description"].ToString();
						text2 = SPHttpUtility.HtmlEncode(text2);
						text2 = text2.Replace("\r\n", "<br />");
						text2 = text2.Replace("\n", "<br />");
					}
					array[num].descrption = text2;
					double num2 = 1.0;
					double num3 = 1.0;
					int num4 = Convert.ToInt32(splistItem["ImageWidth"].ToString(), CultureInfo.InvariantCulture);
					if (num4 > webImageWidth)
					{
						num2 = (double)num4 * 1.0 / (double)webImageWidth;
					}
					int num5 = Convert.ToInt32(splistItem["ImageHeight"].ToString(), CultureInfo.InvariantCulture);
					if (num5 > webImageHeight)
					{
						num3 = (double)num5 * 1.0 / (double)webImageHeight;
					}
					double num6 = ((num2 > num3) ? num2 : num3);
					array[num].width = (int)((double)num4 / num6);
					array[num].height = (int)((double)num5 / num6);
					if (this.m_maxWidth < array[num].width)
					{
						this.m_maxWidth = array[num].width;
					}
					if (this.m_maxHeight < array[num].height)
					{
						this.m_maxHeight = array[num].height;
					}
					num++;
				}
			}
			if (num == 0)
			{
				this.m_error = PictureLibrarySlideshowWebPart.ErrorType.ViewError;
			}
			else
			{
				if (this.m_mode != SPPictureLibrarySlideshowMode.Sequential)
				{
					if (this.m_mode == SPPictureLibrarySlideshowMode.Random)
					{
						int[] array2 = new int[num];
						for (int i = 0; i < num; i++)
						{
							array2[i] = i;
						}
						Random random = new Random();
						for (int j = array2.Length - 1; j > 0; j--)
						{
							int num7 = random.Next(j + 1);
							int num8 = array2[j];
							array2[j] = array2[num7];
							array2[num7] = num8;
						}
						int num9 = Math.Min(300, num);
						this.m_ImageInfoArray = new PictureLibrarySlideshowWebPart.ImageInfo[num9];
						for (int k = 0; k < num9; k++)
						{
							this.m_ImageInfoArray[k] = array[array2[k]];
						}
					}
					return;
				}
				if (num == count)
				{
					this.m_ImageInfoArray = array;
					return;
				}
				this.m_ImageInfoArray = new PictureLibrarySlideshowWebPart.ImageInfo[num];
				Array.Copy(array, this.m_ImageInfoArray, num);
				return;
			}
		}

		// Token: 0x0601CE65 RID: 118373 RVA: 0x009E0360 File Offset: 0x009DE560
		private void RenderControlInternal(HtmlTextWriter writer)
		{
			int num;
			int num2;
			this.CalculateImageDisplaySize(out num, out num2);
			string text = "MSOPictureLibrarySlideshowWebPart_" + this.ClientID + "_";
			writer.AddAttribute(HtmlTextWriterAttribute.Border, "0");
			writer.AddAttribute("style", "table-layout:fixed");
			writer.RenderBeginTag(HtmlTextWriterTag.Table);
			writer.WriteLine("<tr>");
			writer.WriteLine(string.Concat(new object[]
			{
				"<td style='width:",
				num2 + 1,
				"px;height:",
				num + 1,
				"px'>"
			}));
			writer.WriteLine(string.Concat(new object[]
			{
				"<div id='",
				text,
				"cell' style='display:table-cell;vertical-align:middle;text-align:center;width:",
				num2 + 1,
				"px;height:",
				num + 1,
				"px'>"
			}));
			writer.WriteLine("<span style='vertical-align:middle;height:100%;display:inline-block'></span>");
			writer.WriteLine("<a id='" + text + "link' href='' target='_blank'>");
			if (this.SinglePictureMode)
			{
				writer.WriteLine("<img id='" + text + "curr' style='border:0px;vertical-align:middle'/>");
			}
			else
			{
				writer.WriteLine("<img id='" + text + "curr' style='filter:alpha(opacity=0);opacity:0;border:0px;vertical-align:middle'/>");
			}
			writer.WriteLine("</a></div>");
			writer.WriteLine("</td>");
			if (this.m_layout != SPPictureLibrarySlideshowDisplayStyle.NoTitleDesc)
			{
				int num3 = 100;
				int num4 = 75;
				if (this.m_layout == SPPictureLibrarySlideshowDisplayStyle.TitleBelow || this.m_layout == SPPictureLibrarySlideshowDisplayStyle.TitleDescBelow)
				{
					writer.WriteLine("</tr>\n<tr>\n<td style='height:" + num4 + "px'>");
					writer.WriteLine(string.Concat(new object[] { "<div style='height:", num4, "px' id='", text, "text'>" }));
				}
				else if (this.m_layout == SPPictureLibrarySlideshowDisplayStyle.TitleDescSide)
				{
					writer.WriteLine("<td style='width:" + num3 + "px;'>");
					writer.WriteLine(string.Concat(new object[] { "<div id='", text, "text' style='filter:alpha(opacity=0);opacity:0;display:table; width:", num3, "px; #position:relative;overflow:hidden'>" }));
				}
				writer.WriteLine("<span id='" + text + "title' class='ms-slideshow-title'></span><br/>");
				if (this.m_layout >= SPPictureLibrarySlideshowDisplayStyle.TitleDescBelow)
				{
					writer.WriteLine("<span id='" + text + "desc' class='ms-slideshow-description'></span>");
				}
				writer.WriteLine("</div>");
				writer.WriteLine("</td></tr>");
			}
			if (this.m_showToolbar && !this.SinglePictureMode)
			{
				writer.WriteLine("<tr>");
				if (this.m_layout == SPPictureLibrarySlideshowDisplayStyle.TitleDescSide)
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
				string text7 = string.Concat(new string[]
				{
					"<a onclick='NextPrevious(",
					text,
					"slideshowObject, false);'>",
					text6,
					text2,
					"' alt='",
					SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("PictureLibrarySlideshowWebPartToolbarPrevButton")),
					"' /></a> "
				});
				string text8 = string.Concat(new string[]
				{
					"<a onclick='PlayPause(",
					text,
					"slideshowObject);'>",
					text6,
					text4,
					"' id='",
					text,
					"playpause' alt='",
					SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("PictureLibrarySlideshowWebPartToolbarPauseButton")),
					"' /></a> "
				});
				string text9 = string.Concat(new string[]
				{
					"<a onclick='NextPrevious(",
					text,
					"slideshowObject, true);'>",
					text6,
					text3,
					"' alt='",
					SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("PictureLibrarySlideshowWebPartToolbarNextButton")),
					"' /></a>"
				});
				writer.WriteLine(text7 + text8 + text9);
				if (this.m_layout == SPPictureLibrarySlideshowDisplayStyle.TitleDescSide)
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
			if (this.Mode == SPPictureLibrarySlideshowMode.Random && this.m_ImageInfoArray != null)
			{
				Random random = new Random();
				for (int i = this.m_ImageInfoArray.Length - 1; i > 0; i--)
				{
					int num5 = random.Next(i + 1);
					PictureLibrarySlideshowWebPart.ImageInfo imageInfo = this.m_ImageInfoArray[i];
					this.m_ImageInfoArray[i] = this.m_ImageInfoArray[num5];
					this.m_ImageInfoArray[num5] = imageInfo;
				}
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("var " + text + "slideshowObject = null;");
			stringBuilder.AppendLine("(function(){");
			this.PrintImageInfos(stringBuilder, num, num2);
			string text10 = "1.0";
			stringBuilder.Append("EnsureScriptFunc(\"imglib.js\", \"SlideshowObject\", function() {");
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CDNPictureLibSlideShow))
			{
				stringBuilder.AppendLine(string.Concat(new string[]
				{
					text,
					"slideshowObject = new SlideshowObject('",
					text,
					"', pictureArray, linkArray, titleArray, descriptionArray, heightArray, widthArray, ",
					this.m_speed.ToString(CultureInfo.InvariantCulture),
					", ",
					text10,
					", undefined, cdnPictureArray, cdnLinkArray);"
				}));
			}
			else
			{
				stringBuilder.AppendLine(string.Concat(new string[]
				{
					text,
					"slideshowObject = new SlideshowObject('",
					text,
					"', pictureArray, linkArray, titleArray, descriptionArray, heightArray, widthArray, ",
					this.m_speed.ToString(CultureInfo.InvariantCulture),
					", ",
					text10,
					");"
				}));
			}
			if (this.SinglePictureMode)
			{
				stringBuilder.AppendLine("ShowOnePic(" + text + "slideshowObject);");
			}
			else
			{
				stringBuilder.AppendLine("ChangePic(" + text + "slideshowObject);");
			}
			stringBuilder.AppendLine("});");
			stringBuilder.AppendLine("})();");
			SPPageContentManager.RegisterStartupScript(this, base.GetType(), "PictureLibrarySlideShow_" + this.ClientID, stringBuilder.ToString());
		}

		// Token: 0x0601CE66 RID: 118374 RVA: 0x009E0A50 File Offset: 0x009DEC50
		private void CalculateImageDisplaySize(out int height, out int width)
		{
			height = 0;
			width = 0;
			int num = 20;
			int num2 = 20;
			if (this.m_layout == SPPictureLibrarySlideshowDisplayStyle.TitleBelow || this.m_layout == SPPictureLibrarySlideshowDisplayStyle.TitleDescBelow)
			{
				num += 77;
			}
			else if (this.m_layout == SPPictureLibrarySlideshowDisplayStyle.TitleDescSide)
			{
				num2 += 102;
			}
			if (this.m_showToolbar && !this.SinglePictureMode)
			{
				num += 27;
			}
			height = PictureLibrarySlideshowWebPart.GetSizeInPixels(this.Height);
			if (height - num > 50)
			{
				height -= num;
			}
			else
			{
				height = this.m_maxHeight;
			}
			width = PictureLibrarySlideshowWebPart.GetSizeInPixels(this.Width);
			if (width - num2 > 50)
			{
				width -= num2;
			}
			else
			{
				width = this.m_maxWidth;
			}
			height -= 50;
			width -= 50;
		}

		// Token: 0x0601CE67 RID: 118375 RVA: 0x009E0B00 File Offset: 0x009DED00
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
			if (this.m_ImageInfoArray != null)
			{
				for (int i = 0; i < this.m_ImageInfoArray.Length; i++)
				{
					double num = 1.0;
					double num2 = 1.0;
					if (imageAreaHeight < this.m_ImageInfoArray[i].height)
					{
						num = (double)imageAreaHeight * 1.0 / (double)this.m_ImageInfoArray[i].height;
					}
					if (imageAreaWidth < this.m_ImageInfoArray[i].width)
					{
						num2 = (double)imageAreaWidth * 1.0 / (double)this.m_ImageInfoArray[i].width;
					}
					double num3 = ((num < num2) ? num : num2);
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
					stringBuilder.Append("'" + this.m_ImageInfoArray[i].src + "'");
					stringBuilder2.Append("'" + this.m_ImageInfoArray[i].fullImageSrc + "'");
					stringBuilder3.Append("'" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.m_ImageInfoArray[i].title) + "'");
					stringBuilder4.Append("'" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.m_ImageInfoArray[i].descrption) + "'");
					stringBuilder5.Append(string.Concat((int)((double)this.m_ImageInfoArray[i].height * num3 * 0.95)));
					stringBuilder6.Append(string.Concat((int)((double)this.m_ImageInfoArray[i].width * num3 * 0.95)));
					if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CDNPictureLibSlideShow))
					{
						stringBuilder7.Append("'" + this.m_ImageInfoArray[i].cdnSrc + "'");
						stringBuilder8.Append("'" + this.m_ImageInfoArray[i].cdnFullImageSrc + "'");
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

		// Token: 0x0601CE68 RID: 118376 RVA: 0x009E0EE8 File Offset: 0x009DF0E8
		private static int GetSizeInPixels(Unit unit)
		{
			int num = 0;
			if (!unit.IsEmpty)
			{
				switch (unit.Type)
				{
				case UnitType.Pixel:
					num = (int)unit.Value;
					break;
				case UnitType.Point:
					num = (int)unit.Value / 72;
					break;
				case UnitType.Pica:
					num = (int)unit.Value / 6;
					break;
				case UnitType.Inch:
					num = (int)(unit.Value * 96.0);
					break;
				case UnitType.Mm:
					num = (int)(unit.Value * 3.75);
					break;
				case UnitType.Cm:
					num = (int)(unit.Value * 37.5);
					break;
				}
			}
			return num;
		}

		// Token: 0x0601CE69 RID: 118377 RVA: 0x009E0F94 File Offset: 0x009DF194
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override EditorPartCollection CreateEditorParts()
		{
			return new EditorPartCollection(new ArrayList
			{
				new PictureLibrarySlideshowToolpart
				{
					ID = this.ID + "_editorPart1"
				}
			});
		}

		// Token: 0x040180F7 RID: 98551
		internal const int DEFAULT_DURATION = 15;

		// Token: 0x040180F8 RID: 98552
		internal const int MAX_DURATION = 3600;

		// Token: 0x040180F9 RID: 98553
		private const int BATCH_SIZE = 300;

		// Token: 0x040180FA RID: 98554
		private const int minImageSize = 50;

		// Token: 0x040180FB RID: 98555
		private const int marginAdjust = 20;

		// Token: 0x040180FC RID: 98556
		private const int titleTextHeight = 75;

		// Token: 0x040180FD RID: 98557
		private const int titleTextWidth = 100;

		// Token: 0x040180FE RID: 98558
		private const int toolbarHeight = 27;

		// Token: 0x040180FF RID: 98559
		private PictureLibrarySlideshowWebPart.ErrorType m_error;

		// Token: 0x04018100 RID: 98560
		private int m_maxWidth;

		// Token: 0x04018101 RID: 98561
		private int m_maxHeight;

		// Token: 0x04018102 RID: 98562
		private PictureLibrarySlideshowWebPart.ImageInfo[] m_ImageInfoArray;

		// Token: 0x04018103 RID: 98563
		private Guid m_libraryGuid;

		// Token: 0x04018104 RID: 98564
		private Guid m_viewGuid;

		// Token: 0x04018105 RID: 98565
		private int m_speed;

		// Token: 0x04018106 RID: 98566
		private SPPictureLibrarySlideshowDisplayStyle m_layout;

		// Token: 0x04018107 RID: 98567
		private SPPictureLibrarySlideshowMode m_mode;

		// Token: 0x04018108 RID: 98568
		private bool m_showToolbar;

		// Token: 0x02002EAD RID: 11949
		private enum ErrorType
		{
			// Token: 0x0401810A RID: 98570
			NoError,
			// Token: 0x0401810B RID: 98571
			FirstTime,
			// Token: 0x0401810C RID: 98572
			LibraryError,
			// Token: 0x0401810D RID: 98573
			ViewError
		}

		// Token: 0x02002EAE RID: 11950
		public struct ImageInfo
		{
			// Token: 0x0401810E RID: 98574
			public int width;

			// Token: 0x0401810F RID: 98575
			public int height;

			// Token: 0x04018110 RID: 98576
			public string src;

			// Token: 0x04018111 RID: 98577
			public string fullImageSrc;

			// Token: 0x04018112 RID: 98578
			public string title;

			// Token: 0x04018113 RID: 98579
			public string descrption;

			// Token: 0x04018114 RID: 98580
			public string cdnSrc;

			// Token: 0x04018115 RID: 98581
			public string cdnFullImageSrc;
		}
	}
}
