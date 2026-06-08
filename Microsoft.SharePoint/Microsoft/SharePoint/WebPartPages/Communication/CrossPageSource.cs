using System;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002DA8 RID: 11688
	internal sealed class CrossPageSource : Control, ICrossPageConnector, IConnector, IParametersInConsumer, IFilterConsumer
	{
		// Token: 0x17009389 RID: 37769
		// (get) Token: 0x0601C59C RID: 116124 RVA: 0x009AA750 File Offset: 0x009A8950
		public string InterfaceName
		{
			get
			{
				return this._interfaceName;
			}
		}

		// Token: 0x1700938A RID: 37770
		// (get) Token: 0x0601C59D RID: 116125 RVA: 0x009AA758 File Offset: 0x009A8958
		public InterfaceProperties FilterInterface
		{
			get
			{
				if (this._filterInterfaceProps == null && this._isFilter)
				{
					this._filterInterfaceProps = new InterfaceProperties(this._interfaceName, "IFilterConsumer", 1, ConnectionRunAt.Server, this, null, string.Empty, string.Empty);
				}
				return this._filterInterfaceProps;
			}
		}

		// Token: 0x1700938B RID: 37771
		// (get) Token: 0x0601C59E RID: 116126 RVA: 0x009AA7A0 File Offset: 0x009A89A0
		public InterfaceProperties ParametersInInterface
		{
			get
			{
				if (this._paramsInterfaceProps == null && this._isParams)
				{
					this._paramsInterfaceProps = new InterfaceProperties(this._interfaceName, "IParametersInConsumer", 1, ConnectionRunAt.Server, this, null, string.Empty, string.Empty);
				}
				return this._paramsInterfaceProps;
			}
		}

		// Token: 0x1700938C RID: 37772
		// (get) Token: 0x0601C59F RID: 116127 RVA: 0x009AA7E7 File Offset: 0x009A89E7
		// (set) Token: 0x0601C5A0 RID: 116128 RVA: 0x009AA7EF File Offset: 0x009A89EF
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

		// Token: 0x0601C5A1 RID: 116129 RVA: 0x009AA7F8 File Offset: 0x009A89F8
		public CrossPageSource(string xmlInitArgs, string urlBase, string connectionID, string myID, string myInterfaceName, int qualifier, SPWebPartManager manager)
		{
			this._qualifier = qualifier;
			if (string.IsNullOrEmpty(xmlInitArgs))
			{
				throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationUnrecognizedCrossPageInterface"));
			}
			try
			{
				this._filterInitArgs = new FilterConsumerInitEventArgs();
				this._isFilter = this._filterInitArgs.DeserializeInitEventArgs(xmlInitArgs, ConnectionEncoding.ConnectionEncode);
				if (!this._isFilter)
				{
					this._filterInitArgs = null;
					this._paramInitArgs = new ParametersInConsumerInitEventArgs();
					this._isParams = this._paramInitArgs.DeserializeInitEventArgs(xmlInitArgs, ConnectionEncoding.ConnectionEncode);
					if (!this._isParams)
					{
						this._paramInitArgs = null;
					}
				}
			}
			catch (XmlException)
			{
				throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationInvalidInitArgXML"));
			}
			catch (ConnectionFailedException)
			{
				this._isFilter = false;
				this._filterInitArgs = null;
				this._isParams = false;
				this._paramInitArgs = null;
			}
			if (!this._isFilter && !this._isParams)
			{
				throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationUnrecognizedCrossPageInterface"));
			}
			this._manager = manager;
			if (this._manager != null)
			{
				Uri uri = new Uri(SPAlternateUrl.ContextUri, urlBase);
				if (uri.Query != null && uri.Query.Length > 0)
				{
					throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationUnrecognizedCrossPageInterface"));
				}
			}
			this._urlBase = urlBase;
			this._connectionID = SPHttpUtility.EcmaScriptStringLiteralEncode(connectionID);
			this.ID = myID;
			this._interfaceName = myInterfaceName;
		}

		// Token: 0x14000094 RID: 148
		// (add) Token: 0x0601C5A2 RID: 116130 RVA: 0x009AA97C File Offset: 0x009A8B7C
		// (remove) Token: 0x0601C5A3 RID: 116131 RVA: 0x009AA9B4 File Offset: 0x009A8BB4
		public event FilterConsumerInitEventHandler FilterConsumerInit;

		// Token: 0x14000095 RID: 149
		// (add) Token: 0x0601C5A4 RID: 116132 RVA: 0x009AA9EC File Offset: 0x009A8BEC
		// (remove) Token: 0x0601C5A5 RID: 116133 RVA: 0x009AAA24 File Offset: 0x009A8C24
		public event ParametersInConsumerInitEventHandler ParametersInConsumerInit;

		// Token: 0x0601C5A6 RID: 116134 RVA: 0x009AAA59 File Offset: 0x009A8C59
		public InterfaceProperties GetInterfacePropertiesByName(string interfaceName)
		{
			if (this._isFilter && this._filterInitArgs != null)
			{
				return this.FilterInterface;
			}
			if (this._isParams && this._paramInitArgs != null)
			{
				return this.ParametersInInterface;
			}
			throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationCrossPageError"));
		}

		// Token: 0x0601C5A7 RID: 116135 RVA: 0x009AAA98 File Offset: 0x009A8C98
		public ConnectionRunAt CanRunAt()
		{
			return ConnectionRunAt.Server;
		}

		// Token: 0x0601C5A8 RID: 116136 RVA: 0x009AAA9B File Offset: 0x009A8C9B
		public void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
		{
			this.RunAt = runAt;
		}

		// Token: 0x0601C5A9 RID: 116137 RVA: 0x009AAAA8 File Offset: 0x009A8CA8
		public void PartCommunicationInit()
		{
			if (this._isFilter && this._filterInitArgs != null)
			{
				this.FilterConsumerInit(this, this._filterInitArgs);
				return;
			}
			if (this._isParams && this._paramInitArgs != null)
			{
				this.ParametersInConsumerInit(this, this._paramInitArgs);
				return;
			}
			throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationCrossPageError"));
		}

		// Token: 0x0601C5AA RID: 116138 RVA: 0x009AAB0A File Offset: 0x009A8D0A
		public void PartCommunicationMain()
		{
		}

		// Token: 0x0601C5AB RID: 116139 RVA: 0x009AAB0C File Offset: 0x009A8D0C
		private string Encode(string eventArgs)
		{
			string text = eventArgs.Replace("%", Uri.HexEscape('%'));
			text = text.Replace(",", Uri.HexEscape(','));
			text = text.Replace(";", Uri.HexEscape(';'));
			return text.Replace(":", Uri.HexEscape(':'));
		}

		// Token: 0x0601C5AC RID: 116140 RVA: 0x009AAB68 File Offset: 0x009A8D68
		[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
		private void CreateRedirectScript(string eventName, string eventArgs)
		{
			string text = string.Concat(new string[]
			{
				"XPage=",
				this._connectionID,
				":",
				SPHttpUtility.UrlKeyValueEncode(this.Encode(eventName)),
				":",
				SPHttpUtility.UrlKeyValueEncode(eventArgs)
			});
			Uri uri = new Uri(SPAlternateUrl.GetOriginalUriFromRequest(this.Context.Request), this._urlBase);
			SPUtility.Redirect(uri.AbsoluteUri, SPRedirectFlags.DoNotEncodeUrl, this.Context, text);
		}

		// Token: 0x0601C5AD RID: 116141 RVA: 0x009AABED File Offset: 0x009A8DED
		public void SetFilter(object sender, SetFilterEventArgs setFilterEventArgs)
		{
			if (setFilterEventArgs != null)
			{
				this.CreateRedirectScript("SetFilter", this.Encode(setFilterEventArgs.FilterExpression));
				return;
			}
			throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationCrossPageError"));
		}

		// Token: 0x0601C5AE RID: 116142 RVA: 0x009AAC19 File Offset: 0x009A8E19
		public void ClearFilter(object sender, EventArgs e)
		{
			this.CreateRedirectScript("ClearFilter", string.Empty);
		}

		// Token: 0x0601C5AF RID: 116143 RVA: 0x009AAC2B File Offset: 0x009A8E2B
		public void NoFilter(object sender, EventArgs e)
		{
		}

		// Token: 0x0601C5B0 RID: 116144 RVA: 0x009AAC2D File Offset: 0x009A8E2D
		public void NoParametersIn(object sender, EventArgs e)
		{
		}

		// Token: 0x0601C5B1 RID: 116145 RVA: 0x009AAC30 File Offset: 0x009A8E30
		public void ParametersInReady(object sender, ParametersInReadyEventArgs paramsInReadyArgs)
		{
			bool flag = false;
			StringBuilder stringBuilder = new StringBuilder();
			if (paramsInReadyArgs == null || paramsInReadyArgs.ParameterValues == null)
			{
				throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationCrossPageError"));
			}
			int num = 0;
			foreach (string text in paramsInReadyArgs.ParameterValues)
			{
				if (!flag && text != null && text != string.Empty)
				{
					flag = true;
				}
				if (num > 0)
				{
					stringBuilder.Append(",");
				}
				num++;
				stringBuilder.Append(this.Encode(text));
			}
			if (flag)
			{
				this.CreateRedirectScript("ParametersInReady", stringBuilder.ToString());
				return;
			}
		}

		// Token: 0x04017942 RID: 96578
		private ParametersInConsumerInitEventArgs _paramInitArgs;

		// Token: 0x04017943 RID: 96579
		private FilterConsumerInitEventArgs _filterInitArgs;

		// Token: 0x04017944 RID: 96580
		private InterfaceProperties _filterInterfaceProps;

		// Token: 0x04017945 RID: 96581
		private InterfaceProperties _paramsInterfaceProps;

		// Token: 0x04017946 RID: 96582
		private ConnectionRunAt _runAt;

		// Token: 0x04017947 RID: 96583
		private bool _isFilter;

		// Token: 0x04017948 RID: 96584
		private bool _isParams;

		// Token: 0x04017949 RID: 96585
		private string _urlBase = string.Empty;

		// Token: 0x0401794A RID: 96586
		private string _connectionID = string.Empty;

		// Token: 0x0401794B RID: 96587
		private SPWebPartManager _manager;

		// Token: 0x0401794C RID: 96588
		private string _interfaceName = string.Empty;

		// Token: 0x0401794D RID: 96589
		private int _qualifier;
	}
}
