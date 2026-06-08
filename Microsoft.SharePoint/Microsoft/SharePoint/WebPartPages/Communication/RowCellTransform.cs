using System;
using System.Globalization;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002EB7 RID: 11959
	internal class RowCellTransform : Control, ITransformer, IConnector, IRowConsumer, ICellProvider
	{
		// Token: 0x170095B6 RID: 38326
		// (get) Token: 0x0601CEBB RID: 118459 RVA: 0x009E3342 File Offset: 0x009E1542
		public string ProviderInterfaceName
		{
			get
			{
				return "Cell_TQ_";
			}
		}

		// Token: 0x170095B7 RID: 38327
		// (get) Token: 0x0601CEBC RID: 118460 RVA: 0x009E3349 File Offset: 0x009E1549
		public string ConsumerInterfaceName
		{
			get
			{
				return "Row_TQ_";
			}
		}

		// Token: 0x170095B8 RID: 38328
		// (get) Token: 0x0601CEBD RID: 118461 RVA: 0x009E3350 File Offset: 0x009E1550
		public InterfaceProperties CellInterface
		{
			get
			{
				if (this._cellInterface == null)
				{
					this._cellInterface = new InterfaceProperties(this.ProviderInterfaceName, "ICellProvider", 1, ConnectionRunAt.ServerAndClient, this, this.ProviderInterfaceName, string.Empty, string.Empty);
				}
				return this._cellInterface;
			}
		}

		// Token: 0x170095B9 RID: 38329
		// (get) Token: 0x0601CEBE RID: 118462 RVA: 0x009E3394 File Offset: 0x009E1594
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

		// Token: 0x170095BA RID: 38330
		// (set) Token: 0x0601CEBF RID: 118463 RVA: 0x009E33D8 File Offset: 0x009E15D8
		public ConnectionRunAt RunAt
		{
			set
			{
				this._runAt = value;
			}
		}

		// Token: 0x170095BB RID: 38331
		// (get) Token: 0x0601CEC0 RID: 118464 RVA: 0x009E33E1 File Offset: 0x009E15E1
		// (set) Token: 0x0601CEC1 RID: 118465 RVA: 0x009E33E9 File Offset: 0x009E15E9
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

		// Token: 0x0601CEC2 RID: 118466 RVA: 0x009E33F2 File Offset: 0x009E15F2
		public RowCellTransform(string xformInfo)
		{
			this._field = Connection.Decode(xformInfo, ConnectionEncoding.XFormEncode);
		}

		// Token: 0x140000C4 RID: 196
		// (add) Token: 0x0601CEC3 RID: 118467 RVA: 0x009E3414 File Offset: 0x009E1614
		// (remove) Token: 0x0601CEC4 RID: 118468 RVA: 0x009E344C File Offset: 0x009E164C
		public event CellProviderInitEventHandler CellProviderInit;

		// Token: 0x140000C5 RID: 197
		// (add) Token: 0x0601CEC5 RID: 118469 RVA: 0x009E3484 File Offset: 0x009E1684
		// (remove) Token: 0x0601CEC6 RID: 118470 RVA: 0x009E34BC File Offset: 0x009E16BC
		public event CellReadyEventHandler CellReady;

		// Token: 0x0601CEC7 RID: 118471 RVA: 0x009E34F4 File Offset: 0x009E16F4
		public InterfaceProperties GetInterfacePropertiesByName(string interfaceName)
		{
			if (interfaceName != null)
			{
				if (interfaceName == "Cell_TQ_")
				{
					return this.CellInterface;
				}
				if (interfaceName == "Row_TQ_")
				{
					return this.RowInterface;
				}
			}
			ULS.ShipAssertTag(943285603U, ULSCat.msoulscat_WSS_WebParts, false, "{0} Invalid Transformer Interface Name", new object[] { interfaceName });
			return null;
		}

		// Token: 0x0601CEC8 RID: 118472 RVA: 0x009E3554 File Offset: 0x009E1754
		public void RowProviderInit(object sender, RowProviderInitEventArgs rowProviderInitEventArgs)
		{
			if (rowProviderInitEventArgs.FieldList == null)
			{
				throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationXformEventArgsMissing"));
			}
			int num = rowProviderInitEventArgs.FieldList.Length;
			int num2 = 0;
			while (num2 < num && rowProviderInitEventArgs.FieldList[num2] != this._field)
			{
				num2++;
			}
			if (num2 < num)
			{
				this._argumentIndex = num2;
				CellProviderInitEventArgs e = new CellProviderInitEventArgs();
				e.FieldName = rowProviderInitEventArgs.FieldList[this._argumentIndex];
				if (rowProviderInitEventArgs.FieldDisplayList != null && rowProviderInitEventArgs.FieldDisplayList.Length > this._argumentIndex)
				{
					e.FieldDisplayName = rowProviderInitEventArgs.FieldDisplayList[this._argumentIndex];
				}
				this.CellProviderInit(sender, e);
				return;
			}
			throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationXformEventArgsMissing"));
		}

		// Token: 0x0601CEC9 RID: 118473 RVA: 0x009E3614 File Offset: 0x009E1814
		public void RowReady(object sender, RowReadyEventArgs rowReadyEventArgs)
		{
			CellReadyEventArgs e = new CellReadyEventArgs();
			e.Cell = null;
			if ((string.Compare(rowReadyEventArgs.SelectionStatus, "Standard", false, CultureInfo.InvariantCulture) == 0 || string.Compare(rowReadyEventArgs.SelectionStatus, "New", false, CultureInfo.InvariantCulture) == 0) && rowReadyEventArgs.Rows != null && rowReadyEventArgs.Rows[0] != null)
			{
				e.Cell = rowReadyEventArgs.Rows[0][this._argumentIndex];
			}
			this.CellReady(this, e);
		}

		// Token: 0x0601CECA RID: 118474 RVA: 0x009E3696 File Offset: 0x009E1896
		public void CellConsumerInit(object sender, CellConsumerInitEventArgs cellConsumerInitEventArgs)
		{
		}

		// Token: 0x0601CECB RID: 118475 RVA: 0x009E3698 File Offset: 0x009E1898
		public ConnectionRunAt CanRunAt()
		{
			return ConnectionRunAt.ServerAndClient;
		}

		// Token: 0x0601CECC RID: 118476 RVA: 0x009E369B File Offset: 0x009E189B
		public void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
		{
		}

		// Token: 0x0601CECD RID: 118477 RVA: 0x009E369D File Offset: 0x009E189D
		public void PartCommunicationInit()
		{
			ULS.ShipAssertTag(943285608U, ULSCat.msoulscat_WSS_WebParts, false, "IConnector Phase Functions/Events should never be called on a transformer!", new object[0]);
		}

		// Token: 0x0601CECE RID: 118478 RVA: 0x009E36BA File Offset: 0x009E18BA
		public void PartCommunicationMain()
		{
			ULS.ShipAssertTag(943285609U, ULSCat.msoulscat_WSS_WebParts, false, "IConnector Phase Functions/Events should never be called on a transformer!", new object[0]);
		}

		// Token: 0x0601CECF RID: 118479 RVA: 0x009E36D7 File Offset: 0x009E18D7
		public string GetTransformName()
		{
			return "RowCellXform";
		}

		// Token: 0x0601CED0 RID: 118480 RVA: 0x009E36E0 File Offset: 0x009E18E0
		public string GetClientSideRegisterScript()
		{
			return "var Cell_TQ_ = new Row2Cell_GetCell();var Row_TQ_ = new Row2Cell_GetRow(\"Cell_TQ_\", \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(this._field) + "\");";
		}

		// Token: 0x04018138 RID: 98616
		private const string _providerInterfaceName = "Cell_TQ_";

		// Token: 0x04018139 RID: 98617
		private const string _consumerInterfaceName = "Row_TQ_";

		// Token: 0x0401813A RID: 98618
		private string _field = string.Empty;

		// Token: 0x0401813B RID: 98619
		private int _argumentIndex;

		// Token: 0x0401813C RID: 98620
		private InterfaceProperties _cellInterface;

		// Token: 0x0401813D RID: 98621
		private InterfaceProperties _rowInterface;

		// Token: 0x0401813E RID: 98622
		private ConnectionRunAt _runAt;

		// Token: 0x0401813F RID: 98623
		private int _qualifier;
	}
}
