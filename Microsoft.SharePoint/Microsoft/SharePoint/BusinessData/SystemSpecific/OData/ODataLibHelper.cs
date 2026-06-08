using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Library;
using Microsoft.Data.OData;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData
{
	// Token: 0x02003789 RID: 14217
	internal static class ODataLibHelper
	{
		// Token: 0x06020F18 RID: 134936 RVA: 0x00B6838C File Offset: 0x00B6658C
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
			ODataHttpClientRequestMessage odataHttpClientRequestMessage = new ODataHttpClientRequestMessage(odataUrl, operation);
			odataHttpClientRequestMessage.Method = method;
			if (requestHeaders != null)
			{
				foreach (string text in requestHeaders.Keys)
				{
					odataHttpClientRequestMessage.SetHeader(text, requestHeaders[text]);
				}
			}
			if (proxy != null)
			{
				odataHttpClientRequestMessage.Proxy = proxy;
			}
			odataHttpClientRequestMessage.Credentials = credentials;
			if (timeout > 0)
			{
				odataHttpClientRequestMessage.Timeout = timeout;
			}
			if (certificates != null)
			{
				foreach (X509Certificate2 x509Certificate in certificates)
				{
					odataHttpClientRequestMessage.AddCertificate(x509Certificate);
				}
			}
			if (!string.IsNullOrEmpty(connectionGroup))
			{
				odataHttpClientRequestMessage.ConnectionGroupName = connectionGroup;
			}
			odataHttpClientRequestMessage.SetHeader("User-Agent", "Microsoft.Sharepoint");
			return odataHttpClientRequestMessage;
		}

		// Token: 0x06020F19 RID: 134937 RVA: 0x00B684A0 File Offset: 0x00B666A0
		public static void WriteRequestMessage(IODataRequestMessage odataRequestMessage, string version, Uri baseUri, string mimeType, IList<ParameterInputValue> inputValues)
		{
			ODataVersion odataVersion = ODataLibHelper.GetODataVersion(version);
			ODataMessageWriterSettings odataMessageWriterSettings = new ODataMessageWriterSettings
			{
				BaseUri = baseUri,
				Version = new ODataVersion?(odataVersion)
			};
			ODataFormat odataFormatKind = ODataLibHelper.GetODataFormatKind(mimeType);
			odataMessageWriterSettings.SetContentType(odataFormatKind);
			using (ODataMessageWriter odataMessageWriter = new ODataMessageWriter(odataRequestMessage, odataMessageWriterSettings))
			{
				ODataWriter odataWriter = odataMessageWriter.CreateODataEntryWriter();
				ODataWriterEx.Write(odataWriter, ODataWriterEx.GetODataEntryEx(inputValues));
			}
			if (odataFormatKind == ODataFormat.VerboseJson)
			{
				odataRequestMessage.SetHeader("Content-Type", "application/json");
			}
		}

		// Token: 0x06020F1A RID: 134938 RVA: 0x00B68534 File Offset: 0x00B66734
		public static string ReadErrorMessage(IBCSODataResponse odataResponseMsg)
		{
			string text = null;
			using (ODataMessageReader odataMessageReader = new ODataMessageReader(odataResponseMsg))
			{
				ODataError odataError = odataMessageReader.ReadError();
				text = ((odataError != null) ? odataError.Message : null);
			}
			return text;
		}

		// Token: 0x06020F1B RID: 134939 RVA: 0x00B6857C File Offset: 0x00B6677C
		public static List<DynamicType> ReadFeed(IBCSODataResponse odataResponseMsg, IParameter returnParameter, IEdmModel odataMetadata, out Uri nextPageLink)
		{
			List<DynamicType> list = null;
			nextPageLink = null;
			ODataMessageReaderSettings odataMessageReaderSettings = new ODataMessageReaderSettings();
			odataMessageReaderSettings.CheckCharacters = true;
			odataMessageReaderSettings.DisablePrimitiveTypeConversion = false;
			if (odataMessageReaderSettings.MessageQuotas != null)
			{
				odataMessageReaderSettings.MessageQuotas.MaxReceivedMessageSize = long.MaxValue;
			}
			try
			{
				using (ODataMessageReader odataMessageReader = new ODataMessageReader(odataResponseMsg, odataMessageReaderSettings, odataMetadata))
				{
					ITypeDescriptor rootTypeDescriptor = returnParameter.GetRootTypeDescriptor();
					ODataReader odataReader = ODataLibHelper.CreateODataFeedReader(odataMetadata, rootTypeDescriptor, odataMessageReader);
					ODataFeedEx odataFeedEx = ODataReaderEx.GetODataItemEx(odataReader) as ODataFeedEx;
					ITypeDescriptorCollection childDescriptors = ODataLibHelper.GetChildDescriptors(rootTypeDescriptor);
					nextPageLink = odataFeedEx.Feed.NextPageLink;
					list = ODataLibHelper.ReadODataFeedProperties(odataFeedEx, childDescriptors, returnParameter);
				}
			}
			catch (ODataException ex)
			{
				ULS.SendTraceTag(2220169U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ex.ToString());
				throw new RuntimeException(Resources.ResourceManager.GetString("ApplicationRegistry_ODataFeedError"), ex);
			}
			return list;
		}

		// Token: 0x06020F1C RID: 134940 RVA: 0x00B68664 File Offset: 0x00B66864
		public static DynamicType ReadODataEntry(IODataResponseMessage odataResponseMsg, IParameter returnParameter, IEdmModel odataMetadata)
		{
			return ODataLibHelper.ReadODataEntry(odataResponseMsg, returnParameter, odataMetadata, false);
		}

		// Token: 0x06020F1D RID: 134941 RVA: 0x00B68670 File Offset: 0x00B66870
		public static DynamicType ReadODataEntry(IODataResponseMessage odataResponseMsg, IParameter returnParameter, IEdmModel odataMetadata, bool convertToBdcTypes)
		{
			DynamicType dynamicType = null;
			ODataMessageReaderSettings odataMessageReaderSettings = new ODataMessageReaderSettings();
			odataMessageReaderSettings.CheckCharacters = true;
			odataMessageReaderSettings.DisablePrimitiveTypeConversion = false;
			if (odataMessageReaderSettings.MessageQuotas != null)
			{
				odataMessageReaderSettings.MessageQuotas.MaxReceivedMessageSize = long.MaxValue;
			}
			using (ODataMessageReader odataMessageReader = ODataLibHelper.CreateODataMessageReader(odataResponseMsg, odataMessageReaderSettings, odataMetadata))
			{
				ITypeDescriptor rootTypeDescriptor = returnParameter.GetRootTypeDescriptor();
				ODataReader odataReader = ODataLibHelper.CreateODataEntryReader(odataMetadata, rootTypeDescriptor, odataMessageReader);
				ODataEntryEx odataEntryEx = ODataReaderEx.GetODataItemEx(odataReader) as ODataEntryEx;
				ITypeDescriptorCollection childDescriptors = ODataLibHelper.GetChildDescriptors(rootTypeDescriptor);
				dynamicType = ODataLibHelper.ReadODataEntryProperties(odataEntryEx, childDescriptors, returnParameter, convertToBdcTypes);
			}
			return dynamicType;
		}

		// Token: 0x06020F1E RID: 134942 RVA: 0x00B68708 File Offset: 0x00B66908
		public static object ReadODataCollection(IBCSODataResponse odataResponse, IParameter returnParameter, IEdmModel odataMetadata)
		{
			ITypeDescriptor rootTypeDescriptor = returnParameter.GetRootTypeDescriptor();
			ODataMessageReaderSettings odataMessageReaderSettings = new ODataMessageReaderSettings();
			odataMessageReaderSettings.CheckCharacters = true;
			odataMessageReaderSettings.DisablePrimitiveTypeConversion = false;
			if (odataMessageReaderSettings.MessageQuotas != null)
			{
				odataMessageReaderSettings.MessageQuotas.MaxReceivedMessageSize = long.MaxValue;
			}
			List<DynamicType> list = new List<DynamicType>();
			using (ODataMessageReader odataMessageReader = new ODataMessageReader(odataResponse, odataMessageReaderSettings, odataMetadata))
			{
				ODataCollectionReader odataCollectionReader = ODataLibHelper.CreateODataCollectionReader(odataMetadata, rootTypeDescriptor, odataMessageReader);
				while (odataCollectionReader.Read())
				{
					switch (odataCollectionReader.State)
					{
					case ODataCollectionReaderState.Value:
					{
						ODataComplexValue odataComplexValue = odataCollectionReader.Item as ODataComplexValue;
						if (odataComplexValue != null)
						{
							ITypeDescriptorCollection childDescriptors = ODataLibHelper.GetChildDescriptors(rootTypeDescriptor);
							DynamicType dynamicType = ODataLibHelper.ReadODataProperties(returnParameter, childDescriptors, odataComplexValue.Properties);
							list.Add(dynamicType);
						}
						break;
					}
					}
				}
			}
			object obj = null;
			Type dotNetType = returnParameter.TypeReflector.GetDotNetType(rootTypeDescriptor);
			if (dotNetType.IsAssignableFrom(typeof(DynamicType[])))
			{
				obj = list.ToArray();
			}
			else if (dotNetType.IsAssignableFrom(typeof(DynamicType)) && list.Count > 0)
			{
				obj = list[0];
			}
			return obj;
		}

		// Token: 0x06020F1F RID: 134943 RVA: 0x00B68834 File Offset: 0x00B66A34
		public static object ReadODataProperty(IBCSODataResponse odataResponseMsg, IParameter returnParameter, IEdmModel odataMetadata)
		{
			object obj = null;
			ITypeDescriptor rootTypeDescriptor = returnParameter.GetRootTypeDescriptor();
			if (string.IsNullOrEmpty(rootTypeDescriptor.LobName))
			{
				string name = rootTypeDescriptor.Name;
			}
			else
			{
				string lobName = rootTypeDescriptor.LobName;
			}
			ODataMessageReaderSettings odataMessageReaderSettings = new ODataMessageReaderSettings();
			odataMessageReaderSettings.CheckCharacters = true;
			odataMessageReaderSettings.DisablePrimitiveTypeConversion = false;
			if (odataMessageReaderSettings.MessageQuotas != null)
			{
				odataMessageReaderSettings.MessageQuotas.MaxReceivedMessageSize = long.MaxValue;
			}
			using (ODataMessageReader odataMessageReader = new ODataMessageReader(odataResponseMsg, odataMessageReaderSettings, odataMetadata))
			{
				ODataProperty odataProperty = ODataLibHelper.ReadProperty(odataMetadata, rootTypeDescriptor, odataMessageReader);
				if (odataProperty != null && odataProperty.Value is ODataComplexValue)
				{
					returnParameter.TypeReflector.GetDotNetType(rootTypeDescriptor);
					ODataComplexValue odataComplexValue = (ODataComplexValue)odataProperty.Value;
					ITypeDescriptorCollection childDescriptors = ODataLibHelper.GetChildDescriptors(rootTypeDescriptor);
					DynamicType dynamicType = ODataLibHelper.ReadODataProperties(returnParameter, childDescriptors, odataComplexValue.Properties);
					obj = dynamicType;
				}
				else
				{
					obj = ((odataProperty != null) ? odataProperty.Value : null);
				}
			}
			return obj;
		}

		// Token: 0x06020F20 RID: 134944 RVA: 0x00B68924 File Offset: 0x00B66B24
		public static object ReadODataValue(IBCSODataResponse odataResponseMsg, IEdmModel odataMetadata)
		{
			object obj = null;
			ODataMessageReaderSettings odataMessageReaderSettings = new ODataMessageReaderSettings();
			odataMessageReaderSettings.CheckCharacters = true;
			odataMessageReaderSettings.DisablePrimitiveTypeConversion = false;
			if (odataMessageReaderSettings.MessageQuotas != null)
			{
				odataMessageReaderSettings.MessageQuotas.MaxReceivedMessageSize = long.MaxValue;
			}
			using (ODataMessageReader odataMessageReader = new ODataMessageReader(odataResponseMsg, odataMessageReaderSettings, odataMetadata))
			{
				obj = odataMessageReader.ReadValue(null);
			}
			return obj;
		}

		// Token: 0x06020F21 RID: 134945 RVA: 0x00B689B0 File Offset: 0x00B66BB0
		public static Uri ReadODataStreamUri(IBCSODataResponse odataResponseMsg, IParameter parameterWithDirectionReturn, IEdmModel odataMetadata)
		{
			Uri uri = null;
			ODataMessageReaderSettings odataMessageReaderSettings = new ODataMessageReaderSettings();
			odataMessageReaderSettings.CheckCharacters = true;
			odataMessageReaderSettings.DisablePrimitiveTypeConversion = false;
			if (odataMessageReaderSettings.MessageQuotas != null)
			{
				odataMessageReaderSettings.MessageQuotas.MaxReceivedMessageSize = long.MaxValue;
			}
			using (ODataMessageReader odataMessageReader = new ODataMessageReader(odataResponseMsg, odataMessageReaderSettings, odataMetadata))
			{
				ITypeDescriptor rootTypeDescriptor = parameterWithDirectionReturn.GetRootTypeDescriptor();
				ODataReader odataReader = ODataLibHelper.CreateODataEntryReader(odataMetadata, rootTypeDescriptor, odataMessageReader);
				ODataEntryEx odataEntryEx = ODataReaderEx.GetODataItemEx(odataReader) as ODataEntryEx;
				ODataEntry entry = odataEntryEx.Entry;
				if (entry != null)
				{
					string tdName = ((!string.IsNullOrEmpty(rootTypeDescriptor.LobName)) ? rootTypeDescriptor.LobName : rootTypeDescriptor.Name);
					List<ODataProperty> list = new List<ODataProperty>(entry.Properties);
					ODataProperty odataProperty = list.Find((ODataProperty prop) => prop.Name == tdName);
					if (odataProperty != null && odataProperty.Value is ODataStreamReferenceValue)
					{
						ODataStreamReferenceValue odataStreamReferenceValue = (ODataStreamReferenceValue)odataProperty.Value;
						uri = odataStreamReferenceValue.ReadLink;
					}
					else if (entry.MediaResource != null)
					{
						uri = entry.MediaResource.ReadLink;
					}
				}
			}
			return uri;
		}

		// Token: 0x06020F22 RID: 134946 RVA: 0x00B68AD4 File Offset: 0x00B66CD4
		public static IEdmModel GetMetadataEdmModel(string metadataXml)
		{
			if (string.IsNullOrEmpty(metadataXml))
			{
				throw new ArgumentNullException("metadataXml");
			}
			IEdmModel edmModel = null;
			using (MemoryResponseMessage memoryResponseMessage = new MemoryResponseMessage(Encoding.UTF8.GetBytes(metadataXml)))
			{
				memoryResponseMessage.SetHeader("Content-Type", "application/xml");
				using (ODataMessageReader odataMessageReader = new ODataMessageReader(memoryResponseMessage))
				{
					edmModel = odataMessageReader.ReadMetadataDocument();
				}
			}
			return edmModel;
		}

		// Token: 0x06020F23 RID: 134947 RVA: 0x00B68B5C File Offset: 0x00B66D5C
		private static ODataFormat GetODataFormatKind(string format)
		{
			ODataFormat odataFormat = ODataFormat.RawValue;
			if (format != null)
			{
				if (!(format == "application/atom+xml"))
				{
					if (!(format == "application/json"))
					{
						if (format == "application/json;odata=verbose")
						{
							odataFormat = ODataFormat.VerboseJson;
						}
					}
					else
					{
						odataFormat = ODataFormat.VerboseJson;
					}
				}
				else
				{
					odataFormat = ODataFormat.Atom;
				}
			}
			return odataFormat;
		}

		// Token: 0x06020F24 RID: 134948 RVA: 0x00B68BB4 File Offset: 0x00B66DB4
		private static ODataVersion GetODataVersion(string version)
		{
			ODataVersion odataVersion = ODataVersion.V2;
			if (version != null)
			{
				if (!(version == "1.0"))
				{
					if (version == "2.0")
					{
						odataVersion = ODataVersion.V2;
					}
				}
				else
				{
					odataVersion = ODataVersion.V1;
				}
			}
			return odataVersion;
		}

		// Token: 0x06020F25 RID: 134949 RVA: 0x00B68C08 File Offset: 0x00B66E08
		private static DynamicType ReadODataProperties(IParameter returnParameter, ITypeDescriptorCollection childDescriptors, IEnumerable<ODataProperty> objectProperties)
		{
			DynamicType dynamicType = new DynamicType();
			List<ODataProperty> list = new List<ODataProperty>(objectProperties);
			foreach (ITypeDescriptor typeDescriptor in childDescriptors)
			{
				string lobName = (string.IsNullOrEmpty(typeDescriptor.LobName) ? typeDescriptor.Name : typeDescriptor.LobName);
				ODataProperty odataProperty = list.Find((ODataProperty prop) => prop.Name == lobName);
				if (odataProperty != null && odataProperty.Value != null)
				{
					Type dotNetType = returnParameter.TypeReflector.GetDotNetType(typeDescriptor);
					if (dotNetType.IsAssignableFrom(typeof(DynamicType[])))
					{
						string @string = Resources.ResourceManager.GetString("ApplicationRegistry_OData_NoComplexTypeSupport");
						ULS.SendTraceTag(1446226U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, @string);
						throw new InvalidOperationException(@string);
					}
					if (dotNetType.IsAssignableFrom(typeof(DynamicType)))
					{
						ODataComplexValue odataComplexValue = (ODataComplexValue)odataProperty.Value;
						ITypeDescriptorCollection childDescriptors2 = ODataLibHelper.GetChildDescriptors(typeDescriptor);
						dynamicType.Add(typeDescriptor.Name, ODataLibHelper.ReadODataProperties(returnParameter, childDescriptors2, odataComplexValue.Properties));
					}
					else
					{
						dynamicType.Add(typeDescriptor.Name, odataProperty.Value);
					}
				}
				else
				{
					Type dotNetType2 = returnParameter.TypeReflector.GetDotNetType(typeDescriptor);
					object primitiveDefault = DotNetTypeReflector.GetPrimitiveDefault(dotNetType2);
					dynamicType.Add(typeDescriptor.Name, primitiveDefault);
				}
			}
			return dynamicType;
		}

		// Token: 0x06020F26 RID: 134950 RVA: 0x00B68D88 File Offset: 0x00B66F88
		private static ITypeDescriptorCollection GetChildDescriptors(ITypeDescriptor rootTypeDescr)
		{
			ITypeDescriptor typeDescriptor = rootTypeDescr;
			if (rootTypeDescr.IsCollection)
			{
				ITypeDescriptorCollection childTypeDescriptors = rootTypeDescr.GetChildTypeDescriptors();
				typeDescriptor = childTypeDescriptors[0];
			}
			return typeDescriptor.GetChildTypeDescriptors();
		}

		// Token: 0x06020F27 RID: 134951 RVA: 0x00B68DD4 File Offset: 0x00B66FD4
		private static DynamicType ReadODataEntryProperties(ODataEntryEx entry, ITypeDescriptorCollection childDescriptors, IParameter returnParameter, bool convertToBdcTypes)
		{
			DynamicType dynamicType = new DynamicType();
			List<ODataProperty> list = new List<ODataProperty>(entry.Entry.Properties);
			ILobSystem lobSystem = null;
			foreach (ITypeDescriptor typeDescriptor in childDescriptors)
			{
				string lobName = (string.IsNullOrEmpty(typeDescriptor.LobName) ? typeDescriptor.Name : typeDescriptor.LobName);
				ODataProperty odataProperty = list.Find((ODataProperty prop) => prop.Name == lobName);
				Type dotNetType = returnParameter.TypeReflector.GetDotNetType(typeDescriptor);
				if (odataProperty != null && odataProperty.Value != null)
				{
					if (dotNetType.IsAssignableFrom(typeof(DynamicType[])))
					{
						throw new InvalidOperationException("OData does not support array of complex types in the input.");
					}
					if (dotNetType.IsAssignableFrom(typeof(DynamicType)))
					{
						ODataComplexValue odataComplexValue = (ODataComplexValue)odataProperty.Value;
						ITypeDescriptorCollection childDescriptors2 = ODataLibHelper.GetChildDescriptors(typeDescriptor);
						dynamicType.Add(typeDescriptor.Name, ODataLibHelper.ReadODataProperties(returnParameter, childDescriptors2, odataComplexValue.Properties));
					}
					else if (!convertToBdcTypes)
					{
						dynamicType.Add(typeDescriptor.Name, odataProperty.Value);
					}
					else
					{
						object value = odataProperty.Value;
						if (lobSystem == null)
						{
							lobSystem = returnParameter.GetMethod().GetDataClass().GetLobSystem();
						}
						ODataLibHelper.ConvertValueType(odataProperty.Value.GetType(), dotNetType, lobSystem, ref value);
						dynamicType.Add(typeDescriptor.Name, value);
					}
				}
				else
				{
					bool flag = true;
					if (dotNetType.IsAssignableFrom(typeof(DynamicType)) || dotNetType.IsAssignableFrom(typeof(DynamicType[])))
					{
						string odataItemNavigationLink = ODataMethodPropertyParser.GetODataItemNavigationLink(typeDescriptor, false);
						if (!string.IsNullOrEmpty(odataItemNavigationLink))
						{
							ITypeDescriptorCollection childDescriptors3 = ODataLibHelper.GetChildDescriptors(typeDescriptor);
							ODataItemEx childItem = entry.GetChildItem(odataItemNavigationLink);
							if (childItem != null)
							{
								if (dotNetType.IsAssignableFrom(typeof(DynamicType)))
								{
									ODataEntryEx odataEntryEx = childItem as ODataEntryEx;
									DynamicType dynamicType2 = ODataLibHelper.ReadODataEntryProperties(odataEntryEx, childDescriptors3, returnParameter, convertToBdcTypes);
									dynamicType.Add(typeDescriptor.Name, dynamicType2);
									flag = false;
								}
								else
								{
									ODataFeedEx odataFeedEx = childItem as ODataFeedEx;
									if (odataFeedEx != null)
									{
										List<DynamicType> list2 = ODataLibHelper.ReadODataFeedProperties(odataFeedEx, childDescriptors3, returnParameter);
										dynamicType.Add(typeDescriptor.Name, list2.ToArray());
										flag = false;
									}
								}
							}
						}
					}
					if (flag)
					{
						Type dotNetType2 = returnParameter.TypeReflector.GetDotNetType(typeDescriptor);
						object primitiveDefault = DotNetTypeReflector.GetPrimitiveDefault(dotNetType2);
						dynamicType.Add(typeDescriptor.Name, primitiveDefault);
					}
				}
			}
			return dynamicType;
		}

		// Token: 0x06020F28 RID: 134952 RVA: 0x00B69058 File Offset: 0x00B67258
		private static List<DynamicType> ReadODataFeedProperties(ODataFeedEx feed, ITypeDescriptorCollection childDescriptors, IParameter returnParameter)
		{
			List<DynamicType> list = new List<DynamicType>();
			foreach (ODataItemEx odataItemEx in feed.ChildItems)
			{
				ODataEntryEx odataEntryEx = odataItemEx as ODataEntryEx;
				DynamicType dynamicType = ODataLibHelper.ReadODataEntryProperties(odataEntryEx, childDescriptors, returnParameter, false);
				list.Add(dynamicType);
			}
			return list;
		}

		// Token: 0x06020F29 RID: 134953 RVA: 0x00B690C4 File Offset: 0x00B672C4
		private static ODataProperty ReadProperty(IEdmModel odataMetadata, ITypeDescriptor rootTypeDescr, ODataMessageReader messageReader)
		{
			string odataEntityType = ODataMethodPropertyParser.GetODataEntityType(rootTypeDescr);
			ODataProperty odataProperty;
			if (string.IsNullOrEmpty(odataEntityType))
			{
				odataProperty = messageReader.ReadProperty();
			}
			else
			{
				IEdmSchemaType edmSchemaType = ODataLibHelper.FindODataEdmEntityType(odataMetadata, odataEntityType);
				IEdmComplexType edmComplexType = edmSchemaType as IEdmComplexType;
				odataProperty = messageReader.ReadProperty(new EdmComplexTypeReference(edmComplexType, true));
			}
			return odataProperty;
		}

		// Token: 0x06020F2A RID: 134954 RVA: 0x00B6910C File Offset: 0x00B6730C
		private static ODataCollectionReader CreateODataCollectionReader(IEdmModel odataMetadata, ITypeDescriptor rootTypeDescr, ODataMessageReader messageReader)
		{
			string odataEntityType = ODataMethodPropertyParser.GetODataEntityType(rootTypeDescr);
			ODataCollectionReader odataCollectionReader;
			if (string.IsNullOrEmpty(odataEntityType))
			{
				odataCollectionReader = messageReader.CreateODataCollectionReader();
			}
			else
			{
				IEdmSchemaType edmSchemaType = ODataLibHelper.FindODataEdmEntityType(odataMetadata, odataEntityType);
				IEdmComplexType edmComplexType = edmSchemaType as IEdmComplexType;
				odataCollectionReader = messageReader.CreateODataCollectionReader(new EdmComplexTypeReference(edmComplexType, true));
			}
			return odataCollectionReader;
		}

		// Token: 0x06020F2B RID: 134955 RVA: 0x00B69154 File Offset: 0x00B67354
		private static ODataReader CreateODataEntryReader(IEdmModel odataMetadata, ITypeDescriptor rootTypeDescr, ODataMessageReader messageReader)
		{
			string odataEntityType = ODataMethodPropertyParser.GetODataEntityType(rootTypeDescr);
			ODataReader odataReader;
			if (string.IsNullOrEmpty(odataEntityType) || odataMetadata == null)
			{
				odataReader = messageReader.CreateODataEntryReader();
			}
			else
			{
				IEdmSchemaType edmSchemaType = ODataLibHelper.FindODataEdmEntityType(odataMetadata, odataEntityType);
				IEdmEntityType edmEntityType = edmSchemaType as IEdmEntityType;
				odataReader = messageReader.CreateODataEntryReader(edmEntityType);
			}
			return odataReader;
		}

		// Token: 0x06020F2C RID: 134956 RVA: 0x00B69198 File Offset: 0x00B67398
		private static ODataReader CreateODataFeedReader(IEdmModel odataMetadata, ITypeDescriptor rootTypeDescr, ODataMessageReader messageReader)
		{
			string odataEntityType = ODataMethodPropertyParser.GetODataEntityType(rootTypeDescr);
			ODataReader odataReader;
			if (string.IsNullOrEmpty(odataEntityType))
			{
				odataReader = messageReader.CreateODataFeedReader();
			}
			else
			{
				IEdmSchemaType edmSchemaType = ODataLibHelper.FindODataEdmEntityType(odataMetadata, odataEntityType);
				IEdmEntityType edmEntityType = edmSchemaType as IEdmEntityType;
				odataReader = messageReader.CreateODataFeedReader(edmEntityType);
			}
			return odataReader;
		}

		// Token: 0x06020F2D RID: 134957 RVA: 0x00B691D8 File Offset: 0x00B673D8
		private static IEdmSchemaType FindODataEdmEntityType(IEdmModel odataMetadata, string entityType)
		{
			IEdmSchemaType edmSchemaType = odataMetadata.FindType(entityType);
			if (edmSchemaType == null)
			{
				string text = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_OData_MissingEntityType"), new object[] { entityType });
				ULS.SendTraceTag(1446227U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, text);
				throw new InvalidOperationException(text);
			}
			return edmSchemaType;
		}

		// Token: 0x06020F2E RID: 134958 RVA: 0x00B69230 File Offset: 0x00B67430
		private static ODataMessageReader CreateODataMessageReader(IODataResponseMessage responseMessage, ODataMessageReaderSettings settings, IEdmModel edmModel)
		{
			ODataMessageReader odataMessageReader;
			if (edmModel == null)
			{
				odataMessageReader = new ODataMessageReader(responseMessage, settings);
			}
			else
			{
				odataMessageReader = new ODataMessageReader(responseMessage, settings, edmModel);
			}
			return odataMessageReader;
		}

		// Token: 0x06020F2F RID: 134959 RVA: 0x00B69258 File Offset: 0x00B67458
		private static void ConvertValueType(Type fromType, Type toType, ILobSystem lobSystem, ref object value)
		{
			if (!toType.IsAssignableFrom(fromType))
			{
				TypeConversion typeConversion = new TypeConversion(fromType.ToString(), toType.ToString(), CultureInfo.CurrentCulture.ToString());
				typeConversion.Initialize(lobSystem);
				typeConversion.Apply(ref value);
			}
		}
	}
}
