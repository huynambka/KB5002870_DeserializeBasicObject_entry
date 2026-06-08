using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Script.Serialization;
using System.Web.UI;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public class DynamicViewPage : LayoutsPageBase
{
	public ClientWebPart clientWebPart;

	protected override void OnInit(EventArgs e)
	{
		try
		{
			ServerUtils.SetThreadCultures();
			((UnsecuredLayoutsPageBase)this).OnInit(e);
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			string text = ((Control)(object)this).Page.Request.Params[ScriptConstants.UseConnectionManager];
			object obj = ((Control)(object)this).Page.Request.Params[ScriptConstants.ClientConsumerRecord];
			string text2 = javaScriptSerializer.Deserialize<string>(SPHttpUtility.UrlKeyValueDecode(((Control)(object)this).Page.Request.Params[ScriptConstants.WebPartTitle]));
			string text3 = javaScriptSerializer.Deserialize<string>(SPHttpUtility.UrlKeyValueDecode(((Control)(object)this).Page.Request.Params[ScriptConstants.PageTitle]));
			string text4 = string.Empty;
			if (!string.IsNullOrEmpty(((Control)(object)this).Page.Request.Params[ScriptConstants.DashboardLink]))
			{
				text4 = javaScriptSerializer.Deserialize<string>(SPHttpUtility.UrlKeyValueDecode(((Control)(object)this).Page.Request.Params[ScriptConstants.DashboardLink]));
			}
			string text5 = (string.IsNullOrEmpty(text3) ? string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { text2 }) : string.Format(CultureInfo.InvariantCulture, "{0} - {1}", new object[2] { text3, text2 }));
			((Page)this).Master.FindControl("PlaceHolderPageTitle")?.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(text5)));
			PlaceholderHider.HideSuperfluousPlaceholders(((Page)this).Master.Controls, new List<string> { "PlaceHolderPageTitle", "PlaceHolderMain", "PlaceHolderAdditionalPageHead" });
			if (!string.IsNullOrEmpty(text4))
			{
				clientWebPart.DashboardLink = new Uri(text4, UriKind.Absolute);
			}
			else
			{
				clientWebPart.DashboardLink = null;
			}
			clientWebPart.PageTitle = text3;
			clientWebPart.Title = text2;
			clientWebPart.PercentageOfPageHeight = 100;
			clientWebPart.PercentageOfPageWidth = 100;
			clientWebPart.IsTitleLink = false;
			clientWebPart.IsOpenInNewWindow = true;
			clientWebPart.SkipUIVersionRenderCheck = true;
			if (obj != null)
			{
				ClientConsumerRecord clientConsumerRecord = javaScriptSerializer.Deserialize<ClientConsumerRecord>(SPHttpUtility.UrlKeyValueDecode((string)obj));
				if (clientConsumerRecord != null)
				{
					if (string.IsNullOrEmpty(text) || text == "true")
					{
						ClientConnectionManagerRecord clientConnectionManagerRecord = javaScriptSerializer.Deserialize<ClientConnectionManagerRecord>(SPHttpUtility.UrlKeyValueDecode(((Control)(object)this).Page.Request.Params[ScriptConstants.ClientConnectionManagerRecord]));
						clientWebPart.Initialize(clientConsumerRecord.Id, clientConsumerRecord.ClientId, clientConsumerRecord.Configuration);
						clientWebPart.ApplyClientConnectionManagerRecord(clientConnectionManagerRecord);
						clientWebPart.LoadLegacyFilterSelections(clientConsumerRecord.ConsumerInputs);
					}
					else
					{
						clientWebPart.LoadConfiguration(clientConsumerRecord.Configuration);
					}
					clientWebPart.LoadClientViewState((Dictionary<string, string>)(object)clientConsumerRecord.ViewState);
				}
			}
			CssRegistration.RegisterCore();
		}
		catch (Exception)
		{
		}
	}
}
