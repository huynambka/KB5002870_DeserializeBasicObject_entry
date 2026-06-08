using System;
using System.Net;
using System.Runtime.InteropServices;
using System.ServiceModel;

namespace Microsoft.Office.TranslationServices.MachineTranslation;

internal sealed class MicrosoftTranslator : IMachineTranslationServiceProxy
{
	private LanguageServiceClient m_service = null;

	private bool m_aborted = false;

	private Func<string> m_getAppId = settings.GetAppId;

	private Func<string> m_getCategory = settings.GetCategory;

	private Func<int> m_getMaxIdleTime = settings.GetMaxIdleTime;

	private string m_proxyAddress = settings.ProxyAddress;

	private string m_serviceAddress = settings.ServiceAddress;

	private int m_timeout = settings.TimeoutInSeconds;

	private int m_maxSegmentLength = 2000;

	public virtual int MaxSegmentLength => m_maxSegmentLength;

	public MicrosoftTranslator(MicrosoftTranslatorSettings settings)
	{
	}

	public void Connect()
	{
		BasicHttpBinding basicHttpBinding = null;
		Uri uri = null;
		object[] array = null;
		CommunicationException ex = null;
		TimeoutException ex2 = null;
		Exception ex3 = null;
		try
		{
			basicHttpBinding = null;
			uri = new Uri(m_serviceAddress);
			basicHttpBinding = ((string.CompareOrdinal(uri.Scheme, "https") != 0) ? new BasicHttpBinding(BasicHttpSecurityMode.None) : new BasicHttpBinding(BasicHttpSecurityMode.Transport));
			TimeSpan timeSpan = TimeSpan.FromSeconds(m_timeout);
			TimeSpan timeSpan2 = timeSpan;
			basicHttpBinding.CloseTimeout = timeSpan;
			basicHttpBinding.OpenTimeout = timeSpan;
			basicHttpBinding.ReceiveTimeout = timeSpan;
			basicHttpBinding.SendTimeout = timeSpan;
			if (m_proxyAddress != null)
			{
				basicHttpBinding.UseDefaultWebProxy = false;
				basicHttpBinding.ProxyAddress = new Uri(m_proxyAddress);
			}
			array = new object[2] { m_serviceAddress, null };
			string proxyAddress = m_proxyAddress;
			string text = ((proxyAddress == null) ? "Default" : proxyAddress);
			array[1] = text;
			Log.TraceTag(313423u, Log.Category.MachineTranslation, Log.Level.Info, "MicrosoftTranslator: Connecting to {0} through proxy {1}", array);
			m_service = new LanguageServiceClient(basicHttpBinding, new EndpointAddress(m_serviceAddress));
		}
		catch (CommunicationException ex4)
		{
			Log.TraceTag(data: new object[1] { ex4 }, tag: 303520u, category: Log.Category.MachineTranslation, level: Log.Level.Info, formatString: "MicrosoftTranslator: Error encountered: {0}");
			throw new ServiceUnavailableException(ex4, ServiceUnavailableReason.ConnectionFailed);
		}
		catch (TimeoutException ex5)
		{
			Log.TraceTag(data: new object[1] { ex5 }, tag: 303521u, category: Log.Category.MachineTranslation, level: Log.Level.Info, formatString: "MicrosoftTranslator: Error encountered: {0}");
			throw new ServiceUnavailableException(ex5, ServiceUnavailableReason.ConnectionTimedOut);
		}
		catch (Exception ex6)
		{
			Log.TraceTag(data: new object[1] { ex6 }, tag: 25731657u, category: Log.Category.MachineTranslation, level: Log.Level.Info, formatString: "MicrosoftTranslator.Connect: Unknown exception occurred: {0}");
			throw ex6;
		}
	}

	public void Disconnect()
	{
		Exception ex = null;
		if (m_service.State != CommunicationState.Opened)
		{
			_ = m_service.State;
		}
		_ = new object[0];
		_ = Log.Category.MachineTranslation;
		if (m_service.State == CommunicationState.Opened)
		{
			try
			{
				m_service.Close();
				return;
			}
			catch (CommunicationException)
			{
				Log.TraceTag(25731658u, Log.Category.MachineTranslation, Log.Level.Info, "MicrosoftTranslator.Disconnect: CommunicationException");
				m_service.Abort();
				return;
			}
			catch (TimeoutException)
			{
				Log.TraceTag(25731659u, Log.Category.MachineTranslation, Log.Level.Info, "MicrosoftTranslator.Disconnect: TimeoutException");
				m_service.Abort();
				return;
			}
			catch (Exception ex4)
			{
				Log.TraceTag(data: new object[1] { ex4 }, tag: 25731660u, category: Log.Category.MachineTranslation, level: Log.Level.Info, formatString: "MicrosoftTranslator.Disconnect: Unknown exception occurred: {0}");
				throw ex4;
			}
		}
		if (m_service.State == CommunicationState.Faulted)
		{
			Log.TraceTag(25731661u, Log.Category.MachineTranslation, Log.Level.Info, "MicrosoftTranslator.Disconnect: State Faulted");
			m_service.Abort();
		}
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool CheckConnection()
	{
		return m_service.State == CommunicationState.Opened;
	}

	public string[] GetSupportedLanguages()
	{
		FaultException ex = null;
		CommunicationException ex2 = null;
		TimeoutException ex3 = null;
		Exception ex4 = null;
		try
		{
			return m_service.GetLanguagesForTranslate(m_getAppId());
		}
		catch (FaultException ex5)
		{
			Log.TraceTag(data: new object[1] { ex5 }, tag: 26019804u, category: Log.Category.MachineTranslation, level: Log.Level.Info, formatString: "MicrosoftTranslator::GetLanguagesForTranslate FaultException occurred: {0}");
			throw TranslateFaultException(ex5);
		}
		catch (CommunicationException ex6)
		{
			Log.TraceTag(data: new object[1] { ex6 }, tag: 303523u, category: Log.Category.MachineTranslation, level: Log.Level.Info, formatString: "MicrosoftTranslator::GetLanguagesForTranslate CommunicationException occurred: {0}");
			throw new ServiceUnavailableException(ex6, ServiceUnavailableReason.ConnectionFailed);
		}
		catch (TimeoutException ex7)
		{
			Log.TraceTag(data: new object[1] { ex7 }, tag: 303552u, category: Log.Category.MachineTranslation, level: Log.Level.Info, formatString: "MicrosoftTranslator::GetLanguagesForTranslate TimeoutException occurred: {0}");
			throw new ServiceUnavailableException(ex7, ServiceUnavailableReason.ConnectionTimedOut);
		}
		catch (Exception ex8)
		{
			Log.TraceTag(data: new object[1] { ex8 }, tag: 25731662u, category: Log.Category.MachineTranslation, level: Log.Level.Info, formatString: "MicrosoftTranslator::GetSupportedLanguages: Unknown exception occurred: {0}");
			throw ex8;
		}
	}

	public IAsyncResult BeginTranslate(string sourceLanguage, string targetLanguage, string textSegment, AsyncCallback callback, object asyncState)
	{
		FaultException ex = null;
		CommunicationException ex2 = null;
		TimeoutException ex3 = null;
		Exception ex4 = null;
		Log.TraceTag(data: new object[2] { sourceLanguage, targetLanguage }, tag: 26019805u, category: Log.Category.MachineTranslation, level: Log.Level.Verbose, formatString: "MicrosoftTranslator.BeginTranslate: Translating from language {0} to language {1}");
		Func<int> getMaxIdleTime = m_getMaxIdleTime;
		if (getMaxIdleTime != null)
		{
			int num = getMaxIdleTime();
			if (num > 0)
			{
				Log.TraceTag(data: new object[1] { num }, tag: 25731663u, category: Log.Category.MachineTranslation, level: Log.Level.Info, formatString: "MicrosoftTranslator.BeginTranslate: max idle time is: {0}");
				string proxyAddress = m_proxyAddress;
				ServicePointManager.FindServicePoint(proxy: (proxyAddress == null) ? null : new WebProxy(proxyAddress), uriString: m_serviceAddress).MaxIdleTime = num;
			}
		}
		try
		{
			string category = m_getCategory?.Invoke();
			return m_service.BeginTranslate(m_getAppId(), textSegment, sourceLanguage, targetLanguage, category, callback, asyncState);
		}
		catch (FaultException ex5)
		{
			Log.TraceTag(data: new object[1] { ex5 }, tag: 26019806u, category: Log.Category.MachineTranslation, level: Log.Level.Error, formatString: "MicrosoftTranslator::BeginTranslate Error encountered: {0}");
			throw TranslateFaultException(ex5);
		}
		catch (CommunicationException ex6)
		{
			Log.TraceTag(data: new object[1] { ex6 }, tag: 303553u, category: Log.Category.MachineTranslation, level: Log.Level.Error, formatString: "MicrosoftTranslator::BeginTranslate Error encountered: {0}");
			throw new ServiceUnavailableException(ex6, ServiceUnavailableReason.ConnectionFailed);
		}
		catch (TimeoutException ex7)
		{
			Log.TraceTag(data: new object[1] { ex7 }, tag: 303554u, category: Log.Category.MachineTranslation, level: Log.Level.Error, formatString: "MicrosoftTranslator::BeginTranslate Error encountered: {0}");
			throw new ServiceUnavailableException(ex7, ServiceUnavailableReason.ConnectionTimedOut);
		}
		catch (Exception ex8)
		{
			Log.TraceTag(data: new object[1] { ex8 }, tag: 25731665u, category: Log.Category.MachineTranslation, level: Log.Level.Error, formatString: "MicrosoftTranslator::BeginTranslate: Unknown exception occurred: {0}");
			throw ex8;
		}
	}

	public string EndTranslate(IAsyncResult asyncResult)
	{
		FaultException ex = null;
		CommunicationException ex2 = null;
		TimeoutException ex3 = null;
		Exception ex4 = null;
		try
		{
			Log.TraceTag(25731666u, Log.Category.MachineTranslation, Log.Level.Info, "MicrosoftTranslator.EndTranslate: EndTranslate returning");
			return m_service.EndTranslate(asyncResult);
		}
		catch (FaultException ex5)
		{
			Log.TraceTag(data: new object[1] { ex5 }, tag: 26019807u, category: Log.Category.MachineTranslation, level: Log.Level.Error, formatString: "MicrosoftTranslator::EndTranslate FaultException encountered: {0}");
			throw TranslateFaultException(ex5);
		}
		catch (CommunicationException ex6)
		{
			Log.TraceTag(data: new object[1] { ex6 }, tag: 303555u, category: Log.Category.MachineTranslation, level: Log.Level.Error, formatString: "MicrosoftTranslator: CommunicationException encountered: {0}");
			if (ex6.GetType().Equals(typeof(CommunicationException)))
			{
				throw new ServiceUnavailableException(ex6, ServiceUnavailableReason.ConnectionFailed, 0);
			}
			throw new ServiceUnavailableException(ex6, ServiceUnavailableReason.ConnectionFailed);
		}
		catch (TimeoutException ex7)
		{
			Log.TraceTag(data: new object[1] { ex7 }, tag: 303556u, category: Log.Category.MachineTranslation, level: Log.Level.Error, formatString: "MicrosoftTranslator: TimeoutException encountered: {0}");
			throw new ServiceUnavailableException(ex7, ServiceUnavailableReason.ConnectionTimedOut);
		}
		catch (Exception ex8)
		{
			Log.TraceTag(data: new object[1] { ex8 }, tag: 25731667u, category: Log.Category.MachineTranslation, level: Log.Level.Error, formatString: "MicrosoftTranslator.EndTranslate: Unknown exception occurred: {0}");
			throw ex8;
		}
	}

	private Exception TranslateFaultException(FaultException ex)
	{
		string message = ex.Message;
		Log.TraceTag(data: new object[1] { ex }, tag: 303557u, category: Log.Category.MachineTranslation, level: Log.Level.Info, formatString: "MicrosoftTranslator: The service returned a fault: {0}");
		if (message.Contains("'from'"))
		{
			return new LanguageNotSupportedException(sourceLanguageNotSupported: true, targetLanguageNotSupported: false);
		}
		if (message.Contains("'to'"))
		{
			return new LanguageNotSupportedException(sourceLanguageNotSupported: false, targetLanguageNotSupported: true);
		}
		if (message.Contains("Timeout"))
		{
			return new ServiceUnavailableException(ex, ServiceUnavailableReason.TimedOut, 2000);
		}
		if (message.Contains("ServerTooBusy"))
		{
			return new ServiceUnavailableException(ex, ServiceUnavailableReason.TooBusy, 0);
		}
		if (message.Contains("NoTranslationFound"))
		{
			return new UntranslatableTextException();
		}
		if (message.Contains("GenericError"))
		{
			return new UntranslatableTextException();
		}
		if (!message.Contains("DosException") && !message.Contains("QuotaExceeded"))
		{
			return new ServiceUnavailableException(ex, ServiceUnavailableReason.InternalError);
		}
		return new ServiceUnavailableException(ex, ServiceUnavailableReason.ExceededQuota, 60000);
	}
}
