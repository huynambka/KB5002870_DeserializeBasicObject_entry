using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPRelatedWebPartAdder : WebControl, IPostBackEventHandler
{
	internal SPWebPartManager WebPartManager => System.Web.UI.WebControls.WebParts.WebPartManager.GetCurrentWebPartManager(Page) as SPWebPartManager;

	internal static System.Web.UI.WebControls.WebParts.WebPart InstantiateRelatedPart(SPList relatedList)
	{
		System.Web.UI.WebControls.WebParts.WebPart webPart = SPWebPartManager.CreateWebPartFromList(relatedList, forCustomToolpane: false);
		XsltListViewWebPart xsltListViewWebPart = webPart as XsltListViewWebPart;
		if (webPart != null && xsltListViewWebPart == null)
		{
			throw new WebPartPageUserException(SPResource.GetString("Relationships_ActionOnlySupportedOnXsltListViewWebParts"));
		}
		if (xsltListViewWebPart != null)
		{
			xsltListViewWebPart.Title = SPResource.GetString("RelatedWebPartTitle", relatedList.Title);
			xsltListViewWebPart.ChromeType = PartChromeType.TitleOnly;
		}
		return xsltListViewWebPart;
	}

	private ProviderConnectionPoint GetProviderPartConnectionPoint(System.Web.UI.WebControls.WebParts.WebPart part)
	{
		return GetProviderPartConnectionPoint(WebPartManager, part);
	}

	internal static ProviderConnectionPoint GetProviderPartConnectionPoint(SPWebPartManager webpartmanager, System.Web.UI.WebControls.WebParts.WebPart part)
	{
		Type typeFromHandle = typeof(IWebPartRow);
		foreach (ProviderConnectionPoint providerConnectionPoint in webpartmanager.GetProviderConnectionPoints(part))
		{
			if (providerConnectionPoint.InterfaceType == typeFromHandle)
			{
				return providerConnectionPoint;
			}
		}
		return null;
	}

	private ConsumerConnectionPoint GetRelatedPartConsumerConnectionPoint(System.Web.UI.WebControls.WebParts.WebPart part)
	{
		return GetRelatedPartConsumerConnectionPoint(WebPartManager, part);
	}

	internal static ConsumerConnectionPoint GetRelatedPartConsumerConnectionPoint(SPWebPartManager webpartmanager, System.Web.UI.WebControls.WebParts.WebPart part)
	{
		Type typeFromHandle = typeof(IWebPartParameters);
		foreach (ConsumerConnectionPoint consumerConnectionPoint in webpartmanager.GetConsumerConnectionPoints(part))
		{
			if (consumerConnectionPoint.InterfaceType == typeFromHandle && consumerConnectionPoint.ID == "DFWP Filter Consumer ID")
			{
				return consumerConnectionPoint;
			}
		}
		return null;
	}

	internal void ConnectRelatedWebPartWithSource(System.Web.UI.WebControls.WebParts.WebPart sourceWebPart, System.Web.UI.WebControls.WebParts.WebPart relatedWebPart, SPField relatedField)
	{
		SPRowToParametersTransformer sPRowToParametersTransformer = new SPRowToParametersTransformer();
		sPRowToParametersTransformer.ProviderFieldNames = new string[1] { "ID" };
		string internalName = relatedField.InternalName;
		sPRowToParametersTransformer.ConsumerFieldNames = new string[1] { internalName };
		WebPartManager.SPConnectWebParts(sourceWebPart, GetProviderPartConnectionPoint(sourceWebPart), relatedWebPart, GetRelatedPartConsumerConnectionPoint(relatedWebPart), sPRowToParametersTransformer);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		RenderJavascriptForPostBack();
	}

	private void RenderJavascriptForPostBack()
	{
		string text = UniqueID.Replace(':', '$');
		SPPageContentManager.RegisterStartupScript(Page, typeof(SPRelatedWebPartAdder), "SPRelatedWebPartAdderScript", "\r\nfunction RelatedAdder_addWebPartToRTECore(adder, relatedWeb, relatedList, relatedField, sourceWebPart)\r\n{\r\n    var range = RTE.Cursor.get_range();\r\n    range.collapse(false);\r\n    var targetWebPartId = adder._createWebpartPlaceholderInRte(range);\r\n    if (targetWebPartId == null)\r\n        return false;\r\n    if (IsFullNameDefined('SP.UI.ModalDialog.showWaitScreenWithNoClose'))\r\n    {\r\n        SP.UI.ModalDialog.showWaitScreenWithNoClose(SP.Res.genericLoading, SP.Res.genericLoading, 76, 290);\r\n    }\r\n    __doPostBack('" + text + "', 'addItemAndConnect&wpz&' + relatedWeb + '&' + relatedList + '&' + relatedField + '&' + sourceWebPart + '&' + targetWebPartId);\r\n}\r\nfunction RelatedAdder_addWebPartToRTE(relatedWeb, relatedList, relatedField, sourceWebPart)\r\n{\r\n    var editableRegion = RTE.Canvas.currentEditableRegion();\r\n    if (!RTE.Canvas.getRestriction(editableRegion, RTE.Canvas.allowWebParts, false)) {\r\n        return false;\r\n    }\r\n\r\n    var adder = window.WPAdder;\r\n    if (!adder) {\r\n        LoadWPAdderOnDemand();\r\n        ExecuteOrDelayUntilEventNotified(\r\n            function()\r\n            {\r\n                var adder = window.WPAdder;\r\n                if (!adder)\r\n                {\r\n                    return false;\r\n                }\r\n                RelatedAdder_addWebPartToRTECore(adder, relatedWeb, relatedList, relatedField, sourceWebPart);\r\n            },\r\n            \"_spEventWebPartAdderReady\");\r\n    }\r\n    else\r\n    {\r\n        RelatedAdder_addWebPartToRTECore(adder, relatedWeb, relatedList, relatedField, sourceWebPart);\r\n    }\r\n}\r\nfunction RelatedAdder_addItemAndConnect(zone, relatedWeb, relatedList, relatedField, sourceWebPart, bAddToWikiZone)\r\n{\r\n    if (bAddToWikiZone)\r\n    {\r\n        ExecuteOrDelayUntilScriptLoaded( \r\n            function()\r\n            {\r\n                RelatedAdder_addWebPartToRTE(relatedWeb, relatedList, relatedField, sourceWebPart);\r\n            },\r\n            \"sp.ui.rte.js\");\r\n    }\r\n    else\r\n    {\r\n        __doPostBack('" + text + "', 'addItemAndConnect&' + zone + '&' + relatedWeb + '&' + relatedList + '&' + relatedField + '&' + sourceWebPart + '&');\r\n    }\r\n}\r\n            ");
	}

	private static string[] SplitEventArguments(string eventArgument)
	{
		string[] array = eventArgument.Split('&');
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = SPHttpUtility.UrlKeyValueDecode(array[i]);
		}
		return array;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
	{
		if (eventArgument == null || !eventArgument.StartsWith("addItemAndConnect&", StringComparison.Ordinal))
		{
			return;
		}
		string[] array = SplitEventArguments(eventArgument);
		if (array.Length != 7)
		{
			return;
		}
		WebPartZoneBase webPartZoneBase = WebPartManager.Zones[array[1]];
		if (webPartZoneBase == null)
		{
			return;
		}
		SPList list = SPContext.Current.List;
		System.Web.UI.WebControls.WebParts.WebPart webPart = null;
		bool flag = false;
		if (!string.IsNullOrEmpty(array[5]))
		{
			webPart = WebPartManager.FindWebPartByStorageKey(array[5]);
		}
		else if (list == null)
		{
			return;
		}
		if (webPart == null)
		{
			foreach (Microsoft.SharePoint.WebPartPages.WebPart webPart4 in WebPartManager.WebParts)
			{
				if (webPart4 is IRelatedFormWebPart { SupportsRelatedWebPartConnections: not false })
				{
					webPart = webPart4;
					break;
				}
			}
			if (webPart == null)
			{
				return;
			}
			if (list != null)
			{
				flag = true;
			}
		}
		string text = null;
		if (SPUtility.IsGuid(array[6]))
		{
			text = Utility.StorageKeyToID(new Guid(array[6]));
			if (WebPartManager.WebParts[text] != null)
			{
				text = null;
			}
		}
		int zoneIndex = webPart.ZoneIndex + 1;
		string g = array[2];
		string g2 = array[3];
		string g3 = array[4];
		SPList sPList = null;
		SPField sPField = null;
		Guid guid = new Guid(g);
		Guid uniqueID = new Guid(g2);
		SPWeb sPWeb = null;
		try
		{
			try
			{
				if (guid == SPContext.Current.Web.ID)
				{
					sPList = SPContext.Current.Web.Lists[uniqueID];
				}
				else
				{
					sPWeb = SPContext.Current.Site.AllWebs[guid];
					sPList = sPWeb.Lists[uniqueID];
				}
				sPField = sPList.Fields[new Guid(g3)];
			}
			catch (Exception)
			{
				throw;
			}
			System.Web.UI.WebControls.WebParts.WebPart webPart3 = InstantiateRelatedPart(sPList);
			if (!string.IsNullOrEmpty(text))
			{
				webPart3.ID = text;
			}
			WebPartManager.AddWebPartInternal(new SPSupersetWebPart(webPart3, webPartZoneBase.ID, zoneIndex));
			ConnectRelatedWebPartWithSource(webPart, webPart3, sPField);
			if (flag)
			{
				list.NavigateForFormsPages = true;
				list.Update();
			}
		}
		finally
		{
			sPWeb?.Dispose();
		}
	}
}
