using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Xml;

namespace Microsoft.Office.Project.Server.Events;

internal sealed class EventServiceBinding
{
	private const int MaxBindingLength = 1073741824;

	internal static Binding CreateEventServiceBinding()
	{
		NetTcpBinding netTcpBinding = CreateCommonBinding();
		netTcpBinding.MaxConnections = int.MaxValue;
		return netTcpBinding;
	}

	internal static NetTcpBinding CreateClientBinding()
	{
		NetTcpBinding netTcpBinding = CreateCommonBinding();
		netTcpBinding.SendTimeout = new TimeSpan(0, 2, 0);
		netTcpBinding.ReceiveTimeout = new TimeSpan(0, 2, 0);
		return netTcpBinding;
	}

	private static NetTcpBinding CreateCommonBinding()
	{
		XmlDictionaryReaderQuotas xmlDictionaryReaderQuotas = new XmlDictionaryReaderQuotas();
		xmlDictionaryReaderQuotas.MaxArrayLength = 1073741824;
		xmlDictionaryReaderQuotas.MaxBytesPerRead = 1073741824;
		xmlDictionaryReaderQuotas.MaxDepth = 1073741824;
		xmlDictionaryReaderQuotas.MaxNameTableCharCount = 1073741824;
		xmlDictionaryReaderQuotas.MaxStringContentLength = 1073741824;
		NetTcpBinding netTcpBinding = new NetTcpBinding();
		netTcpBinding.ReaderQuotas = xmlDictionaryReaderQuotas;
		netTcpBinding.MaxReceivedMessageSize = 1073741824L;
		return netTcpBinding;
	}
}
