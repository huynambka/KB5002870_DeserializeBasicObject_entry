using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002330 RID: 9008
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SPRelatedWebPartAdder : WebControl, IPostBackEventHandler
	{
		// Token: 0x060161A0 RID: 90528 RVA: 0x00874C18 File Offset: 0x00872E18
		internal static global::System.Web.UI.WebControls.WebParts.WebPart InstantiateRelatedPart(SPList relatedList)
		{
			global::System.Web.UI.WebControls.WebParts.WebPart webPart = SPWebPartManager.CreateWebPartFromList(relatedList, false);
			XsltListViewWebPart xsltListViewWebPart = webPart as XsltListViewWebPart;
			if (webPart != null && xsltListViewWebPart == null)
			{
				throw new WebPartPageUserException(SPResource.GetString("Relationships_ActionOnlySupportedOnXsltListViewWebParts", new object[0]));
			}
			if (xsltListViewWebPart != null)
			{
				xsltListViewWebPart.Title = SPResource.GetString("RelatedWebPartTitle", new object[] { relatedList.Title });
				xsltListViewWebPart.ChromeType = PartChromeType.TitleOnly;
			}
			return xsltListViewWebPart;
		}

		// Token: 0x060161A1 RID: 90529 RVA: 0x00874C7C File Offset: 0x00872E7C
		private ProviderConnectionPoint GetProviderPartConnectionPoint(global::System.Web.UI.WebControls.WebParts.WebPart part)
		{
			return SPRelatedWebPartAdder.GetProviderPartConnectionPoint(this.WebPartManager, part);
		}

		// Token: 0x060161A2 RID: 90530 RVA: 0x00874C8C File Offset: 0x00872E8C
		internal static ProviderConnectionPoint GetProviderPartConnectionPoint(SPWebPartManager webpartmanager, global::System.Web.UI.WebControls.WebParts.WebPart part)
		{
			Type typeFromHandle = typeof(IWebPartRow);
			foreach (object obj in webpartmanager.GetProviderConnectionPoints(part))
			{
				ProviderConnectionPoint providerConnectionPoint = (ProviderConnectionPoint)obj;
				if (providerConnectionPoint.InterfaceType == typeFromHandle)
				{
					return providerConnectionPoint;
				}
			}
			return null;
		}

		// Token: 0x060161A3 RID: 90531 RVA: 0x00874D04 File Offset: 0x00872F04
		private ConsumerConnectionPoint GetRelatedPartConsumerConnectionPoint(global::System.Web.UI.WebControls.WebParts.WebPart part)
		{
			return SPRelatedWebPartAdder.GetRelatedPartConsumerConnectionPoint(this.WebPartManager, part);
		}

		// Token: 0x060161A4 RID: 90532 RVA: 0x00874D14 File Offset: 0x00872F14
		internal static ConsumerConnectionPoint GetRelatedPartConsumerConnectionPoint(SPWebPartManager webpartmanager, global::System.Web.UI.WebControls.WebParts.WebPart part)
		{
			Type typeFromHandle = typeof(IWebPartParameters);
			foreach (object obj in webpartmanager.GetConsumerConnectionPoints(part))
			{
				ConsumerConnectionPoint consumerConnectionPoint = (ConsumerConnectionPoint)obj;
				if (consumerConnectionPoint.InterfaceType == typeFromHandle && consumerConnectionPoint.ID == "DFWP Filter Consumer ID")
				{
					return consumerConnectionPoint;
				}
			}
			return null;
		}

		// Token: 0x060161A5 RID: 90533 RVA: 0x00874D9C File Offset: 0x00872F9C
		internal void ConnectRelatedWebPartWithSource(global::System.Web.UI.WebControls.WebParts.WebPart sourceWebPart, global::System.Web.UI.WebControls.WebParts.WebPart relatedWebPart, SPField relatedField)
		{
			SPRowToParametersTransformer sprowToParametersTransformer = new SPRowToParametersTransformer();
			sprowToParametersTransformer.ProviderFieldNames = new string[] { "ID" };
			string internalName = relatedField.InternalName;
			sprowToParametersTransformer.ConsumerFieldNames = new string[] { internalName };
			this.WebPartManager.SPConnectWebParts(sourceWebPart, this.GetProviderPartConnectionPoint(sourceWebPart), relatedWebPart, this.GetRelatedPartConsumerConnectionPoint(relatedWebPart), sprowToParametersTransformer);
		}

		// Token: 0x060161A6 RID: 90534 RVA: 0x00874DFB File Offset: 0x00872FFB
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			this.RenderJavascriptForPostBack();
		}

		// Token: 0x17006969 RID: 26985
		// (get) Token: 0x060161A7 RID: 90535 RVA: 0x00874E03 File Offset: 0x00873003
		internal SPWebPartManager WebPartManager
		{
			get
			{
				return global::System.Web.UI.WebControls.WebParts.WebPartManager.GetCurrentWebPartManager(this.Page) as SPWebPartManager;
			}
		}

		// Token: 0x060161A8 RID: 90536 RVA: 0x00874E18 File Offset: 0x00873018
		private void RenderJavascriptForPostBack()
		{
			string text = this.UniqueID.Replace(':', '$');
			SPPageContentManager.RegisterStartupScript(this.Page, typeof(SPRelatedWebPartAdder), "SPRelatedWebPartAdderScript", string.Concat(new string[] { "\r\nfunction RelatedAdder_addWebPartToRTECore(adder, relatedWeb, relatedList, relatedField, sourceWebPart)\r\n{\r\n    var range = RTE.Cursor.get_range();\r\n    range.collapse(false);\r\n    var targetWebPartId = adder._createWebpartPlaceholderInRte(range);\r\n    if (targetWebPartId == null)\r\n        return false;\r\n    if (IsFullNameDefined('SP.UI.ModalDialog.showWaitScreenWithNoClose'))\r\n    {\r\n        SP.UI.ModalDialog.showWaitScreenWithNoClose(SP.Res.genericLoading, SP.Res.genericLoading, 76, 290);\r\n    }\r\n    __doPostBack('", text, "', 'addItemAndConnect&wpz&' + relatedWeb + '&' + relatedList + '&' + relatedField + '&' + sourceWebPart + '&' + targetWebPartId);\r\n}\r\nfunction RelatedAdder_addWebPartToRTE(relatedWeb, relatedList, relatedField, sourceWebPart)\r\n{\r\n    var editableRegion = RTE.Canvas.currentEditableRegion();\r\n    if (!RTE.Canvas.getRestriction(editableRegion, RTE.Canvas.allowWebParts, false)) {\r\n        return false;\r\n    }\r\n\r\n    var adder = window.WPAdder;\r\n    if (!adder) {\r\n        LoadWPAdderOnDemand();\r\n        ExecuteOrDelayUntilEventNotified(\r\n            function()\r\n            {\r\n                var adder = window.WPAdder;\r\n                if (!adder)\r\n                {\r\n                    return false;\r\n                }\r\n                RelatedAdder_addWebPartToRTECore(adder, relatedWeb, relatedList, relatedField, sourceWebPart);\r\n            },\r\n            \"_spEventWebPartAdderReady\");\r\n    }\r\n    else\r\n    {\r\n        RelatedAdder_addWebPartToRTECore(adder, relatedWeb, relatedList, relatedField, sourceWebPart);\r\n    }\r\n}\r\nfunction RelatedAdder_addItemAndConnect(zone, relatedWeb, relatedList, relatedField, sourceWebPart, bAddToWikiZone)\r\n{\r\n    if (bAddToWikiZone)\r\n    {\r\n        ExecuteOrDelayUntilScriptLoaded( \r\n            function()\r\n            {\r\n                RelatedAdder_addWebPartToRTE(relatedWeb, relatedList, relatedField, sourceWebPart);\r\n            },\r\n            \"sp.ui.rte.js\");\r\n    }\r\n    else\r\n    {\r\n        __doPostBack('", text, "', 'addItemAndConnect&' + zone + '&' + relatedWeb + '&' + relatedList + '&' + relatedField + '&' + sourceWebPart + '&');\r\n    }\r\n}\r\n            " }));
		}

		// Token: 0x060161A9 RID: 90537 RVA: 0x00874E7C File Offset: 0x0087307C
		private static string[] SplitEventArguments(string eventArgument)
		{
			string[] array = eventArgument.Split(new char[] { '&' });
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = SPHttpUtility.UrlKeyValueDecode(array[i]);
			}
			return array;
		}

		// Token: 0x060161AA RID: 90538 RVA: 0x00874EB8 File Offset: 0x008730B8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
		{
			if (eventArgument != null && eventArgument.StartsWith("addItemAndConnect&", StringComparison.Ordinal))
			{
				string[] array = SPRelatedWebPartAdder.SplitEventArguments(eventArgument);
				if (array.Length == 7)
				{
					WebPartZoneBase webPartZoneBase = this.WebPartManager.Zones[array[1]];
					if (webPartZoneBase != null)
					{
						SPList list = SPContext.Current.List;
						global::System.Web.UI.WebControls.WebParts.WebPart webPart = null;
						bool flag = false;
						if (!string.IsNullOrEmpty(array[5]))
						{
							webPart = this.WebPartManager.FindWebPartByStorageKey(array[5]);
						}
						else if (list == null)
						{
							return;
						}
						if (webPart == null)
						{
							foreach (object obj in this.WebPartManager.WebParts)
							{
								Microsoft.SharePoint.WebPartPages.WebPart webPart2 = (Microsoft.SharePoint.WebPartPages.WebPart)obj;
								IRelatedFormWebPart relatedFormWebPart = webPart2 as IRelatedFormWebPart;
								if (relatedFormWebPart != null && relatedFormWebPart.SupportsRelatedWebPartConnections)
								{
									webPart = webPart2;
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
							if (this.WebPartManager.WebParts[text] != null)
							{
								text = null;
							}
						}
						int num = webPart.ZoneIndex + 1;
						string text2 = array[2];
						string text3 = array[3];
						string text4 = array[4];
						SPList splist = null;
						SPField spfield = null;
						Guid guid = new Guid(text2);
						Guid guid2 = new Guid(text3);
						SPWeb spweb = null;
						try
						{
							try
							{
								if (guid == SPContext.Current.Web.ID)
								{
									splist = SPContext.Current.Web.Lists[guid2];
								}
								else
								{
									spweb = SPContext.Current.Site.AllWebs[guid];
									splist = spweb.Lists[guid2];
								}
								spfield = splist.Fields[new Guid(text4)];
							}
							catch (Exception)
							{
								throw;
							}
							global::System.Web.UI.WebControls.WebParts.WebPart webPart3 = SPRelatedWebPartAdder.InstantiateRelatedPart(splist);
							if (!string.IsNullOrEmpty(text))
							{
								webPart3.ID = text;
							}
							this.WebPartManager.AddWebPartInternal(new SPSupersetWebPart(webPart3, webPartZoneBase.ID, num));
							this.ConnectRelatedWebPartWithSource(webPart, webPart3, spfield);
							if (flag)
							{
								list.NavigateForFormsPages = true;
								list.Update();
							}
						}
						finally
						{
							if (spweb != null)
							{
								spweb.Dispose();
							}
						}
					}
				}
			}
		}
	}
}
