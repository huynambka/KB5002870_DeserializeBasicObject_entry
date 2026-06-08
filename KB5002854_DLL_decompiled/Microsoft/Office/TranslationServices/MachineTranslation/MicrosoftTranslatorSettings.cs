using System;

namespace Microsoft.Office.TranslationServices.MachineTranslation;

internal sealed class MicrosoftTranslatorSettings
{
	private Func<string> _003Cbacking_store_003EGetAppId;

	private Func<string> _003Cbacking_store_003EGetCategory;

	private Func<int> _003Cbacking_store_003EGetMaxIdleTime;

	private string _003Cbacking_store_003EProxyAddress;

	private string _003Cbacking_store_003EServiceAddress;

	private int _003Cbacking_store_003ETimeoutInSeconds;

	public int TimeoutInSeconds
	{
		get
		{
			return _003Cbacking_store_003ETimeoutInSeconds;
		}
		set
		{
			_003Cbacking_store_003ETimeoutInSeconds = value;
		}
	}

	public string ServiceAddress
	{
		get
		{
			return _003Cbacking_store_003EServiceAddress;
		}
		set
		{
			_003Cbacking_store_003EServiceAddress = value;
		}
	}

	public string ProxyAddress
	{
		get
		{
			return _003Cbacking_store_003EProxyAddress;
		}
		set
		{
			_003Cbacking_store_003EProxyAddress = value;
		}
	}

	public Func<int> GetMaxIdleTime
	{
		get
		{
			return _003Cbacking_store_003EGetMaxIdleTime;
		}
		set
		{
			_003Cbacking_store_003EGetMaxIdleTime = value;
		}
	}

	public Func<string> GetCategory
	{
		get
		{
			return _003Cbacking_store_003EGetCategory;
		}
		set
		{
			_003Cbacking_store_003EGetCategory = value;
		}
	}

	public Func<string> GetAppId
	{
		get
		{
			return _003Cbacking_store_003EGetAppId;
		}
		set
		{
			_003Cbacking_store_003EGetAppId = value;
		}
	}

	public MicrosoftTranslatorSettings()
	{
		_003Cbacking_store_003EGetAppId = null;
		_003Cbacking_store_003EGetCategory = null;
		_003Cbacking_store_003EGetMaxIdleTime = null;
		_003Cbacking_store_003EProxyAddress = null;
		_003Cbacking_store_003EServiceAddress = "https://api.microsofttranslator.com/v2/Soap.svc";
		_003Cbacking_store_003ETimeoutInSeconds = 30;
	}
}
