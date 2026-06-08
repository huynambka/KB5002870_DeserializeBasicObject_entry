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

namespace Microsoft.SharePoint.WebPartPages;

internal class ErrorWebPart : WebPart, IDesignTimeHtmlProvider
{
	private SPWebPartManager _manager;

	private string _errorText;

	private string _exceptionCallStack;

	private string _designText;

	private string _designTextPreamble;

	private string _allRegisterDirectives;

	private Type _type;

	private bool _encodeSource = true;

	private bool _fatalError;

	private ErrorType _errorType;

	private Exception _exception;

	public string ErrorMessage
	{
		get
		{
			return _errorText;
		}
		set
		{
			_errorText = value;
		}
	}

	public string ErrorDetails => _exceptionCallStack;

	internal string DesignText => _designText;

	internal string SourcePreamble => _designTextPreamble;

	internal string AllRegisterDirectives => _allRegisterDirectives;

	public Type RepresentedWebPartType => _type;

	public bool FatalError
	{
		get
		{
			return _fatalError;
		}
		set
		{
			_fatalError = value;
		}
	}

	public ErrorType ErrorType
	{
		get
		{
			return _errorType;
		}
		set
		{
			_errorType = value;
		}
	}

	public ErrorWebPart(SPWebPartManager manager, Type type, Exception e, bool logError)
		: this(manager, type, e, logError, null, null, null, null)
	{
	}

	public ErrorWebPart(SPWebPartManager manager, Type type, Exception e, bool logError, string errorText)
		: this(manager, type, e, logError, errorText, null, null, null)
	{
	}

	public ErrorWebPart(SPWebPartManager manager, Type type, Exception e, bool logError, SourceContent sourceContent, string allRegisterDirectives)
		: this(manager, type, e, logError, null, sourceContent?.Source, sourceContent?.GetPreamble(), allRegisterDirectives)
	{
	}

	public ErrorWebPart(SPWebPartManager manager, Type type, Exception e, bool logError, string errorText, SourceContent sourceContent, string allRegisterDirectives)
		: this(manager, type, e, logError, errorText, sourceContent?.Source, sourceContent?.GetPreamble(), allRegisterDirectives)
	{
	}

	public ErrorWebPart(SPWebPartManager manager, Type type, Exception e, bool logError, string errorText, string designText, string designTextPreamble, string allRegisterDirectives)
	{
		_manager = manager;
		_exception = e;
		_type = type;
		if (errorText == null)
		{
			if (e != null)
			{
				_errorText = SPUtility.GetErrorMessageFromException(e, renderForEdit: false, WebPartPageResource.GetString("GenericErrorText"), out var _);
			}
			else
			{
				_errorText = WebPartPageResource.GetString("GenericErrorText");
			}
		}
		else
		{
			_errorText = errorText;
		}
		_designText = designText;
		_designTextPreamble = designTextPreamble;
		_allRegisterDirectives = allRegisterDirectives;
		if (e != null)
		{
			_exceptionCallStack = GetHtmlEncodedCallStackFromException(e);
			_encodeSource = false;
		}
		base.Init += OnInit;
		if (logError)
		{
			LogError();
		}
	}

	internal void LogError()
	{
		if (!(_exception is ThreadAbortException) && _manager != null && !_manager.DisableSafeControlsCheck)
		{
			ULSEvent.eventULS7935.Send(EventMessage());
		}
	}

	private string EventMessage()
	{
		bool flag = false;
		StringBuilder stringBuilder = new StringBuilder(200);
		if (_manager != null && null != _manager.FullUrl)
		{
			stringBuilder.Append(_manager.FullUrl.ToString());
			stringBuilder.Append(" - ");
		}
		stringBuilder.Append(WebPartPageResource.GetString("ErrorWebPartDescription"));
		if (null != _type)
		{
			stringBuilder.Append("  ");
			stringBuilder.Append(WebPartPageResource.GetString("Type"));
			stringBuilder.Append(": ");
			stringBuilder.Append(_type);
			flag = true;
		}
		if (_errorText != null)
		{
			stringBuilder.Append(flag ? ", " : "  ");
			stringBuilder.Append(WebPartPageResource.GetString("Error"));
			stringBuilder.Append(": ");
			stringBuilder.Append(_errorText);
			flag = true;
		}
		if (_exceptionCallStack != null)
		{
			stringBuilder.Append(flag ? ", " : "  ");
			stringBuilder.Append(WebPartPageResource.GetString("Source"));
			stringBuilder.Append(": ");
			stringBuilder.Append(_exceptionCallStack);
			flag = true;
		}
		if (_manager != null && PersonalizationScope.Shared == _manager.Scope && _designText != null)
		{
			stringBuilder.Append(flag ? ", " : "  ");
			stringBuilder.Append(WebPartPageResource.GetString("DesignText"));
			stringBuilder.Append(": ");
			stringBuilder.Append(_designText);
			flag = true;
		}
		if (_designTextPreamble != null)
		{
			stringBuilder.Append(flag ? ", " : "  ");
			stringBuilder.Append(WebPartPageResource.GetString("SourcePreamble"));
			stringBuilder.Append(": ");
			stringBuilder.Append(_designTextPreamble);
		}
		return stringBuilder.ToString();
	}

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
					string valueToEncode = ((ex is SPUserCodeSolutionProxiedException ex2) ? ex2.TypeName : ex.GetType().Name);
					text += string.Format(CultureInfo.InvariantCulture, "[{0}: {1}]<br/>&#160;", new object[2]
					{
						SPHttpUtility.HtmlEncode(valueToEncode),
						SPHttpUtility.HtmlEncode(ex.Message)
					});
					string text2 = ex.StackTrace.Replace("\n", "<br/>&#160;");
					text += text2;
				}
			}
		}
		catch
		{
			text = null;
		}
		return text;
	}

	internal static string ConvertExceptionToHtmlContent(SPWebPartManager manager, Exception e, bool renderForEdit)
	{
		Exception exceptionUsedForMessage;
		string errorMessageFromException = SPUtility.GetErrorMessageFromException(e, renderForEdit, WebPartPageResource.GetString("GenericErrorText"), out exceptionUsedForMessage);
		string htmlEncodedCallStackFromException = GetHtmlEncodedCallStackFromException(e);
		StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
		HtmlTextWriter writer = new HtmlTextWriter(stringWriter);
		RenderErrorInformation(writer, manager, renderForEdit, errorMessageFromException, htmlEncodedCallStackFromException, encodeCallStack: false);
		return stringWriter.ToString();
	}

	public string GetTextForSourceColumn()
	{
		StringBuilder stringBuilder = new StringBuilder();
		BadMarkupData o = new BadMarkupData(RepresentedWebPartType, ErrorMessage, ErrorDetails, DesignText, SourcePreamble, AllRegisterDirectives);
		string text = null;
		using StringWriter textWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(BadMarkupData));
		xmlSerializer.Serialize(textWriter, o);
		return "BADMARKUP\r\n" + stringBuilder.ToString();
	}

	public override void CreateWebPartMenu()
	{
		if (base.WebPartManager != null && !base.WebPartManager.ViewMode)
		{
			base.WebPartMenu = new Menu();
			if (SPWebPartManager.GetAllowLayoutChange(this))
			{
				if (AllowClose)
				{
					MenuItem menuItem = new MenuItem(WebPartPageResource.GetString("Close"), "MSOMenu_Close", MoveToCatalogOptionClick);
					base.WebPartMenu.MenuItems.Add(menuItem);
				}
				if (base.WebPartManager.GetAllowDelete(this))
				{
					MenuItem deleteMenuItem = base.WebPartManager.GetDeleteMenuItem(this);
					base.WebPartMenu.MenuItems.Add(deleteMenuItem);
				}
			}
		}
		else
		{
			base.WebPartMenu = null;
		}
	}

	private void MoveToCatalogOptionClick(object sender, EventArgs eventArgs)
	{
		SPLayoutProperties sPLayoutProperties = new SPLayoutProperties(base.WebPartManager, this);
		sPLayoutProperties.SetIsClosed(isClosed: true, validate: false);
		SaveIsIncludedToStore(sPLayoutProperties);
	}

	private static void RenderShowHideBeginDiv(HtmlTextWriter writer, string onclick, string text)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-wpbody ms-bold", fEncode: false);
		writer.AddAttribute(HtmlTextWriterAttribute.Onclick, SPHttpUtility.NoEncode(onclick), fEncode: false);
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.AddAttribute(HtmlTextWriterAttribute.Href, "#", fEncode: false);
		writer.RenderBeginTag(HtmlTextWriterTag.A);
		writer.Write(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString(text)));
	}

	public string GetDesignTimeHtml()
	{
		return RenderWebPartForDesign();
	}

	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		RenderErrorInformation(writer, base.WebPartManager, _inDesign, _errorText, _exceptionCallStack, _encodeSource);
	}

	public override ToolPart[] GetToolParts()
	{
		throw new WebPartPageUserException(WebPartPageResource.GetString("CannotEditProperties"));
	}

	internal void InitializeErrorWebPart()
	{
		Title = WebPartPageResource.GetString("ErrorWebPartTitle");
		AllowZoneChange = false;
		AllowMinimize = false;
		AllowConnect = false;
		AllowEdit = false;
		AllowHide = false;
		Description = WebPartPageResource.GetString("ErrorWebPartDescription");
	}

	private void OnInit(object sender, EventArgs e)
	{
		InitializeErrorWebPart();
	}

	private static void RenderErrorInformation(HtmlTextWriter writer, SPWebPartManager spWebPartManager, bool inDesignMode, string errorText, string exceptionCallStack, bool encodeCallStack)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "UserGeneric", fEncode: false);
		writer.AddAttribute("errorwebpart", "1", fEndode: false);
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-bold", fEncode: false);
		writer.RenderBeginTag(HtmlTextWriterTag.Span);
		writer.Write(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("WebPartError")));
		writer.RenderEndTag();
		writer.Write(SPHttpUtility.HtmlEncode(errorText));
		writer.Write(" " + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ErrorWebPart_CorrelationId", ULS.CorrelationGetVisibleID().ToString())));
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
				writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-bold", fEncode: false);
				writer.RenderBeginTag(HtmlTextWriterTag.Span);
				writer.Write(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("WebPartErrorDetails")));
				writer.RenderEndTag();
				writer.Write("<br/>");
				writer.Write(SPHttpUtility.NoEncode(exceptionCallStack));
			}
			else
			{
				RenderShowHideBeginDiv(writer, "javascript:MSOLayout_ShowErrorDetails()", "ShowErrorDetails");
				writer.RenderEndTag();
				writer.RenderEndTag();
				writer.AddStyleAttribute("display", "none");
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				RenderShowHideBeginDiv(writer, "javascript:MSOLayout_HideErrorDetails()", "HideErrorDetails");
				writer.RenderEndTag();
				writer.RenderEndTag();
				writer.Write("<br/>");
				writer.Write(SPHttpUtility.NoEncode(exceptionCallStack));
				writer.RenderEndTag();
			}
		}
		writer.RenderEndTag();
	}
}
