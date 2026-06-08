using System;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Xml.XPath;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class WebServiceConnectionHost : WebServiceConnection
{
	private DataAdapter _dataAdapter;

	private Solution _solution;

	public override string Name => _dataAdapter.Name;

	public override Uri WsdlUrl
	{
		get
		{
			Uri wsdlUrl = null;
			OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DataAdapterExceptionFilter, delegate
			{
				if (_dataAdapter is DataAdapterWebServiceQuery)
				{
					wsdlUrl = ((DataAdapterWebServiceQuery)_dataAdapter).WsdlUrl;
				}
				else
				{
					if (!(_dataAdapter is DataAdapterWebServiceSubmit))
					{
						throw new InvalidCastException();
					}
					wsdlUrl = ((DataAdapterWebServiceSubmit)_dataAdapter).WsdlUrl;
				}
			});
			return wsdlUrl;
		}
	}

	public override Uri SoapAction
	{
		get
		{
			Uri soapAction = null;
			OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DataAdapterExceptionFilter, delegate
			{
				if (_dataAdapter is DataAdapterWebServiceQuery)
				{
					soapAction = ((DataAdapterWebServiceQuery)_dataAdapter).SoapAction;
				}
				else
				{
					if (!(_dataAdapter is DataAdapterWebServiceSubmit))
					{
						throw new InvalidCastException();
					}
					soapAction = ((DataAdapterWebServiceSubmit)_dataAdapter).SoapAction;
				}
			});
			return soapAction;
		}
		set
		{
			OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DataAdapterExceptionFilter, delegate
			{
				if (_dataAdapter is DataAdapterWebServiceQuery)
				{
					((DataAdapterWebServiceQuery)_dataAdapter).SoapAction = value;
				}
				else
				{
					if (!(_dataAdapter is DataAdapterWebServiceSubmit))
					{
						throw new InvalidCastException();
					}
					((DataAdapterWebServiceSubmit)_dataAdapter).SoapAction = value;
				}
			});
		}
	}

	public override Uri ServiceUrl
	{
		get
		{
			Uri serviceUrl = null;
			OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DataAdapterExceptionFilter, delegate
			{
				if (_dataAdapter is DataAdapterWebServiceQuery)
				{
					serviceUrl = ((DataAdapterWebServiceQuery)_dataAdapter).ServiceUrl;
				}
				else
				{
					if (!(_dataAdapter is DataAdapterWebServiceSubmit))
					{
						throw new InvalidCastException();
					}
					serviceUrl = ((DataAdapterWebServiceSubmit)_dataAdapter).ServiceUrl;
				}
			});
			return serviceUrl;
		}
		set
		{
			OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DataAdapterExceptionFilter, delegate
			{
				if (_dataAdapter is DataAdapterWebServiceQuery)
				{
					((DataAdapterWebServiceQuery)_dataAdapter).ServiceUrl = value;
				}
				else
				{
					if (!(_dataAdapter is DataAdapterWebServiceSubmit))
					{
						throw new InvalidCastException();
					}
					((DataAdapterWebServiceSubmit)_dataAdapter).ServiceUrl = value;
				}
			});
		}
	}

	public override int Timeout
	{
		get
		{
			int timeout = 0;
			OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DataAdapterExceptionFilter, delegate
			{
				if (_dataAdapter is DataAdapterWebServiceQuery)
				{
					timeout = ((DataAdapterWebServiceQuery)_dataAdapter).Timeout;
				}
				else
				{
					if (!(_dataAdapter is DataAdapterWebServiceSubmit))
					{
						throw new InvalidCastException();
					}
					timeout = ((DataAdapterWebServiceSubmit)_dataAdapter).Timeout;
				}
			});
			return timeout;
		}
		set
		{
			OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DataAdapterExceptionFilter, delegate
			{
				if (_dataAdapter is DataAdapterWebServiceQuery)
				{
					((DataAdapterWebServiceQuery)_dataAdapter).Timeout = value;
				}
				else
				{
					if (!(_dataAdapter is DataAdapterWebServiceSubmit))
					{
						throw new InvalidCastException();
					}
					((DataAdapterWebServiceSubmit)_dataAdapter).Timeout = value;
				}
			});
		}
	}

	internal WebServiceConnectionHost(DataAdapter dataAdapter)
	{
		_dataAdapter = dataAdapter;
		if (_dataAdapter is DataAdapterWebServiceQuery)
		{
			_solution = ((DataAdapterWebServiceQuery)_dataAdapter).Document.Solution;
			return;
		}
		if (_dataAdapter is DataAdapterWebServiceSubmit)
		{
			_solution = ((DataAdapterWebServiceSubmit)_dataAdapter).Document.Solution;
			return;
		}
		throw new InvalidCastException();
	}

	public override void Execute()
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DataAdapterExceptionFilter, delegate
		{
			_dataAdapter.Execute();
		});
	}

	public override void Execute(XPathNavigator input, XPathNavigator output, XPathNavigator errors)
	{
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DataAdapterExceptionFilter, delegate
		{
			if (_dataAdapter is DataAdapterWebServiceQuery)
			{
				((DataAdapterWebServiceQuery)_dataAdapter).Execute(XPathNavigatorHost.UnWrap(input), XPathNavigatorHost.UnWrap(output), XPathNavigatorHost.UnWrap(errors));
			}
			else
			{
				if (!(_dataAdapter is DataAdapterWebServiceSubmit))
				{
					throw new InvalidCastException();
				}
				((DataAdapterWebServiceSubmit)_dataAdapter).Execute(XPathNavigatorHost.UnWrap(input), XPathNavigatorHost.UnWrap(output), XPathNavigatorHost.UnWrap(errors));
			}
		});
	}

	public override XPathNavigator GenerateDataSetDiffGram()
	{
		XPathNavigator navigator = null;
		OMSecurityContext.ExecuteOMCall(_solution, SecurityLevel.Domain, OMExceptionManager.DataAdapterExceptionFilter, delegate
		{
			if (_dataAdapter is DataAdapterWebServiceQuery)
			{
				navigator = ((DataAdapterWebServiceQuery)_dataAdapter).GenerateDataSetDiffGram();
			}
			else
			{
				if (!(_dataAdapter is DataAdapterWebServiceSubmit))
				{
					throw new InvalidCastException();
				}
				navigator = ((DataAdapterWebServiceSubmit)_dataAdapter).GenerateDataSetDiffGram();
			}
		});
		return XPathNavigatorHost.Wrap(navigator, _solution);
	}
}
