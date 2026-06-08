using System;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages.Communication;

internal sealed class CrossPageSource : Control, ICrossPageConnector, IConnector, IParametersInConsumer, IFilterConsumer
{
	private ParametersInConsumerInitEventArgs _paramInitArgs;

	private FilterConsumerInitEventArgs _filterInitArgs;

	private InterfaceProperties _filterInterfaceProps;

	private InterfaceProperties _paramsInterfaceProps;

	private ConnectionRunAt _runAt;

	private bool _isFilter;

	private bool _isParams;

	private string _urlBase = string.Empty;

	private string _connectionID = string.Empty;

	private SPWebPartManager _manager;

	private string _interfaceName = string.Empty;

	private int _qualifier;

	public string InterfaceName => _interfaceName;

	public InterfaceProperties FilterInterface
	{
		get
		{
			if (_filterInterfaceProps == null && _isFilter)
			{
				_filterInterfaceProps = new InterfaceProperties(_interfaceName, "IFilterConsumer", 1, ConnectionRunAt.Server, this, null, string.Empty, string.Empty);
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
				_paramsInterfaceProps = new InterfaceProperties(_interfaceName, "IParametersInConsumer", 1, ConnectionRunAt.Server, this, null, string.Empty, string.Empty);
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

	public event FilterConsumerInitEventHandler FilterConsumerInit;

	public event ParametersInConsumerInitEventHandler ParametersInConsumerInit;

	public CrossPageSource(string xmlInitArgs, string urlBase, string connectionID, string myID, string myInterfaceName, int qualifier, SPWebPartManager manager)
	{
		_qualifier = qualifier;
		if (string.IsNullOrEmpty(xmlInitArgs))
		{
			throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationUnrecognizedCrossPageInterface"));
		}
		try
		{
			_filterInitArgs = new FilterConsumerInitEventArgs();
			_isFilter = _filterInitArgs.DeserializeInitEventArgs(xmlInitArgs, ConnectionEncoding.ConnectionEncode);
			if (!_isFilter)
			{
				_filterInitArgs = null;
				_paramInitArgs = new ParametersInConsumerInitEventArgs();
				_isParams = _paramInitArgs.DeserializeInitEventArgs(xmlInitArgs, ConnectionEncoding.ConnectionEncode);
				if (!_isParams)
				{
					_paramInitArgs = null;
				}
			}
		}
		catch (XmlException)
		{
			throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationInvalidInitArgXML"));
		}
		catch (ConnectionFailedException)
		{
			_isFilter = false;
			_filterInitArgs = null;
			_isParams = false;
			_paramInitArgs = null;
		}
		if (!_isFilter && !_isParams)
		{
			throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationUnrecognizedCrossPageInterface"));
		}
		_manager = manager;
		if (_manager != null)
		{
			Uri uri = new Uri(SPAlternateUrl.ContextUri, urlBase);
			if (uri.Query != null && uri.Query.Length > 0)
			{
				throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationUnrecognizedCrossPageInterface"));
			}
		}
		_urlBase = urlBase;
		_connectionID = SPHttpUtility.EcmaScriptStringLiteralEncode(connectionID);
		ID = myID;
		_interfaceName = myInterfaceName;
	}

	public InterfaceProperties GetInterfacePropertiesByName(string interfaceName)
	{
		if (_isFilter && _filterInitArgs != null)
		{
			return FilterInterface;
		}
		if (_isParams && _paramInitArgs != null)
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
		if (_isFilter && _filterInitArgs != null)
		{
			this.FilterConsumerInit(this, _filterInitArgs);
			return;
		}
		if (_isParams && _paramInitArgs != null)
		{
			this.ParametersInConsumerInit(this, _paramInitArgs);
			return;
		}
		throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationCrossPageError"));
	}

	public void PartCommunicationMain()
	{
	}

	private string Encode(string eventArgs)
	{
		string text = eventArgs;
		text = text.Replace("%", Uri.HexEscape('%'));
		text = text.Replace(",", Uri.HexEscape(','));
		text = text.Replace(";", Uri.HexEscape(';'));
		return text.Replace(":", Uri.HexEscape(':'));
	}

	[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
	private void CreateRedirectScript(string eventName, string eventArgs)
	{
		string queryString = "XPage=" + _connectionID + ":" + SPHttpUtility.UrlKeyValueEncode(Encode(eventName)) + ":" + SPHttpUtility.UrlKeyValueEncode(eventArgs);
		Uri uri = new Uri(SPAlternateUrl.GetOriginalUriFromRequest(Context.Request), _urlBase);
		SPUtility.Redirect(uri.AbsoluteUri, SPRedirectFlags.DoNotEncodeUrl, Context, queryString);
	}

	public void SetFilter(object sender, SetFilterEventArgs setFilterEventArgs)
	{
		if (setFilterEventArgs != null)
		{
			CreateRedirectScript("SetFilter", Encode(setFilterEventArgs.FilterExpression));
			return;
		}
		throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationCrossPageError"));
	}

	public void ClearFilter(object sender, EventArgs e)
	{
		CreateRedirectScript("ClearFilter", string.Empty);
	}

	public void NoFilter(object sender, EventArgs e)
	{
	}

	public void NoParametersIn(object sender, EventArgs e)
	{
	}

	public void ParametersInReady(object sender, ParametersInReadyEventArgs paramsInReadyArgs)
	{
		bool flag = false;
		StringBuilder stringBuilder = new StringBuilder();
		if (paramsInReadyArgs != null && paramsInReadyArgs.ParameterValues != null)
		{
			int num = 0;
			string[] parameterValues = paramsInReadyArgs.ParameterValues;
			foreach (string text in parameterValues)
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
				stringBuilder.Append(Encode(text));
			}
			if (flag)
			{
				CreateRedirectScript("ParametersInReady", stringBuilder.ToString());
			}
			return;
		}
		throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationCrossPageError"));
	}
}
