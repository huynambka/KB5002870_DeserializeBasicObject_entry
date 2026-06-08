using System.Globalization;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages.Communication;

internal class RowFilterTransform : Control, ITransformer, IConnector, IRowConsumer, IFilterProvider
{
	private const string _providerInterfaceName = "Filter_TQ_";

	private const string _consumerInterfaceName = "Row_TQ_";

	private string _filterFieldName = string.Empty;

	private string _rowFieldName = string.Empty;

	private int _argumentIndex = -1;

	private InterfaceProperties _filterInterface;

	private InterfaceProperties _rowInterface;

	private ConnectionRunAt _runAt;

	private int _qualifier;

	public string ProviderInterfaceName => "Filter_TQ_";

	public string ConsumerInterfaceName => "Row_TQ_";

	public InterfaceProperties FilterInterface
	{
		get
		{
			if (_filterInterface == null)
			{
				_filterInterface = new InterfaceProperties(ProviderInterfaceName, "IFilterProvider", 1, ConnectionRunAt.ServerAndClient, this, ProviderInterfaceName, string.Empty, string.Empty);
			}
			return _filterInterface;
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

	public event SetFilterEventHandler SetFilter;

	public event ClearFilterEventHandler ClearFilter;

	public event NoFilterEventHandler NoFilter;

	public RowFilterTransform(string xformInfo)
	{
		string[] array = null;
		array = xformInfo.Split('=');
		if (array.Length != 2)
		{
			throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationBadXformPersistence"));
		}
		_filterFieldName = Connection.Decode(array[0], ConnectionEncoding.XFormEncode);
		_rowFieldName = Connection.Decode(array[1], ConnectionEncoding.XFormEncode);
	}

	public InterfaceProperties GetInterfacePropertiesByName(string interfaceName)
	{
		switch (interfaceName)
		{
		case "Filter_TQ_":
			return FilterInterface;
		case "Row_TQ_":
			return RowInterface;
		default:
			ULS.ShipAssertTag(943285612u, ULSCat.msoulscat_WSS_WebParts, false, "{0} Invalid Transformer Interface Name", interfaceName);
			return null;
		}
	}

	public void FilterConsumerInit(object sender, FilterConsumerInitEventArgs filterConsumerInitEventArgs)
	{
		bool flag = false;
		if (filterConsumerInitEventArgs != null && filterConsumerInitEventArgs.FieldList != null)
		{
			int num = filterConsumerInitEventArgs.FieldList.Length;
			for (int i = 0; i < num; i++)
			{
				if (filterConsumerInitEventArgs.FieldList[i] == _filterFieldName)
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

	public void RowProviderInit(object sender, RowProviderInitEventArgs rowProviderInitEventArgs)
	{
		if (rowProviderInitEventArgs != null && rowProviderInitEventArgs.FieldList != null)
		{
			int num = rowProviderInitEventArgs.FieldList.Length;
			int i;
			for (i = 0; i < num && rowProviderInitEventArgs.FieldList[i] != _rowFieldName; i++)
			{
			}
			if (i < num)
			{
				_argumentIndex = i;
			}
			return;
		}
		throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationXformEventArgsMissing"));
	}

	public void RowReady(object sender, RowReadyEventArgs RowReadyEventArgs)
	{
		if (string.Compare(RowReadyEventArgs.SelectionStatus, "Standard", ignoreCase: false, CultureInfo.InvariantCulture) == 0 || string.Compare(RowReadyEventArgs.SelectionStatus, "New", ignoreCase: false, CultureInfo.InvariantCulture) == 0)
		{
			if (_argumentIndex != -1)
			{
				SetFilterEventArgs e = new SetFilterEventArgs();
				if (RowReadyEventArgs.Rows != null && RowReadyEventArgs.Rows[0] != null && RowReadyEventArgs.Rows[0][_argumentIndex] != null)
				{
					e.FilterExpression = "FilterField1=" + SPHttpUtility.UrlKeyValueEncode(_filterFieldName) + "&FilterValue1=" + SPHttpUtility.UrlKeyValueEncode(Utility.PossibleDateToString(RowReadyEventArgs.Rows[0][_argumentIndex]));
				}
				else
				{
					e.FilterExpression = "FilterField1=" + SPHttpUtility.UrlKeyValueEncode(_filterFieldName) + "&FilterValue1=";
				}
				this.SetFilter(this, e);
			}
			else
			{
				this.NoFilter(this, null);
			}
		}
		else
		{
			if (string.Compare(RowReadyEventArgs.SelectionStatus, "None", ignoreCase: false, CultureInfo.InvariantCulture) != 0)
			{
				throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationXformEventArgsMissing"));
			}
			this.NoFilter(this, null);
		}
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
		ULS.ShipAssertTag(943285615u, ULSCat.msoulscat_WSS_WebParts, false, "IConnector Phase Functions/Events should never be called on a transformer!");
	}

	public void PartCommunicationMain()
	{
		ULS.ShipAssertTag(943285616u, ULSCat.msoulscat_WSS_WebParts, false, "IConnector Phase Functions/Events should never be called on a transformer!");
	}

	public string GetTransformName()
	{
		return "RowFilterXform";
	}

	public string GetClientSideRegisterScript()
	{
		return "var Filter_TQ_ = new Row2Filter_GetFilter();var Row_TQ_ = new Row2Filter_GetRow(\"Filter_TQ_\", \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(_filterFieldName) + "\", \"" + SPHttpUtility.EcmaScriptStringLiteralEncode(_rowFieldName) + "\");";
	}
}
