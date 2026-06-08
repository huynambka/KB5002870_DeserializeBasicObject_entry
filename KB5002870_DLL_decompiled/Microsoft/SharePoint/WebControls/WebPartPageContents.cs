using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationPages;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class WebPartPageContents : Control
{
	private class WebPartContents : Control
	{
		private SPWebPartManager _manager;

		private SPLimitedWebPartManager _limitedManager;

		private WebPart _webPart;

		private WebPartPageContents _webPartPageContents;

		private CheckBox _selected;

		private LiteralControl _included;

		private LiteralControl _personalization;

		private LiteralControl _typeName;

		public bool Selected
		{
			set
			{
				_selected.Checked = value;
			}
		}

		private WebPartPageContents WebPartPageContents => Parent as WebPartPageContents;

		protected override void OnInit(EventArgs e)
		{
			EnsureChildControls();
		}

		public WebPartContents(SPLimitedWebPartManager limitedManager, WebPart webPart, WebPartPageContents webPartPageContents)
		{
			_manager = limitedManager.WebPartManager;
			_limitedManager = limitedManager;
			_webPart = webPart;
			_webPartPageContents = webPartPageContents;
		}

		public void SaveIfNecessary()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Expected O, but got Unknown
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Invalid comparison between Unknown and I4
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Invalid comparison between Unknown and I4
			EnsureChildControls();
			if (!_selected.Checked || _webPartPageContents.Action == ContentsPageAction.NoAction || _webPartPageContents.Action == ContentsPageAction.CheckOutPage)
			{
				return;
			}
			_selected.Checked = false;
			switch (_webPartPageContents.Action)
			{
			case ContentsPageAction.Close:
				if (!_webPart.IsClosed)
				{
					SPLayoutProperties val = new SPLayoutProperties(_manager, _webPart);
					val.SetIsClosed(true, true);
					_manager.WPSaveIsIncludedToStore(val);
					_included.Text = WebPartPageResource.GetString("No");
					if (!_webPartPageContents.InCustomization && (int)SPWebPartManager.GetSPWebPartType(_webPart) != 3)
					{
						_personalization.Text = SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("Yes"));
					}
				}
				break;
			case ContentsPageAction.RestoreDefaults:
				if (_webPartPageContents.InCustomization)
				{
					_manager.ResetPersonalizationState(WSSProps.GetStorageKey(_webPart, _manager.AttachedProperties));
				}
				else if ((int)SPWebPartManager.GetSPWebPartType(_webPart) == 2)
				{
					_manager.ResetPersonalizationState(WSSProps.GetStorageKey(_webPart, _manager.AttachedProperties));
					_webPartPageContents._hasResetPersonalizations = true;
					_personalization.Text = SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("No"));
				}
				break;
			case ContentsPageAction.Delete:
				_limitedManager.DeleteWebPart(_webPart);
				_webPartPageContents.RemoveWebPartContents(this);
				break;
			}
		}

		internal void UpdateTitleAndIsIncluded(SPLimitedWebPartManager limitedManager)
		{
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			Guid storageKey = WSSProps.GetStorageKey(_webPart, _manager.AttachedProperties);
			WebPart webPart = null;
			try
			{
				webPart = limitedManager.WebParts[storageKey];
			}
			catch (ArgumentOutOfRangeException)
			{
			}
			if (webPart != null)
			{
				if (webPart is ErrorWebPart)
				{
					((ErrorWebPart)webPart).InitializeErrorWebPart();
				}
				_selected.Text = SPHttpUtility.NoEncode(WebPart.GetEffectiveTitle(webPart));
				_selected.ToolTip = _selected.Text;
				if (!webPart.IsClosed)
				{
					_included = new LiteralControl(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("Yes")));
				}
				else
				{
					_included = new LiteralControl(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("No")));
				}
			}
			else
			{
				_webPartPageContents.RemoveWebPartContents(this);
			}
		}

		protected override void CreateChildControls()
		{
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Invalid comparison between Unknown and I4
			string text = _webPart.GetType().Name;
			WebPart webPart = _webPart;
			ErrorWebPart val = (ErrorWebPart)(object)((webPart is ErrorWebPart) ? webPart : null);
			if (val != null)
			{
				val.InitializeErrorWebPart();
				if (val.RepresentedWebPartType != null)
				{
					text = val.RepresentedWebPartType.FullName;
				}
			}
			string effectiveTitle = WebPart.GetEffectiveTitle(_webPart);
			_selected = new CheckBox();
			_selected.Checked = false;
			_selected.ID = Utility.StorageKeyToID(_manager.GetStorageKey(_webPart));
			_selected.Text = SPHttpUtility.NoEncode(effectiveTitle);
			_selected.ToolTip = _selected.Text;
			Controls.Add(_selected);
			_typeName = new LiteralControl(SPHttpUtility.HtmlEncode(text));
			Controls.Add(_typeName);
			if (!_webPart.IsClosed)
			{
				_included = new LiteralControl(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("Yes")));
			}
			else
			{
				_included = new LiteralControl(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("No")));
			}
			Controls.Add(_included);
			if (!WebPartPageContents.InCustomization)
			{
				if ((int)SPWebPartManager.GetSPWebPartType(_webPart) == 2)
				{
					_personalization = new LiteralControl(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("Yes")));
				}
				else
				{
					_personalization = new LiteralControl(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("No")));
				}
				Controls.Add(_personalization);
			}
		}

		protected override void Render(HtmlTextWriter writer)
		{
			string value = (Utility.IsBidiWeb() ? "right" : "left");
			EnsureChildControls();
			writer.AddAttribute("webpartrow", "1", fEndode: false);
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			if (_selected != null)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Valign, "middle", fEncode: false);
				writer.AddAttribute(HtmlTextWriterAttribute.Align, value, fEncode: false);
				writer.AddAttribute(HtmlTextWriterAttribute.Width, "25%", fEncode: false);
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				_selected.RenderControl(writer);
				writer.RenderEndTag();
			}
			if (_typeName != null)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Valign, "middle", fEncode: false);
				writer.AddAttribute(HtmlTextWriterAttribute.Align, value, fEncode: false);
				writer.AddAttribute(HtmlTextWriterAttribute.Width, "25%", fEncode: false);
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				_typeName.RenderControl(writer);
				writer.RenderEndTag();
			}
			if (_included != null)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Valign, "middle", fEncode: false);
				writer.AddAttribute(HtmlTextWriterAttribute.Align, value, fEncode: false);
				writer.AddAttribute(HtmlTextWriterAttribute.Width, "25%", fEncode: false);
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				_included.RenderControl(writer);
				writer.RenderEndTag();
			}
			if (_personalization != null)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Valign, "middle", fEncode: false);
				writer.AddAttribute(HtmlTextWriterAttribute.Align, value, fEncode: false);
				writer.AddAttribute(HtmlTextWriterAttribute.Width, "25%", fEncode: false);
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				_personalization.RenderControl(writer);
				writer.RenderEndTag();
			}
			else
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Width, "25%", fEncode: false);
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				writer.Write("&nbsp;");
				writer.RenderEndTag();
			}
			writer.RenderEndTag();
		}
	}

	private string _url;

	private Uri _uri;

	private SPWeb _web;

	private SPLimitedWebPartManager _limitedManager;

	private ArrayList _removedWebPartContents = new ArrayList();

	private bool _hasResetPersonalizations;

	private ContentsPageAction _action = ContentsPageAction.Uninitialized;

	internal SPWeb Web => _web;

	internal bool InCustomization => PersonalizationScope.Shared == _limitedManager.Scope;

	internal ContentsPageAction Action
	{
		get
		{
			if (_action == ContentsPageAction.Uninitialized)
			{
				_action = ContentsPageAction.NoAction;
				if (Page.IsPostBack && SPRequestParameterUtility.HasParameter(Page.Request, "hdnToolbarAction", (SPRequestParameterSource)1))
				{
					try
					{
						_action = (ContentsPageAction)SPRequestParameterUtility.GetValue<int>(Page.Request, "hdnToolbarAction", (SPRequestParameterSource)1);
					}
					catch
					{
					}
				}
			}
			return _action;
		}
	}

	internal bool AnyWebParts => ((ReadOnlyCollectionBase)(object)_limitedManager.WebParts).Count > 0;

	private void RemoveWebPartContents(WebPartContents webPartContents)
	{
		_removedWebPartContents.Add(webPartContents);
	}

	private SPLimitedWebPartManager GetLimitedWebPartManager()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		PageView val = (PageView)2;
		string value = SPRequestParameterUtility.GetValue<string>(Page.Request, "pageview");
		if (!string.IsNullOrEmpty(value))
		{
			if (string.Compare(value, "PERSONAL", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
			{
				val = (PageView)1;
			}
			else if (string.Compare(value, "SHARED", ignoreCase: true, CultureInfo.InvariantCulture) == 0)
			{
				val = (PageView)0;
			}
		}
		_url = SPRequestParameterUtility.GetValue<string>(Page.Request, "url");
		if (_url == null || _url.Length == 0)
		{
			throw new SPException(SPResource.GetString("ContentsPageQueryStringRequired", new object[0]));
		}
		Uri baseUri = new Uri(SPAlternateUrl.ContextUri.GetLeftPart(UriPartial.Authority));
		_uri = new Uri(baseUri, _url);
		SPWeb contextWeb = SPControl.GetContextWeb(Context);
		_limitedManager = contextWeb.GetLimitedWebPartManagerInternal(_uri, val, true, true);
		if (((ReadOnlyCollectionBase)(object)_limitedManager.WebParts).Count > ConfigSettings.MaxZoneParts * 2)
		{
			throw new MaxZonePartsExceededException();
		}
		return _limitedManager;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SPUtility.EnsureAuthentication(SPControl.GetContextWeb(Context));
			_limitedManager = GetLimitedWebPartManager();
			_web = _limitedManager.WebPartManager.Web;
			if (Page is ContentsPage)
			{
				((ContentsPage)(object)Page).SetPathLabel(_uri);
			}
			EnsureChildControls();
		}
		catch (ThreadAbortException)
		{
		}
		catch
		{
			throw new SPException(SPResource.GetString("ContentsPageGenericError", new object[0]));
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		//IL_003d: Expected O, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		if (!(Page is ContentsPage contentsPage))
		{
			return;
		}
		contentsPage.ClearErrorText();
		foreach (WebPartContents control in Controls)
		{
			try
			{
				control.SaveIfNecessary();
			}
			catch (WebPartPageUserException ex)
			{
				WebPartPageUserException ex2 = ex;
				contentsPage.SetErrorText(WebPartPageResource.GetString("ContentsPageOperationFailed", new object[1] { ((Exception)(object)ex2).Message }));
			}
			catch
			{
				throw new SPException(SPResource.GetString("ContentsPageGenericError", new object[0]));
			}
		}
		if (_hasResetPersonalizations)
		{
			SPLimitedWebPartManager limitedManager = null;
			try
			{
				limitedManager = GetLimitedWebPartManager();
			}
			catch (ThreadAbortException)
			{
			}
			catch
			{
				throw new SPException(SPResource.GetString("ContentsPageGenericError", new object[0]));
			}
			foreach (WebPartContents control2 in Controls)
			{
				try
				{
					control2.UpdateTitleAndIsIncluded(limitedManager);
				}
				catch
				{
				}
			}
		}
		foreach (WebPartContents removedWebPartContent in _removedWebPartContents)
		{
			ControlCollection controls = Controls;
			int num = controls.IndexOf(removedWebPartContent);
			if (num != -1)
			{
				controls.RemoveAt(num);
			}
		}
		if (!AnyWebParts)
		{
			contentsPage.InitializeTableRows();
		}
		if (Action == ContentsPageAction.CheckOutPage)
		{
			string value2 = SPRequestParameterUtility.GetValue<string>(Page.Request, "url");
			SPFile val = (SPKillSwitch.IsActivated(new Guid("8C23A4CB-9010-4A9E-AFA1-EA6CE64D3505"), "09/05/2016", "Use SPResourcePath KillSwitch") ? ((UnsecuredLayoutsPageBase)contentsPage).Web.GetFile(value2) : ((UnsecuredLayoutsPageBase)contentsPage).Web.GetFile(SPResourcePath.FromDecodedUrl(value2)));
			val.CheckOut();
			contentsPage.SetCheckOutWebPartPageVisibility(visibility: false);
		}
		else if (Action != ContentsPageAction.NoAction && contentsPage.allParts.Checked && !contentsPage.allPartsSelectedChanged)
		{
			contentsPage.allParts.Checked = false;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		AddWebPartContentControls();
	}

	internal void AddWebPartContentControls()
	{
		foreach (WebPart item in (ReadOnlyCollectionBase)(object)_limitedManager.WebParts)
		{
			Controls.Add(new WebPartContents(_limitedManager, item, this));
		}
	}

	internal void CheckAllParts(bool check)
	{
		foreach (WebPartContents control in Controls)
		{
			control.Selected = check;
		}
	}
}
