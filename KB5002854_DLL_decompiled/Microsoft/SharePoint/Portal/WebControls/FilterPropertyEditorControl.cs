using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class FilterPropertyEditorControl<WPType> : ComposedPropertyEditorControl<WPType>, ICallbackEventHandler where WPType : SPSlicerBaseWebPart
{
	private const string GetIParamsConsumersOnPageCallbackFlag = "IP";

	private bool affectsNonAdvCompat;

	private bool disableWhenConnected;

	protected string callbackEventArgument;

	public bool AffectsCompatibilityWithNonAdvancedConsumers
	{
		get
		{
			return affectsNonAdvCompat;
		}
		set
		{
			affectsNonAdvCompat = value;
		}
	}

	public bool DisableWhenConnected
	{
		get
		{
			return disableWhenConnected;
		}
		set
		{
			disableWhenConnected = value;
		}
	}

	public FilterPropertyEditorControl(LocStringId titleId)
		: base(titleId)
	{
	}

	public FilterPropertyEditorControl(LocStringId titleId, ComposedPropertyEditor<WPType> editor)
		: base(titleId, new IComposedPropertyEditor<WPType>[1] { editor })
	{
	}

	public FilterPropertyEditorControl(ComposedPropertyEditor<WPType> editor)
		: base(new IComposedPropertyEditor<WPType>[1] { editor })
	{
	}

	public FilterPropertyEditorControl(string title)
		: base(title)
	{
	}

	public FilterPropertyEditorControl(string title, ComposedPropertyEditor<WPType> editor)
		: base(title, new IComposedPropertyEditor<WPType>[1] { editor })
	{
	}

	protected override void OnPreRender(EventArgs e)
	{
		bool enabled = true;
		if (disableWhenConnected)
		{
			WPType associatedWebPart = base.AssociatedWebPart;
			if (associatedWebPart.FilterConnected)
			{
				AddInfoMessage(LocStringId.Filters_ConnectedFilterCannotBeReconfigured);
				enabled = false;
			}
		}
		if (AffectsCompatibilityWithNonAdvancedConsumers)
		{
			string iParamsConsumersOnPageScript = GetIParamsConsumersOnPageScript();
			WPType associatedWebPart2 = base.AssociatedWebPart;
			if (associatedWebPart2.FilterConnectedToNonAdvancedConsumer)
			{
				string message = WCUtil.Text(false, LocStringId.Filters_NonAdvancedPropertyConnectedHtml, iParamsConsumersOnPageScript);
				AddInfoMessage(message, encode: false);
				enabled = false;
			}
			else
			{
				string message2 = WCUtil.Text(false, LocStringId.Filters_NonAdvancedPropertyNotConnectedHtml, iParamsConsumersOnPageScript);
				AddInfoMessage(message2, encode: false);
			}
		}
		Enabled = enabled;
		base.OnPreRender(e);
	}

	private string GetIParamsConsumersOnPageScript()
	{
		SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "IP", "function DisplayIParamsConsumers(arg, ctx) { alert(arg); }");
		return Page.ClientScript.GetCallbackEventReference(this, "'IP'", "DisplayIParamsConsumers", null, useAsync: true);
	}

	public override void ApplyChanges()
	{
		base.ApplyChanges();
		WPType associatedWebPart = base.AssociatedWebPart;
		associatedWebPart.ClearCachedState();
	}

	private string GetIParamsConsumersOnPage()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (WebPart webPart in base.WebPartManager.WebParts)
		{
			foreach (ConsumerConnectionPoint consumerConnectionPoint in base.WebPartManager.GetConsumerConnectionPoints(webPart))
			{
				if (consumerConnectionPoint.InterfaceType == typeof(IWebPartParameters))
				{
					stringBuilder.AppendLine(webPart.Title);
					break;
				}
			}
		}
		if (stringBuilder.Length == 0)
		{
			return WCUtil.Text(htmlEncode: false, LocStringId.Filters_NoIncompatibleConsumersOnPage);
		}
		return WCUtil.Text(false, LocStringId.Filters_IncompatibleConsumersOnPage, stringBuilder.ToString());
	}

	protected virtual string GetCallbackResult()
	{
		string result = string.Empty;
		if (string.Equals(callbackEventArgument, "IP", StringComparison.Ordinal))
		{
			result = GetIParamsConsumersOnPage();
		}
		return result;
	}

	protected virtual void RaiseCallbackEvent(string eventArgument)
	{
		callbackEventArgument = eventArgument;
	}

	string ICallbackEventHandler.GetCallbackResult()
	{
		return GetCallbackResult();
	}

	void ICallbackEventHandler.RaiseCallbackEvent(string eventArgument)
	{
		RaiseCallbackEvent(eventArgument);
	}
}
