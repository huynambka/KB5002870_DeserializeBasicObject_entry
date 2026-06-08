using System;
using System.Collections;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.Web.Design.Server;

namespace Microsoft.SharePoint;

internal class ConnectionsPageParser : PageParser
{
	private ArrayList _webParts;

	private SPWebPartManager _manager;

	private ArrayList _proxyWebPartManagers = new ArrayList(1);

	private bool _errorOccured;

	internal ArrayList WebParts => _webParts;

	internal SPWebPartManager SPWebPartManager => _manager;

	internal IList SPProxyWebPartManagers => _proxyWebPartManagers;

	internal bool ErrorOccured => _errorOccured;

	public ConnectionsPageParser(Uri pageUri, string pageText, SPWeb spWeb)
		: base(pageUri, pageText, spWeb, getControlUsingAspNetParser: true)
	{
		_currentServerControlsMax = SafeModeSettings.SafeModeDefaults.MaxControls + Utility.ConfigSettings.MaxZoneParts;
		_webParts = new ArrayList();
	}

	public void Parse()
	{
		try
		{
			ServerWebApplication webApplication = new ServerWebApplication(_spWeb, (_manager == null) ? null : _manager.LimitedWebPartManager, _pageUri);
			_parsingDocumentDesigner = PageParser.CreateAndInitializeDocumentDesigner(_pageUri.AbsolutePath, _spWeb, _pageUri.AbsolutePath, null, MarkupOption.None, (IServerWebApplication)(object)webApplication);
			Parse(inDesign: true);
		}
		catch (Exception)
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("DesignPageParserError"));
		}
	}

	protected override bool OnBeginTag()
	{
		try
		{
			return base.OnBeginTag();
		}
		catch
		{
			_errorOccured = true;
			return false;
		}
	}

	protected override bool OnAspComment()
	{
		return true;
	}

	protected override bool OnMasterDirective()
	{
		return true;
	}

	protected override bool OnPageDirective()
	{
		return true;
	}

	protected override bool OnUnknownDirective()
	{
		return true;
	}

	protected override bool OnRegisterDirective()
	{
		try
		{
			AddRegisterDirective(base.CurrentTag);
		}
		catch (Exception)
		{
			_errorOccured = true;
		}
		return true;
	}

	protected override bool OnBeforeCreateInstance(Type t)
	{
		if (t != null)
		{
			if (!t.IsSubclassOf(typeof(System.Web.UI.WebControls.WebParts.WebPart)) && !t.Equals(typeof(SPWebPartManager)))
			{
				return t.Equals(typeof(SPProxyWebPartManager));
			}
			return true;
		}
		return false;
	}

	protected override void AddControl(Control control, TagParser beginTag, bool useAspNetToParseMarkup, TagParser childTag)
	{
		try
		{
			if (!useAspNetToParseMarkup && !base.StackIsEmpty && !base.StackTop.useAspNetToParseMarkup)
			{
				base.AddControl(control, beginTag, useAspNetToParseMarkup, childTag);
			}
		}
		catch
		{
		}
		if (useAspNetToParseMarkup)
		{
			control = ParseVSAttributeMarkupAsControl(beginTag, _manager);
		}
		if (control is System.Web.UI.WebControls.WebParts.WebPart)
		{
			AddWebPartToList(control, beginTag, _webParts);
		}
		else if (control is SPWebPartManager)
		{
			_manager = (SPWebPartManager)control;
		}
		else if (control is SPProxyWebPartManager)
		{
			_proxyWebPartManagers.Add(control);
		}
	}
}
