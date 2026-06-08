using System;
using System.ServiceModel;
using System.ServiceModel.Channels;

namespace Microsoft.Office.Web.Common.ClipboardServiceApi;

public class AzureClipboardServiceClient : IClipboardServiceClient
{
	private IClipboard _client;

	private static readonly ChannelFactory<IClipboard> _channelFactory;

	static AzureClipboardServiceClient()
	{
		CustomBinding customBinding = new CustomBinding();
		BinaryMessageEncodingBindingElement item = new BinaryMessageEncodingBindingElement
		{
			ReaderQuotas = 
			{
				MaxArrayLength = Config.GetValue("AzureClipboardService_MaxArrayLength", 210000000)
			}
		};
		HttpTransportBindingElement item2 = new HttpTransportBindingElement
		{
			MaxReceivedMessageSize = Config.GetValue("AzureClipboardService_MaxReceivedMessageSize", 210000000)
		};
		string value = Config.GetValue("AzureClipboardService_EndpointAddress", string.Empty);
		customBinding.Elements.Add(item);
		customBinding.Elements.Add(item2);
		EndpointAddress remoteAddress = new EndpointAddress(value);
		_channelFactory = new ChannelFactory<IClipboard>(customBinding, remoteAddress);
	}

	public void Connect()
	{
		try
		{
			_client = _channelFactory.CreateChannel();
		}
		catch (Exception ex)
		{
			Log.TraceTag(8401051u, (LogCategory)29, Log.Level.Error, "CreateChannel failed with exception: {0}", ex.ToString());
			throw;
		}
	}

	public void Close()
	{
		try
		{
			if (_client is IClientChannel)
			{
				((IClientChannel)_client).Close();
			}
		}
		catch (Exception ex)
		{
			Log.TraceTag(8401052u, (LogCategory)29, Log.Level.Error, "Close failed with exception: {0}", ex.ToString());
		}
	}

	public IAsyncResult BeginGetClipboardItem(string id, AsyncCallback callback, object asyncState)
	{
		return _client.BeginGet(id, callback, asyncState);
	}

	public ClipboardServiceResponse EndGetClipboardItem(IAsyncResult asyncResult)
	{
		Message message = null;
		ClipboardServiceStatus clipboardServiceStatus;
		try
		{
			message = _client.EndGet(asyncResult);
			clipboardServiceStatus = ((message == null) ? ClipboardServiceStatus.ItemNotFound : ClipboardServiceStatus.Success);
		}
		catch (EndpointNotFoundException)
		{
			Log.TraceTag(8401053u, (LogCategory)29, Log.Level.Error, "GetClipboarItem: Endpoint not found");
			clipboardServiceStatus = ClipboardServiceStatus.ServiceNotAvailable;
		}
		catch (FaultException)
		{
			Log.TraceTag(8401054u, (LogCategory)29, Log.Level.Error, "GetClipboarItem: Item not found");
			clipboardServiceStatus = ClipboardServiceStatus.ItemNotFound;
		}
		catch (Exception ex3)
		{
			Log.TraceTag(8401055u, (LogCategory)29, Log.Level.Error, "GetClipboardItem failed with exception: {0}", ex3.ToString());
			clipboardServiceStatus = ClipboardServiceStatus.Unknown;
		}
		if (clipboardServiceStatus == ClipboardServiceStatus.Success)
		{
			return new ClipboardServiceResponse(clipboardServiceStatus, new ClipboardItem(message.Id, message.ContentType, message.UserToken, message.Data));
		}
		return new ClipboardServiceResponse(clipboardServiceStatus, null);
	}

	public IAsyncResult BeginPutClipboardItem(ClipboardItem item, AsyncCallback callback, object asyncState)
	{
		return _client.BeginPut(new Message
		{
			Id = item.Id,
			UserToken = item.UserToken,
			ContentType = item.ContentType,
			Data = item.Data
		}, callback, asyncState);
	}

	public ClipboardServiceResponse EndPutClipboardItem(IAsyncResult asyncResult)
	{
		object result = null;
		ClipboardServiceStatus status;
		try
		{
			result = _client.EndPut(asyncResult);
			status = ClipboardServiceStatus.Success;
		}
		catch (EndpointNotFoundException)
		{
			Log.TraceTag(8401056u, (LogCategory)29, Log.Level.Error, "PutClipboarItem: Endpoint not found");
			status = ClipboardServiceStatus.ServiceNotAvailable;
		}
		catch (Exception ex2)
		{
			Log.TraceTag(8401057u, (LogCategory)29, Log.Level.Error, "PutClipboardItem failed with exception: {0}", ex2.ToString());
			status = ClipboardServiceStatus.Unknown;
		}
		return new ClipboardServiceResponse(status, result);
	}
}
