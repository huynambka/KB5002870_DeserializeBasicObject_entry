using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.UserCode;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DE9 RID: 11753
	internal class ErrorWebPart : WebPart, IDesignTimeHtmlProvider
	{
		// Token: 0x0601C7B7 RID: 116663 RVA: 0x009BAFA4 File Offset: 0x009B91A4
		public ErrorWebPart(SPWebPartManager manager, Type type, Exception e, bool logError)
			: this(manager, type, e, logError, null, null, null, null)
		{
		}

		// Token: 0x0601C7B8 RID: 116664 RVA: 0x009BAFC0 File Offset: 0x009B91C0
		public ErrorWebPart(SPWebPartManager manager, Type type, Exception e, bool logError, string errorText)
			: this(manager, type, e, logError, errorText, null, null, null)
		{
		}

		// Token: 0x0601C7B9 RID: 116665 RVA: 0x009BAFE0 File Offset: 0x009B91E0
		public ErrorWebPart(SPWebPartManager manager, Type type, Exception e, bool logError, SourceContent sourceContent, string allRegisterDirectives)
			: this(manager, type, e, logError, null, (sourceContent != null) ? sourceContent.Source : null, (sourceContent != null) ? sourceContent.GetPreamble() : null, allRegisterDirectives)
		{
		}

		// Token: 0x0601C7BA RID: 116666 RVA: 0x009BB018 File Offset: 0x009B9218
		public ErrorWebPart(SPWebPartManager manager, Type type, Exception e, bool logError, string errorText, SourceContent sourceContent, string allRegisterDirectives)
			: this(manager, type, e, logError, errorText, (sourceContent != null) ? sourceContent.Source : null, (sourceContent != null) ? sourceContent.GetPreamble() : null, allRegisterDirectives)
		{
		}

		// Token: 0x0601C7BB RID: 116667 RVA: 0x009BB050 File Offset: 0x009B9250
		public ErrorWebPart(SPWebPartManager manager, Type type, Exception e, bool logError, string errorText, string designText, string designTextPreamble, string allRegisterDirectives)
		{
			this._manager = manager;
			this._exception = e;
			this._type = type;
			if (errorText == null)
			{
				if (e != null)
				{
					Exception ex;
					this._errorText = SPUtility.GetErrorMessageFromException(e, false, WebPartPageResource.GetString("GenericErrorText"), out ex);
				}
				else
				{
					this._errorText = WebPartPageResource.GetString("GenericErrorText");
				}
			}
			else
			{
				this._errorText = errorText;
			}
			this._designText = designText;
			this._designTextPreamble = designTextPreamble;
			this._allRegisterDirectives = allRegisterDirectives;
			if (e != null)
			{
				this._exceptionCallStack = ErrorWebPart.GetHtmlEncodedCallStackFromException(e);
				this._encodeSource = false;
			}
			base.Init += this.OnInit;
			if (logError)
			{
				this.LogError();
			}
		}

		// Token: 0x0601C7BC RID: 116668 RVA: 0x009BB105 File Offset: 0x009B9305
		internal void LogError()
		{
			if (!(this._exception is ThreadAbortException) && this._manager != null && !this._manager.DisableSafeControlsCheck)
			{
				ULSEvent.eventULS7935.Send(this.EventMessage());
			}
		}

		// Token: 0x0601C7BD RID: 116669 RVA: 0x009BB13C File Offset: 0x009B933C
		private string EventMessage()
		{
			bool flag = false;
			StringBuilder stringBuilder = new StringBuilder(200);
			if (this._manager != null && null != this._manager.FullUrl)
			{
				stringBuilder.Append(this._manager.FullUrl.ToString());
				stringBuilder.Append(" - ");
			}
			stringBuilder.Append(WebPartPageResource.GetString("ErrorWebPartDescription"));
			if (null != this._type)
			{
				stringBuilder.Append("  ");
				stringBuilder.Append(WebPartPageResource.GetString("Type"));
				stringBuilder.Append(": ");
				stringBuilder.Append(this._type);
				flag = true;
			}
			if (this._errorText != null)
			{
				stringBuilder.Append(flag ? ", " : "  ");
				stringBuilder.Append(WebPartPageResource.GetString("Error"));
				stringBuilder.Append(": ");
				stringBuilder.Append(this._errorText);
				flag = true;
			}
			if (this._exceptionCallStack != null)
			{
				stringBuilder.Append(flag ? ", " : "  ");
				stringBuilder.Append(WebPartPageResource.GetString("Source"));
				stringBuilder.Append(": ");
				stringBuilder.Append(this._exceptionCallStack);
				flag = true;
			}
			if (this._manager != null && PersonalizationScope.Shared == this._manager.Scope && this._designText != null)
			{
				stringBuilder.Append(flag ? ", " : "  ");
				stringBuilder.Append(WebPartPageResource.GetString("DesignText"));
				stringBuilder.Append(": ");
				stringBuilder.Append(this._designText);
				flag = true;
			}
			if (this._designTextPreamble != null)
			{
				stringBuilder.Append(flag ? ", " : "  ");
				stringBuilder.Append(WebPartPageResource.GetString("SourcePreamble"));
				stringBuilder.Append(": ");
				stringBuilder.Append(this._designTextPreamble);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601C7BE RID: 116670 RVA: 0x009BB330 File Offset: 0x009B9530
		internal static string GetHtmlEncodedCallStackFromException(Exception e)
		{
			string text = null;
			try
			{
				if (e != null && SafeModeSettings.SafeModeDefaults.CallStack)
				{
					for (Exception ex = e; ex != null; ex = ex.InnerException)
					{
						if (ex != e)
						{
							text += "<br/><br/>";
						}
						SPUserCodeSolutionProxiedException ex2 = ex as SPUserCodeSolutionProxiedException;
						string text2 = ((ex2 != null) ? ex2.TypeName : ex.GetType().Name);
						text += string.Format(CultureInfo.InvariantCulture, "[{0}: {1}]<br/>&#160;", new object[]
						{
							SPHttpUtility.HtmlEncode(text2),
							SPHttpUtility.HtmlEncode(ex.Message)
						});
						string text3 = ex.StackTrace.Replace("\n", "<br/>&#160;");
						text += text3;
					}
				}
			}
			catch
			{
				text = null;
			}
			return text;
		}

		// Token: 0x0601C7BF RID: 116671 RVA: 0x009BB408 File Offset: 0x009B9608
		internal static string ConvertExceptionToHtmlContent(SPWebPartManager manager, Exception e, bool renderForEdit)
		{
			Exception ex;
			string errorMessageFromException = SPUtility.GetErrorMessageFromException(e, renderForEdit, WebPartPageResource.GetString("GenericErrorText"), out ex);
			string htmlEncodedCallStackFromException = ErrorWebPart.GetHtmlEncodedCallStackFromException(e);
			StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
			HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
			ErrorWebPart.RenderErrorInformation(htmlTextWriter, manager, renderForEdit, errorMessageFromException, htmlEncodedCallStackFromException, false);
			return stringWriter.ToString();
		}

		// Token: 0x170093FF RID: 37887
		// (get) Token: 0x0601C7C0 RID: 116672 RVA: 0x009BB455 File Offset: 0x009B9655
		// (set) Token: 0x0601C7C1 RID: 116673 RVA: 0x009BB45D File Offset: 0x009B965D
		public string ErrorMessage
		{
			get
			{
				return this._errorText;
			}
			set
			{
				this._errorText = value;
			}
		}

		// Token: 0x17009400 RID: 37888
		// (get) Token: 0x0601C7C2 RID: 116674 RVA: 0x009BB466 File Offset: 0x009B9666
		public string ErrorDetails
		{
			get
			{
				return this._exceptionCallStack;
			}
		}

		// Token: 0x17009401 RID: 37889
		// (get) Token: 0x0601C7C3 RID: 116675 RVA: 0x009BB46E File Offset: 0x009B966E
		internal string DesignText
		{
			get
			{
				return this._designText;
			}
		}

		// Token: 0x17009402 RID: 37890
		// (get) Token: 0x0601C7C4 RID: 116676 RVA: 0x009BB476 File Offset: 0x009B9676
		internal string SourcePreamble
		{
			get
			{
				return this._designTextPreamble;
			}
		}

		// Token: 0x17009403 RID: 37891
		// (get) Token: 0x0601C7C5 RID: 116677 RVA: 0x009BB47E File Offset: 0x009B967E
		internal string AllRegisterDirectives
		{
			get
			{
				return this._allRegisterDirectives;
			}
		}

		// Token: 0x17009404 RID: 37892
		// (get) Token: 0x0601C7C6 RID: 116678 RVA: 0x009BB486 File Offset: 0x009B9686
		public Type RepresentedWebPartType
		{
			get
			{
				return this._type;
			}
		}

		// Token: 0x17009405 RID: 37893
		// (get) Token: 0x0601C7C7 RID: 116679 RVA: 0x009BB48E File Offset: 0x009B968E
		// (set) Token: 0x0601C7C8 RID: 116680 RVA: 0x009BB496 File Offset: 0x009B9696
		public bool FatalError
		{
			get
			{
				return this._fatalError;
			}
			set
			{
				this._fatalError = value;
			}
		}

		// Token: 0x17009406 RID: 37894
		// (get) Token: 0x0601C7C9 RID: 116681 RVA: 0x009BB49F File Offset: 0x009B969F
		// (set) Token: 0x0601C7CA RID: 116682 RVA: 0x009BB4A7 File Offset: 0x009B96A7
		public ErrorType ErrorType
		{
			get
			{
				return this._errorType;
			}
			set
			{
				this._errorType = value;
			}
		}

		// Token: 0x0601C7CB RID: 116683 RVA: 0x009BB4B0 File Offset: 0x009B96B0
		public string GetTextForSourceColumn()
		{
			StringBuilder stringBuilder = new StringBuilder();
			BadMarkupData badMarkupData = new BadMarkupData(this.RepresentedWebPartType, this.ErrorMessage, this.ErrorDetails, this.DesignText, this.SourcePreamble, this.AllRegisterDirectives);
			string text = null;
			using (StringWriter stringWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture))
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(BadMarkupData));
				xmlSerializer.Serialize(stringWriter, badMarkupData);
				text = "BADMARKUP\r\n" + stringBuilder.ToString();
			}
			return text;
		}

		// Token: 0x0601C7CC RID: 116684 RVA: 0x009BB544 File Offset: 0x009B9744
		public override void CreateWebPartMenu()
		{
			if (base.WebPartManager != null && !base.WebPartManager.ViewMode)
			{
				base.WebPartMenu = new Menu();
				if (SPWebPartManager.GetAllowLayoutChange(this))
				{
					if (this.AllowClose)
					{
						MenuItem menuItem = new MenuItem(WebPartPageResource.GetString("Close"), "MSOMenu_Close", new EventHandler(this.MoveToCatalogOptionClick));
						base.WebPartMenu.MenuItems.Add(menuItem);
					}
					if (base.WebPartManager.GetAllowDelete(this))
					{
						MenuItem deleteMenuItem = base.WebPartManager.GetDeleteMenuItem(this);
						base.WebPartMenu.MenuItems.Add(deleteMenuItem);
						return;
					}
				}
			}
			else
			{
				base.WebPartMenu = null;
			}
		}

		// Token: 0x0601C7CD RID: 116685 RVA: 0x009BB5EC File Offset: 0x009B97EC
		private void MoveToCatalogOptionClick(object sender, EventArgs eventArgs)
		{
			SPLayoutProperties splayoutProperties = new SPLayoutProperties(base.WebPartManager, this);
			splayoutProperties.SetIsClosed(true, false);
			base.SaveIsIncludedToStore(splayoutProperties);
		}

		// Token: 0x0601C7CE RID: 116686 RVA: 0x009BB618 File Offset: 0x009B9818
		private static void RenderShowHideBeginDiv(HtmlTextWriter writer, string onclick, string text)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-wpbody ms-bold", false);
			writer.AddAttribute(HtmlTextWriterAttribute.Onclick, SPHttpUtility.NoEncode(onclick), false);
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.AddAttribute(HtmlTextWriterAttribute.Href, "#", false);
			writer.RenderBeginTag(HtmlTextWriterTag.A);
			writer.Write(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString(text)));
		}

		// Token: 0x0601C7CF RID: 116687 RVA: 0x009BB670 File Offset: 0x009B9870
		public string GetDesignTimeHtml()
		{
			return base.RenderWebPartForDesign();
		}

		// Token: 0x0601C7D0 RID: 116688 RVA: 0x009BB678 File Offset: 0x009B9878
		protected override void RenderWebPart(HtmlTextWriter writer)
		{
			ErrorWebPart.RenderErrorInformation(writer, base.WebPartManager, this._inDesign, this._errorText, this._exceptionCallStack, this._encodeSource);
		}

		// Token: 0x0601C7D1 RID: 116689 RVA: 0x009BB69E File Offset: 0x009B989E
		public override ToolPart[] GetToolParts()
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("CannotEditProperties"));
		}

		// Token: 0x0601C7D2 RID: 116690 RVA: 0x009BB6B0 File Offset: 0x009B98B0
		internal void InitializeErrorWebPart()
		{
			this.Title = WebPartPageResource.GetString("ErrorWebPartTitle");
			this.AllowZoneChange = false;
			this.AllowMinimize = false;
			this.AllowConnect = false;
			this.AllowEdit = false;
			this.AllowHide = false;
			this.Description = WebPartPageResource.GetString("ErrorWebPartDescription");
		}

		// Token: 0x0601C7D3 RID: 116691 RVA: 0x009BB700 File Offset: 0x009B9900
		private void OnInit(object sender, EventArgs e)
		{
			this.InitializeErrorWebPart();
		}

		// Token: 0x0601C7D4 RID: 116692 RVA: 0x009BB708 File Offset: 0x009B9908
		private static void RenderErrorInformation(HtmlTextWriter writer, SPWebPartManager spWebPartManager, bool inDesignMode, string errorText, string exceptionCallStack, bool encodeCallStack)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "UserGeneric", false);
			writer.AddAttribute("errorwebpart", "1", false);
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-bold", false);
			writer.RenderBeginTag(HtmlTextWriterTag.Span);
			writer.Write(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("WebPartError")));
			writer.RenderEndTag();
			writer.Write(SPHttpUtility.HtmlEncode(errorText));
			writer.Write(" " + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ErrorWebPart_CorrelationId", new object[] { ULS.CorrelationGetVisibleID().ToString() })));
			if (exceptionCallStack != null && exceptionCallStack.Length > 0)
			{
				if (encodeCallStack)
				{
					exceptionCallStack = SPHttpUtility.HtmlEncode(exceptionCallStack);
				}
				writer.Write("<br/>");
				if (SmartControl.GetDownLevelRender(spWebPartManager) || inDesignMode)
				{
					writer.Write("<br/>");
					writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-bold", false);
					writer.RenderBeginTag(HtmlTextWriterTag.Span);
					writer.Write(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("WebPartErrorDetails")));
					writer.RenderEndTag();
					writer.Write("<br/>");
					writer.Write(SPHttpUtility.NoEncode(exceptionCallStack));
				}
				else
				{
					ErrorWebPart.RenderShowHideBeginDiv(writer, "javascript:MSOLayout_ShowErrorDetails()", "ShowErrorDetails");
					writer.RenderEndTag();
					writer.RenderEndTag();
					writer.AddStyleAttribute("display", "none");
					writer.RenderBeginTag(HtmlTextWriterTag.Div);
					ErrorWebPart.RenderShowHideBeginDiv(writer, "javascript:MSOLayout_HideErrorDetails()", "HideErrorDetails");
					writer.RenderEndTag();
					writer.RenderEndTag();
					writer.Write("<br/>");
					writer.Write(SPHttpUtility.NoEncode(exceptionCallStack));
					writer.RenderEndTag();
				}
			}
			writer.RenderEndTag();
		}

		// Token: 0x04017C00 RID: 97280
		private SPWebPartManager _manager;

		// Token: 0x04017C01 RID: 97281
		private string _errorText;

		// Token: 0x04017C02 RID: 97282
		private string _exceptionCallStack;

		// Token: 0x04017C03 RID: 97283
		private string _designText;

		// Token: 0x04017C04 RID: 97284
		private string _designTextPreamble;

		// Token: 0x04017C05 RID: 97285
		private string _allRegisterDirectives;

		// Token: 0x04017C06 RID: 97286
		private Type _type;

		// Token: 0x04017C07 RID: 97287
		private bool _encodeSource = true;

		// Token: 0x04017C08 RID: 97288
		private bool _fatalError;

		// Token: 0x04017C09 RID: 97289
		private ErrorType _errorType;

		// Token: 0x04017C0A RID: 97290
		private Exception _exception;
	}
}
