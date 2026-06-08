using System;
using System.Collections;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages.Communication;

internal sealed class PersistConnection
{
	private SPWebPartManager _manager;

	private System.Web.UI.WebControls.WebParts.WebPart _sourceWebPart;

	private System.Web.UI.WebControls.WebParts.WebPart _targetWebPart;

	private string _sourceGroupName;

	private string _targetGroupName;

	private GroupCompatibility _targetGroupCompatibility;

	private GroupCompatibility _sourceGroupCompatibility;

	private WPCompatibility _sCompatibility;

	private WPCompatibility _tCompatibility;

	private ConnectionDesigner _designer;

	private bool _malFormedConnection = true;

	private bool _sourceWPConnectionsModified;

	private bool _targetWPConnectionsModified;

	private bool _isSourceConsumer;

	public PersistConnection(ConnectionDesigner designer, SPWebPartManager manager)
	{
		_designer = designer;
		_manager = manager;
		Page page = _manager.Page;
		if (_designer.SelectedSourceWebPart == null || _designer.SelectedTargetWebPart == null || _designer.SelectedSourceGroupName.Length == 0)
		{
			return;
		}
		_ = string.Empty;
		_sourceWebPart = _designer.SelectedSourceWebPart;
		_targetWebPart = _designer.SelectedTargetWebPart;
		_sourceGroupName = _designer.SelectedSourceGroupName;
		_targetGroupName = _designer.SelectedTargetGroupName;
		if (_designer.SPConnectionsHash[_sourceWebPart] != null && _designer.SPConnectionsHash[_targetWebPart] != null)
		{
			_sCompatibility = _designer.SPConnectionsHash[_sourceWebPart] as WPCompatibility;
			_tCompatibility = _designer.SPConnectionsHash[_targetWebPart] as WPCompatibility;
			if (_sCompatibility.CompatibleGroupHash.Contains(_sourceGroupName))
			{
				_sourceGroupCompatibility = _sCompatibility.CompatibleGroupHash[_sourceGroupName] as GroupCompatibility;
				if (_sourceGroupCompatibility.TargetGroupsHash.ContainsKey(_tCompatibility))
				{
					bool flag = SPRequestParameterUtility.GetValue<string>(page.Request, "MSOConn_CreationStep", SPRequestParameterSource.Form) == "1";
					if (_sourceGroupCompatibility.HasMutipleBrowserCompatibleGroups(_tCompatibility) && flag)
					{
						_designer.ShowConnectionDialogsOnPageLoad = true;
						return;
					}
					if ((_sourceGroupCompatibility.TargetGroupsHash[_tCompatibility] as Hashtable).Contains(_targetGroupName))
					{
						_targetGroupCompatibility = (_sourceGroupCompatibility.TargetGroupsHash[_tCompatibility] as Hashtable)[_targetGroupName] as GroupCompatibility;
						if (_sourceGroupCompatibility.IsTransformerUINeeded(_targetGroupCompatibility) && flag)
						{
							_designer.ShowConnectionDialogsOnPageLoad = true;
							return;
						}
						string txType = ((MatchedInterface)_sourceGroupCompatibility.MatchingInterfacesHash[_targetGroupCompatibility]).TxType;
						string value = SPRequestParameterUtility.GetValue<string>(page.Request, "MSOConn_AspXForm", SPRequestParameterSource.Form);
						if (!string.IsNullOrEmpty(value))
						{
							value = SPHttpUtility.HtmlDecode(value);
						}
						else
						{
							value = Connection.Encode(SPHttpUtility.HtmlDecode(SPRequestParameterUtility.GetValue<string>(page.Request, "MSOConn_XForm1", SPRequestParameterSource.Form)), ConnectionEncoding.XFormEncode);
							if ((_sourceGroupCompatibility.MatchingInterfacesHash[_targetGroupCompatibility] as MatchedInterface).TxType == "RowFilterTransform")
							{
								value = value + "=" + Connection.Encode(SPHttpUtility.HtmlDecode(SPRequestParameterUtility.GetValue<string>(page.Request, "MSOConn_XForm2", SPRequestParameterSource.Form)), ConnectionEncoding.XFormEncode);
							}
						}
						_designer.UpdateRunAtOptions();
						if (_designer.ShouldEnableWpAsSource(_sourceWebPart) && _tCompatibility.ShouldSendXmlAsTarget(_sourceGroupCompatibility, _designer.SelectedTargetWebPart) && _sourceGroupCompatibility.ShouldEnableGpAsSource() && _targetGroupCompatibility.ShouldSendXmlAsTarget(_sourceGroupCompatibility, _designer.SelectedTargetGroupName))
						{
							if (ConnectionDesigner.IsSaveButtonClicked(page))
							{
								CreateConnection(txType, value);
							}
							else if (ConnectionDesigner.IsRemoveButtonClicked(page))
							{
								RemoveConnection();
							}
							else if (ConnectionDesigner.IsEditButtonClicked(page))
							{
								EditConnection(txType, value);
							}
						}
					}
				}
			}
			SaveV2Connection();
			return;
		}
		throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationPartNotFoundError"));
	}

	private void SaveV2Connection()
	{
		if (!_manager.IsV2Interface(_sourceWebPart, _sourceGroupName) || !_manager.IsV2Interface(_targetWebPart, _targetGroupName) || _malFormedConnection || _sourceWebPart == null || _targetWebPart == null || _designer.ShowConnectionDialogsOnPageLoad)
		{
			return;
		}
		try
		{
			if (_sourceWPConnectionsModified)
			{
				SPLayoutProperties layoutProperties = new SPLayoutProperties(_manager, _sourceWebPart);
				_manager.WPSavePropertiesInternal(layoutProperties);
			}
			if (_targetWPConnectionsModified)
			{
				SPLayoutProperties layoutProperties = new SPLayoutProperties(_manager, _targetWebPart);
				_manager.WPSavePropertiesInternal(layoutProperties);
			}
		}
		catch
		{
			throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationSaveError"));
		}
	}

	private bool IsConnected()
	{
		if (_sourceGroupCompatibility.ConnectedToList.Contains(_targetGroupCompatibility) && _sCompatibility.ConnectedWebParts.Contains(_targetWebPart))
		{
			return _tCompatibility.ConnectedWebParts.Contains(_sourceWebPart);
		}
		return false;
	}

	private void CreateConnection(string xFormTypeName, string xFormInfo)
	{
		string empty = string.Empty;
		string empty2 = string.Empty;
		string empty3 = string.Empty;
		string empty4 = string.Empty;
		_ = string.Empty;
		System.Web.UI.WebControls.WebParts.WebPart webPart = null;
		System.Web.UI.WebControls.WebParts.WebPart webPart2 = null;
		if (!IsConnected())
		{
			MatchedInterface matchingInterfaces = _sourceGroupCompatibility.GetMatchingInterfaces(_targetGroupCompatibility);
			if (matchingInterfaces == null)
			{
				return;
			}
			InterfaceProperties sourceInterface = matchingInterfaces.SourceInterface;
			InterfaceProperties targetInterface = matchingInterfaces.TargetInterface;
			if (sourceInterface.IsProvider)
			{
				empty = targetInterface.InterfaceName;
				empty2 = sourceInterface.InterfaceName;
				webPart = _targetWebPart;
				webPart2 = _sourceWebPart;
				empty3 = _targetGroupCompatibility.Group.InterfaceGroupName;
				empty4 = _sourceGroupCompatibility.Group.InterfaceGroupName;
				_targetWPConnectionsModified = true;
			}
			else
			{
				empty = sourceInterface.InterfaceName;
				empty2 = targetInterface.InterfaceName;
				webPart = _sourceWebPart;
				webPart2 = _targetWebPart;
				empty3 = _sourceGroupCompatibility.Group.InterfaceGroupName;
				empty4 = _targetGroupCompatibility.Group.InterfaceGroupName;
				_sourceWPConnectionsModified = true;
				_isSourceConsumer = true;
			}
			if (_manager.IsV2Interface(webPart2, empty2) && _manager.IsV2Interface(webPart, empty))
			{
				string connectionString = GetConnectionString(webPart as WebPart, webPart2 as WebPart, empty, empty2, empty3, empty4, xFormInfo);
				AddToConnectionString(webPart, connectionString);
			}
			else
			{
				ProviderConnectionPoint providerConnectionPoint = _manager.GetProviderConnectionPoints(webPart2)[empty2];
				ConsumerConnectionPoint consumerConnectionPoint = _manager.GetConsumerConnectionPoints(webPart)[empty];
				WebPartTransformer transformer = null;
				if (!string.IsNullOrEmpty(xFormTypeName))
				{
					transformer = _manager.GetTransformer(xFormTypeName, xFormInfo);
				}
				_manager.SPConnectWebParts(webPart2, providerConnectionPoint, webPart, consumerConnectionPoint, transformer);
			}
			if (!string.IsNullOrEmpty(xFormInfo))
			{
				matchingInterfaces.XFormInfo = xFormInfo;
				_targetGroupCompatibility.UpdateXFormInfo(sourceInterface, _sourceGroupCompatibility, xFormInfo);
			}
			_sourceGroupCompatibility.AddConnections(_targetGroupCompatibility);
			_targetGroupCompatibility.AddConnections(_sourceGroupCompatibility);
			Dictionary<GroupCompatibility, Dictionary<GroupCompatibility, object>> affectedGroups = CalculateAffectedGroupsAndResetCycleDetectionHash(webPart2, webPart);
			ConnectionCycleDetection connectionCycleDetection = new ConnectionCycleDetection(_designer);
			connectionCycleDetection.RemoveCyclesInSpecificGroups(affectedGroups);
			_malFormedConnection = false;
		}
		else
		{
			_malFormedConnection = true;
		}
	}

	private string GetConnectionString(WebPart consumerWp, WebPart providerWp, string cInterfaceName, string pInterfaceName, string cGroupName, string pGroupName, string connXForm)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		WebPart webPart = _sourceWebPart as WebPart;
		WebPart webPart2 = _targetWebPart as WebPart;
		if (_manager.CustomizationMode)
		{
			if (webPart.ConnectionID == Guid.Empty)
			{
				webPart.ConnectionID = Guid.NewGuid();
				_sourceWPConnectionsModified = true;
			}
			if (webPart2.ConnectionID == Guid.Empty)
			{
				webPart2.ConnectionID = Guid.NewGuid();
				_targetWPConnectionsModified = true;
			}
			text = consumerWp.ConnectionID.ToString();
			text2 = providerWp.ConnectionID.ToString();
		}
		else if (_manager.PersonalizationMode)
		{
			if (SPWebPartManager.GetSPWebPartType(webPart) == WebPartType.OnlyForMe && webPart.ConnectionID == Guid.Empty)
			{
				webPart.ConnectionID = Guid.NewGuid();
				_sourceWPConnectionsModified = true;
			}
			else if (SPWebPartManager.GetSPWebPartType(webPart) != WebPartType.OnlyForMe && webPart.ConnectionID == Guid.Empty)
			{
				if (_isSourceConsumer)
				{
					text = webPart.ID;
				}
				else
				{
					text2 = webPart.ID;
				}
			}
			if (SPWebPartManager.GetSPWebPartType(webPart2) == WebPartType.OnlyForMe && webPart2.ConnectionID == Guid.Empty)
			{
				webPart2.ConnectionID = Guid.NewGuid();
				_targetWPConnectionsModified = true;
			}
			else if (SPWebPartManager.GetSPWebPartType(webPart2) != WebPartType.OnlyForMe && webPart2.ConnectionID == Guid.Empty)
			{
				if (_isSourceConsumer)
				{
					text2 = webPart2.ID;
				}
				else
				{
					text = webPart2.ID;
				}
			}
			if (text.Length == 0)
			{
				text = consumerWp.ConnectionID.ToString();
			}
			if (text2.Length == 0)
			{
				text2 = providerWp.ConnectionID.ToString();
			}
		}
		return CreateConnectionString(text, text2, cInterfaceName, pInterfaceName, cGroupName, pGroupName, connXForm);
	}

	private void EditConnection(string xFormTypeName, string xFormInfo)
	{
		string empty = string.Empty;
		string empty2 = string.Empty;
		string empty3 = string.Empty;
		string empty4 = string.Empty;
		string text = string.Empty;
		System.Web.UI.WebControls.WebParts.WebPart webPart = null;
		System.Web.UI.WebControls.WebParts.WebPart webPart2 = null;
		if (!IsConnected())
		{
			return;
		}
		MatchedInterface matchingInterfaces = _sourceGroupCompatibility.GetMatchingInterfaces(_targetGroupCompatibility);
		if (matchingInterfaces == null)
		{
			return;
		}
		InterfaceProperties sourceInterface = matchingInterfaces.SourceInterface;
		InterfaceProperties targetInterface = matchingInterfaces.TargetInterface;
		if (sourceInterface.IsProvider)
		{
			empty = targetInterface.InterfaceName;
			empty2 = sourceInterface.InterfaceName;
			webPart = _targetWebPart;
			webPart2 = _sourceWebPart;
			empty3 = _targetGroupCompatibility.Group.InterfaceGroupName;
			empty4 = _sourceGroupCompatibility.Group.InterfaceGroupName;
			_targetWPConnectionsModified = true;
		}
		else
		{
			empty = sourceInterface.InterfaceName;
			empty2 = targetInterface.InterfaceName;
			webPart = _sourceWebPart;
			webPart2 = _targetWebPart;
			empty3 = _sourceGroupCompatibility.Group.InterfaceGroupName;
			empty4 = _targetGroupCompatibility.Group.InterfaceGroupName;
			_sourceWPConnectionsModified = true;
		}
		if (xFormInfo.Length != 0)
		{
			text = xFormInfo;
		}
		if (_manager.IsV2Interface(webPart2, empty2) && _manager.IsV2Interface(webPart, empty))
		{
			RemoveFromConnectionString(webPart, webPart2);
			string connectionString = CreateConnectionString(((WebPart)webPart).ConnectionID.ToString(), ((WebPart)webPart2).ConnectionID.ToString(), empty, empty2, empty3, empty4, text);
			AddToConnectionString(webPart, connectionString);
		}
		else
		{
			ProviderConnectionPoint providerConnectionPoint = _manager.GetProviderConnectionPoints(webPart2)[empty2];
			ConsumerConnectionPoint consumerConnectionPoint = _manager.GetConsumerConnectionPoints(webPart)[empty];
			_manager.SPDisconnectWebParts(webPart2, providerConnectionPoint, webPart, consumerConnectionPoint);
			WebPartTransformer transformer = null;
			if (!string.IsNullOrEmpty(xFormTypeName))
			{
				transformer = _manager.GetTransformer(xFormTypeName, xFormInfo);
			}
			_manager.SPConnectWebParts(webPart2, providerConnectionPoint, webPart, consumerConnectionPoint, transformer);
		}
		_malFormedConnection = false;
		matchingInterfaces.XFormInfo = text;
		_targetGroupCompatibility.UpdateXFormInfo(sourceInterface, _sourceGroupCompatibility, text);
	}

	private void AddToConnectionString(System.Web.UI.WebControls.WebParts.WebPart wp, string connectionString)
	{
		string text = ((((WebPart)wp).Connections.Length <= 0) ? connectionString : (";" + connectionString));
		((WebPart)wp).Connections += text;
	}

	private string CreateConnectionString(string consumerID, string providerID, string cInterfaceName, string pInterfaceName, string cGroupName, string pGroupName, string xForm)
	{
		if (xForm.Length != 0)
		{
			return $"{consumerID},{providerID},{cInterfaceName},{pInterfaceName},{cGroupName},{pGroupName},{xForm}";
		}
		return $"{consumerID},{providerID},{cInterfaceName},{pInterfaceName},{cGroupName},{pGroupName}";
	}

	private void RemoveConnection()
	{
		string empty = string.Empty;
		string empty2 = string.Empty;
		_ = string.Empty;
		_ = string.Empty;
		System.Web.UI.WebControls.WebParts.WebPart webPart = null;
		System.Web.UI.WebControls.WebParts.WebPart webPart2 = null;
		if (!IsConnected())
		{
			return;
		}
		MatchedInterface matchingInterfaces = _sourceGroupCompatibility.GetMatchingInterfaces(_targetGroupCompatibility);
		if (matchingInterfaces != null)
		{
			InterfaceProperties sourceInterface = matchingInterfaces.SourceInterface;
			InterfaceProperties targetInterface = matchingInterfaces.TargetInterface;
			if (sourceInterface.IsProvider)
			{
				empty = targetInterface.InterfaceName;
				empty2 = sourceInterface.InterfaceName;
				webPart = _targetWebPart;
				webPart2 = _sourceWebPart;
				_ = _targetGroupCompatibility.Group.InterfaceGroupName;
				_ = _sourceGroupCompatibility.Group.InterfaceGroupName;
				_targetWPConnectionsModified = true;
			}
			else
			{
				empty = sourceInterface.InterfaceName;
				empty2 = targetInterface.InterfaceName;
				webPart = _sourceWebPart;
				webPart2 = _targetWebPart;
				_ = _sourceGroupCompatibility.Group.InterfaceGroupName;
				_ = _targetGroupCompatibility.Group.InterfaceGroupName;
				_sourceWPConnectionsModified = true;
			}
			if (_manager.IsV2Interface(webPart2, empty2) && _manager.IsV2Interface(webPart, empty))
			{
				RemoveFromConnectionString(webPart, webPart2);
			}
			else
			{
				ProviderConnectionPoint providerConnectionPoint = _manager.GetProviderConnectionPoints(webPart2)[empty2];
				ConsumerConnectionPoint consumerConnectionPoint = _manager.GetConsumerConnectionPoints(webPart)[empty];
				_manager.SPDisconnectWebParts(webPart2, providerConnectionPoint, webPart, consumerConnectionPoint);
			}
			_sourceGroupCompatibility.RemoveConnections(_targetGroupCompatibility);
			_targetGroupCompatibility.RemoveConnections(_sourceGroupCompatibility);
			Dictionary<GroupCompatibility, Dictionary<GroupCompatibility, object>> affectedGroups = CalculateAffectedGroupsAndResetCycleDetectionHash(webPart2, webPart);
			ConnectionCycleDetection connectionCycleDetection = new ConnectionCycleDetection(_designer);
			connectionCycleDetection.RemoveCyclesInSpecificGroups(affectedGroups);
			_malFormedConnection = false;
		}
	}

	private Dictionary<GroupCompatibility, Dictionary<GroupCompatibility, object>> CalculateAffectedGroupsAndResetCycleDetectionHash(System.Web.UI.WebControls.WebParts.WebPart providerWebPart, System.Web.UI.WebControls.WebParts.WebPart consumerWebPart)
	{
		Dictionary<GroupCompatibility, Dictionary<GroupCompatibility, object>> dictionary = new Dictionary<GroupCompatibility, Dictionary<GroupCompatibility, object>>();
		WPCompatibility compatibilityForWp = _designer.GetCompatibilityForWp(providerWebPart);
		foreach (GroupCompatibility value in compatibilityForWp.CompatibleGroupHash.Values)
		{
			if (value.ConnectionType != ConnectionType.Consumer)
			{
				continue;
			}
			foreach (Hashtable value2 in value.TargetGroupsHash.Values)
			{
				foreach (GroupCompatibility value3 in value2.Values)
				{
					if (!value.ConnectedToList.Contains(value3))
					{
						GroupCompatibility providerGroup = value3;
						GroupCompatibility consumerGroup = value;
						ResetCycleDetectionHashAndAddToDict(dictionary, providerGroup, consumerGroup);
					}
				}
			}
		}
		WPCompatibility compatibilityForWp2 = _designer.GetCompatibilityForWp(consumerWebPart);
		foreach (GroupCompatibility value4 in compatibilityForWp2.CompatibleGroupHash.Values)
		{
			if (value4.ConnectionType != ConnectionType.Provider)
			{
				continue;
			}
			foreach (Hashtable value5 in value4.TargetGroupsHash.Values)
			{
				foreach (GroupCompatibility value6 in value5.Values)
				{
					if (!value4.ConnectedToList.Contains(value6))
					{
						GroupCompatibility providerGroup2 = value4;
						GroupCompatibility consumerGroup2 = value6;
						ResetCycleDetectionHashAndAddToDict(dictionary, providerGroup2, consumerGroup2);
					}
				}
			}
		}
		return dictionary;
	}

	private void ResetCycleDetectionHashAndAddToDict(Dictionary<GroupCompatibility, Dictionary<GroupCompatibility, object>> affectedGroupsDict, GroupCompatibility providerGroup, GroupCompatibility consumerGroup)
	{
		providerGroup.CycleCausingTargets.Remove(consumerGroup);
		consumerGroup.CycleCausingTargets.Remove(providerGroup);
		Dictionary<GroupCompatibility, object> dictionary = null;
		if (affectedGroupsDict.ContainsKey(providerGroup))
		{
			dictionary = affectedGroupsDict[providerGroup];
			if (!dictionary.ContainsKey(consumerGroup))
			{
				dictionary.Add(consumerGroup, null);
			}
		}
		else
		{
			dictionary = new Dictionary<GroupCompatibility, object>();
			dictionary.Add(consumerGroup, null);
			affectedGroupsDict.Add(providerGroup, dictionary);
		}
	}

	private void RemoveFromConnectionString(System.Web.UI.WebControls.WebParts.WebPart consumer, System.Web.UI.WebControls.WebParts.WebPart provider)
	{
		WebPart webPart = consumer as WebPart;
		WebPart provider2 = provider as WebPart;
		string[] array = webPart.Connections.Split(';');
		string text = string.Empty;
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			string[] connectionParams = text2.Split(new char[1] { ',' }, 10);
			if (!IsConnectionToBeRemoved(webPart, provider2, connectionParams))
			{
				text = ((text.Length != 0) ? (text + ";" + text2) : text2);
			}
		}
		webPart.Connections = text;
	}

	private bool IsConnectionToBeRemoved(WebPart consumer, WebPart provider, string[] connectionParams)
	{
		Guid guid = Guid.Empty;
		Guid guid2 = Guid.Empty;
		bool flag = false;
		try
		{
			guid = new Guid(connectionParams[0]);
			guid2 = new Guid(connectionParams[1]);
		}
		catch (Exception)
		{
			flag = true;
		}
		if (_manager.CustomizationMode && !flag)
		{
			if (guid == consumer.ConnectionID)
			{
				return guid2 == provider.ConnectionID;
			}
			return false;
		}
		if (_manager.PersonalizationMode)
		{
			if (guid == consumer.ConnectionID || (SPWebPartManager.GetSPWebPartType(consumer) != WebPartType.OnlyForMe && connectionParams[0] == consumer.ID))
			{
				if (!(guid2 == provider.ConnectionID))
				{
					if (SPWebPartManager.GetSPWebPartType(provider) != WebPartType.OnlyForMe)
					{
						return connectionParams[1] == provider.ID;
					}
					return false;
				}
				return true;
			}
			return false;
		}
		return false;
	}
}
