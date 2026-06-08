using System;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ExtensionFunction : IXsltContextFunction
{
	private bool _isImmutable;

	private bool _supportedOnServer;

	private bool _supportedOnClient;

	private SupportedOnClientCallback _supportedOnClientCallback;

	private SupportedOnServerCallback _supportedOnServerCallback;

	private ArgumentsCallback _argumentsCallback;

	private int _minArgs;

	private int _maxArgs;

	private XPathResultType _returnType;

	private XPathResultType[] _argumentTypes;

	private string _clientFunctionName;

	private ExtensionFunctionInvocation _invocation;

	private bool _isExpensiveToInitialize;

	internal bool IsImmutable => _isImmutable;

	internal bool SupportedOnServer
	{
		get
		{
			if (_supportedOnServerCallback != null)
			{
				throw new InvalidOperationException();
			}
			return _supportedOnServer;
		}
	}

	internal bool SupportedOnClient
	{
		get
		{
			if (_supportedOnClientCallback != null)
			{
				throw new InvalidOperationException();
			}
			return _supportedOnClient;
		}
	}

	internal SupportedOnClientCallback SupportedOnClientCallback => _supportedOnClientCallback;

	internal SupportedOnServerCallback SupportedOnServerCallback => _supportedOnServerCallback;

	internal ArgumentsCallback ArgumentsCallback => _argumentsCallback;

	internal string ClientFunctionName => _clientFunctionName;

	int IXsltContextFunction.Minargs => _minArgs;

	int IXsltContextFunction.Maxargs => _maxArgs;

	XPathResultType IXsltContextFunction.ReturnType => _returnType;

	XPathResultType[] IXsltContextFunction.ArgTypes => _argumentTypes;

	internal bool IsExpensiveToInitialize
	{
		get
		{
			return _isExpensiveToInitialize;
		}
		set
		{
			_isExpensiveToInitialize = value;
		}
	}

	internal ExtensionFunction(bool isImmutable, bool supportedOnServer, bool supportedOnClient, int minArgs, int maxArgs, XPathResultType returnType, XPathResultType[] argumentTypes, string clientFunctionName, ExtensionFunctionInvocation invocation)
	{
		_isImmutable = isImmutable;
		_supportedOnServer = supportedOnServer;
		_supportedOnClient = supportedOnClient;
		_minArgs = minArgs;
		_maxArgs = maxArgs;
		_returnType = returnType;
		_argumentTypes = argumentTypes;
		_clientFunctionName = clientFunctionName;
		_invocation = invocation;
	}

	internal ExtensionFunction(bool isImmutable, bool supportedOnServer, SupportedOnClientCallback supportedOnClientCallback, int minArgs, int maxArgs, XPathResultType returnType, XPathResultType[] argumentTypes, string clientFunctionName, ExtensionFunctionInvocation invocation)
	{
		_isImmutable = isImmutable;
		_supportedOnServer = supportedOnServer;
		_supportedOnClientCallback = supportedOnClientCallback;
		_minArgs = minArgs;
		_maxArgs = maxArgs;
		_returnType = returnType;
		_argumentTypes = argumentTypes;
		_clientFunctionName = clientFunctionName;
		_invocation = invocation;
	}

	internal ExtensionFunction(bool isImmutable, SupportedOnServerCallback supportedOnServerCallback, SupportedOnClientCallback supportedOnClientCallback, int minArgs, int maxArgs, XPathResultType returnType, XPathResultType[] argumentTypes, string clientFunctionName, ExtensionFunctionInvocation invocation)
	{
		_isImmutable = isImmutable;
		_supportedOnServerCallback = supportedOnServerCallback;
		_supportedOnClientCallback = supportedOnClientCallback;
		_minArgs = minArgs;
		_maxArgs = maxArgs;
		_returnType = returnType;
		_argumentTypes = argumentTypes;
		_clientFunctionName = clientFunctionName;
		_invocation = invocation;
	}

	internal ExtensionFunction(bool isImmutable, ArgumentsCallback argumentsCallback, bool supportedOnServer, bool supportedOnClient, int minArgs, int maxArgs, XPathResultType returnType, XPathResultType[] argumentTypes, string clientFunctionName, ExtensionFunctionInvocation invocation)
	{
		_isImmutable = isImmutable;
		_supportedOnServer = supportedOnServer;
		_supportedOnClient = supportedOnClient;
		_argumentsCallback = argumentsCallback;
		_minArgs = minArgs;
		_maxArgs = maxArgs;
		_returnType = returnType;
		_argumentTypes = argumentTypes;
		_clientFunctionName = clientFunctionName;
		_invocation = invocation;
	}

	object IXsltContextFunction.Invoke(XsltContext xsltContext, object[] args, XPathNavigator docContext)
	{
		return _invocation(xsltContext, args, docContext);
	}
}
