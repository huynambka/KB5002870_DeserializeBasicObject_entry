using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002D94 RID: 11668
	internal sealed class ConnectionDesigner
	{
		// Token: 0x17009356 RID: 37718
		// (get) Token: 0x0601C4A8 RID: 115880 RVA: 0x009A3050 File Offset: 0x009A1250
		internal ArrayList SPPossibleConnections
		{
			get
			{
				if (this._spPossibleConnections == null)
				{
					ULS.SendTraceTag(943273848U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "{0}", new object[] { "Usage: Error: Authoring WebPart Connections: _spPossibleConnections == null in get_SPPossiblyConnections" });
					return null;
				}
				return new ArrayList(this._spPossibleConnections.Values);
			}
		}

		// Token: 0x17009357 RID: 37719
		// (get) Token: 0x0601C4A9 RID: 115881 RVA: 0x009A30A0 File Offset: 0x009A12A0
		internal Hashtable SPConnectionsHash
		{
			get
			{
				if (this._spPossibleConnections == null)
				{
					ULS.SendTraceTag(943273850U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "{0}", new object[] { "Usage: Error: Authoring WebPart Connections: _spPossibleConnections == null in get_SPConnectionsHash" });
					return null;
				}
				return this._spPossibleConnections;
			}
		}

		// Token: 0x17009358 RID: 37720
		// (get) Token: 0x0601C4AA RID: 115882 RVA: 0x009A30E3 File Offset: 0x009A12E3
		internal bool InWebServiceMode
		{
			get
			{
				return this._inWebServiceMode;
			}
		}

		// Token: 0x17009359 RID: 37721
		// (get) Token: 0x0601C4AB RID: 115883 RVA: 0x009A30EB File Offset: 0x009A12EB
		internal bool IsCrossPage
		{
			get
			{
				return this._isCrossPage;
			}
		}

		// Token: 0x1700935A RID: 37722
		// (get) Token: 0x0601C4AC RID: 115884 RVA: 0x009A30F3 File Offset: 0x009A12F3
		internal ArrayList ConnectionDesignerWebParts
		{
			get
			{
				return this._connectionDesignerWebParts;
			}
		}

		// Token: 0x1700935B RID: 37723
		// (get) Token: 0x0601C4AD RID: 115885 RVA: 0x009A30FC File Offset: 0x009A12FC
		internal WebPart SelectedSourceWebPart
		{
			get
			{
				if (this._selectedSourceWebPart == null && !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(this._page.Request, "MSOConn_SWpId", SPRequestParameterSource.Form)))
				{
					this._selectedSourceWebPart = this._manager.FindWebPartByID(SPRequestParameterUtility.GetValue<string>(this._page.Request, "MSOConn_SWpId", SPRequestParameterSource.Form));
				}
				return this._selectedSourceWebPart;
			}
		}

		// Token: 0x1700935C RID: 37724
		// (get) Token: 0x0601C4AE RID: 115886 RVA: 0x009A315C File Offset: 0x009A135C
		internal WebPart SelectedTargetWebPart
		{
			get
			{
				if (this._selectedTargetWebPart == null && !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(this._page.Request, "MSOConn_TWpId", SPRequestParameterSource.Form)))
				{
					this._selectedTargetWebPart = this._manager.FindWebPartByID(SPRequestParameterUtility.GetValue<string>(this._page.Request, "MSOConn_TWpId", SPRequestParameterSource.Form));
				}
				return this._selectedTargetWebPart;
			}
		}

		// Token: 0x1700935D RID: 37725
		// (get) Token: 0x0601C4AF RID: 115887 RVA: 0x009A31BC File Offset: 0x009A13BC
		internal string SelectedSourceGroupName
		{
			get
			{
				if (this._selectedSourceGroupName.Length == 0 && !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(this._page.Request, "MSOConn_SGroupId", SPRequestParameterSource.Form)))
				{
					this._selectedSourceGroupName = SPHttpUtility.HtmlDecode(SPRequestParameterUtility.GetValue<string>(this._page.Request, "MSOConn_SGroupId", SPRequestParameterSource.Form));
				}
				return this._selectedSourceGroupName;
			}
		}

		// Token: 0x1700935E RID: 37726
		// (get) Token: 0x0601C4B0 RID: 115888 RVA: 0x009A321C File Offset: 0x009A141C
		internal string SelectedTargetGroupName
		{
			get
			{
				if (this._selectedTargetGroupName.Length == 0 && !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(this._page.Request, "MSOConn_TGroupId", SPRequestParameterSource.Form)))
				{
					this._selectedTargetGroupName = SPHttpUtility.HtmlDecode(SPRequestParameterUtility.GetValue<string>(this._page.Request, "MSOConn_TGroupId", SPRequestParameterSource.Form));
				}
				return this._selectedTargetGroupName;
			}
		}

		// Token: 0x1700935F RID: 37727
		// (get) Token: 0x0601C4B1 RID: 115889 RVA: 0x009A327A File Offset: 0x009A147A
		// (set) Token: 0x0601C4B2 RID: 115890 RVA: 0x009A3282 File Offset: 0x009A1482
		internal string ConnectionStartUpScriptStep2
		{
			get
			{
				return this._connectionStartUpScriptStep2;
			}
			set
			{
				this._connectionStartUpScriptStep2 = value;
			}
		}

		// Token: 0x17009360 RID: 37728
		// (get) Token: 0x0601C4B3 RID: 115891 RVA: 0x009A328B File Offset: 0x009A148B
		// (set) Token: 0x0601C4B4 RID: 115892 RVA: 0x009A3293 File Offset: 0x009A1493
		internal bool ShowConnectionDialogsOnPageLoad
		{
			get
			{
				return this._showConnectionDialogsOnPageLoad;
			}
			set
			{
				this._showConnectionDialogsOnPageLoad = value;
			}
		}

		// Token: 0x0601C4B5 RID: 115893 RVA: 0x009A329C File Offset: 0x009A149C
		internal ConnectionDesigner(SPWebPartManager manager, ConnectionRuntime connectionRuntime)
		{
			this._connectionRuntime = connectionRuntime;
			this._spPossibleConnections = new Hashtable();
			this._manager = manager;
			this._connectionDesignerWebParts = new ArrayList();
			foreach (object obj in this._manager.ConnectionWebParts)
			{
				WebPart webPart = (WebPart)obj;
				if (webPart.AllowConnect)
				{
					this._connectionDesignerWebParts.Add(webPart);
				}
			}
			this._page = this._manager.Page;
		}

		// Token: 0x0601C4B6 RID: 115894 RVA: 0x009A3364 File Offset: 0x009A1564
		internal ConnectionDesigner(ConnectionRuntime connectionRuntime, SPWebPartManager manager, ArrayList webparts, bool inWebServiceMode, bool isCrossPage)
		{
			this._connectionRuntime = connectionRuntime;
			this._spPossibleConnections = new Hashtable();
			this._manager = manager;
			this._inWebServiceMode = inWebServiceMode;
			this._isCrossPage = isCrossPage;
			this._connectionDesignerWebParts = new ArrayList();
			foreach (object obj in webparts)
			{
				WebPart webPart = (WebPart)obj;
				if (webPart.AllowConnect)
				{
					this._connectionDesignerWebParts.Add(webPart);
				}
			}
			this._spPossibleConnections = new Hashtable();
		}

		// Token: 0x0601C4B7 RID: 115895 RVA: 0x009A342C File Offset: 0x009A162C
		internal void CalculateCompatibilities(WebPart srcPart)
		{
			if (this._manager != null && this._manager.GetInterfaceGroups(srcPart) != null && !srcPart.IsClosed && ((!this._inWebServiceMode && (this._manager.GetPermissions(srcPart) != Permissions.None || srcPart.Zone == null)) || this._inWebServiceMode))
			{
				WPCompatibility wpcompatibility;
				if (!this._spPossibleConnections.Contains(srcPart))
				{
					wpcompatibility = new WPCompatibility(srcPart, this, this._manager, this._connectionRuntime);
					this._spPossibleConnections.Add(srcPart, wpcompatibility);
				}
				else
				{
					wpcompatibility = this._spPossibleConnections[srcPart] as WPCompatibility;
				}
				wpcompatibility.DetermineGroupCompatibilities();
			}
		}

		// Token: 0x0601C4B8 RID: 115896 RVA: 0x009A34CC File Offset: 0x009A16CC
		internal void PersistChangedConnections()
		{
			if (!this._inWebServiceMode && ConnectionDesigner.IsConnectionsButtonClicked(this._page))
			{
				new PersistConnection(this, this._manager);
			}
		}

		// Token: 0x0601C4B9 RID: 115897 RVA: 0x009A34F0 File Offset: 0x009A16F0
		internal void DetermineWpCompatibilities()
		{
			foreach (object obj in this._connectionDesignerWebParts)
			{
				WebPart webPart = (WebPart)obj;
				this.CalculateCompatibilities(webPart);
			}
			this.RemoveCyclesIfAny();
		}

		// Token: 0x0601C4BA RID: 115898 RVA: 0x009A3550 File Offset: 0x009A1750
		internal void RemoveCyclesIfAny()
		{
			ConnectionCycleDetection connectionCycleDetection = new ConnectionCycleDetection(this);
			if (this._spPossibleConnections.Count > 1)
			{
				connectionCycleDetection.RemoveCyclesIfAny();
			}
		}

		// Token: 0x0601C4BB RID: 115899 RVA: 0x009A3578 File Offset: 0x009A1778
		internal void DetermineWpCompatibilities(WebPart srcPart)
		{
			if (srcPart.IsClosed || this._manager.GetInterfaceGroups(srcPart) == null)
			{
				throw new ConnectionValidationException(WebPartPageResource.GetString("CommunicationNoInterfacesSupported", new object[] { WebPart.GetEffectiveTitleUnencoded(srcPart) }));
			}
			foreach (object obj in this._connectionDesignerWebParts)
			{
				WebPart webPart = (WebPart)obj;
				this.CalculateCompatibilities(webPart);
			}
		}

		// Token: 0x0601C4BC RID: 115900 RVA: 0x009A3608 File Offset: 0x009A1808
		private string GetCompatibilityXml()
		{
			string empty = string.Empty;
			string text = null;
			using (StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture))
			{
				string text2 = "<XML id='MSOConn_Compatibility'>";
				string text3 = "</XML>";
				stringWriter.Write("<ConnDesign>");
				foreach (object obj in this.SPPossibleConnections)
				{
					WPCompatibility wpcompatibility = (WPCompatibility)obj;
					if (this.SelectedSourceWebPart == wpcompatibility.SourceWebPart && this.ShouldEnableWpAsSource(wpcompatibility.SourceWebPart))
					{
						wpcompatibility.CreateCompatibilityXml(stringWriter, this.SelectedSourceGroupName, this.SelectedTargetWebPart, this.SelectedTargetGroupName);
					}
				}
				stringWriter.Write("</ConnDesign>");
				text = text2 + stringWriter.ToString() + text3;
			}
			return text;
		}

		// Token: 0x0601C4BD RID: 115901 RVA: 0x009A36F8 File Offset: 0x009A18F8
		internal void RegisterScriptAndFormFields()
		{
			if (this.SPPossibleConnections.Count == 0)
			{
				return;
			}
			this.UpdateRunAtOptions();
			if (this.SelectedSourceWebPart != null && this.SelectedTargetWebPart != null && this.SelectedSourceGroupName.Length != 0 && this._showConnectionDialogsOnPageLoad)
			{
				this._manager.AddTextBlock(this.GetCompatibilityXml());
				SPPageContentManager.RegisterStartupScript(this._page, typeof(ConnectionDesigner), "MSOConn_step2startup_script", "AddEvtHandler(window, 'onload', StartConnectionStep2);");
				ScriptBuilder scriptBuilder = new ScriptBuilder(false);
				ScriptBuilder.ScriptFunction scriptFunction = scriptBuilder.AddFunction("StartConnectionStep2");
				scriptFunction.AddStatement(this.ConnectionStartUpScriptStep2);
				SPPageContentManager.RegisterClientScriptBlock(this._page, typeof(ConnectionDesigner), "ConnectionCreationStep2Script", scriptBuilder.ScriptText);
				SPPageContentManager.RegisterClientScriptBlock(this._page, typeof(ConnectionDesigner), "ConnectionCursorWait", "document.body.style.cursor = 'wait';");
				SPPageContentManager.RegisterHiddenField(this._page, "MSOConn_GroupUrl", SPHttpUtility.NoEncode(SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("conngps.aspx"), true)));
				SPPageContentManager.RegisterHiddenField(this._page, "MSOConn_RCXform", SPHttpUtility.NoEncode(SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("rcxform.aspx"), true)));
				SPPageContentManager.RegisterHiddenField(this._page, "MSOConn_RFProXform", SPHttpUtility.NoEncode(SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("rfpxform.aspx"), true)));
				SPPageContentManager.RegisterHiddenField(this._page, "MSOConn_RFConXform", SPHttpUtility.NoEncode(SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("rfcxform.aspx"), true)));
				SPPageContentManager.RegisterHiddenField(this._page, "MSOConn_AspXformUrl", SPHttpUtility.NoEncode(SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("AspXform.aspx"), true)));
			}
			SPPageContentManager.RegisterHiddenField(this._page, "MSOConn_SWpId", string.Empty);
			SPPageContentManager.RegisterHiddenField(this._page, "MSOConn_TWpId", string.Empty);
			SPPageContentManager.RegisterHiddenField(this._page, "MSOConn_SGroupId", string.Empty);
			SPPageContentManager.RegisterHiddenField(this._page, "MSOConn_TGroupId", string.Empty);
			SPPageContentManager.RegisterHiddenField(this._page, "MSOConn_XForm1", string.Empty);
			SPPageContentManager.RegisterHiddenField(this._page, "MSOConn_XForm2", string.Empty);
			SPPageContentManager.RegisterHiddenField(this._page, "MSOConn_AspXForm", string.Empty);
			SPPageContentManager.RegisterHiddenField(this._page, "MSOConn_CreationStep", "0");
			SPPageContentManager.RegisterHiddenField(this._page, "MSOConn_Button", "none");
		}

		// Token: 0x0601C4BE RID: 115902 RVA: 0x009A394E File Offset: 0x009A1B4E
		internal WPCompatibility GetCompatibilityForWp(WebPart wp)
		{
			return this._spPossibleConnections[wp] as WPCompatibility;
		}

		// Token: 0x0601C4BF RID: 115903 RVA: 0x009A3964 File Offset: 0x009A1B64
		internal static string GetConnectionsScriptFunctionStep1(WebPart wp, GroupCompatibility sGroupCompatibility, WPCompatibility targetConnectibleWp, bool isConnected)
		{
			if (!sGroupCompatibility.HasMutipleBrowserCompatibleGroups(targetConnectibleWp))
			{
				Hashtable hashtable = sGroupCompatibility.TargetGroupsHash[targetConnectibleWp] as Hashtable;
				ArrayList arrayList = new ArrayList(hashtable.Values);
				foreach (object obj in arrayList)
				{
					GroupCompatibility groupCompatibility = (GroupCompatibility)obj;
					if (!sGroupCompatibility.IsFrontPageSupportedXForm(groupCompatibility))
					{
						GroupCompatibility groupCompatibility2 = groupCompatibility;
						if (groupCompatibility2 != null)
						{
							bool flag = groupCompatibility2.IsTransformerUINeeded(sGroupCompatibility);
							return string.Format(CultureInfo.InvariantCulture, "javascript:{0}('{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}');", new object[]
							{
								"MSOConn_CreateConnectionStep1",
								wp.ID,
								targetConnectibleWp.SourceWebPart.ID,
								SPHttpUtility.EcmaScriptStringLiteralEncode(WebPart.GetEffectiveTitleUnencoded(wp)),
								SPHttpUtility.EcmaScriptStringLiteralEncode(WebPart.GetEffectiveTitleUnencoded(targetConnectibleWp.SourceWebPart)),
								SPHttpUtility.EcmaScriptStringLiteralEncode(sGroupCompatibility.Group.InterfaceGroupName),
								isConnected.ToString(),
								flag.ToString(),
								SPHttpUtility.EcmaScriptStringLiteralEncode(groupCompatibility2.Group.InterfaceGroupName)
							});
						}
					}
				}
				return string.Empty;
			}
			return string.Format(CultureInfo.InvariantCulture, "javascript:{0}('{1}','{2}','{3}','{4}','{5}','{6}');", new object[]
			{
				"MSOConn_CreateConnectionStep1",
				wp.ID,
				targetConnectibleWp.SourceWebPart.ID,
				SPHttpUtility.EcmaScriptStringLiteralEncode(WebPart.GetEffectiveTitleUnencoded(wp)),
				SPHttpUtility.EcmaScriptStringLiteralEncode(WebPart.GetEffectiveTitleUnencoded(targetConnectibleWp.SourceWebPart)),
				SPHttpUtility.EcmaScriptStringLiteralEncode(sGroupCompatibility.Group.InterfaceGroupName),
				isConnected.ToString()
			});
		}

		// Token: 0x0601C4C0 RID: 115904 RVA: 0x009A3B38 File Offset: 0x009A1D38
		internal static string GetConnectionsScriptFunctionStep2(WebPart wp, GroupCompatibility sGroupCompatibility, WPCompatibility targetConnectibleWp)
		{
			if (!sGroupCompatibility.HasMutipleBrowserCompatibleGroups(targetConnectibleWp))
			{
				Hashtable hashtable = sGroupCompatibility.TargetGroupsHash[targetConnectibleWp] as Hashtable;
				ArrayList arrayList = new ArrayList(hashtable.Values);
				foreach (object obj in arrayList)
				{
					GroupCompatibility groupCompatibility = (GroupCompatibility)obj;
					if (!sGroupCompatibility.IsFrontPageSupportedXForm(groupCompatibility))
					{
						GroupCompatibility groupCompatibility2 = groupCompatibility;
						if (groupCompatibility2 != null)
						{
							return string.Format(CultureInfo.InvariantCulture, "{0}('{1}','{2}','{3}','{4}','{5}','{6}');", new object[]
							{
								"MSOConn_CreateConnectionStep2",
								wp.ID,
								targetConnectibleWp.SourceWebPart.ID,
								SPWebPartManager.GetDomObjectID(wp),
								SPWebPartManager.GetDomObjectID(targetConnectibleWp.SourceWebPart),
								SPHttpUtility.EcmaScriptStringLiteralEncode(sGroupCompatibility.Group.InterfaceGroupName),
								SPHttpUtility.EcmaScriptStringLiteralEncode(groupCompatibility2.Group.InterfaceGroupName)
							});
						}
					}
				}
				return string.Empty;
			}
			return string.Format(CultureInfo.InvariantCulture, "{0}('{1}','{2}','{3}','{4}','{5}');", new object[]
			{
				"MSOConn_CreateConnectionStep2",
				wp.ID,
				targetConnectibleWp.SourceWebPart.ID,
				SPWebPartManager.GetDomObjectID(wp),
				SPWebPartManager.GetDomObjectID(targetConnectibleWp.SourceWebPart),
				SPHttpUtility.EcmaScriptStringLiteralEncode(sGroupCompatibility.Group.InterfaceGroupName)
			});
		}

		// Token: 0x0601C4C1 RID: 115905 RVA: 0x009A3CCC File Offset: 0x009A1ECC
		internal static bool IsSaveButtonClicked(Page page)
		{
			return SPRequestParameterUtility.GetValue<string>(page.Request, "MSOConn_Button", SPRequestParameterSource.Form) == "save";
		}

		// Token: 0x0601C4C2 RID: 115906 RVA: 0x009A3CE9 File Offset: 0x009A1EE9
		internal static bool IsEditButtonClicked(Page page)
		{
			return SPRequestParameterUtility.GetValue<string>(page.Request, "MSOConn_Button", SPRequestParameterSource.Form) == "edit";
		}

		// Token: 0x0601C4C3 RID: 115907 RVA: 0x009A3D06 File Offset: 0x009A1F06
		internal static bool IsRemoveButtonClicked(Page page)
		{
			return SPRequestParameterUtility.GetValue<string>(page.Request, "MSOConn_Button", SPRequestParameterSource.Form) == "remove";
		}

		// Token: 0x0601C4C4 RID: 115908 RVA: 0x009A3D24 File Offset: 0x009A1F24
		internal static bool IsConnectionsButtonClicked(Page page)
		{
			string value = SPRequestParameterUtility.GetValue<string>(page.Request, "MSOConn_Button", SPRequestParameterSource.Form);
			return value == "remove" || value == "save" || value == "edit";
		}

		// Token: 0x0601C4C5 RID: 115909 RVA: 0x009A3D6C File Offset: 0x009A1F6C
		internal void ErrorConnectionsDesign(WebPart wp, string errorString, bool disableMenus)
		{
			if (!this._inWebServiceMode)
			{
				if (disableMenus)
				{
					this._manager.DisableConnectionsMenus = true;
				}
				if (wp is WebPart)
				{
					((WebPart)wp).ConnectionFailed = true;
				}
				this._manager.SetConnectErrorMessageInternal(wp, errorString);
				this._manager.ConnectionError = errorString;
				return;
			}
			throw new ConnectionValidationException(errorString);
		}

		// Token: 0x0601C4C6 RID: 115910 RVA: 0x009A3DC4 File Offset: 0x009A1FC4
		internal bool ShouldEnableWpAsSource(WebPart sourceWp)
		{
			return ((this._manager.CustomizationMode && ((WebPartZone)sourceWp.Zone).AllowCustomization) || (this._manager.PersonalizationMode && ((WebPartZone)sourceWp.Zone).AllowPersonalization)) && sourceWp.Zone != null && this._manager.GetInterfaceGroups(sourceWp) != null && !sourceWp.IsClosed && this._manager.GetPermissions(sourceWp) != Permissions.None;
		}

		// Token: 0x0601C4C7 RID: 115911 RVA: 0x009A3E44 File Offset: 0x009A2044
		private string GetConnectionXmlForFP(SPWebPartManager manager, bool crossPage, WebPart srcPart)
		{
			this._connectionRuntime.LoadConnections();
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
			xmlTextWriter.WriteStartElement("ConnectionInfo");
			foreach (object obj in this._connectionDesignerWebParts)
			{
				WebPart webPart = (WebPart)obj;
				if (this._manager.GetInterfaceGroups(webPart) != null && ((crossPage && webPart != srcPart) || !crossPage))
				{
					this.CreateConnectionXmlForFp(manager, webPart, xmlTextWriter);
				}
			}
			xmlTextWriter.WriteEndElement();
			return stringWriter.ToString();
		}

		// Token: 0x0601C4C8 RID: 115912 RVA: 0x009A3EF0 File Offset: 0x009A20F0
		internal void UpdateRunAtOptions()
		{
			foreach (object obj in this.SPPossibleConnections)
			{
				WPCompatibility wpcompatibility = (WPCompatibility)obj;
				wpcompatibility.WillRunAt = this._connectionRuntime.GetChainRunAt(wpcompatibility.SourceWebPart);
			}
		}

		// Token: 0x0601C4C9 RID: 115913 RVA: 0x009A3F5C File Offset: 0x009A215C
		private string GetCompatibilityXmlForFP(WebPart webPart)
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
			xmlTextWriter.WriteStartElement("Compatibility");
			this.UpdateRunAtOptions();
			WPCompatibility wpcompatibility = this._spPossibleConnections[webPart] as WPCompatibility;
			wpcompatibility.CreateCompatibilityXmlForFp(xmlTextWriter);
			xmlTextWriter.WriteEndElement();
			return stringWriter.ToString();
		}

		// Token: 0x0601C4CA RID: 115914 RVA: 0x009A3FB4 File Offset: 0x009A21B4
		internal string GetXmlForFp(SPWebPartManager manager, WebPart webPart, bool crossPage)
		{
			string text = "<XML id='MSOConn_Compatibility'><ConnDesign>";
			string text2 = "</ConnDesign></XML>";
			string compatibilityXmlForFP = this.GetCompatibilityXmlForFP(webPart);
			string connectionXmlForFP = this.GetConnectionXmlForFP(manager, crossPage, webPart);
			return text + connectionXmlForFP + compatibilityXmlForFP + text2;
		}

		// Token: 0x0601C4CB RID: 115915 RVA: 0x009A3FE8 File Offset: 0x009A21E8
		private void CreateConnectionXmlForFp(SPWebPartManager manager, WebPart webPart, XmlTextWriter xmlWriter)
		{
			if (manager == null)
			{
				if (this._manager != null)
				{
					manager = this._manager;
				}
				else
				{
					manager = (SPWebPartManager)WebPartManager.GetCurrentWebPartManager(webPart.Page);
				}
			}
			ArrayList interfaceGroups = manager.GetInterfaceGroups(webPart);
			if (interfaceGroups != null && interfaceGroups.Count > 0)
			{
				xmlWriter.WriteStartElement("WebPart");
				xmlWriter.WriteAttributeString("ID", webPart.ID);
				if (webPart is WebPart)
				{
					xmlWriter.WriteAttributeString("WebPartID", ((WebPart)webPart).StorageKeyAsString);
					xmlWriter.WriteAttributeString("ConnectionID", ((WebPart)webPart).ConnectionID.ToString());
				}
				xmlWriter.WriteStartElement("InterfaceGroups");
				foreach (object obj in interfaceGroups)
				{
					InterfaceGroup interfaceGroup = (InterfaceGroup)obj;
					xmlWriter.WriteStartElement("InterfaceGroup");
					xmlWriter.WriteAttributeString("GroupName", interfaceGroup.InterfaceGroupName);
					xmlWriter.WriteAttributeString("GroupMenuLabel", interfaceGroup.IGMenuLabel);
					xmlWriter.WriteAttributeString("Description", interfaceGroup.Description);
					xmlWriter.WriteAttributeString("MaxConnections", interfaceGroup.GroupMaxConnections.ToString(CultureInfo.InvariantCulture));
					xmlWriter.WriteAttributeString("RunAt", interfaceGroup.GroupRunAt.ToString());
					xmlWriter.WriteAttributeString("AllowCrossPageConnection", interfaceGroup.AllowCrossPageConnection.ToString(CultureInfo.InvariantCulture));
					xmlWriter.WriteAttributeString("ConnectionType", interfaceGroup.ConnectionType.ToString());
					xmlWriter.WriteAttributeString("IsASP", interfaceGroup.IsASP.ToString());
					xmlWriter.WriteStartElement("Interfaces");
					InterfaceProperties interfaceProperties = interfaceGroup.InterfaceProperties;
					if (interfaceProperties.BaseType != null)
					{
						xmlWriter.WriteStartElement("Interface");
						if (!this._manager.IsV2Interface(webPart, interfaceProperties.InterfaceName))
						{
							xmlWriter.WriteAttributeString("IsASP", "True");
						}
						xmlWriter.WriteAttributeString("Match", "True");
						xmlWriter.WriteAttributeString("InterfaceName", interfaceProperties.InterfaceName);
						xmlWriter.WriteAttributeString("Type", interfaceProperties.InterfaceTypeName);
						xmlWriter.WriteAttributeString("MenuLabel", interfaceProperties.MenuLabel);
						xmlWriter.WriteAttributeString("Description", interfaceProperties.Description);
						this.GetInitArgOrSchemaXml(interfaceProperties, webPart, xmlWriter);
						xmlWriter.WriteEndElement();
					}
					xmlWriter.WriteEndElement();
					xmlWriter.WriteEndElement();
				}
				xmlWriter.WriteEndElement();
				xmlWriter.WriteEndElement();
			}
		}

		// Token: 0x0601C4CC RID: 115916 RVA: 0x009A4294 File Offset: 0x009A2494
		internal void GetInitArgOrSchemaXml(InterfaceProperties interfaceProperties, WebPart webpart, StringWriter stringWriter)
		{
			if (this._manager.IsV2Interface(webpart, interfaceProperties.InterfaceName))
			{
				EventArgs initEventArgs = ((WebPart)webpart).GetInitEventArgs(interfaceProperties.InterfaceName);
				this.GetInitArgXml(initEventArgs, interfaceProperties, (WebPart)webpart, stringWriter);
				return;
			}
			this.GetSchemaXml(interfaceProperties, webpart, stringWriter);
		}

		// Token: 0x0601C4CD RID: 115917 RVA: 0x009A42E0 File Offset: 0x009A24E0
		internal void GetInitArgOrSchemaXml(InterfaceProperties interfaceProperties, WebPart webpart, XmlTextWriter xmlWriter)
		{
			if (this._manager.IsV2Interface(webpart, interfaceProperties.InterfaceName))
			{
				EventArgs initEventArgs = ((WebPart)webpart).GetInitEventArgs(interfaceProperties.InterfaceName);
				this.GetInitArgXml(initEventArgs, interfaceProperties, (WebPart)webpart, xmlWriter);
				return;
			}
			this.GetSchemaXml(interfaceProperties, webpart, xmlWriter);
		}

		// Token: 0x0601C4CE RID: 115918 RVA: 0x009A432C File Offset: 0x009A252C
		private void GetInitArgXml(EventArgs initArgs, InterfaceProperties interfaceProperties, WebPart webpart, StringWriter stringWriter)
		{
			StringWriter stringWriter2 = new StringWriter(CultureInfo.InvariantCulture);
			XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter2);
			this.GetInitArgXml(initArgs, interfaceProperties, webpart, xmlTextWriter);
			stringWriter.Write(stringWriter2.ToString());
		}

		// Token: 0x0601C4CF RID: 115919 RVA: 0x009A4364 File Offset: 0x009A2564
		private void GetInitArgXml(EventArgs initArgs, InterfaceProperties interfaceProperties, WebPart webpart, XmlTextWriter xmlWriter)
		{
			if ((!interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IV2Row)) || (interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IV2Filter)) || (!interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IV2List)) || (interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IV2ParametersIn)) || (!interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IV2ParametersOut)))
			{
				return;
			}
			xmlWriter.WriteStartElement("InitEventArgs");
			if (initArgs != null)
			{
				xmlWriter.WriteAttributeString("Type", "Server");
				if ((!(initArgs is RowProviderInitEventArgs) || !interfaceProperties.IsProvider || !(interfaceProperties.BaseType == typeof(IV2Row))) && (!(initArgs is CellConsumerInitEventArgs) || interfaceProperties.IsProvider || !(interfaceProperties.BaseType == typeof(IV2Cell))) && (!(initArgs is CellProviderInitEventArgs) || !interfaceProperties.IsProvider || !(interfaceProperties.BaseType == typeof(IV2Cell))) && (!(initArgs is FilterConsumerInitEventArgs) || interfaceProperties.IsProvider || !(interfaceProperties.BaseType == typeof(IV2Filter))) && (!(initArgs is ListProviderInitEventArgs) || !interfaceProperties.IsProvider || !(interfaceProperties.BaseType == typeof(IV2List))) && (!(initArgs is ParametersInConsumerInitEventArgs) || interfaceProperties.IsProvider || !(interfaceProperties.BaseType == typeof(IV2ParametersIn))))
				{
					if (!(initArgs is ParametersOutProviderInitEventArgs) || !interfaceProperties.IsProvider || !(interfaceProperties.BaseType == typeof(IV2ParametersOut)))
					{
						goto IL_0231;
					}
				}
				try
				{
					if (this._inWebServiceMode)
					{
						((InitEventArgs)initArgs).SerializeInitEventArgs(xmlWriter, ConnectionEncoding.ConnectionEncode);
					}
					else
					{
						((InitEventArgs)initArgs).SerializeInitEventArgs(xmlWriter, ConnectionEncoding.HtmlEncode);
					}
					goto IL_02C8;
				}
				catch (ConnectionFailedException)
				{
					throw new ConnectionValidationException(webpart, WebPartPageResource.GetString("CommunicationInitArgsLengthMisMatchError", new object[]
					{
						interfaceProperties.InterfaceName,
						WebPart.GetEffectiveTitleUnencoded(webpart)
					}), true);
				}
				IL_0231:
				throw new ConnectionValidationException(webpart, WebPartPageResource.GetString("CommunicationInitArgsMisMatchError", new object[]
				{
					WebPart.GetEffectiveTitleUnencoded(webpart),
					interfaceProperties.InterfaceName,
					initArgs.GetType()
				}), true);
			}
			if (!this._inWebServiceMode)
			{
				if (interfaceProperties.RunAtOptions == ConnectionRunAt.Server)
				{
					throw new ConnectionValidationException(webpart, WebPartPageResource.GetString("CommunicationWebPartDidNotImplementGetInitEventArgs", new object[] { WebPart.GetEffectiveTitleUnencoded(webpart) }), true);
				}
				if (interfaceProperties.RunAtOptions == ConnectionRunAt.Client)
				{
					this.GetClientInitArgXml(interfaceProperties, webpart, xmlWriter);
				}
			}
			else if (this._inWebServiceMode)
			{
				xmlWriter.WriteAttributeString("Type", "Client");
			}
			IL_02C8:
			xmlWriter.WriteEndElement();
		}

		// Token: 0x0601C4D0 RID: 115920 RVA: 0x009A4650 File Offset: 0x009A2850
		private void GetSchemaXml(InterfaceProperties interfaceProperties, WebPart webpart, StringWriter stringWriter)
		{
			StringWriter stringWriter2 = new StringWriter(CultureInfo.InvariantCulture);
			XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter2);
			this.GetSchemaXml(interfaceProperties, webpart, xmlTextWriter);
			stringWriter.Write(stringWriter2.ToString());
		}

		// Token: 0x0601C4D1 RID: 115921 RVA: 0x009A4684 File Offset: 0x009A2884
		private void GetSchemaXml(InterfaceProperties interfaceProperties, WebPart webpart, XmlTextWriter xmlWriter)
		{
			ConnectionEncoding connectionEncoding;
			if (this._inWebServiceMode)
			{
				connectionEncoding = ConnectionEncoding.ConnectionEncode;
			}
			else
			{
				connectionEncoding = ConnectionEncoding.HtmlEncode;
			}
			if (interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IWebPartRow))
			{
				object @object = ((ProviderConnectionPoint)interfaceProperties.ConnectionPoint).GetObject(webpart);
				PropertyDescriptorCollection propertyDescriptorCollection = ((IWebPartRow)@object).Schema;
				SPWebPartConnection.SerializeSchemaXml(propertyDescriptorCollection, xmlWriter, connectionEncoding);
				return;
			}
			if (!interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IWebPartParameters))
			{
				ConnectionDesigner.TempIWebPartParametersProvider tempIWebPartParametersProvider = new ConnectionDesigner.TempIWebPartParametersProvider();
				((ConsumerConnectionPoint)interfaceProperties.ConnectionPoint).SetObject(webpart, tempIWebPartParametersProvider);
				PropertyDescriptorCollection propertyDescriptorCollection = ((IWebPartParameters)tempIWebPartParametersProvider).Schema;
				SPWebPartConnection.SerializeSchemaXml(propertyDescriptorCollection, xmlWriter, connectionEncoding);
				return;
			}
			if (!interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IFilterValues))
			{
				ConnectionDesigner.ShimFilterValuesPrivider shimFilterValuesPrivider = new ConnectionDesigner.ShimFilterValuesPrivider();
				((ConsumerConnectionPoint)interfaceProperties.ConnectionPoint).SetObject(webpart, shimFilterValuesPrivider);
				SPWebPartConnection.SerializeSchemaXml(shimFilterValuesPrivider.Schema, xmlWriter, connectionEncoding);
				return;
			}
			if (interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(ITransformableFilterValues))
			{
				ITransformableFilterValues transformableFilterValues = ((ProviderConnectionPoint)interfaceProperties.ConnectionPoint).GetObject(webpart) as ITransformableFilterValues;
				FilterValuesStringPropertyDescriptor filterValuesStringPropertyDescriptor = new FilterValuesStringPropertyDescriptor(transformableFilterValues);
				PropertyDescriptorCollection propertyDescriptorCollection = new PropertyDescriptorCollection(new PropertyDescriptor[] { filterValuesStringPropertyDescriptor });
				SPWebPartConnection.SerializeSchemaXml(propertyDescriptorCollection, xmlWriter, connectionEncoding);
			}
		}

		// Token: 0x0601C4D2 RID: 115922 RVA: 0x009A47D4 File Offset: 0x009A29D4
		internal void GetClientInitArgXml(InterfaceProperties interfaceProperties, WebPart part, XmlTextWriter xmlWriter)
		{
			if (interfaceProperties.InterfaceClientReference == null || interfaceProperties.InterfaceClientReference.Length == 0)
			{
				throw new ConnectionValidationException(part, WebPartPageResource.GetString("CommunicationInitArgsAndClientSideRefNullError", new object[] { WebPart.GetEffectiveTitleUnencoded(part) }), true);
			}
			if (interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IV2Row))
			{
				xmlWriter.WriteStartElement("RowProviderInitEventArgs");
			}
			else if (!interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IV2Cell))
			{
				xmlWriter.WriteStartElement("CellConsumerInitEventArgs");
			}
			else if (interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IV2Cell))
			{
				xmlWriter.WriteStartElement("CellProviderInitEventArgs");
			}
			else if (!interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IV2Filter))
			{
				xmlWriter.WriteStartElement("FilterConsumerInitEventArgs");
			}
			else if (interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IV2List))
			{
				xmlWriter.WriteStartElement("ListProviderInitEventArgs");
			}
			else if (!interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IV2ParametersIn))
			{
				xmlWriter.WriteStartElement("ParametersInConsumerInitEventArgs");
			}
			else if (interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IV2ParametersOut))
			{
				xmlWriter.WriteStartElement("ParametersOutProviderInitEventArgs");
			}
			else
			{
				ULS.SendTraceTag(943274089U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "{0}", new object[] { "Usage: Error: Authoring WebPart Connections: unrecognized init args structure in GetInitArgXml" });
			}
			string text = ((this._manager != null) ? SPWebPartManager.ReplaceTokens(this._manager.GetHttpContext(), this._manager.Web, part, interfaceProperties.InterfaceClientReference) : interfaceProperties.InterfaceClientReference);
			if (text == null)
			{
				text = string.Empty;
			}
			xmlWriter.WriteAttributeString("cref", text);
			xmlWriter.WriteEndElement();
		}

		// Token: 0x040178CD RID: 96461
		internal const string ConnDesignerQualifier = "MSOConn_";

		// Token: 0x040178CE RID: 96462
		internal const string DesignConnectionsXmlId = "MSOConn_Connections";

		// Token: 0x040178CF RID: 96463
		internal const string SourceWpIdFieldName = "MSOConn_SWpId";

		// Token: 0x040178D0 RID: 96464
		internal const string TargetWpIdFieldName = "MSOConn_TWpId";

		// Token: 0x040178D1 RID: 96465
		internal const string SourceGroupFieldName = "MSOConn_SGroupId";

		// Token: 0x040178D2 RID: 96466
		internal const string TargetGroupFieldName = "MSOConn_TGroupId";

		// Token: 0x040178D3 RID: 96467
		internal const string XformFieldName1 = "MSOConn_XForm1";

		// Token: 0x040178D4 RID: 96468
		internal const string XformFieldName2 = "MSOConn_XForm2";

		// Token: 0x040178D5 RID: 96469
		internal const string AspXformFieldName = "MSOConn_AspXForm";

		// Token: 0x040178D6 RID: 96470
		internal const string ConnButtonFieldName = "MSOConn_Button";

		// Token: 0x040178D7 RID: 96471
		internal const string ConnectionCompatibilityXmlId = "MSOConn_Compatibility";

		// Token: 0x040178D8 RID: 96472
		internal const string CreateConnectionStep1FunctionName = "MSOConn_CreateConnectionStep1";

		// Token: 0x040178D9 RID: 96473
		internal const string ConnectionCreationStep = "MSOConn_CreationStep";

		// Token: 0x040178DA RID: 96474
		internal const string CreateConnectionStep2FunctionName = "MSOConn_CreateConnectionStep2";

		// Token: 0x040178DB RID: 96475
		internal const string GetGroupsUrlFieldName = "MSOConn_GroupUrl";

		// Token: 0x040178DC RID: 96476
		internal const string RCXformUrlFieldName = "MSOConn_RCXform";

		// Token: 0x040178DD RID: 96477
		internal const string StartUpScriptFunctionNameStep2 = "StartConnectionStep2";

		// Token: 0x040178DE RID: 96478
		internal const string RFProXformUrlFieldName = "MSOConn_RFProXform";

		// Token: 0x040178DF RID: 96479
		internal const string RFConXformUrlFieldName = "MSOConn_RFConXform";

		// Token: 0x040178E0 RID: 96480
		internal const string AspXformUrlFieldName = "MSOConn_AspXformUrl";

		// Token: 0x040178E1 RID: 96481
		private SPWebPartManager _manager;

		// Token: 0x040178E2 RID: 96482
		private ConnectionRuntime _connectionRuntime;

		// Token: 0x040178E3 RID: 96483
		private Hashtable _spPossibleConnections;

		// Token: 0x040178E4 RID: 96484
		private bool _inWebServiceMode;

		// Token: 0x040178E5 RID: 96485
		private bool _isCrossPage;

		// Token: 0x040178E6 RID: 96486
		private ArrayList _connectionDesignerWebParts;

		// Token: 0x040178E7 RID: 96487
		private Page _page;

		// Token: 0x040178E8 RID: 96488
		private WebPart _selectedSourceWebPart;

		// Token: 0x040178E9 RID: 96489
		private WebPart _selectedTargetWebPart;

		// Token: 0x040178EA RID: 96490
		private string _selectedSourceGroupName = string.Empty;

		// Token: 0x040178EB RID: 96491
		private string _selectedTargetGroupName = string.Empty;

		// Token: 0x040178EC RID: 96492
		private string _connectionStartUpScriptStep2 = string.Empty;

		// Token: 0x040178ED RID: 96493
		private bool _showConnectionDialogsOnPageLoad;

		// Token: 0x02002D95 RID: 11669
		internal class TempIWebPartParametersProvider : IWebPartParameters
		{
			// Token: 0x0601C4D3 RID: 115923 RVA: 0x009A49CD File Offset: 0x009A2BCD
			[ConnectionProvider("IWebPartParametersIn")]
			public IWebPartParameters GetConnectionInterface()
			{
				return this;
			}

			// Token: 0x17009361 RID: 37729
			// (get) Token: 0x0601C4D4 RID: 115924 RVA: 0x009A49D0 File Offset: 0x009A2BD0
			PropertyDescriptorCollection IWebPartParameters.Schema
			{
				get
				{
					return this._consumerSchema;
				}
			}

			// Token: 0x0601C4D5 RID: 115925 RVA: 0x009A49D8 File Offset: 0x009A2BD8
			void IWebPartParameters.GetParametersData(ParametersCallback callBack)
			{
			}

			// Token: 0x0601C4D6 RID: 115926 RVA: 0x009A49DA File Offset: 0x009A2BDA
			void IWebPartParameters.SetConsumerSchema(PropertyDescriptorCollection schema)
			{
				this._consumerSchema = schema;
			}

			// Token: 0x040178EE RID: 96494
			private PropertyDescriptorCollection _consumerSchema;
		}

		// Token: 0x02002D97 RID: 11671
		internal class ShimFilterValuesPrivider : IFilterValues
		{
			// Token: 0x17009364 RID: 37732
			// (get) Token: 0x0601C4DB RID: 115931 RVA: 0x009A49EB File Offset: 0x009A2BEB
			string IFilterValues.ParameterName
			{
				get
				{
					return this.ToString();
				}
			}

			// Token: 0x17009365 RID: 37733
			// (get) Token: 0x0601C4DC RID: 115932 RVA: 0x009A49F3 File Offset: 0x009A2BF3
			ReadOnlyCollection<string> IFilterValues.ParameterValues
			{
				get
				{
					return null;
				}
			}

			// Token: 0x0601C4DD RID: 115933 RVA: 0x009A49F6 File Offset: 0x009A2BF6
			void IFilterValues.SetConsumerParameters(ReadOnlyCollection<ConsumerParameter> parameters)
			{
				this.consumerParameters = parameters;
			}

			// Token: 0x17009366 RID: 37734
			// (get) Token: 0x0601C4DE RID: 115934 RVA: 0x009A49FF File Offset: 0x009A2BFF
			public PropertyDescriptorCollection Schema
			{
				get
				{
					return TransformableFilterValuesToFilterValuesTransformer.ConsumerParametersToPropDescCollection(this.consumerParameters);
				}
			}

			// Token: 0x040178EF RID: 96495
			private ReadOnlyCollection<ConsumerParameter> consumerParameters;
		}
	}
}
