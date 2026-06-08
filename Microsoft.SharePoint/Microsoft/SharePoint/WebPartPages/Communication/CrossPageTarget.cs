using System;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002DAB RID: 11691
	internal sealed class CrossPageTarget : Control, ICrossPageConnector, IConnector, IParametersInProvider, IFilterProvider
	{
		// Token: 0x1700938D RID: 37773
		// (get) Token: 0x0601C5BE RID: 116158 RVA: 0x009AACCF File Offset: 0x009A8ECF
		public string InterfaceName
		{
			get
			{
				return this._interfaceName;
			}
		}

		// Token: 0x1700938E RID: 37774
		// (get) Token: 0x0601C5BF RID: 116159 RVA: 0x009AACD8 File Offset: 0x009A8ED8
		public InterfaceProperties FilterInterface
		{
			get
			{
				if (this._filterInterfaceProps == null && this._isFilter)
				{
					this._filterInterfaceProps = new InterfaceProperties(this._interfaceName, "IFilterProvider", 1, ConnectionRunAt.Server, this, null, string.Empty, string.Empty);
				}
				return this._filterInterfaceProps;
			}
		}

		// Token: 0x1700938F RID: 37775
		// (get) Token: 0x0601C5C0 RID: 116160 RVA: 0x009AAD20 File Offset: 0x009A8F20
		public InterfaceProperties ParametersInInterface
		{
			get
			{
				if (this._paramsInterfaceProps == null && this._isParams)
				{
					this._paramsInterfaceProps = new InterfaceProperties(this._interfaceName, "IParametersInProvider", 1, ConnectionRunAt.Server, this, null, string.Empty, string.Empty);
				}
				return this._paramsInterfaceProps;
			}
		}

		// Token: 0x17009390 RID: 37776
		// (get) Token: 0x0601C5C1 RID: 116161 RVA: 0x009AAD67 File Offset: 0x009A8F67
		// (set) Token: 0x0601C5C2 RID: 116162 RVA: 0x009AAD6F File Offset: 0x009A8F6F
		public ConnectionRunAt RunAt
		{
			get
			{
				return this._runAt;
			}
			set
			{
				this._runAt = value;
			}
		}

		// Token: 0x0601C5C3 RID: 116163 RVA: 0x009AAD78 File Offset: 0x009A8F78
		public CrossPageTarget(string eventName, string eventArgs, string connectionID, string interfaceType, string myID, string myInterfaceName, int qualifier, SPWebPartManager manager)
		{
			this._qualifier = qualifier;
			this._connectionID = SPHttpUtility.EcmaScriptStringLiteralEncode(connectionID);
			if (manager == null || string.IsNullOrEmpty(myID) || string.IsNullOrEmpty(myInterfaceName))
			{
				throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationCrossPageError"));
			}
			this._eventName = eventName;
			this.ID = myID;
			this._interfaceName = myInterfaceName;
			this._manager = manager;
			if (interfaceType == "IFilterProvider" && (eventName == "SetFilter" || eventName == "NoFilter" || eventName == "ClearFilter"))
			{
				if (eventName == "SetFilter")
				{
					this._setFilterArgs = new SetFilterEventArgs();
					this._setFilterArgs.FilterExpression = this.Decode(this._manager.Page.Server.UrlDecode(eventArgs));
				}
				this._isFilter = true;
				return;
			}
			if (interfaceType == "IParametersInProvider" && (eventName == "ParametersInReady" || eventName == "NoParametersIn"))
			{
				this._paramReadyArgs = new ParametersInReadyEventArgs();
				this._paramReadyArgs.ParameterValues = this._manager.Page.Server.UrlDecode(eventArgs).Split(new char[] { ',' });
				for (int i = 0; i < this._paramReadyArgs.ParameterValues.Length; i++)
				{
					this._paramReadyArgs.ParameterValues[i] = this.Decode(this._paramReadyArgs.ParameterValues[i]);
				}
				this._isParams = true;
				return;
			}
			throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationUnrecognizedCrossPageInterface"));
		}

		// Token: 0x0601C5C4 RID: 116164 RVA: 0x009AAF3C File Offset: 0x009A913C
		public CrossPageTarget(string connectionID, string interfaceType, string myID, string myInterfaceName)
		{
			this._connectionID = connectionID;
			if (myInterfaceName == null || myInterfaceName == string.Empty || myID == null || myID == string.Empty)
			{
				throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationCrossPageError"));
			}
			if (interfaceType == "IFilterProvider")
			{
				this._isFilter = true;
			}
			if (interfaceType == "IParametersInProvider")
			{
				this._isParams = true;
			}
			this.ID = myID;
			this._interfaceName = myInterfaceName;
		}

		// Token: 0x1400009B RID: 155
		// (add) Token: 0x0601C5C5 RID: 116165 RVA: 0x009AAFE0 File Offset: 0x009A91E0
		// (remove) Token: 0x0601C5C6 RID: 116166 RVA: 0x009AB018 File Offset: 0x009A9218
		public event SetFilterEventHandler SetFilter;

		// Token: 0x1400009C RID: 156
		// (add) Token: 0x0601C5C7 RID: 116167 RVA: 0x009AB050 File Offset: 0x009A9250
		// (remove) Token: 0x0601C5C8 RID: 116168 RVA: 0x009AB088 File Offset: 0x009A9288
		public event ClearFilterEventHandler ClearFilter;

		// Token: 0x1400009D RID: 157
		// (add) Token: 0x0601C5C9 RID: 116169 RVA: 0x009AB0C0 File Offset: 0x009A92C0
		// (remove) Token: 0x0601C5CA RID: 116170 RVA: 0x009AB0F8 File Offset: 0x009A92F8
		public event NoFilterEventHandler NoFilter;

		// Token: 0x1400009E RID: 158
		// (add) Token: 0x0601C5CB RID: 116171 RVA: 0x009AB130 File Offset: 0x009A9330
		// (remove) Token: 0x0601C5CC RID: 116172 RVA: 0x009AB168 File Offset: 0x009A9368
		public event ParametersInReadyEventHandler ParametersInReady;

		// Token: 0x1400009F RID: 159
		// (add) Token: 0x0601C5CD RID: 116173 RVA: 0x009AB1A0 File Offset: 0x009A93A0
		// (remove) Token: 0x0601C5CE RID: 116174 RVA: 0x009AB1D8 File Offset: 0x009A93D8
		public event NoParametersInEventHandler NoParametersIn;

		// Token: 0x0601C5CF RID: 116175 RVA: 0x009AB20D File Offset: 0x009A940D
		public InterfaceProperties GetInterfacePropertiesByName(string interfaceName)
		{
			if (this._isFilter)
			{
				return this.FilterInterface;
			}
			if (this._isParams)
			{
				return this.ParametersInInterface;
			}
			throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationCrossPageError"));
		}

		// Token: 0x0601C5D0 RID: 116176 RVA: 0x009AB23C File Offset: 0x009A943C
		public ConnectionRunAt CanRunAt()
		{
			return ConnectionRunAt.Server;
		}

		// Token: 0x0601C5D1 RID: 116177 RVA: 0x009AB23F File Offset: 0x009A943F
		public void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
		{
			this.RunAt = runAt;
		}

		// Token: 0x0601C5D2 RID: 116178 RVA: 0x009AB249 File Offset: 0x009A9449
		public void PartCommunicationInit()
		{
		}

		// Token: 0x0601C5D3 RID: 116179 RVA: 0x009AB24C File Offset: 0x009A944C
		public void PartCommunicationMain()
		{
			if (this._isFilter)
			{
				if (this._eventName == "SetFilter" && this._setFilterArgs != null)
				{
					this.SetFilter(this, this._setFilterArgs);
					return;
				}
				if (this._eventName == "NoFilter")
				{
					this.NoFilter(this, null);
					return;
				}
				if (this._eventName == "ClearFilter")
				{
					this.ClearFilter(this, null);
					return;
				}
				throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationUnrecognizedCrossPageInterface"));
			}
			else
			{
				if (!this._isParams)
				{
					throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationCrossPageError"));
				}
				if (this._eventName == "ParametersInReady" && this._paramReadyArgs != null)
				{
					this.ParametersInReady(this, this._paramReadyArgs);
					return;
				}
				if (this._eventName == "NoParametersIn")
				{
					this.NoParametersIn(this, null);
					return;
				}
				throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationUnrecognizedCrossPageInterface"));
			}
		}

		// Token: 0x0601C5D4 RID: 116180 RVA: 0x009AB354 File Offset: 0x009A9554
		private string Decode(string eventArgs)
		{
			string text = eventArgs.Replace(Uri.HexEscape(':'), ":");
			text = text.Replace(Uri.HexEscape(';'), ";");
			text = text.Replace(Uri.HexEscape(','), ",");
			return text.Replace(Uri.HexEscape('%'), "%");
		}

		// Token: 0x0601C5D5 RID: 116181 RVA: 0x009AB3B0 File Offset: 0x009A95B0
		public void FilterConsumerInit(object sender, FilterConsumerInitEventArgs filterConsumerInitEventArgs)
		{
		}

		// Token: 0x0601C5D6 RID: 116182 RVA: 0x009AB3B2 File Offset: 0x009A95B2
		public void ParametersInConsumerInit(object sender, ParametersInConsumerInitEventArgs parametersInConsumerInitEventArgs)
		{
		}

		// Token: 0x04017950 RID: 96592
		private ParametersInReadyEventArgs _paramReadyArgs;

		// Token: 0x04017951 RID: 96593
		private SetFilterEventArgs _setFilterArgs;

		// Token: 0x04017952 RID: 96594
		private InterfaceProperties _filterInterfaceProps;

		// Token: 0x04017953 RID: 96595
		private InterfaceProperties _paramsInterfaceProps;

		// Token: 0x04017954 RID: 96596
		private ConnectionRunAt _runAt;

		// Token: 0x04017955 RID: 96597
		private bool _isFilter;

		// Token: 0x04017956 RID: 96598
		private bool _isParams;

		// Token: 0x04017957 RID: 96599
		private SPWebPartManager _manager;

		// Token: 0x04017958 RID: 96600
		private string _eventName = string.Empty;

		// Token: 0x04017959 RID: 96601
		private string _interfaceName = string.Empty;

		// Token: 0x0401795A RID: 96602
		private string _connectionID = string.Empty;

		// Token: 0x0401795B RID: 96603
		private int _qualifier;
	}
}
