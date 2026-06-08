using System.Globalization;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages.Communication;

internal class RowCellTransform : Control, ITransformer, IConnector, IRowConsumer, ICellProvider
{
	private const string _providerInterfaceName = "Cell_TQ_";

	private const string _consumerInterfaceName = "Row_TQ_";

	private string _field = string.Empty;

	private int _argumentIndex;

	private InterfaceProperties _cellInterface;

	private InterfaceProperties _rowInterface;

	private ConnectionRunAt _runAt;

	private int _qualifier;

	public string ProviderInterfaceName => "Cell_TQ_";

	public string ConsumerInterfaceName => "Row_TQ_";

	public InterfaceProperties CellInterface
	{
		get
		{
			if (_cellInterface == null)
			{
				_cellInterface = new InterfaceProperties(ProviderInterfaceName, "ICellProvider", 1, ConnectionRunAt.ServerAndClient, this, ProviderInterfaceName, string.Empty, string.Empty);
			}
			return _cellInterface;
		}
	}

	public InterfaceProperties RowInterface
	{
		get
		{
			if (_rowInterface == null)
			{
				_rowInterface = new InterfaceProperties(ConsumerInterfaceName, "IRowConsumer", 1, ConnectionRunAt.ServerAndClient, this, ConsumerInterfaceName, string.Empty, string.Empty);
			}
			return _rowInterface;
		}
	}

	public ConnectionRunAt RunAt
	{
		set
		{
			_runAt = value;
		}
	}

	public int Qualifier
	{
		get
		{
			return _qualifier;
		}
		set
		{
			_qualifier = value;
		}
	}

	public event CellProviderInitEventHandler CellProviderInit;

	public event CellReadyEventHandler CellReady;

	public RowCellTransform(string xformInfo)
	{
		_field = Connection.Decode(xformInfo, ConnectionEncoding.XFormEncode);
	}

	public InterfaceProperties GetInterfacePropertiesByName(string interfaceName)
	{
		switch (interfaceName)
		{
		case "Cell_TQ_":
			return CellInterface;
		case "Row_TQ_":
			return RowInterface;
		default:
			ULS.ShipAssertTag(943285603u, ULSCat.msoulscat_WSS_WebParts, false, "{0} Invalid Transformer Interface Name", interfaceName);
			return null;
		}
	}

	public void RowProviderInit(object sender, RowProviderInitEventArgs rowProviderInitEventArgs)
	{
		if (rowProviderInitEventArgs.FieldList != null)
		{
			int num = rowProviderInitEventArgs.FieldList.Length;
			int i;
			for (i = 0; i < num && rowProviderInitEventArgs.FieldList[i] != _field; i++)
			{
			}
			if (i < num)
			{
				_argumentIndex = i;
				CellProviderInitEventArgs e = new CellProviderInitEventArgs();
				e.FieldName = rowProviderInitEventArgs.FieldList[_argumentIndex];
				if (rowProviderInitEventArgs.FieldDisplayList != null && rowProviderInitEventArgs.FieldDisplayList.Length > _argumentIndex)
				{
					e.FieldDisplayName = rowProviderInitEventArgs.FieldDisplayList[_argumentIndex];
				}
				this.CellProviderInit(sender, e);
				return;
			}
			throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationXformEventArgsMissing"));
		}
		throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationXformEventArgsMissing"));
	}

	public void RowReady(object sender, RowReadyEventArgs rowReadyEventArgs)
	{
		CellReadyEventArgs e = new CellReadyEventArgs();
		e.Cell = null;
		if ((string.Compare(rowReadyEventArgs.SelectionStatus, "Standard", ignoreCase: false, CultureInfo.InvariantCulture) == 0 || string.Compare(rowReadyEventArgs.SelectionStatus, "New", ignoreCase: false, CultureInfo.InvariantCulture) == 0) && rowReadyEventArgs.Rows != null && rowReadyEventArgs.Rows[0] != null)
		{
			e.Cell = rowReadyEventArgs.Rows[0][_argumentIndex];
		}
		this.CellReady(this, e);
	}

	public void CellConsumerInit(object sender, CellConsumerInitEventArgs cellConsumerInitEventArgs)
	{
	}

	public ConnectionRunAt CanRunAt()
	{
		return ConnectionRunAt.ServerAndClient;
	}

	public void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
	{
	}

	public void PartCommunicationInit()
	{
		ULS.ShipAssertTag(943285608u, ULSCat.msoulscat_WSS_WebParts, false, "IConnector Phase Functions/Events should never be called on a transformer!");
	}

	public void PartCommunicationMain()
	{
		ULS.ShipAssertTag(943285609u, ULSCat.msoulscat_WSS_WebParts, false, "IConnector Phase Functions/Events should never be called on a transformer!");
	}

	public string GetTransformName()
	{
		return "RowCellXform";
	}

	public string GetClientSideRegisterScript()
	{
		return "var Cell_TQ_ = new Row2Cell_GetCell();var Row_TQ_ = new Row2Cell_GetRow(\"Cell_TQ_\", \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(_field) + "\");";
	}
}
