using System;
using System.Globalization;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002EBB RID: 11963
	internal class RowFilterTransform : Control, ITransformer, IConnector, IRowConsumer, IFilterProvider
	{
		// Token: 0x170095BD RID: 38333
		// (get) Token: 0x0601CEEE RID: 118510 RVA: 0x009E42EB File Offset: 0x009E24EB
		public string ProviderInterfaceName
		{
			get
			{
				return "Filter_TQ_";
			}
		}

		// Token: 0x170095BE RID: 38334
		// (get) Token: 0x0601CEEF RID: 118511 RVA: 0x009E42F2 File Offset: 0x009E24F2
		public string ConsumerInterfaceName
		{
			get
			{
				return "Row_TQ_";
			}
		}

		// Token: 0x170095BF RID: 38335
		// (get) Token: 0x0601CEF0 RID: 118512 RVA: 0x009E42FC File Offset: 0x009E24FC
		public InterfaceProperties FilterInterface
		{
			get
			{
				if (this._filterInterface == null)
				{
					this._filterInterface = new InterfaceProperties(this.ProviderInterfaceName, "IFilterProvider", 1, ConnectionRunAt.ServerAndClient, this, this.ProviderInterfaceName, string.Empty, string.Empty);
				}
				return this._filterInterface;
			}
		}

		// Token: 0x170095C0 RID: 38336
		// (get) Token: 0x0601CEF1 RID: 118513 RVA: 0x009E4340 File Offset: 0x009E2540
		public InterfaceProperties RowInterface
		{
			get
			{
				if (this._rowInterface == null)
				{
					this._rowInterface = new InterfaceProperties(this.ConsumerInterfaceName, "IRowConsumer", 1, ConnectionRunAt.ServerAndClient, this, this.ConsumerInterfaceName, string.Empty, string.Empty);
				}
				return this._rowInterface;
			}
		}

		// Token: 0x170095C1 RID: 38337
		// (set) Token: 0x0601CEF2 RID: 118514 RVA: 0x009E4384 File Offset: 0x009E2584
		public ConnectionRunAt RunAt
		{
			set
			{
				this._runAt = value;
			}
		}

		// Token: 0x170095C2 RID: 38338
		// (get) Token: 0x0601CEF3 RID: 118515 RVA: 0x009E438D File Offset: 0x009E258D
		// (set) Token: 0x0601CEF4 RID: 118516 RVA: 0x009E4395 File Offset: 0x009E2595
		public int Qualifier
		{
			get
			{
				return this._qualifier;
			}
			set
			{
				this._qualifier = value;
			}
		}

		// Token: 0x0601CEF5 RID: 118517 RVA: 0x009E43A0 File Offset: 0x009E25A0
		public RowFilterTransform(string xformInfo)
		{
			string[] array = xformInfo.Split(new char[] { '=' });
			if (array.Length != 2)
			{
				throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationBadXformPersistence"));
			}
			this._filterFieldName = Connection.Decode(array[0], ConnectionEncoding.XFormEncode);
			this._rowFieldName = Connection.Decode(array[1], ConnectionEncoding.XFormEncode);
		}

		// Token: 0x140000C8 RID: 200
		// (add) Token: 0x0601CEF6 RID: 118518 RVA: 0x009E441C File Offset: 0x009E261C
		// (remove) Token: 0x0601CEF7 RID: 118519 RVA: 0x009E4454 File Offset: 0x009E2654
		public event SetFilterEventHandler SetFilter;

		// Token: 0x140000C9 RID: 201
		// (add) Token: 0x0601CEF8 RID: 118520 RVA: 0x009E448C File Offset: 0x009E268C
		// (remove) Token: 0x0601CEF9 RID: 118521 RVA: 0x009E44C4 File Offset: 0x009E26C4
		public event ClearFilterEventHandler ClearFilter;

		// Token: 0x140000CA RID: 202
		// (add) Token: 0x0601CEFA RID: 118522 RVA: 0x009E44FC File Offset: 0x009E26FC
		// (remove) Token: 0x0601CEFB RID: 118523 RVA: 0x009E4534 File Offset: 0x009E2734
		public event NoFilterEventHandler NoFilter;

		// Token: 0x0601CEFC RID: 118524 RVA: 0x009E456C File Offset: 0x009E276C
		public InterfaceProperties GetInterfacePropertiesByName(string interfaceName)
		{
			if (interfaceName != null)
			{
				if (interfaceName == "Filter_TQ_")
				{
					return this.FilterInterface;
				}
				if (interfaceName == "Row_TQ_")
				{
					return this.RowInterface;
				}
			}
			ULS.ShipAssertTag(943285612U, ULSCat.msoulscat_WSS_WebParts, false, "{0} Invalid Transformer Interface Name", new object[] { interfaceName });
			return null;
		}

		// Token: 0x0601CEFD RID: 118525 RVA: 0x009E45CC File Offset: 0x009E27CC
		public void FilterConsumerInit(object sender, FilterConsumerInitEventArgs filterConsumerInitEventArgs)
		{
			bool flag = false;
			if (filterConsumerInitEventArgs != null && filterConsumerInitEventArgs.FieldList != null)
			{
				int num = filterConsumerInitEventArgs.FieldList.Length;
				for (int i = 0; i < num; i++)
				{
					if (filterConsumerInitEventArgs.FieldList[i] == this._filterFieldName)
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationXformEventArgsMissing"));
			}
		}

		// Token: 0x0601CEFE RID: 118526 RVA: 0x009E4628 File Offset: 0x009E2828
		public void RowProviderInit(object sender, RowProviderInitEventArgs rowProviderInitEventArgs)
		{
			if (rowProviderInitEventArgs == null || rowProviderInitEventArgs.FieldList == null)
			{
				throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationXformEventArgsMissing"));
			}
			int num = rowProviderInitEventArgs.FieldList.Length;
			int num2 = 0;
			while (num2 < num && rowProviderInitEventArgs.FieldList[num2] != this._rowFieldName)
			{
				num2++;
			}
			if (num2 < num)
			{
				this._argumentIndex = num2;
				return;
			}
		}

		// Token: 0x0601CEFF RID: 118527 RVA: 0x009E4688 File Offset: 0x009E2888
		public void RowReady(object sender, RowReadyEventArgs RowReadyEventArgs)
		{
			if (string.Compare(RowReadyEventArgs.SelectionStatus, "Standard", false, CultureInfo.InvariantCulture) == 0 || string.Compare(RowReadyEventArgs.SelectionStatus, "New", false, CultureInfo.InvariantCulture) == 0)
			{
				if (this._argumentIndex != -1)
				{
					SetFilterEventArgs e = new SetFilterEventArgs();
					if (RowReadyEventArgs.Rows != null && RowReadyEventArgs.Rows[0] != null && RowReadyEventArgs.Rows[0][this._argumentIndex] != null)
					{
						e.FilterExpression = "FilterField1=" + SPHttpUtility.UrlKeyValueEncode(this._filterFieldName) + "&FilterValue1=" + SPHttpUtility.UrlKeyValueEncode(Utility.PossibleDateToString(RowReadyEventArgs.Rows[0][this._argumentIndex]));
					}
					else
					{
						e.FilterExpression = "FilterField1=" + SPHttpUtility.UrlKeyValueEncode(this._filterFieldName) + "&FilterValue1=";
					}
					this.SetFilter(this, e);
					return;
				}
				this.NoFilter(this, null);
				return;
			}
			else
			{
				if (string.Compare(RowReadyEventArgs.SelectionStatus, "None", false, CultureInfo.InvariantCulture) == 0)
				{
					this.NoFilter(this, null);
					return;
				}
				throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationXformEventArgsMissing"));
			}
		}

		// Token: 0x0601CF00 RID: 118528 RVA: 0x009E47B1 File Offset: 0x009E29B1
		public ConnectionRunAt CanRunAt()
		{
			return ConnectionRunAt.ServerAndClient;
		}

		// Token: 0x0601CF01 RID: 118529 RVA: 0x009E47B4 File Offset: 0x009E29B4
		public void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
		{
		}

		// Token: 0x0601CF02 RID: 118530 RVA: 0x009E47B6 File Offset: 0x009E29B6
		public void PartCommunicationInit()
		{
			ULS.ShipAssertTag(943285615U, ULSCat.msoulscat_WSS_WebParts, false, "IConnector Phase Functions/Events should never be called on a transformer!", new object[0]);
		}

		// Token: 0x0601CF03 RID: 118531 RVA: 0x009E47D3 File Offset: 0x009E29D3
		public void PartCommunicationMain()
		{
			ULS.ShipAssertTag(943285616U, ULSCat.msoulscat_WSS_WebParts, false, "IConnector Phase Functions/Events should never be called on a transformer!", new object[0]);
		}

		// Token: 0x0601CF04 RID: 118532 RVA: 0x009E47F0 File Offset: 0x009E29F0
		public string GetTransformName()
		{
			return "RowFilterXform";
		}

		// Token: 0x0601CF05 RID: 118533 RVA: 0x009E47F8 File Offset: 0x009E29F8
		public string GetClientSideRegisterScript()
		{
			return string.Concat(new string[]
			{
				"var Filter_TQ_ = new Row2Filter_GetFilter();var Row_TQ_ = new Row2Filter_GetRow(\"Filter_TQ_\", \"",
				SPHttpUtility.EcmaScriptStringLiteralEncode(this._filterFieldName),
				"\", \"",
				SPHttpUtility.EcmaScriptStringLiteralEncode(this._rowFieldName),
				"\");"
			});
		}

		// Token: 0x04018164 RID: 98660
		private const string _providerInterfaceName = "Filter_TQ_";

		// Token: 0x04018165 RID: 98661
		private const string _consumerInterfaceName = "Row_TQ_";

		// Token: 0x04018166 RID: 98662
		private string _filterFieldName = string.Empty;

		// Token: 0x04018167 RID: 98663
		private string _rowFieldName = string.Empty;

		// Token: 0x04018168 RID: 98664
		private int _argumentIndex = -1;

		// Token: 0x04018169 RID: 98665
		private InterfaceProperties _filterInterface;

		// Token: 0x0401816A RID: 98666
		private InterfaceProperties _rowInterface;

		// Token: 0x0401816B RID: 98667
		private ConnectionRunAt _runAt;

		// Token: 0x0401816C RID: 98668
		private int _qualifier;
	}
}
