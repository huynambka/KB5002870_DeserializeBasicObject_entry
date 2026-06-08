using System.Collections;

namespace Microsoft.SharePoint.WebPartPages.Communication;

internal class GroupCompatibility
{
	private InterfaceGroup _group;

	private SPWebPartManager _manager;

	private Hashtable _targetGroupsHash;

	private WPCompatibility _parent;

	private Hashtable _matchingInterfaces;

	private Hashtable _isConnectedToList;

	private bool _isMaxedOut;

	private bool _hasCrossPageConnection;

	private bool _hasAtleastOneTargetWpEnabled;

	private bool isHasEnabledTargetWpCalled;

	private Hashtable _cycleCausingTargets;

	internal Hashtable CycleCausingTargets => _cycleCausingTargets;

	internal InterfaceGroup Group => _group;

	internal Hashtable TargetGroupsHash => _targetGroupsHash;

	internal WPCompatibility Parent => _parent;

	internal Hashtable ConnectedToList => _isConnectedToList;

	internal Hashtable MatchingInterfacesHash => _matchingInterfaces;

	internal bool MaxConnectionsReached => _isMaxedOut;

	internal bool HasCrossPageConnection => _hasCrossPageConnection;

	internal ConnectionType ConnectionType => _group.ConnectionType;

	internal bool HasAtleastOneEnabledTargetWp
	{
		get
		{
			if (!isHasEnabledTargetWpCalled)
			{
				_hasAtleastOneTargetWpEnabled = HasEnabledTargetWp();
			}
			return _hasAtleastOneTargetWpEnabled;
		}
	}

	public GroupCompatibility(InterfaceGroup ig, WPCompatibility parent, SPWebPartManager manager)
	{
		_group = ig;
		_parent = parent;
		_targetGroupsHash = new Hashtable();
		_matchingInterfaces = new Hashtable();
		_isConnectedToList = new Hashtable();
		_cycleCausingTargets = new Hashtable();
		_manager = manager;
		if (ig.AllowCrossPageConnection)
		{
			InterfaceProperties interfaceProperties = ig.InterfaceProperties;
			_hasCrossPageConnection = _parent.HasCrossPageConnection(interfaceProperties, _parent.SourceWebPart, _group.InterfaceGroupName);
		}
		if (_hasCrossPageConnection && ig.GroupMaxConnections == 1)
		{
			_isMaxedOut = true;
		}
	}

	public void AddGroup(WPCompatibility compatiblePart, GroupCompatibility compatibleTargetGroup, MatchedInterface mi, bool isConnected)
	{
		if (TargetGroupsHash.Contains(compatiblePart))
		{
			(_targetGroupsHash[compatiblePart] as Hashtable).Add(compatibleTargetGroup.Group.InterfaceGroupName, compatibleTargetGroup);
		}
		else
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add(compatibleTargetGroup.Group.InterfaceGroupName, compatibleTargetGroup);
			_targetGroupsHash.Add(compatiblePart, hashtable);
		}
		_matchingInterfaces.Add(compatibleTargetGroup, mi);
		if (isConnected)
		{
			_isConnectedToList.Add(compatibleTargetGroup, null);
			if (!_isMaxedOut && _isConnectedToList.Count == _group.GroupMaxConnections)
			{
				_isMaxedOut = true;
			}
		}
	}

	internal void AddConnections(GroupCompatibility targetGroupCompatibility)
	{
		ConnectedToList.Add(targetGroupCompatibility, null);
		if (_isConnectedToList.Count == _group.GroupMaxConnections)
		{
			_isMaxedOut = true;
		}
		_parent.ConnectedWebParts.Add(targetGroupCompatibility.Parent.SourceWebPart, null);
	}

	internal bool HasMutipleBrowserCompatibleGroups(WPCompatibility targetPartCompatibility)
	{
		Hashtable hashtable = TargetGroupsHash[targetPartCompatibility] as Hashtable;
		int num = 0;
		foreach (GroupCompatibility value in hashtable.Values)
		{
			MatchedInterface matchingInterfaces = GetMatchingInterfaces(value);
			if (matchingInterfaces.TxType != "RowParametersInTransform" && matchingInterfaces.TxType != "ParametersOutParametersInTransform")
			{
				num++;
			}
			if (num > 1)
			{
				return true;
			}
		}
		return false;
	}

	internal void RemoveConnections(GroupCompatibility targetGroupCompatibility)
	{
		if (_group.GroupMaxConnections == 1 && _isConnectedToList.Count == 1)
		{
			_isMaxedOut = false;
		}
		_isConnectedToList.Remove(targetGroupCompatibility);
		_parent.ConnectedWebParts.Remove(targetGroupCompatibility.Parent.SourceWebPart);
		if (!ConnectionRuntime.IsRunAtMatch(targetGroupCompatibility.Group.GroupRunAt, _group.GroupRunAt))
		{
			_targetGroupsHash.Remove(targetGroupCompatibility.Parent);
			targetGroupCompatibility.TargetGroupsHash.Remove(_parent);
		}
	}

	internal MatchedInterface GetMatchingInterfaces(GroupCompatibility targetGroupCompatibility)
	{
		return _matchingInterfaces[targetGroupCompatibility] as MatchedInterface;
	}

	internal void UpdateXFormInfo(InterfaceProperties tProps, GroupCompatibility targetGroupCompatibility, string xFormInfo)
	{
		if (_matchingInterfaces[targetGroupCompatibility] is MatchedInterface matchedInterface)
		{
			matchedInterface.XFormInfo = xFormInfo;
		}
	}

	private bool HasEnabledTargetWp()
	{
		bool flag = false;
		bool isConnected = false;
		string toolTip = string.Empty;
		foreach (WPCompatibility key in TargetGroupsHash.Keys)
		{
			flag = key.ShouldShowWpAsTarget(this, ref isConnected, ref toolTip);
			if (flag)
			{
				break;
			}
		}
		isHasEnabledTargetWpCalled = true;
		return flag;
	}

	internal bool ShouldEnableGpAsSource()
	{
		if (TargetGroupsHash.Count > 0 && HasAtleastOneEnabledTargetWp)
		{
			if (_isConnectedToList.Count <= 0)
			{
				if (_group.InterfaceProperties.IsV2Type && _manager.PersonalizationMode && SPWebPartManager.GetSPWebPartType(_parent.SourceWebPart) != WebPartType.OnlyForMe)
				{
					return Group.GroupMaxConnections != 1;
				}
				return true;
			}
			return true;
		}
		return false;
	}

	internal bool ShouldSendXmlAsTarget(GroupCompatibility sGroup, string selectedTargetGroupName)
	{
		if (selectedTargetGroupName.Length == 0 || Group.InterfaceGroupName == selectedTargetGroupName)
		{
			if (!sGroup.IsFrontPageSupportedXForm(this))
			{
				if (!_manager.CustomizationMode && _group.InterfaceProperties.IsV2Type && sGroup.Group.InterfaceProperties.IsV2Type)
				{
					if (_manager.PersonalizationMode)
					{
						if ((SPWebPartManager.GetSPWebPartType(sGroup.Parent.SourceWebPart) != WebPartType.OnlyForMe || SPWebPartManager.GetSPWebPartType(_parent.SourceWebPart) == WebPartType.OnlyForMe || ConnectionType != ConnectionType.Provider || sGroup.ConnectionType != ConnectionType.Consumer) && (SPWebPartManager.GetSPWebPartType(sGroup.Parent.SourceWebPart) == WebPartType.OnlyForMe || SPWebPartManager.GetSPWebPartType(_parent.SourceWebPart) != WebPartType.OnlyForMe || ConnectionType != ConnectionType.Consumer || sGroup.ConnectionType != ConnectionType.Provider))
						{
							if (SPWebPartManager.GetSPWebPartType(sGroup.Parent.SourceWebPart) == WebPartType.OnlyForMe)
							{
								return SPWebPartManager.GetSPWebPartType(_parent.SourceWebPart) == WebPartType.OnlyForMe;
							}
							return false;
						}
						return true;
					}
					return false;
				}
				return true;
			}
			return false;
		}
		return false;
	}

	internal bool IsFrontPageSupportedXForm(GroupCompatibility group)
	{
		if (_matchingInterfaces.Contains(group) && _matchingInterfaces[group] is MatchedInterface matchedInterface && (matchedInterface.TxType == "RowParametersInTransform" || matchedInterface.TxType == "ParametersOutParametersInTransform"))
		{
			return true;
		}
		return false;
	}

	internal bool IsV2BrowserTransformNeeded(GroupCompatibility group)
	{
		if (_matchingInterfaces.Contains(group) && _matchingInterfaces[group] is MatchedInterface matchedInterface && matchedInterface.TxType.Length != 0 && (matchedInterface.TxType == "RowCellTransform" || matchedInterface.TxType == "RowFilterTransform"))
		{
			return true;
		}
		return false;
	}

	internal bool IsAspTransformerUINeeded(GroupCompatibility group)
	{
		if (_matchingInterfaces.Contains(group) && _matchingInterfaces[group] is MatchedInterface matchedInterface && matchedInterface.TxType.Length != 0)
		{
			if (matchedInterface.TxType == "RowCellTransform" || matchedInterface.TxType == "RowFilterTransform" || matchedInterface.TxType == "RowParametersInTransform" || matchedInterface.TxType == "ParametersOutParametersInTransform")
			{
				return false;
			}
			if (matchedInterface.IsXFormUINeeded)
			{
				return true;
			}
		}
		return false;
	}

	internal bool IsTransformerUINeeded(GroupCompatibility group)
	{
		if (!IsV2BrowserTransformNeeded(group))
		{
			return IsAspTransformerUINeeded(group);
		}
		return true;
	}
}
