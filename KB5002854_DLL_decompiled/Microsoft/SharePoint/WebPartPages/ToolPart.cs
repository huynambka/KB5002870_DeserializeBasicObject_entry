using System;
using System.Security;
using System.Security.Permissions;
using System.Security.Policy;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public abstract class ToolPart : EditorPartAdapter
{
	private bool _allowMinimize = true;

	private bool _useDefaultStyles = true;

	private string _title;

	private string _errorText = string.Empty;

	internal new WebPartManager WebPartManager
	{
		get
		{
			WebPartManager result = null;
			if (Page != null)
			{
				result = WebPartManager.GetCurrentWebPartManager(Page);
			}
			return result;
		}
	}

	internal SPWeb Web
	{
		get
		{
			if (WebPartManager is SPWebPartManager)
			{
				return ((SPWebPartManager)WebPartManager).Web;
			}
			return null;
		}
	}

	internal BrowserType BrowserType => SmartControl.GetBrowserType(WebPartManager);

	public override bool Display => true;

	public bool AllowMinimize
	{
		get
		{
			return _allowMinimize;
		}
		set
		{
			_allowMinimize = value;
			if (!_allowMinimize && ChromeState == PartChromeState.Minimized)
			{
				ChromeState = PartChromeState.Normal;
			}
		}
	}

	public bool UseDefaultStyles
	{
		get
		{
			return _useDefaultStyles;
		}
		set
		{
			_useDefaultStyles = value;
		}
	}

	public sealed override string Title
	{
		get
		{
			return Utility.GetMemberString(_title);
		}
		set
		{
			Utility.SetMemberString(ref _title, value);
		}
	}

	[Obsolete("Use ChromeState instead.")]
	public FrameState FrameState
	{
		get
		{
			return WebPart.ConvertToWSSFrameState(ChromeState);
		}
		set
		{
			ChromeState = WebPart.ConvertToAspPartChromeState(value);
			if (ChromeState == PartChromeState.Minimized && !_allowMinimize)
			{
				ChromeState = PartChromeState.Normal;
			}
		}
	}

	[Obsolete("Use ChromeType instead.")]
	public FrameType FrameType
	{
		get
		{
			return WebPart.ConvertToWSSFrameType(ChromeType);
		}
		set
		{
			ChromeType = WebPart.ConvertToAspPartChromeType(value);
		}
	}

	public string Qualifier => ClientID;

	public string ErrorText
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

	protected internal ToolPane ParentToolPane => Parent as ToolPane;

	protected ToolPart()
	{
		ULS.SendTraceTag(946156850u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "Usage: ToolPart instantiated: {0}", GetType().ToString());
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (!SmartControl.GetIE50UpRender(WebPartManager))
		{
			AllowMinimize = false;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected sealed override bool ApplyChangesInternal()
	{
		bool result = true;
		try
		{
			ApplyChanges();
		}
		catch (Exception ex)
		{
			if (ex is SecurityException || ex is PolicyException)
			{
				throw;
			}
			ErrorText = ToolPane.GetErrorText(ex, WebPartManager.DisplayMode);
			result = false;
		}
		return result;
	}

	public new virtual void ApplyChanges()
	{
	}

	public virtual void CancelChanges()
	{
	}

	public override void SyncChanges()
	{
	}

	protected sealed override void Render(HtmlTextWriter writer)
	{
		RenderToolPart(writer);
	}

	protected virtual void RenderToolPart(HtmlTextWriter output)
	{
		RenderChildren(output);
	}
}
