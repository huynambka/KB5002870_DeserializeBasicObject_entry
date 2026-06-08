using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Library;
using Microsoft.Data.OData;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData;

internal static class ODataLibHelper
{
	public static IBCSODataRequest CreateODataRequest(string odataUrl, string method, ICredentials credentials, IEnumerable<X509Certificate2> certificates, IWebProxy proxy, int timeout, IDictionary<string, string> requestHeaders, string connectionGroup, ODataOperation operation)
	{
		if (string.IsNullOrEmpty(odataUrl))
		{
			throw new ArgumentNullException("odataUrl");
		}
		if (string.IsNullOrEmpty(method))
		{
			throw new ArgumentNullException("method");
		}
		ODataHttpClientRequestMessage oDataHttpClientRequestMessage = new ODataHttpClientRequestMessage(odataUrl, operation);
		oDataHttpClientRequestMessage.Method = method;
		if (requestHeaders != null)
		{
			foreach (string key in requestHeaders.Keys)
			{
				oDataHttpClientRequestMessage.SetHeader(key, requestHeaders[key]);
			}
		}
		if (proxy != null)
		{
			oDataHttpClientRequestMessage.Proxy = proxy;
		}
		oDataHttpClientRequestMessage.Credentials = credentials;
		if (timeout > 0)
		{
			oDataHttpClientRequestMessage.Timeout = timeout;
		}
		if (certificates != null)
		{
			foreach (X509Certificate2 certificate in certificates)
			{
				oDataHttpClientRequestMessage.AddCertificate(certificate);
			}
		}
		if (!string.IsNullOrEmpty(connectionGroup))
		{
			oDataHttpClientRequestMessage.ConnectionGroupName = connectionGroup;
		}
		oDataHttpClientRequestMessage.SetHeader("User-Agent", "Microsoft.Sharepoint");
		return oDataHttpClientRequestMessage;
	}

	public static void WriteRequestMessage(IODataRequestMessage odataRequestMessage, string version, Uri baseUri, string mimeType, IList<ParameterInputValue> inputValues)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		ODataVersion oDataVersion = GetODataVersion(version);
		ODataMessageWriterSettings val = new ODataMessageWriterSettings();
		val.BaseUri = baseUri;
		val.Version = oDataVersion;
		ODataMessageWriterSettings val2 = val;
		ODataFormat oDataFormatKind = GetODataFormatKind(mimeType);
		val2.SetContentType(oDataFormatKind);
		ODataMessageWriter val3 = new ODataMessageWriter(odataRequestMessage, val2);
		try
		{
			ODataWriter odataWriter = val3.CreateODataEntryWriter();
			ODataWriterEx.Write(odataWriter, ODataWriterEx.GetODataEntryEx(inputValues));
		}
		finally
		{
			((IDisposable)val3)?.Dispose();
		}
		if (oDataFormatKind == ODataFormat.VerboseJson)
		{
			odataRequestMessage.SetHeader("Content-Type", "application/json");
		}
	}

	public static string ReadErrorMessage(IBCSODataResponse odataResponseMsg)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Expected O, but got Unknown
		string text = null;
		ODataMessageReader val = new ODataMessageReader((IODataResponseMessage)odataResponseMsg);
		try
		{
			ODataError val2 = val.ReadError();
			return (val2 != null) ? val2.Message : null;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public static List<DynamicType> ReadFeed(IBCSODataResponse odataResponseMsg, IParameter returnParameter, IEdmModel odataMetadata, out Uri nextPageLink)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_008e: Expected O, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		List<DynamicType> list = null;
		nextPageLink = null;
		ODataMessageReaderSettings val = new ODataMessageReaderSettings();
		((ODataMessageReaderSettingsBase)val).CheckCharacters = true;
		val.DisablePrimitiveTypeConversion = false;
		if (((ODataMessageReaderSettingsBase)val).MessageQuotas != null)
		{
			((ODataMessageReaderSettingsBase)val).MessageQuotas.MaxReceivedMessageSize = long.MaxValue;
		}
		try
		{
			ODataMessageReader val2 = new ODataMessageReader((IODataResponseMessage)odataResponseMsg, val, odataMetadata);
			try
			{
				ITypeDescriptor rootTypeDescriptor = returnParameter.GetRootTypeDescriptor();
				ODataReader reader = CreateODataFeedReader(odataMetadata, rootTypeDescriptor, val2);
				ODataFeedEx oDataFeedEx = ODataReaderEx.GetODataItemEx(reader) as ODataFeedEx;
				ITypeDescriptorCollection childDescriptors = GetChildDescriptors(rootTypeDescriptor);
				nextPageLink = oDataFeedEx.Feed.NextPageLink;
				return ReadODataFeedProperties(oDataFeedEx, childDescriptors, returnParameter);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		catch (ODataException ex)
		{
			ODataException ex2 = ex;
			ULS.SendTraceTag(2220169u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ((object)ex2).ToString());
			throw new RuntimeException(Resources.ResourceManager.GetString("ApplicationRegistry_ODataFeedError"), (Exception)(object)ex2);
		}
	}

	public static DynamicType ReadODataEntry(IODataResponseMessage odataResponseMsg, IParameter returnParameter, IEdmModel odataMetadata)
	{
		return ReadODataEntry(odataResponseMsg, returnParameter, odataMetadata, convertToBdcTypes: false);
	}

	public static DynamicType ReadODataEntry(IODataResponseMessage odataResponseMsg, IParameter returnParameter, IEdmModel odataMetadata, bool convertToBdcTypes)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		DynamicType val = null;
		ODataMessageReaderSettings val2 = new ODataMessageReaderSettings();
		((ODataMessageReaderSettingsBase)val2).CheckCharacters = true;
		val2.DisablePrimitiveTypeConversion = false;
		if (((ODataMessageReaderSettingsBase)val2).MessageQuotas != null)
		{
			((ODataMessageReaderSettingsBase)val2).MessageQuotas.MaxReceivedMessageSize = long.MaxValue;
		}
		ODataMessageReader val3 = CreateODataMessageReader(odataResponseMsg, val2, odataMetadata);
		try
		{
			ITypeDescriptor rootTypeDescriptor = returnParameter.GetRootTypeDescriptor();
			ODataReader reader = CreateODataEntryReader(odataMetadata, rootTypeDescriptor, val3);
			ODataEntryEx entry = ODataReaderEx.GetODataItemEx(reader) as ODataEntryEx;
			ITypeDescriptorCollection childDescriptors = GetChildDescriptors(rootTypeDescriptor);
			return ReadODataEntryProperties(entry, childDescriptors, returnParameter, convertToBdcTypes);
		}
		finally
		{
			((IDisposable)val3)?.Dispose();
		}
	}

	public static object ReadODataCollection(IBCSODataResponse odataResponse, IParameter returnParameter, IEdmModel odataMetadata)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected I4, but got Unknown
		ITypeDescriptor rootTypeDescriptor = returnParameter.GetRootTypeDescriptor();
		ODataMessageReaderSettings val = new ODataMessageReaderSettings();
		((ODataMessageReaderSettingsBase)val).CheckCharacters = true;
		val.DisablePrimitiveTypeConversion = false;
		if (((ODataMessageReaderSettingsBase)val).MessageQuotas != null)
		{
			((ODataMessageReaderSettingsBase)val).MessageQuotas.MaxReceivedMessageSize = long.MaxValue;
		}
		List<DynamicType> list = new List<DynamicType>();
		ODataMessageReader val2 = new ODataMessageReader((IODataResponseMessage)odataResponse, val, odataMetadata);
		try
		{
			ODataCollectionReader val3 = CreateODataCollectionReader(odataMetadata, rootTypeDescriptor, val2);
			while (val3.Read())
			{
				ODataCollectionReaderState state = val3.State;
				switch (state - 1)
				{
				case 1:
				{
					object item = val3.Item;
					ODataComplexValue val4 = (ODataComplexValue)((item is ODataComplexValue) ? item : null);
					if (val4 != null)
					{
						ITypeDescriptorCollection childDescriptors = GetChildDescriptors(rootTypeDescriptor);
						DynamicType item2 = ReadODataProperties(returnParameter, childDescriptors, val4.Properties);
						list.Add(item2);
					}
					break;
				}
				}
			}
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		object result = null;
		Type dotNetType = returnParameter.TypeReflector.GetDotNetType(rootTypeDescriptor);
		if (dotNetType.IsAssignableFrom(typeof(DynamicType[])))
		{
			result = list.ToArray();
		}
		else if (dotNetType.IsAssignableFrom(typeof(DynamicType)) && list.Count > 0)
		{
			result = list[0];
		}
		return result;
	}

	public static object ReadODataProperty(IBCSODataResponse odataResponseMsg, IParameter returnParameter, IEdmModel odataMetadata)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected O, but got Unknown
		object result = null;
		ITypeDescriptor rootTypeDescriptor = returnParameter.GetRootTypeDescriptor();
		if (string.IsNullOrEmpty(rootTypeDescriptor.LobName))
		{
			_ = ((IMetadataStruct)rootTypeDescriptor).Name;
		}
		else
		{
			_ = rootTypeDescriptor.LobName;
		}
		ODataMessageReaderSettings val = new ODataMessageReaderSettings();
		((ODataMessageReaderSettingsBase)val).CheckCharacters = true;
		val.DisablePrimitiveTypeConversion = false;
		if (((ODataMessageReaderSettingsBase)val).MessageQuotas != null)
		{
			((ODataMessageReaderSettingsBase)val).MessageQuotas.MaxReceivedMessageSize = long.MaxValue;
		}
		ODataMessageReader val2 = new ODataMessageReader((IODataResponseMessage)odataResponseMsg, val, odataMetadata);
		try
		{
			ODataProperty val3 = ReadProperty(odataMetadata, rootTypeDescriptor, val2);
			if (val3 != null && val3.Value is ODataComplexValue)
			{
				returnParameter.TypeReflector.GetDotNetType(rootTypeDescriptor);
				ODataComplexValue val4 = (ODataComplexValue)val3.Value;
				ITypeDescriptorCollection childDescriptors = GetChildDescriptors(rootTypeDescriptor);
				DynamicType val5 = ReadODataProperties(returnParameter, childDescriptors, val4.Properties);
				result = val5;
			}
			else
			{
				result = ((val3 != null) ? val3.Value : null);
			}
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		return result;
	}

	public static object ReadODataValue(IBCSODataResponse odataResponseMsg, IEdmModel odataMetadata)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		object obj = null;
		ODataMessageReaderSettings val = new ODataMessageReaderSettings();
		((ODataMessageReaderSettingsBase)val).CheckCharacters = true;
		val.DisablePrimitiveTypeConversion = false;
		if (((ODataMessageReaderSettingsBase)val).MessageQuotas != null)
		{
			((ODataMessageReaderSettingsBase)val).MessageQuotas.MaxReceivedMessageSize = long.MaxValue;
		}
		ODataMessageReader val2 = new ODataMessageReader((IODataResponseMessage)odataResponseMsg, val, odataMetadata);
		try
		{
			return val2.ReadValue((IEdmTypeReference)null);
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	public static Uri ReadODataStreamUri(IBCSODataResponse odataResponseMsg, IParameter parameterWithDirectionReturn, IEdmModel odataMetadata)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected O, but got Unknown
		Uri result = null;
		ODataMessageReaderSettings val = new ODataMessageReaderSettings();
		((ODataMessageReaderSettingsBase)val).CheckCharacters = true;
		val.DisablePrimitiveTypeConversion = false;
		if (((ODataMessageReaderSettingsBase)val).MessageQuotas != null)
		{
			((ODataMessageReaderSettingsBase)val).MessageQuotas.MaxReceivedMessageSize = long.MaxValue;
		}
		ODataMessageReader val2 = new ODataMessageReader((IODataResponseMessage)odataResponseMsg, val, odataMetadata);
		try
		{
			ITypeDescriptor rootTypeDescriptor = parameterWithDirectionReturn.GetRootTypeDescriptor();
			ODataReader reader = CreateODataEntryReader(odataMetadata, rootTypeDescriptor, val2);
			ODataEntryEx oDataEntryEx = ODataReaderEx.GetODataItemEx(reader) as ODataEntryEx;
			ODataEntry entry = oDataEntryEx.Entry;
			if (entry != null)
			{
				string tdName = ((!string.IsNullOrEmpty(rootTypeDescriptor.LobName)) ? rootTypeDescriptor.LobName : ((IMetadataStruct)rootTypeDescriptor).Name);
				List<ODataProperty> list = new List<ODataProperty>(entry.Properties);
				ODataProperty val3 = list.Find((ODataProperty prop) => prop.Name == tdName);
				if (val3 != null && val3.Value is ODataStreamReferenceValue)
				{
					ODataStreamReferenceValue val4 = (ODataStreamReferenceValue)val3.Value;
					result = val4.ReadLink;
				}
				else if (entry.MediaResource != null)
				{
					result = entry.MediaResource.ReadLink;
				}
			}
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		return result;
	}

	public static IEdmModel GetMetadataEdmModel(string metadataXml)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		if (string.IsNullOrEmpty(metadataXml))
		{
			throw new ArgumentNullException("metadataXml");
		}
		IEdmModel val = null;
		using MemoryResponseMessage memoryResponseMessage = new MemoryResponseMessage(Encoding.UTF8.GetBytes(metadataXml));
		memoryResponseMessage.SetHeader("Content-Type", "application/xml");
		ODataMessageReader val2 = new ODataMessageReader((IODataResponseMessage)(object)memoryResponseMessage);
		try
		{
			return val2.ReadMetadataDocument();
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	private static ODataFormat GetODataFormatKind(string format)
	{
		ODataFormat result = ODataFormat.RawValue;
		switch (format)
		{
		case "application/atom+xml":
			result = ODataFormat.Atom;
			break;
		case "application/json":
			result = ODataFormat.VerboseJson;
			break;
		case "application/json;odata=verbose":
			result = ODataFormat.VerboseJson;
			break;
		}
		return result;
	}

	private static ODataVersion GetODataVersion(string version)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		ODataVersion result = (ODataVersion)1;
		switch (version)
		{
		case "1.0":
			result = (ODataVersion)0;
			break;
		case "2.0":
			result = (ODataVersion)1;
			break;
		}
		return result;
	}

	private static DynamicType ReadODataProperties(IParameter returnParameter, ITypeDescriptorCollection childDescriptors, IEnumerable<ODataProperty> objectProperties)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected O, but got Unknown
		DynamicType val = new DynamicType();
		List<ODataProperty> list = new List<ODataProperty>(objectProperties);
		foreach (ITypeDescriptor item in (IEnumerable<ITypeDescriptor>)childDescriptors)
		{
			string lobName = (string.IsNullOrEmpty(item.LobName) ? ((IMetadataStruct)item).Name : item.LobName);
			ODataProperty val2 = list.Find((ODataProperty prop) => prop.Name == lobName);
			if (val2 != null && val2.Value != null)
			{
				Type dotNetType = returnParameter.TypeReflector.GetDotNetType(item);
				if (dotNetType.IsAssignableFrom(typeof(DynamicType[])))
				{
					string text = Resources.ResourceManager.GetString("ApplicationRegistry_OData_NoComplexTypeSupport");
					ULS.SendTraceTag(1446226u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, text);
					throw new InvalidOperationException(text);
				}
				if (dotNetType.IsAssignableFrom(typeof(DynamicType)))
				{
					ODataComplexValue val3 = (ODataComplexValue)val2.Value;
					ITypeDescriptorCollection childDescriptors2 = GetChildDescriptors(item);
					val.Add(((IMetadataStruct)item).Name, (object)ReadODataProperties(returnParameter, childDescriptors2, val3.Properties));
				}
				else
				{
					val.Add(((IMetadataStruct)item).Name, val2.Value);
				}
			}
			else
			{
				Type dotNetType2 = returnParameter.TypeReflector.GetDotNetType(item);
				object primitiveDefault = DotNetTypeReflector.GetPrimitiveDefault(dotNetType2);
				val.Add(((IMetadataStruct)item).Name, primitiveDefault);
			}
		}
		return val;
	}

	private static ITypeDescriptorCollection GetChildDescriptors(ITypeDescriptor rootTypeDescr)
	{
		ITypeDescriptor val = rootTypeDescr;
		if (rootTypeDescr.IsCollection)
		{
			ITypeDescriptorCollection childTypeDescriptors = rootTypeDescr.GetChildTypeDescriptors();
			val = ((IReadOnlyCollection<ITypeDescriptor>)(object)childTypeDescriptors)[0];
		}
		return val.GetChildTypeDescriptors();
	}

	private static DynamicType ReadODataEntryProperties(ODataEntryEx entry, ITypeDescriptorCollection childDescriptors, IParameter returnParameter, bool convertToBdcTypes)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected O, but got Unknown
		DynamicType val = new DynamicType();
		List<ODataProperty> list = new List<ODataProperty>(entry.Entry.Properties);
		ILobSystem val2 = null;
		foreach (ITypeDescriptor item in (IEnumerable<ITypeDescriptor>)childDescriptors)
		{
			string lobName = (string.IsNullOrEmpty(item.LobName) ? ((IMetadataStruct)item).Name : item.LobName);
			ODataProperty val3 = list.Find((ODataProperty prop) => prop.Name == lobName);
			Type dotNetType = returnParameter.TypeReflector.GetDotNetType(item);
			if (val3 != null && val3.Value != null)
			{
				if (dotNetType.IsAssignableFrom(typeof(DynamicType[])))
				{
					throw new InvalidOperationException("OData does not support array of complex types in the input.");
				}
				if (dotNetType.IsAssignableFrom(typeof(DynamicType)))
				{
					ODataComplexValue val4 = (ODataComplexValue)val3.Value;
					ITypeDescriptorCollection childDescriptors2 = GetChildDescriptors(item);
					val.Add(((IMetadataStruct)item).Name, (object)ReadODataProperties(returnParameter, childDescriptors2, val4.Properties));
					continue;
				}
				if (!convertToBdcTypes)
				{
					val.Add(((IMetadataStruct)item).Name, val3.Value);
					continue;
				}
				object value = val3.Value;
				if (val2 == null)
				{
					val2 = returnParameter.GetMethod().GetDataClass().GetLobSystem();
				}
				ConvertValueType(val3.Value.GetType(), dotNetType, val2, ref value);
				val.Add(((IMetadataStruct)item).Name, value);
				continue;
			}
			bool flag = true;
			if (dotNetType.IsAssignableFrom(typeof(DynamicType)) || dotNetType.IsAssignableFrom(typeof(DynamicType[])))
			{
				string oDataItemNavigationLink = ODataMethodPropertyParser.GetODataItemNavigationLink(item);
				if (!string.IsNullOrEmpty(oDataItemNavigationLink))
				{
					ITypeDescriptorCollection childDescriptors3 = GetChildDescriptors(item);
					ODataItemEx childItem = entry.GetChildItem(oDataItemNavigationLink);
					if (childItem != null)
					{
						if (dotNetType.IsAssignableFrom(typeof(DynamicType)))
						{
							ODataEntryEx entry2 = childItem as ODataEntryEx;
							DynamicType val5 = ReadODataEntryProperties(entry2, childDescriptors3, returnParameter, convertToBdcTypes);
							val.Add(((IMetadataStruct)item).Name, (object)val5);
							flag = false;
						}
						else if (childItem is ODataFeedEx feed)
						{
							List<DynamicType> list2 = ReadODataFeedProperties(feed, childDescriptors3, returnParameter);
							val.Add(((IMetadataStruct)item).Name, (object)list2.ToArray());
							flag = false;
						}
					}
				}
			}
			if (flag)
			{
				Type dotNetType2 = returnParameter.TypeReflector.GetDotNetType(item);
				object primitiveDefault = DotNetTypeReflector.GetPrimitiveDefault(dotNetType2);
				val.Add(((IMetadataStruct)item).Name, primitiveDefault);
			}
		}
		return val;
	}

	private static List<DynamicType> ReadODataFeedProperties(ODataFeedEx feed, ITypeDescriptorCollection childDescriptors, IParameter returnParameter)
	{
		List<DynamicType> list = new List<DynamicType>();
		foreach (ODataItemEx childItem in feed.ChildItems)
		{
			ODataEntryEx entry = childItem as ODataEntryEx;
			DynamicType item = ReadODataEntryProperties(entry, childDescriptors, returnParameter, convertToBdcTypes: false);
			list.Add(item);
		}
		return list;
	}

	private static ODataProperty ReadProperty(IEdmModel odataMetadata, ITypeDescriptor rootTypeDescr, ODataMessageReader messageReader)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		ODataProperty val = null;
		string oDataEntityType = ODataMethodPropertyParser.GetODataEntityType(rootTypeDescr);
		if (string.IsNullOrEmpty(oDataEntityType))
		{
			return messageReader.ReadProperty();
		}
		IEdmSchemaType val2 = FindODataEdmEntityType(odataMetadata, oDataEntityType);
		IEdmComplexType val3 = (IEdmComplexType)(object)((val2 is IEdmComplexType) ? val2 : null);
		return messageReader.ReadProperty((IEdmTypeReference)new EdmComplexTypeReference(val3, true));
	}

	private static ODataCollectionReader CreateODataCollectionReader(IEdmModel odataMetadata, ITypeDescriptor rootTypeDescr, ODataMessageReader messageReader)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		string oDataEntityType = ODataMethodPropertyParser.GetODataEntityType(rootTypeDescr);
		ODataCollectionReader val = null;
		if (string.IsNullOrEmpty(oDataEntityType))
		{
			return messageReader.CreateODataCollectionReader();
		}
		IEdmSchemaType val2 = FindODataEdmEntityType(odataMetadata, oDataEntityType);
		IEdmComplexType val3 = (IEdmComplexType)(object)((val2 is IEdmComplexType) ? val2 : null);
		return messageReader.CreateODataCollectionReader((IEdmTypeReference)new EdmComplexTypeReference(val3, true));
	}

	private static ODataReader CreateODataEntryReader(IEdmModel odataMetadata, ITypeDescriptor rootTypeDescr, ODataMessageReader messageReader)
	{
		string oDataEntityType = ODataMethodPropertyParser.GetODataEntityType(rootTypeDescr);
		ODataReader val = null;
		if (string.IsNullOrEmpty(oDataEntityType) || odataMetadata == null)
		{
			return messageReader.CreateODataEntryReader();
		}
		IEdmSchemaType val2 = FindODataEdmEntityType(odataMetadata, oDataEntityType);
		IEdmEntityType val3 = (IEdmEntityType)(object)((val2 is IEdmEntityType) ? val2 : null);
		return messageReader.CreateODataEntryReader(val3);
	}

	private static ODataReader CreateODataFeedReader(IEdmModel odataMetadata, ITypeDescriptor rootTypeDescr, ODataMessageReader messageReader)
	{
		string oDataEntityType = ODataMethodPropertyParser.GetODataEntityType(rootTypeDescr);
		ODataReader val = null;
		if (string.IsNullOrEmpty(oDataEntityType))
		{
			return messageReader.CreateODataFeedReader();
		}
		IEdmSchemaType val2 = FindODataEdmEntityType(odataMetadata, oDataEntityType);
		IEdmEntityType val3 = (IEdmEntityType)(object)((val2 is IEdmEntityType) ? val2 : null);
		return messageReader.CreateODataFeedReader(val3);
	}

	private static IEdmSchemaType FindODataEdmEntityType(IEdmModel odataMetadata, string entityType)
	{
		IEdmSchemaType val = ExtensionMethods.FindType(odataMetadata, entityType);
		if (val == null)
		{
			string text = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_OData_MissingEntityType"), new object[1] { entityType });
			ULS.SendTraceTag(1446227u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, text);
			throw new InvalidOperationException(text);
		}
		return val;
	}

	private static ODataMessageReader CreateODataMessageReader(IODataResponseMessage responseMessage, ODataMessageReaderSettings settings, IEdmModel edmModel)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		ODataMessageReader val = null;
		if (edmModel == null)
		{
			return new ODataMessageReader(responseMessage, settings);
		}
		return new ODataMessageReader(responseMessage, settings, edmModel);
	}

	private static void ConvertValueType(Type fromType, Type toType, ILobSystem lobSystem, ref object value)
	{
		if (!toType.IsAssignableFrom(fromType))
		{
			TypeConversion typeConversion = new TypeConversion(fromType.ToString(), toType.ToString(), CultureInfo.CurrentCulture.ToString());
			typeConversion.Initialize((ILobSystemStruct)(object)lobSystem);
			typeConversion.Apply(ref value);
		}
	}
}
