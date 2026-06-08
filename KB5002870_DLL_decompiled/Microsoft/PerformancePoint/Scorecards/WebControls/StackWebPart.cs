using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.PerformancePoint.Scorecards.Script;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public class StackWebPart : WebPart, IScriptControl, IDesignTimeHtmlProvider
{
	private readonly List<ScriptDescriptor> _scriptDescriptors = new List<ScriptDescriptor>();

	private readonly List<ScriptReference> _scriptReferences = new List<ScriptReference>();

	private readonly HiddenField _selectionField = new HiddenField();

	private readonly HiddenField _selectionCaptionField = new HiddenField();

	private Dictionary<string, string> _stackOptions = new Dictionary<string, string>();

	private string _postBackSelectionArgKey;

	private string _postBackSelectionTitleArgKey;

	private ServerConnectionManager _serverConnectionManager;

	private MessagePanel _messagePanel;

	private bool IsEditMode
	{
		get
		{
			if (base.WebPartManager.DisplayMode != WebPartManager.DesignDisplayMode && base.WebPartManager.DisplayMode != WebPartManager.EditDisplayMode)
			{
				return base.WebPartManager.DisplayMode == WebPartManager.ConnectDisplayMode;
			}
			return true;
		}
	}

	private string PostBackSelectionArgKey
	{
		get
		{
			if (string.IsNullOrEmpty(_postBackSelectionArgKey))
			{
				_postBackSelectionArgKey = string.Format(CultureInfo.InvariantCulture, "{0}_selection", new object[1] { ClientID });
			}
			return _postBackSelectionArgKey;
		}
	}

	private string PostBackSelectionTitleArgKey
	{
		get
		{
			if (string.IsNullOrEmpty(_postBackSelectionTitleArgKey))
			{
				_postBackSelectionTitleArgKey = string.Format(CultureInfo.InvariantCulture, "{0}_selectionTitle", new object[1] { ClientID });
			}
			return _postBackSelectionTitleArgKey;
		}
	}

	[Personalizable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public KeyValuePair<string, string> CurrentSelection
	{
		get
		{
			return new KeyValuePair<string, string>(_selectionField.Value, _selectionCaptionField.Value);
		}
		set
		{
			_selectionField.Value = value.Key;
			_selectionCaptionField.Value = value.Value;
		}
	}

	public override WebPartVerbCollection Verbs
	{
		get
		{
			List<WebPartVerb> list = new List<WebPartVerb>();
			WebPartVerb webPartVerb = new WebPartVerb("openNewWindow", string.Format(CultureInfo.InvariantCulture, "PPSMA.ClientConnectionManager.get_instance().openNewWindow(Sys.Application.findComponent(\"{0}\").get_currentClientId())", new object[1] { ClientID }));
			webPartVerb.Text = InternalHelper.GetString("WebPart.Verb.OpenNewWindow");
			webPartVerb.Description = InternalHelper.GetString("WebPart.Verb.OpenNewWindow.Hover");
			list.Add(webPartVerb);
			webPartVerb = new WebPartVerb("resetView", string.Format(CultureInfo.InvariantCulture, "PPSMA.ClientConnectionManager.get_instance().resetView(Sys.Application.findComponent(\"{0}\").get_currentClientId())", new object[1] { ClientID }));
			webPartVerb.Text = InternalHelper.GetString("WebPart.Verb.ResetView");
			webPartVerb.Description = InternalHelper.GetString("WebPart.Verb.ResetView.Hover");
			list.Add(webPartVerb);
			webPartVerb = new WebPartVerb("exportToPowerPoint", string.Format(CultureInfo.InvariantCulture, "PPSMA.ClientConnectionManager.get_instance().exportToPowerPoint(Sys.Application.findComponent(\"{0}\").get_currentClientId());", new object[1] { ClientID }));
			webPartVerb.Text = InternalHelper.GetString("WebPart.Verb.ExportPowerPoint");
			webPartVerb.Description = InternalHelper.GetString("WebPart.Verb.ExportPowerPoint.Hover");
			list.Add(webPartVerb);
			webPartVerb = new WebPartVerb("exportToExcel", string.Format(CultureInfo.InvariantCulture, "PPSMA.ClientConnectionManager.get_instance().exportToExcel(Sys.Application.findComponent(\"{0}\").get_currentClientId());", new object[1] { ClientID }));
			webPartVerb.Text = InternalHelper.GetString("WebPart.Verb.ExportExcel");
			webPartVerb.Description = InternalHelper.GetString("WebPart.Verb.ExportExcel.Hover");
			list.Add(webPartVerb);
			return new WebPartVerbCollection(list);
		}
	}

	public void SetStackOptions(Dictionary<string, string> value)
	{
		_stackOptions = value;
	}

	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		_selectionField.ID = PostBackSelectionArgKey;
		_selectionCaptionField.ID = PostBackSelectionTitleArgKey;
		Controls.Add(_selectionField);
		Controls.Add(_selectionCaptionField);
		_messagePanel = new MessagePanel();
		_messagePanel.Width = Unit.Pixel(400);
		Controls.Add(_messagePanel);
	}

	private void Page_PreLoad(object sender, EventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		if (base.WebPartManager != null)
		{
			_serverConnectionManager = ServerConnectionManager.EnsureServerConnectionManager((SPWebPartManager)base.WebPartManager);
		}
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (HttpContext.Current != null)
		{
			Page.PreLoad += Page_PreLoad;
		}
		ChromeType = PartChromeType.TitleOnly;
		if (string.IsNullOrEmpty(Title))
		{
			Title = " ";
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected O, but got Unknown
		base.OnPreRender(e);
		ScriptManager.GetCurrent(Page).RegisterScriptControl(this);
		if (ServerUrl.CompatibilityLevel == 14)
		{
			InternalHelper.AddScript(Page, "Microsoft.PerformancePoint.Scorecards.Script.Resources.DashboardFramework.js", typeof(ScriptDependency).Assembly.FullName);
		}
		else
		{
			ScriptLink.RegisterOnDemand(Page, "DashboardFramework.js", false);
		}
		InternalHelper.AddScript(Page, "Microsoft.PerformancePoint.Scorecards.Script.Resources.ScriptResources.js", typeof(ScriptDependency).Assembly.FullName);
		CssRegistration.Register("ppsDashboard.css");
		if (base.Zone != null)
		{
			if (_serverConnectionManager != null)
			{
				ServerConnectionManager.RegisterStackedZone((SPWebPartManager)base.WebPartManager, base.Zone.ID);
			}
			CurrentSelection = new KeyValuePair<string, string>(null, null);
			if (Page.IsPostBack)
			{
				string key = null;
				string value = null;
				if (Page.Request.Params[PostBackSelectionArgKey] != null)
				{
					key = Page.Request.Params[PostBackSelectionArgKey];
				}
				if (Page.Request.Params[PostBackSelectionTitleArgKey] != null)
				{
					value = Page.Request.Params[PostBackSelectionTitleArgKey];
				}
				CurrentSelection = new KeyValuePair<string, string>(key, value);
			}
		}
		else
		{
			_messagePanel.AddMessage(MessageKind.Informative, htmlEncode: false, InternalHelper.GetString("StackWebPart.ErrorNoZone"));
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		base.Render(writer);
		if (base.Zone == null)
		{
			return;
		}
		List<Dictionary<string, string>> list = new List<Dictionary<string, string>>();
		foreach (KeyValuePair<string, string> stackOption in _stackOptions)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("tag", stackOption.Key);
			dictionary.Add("caption", stackOption.Value);
			Dictionary<string, string> item = dictionary;
			list.Add(item);
		}
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		string text = javaScriptSerializer.Serialize(list);
		ScriptControlDescriptor scriptControlDescriptor = null;
		scriptControlDescriptor = ((ServerUrl.CompatibilityLevel != 14) ? new ServerConnectionManager.StackPartControlDescriptor(base.Zone.ClientID, CurrentSelection.Key, text, "PPSMA.StackWebPart", ClientID) : new ScriptControlDescriptor("PPSMA.StackWebPart", ClientID));
		scriptControlDescriptor.AddScriptProperty("isEditMode", IsEditMode ? "true" : "false");
		scriptControlDescriptor.AddScriptProperty("selectionFieldClientId", string.Format(CultureInfo.InvariantCulture, "\"{0}\"", new object[1] { _selectionField.ClientID }));
		scriptControlDescriptor.AddScriptProperty("selectionCaptionFieldClientId", string.Format(CultureInfo.InvariantCulture, "\"{0}\"", new object[1] { _selectionCaptionField.ClientID }));
		scriptControlDescriptor.AddScriptProperty("zoneId", string.Format(CultureInfo.InvariantCulture, "\"{0}\"", new object[1] { base.Zone.ClientID }));
		if (ServerUrl.CompatibilityLevel == 14)
		{
			_scriptDescriptors.Add(scriptControlDescriptor);
			ScriptManager.GetCurrent(Page).RegisterScriptDescriptors(this);
		}
		else
		{
			ServerConnectionManager.RegisterStackPartDescriptor((ServerConnectionManager.StackPartControlDescriptor)scriptControlDescriptor);
		}
		if (ServerUrl.CompatibilityLevel == 14)
		{
			string text2 = string.Format(CultureInfo.InvariantCulture, "StackWebPartRegister_{0}", new object[1] { base.Zone.ClientID });
			if (!SPPageContentManager.IsStartupScriptRegistered(Page, text2))
			{
				SPPageContentManager.RegisterStartupScript(Page, GetType(), text2, string.Format(CultureInfo.InvariantCulture, "PPSMA.StackWebPartManager.registerStackedZone(\"{0}\", \"{1}\", {2});", new object[3]
				{
					base.Zone.ClientID,
					CurrentSelection.Key,
					text
				}));
			}
		}
	}

	public IEnumerable<ScriptDescriptor> GetScriptDescriptors()
	{
		return _scriptDescriptors;
	}

	public IEnumerable<ScriptReference> GetScriptReferences()
	{
		return _scriptReferences;
	}

	public string GetDesignTimeHtml()
	{
		return string.Format(CultureInfo.InvariantCulture, "<img src='{0}' title='{1}' />", new object[2]
		{
			ServerUrl.WebSiteResourcesItem("ppsstackpvw.png"),
			InternalHelper.GetString("StackWebPart.ContentType")
		});
	}
}
