using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ComVisible(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:DisplayScriptWebPart")]
public abstract class DisplayScriptWebPart : ScriptWebPart
{
	private string queryGroupName = QueryGroup.DefaultName;

	private string emptyMessage = "";

	private static string DataProviderMessageType = "DataProviderMessage";

	[ClientPropertyName("queryGroupName")]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public string QueryGroupName
	{
		get
		{
			return queryGroupName;
		}
		set
		{
			queryGroupName = QueryGroup.NormalizeQueryGroupName(value);
		}
	}

	[Browsable(false)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public virtual bool UseSharedDataProvider
	{
		get
		{
			return true;
		}
		set
		{
			throw new InvalidOperationException();
		}
	}

	protected QueryGroup QueryGroup
	{
		get
		{
			QueryGroup value = null;
			if (base.AppManager != null)
			{
				base.AppManager.QueryGroups.TryGetValue(QueryGroupName, out value);
			}
			return value;
		}
	}

	public DataProviderScriptWebPart ActiveDataProvider => QueryGroup?.DataProvider;

	public override bool DelayLoadTemplateScripts => ActiveDataProvider?.DelayLoadTemplateScripts ?? true;

	[ClientPropertyName("emptyMessage")]
	[DefaultValue("")]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public string EmptyMessage
	{
		get
		{
			return emptyMessage;
		}
		set
		{
			emptyMessage = value;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		SearchUXMonitoredScope searchUXMonitoredScope = new SearchUXMonitoredScope((WebPart)(object)this, "DisplayScriptWebPart::OnInit");
		try
		{
			ShowMissingFeatureMessageIfNeeded();
			if (base.AppManager != null && !base.SkipUserPreferenceFetching)
			{
				base.AppManager.FetchServiceAppSettings();
			}
			base.OnInit(e);
		}
		finally
		{
			((IDisposable)searchUXMonitoredScope)?.Dispose();
		}
	}

	protected override void RegisterFrameworkScript()
	{
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "clienttemplates.js", false);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "sp.js", false);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.dateTimeUtil.js", false);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.UI.MySiteCommon.js", false);
		base.RegisterFrameworkScript();
	}

	protected void GenerateDataProviderMessage()
	{
		if (base.AppManager == null || base.AppManager.QueryGroups == null)
		{
			return;
		}
		string text = string.Empty;
		MessageLevel level = MessageLevel.Information;
		bool showInEditModeOnly = false;
		bool showForViewerUsers = true;
		bool encodeDetails = true;
		if (UseSharedDataProvider)
		{
			if (base.AppManager.QueryGroups.ContainsKey(QueryGroupName) && base.AppManager.QueryGroups[QueryGroupName].DataProvider != null)
			{
				string text2 = base.AppManager.QueryGroups[QueryGroupName].Title;
				if (string.IsNullOrEmpty(text2))
				{
					text2 = WebPartPlatform.Current.GetLocResourceString(LocStringId.DisplayScriptWebPart_QueryGroup_NoTitle);
				}
				text = string.Format(CultureInfo.CurrentUICulture, WebPartPlatform.Current.GetLocResourceString(LocStringId.DisplayScriptWebPart_ControlMessage_UsingOtherQuery), new object[1] { SPHttpUtility.HtmlEncode(text2) });
				showInEditModeOnly = true;
				showForViewerUsers = false;
				encodeDetails = false;
			}
			else
			{
				text = WebPartPlatform.Current.GetLocResourceString(LocStringId.DisplayScriptWebPart_ControlMessage_InvalidQueryTarget);
				level = MessageLevel.Error;
				encodeDetails = false;
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			ControlMessage item = new ControlMessage(null, level, -1, DataProviderMessageType, text, "", "", null, showInEditModeOnly, showForViewerUsers, encodeDetails);
			base.Messages.Add(item);
		}
	}
}
