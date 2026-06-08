using System;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages.Communication;

internal sealed class CrossPageTarget : Control, ICrossPageConnector, IConnector, IParametersInProvider, IFilterProvider
{
	private ParametersInReadyEventArgs _paramReadyArgs;

	private SetFilterEventArgs _setFilterArgs;

	private InterfaceProperties _filterInterfaceProps;

	private InterfaceProperties _paramsInterfaceProps;

	private ConnectionRunAt _runAt;

	private bool _isFilter;

	private bool _isParams;

	private SPWebPartManager _manager;

	private string _eventName = string.Empty;

	private string _interfaceName = string.Empty;

	private string _connectionID = string.Empty;

	private int _qualifier;

	public string InterfaceName => _interfaceName;

	public InterfaceProperties FilterInterface
	{
		get
		{
			if (_filterInterfaceProps == null && _isFilter)
			{
				_filterInterfaceProps = new InterfaceProperties(_interfaceName, "IFilterProvider", 1, ConnectionRunAt.Server, this, null, string.Empty, string.Empty);
			}
			return _filterInterfaceProps;
		}
	}

	public InterfaceProperties ParametersInInterface
	{
		get
		{
			if (_paramsInterfaceProps == null && _isParams)
			{
				_paramsInterfaceProps = new InterfaceProperties(_interfaceName, "IParametersInProvider", 1, ConnectionRunAt.Server, this, null, string.Empty, string.Empty);
			}
			return _paramsInterfaceProps;
		}
	}

	public ConnectionRunAt RunAt
	{
		get
		{
			return _runAt;
		}
		set
		{
			_runAt = value;
		}
	}

	public event SetFilterEventHandler SetFilter;

	public event ClearFilterEventHandler ClearFilter;

	public event NoFilterEventHandler NoFilter;

	public event ParametersInReadyEventHandler ParametersInReady;

	public event NoParametersInEventHandler NoParametersIn;

	public CrossPageTarget(string eventName, string eventArgs, string connectionID, string interfaceType, string myID, string myInterfaceName, int qualifier, SPWebPartManager manager)
	{
		_qualifier = qualifier;
		_connectionID = SPHttpUtility.EcmaScriptStringLiteralEncode(connectionID);
		if (manager == null || string.IsNullOrEmpty(myID) || string.IsNullOrEmpty(myInterfaceName))
		{
			throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationCrossPageError"));
		}
		_eventName = eventName;
		ID = myID;
		_interfaceName = myInterfaceName;
		_manager = manager;
		if (interfaceType == "IFilterProvider")
		{
			switch (eventName)
			{
			case "SetFilter":
			case "NoFilter":
			case "ClearFilter":
				if (eventName == "SetFilter")
				{
					_setFilterArgs = new SetFilterEventArgs();
					_setFilterArgs.FilterExpression = Decode(_manager.Page.Server.UrlDecode(eventArgs));
				}
				_isFilter = true;
				return;
			}
		}
		if (interfaceType == "IParametersInProvider" && (eventName == "ParametersInReady" || eventName == "NoParametersIn"))
		{
			_paramReadyArgs = new ParametersInReadyEventArgs();
			_paramReadyArgs.ParameterValues = _manager.Page.Server.UrlDecode(eventArgs).Split(',');
			for (int i = 0; i < _paramReadyArgs.ParameterValues.Length; i++)
			{
				_paramReadyArgs.ParameterValues[i] = Decode(_paramReadyArgs.ParameterValues[i]);
			}
			_isParams = true;
			return;
		}
		throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationUnrecognizedCrossPageInterface"));
	}

	public CrossPageTarget(string connectionID, string interfaceType, string myID, string myInterfaceName)
	{
		_connectionID = connectionID;
		if (myInterfaceName == null || myInterfaceName == string.Empty || myID == null || myID == string.Empty)
		{
			throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationCrossPageError"));
		}
		if (interfaceType == "IFilterProvider")
		{
			_isFilter = true;
		}
		if (interfaceType == "IParametersInProvider")
		{
			_isParams = true;
		}
		ID = myID;
		_interfaceName = myInterfaceName;
	}

	public InterfaceProperties GetInterfacePropertiesByName(string interfaceName)
	{
		if (_isFilter)
		{
			return FilterInterface;
		}
		if (_isParams)
		{
			return ParametersInInterface;
		}
		throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationCrossPageError"));
	}

	public ConnectionRunAt CanRunAt()
	{
		return ConnectionRunAt.Server;
	}

	public void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
	{
		RunAt = runAt;
	}

	public void PartCommunicationInit()
	{
	}

	public void PartCommunicationMain()
	{
		if (_isFilter)
		{
			if (_eventName == "SetFilter" && _setFilterArgs != null)
			{
				this.SetFilter(this, _setFilterArgs);
				return;
			}
			if (_eventName == "NoFilter")
			{
				this.NoFilter(this, null);
				return;
			}
			if (_eventName == "ClearFilter")
			{
				this.ClearFilter(this, null);
				return;
			}
			throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationUnrecognizedCrossPageInterface"));
		}
		if (_isParams)
		{
			if (_eventName == "ParametersInReady" && _paramReadyArgs != null)
			{
				this.ParametersInReady(this, _paramReadyArgs);
				return;
			}
			if (_eventName == "NoParametersIn")
			{
				this.NoParametersIn(this, null);
				return;
			}
			throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationUnrecognizedCrossPageInterface"));
		}
		throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationCrossPageError"));
	}

	private string Decode(string eventArgs)
	{
		string text = eventArgs;
		text = text.Replace(Uri.HexEscape(':'), ":");
		text = text.Replace(Uri.HexEscape(';'), ";");
		text = text.Replace(Uri.HexEscape(','), ",");
		return text.Replace(Uri.HexEscape('%'), "%");
	}

	public void FilterConsumerInit(object sender, FilterConsumerInitEventArgs filterConsumerInitEventArgs)
	{
	}

	public void ParametersInConsumerInit(object sender, ParametersInConsumerInitEventArgs parametersInConsumerInitEventArgs)
	{
	}
}
