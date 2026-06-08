using System;
using System.Collections;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002DF6 RID: 11766
	internal class GroupCompatibility
	{
		// Token: 0x17009432 RID: 37938
		// (get) Token: 0x0601C865 RID: 116837 RVA: 0x009BE813 File Offset: 0x009BCA13
		internal Hashtable CycleCausingTargets
		{
			get
			{
				return this._cycleCausingTargets;
			}
		}

		// Token: 0x17009433 RID: 37939
		// (get) Token: 0x0601C866 RID: 116838 RVA: 0x009BE81B File Offset: 0x009BCA1B
		internal InterfaceGroup Group
		{
			get
			{
				return this._group;
			}
		}

		// Token: 0x17009434 RID: 37940
		// (get) Token: 0x0601C867 RID: 116839 RVA: 0x009BE823 File Offset: 0x009BCA23
		internal Hashtable TargetGroupsHash
		{
			get
			{
				return this._targetGroupsHash;
			}
		}

		// Token: 0x17009435 RID: 37941
		// (get) Token: 0x0601C868 RID: 116840 RVA: 0x009BE82B File Offset: 0x009BCA2B
		internal WPCompatibility Parent
		{
			get
			{
				return this._parent;
			}
		}

		// Token: 0x17009436 RID: 37942
		// (get) Token: 0x0601C869 RID: 116841 RVA: 0x009BE833 File Offset: 0x009BCA33
		internal Hashtable ConnectedToList
		{
			get
			{
				return this._isConnectedToList;
			}
		}

		// Token: 0x17009437 RID: 37943
		// (get) Token: 0x0601C86A RID: 116842 RVA: 0x009BE83B File Offset: 0x009BCA3B
		internal Hashtable MatchingInterfacesHash
		{
			get
			{
				return this._matchingInterfaces;
			}
		}

		// Token: 0x17009438 RID: 37944
		// (get) Token: 0x0601C86B RID: 116843 RVA: 0x009BE843 File Offset: 0x009BCA43
		internal bool MaxConnectionsReached
		{
			get
			{
				return this._isMaxedOut;
			}
		}

		// Token: 0x17009439 RID: 37945
		// (get) Token: 0x0601C86C RID: 116844 RVA: 0x009BE84B File Offset: 0x009BCA4B
		internal bool HasCrossPageConnection
		{
			get
			{
				return this._hasCrossPageConnection;
			}
		}

		// Token: 0x1700943A RID: 37946
		// (get) Token: 0x0601C86D RID: 116845 RVA: 0x009BE853 File Offset: 0x009BCA53
		internal ConnectionType ConnectionType
		{
			get
			{
				return this._group.ConnectionType;
			}
		}

		// Token: 0x1700943B RID: 37947
		// (get) Token: 0x0601C86E RID: 116846 RVA: 0x009BE860 File Offset: 0x009BCA60
		internal bool HasAtleastOneEnabledTargetWp
		{
			get
			{
				if (!this.isHasEnabledTargetWpCalled)
				{
					this._hasAtleastOneTargetWpEnabled = this.HasEnabledTargetWp();
				}
				return this._hasAtleastOneTargetWpEnabled;
			}
		}

		// Token: 0x0601C86F RID: 116847 RVA: 0x009BE87C File Offset: 0x009BCA7C
		public GroupCompatibility(InterfaceGroup ig, WPCompatibility parent, SPWebPartManager manager)
		{
			this._group = ig;
			this._parent = parent;
			this._targetGroupsHash = new Hashtable();
			this._matchingInterfaces = new Hashtable();
			this._isConnectedToList = new Hashtable();
			this._cycleCausingTargets = new Hashtable();
			this._manager = manager;
			if (ig.AllowCrossPageConnection)
			{
				InterfaceProperties interfaceProperties = ig.InterfaceProperties;
				this._hasCrossPageConnection = this._parent.HasCrossPageConnection(interfaceProperties, this._parent.SourceWebPart, this._group.InterfaceGroupName);
			}
			if (this._hasCrossPageConnection && ig.GroupMaxConnections == 1)
			{
				this._isMaxedOut = true;
			}
		}

		// Token: 0x0601C870 RID: 116848 RVA: 0x009BE920 File Offset: 0x009BCB20
		public void AddGroup(WPCompatibility compatiblePart, GroupCompatibility compatibleTargetGroup, MatchedInterface mi, bool isConnected)
		{
			if (this.TargetGroupsHash.Contains(compatiblePart))
			{
				(this._targetGroupsHash[compatiblePart] as Hashtable).Add(compatibleTargetGroup.Group.InterfaceGroupName, compatibleTargetGroup);
			}
			else
			{
				Hashtable hashtable = new Hashtable();
				hashtable.Add(compatibleTargetGroup.Group.InterfaceGroupName, compatibleTargetGroup);
				this._targetGroupsHash.Add(compatiblePart, hashtable);
			}
			this._matchingInterfaces.Add(compatibleTargetGroup, mi);
			if (isConnected)
			{
				this._isConnectedToList.Add(compatibleTargetGroup, null);
				if (!this._isMaxedOut && this._isConnectedToList.Count == this._group.GroupMaxConnections)
				{
					this._isMaxedOut = true;
				}
			}
		}

		// Token: 0x0601C871 RID: 116849 RVA: 0x009BE9CC File Offset: 0x009BCBCC
		internal void AddConnections(GroupCompatibility targetGroupCompatibility)
		{
			this.ConnectedToList.Add(targetGroupCompatibility, null);
			if (this._isConnectedToList.Count == this._group.GroupMaxConnections)
			{
				this._isMaxedOut = true;
			}
			this._parent.ConnectedWebParts.Add(targetGroupCompatibility.Parent.SourceWebPart, null);
		}

		// Token: 0x0601C872 RID: 116850 RVA: 0x009BEA24 File Offset: 0x009BCC24
		internal bool HasMutipleBrowserCompatibleGroups(WPCompatibility targetPartCompatibility)
		{
			Hashtable hashtable = this.TargetGroupsHash[targetPartCompatibility] as Hashtable;
			int num = 0;
			foreach (object obj in hashtable.Values)
			{
				GroupCompatibility groupCompatibility = (GroupCompatibility)obj;
				MatchedInterface matchingInterfaces = this.GetMatchingInterfaces(groupCompatibility);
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

		// Token: 0x0601C873 RID: 116851 RVA: 0x009BEAD0 File Offset: 0x009BCCD0
		internal void RemoveConnections(GroupCompatibility targetGroupCompatibility)
		{
			if (this._group.GroupMaxConnections == 1 && this._isConnectedToList.Count == 1)
			{
				this._isMaxedOut = false;
			}
			this._isConnectedToList.Remove(targetGroupCompatibility);
			this._parent.ConnectedWebParts.Remove(targetGroupCompatibility.Parent.SourceWebPart);
			if (!ConnectionRuntime.IsRunAtMatch(targetGroupCompatibility.Group.GroupRunAt, this._group.GroupRunAt))
			{
				this._targetGroupsHash.Remove(targetGroupCompatibility.Parent);
				targetGroupCompatibility.TargetGroupsHash.Remove(this._parent);
			}
		}

		// Token: 0x0601C874 RID: 116852 RVA: 0x009BEB66 File Offset: 0x009BCD66
		internal MatchedInterface GetMatchingInterfaces(GroupCompatibility targetGroupCompatibility)
		{
			return this._matchingInterfaces[targetGroupCompatibility] as MatchedInterface;
		}

		// Token: 0x0601C875 RID: 116853 RVA: 0x009BEB7C File Offset: 0x009BCD7C
		internal void UpdateXFormInfo(InterfaceProperties tProps, GroupCompatibility targetGroupCompatibility, string xFormInfo)
		{
			MatchedInterface matchedInterface = this._matchingInterfaces[targetGroupCompatibility] as MatchedInterface;
			if (matchedInterface != null)
			{
				matchedInterface.XFormInfo = xFormInfo;
			}
		}

		// Token: 0x0601C876 RID: 116854 RVA: 0x009BEBA8 File Offset: 0x009BCDA8
		private bool HasEnabledTargetWp()
		{
			bool flag = false;
			bool flag2 = false;
			string empty = string.Empty;
			foreach (object obj in this.TargetGroupsHash.Keys)
			{
				WPCompatibility wpcompatibility = (WPCompatibility)obj;
				flag = wpcompatibility.ShouldShowWpAsTarget(this, ref flag2, ref empty);
				if (flag)
				{
					break;
				}
			}
			this.isHasEnabledTargetWpCalled = true;
			return flag;
		}

		// Token: 0x0601C877 RID: 116855 RVA: 0x009BEC28 File Offset: 0x009BCE28
		internal bool ShouldEnableGpAsSource()
		{
			return this.TargetGroupsHash.Count > 0 && this.HasAtleastOneEnabledTargetWp && (this._isConnectedToList.Count > 0 || !this._group.InterfaceProperties.IsV2Type || !this._manager.PersonalizationMode || SPWebPartManager.GetSPWebPartType(this._parent.SourceWebPart) == WebPartType.OnlyForMe || this.Group.GroupMaxConnections != 1);
		}

		// Token: 0x0601C878 RID: 116856 RVA: 0x009BECA4 File Offset: 0x009BCEA4
		internal bool ShouldSendXmlAsTarget(GroupCompatibility sGroup, string selectedTargetGroupName)
		{
			return (selectedTargetGroupName.Length == 0 || this.Group.InterfaceGroupName == selectedTargetGroupName) && !sGroup.IsFrontPageSupportedXForm(this) && (this._manager.CustomizationMode || !this._group.InterfaceProperties.IsV2Type || !sGroup.Group.InterfaceProperties.IsV2Type || (this._manager.PersonalizationMode && ((SPWebPartManager.GetSPWebPartType(sGroup.Parent.SourceWebPart) == WebPartType.OnlyForMe && SPWebPartManager.GetSPWebPartType(this._parent.SourceWebPart) != WebPartType.OnlyForMe && this.ConnectionType == ConnectionType.Provider && sGroup.ConnectionType == ConnectionType.Consumer) || (SPWebPartManager.GetSPWebPartType(sGroup.Parent.SourceWebPart) != WebPartType.OnlyForMe && SPWebPartManager.GetSPWebPartType(this._parent.SourceWebPart) == WebPartType.OnlyForMe && this.ConnectionType == ConnectionType.Consumer && sGroup.ConnectionType == ConnectionType.Provider) || (SPWebPartManager.GetSPWebPartType(sGroup.Parent.SourceWebPart) == WebPartType.OnlyForMe && SPWebPartManager.GetSPWebPartType(this._parent.SourceWebPart) == WebPartType.OnlyForMe))));
		}

		// Token: 0x0601C879 RID: 116857 RVA: 0x009BEDC8 File Offset: 0x009BCFC8
		internal bool IsFrontPageSupportedXForm(GroupCompatibility group)
		{
			if (this._matchingInterfaces.Contains(group))
			{
				MatchedInterface matchedInterface = this._matchingInterfaces[group] as MatchedInterface;
				if (matchedInterface != null && (matchedInterface.TxType == "RowParametersInTransform" || matchedInterface.TxType == "ParametersOutParametersInTransform"))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0601C87A RID: 116858 RVA: 0x009BEE20 File Offset: 0x009BD020
		internal bool IsV2BrowserTransformNeeded(GroupCompatibility group)
		{
			if (this._matchingInterfaces.Contains(group))
			{
				MatchedInterface matchedInterface = this._matchingInterfaces[group] as MatchedInterface;
				if (matchedInterface != null && matchedInterface.TxType.Length != 0 && (matchedInterface.TxType == "RowCellTransform" || matchedInterface.TxType == "RowFilterTransform"))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0601C87B RID: 116859 RVA: 0x009BEE84 File Offset: 0x009BD084
		internal bool IsAspTransformerUINeeded(GroupCompatibility group)
		{
			if (this._matchingInterfaces.Contains(group))
			{
				MatchedInterface matchedInterface = this._matchingInterfaces[group] as MatchedInterface;
				if (matchedInterface != null && matchedInterface.TxType.Length != 0)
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
			}
			return false;
		}

		// Token: 0x0601C87C RID: 116860 RVA: 0x009BEF16 File Offset: 0x009BD116
		internal bool IsTransformerUINeeded(GroupCompatibility group)
		{
			return this.IsV2BrowserTransformNeeded(group) || this.IsAspTransformerUINeeded(group);
		}

		// Token: 0x04017C63 RID: 97379
		private InterfaceGroup _group;

		// Token: 0x04017C64 RID: 97380
		private SPWebPartManager _manager;

		// Token: 0x04017C65 RID: 97381
		private Hashtable _targetGroupsHash;

		// Token: 0x04017C66 RID: 97382
		private WPCompatibility _parent;

		// Token: 0x04017C67 RID: 97383
		private Hashtable _matchingInterfaces;

		// Token: 0x04017C68 RID: 97384
		private Hashtable _isConnectedToList;

		// Token: 0x04017C69 RID: 97385
		private bool _isMaxedOut;

		// Token: 0x04017C6A RID: 97386
		private bool _hasCrossPageConnection;

		// Token: 0x04017C6B RID: 97387
		private bool _hasAtleastOneTargetWpEnabled;

		// Token: 0x04017C6C RID: 97388
		private bool isHasEnabledTargetWpCalled;

		// Token: 0x04017C6D RID: 97389
		private Hashtable _cycleCausingTargets;
	}
}
