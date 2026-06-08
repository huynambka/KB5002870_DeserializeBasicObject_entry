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

namespace Microsoft.SharePoint.WebPartPages.Communication;

internal sealed class ConnectionDesigner
{
	internal class TempIWebPartParametersProvider : IWebPartParameters
	{
		private PropertyDescriptorCollection _consumerSchema;

		PropertyDescriptorCollection IWebPartParameters.Schema => _consumerSchema;

		[ConnectionProvider("IWebPartParametersIn")]
		public IWebPartParameters GetConnectionInterface()
		{
			return this;
		}

		void IWebPartParameters.GetParametersData(ParametersCallback callBack)
		{
		}

		void IWebPartParameters.SetConsumerSchema(PropertyDescriptorCollection schema)
		{
			_consumerSchema = schema;
		}
	}

	internal class ShimFilterValuesPrivider : IFilterValues
	{
		private ReadOnlyCollection<ConsumerParameter> consumerParameters;

		string IFilterValues.ParameterName => ToString();

		ReadOnlyCollection<string> IFilterValues.ParameterValues => null;

		public PropertyDescriptorCollection Schema => TransformableFilterValuesToFilterValuesTransformer.ConsumerParametersToPropDescCollection(consumerParameters);

		void IFilterValues.SetConsumerParameters(ReadOnlyCollection<ConsumerParameter> parameters)
		{
			consumerParameters = parameters;
		}
	}

	internal const string ConnDesignerQualifier = "MSOConn_";

	internal const string DesignConnectionsXmlId = "MSOConn_Connections";

	internal const string SourceWpIdFieldName = "MSOConn_SWpId";

	internal const string TargetWpIdFieldName = "MSOConn_TWpId";

	internal const string SourceGroupFieldName = "MSOConn_SGroupId";

	internal const string TargetGroupFieldName = "MSOConn_TGroupId";

	internal const string XformFieldName1 = "MSOConn_XForm1";

	internal const string XformFieldName2 = "MSOConn_XForm2";

	internal const string AspXformFieldName = "MSOConn_AspXForm";

	internal const string ConnButtonFieldName = "MSOConn_Button";

	internal const string ConnectionCompatibilityXmlId = "MSOConn_Compatibility";

	internal const string CreateConnectionStep1FunctionName = "MSOConn_CreateConnectionStep1";

	internal const string ConnectionCreationStep = "MSOConn_CreationStep";

	internal const string CreateConnectionStep2FunctionName = "MSOConn_CreateConnectionStep2";

	internal const string GetGroupsUrlFieldName = "MSOConn_GroupUrl";

	internal const string RCXformUrlFieldName = "MSOConn_RCXform";

	internal const string StartUpScriptFunctionNameStep2 = "StartConnectionStep2";

	internal const string RFProXformUrlFieldName = "MSOConn_RFProXform";

	internal const string RFConXformUrlFieldName = "MSOConn_RFConXform";

	internal const string AspXformUrlFieldName = "MSOConn_AspXformUrl";

	private SPWebPartManager _manager;

	private ConnectionRuntime _connectionRuntime;

	private Hashtable _spPossibleConnections;

	private bool _inWebServiceMode;

	private bool _isCrossPage;

	private ArrayList _connectionDesignerWebParts;

	private Page _page;

	private System.Web.UI.WebControls.WebParts.WebPart _selectedSourceWebPart;

	private System.Web.UI.WebControls.WebParts.WebPart _selectedTargetWebPart;

	private string _selectedSourceGroupName = string.Empty;

	private string _selectedTargetGroupName = string.Empty;

	private string _connectionStartUpScriptStep2 = string.Empty;

	private bool _showConnectionDialogsOnPageLoad;

	internal ArrayList SPPossibleConnections
	{
		get
		{
			if (_spPossibleConnections == null)
			{
				ULS.SendTraceTag(943273848u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "{0}", "Usage: Error: Authoring WebPart Connections: _spPossibleConnections == null in get_SPPossiblyConnections");
				return null;
			}
			return new ArrayList(_spPossibleConnections.Values);
		}
	}

	internal Hashtable SPConnectionsHash
	{
		get
		{
			if (_spPossibleConnections == null)
			{
				ULS.SendTraceTag(943273850u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "{0}", "Usage: Error: Authoring WebPart Connections: _spPossibleConnections == null in get_SPConnectionsHash");
				return null;
			}
			return _spPossibleConnections;
		}
	}

	internal bool InWebServiceMode => _inWebServiceMode;

	internal bool IsCrossPage => _isCrossPage;

	internal ArrayList ConnectionDesignerWebParts => _connectionDesignerWebParts;

	internal System.Web.UI.WebControls.WebParts.WebPart SelectedSourceWebPart
	{
		get
		{
			if (_selectedSourceWebPart == null && !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(_page.Request, "MSOConn_SWpId", SPRequestParameterSource.Form)))
			{
				_selectedSourceWebPart = _manager.FindWebPartByID(SPRequestParameterUtility.GetValue<string>(_page.Request, "MSOConn_SWpId", SPRequestParameterSource.Form));
			}
			return _selectedSourceWebPart;
		}
	}

	internal System.Web.UI.WebControls.WebParts.WebPart SelectedTargetWebPart
	{
		get
		{
			if (_selectedTargetWebPart == null && !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(_page.Request, "MSOConn_TWpId", SPRequestParameterSource.Form)))
			{
				_selectedTargetWebPart = _manager.FindWebPartByID(SPRequestParameterUtility.GetValue<string>(_page.Request, "MSOConn_TWpId", SPRequestParameterSource.Form));
			}
			return _selectedTargetWebPart;
		}
	}

	internal string SelectedSourceGroupName
	{
		get
		{
			if (_selectedSourceGroupName.Length == 0 && !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(_page.Request, "MSOConn_SGroupId", SPRequestParameterSource.Form)))
			{
				_selectedSourceGroupName = SPHttpUtility.HtmlDecode(SPRequestParameterUtility.GetValue<string>(_page.Request, "MSOConn_SGroupId", SPRequestParameterSource.Form));
			}
			return _selectedSourceGroupName;
		}
	}

	internal string SelectedTargetGroupName
	{
		get
		{
			if (_selectedTargetGroupName.Length == 0 && !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(_page.Request, "MSOConn_TGroupId", SPRequestParameterSource.Form)))
			{
				_selectedTargetGroupName = SPHttpUtility.HtmlDecode(SPRequestParameterUtility.GetValue<string>(_page.Request, "MSOConn_TGroupId", SPRequestParameterSource.Form));
			}
			return _selectedTargetGroupName;
		}
	}

	internal string ConnectionStartUpScriptStep2
	{
		get
		{
			return _connectionStartUpScriptStep2;
		}
		set
		{
			_connectionStartUpScriptStep2 = value;
		}
	}

	internal bool ShowConnectionDialogsOnPageLoad
	{
		get
		{
			return _showConnectionDialogsOnPageLoad;
		}
		set
		{
			_showConnectionDialogsOnPageLoad = value;
		}
	}

	internal ConnectionDesigner(SPWebPartManager manager, ConnectionRuntime connectionRuntime)
	{
		_connectionRuntime = connectionRuntime;
		_spPossibleConnections = new Hashtable();
		_manager = manager;
		_connectionDesignerWebParts = new ArrayList();
		foreach (System.Web.UI.WebControls.WebParts.WebPart connectionWebPart in _manager.ConnectionWebParts)
		{
			if (connectionWebPart.AllowConnect)
			{
				_connectionDesignerWebParts.Add(connectionWebPart);
			}
		}
		_page = _manager.Page;
	}

	internal ConnectionDesigner(ConnectionRuntime connectionRuntime, SPWebPartManager manager, ArrayList webparts, bool inWebServiceMode, bool isCrossPage)
	{
		_connectionRuntime = connectionRuntime;
		_spPossibleConnections = new Hashtable();
		_manager = manager;
		_inWebServiceMode = inWebServiceMode;
		_isCrossPage = isCrossPage;
		_connectionDesignerWebParts = new ArrayList();
		foreach (System.Web.UI.WebControls.WebParts.WebPart webpart in webparts)
		{
			if (webpart.AllowConnect)
			{
				_connectionDesignerWebParts.Add(webpart);
			}
		}
		_spPossibleConnections = new Hashtable();
	}

	internal void CalculateCompatibilities(System.Web.UI.WebControls.WebParts.WebPart srcPart)
	{
		if (_manager != null && _manager.GetInterfaceGroups(srcPart) != null && !srcPart.IsClosed && ((!_inWebServiceMode && (_manager.GetPermissions(srcPart) != Permissions.None || srcPart.Zone == null)) || _inWebServiceMode))
		{
			WPCompatibility wPCompatibility = null;
			if (!_spPossibleConnections.Contains(srcPart))
			{
				wPCompatibility = new WPCompatibility(srcPart, this, _manager, _connectionRuntime);
				_spPossibleConnections.Add(srcPart, wPCompatibility);
			}
			else
			{
				wPCompatibility = _spPossibleConnections[srcPart] as WPCompatibility;
			}
			wPCompatibility.DetermineGroupCompatibilities();
		}
	}

	internal void PersistChangedConnections()
	{
		if (!_inWebServiceMode && IsConnectionsButtonClicked(_page))
		{
			new PersistConnection(this, _manager);
		}
	}

	internal void DetermineWpCompatibilities()
	{
		foreach (System.Web.UI.WebControls.WebParts.WebPart connectionDesignerWebPart in _connectionDesignerWebParts)
		{
			CalculateCompatibilities(connectionDesignerWebPart);
		}
		RemoveCyclesIfAny();
	}

	internal void RemoveCyclesIfAny()
	{
		ConnectionCycleDetection connectionCycleDetection = new ConnectionCycleDetection(this);
		if (_spPossibleConnections.Count > 1)
		{
			connectionCycleDetection.RemoveCyclesIfAny();
		}
	}

	internal void DetermineWpCompatibilities(System.Web.UI.WebControls.WebParts.WebPart srcPart)
	{
		if (srcPart.IsClosed || _manager.GetInterfaceGroups(srcPart) == null)
		{
			throw new ConnectionValidationException(WebPartPageResource.GetString("CommunicationNoInterfacesSupported", WebPart.GetEffectiveTitleUnencoded(srcPart)));
		}
		foreach (System.Web.UI.WebControls.WebParts.WebPart connectionDesignerWebPart in _connectionDesignerWebParts)
		{
			CalculateCompatibilities(connectionDesignerWebPart);
		}
	}

	private string GetCompatibilityXml()
	{
		_ = string.Empty;
		string text = null;
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		string text2 = "<XML id='MSOConn_Compatibility'>";
		string text3 = "</XML>";
		stringWriter.Write("<ConnDesign>");
		foreach (WPCompatibility sPPossibleConnection in SPPossibleConnections)
		{
			if (SelectedSourceWebPart == sPPossibleConnection.SourceWebPart && ShouldEnableWpAsSource(sPPossibleConnection.SourceWebPart))
			{
				sPPossibleConnection.CreateCompatibilityXml(stringWriter, SelectedSourceGroupName, SelectedTargetWebPart, SelectedTargetGroupName);
			}
		}
		stringWriter.Write("</ConnDesign>");
		return text2 + stringWriter.ToString() + text3;
	}

	internal void RegisterScriptAndFormFields()
	{
		if (SPPossibleConnections.Count != 0)
		{
			UpdateRunAtOptions();
			if (SelectedSourceWebPart != null && SelectedTargetWebPart != null && SelectedSourceGroupName.Length != 0 && _showConnectionDialogsOnPageLoad)
			{
				_manager.AddTextBlock(GetCompatibilityXml());
				SPPageContentManager.RegisterStartupScript(_page, typeof(ConnectionDesigner), "MSOConn_step2startup_script", "AddEvtHandler(window, 'onload', StartConnectionStep2);");
				ScriptBuilder scriptBuilder = new ScriptBuilder(includeScriptTags: false);
				ScriptBuilder.ScriptFunction scriptFunction = scriptBuilder.AddFunction("StartConnectionStep2");
				scriptFunction.AddStatement(ConnectionStartUpScriptStep2);
				SPPageContentManager.RegisterClientScriptBlock(_page, typeof(ConnectionDesigner), "ConnectionCreationStep2Script", scriptBuilder.ScriptText);
				SPPageContentManager.RegisterClientScriptBlock(_page, typeof(ConnectionDesigner), "ConnectionCursorWait", "document.body.style.cursor = 'wait';");
				SPPageContentManager.RegisterHiddenField(_page, "MSOConn_GroupUrl", SPHttpUtility.NoEncode(SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("conngps.aspx"), allowHashParameter: true)));
				SPPageContentManager.RegisterHiddenField(_page, "MSOConn_RCXform", SPHttpUtility.NoEncode(SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("rcxform.aspx"), allowHashParameter: true)));
				SPPageContentManager.RegisterHiddenField(_page, "MSOConn_RFProXform", SPHttpUtility.NoEncode(SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("rfpxform.aspx"), allowHashParameter: true)));
				SPPageContentManager.RegisterHiddenField(_page, "MSOConn_RFConXform", SPHttpUtility.NoEncode(SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("rfcxform.aspx"), allowHashParameter: true)));
				SPPageContentManager.RegisterHiddenField(_page, "MSOConn_AspXformUrl", SPHttpUtility.NoEncode(SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("AspXform.aspx"), allowHashParameter: true)));
			}
			SPPageContentManager.RegisterHiddenField(_page, "MSOConn_SWpId", string.Empty);
			SPPageContentManager.RegisterHiddenField(_page, "MSOConn_TWpId", string.Empty);
			SPPageContentManager.RegisterHiddenField(_page, "MSOConn_SGroupId", string.Empty);
			SPPageContentManager.RegisterHiddenField(_page, "MSOConn_TGroupId", string.Empty);
			SPPageContentManager.RegisterHiddenField(_page, "MSOConn_XForm1", string.Empty);
			SPPageContentManager.RegisterHiddenField(_page, "MSOConn_XForm2", string.Empty);
			SPPageContentManager.RegisterHiddenField(_page, "MSOConn_AspXForm", string.Empty);
			SPPageContentManager.RegisterHiddenField(_page, "MSOConn_CreationStep", "0");
			SPPageContentManager.RegisterHiddenField(_page, "MSOConn_Button", "none");
		}
	}

	internal WPCompatibility GetCompatibilityForWp(System.Web.UI.WebControls.WebParts.WebPart wp)
	{
		return _spPossibleConnections[wp] as WPCompatibility;
	}

	internal static string GetConnectionsScriptFunctionStep1(System.Web.UI.WebControls.WebParts.WebPart wp, GroupCompatibility sGroupCompatibility, WPCompatibility targetConnectibleWp, bool isConnected)
	{
		if (!sGroupCompatibility.HasMutipleBrowserCompatibleGroups(targetConnectibleWp))
		{
			Hashtable hashtable = sGroupCompatibility.TargetGroupsHash[targetConnectibleWp] as Hashtable;
			ArrayList arrayList = new ArrayList(hashtable.Values);
			GroupCompatibility groupCompatibility = null;
			foreach (GroupCompatibility item in arrayList)
			{
				if (!sGroupCompatibility.IsFrontPageSupportedXForm(item))
				{
					groupCompatibility = item;
					if (groupCompatibility != null)
					{
						bool flag = groupCompatibility.IsTransformerUINeeded(sGroupCompatibility);
						return string.Format(CultureInfo.InvariantCulture, "javascript:{0}('{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}');", "MSOConn_CreateConnectionStep1", wp.ID, targetConnectibleWp.SourceWebPart.ID, SPHttpUtility.EcmaScriptStringLiteralEncode(WebPart.GetEffectiveTitleUnencoded(wp)), SPHttpUtility.EcmaScriptStringLiteralEncode(WebPart.GetEffectiveTitleUnencoded(targetConnectibleWp.SourceWebPart)), SPHttpUtility.EcmaScriptStringLiteralEncode(sGroupCompatibility.Group.InterfaceGroupName), isConnected.ToString(), flag.ToString(), SPHttpUtility.EcmaScriptStringLiteralEncode(groupCompatibility.Group.InterfaceGroupName));
					}
				}
			}
			return string.Empty;
		}
		return string.Format(CultureInfo.InvariantCulture, "javascript:{0}('{1}','{2}','{3}','{4}','{5}','{6}');", "MSOConn_CreateConnectionStep1", wp.ID, targetConnectibleWp.SourceWebPart.ID, SPHttpUtility.EcmaScriptStringLiteralEncode(WebPart.GetEffectiveTitleUnencoded(wp)), SPHttpUtility.EcmaScriptStringLiteralEncode(WebPart.GetEffectiveTitleUnencoded(targetConnectibleWp.SourceWebPart)), SPHttpUtility.EcmaScriptStringLiteralEncode(sGroupCompatibility.Group.InterfaceGroupName), isConnected.ToString());
	}

	internal static string GetConnectionsScriptFunctionStep2(System.Web.UI.WebControls.WebParts.WebPart wp, GroupCompatibility sGroupCompatibility, WPCompatibility targetConnectibleWp)
	{
		if (!sGroupCompatibility.HasMutipleBrowserCompatibleGroups(targetConnectibleWp))
		{
			Hashtable hashtable = sGroupCompatibility.TargetGroupsHash[targetConnectibleWp] as Hashtable;
			ArrayList arrayList = new ArrayList(hashtable.Values);
			GroupCompatibility groupCompatibility = null;
			foreach (GroupCompatibility item in arrayList)
			{
				if (!sGroupCompatibility.IsFrontPageSupportedXForm(item))
				{
					groupCompatibility = item;
					if (groupCompatibility != null)
					{
						return string.Format(CultureInfo.InvariantCulture, "{0}('{1}','{2}','{3}','{4}','{5}','{6}');", "MSOConn_CreateConnectionStep2", wp.ID, targetConnectibleWp.SourceWebPart.ID, SPWebPartManager.GetDomObjectID(wp), SPWebPartManager.GetDomObjectID(targetConnectibleWp.SourceWebPart), SPHttpUtility.EcmaScriptStringLiteralEncode(sGroupCompatibility.Group.InterfaceGroupName), SPHttpUtility.EcmaScriptStringLiteralEncode(groupCompatibility.Group.InterfaceGroupName));
					}
				}
			}
			return string.Empty;
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}('{1}','{2}','{3}','{4}','{5}');", "MSOConn_CreateConnectionStep2", wp.ID, targetConnectibleWp.SourceWebPart.ID, SPWebPartManager.GetDomObjectID(wp), SPWebPartManager.GetDomObjectID(targetConnectibleWp.SourceWebPart), SPHttpUtility.EcmaScriptStringLiteralEncode(sGroupCompatibility.Group.InterfaceGroupName));
	}

	internal static bool IsSaveButtonClicked(Page page)
	{
		return SPRequestParameterUtility.GetValue<string>(page.Request, "MSOConn_Button", SPRequestParameterSource.Form) == "save";
	}

	internal static bool IsEditButtonClicked(Page page)
	{
		return SPRequestParameterUtility.GetValue<string>(page.Request, "MSOConn_Button", SPRequestParameterSource.Form) == "edit";
	}

	internal static bool IsRemoveButtonClicked(Page page)
	{
		return SPRequestParameterUtility.GetValue<string>(page.Request, "MSOConn_Button", SPRequestParameterSource.Form) == "remove";
	}

	internal static bool IsConnectionsButtonClicked(Page page)
	{
		string value = SPRequestParameterUtility.GetValue<string>(page.Request, "MSOConn_Button", SPRequestParameterSource.Form);
		if (!(value == "remove") && !(value == "save"))
		{
			return value == "edit";
		}
		return true;
	}

	internal void ErrorConnectionsDesign(System.Web.UI.WebControls.WebParts.WebPart wp, string errorString, bool disableMenus)
	{
		if (!_inWebServiceMode)
		{
			if (disableMenus)
			{
				_manager.DisableConnectionsMenus = true;
			}
			if (wp is WebPart)
			{
				((WebPart)wp).ConnectionFailed = true;
			}
			_manager.SetConnectErrorMessageInternal(wp, errorString);
			_manager.ConnectionError = errorString;
			return;
		}
		throw new ConnectionValidationException(errorString);
	}

	internal bool ShouldEnableWpAsSource(System.Web.UI.WebControls.WebParts.WebPart sourceWp)
	{
		if (((_manager.CustomizationMode && ((WebPartZone)sourceWp.Zone).AllowCustomization) || (_manager.PersonalizationMode && ((WebPartZone)sourceWp.Zone).AllowPersonalization)) && sourceWp.Zone != null && _manager.GetInterfaceGroups(sourceWp) != null && !sourceWp.IsClosed)
		{
			return _manager.GetPermissions(sourceWp) != Permissions.None;
		}
		return false;
	}

	private string GetConnectionXmlForFP(SPWebPartManager manager, bool crossPage, System.Web.UI.WebControls.WebParts.WebPart srcPart)
	{
		_connectionRuntime.LoadConnections();
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
		xmlTextWriter.WriteStartElement("ConnectionInfo");
		foreach (System.Web.UI.WebControls.WebParts.WebPart connectionDesignerWebPart in _connectionDesignerWebParts)
		{
			if (_manager.GetInterfaceGroups(connectionDesignerWebPart) != null && ((crossPage && connectionDesignerWebPart != srcPart) || !crossPage))
			{
				CreateConnectionXmlForFp(manager, connectionDesignerWebPart, xmlTextWriter);
			}
		}
		xmlTextWriter.WriteEndElement();
		return stringWriter.ToString();
	}

	internal void UpdateRunAtOptions()
	{
		foreach (WPCompatibility sPPossibleConnection in SPPossibleConnections)
		{
			sPPossibleConnection.WillRunAt = _connectionRuntime.GetChainRunAt(sPPossibleConnection.SourceWebPart);
		}
	}

	private string GetCompatibilityXmlForFP(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
		xmlTextWriter.WriteStartElement("Compatibility");
		UpdateRunAtOptions();
		WPCompatibility wPCompatibility = _spPossibleConnections[webPart] as WPCompatibility;
		wPCompatibility.CreateCompatibilityXmlForFp(xmlTextWriter);
		xmlTextWriter.WriteEndElement();
		return stringWriter.ToString();
	}

	internal string GetXmlForFp(SPWebPartManager manager, System.Web.UI.WebControls.WebParts.WebPart webPart, bool crossPage)
	{
		string text = "<XML id='MSOConn_Compatibility'><ConnDesign>";
		string text2 = "</ConnDesign></XML>";
		string compatibilityXmlForFP = GetCompatibilityXmlForFP(webPart);
		string connectionXmlForFP = GetConnectionXmlForFP(manager, crossPage, webPart);
		return text + connectionXmlForFP + compatibilityXmlForFP + text2;
	}

	private void CreateConnectionXmlForFp(SPWebPartManager manager, System.Web.UI.WebControls.WebParts.WebPart webPart, XmlTextWriter xmlWriter)
	{
		if (manager == null)
		{
			manager = ((_manager == null) ? ((SPWebPartManager)WebPartManager.GetCurrentWebPartManager(webPart.Page)) : _manager);
		}
		ArrayList interfaceGroups = manager.GetInterfaceGroups(webPart);
		if (interfaceGroups == null || interfaceGroups.Count <= 0)
		{
			return;
		}
		xmlWriter.WriteStartElement("WebPart");
		xmlWriter.WriteAttributeString("ID", webPart.ID);
		if (webPart is WebPart)
		{
			xmlWriter.WriteAttributeString("WebPartID", ((WebPart)webPart).StorageKeyAsString);
			xmlWriter.WriteAttributeString("ConnectionID", ((WebPart)webPart).ConnectionID.ToString());
		}
		xmlWriter.WriteStartElement("InterfaceGroups");
		foreach (InterfaceGroup item in interfaceGroups)
		{
			xmlWriter.WriteStartElement("InterfaceGroup");
			xmlWriter.WriteAttributeString("GroupName", item.InterfaceGroupName);
			xmlWriter.WriteAttributeString("GroupMenuLabel", item.IGMenuLabel);
			xmlWriter.WriteAttributeString("Description", item.Description);
			xmlWriter.WriteAttributeString("MaxConnections", item.GroupMaxConnections.ToString(CultureInfo.InvariantCulture));
			xmlWriter.WriteAttributeString("RunAt", item.GroupRunAt.ToString());
			xmlWriter.WriteAttributeString("AllowCrossPageConnection", item.AllowCrossPageConnection.ToString(CultureInfo.InvariantCulture));
			xmlWriter.WriteAttributeString("ConnectionType", item.ConnectionType.ToString());
			xmlWriter.WriteAttributeString("IsASP", item.IsASP.ToString());
			xmlWriter.WriteStartElement("Interfaces");
			InterfaceProperties interfaceProperties = item.InterfaceProperties;
			if (interfaceProperties.BaseType != null)
			{
				xmlWriter.WriteStartElement("Interface");
				if (!_manager.IsV2Interface(webPart, interfaceProperties.InterfaceName))
				{
					xmlWriter.WriteAttributeString("IsASP", "True");
				}
				xmlWriter.WriteAttributeString("Match", "True");
				xmlWriter.WriteAttributeString("InterfaceName", interfaceProperties.InterfaceName);
				xmlWriter.WriteAttributeString("Type", interfaceProperties.InterfaceTypeName);
				xmlWriter.WriteAttributeString("MenuLabel", interfaceProperties.MenuLabel);
				xmlWriter.WriteAttributeString("Description", interfaceProperties.Description);
				GetInitArgOrSchemaXml(interfaceProperties, webPart, xmlWriter);
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
		}
		xmlWriter.WriteEndElement();
		xmlWriter.WriteEndElement();
	}

	internal void GetInitArgOrSchemaXml(InterfaceProperties interfaceProperties, System.Web.UI.WebControls.WebParts.WebPart webpart, StringWriter stringWriter)
	{
		if (_manager.IsV2Interface(webpart, interfaceProperties.InterfaceName))
		{
			EventArgs initEventArgs = ((WebPart)webpart).GetInitEventArgs(interfaceProperties.InterfaceName);
			GetInitArgXml(initEventArgs, interfaceProperties, (WebPart)webpart, stringWriter);
		}
		else
		{
			GetSchemaXml(interfaceProperties, webpart, stringWriter);
		}
	}

	internal void GetInitArgOrSchemaXml(InterfaceProperties interfaceProperties, System.Web.UI.WebControls.WebParts.WebPart webpart, XmlTextWriter xmlWriter)
	{
		if (_manager.IsV2Interface(webpart, interfaceProperties.InterfaceName))
		{
			EventArgs initEventArgs = ((WebPart)webpart).GetInitEventArgs(interfaceProperties.InterfaceName);
			GetInitArgXml(initEventArgs, interfaceProperties, (WebPart)webpart, xmlWriter);
		}
		else
		{
			GetSchemaXml(interfaceProperties, webpart, xmlWriter);
		}
	}

	private void GetInitArgXml(EventArgs initArgs, InterfaceProperties interfaceProperties, System.Web.UI.WebControls.WebParts.WebPart webpart, StringWriter stringWriter)
	{
		StringWriter stringWriter2 = new StringWriter(CultureInfo.InvariantCulture);
		XmlTextWriter xmlWriter = new XmlTextWriter(stringWriter2);
		GetInitArgXml(initArgs, interfaceProperties, webpart, xmlWriter);
		stringWriter.Write(stringWriter2.ToString());
	}

	private void GetInitArgXml(EventArgs initArgs, InterfaceProperties interfaceProperties, System.Web.UI.WebControls.WebParts.WebPart webpart, XmlTextWriter xmlWriter)
	{
		if ((!interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IV2Row)) || (interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IV2Filter)) || (!interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IV2List)) || (interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IV2ParametersIn)) || (!interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IV2ParametersOut)))
		{
			return;
		}
		xmlWriter.WriteStartElement("InitEventArgs");
		if (initArgs != null)
		{
			xmlWriter.WriteAttributeString("Type", "Server");
			if ((!(initArgs is RowProviderInitEventArgs) || !interfaceProperties.IsProvider || !(interfaceProperties.BaseType == typeof(IV2Row))) && (!(initArgs is CellConsumerInitEventArgs) || interfaceProperties.IsProvider || !(interfaceProperties.BaseType == typeof(IV2Cell))) && (!(initArgs is CellProviderInitEventArgs) || !interfaceProperties.IsProvider || !(interfaceProperties.BaseType == typeof(IV2Cell))) && (!(initArgs is FilterConsumerInitEventArgs) || interfaceProperties.IsProvider || !(interfaceProperties.BaseType == typeof(IV2Filter))) && (!(initArgs is ListProviderInitEventArgs) || !interfaceProperties.IsProvider || !(interfaceProperties.BaseType == typeof(IV2List))) && (!(initArgs is ParametersInConsumerInitEventArgs) || interfaceProperties.IsProvider || !(interfaceProperties.BaseType == typeof(IV2ParametersIn))) && (!(initArgs is ParametersOutProviderInitEventArgs) || !interfaceProperties.IsProvider || !(interfaceProperties.BaseType == typeof(IV2ParametersOut))))
			{
				throw new ConnectionValidationException(webpart, WebPartPageResource.GetString("CommunicationInitArgsMisMatchError", WebPart.GetEffectiveTitleUnencoded(webpart), interfaceProperties.InterfaceName, initArgs.GetType()), disableMenus: true);
			}
			try
			{
				if (_inWebServiceMode)
				{
					((InitEventArgs)initArgs).SerializeInitEventArgs(xmlWriter, ConnectionEncoding.ConnectionEncode);
				}
				else
				{
					((InitEventArgs)initArgs).SerializeInitEventArgs(xmlWriter, ConnectionEncoding.HtmlEncode);
				}
			}
			catch (ConnectionFailedException)
			{
				throw new ConnectionValidationException(webpart, WebPartPageResource.GetString("CommunicationInitArgsLengthMisMatchError", interfaceProperties.InterfaceName, WebPart.GetEffectiveTitleUnencoded(webpart)), disableMenus: true);
			}
		}
		else if (!_inWebServiceMode)
		{
			if (interfaceProperties.RunAtOptions == ConnectionRunAt.Server)
			{
				throw new ConnectionValidationException(webpart, WebPartPageResource.GetString("CommunicationWebPartDidNotImplementGetInitEventArgs", WebPart.GetEffectiveTitleUnencoded(webpart)), disableMenus: true);
			}
			if (interfaceProperties.RunAtOptions == ConnectionRunAt.Client)
			{
				GetClientInitArgXml(interfaceProperties, webpart, xmlWriter);
			}
		}
		else if (_inWebServiceMode)
		{
			xmlWriter.WriteAttributeString("Type", "Client");
		}
		xmlWriter.WriteEndElement();
	}

	private void GetSchemaXml(InterfaceProperties interfaceProperties, System.Web.UI.WebControls.WebParts.WebPart webpart, StringWriter stringWriter)
	{
		StringWriter stringWriter2 = new StringWriter(CultureInfo.InvariantCulture);
		XmlTextWriter xmlWriter = new XmlTextWriter(stringWriter2);
		GetSchemaXml(interfaceProperties, webpart, xmlWriter);
		stringWriter.Write(stringWriter2.ToString());
	}

	private void GetSchemaXml(InterfaceProperties interfaceProperties, System.Web.UI.WebControls.WebParts.WebPart webpart, XmlTextWriter xmlWriter)
	{
		ConnectionEncoding encoding = (_inWebServiceMode ? ConnectionEncoding.ConnectionEncode : ConnectionEncoding.HtmlEncode);
		if (interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IWebPartRow))
		{
			object obj = ((ProviderConnectionPoint)interfaceProperties.ConnectionPoint).GetObject(webpart);
			PropertyDescriptorCollection schema = ((IWebPartRow)obj).Schema;
			SPWebPartConnection.SerializeSchemaXml(schema, xmlWriter, encoding);
		}
		else if (!interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IWebPartParameters))
		{
			TempIWebPartParametersProvider tempIWebPartParametersProvider = new TempIWebPartParametersProvider();
			((ConsumerConnectionPoint)interfaceProperties.ConnectionPoint).SetObject(webpart, tempIWebPartParametersProvider);
			PropertyDescriptorCollection schema = ((IWebPartParameters)tempIWebPartParametersProvider).Schema;
			SPWebPartConnection.SerializeSchemaXml(schema, xmlWriter, encoding);
		}
		else if (!interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IFilterValues))
		{
			ShimFilterValuesPrivider shimFilterValuesPrivider = new ShimFilterValuesPrivider();
			((ConsumerConnectionPoint)interfaceProperties.ConnectionPoint).SetObject(webpart, shimFilterValuesPrivider);
			SPWebPartConnection.SerializeSchemaXml(shimFilterValuesPrivider.Schema, xmlWriter, encoding);
		}
		else if (interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(ITransformableFilterValues))
		{
			ITransformableFilterValues provider = ((ProviderConnectionPoint)interfaceProperties.ConnectionPoint).GetObject(webpart) as ITransformableFilterValues;
			FilterValuesStringPropertyDescriptor filterValuesStringPropertyDescriptor = new FilterValuesStringPropertyDescriptor(provider);
			PropertyDescriptorCollection schema = new PropertyDescriptorCollection(new PropertyDescriptor[1] { filterValuesStringPropertyDescriptor });
			SPWebPartConnection.SerializeSchemaXml(schema, xmlWriter, encoding);
		}
	}

	internal void GetClientInitArgXml(InterfaceProperties interfaceProperties, System.Web.UI.WebControls.WebParts.WebPart part, XmlTextWriter xmlWriter)
	{
		if (interfaceProperties.InterfaceClientReference == null || interfaceProperties.InterfaceClientReference.Length == 0)
		{
			throw new ConnectionValidationException(part, WebPartPageResource.GetString("CommunicationInitArgsAndClientSideRefNullError", WebPart.GetEffectiveTitleUnencoded(part)), disableMenus: true);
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
			ULS.SendTraceTag(943274089u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "{0}", "Usage: Error: Authoring WebPart Connections: unrecognized init args structure in GetInitArgXml");
		}
		string text = ((_manager != null) ? SPWebPartManager.ReplaceTokens(_manager.GetHttpContext(), _manager.Web, part, interfaceProperties.InterfaceClientReference) : interfaceProperties.InterfaceClientReference);
		if (text == null)
		{
			text = string.Empty;
		}
		xmlWriter.WriteAttributeString("cref", text);
		xmlWriter.WriteEndElement();
	}
}
