using System.Runtime.InteropServices;

namespace Microsoft.Office.TranslationServices.MachineTranslation;

internal sealed class TranslationServiceSettings
{
	private LanguageSelector _003Cbacking_store_003ELanguages;

	private bool _003Cbacking_store_003EThrottle;

	private int _003Cbacking_store_003EMaxRequests;

	private bool _003Cbacking_store_003EAutoRetry;

	private int _003Cbacking_store_003ERetries;

	private int _003Cbacking_store_003EMaxWaitMilliseconds;

	public int MaxWaitMilliseconds
	{
		get
		{
			return _003Cbacking_store_003EMaxWaitMilliseconds;
		}
		set
		{
			_003Cbacking_store_003EMaxWaitMilliseconds = value;
		}
	}

	public int Retries
	{
		get
		{
			return _003Cbacking_store_003ERetries;
		}
		set
		{
			_003Cbacking_store_003ERetries = value;
		}
	}

	public bool AutoRetry
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _003Cbacking_store_003EAutoRetry;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_003Cbacking_store_003EAutoRetry = value;
		}
	}

	public int MaxRequests
	{
		get
		{
			return _003Cbacking_store_003EMaxRequests;
		}
		set
		{
			_003Cbacking_store_003EMaxRequests = value;
		}
	}

	public bool Throttle
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return _003Cbacking_store_003EThrottle;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			_003Cbacking_store_003EThrottle = value;
		}
	}

	public LanguageSelector Languages
	{
		get
		{
			return _003Cbacking_store_003ELanguages;
		}
		set
		{
			_003Cbacking_store_003ELanguages = value;
		}
	}

	public TranslationServiceSettings()
	{
		_003Cbacking_store_003ELanguages = null;
		_003Cbacking_store_003EThrottle = true;
		_003Cbacking_store_003EMaxRequests = 5;
		_003Cbacking_store_003EAutoRetry = true;
		_003Cbacking_store_003ERetries = 1;
		_003Cbacking_store_003EMaxWaitMilliseconds = 3000;
	}
}
