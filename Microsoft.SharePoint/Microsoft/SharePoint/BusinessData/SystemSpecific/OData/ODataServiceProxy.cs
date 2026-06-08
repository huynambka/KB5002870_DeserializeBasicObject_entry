using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Authentication;
using System.Text;
using System.Web;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData
{
	// Token: 0x02003792 RID: 14226
	internal sealed class ODataServiceProxy
	{
		// Token: 0x06020F68 RID: 135016 RVA: 0x00B6A672 File Offset: 0x00B68872
		public ODataServiceProxy(ILobSystemInstance lsi)
		{
			this.lobSystemInstance = lsi;
			this.connectionManager = (ODataConnectionManager)ConnectionManagerFactory.Value.GetConnectionManager(this.lobSystemInstance);
		}

		// Token: 0x06020F69 RID: 135017 RVA: 0x00B6A69C File Offset: 0x00B6889C
		public object Execute(IMethodInstance methodInstance, IParameterCollection methodInputParameters, object[] methodInputArgs, IParameter parameterWithDirectionReturn)
		{
			ULS.SendTraceTag(84172U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataSystemProxy::Execute called");
			if (methodInstance == null)
			{
				throw new ArgumentNullException("methodInstance");
			}
			MethodInstanceType methodInstanceType = methodInstance.MethodInstanceType;
			object obj2;
			using (new SPMonitoredScope(true, "ODataServiceProxy.Execute - Executing OData Service for BDC Stereotype : " + methodInstanceType.ToString(), TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(1000U)
			}))
			{
				SPCertificateValidator.SetServicePointManagerCertificateValidationPolicy();
				ODataConnection odataConnection = this.OpenConnection();
				object obj = null;
				try
				{
					obj = this.InvokeODataService(odataConnection, methodInstance, methodInputParameters, methodInputArgs, parameterWithDirectionReturn);
				}
				catch (HybridSsoAuthenticationException ex)
				{
					ULS.SendTraceTag(1942609U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Exception getting the Credentials for the user from On-Premises Secure store");
					ULS.SendTraceTag(1942610U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Exception : {0}", new object[] { ex });
					throw;
				}
				catch (global::System.Security.Authentication.AuthenticationException ex2)
				{
					ULS.SendTraceTag(304514U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Exception getting the Credentials for the user : {0}", new object[] { ex2 });
					this.connectionManager.RaiseAuthenticationException(ex2);
				}
				finally
				{
					this.CloseConnection(odataConnection, (obj != null) ? obj.GetType() : null);
				}
				obj2 = obj;
			}
			return obj2;
		}

		// Token: 0x06020F6A RID: 135018 RVA: 0x00B6A7FC File Offset: 0x00B689FC
		private ODataConnection OpenConnection()
		{
			ULS.SendTraceTag(84173U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataSystemProxy::Opening a new OData Connection");
			ODataConnection odataConnection = this.lobSystemInstance.CurrentConnection as ODataConnection;
			this.connectionExplicitlyManaged = odataConnection != null;
			if (!this.connectionExplicitlyManaged)
			{
				try
				{
					odataConnection = (ODataConnection)this.connectionManager.GetConnection();
					ULS.SendTraceTag(84174U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Obtained connection from connection manager");
					return odataConnection;
				}
				catch (SsoAuthenticationException ex)
				{
					ULS.SendTraceTag(264349U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ex.ToString());
					throw;
				}
				catch (HybridSsoAuthenticationException ex2)
				{
					ULS.SendTraceTag(1942611U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ex2.ToString());
					throw;
				}
				catch (global::System.Security.Authentication.AuthenticationException ex3)
				{
					ULS.SendTraceTag(264350U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ex3.ToString());
					throw;
				}
				catch (CannotConnectException ex4)
				{
					ULS.SendTraceTag(2101508U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ex4.ToString());
					throw;
				}
				catch (InvalidMetadataPropertyException ex5)
				{
					ULS.SendTraceTag(2220170U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ex5.ToString());
					throw;
				}
				catch (Exception ex6)
				{
					ULS.SendTraceTag(2101509U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, ex6.ToString());
					string text = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataSystemUtility_cs0"), new object[] { ex6.Message });
					throw new CannotConnectException(text, ex6);
				}
			}
			Type typeFromHandle = typeof(ODataConnection);
			if (!typeFromHandle.IsInstanceOfType(odataConnection))
			{
				throw new CannotConnectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataSystemUtility_cs3"), new object[]
				{
					odataConnection.GetType().Name,
					typeof(ODataConnection).Name
				}));
			}
			ULS.SendTraceTag(84175U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Reusing open connection");
			return odataConnection;
		}

		// Token: 0x06020F6B RID: 135019 RVA: 0x00B6AA14 File Offset: 0x00B68C14
		private void CloseConnection(ODataConnection odataConnection, Type returnType)
		{
			ULS.SendTraceTag(84176U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "ODataSystemProxy::Closing OData Connection");
			if (odataConnection == null)
			{
				throw new ArgumentNullException("odataConnection");
			}
			bool flag = returnType == null;
			if (returnType != null)
			{
				flag = !returnType.IsAssignableFrom(typeof(ODataFeedReader)) && !returnType.IsAssignableFrom(typeof(ODataStreamingAdapterObject));
			}
			if (!this.connectionExplicitlyManaged && flag)
			{
				this.connectionManager.CloseConnection(odataConnection);
				ULS.SendTraceTag(84177U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Closed OData Connection");
			}
		}

		// Token: 0x06020F6C RID: 135020 RVA: 0x00B6AAAC File Offset: 0x00B68CAC
		private object InvokeODataService(ODataConnection odataConnection, IMethodInstance methodInstance, IParameterCollection methodInputParameters, object[] methodInputArgs, IParameter parameterWithDirectionReturn)
		{
			object obj = null;
			MethodInstanceType methodInstanceType = methodInstance.MethodInstanceType;
			string text = string.Empty;
			bool flag = false;
			bool flag2 = true;
			bool flag3 = false;
			PayloadKind payloadKind = PayloadKind.Void;
			IMethod method = methodInstance.GetMethod();
			string text2 = ODataMethodPropertyParser.GetODataFormat(method);
			if (string.IsNullOrWhiteSpace(text2))
			{
				text2 = ODataSystemPropertyParser.GetODataFormat(this.lobSystemInstance.GetProperties());
			}
			ULS.SendTraceTag(84178U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "ODataSystemProxy::InvokeODataService for BDC Stereotype : {0}", new object[] { methodInstanceType.ToString() });
			switch (methodInstanceType)
			{
			case MethodInstanceType.Finder:
				text = "GET";
				text2 = (string.IsNullOrEmpty(text2) ? "application/atom+xml" : text2);
				payloadKind = ODataMethodPropertyParser.GetPayloadKind(method, PayloadKind.Feed, new string[]
				{
					PayloadKind.Feed.ToString(),
					PayloadKind.Collection.ToString()
				});
				break;
			case MethodInstanceType.SpecificFinder:
				text = "GET";
				text2 = (string.IsNullOrEmpty(text2) ? "application/atom+xml" : text2);
				payloadKind = PayloadKind.Entry;
				break;
			case MethodInstanceType.GenericInvoker:
			case MethodInstanceType.AccessChecker:
			case MethodInstanceType.EventSubscriber:
			case MethodInstanceType.EventUnsubscriber:
			{
				text = ODataMethodPropertyParser.GetHttpMethod(method, new string[] { "GET", "POST", "PUT", "MERGE", "DELETE" }, null);
				bool flag4 = ODataMethodPropertyParser.IsODataServiceOperation(method);
				flag = string.Compare(text, "POST", StringComparison.OrdinalIgnoreCase) == 0 && !flag4;
				text2 = (string.IsNullOrEmpty(text2) ? "application/atom+xml" : text2);
				payloadKind = ODataMethodPropertyParser.GetPayloadKind(method, PayloadKind.Property, Enum.GetNames(typeof(PayloadKind)));
				break;
			}
			case MethodInstanceType.IdEnumerator:
				text = "GET";
				text2 = (string.IsNullOrEmpty(text2) ? "application/atom+xml" : text2);
				payloadKind = ODataMethodPropertyParser.GetPayloadKind(method, PayloadKind.Feed, new string[]
				{
					PayloadKind.Feed.ToString(),
					PayloadKind.Collection.ToString()
				});
				break;
			case MethodInstanceType.Scalar:
				text = "GET";
				text2 = (string.IsNullOrEmpty(text2) ? "application/xml" : text2);
				payloadKind = ODataMethodPropertyParser.GetPayloadKind(method, PayloadKind.Property, new string[]
				{
					PayloadKind.Property.ToString(),
					PayloadKind.Value.ToString()
				});
				break;
			case MethodInstanceType.Creator:
				text = "POST";
				flag = true;
				flag2 = false;
				text2 = (string.IsNullOrEmpty(text2) ? "application/atom+xml" : text2);
				payloadKind = PayloadKind.Entry;
				break;
			case MethodInstanceType.Updater:
				text = ODataMethodPropertyParser.GetHttpMethod(method, new string[] { "PUT", "MERGE" }, "PUT");
				flag = true;
				text2 = (string.IsNullOrEmpty(text2) ? "application/atom+xml" : text2);
				payloadKind = PayloadKind.Void;
				break;
			case MethodInstanceType.Deleter:
				text = "DELETE";
				payloadKind = PayloadKind.Void;
				break;
			case MethodInstanceType.ChangedIdEnumerator:
			case MethodInstanceType.DeletedIdEnumerator:
				text = "GET";
				text2 = (string.IsNullOrEmpty(text2) ? "application/xml" : text2);
				payloadKind = ODataMethodPropertyParser.GetPayloadKind(method, PayloadKind.Collection, new string[]
				{
					PayloadKind.Feed.ToString(),
					PayloadKind.Collection.ToString()
				});
				break;
			case MethodInstanceType.AssociationNavigator:
				text = "GET";
				text2 = (string.IsNullOrEmpty(text2) ? "application/atom+xml" : text2);
				payloadKind = this.GetAssociationPayloadKind(parameterWithDirectionReturn);
				break;
			case MethodInstanceType.Associator:
				text = "POST";
				text2 = (string.IsNullOrEmpty(text2) ? "application/xml" : text2);
				payloadKind = PayloadKind.Void;
				break;
			case MethodInstanceType.Disassociator:
				text = ODataMethodPropertyParser.GetHttpMethod(method, new string[] { "POST", "DELETE" }, null);
				text2 = (string.IsNullOrEmpty(text2) ? "application/xml" : text2);
				payloadKind = PayloadKind.Void;
				break;
			case MethodInstanceType.StreamAccessor:
				text = "GET";
				text2 = (string.IsNullOrEmpty(text2) ? "application/atom+xml" : text2);
				payloadKind = PayloadKind.Stream;
				break;
			case MethodInstanceType.BinarySecurityDescriptorAccessor:
				text = "GET";
				text2 = (string.IsNullOrEmpty(text2) ? "application/xml" : text2);
				payloadKind = ODataMethodPropertyParser.GetPayloadKind(method, PayloadKind.Property, new string[]
				{
					PayloadKind.Property.ToString(),
					PayloadKind.Value.ToString()
				});
				break;
			case MethodInstanceType.BulkSpecificFinder:
			case MethodInstanceType.BulkAssociatedIdEnumerator:
			case MethodInstanceType.BulkAssociationNavigator:
			case MethodInstanceType.BulkIdEnumerator:
				flag3 = true;
				break;
			}
			if (!flag3)
			{
				obj = this.ExecuteInternal(text, text2, odataConnection, methodInstance, methodInputParameters, methodInputArgs, parameterWithDirectionReturn, payloadKind, flag2, flag);
			}
			return obj;
		}

		// Token: 0x06020F6D RID: 135021 RVA: 0x00B6AF38 File Offset: 0x00B69138
		private object ExecuteInternal(string httpMethod, string mimeType, ODataConnection odataConnection, IMethodInstance methodInstance, IParameterCollection methodInputParameters, object[] methodInputArgs, IParameter parameterWithDirectionReturn, PayloadKind payloadType, bool setupParameters, bool encodeRequest)
		{
			object obj = null;
			IMethod method = methodInstance.GetMethod();
			string odataEntityUrl = ODataMethodPropertyParser.GetODataEntityUrl(method);
			if (string.IsNullOrWhiteSpace(odataEntityUrl))
			{
				throw new InvalidOperationException("Invalid ODataEntity Url in the BDC Model. ODataEntityUrl Null or Empty");
			}
			List<ParameterInputValue> list = null;
			List<ParameterInputValue> list2 = null;
			this.PrepareInput(methodInputParameters, methodInputArgs, out list, out list2);
			ULS.SendTraceTag(84179U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "ODataSystemProxy::ODataEntityUrl before parameter substitution : {0}", new object[] { odataEntityUrl });
			string text = odataEntityUrl;
			if (setupParameters)
			{
				text = this.SetODataUrlParameters(odataConnection.LobSystemStruct, odataEntityUrl, list2);
				ULS.SendTraceTag(84180U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "ODataSystemProxy::ODataEntityUrl after parameter substitution : {0}", new object[] { text });
			}
			IDictionary<string, string> requestHeaders = this.GetRequestHeaders(list);
			bool boolean = ODataSystemPropertyParser.GetBoolean(method.GetProperties(), "ODataSetIFMatchHeader", false);
			if (boolean)
			{
				MethodInstanceType methodInstanceType = methodInstance.MethodInstanceType;
				this.SetETagHeader(methodInstanceType, requestHeaders);
			}
			string absoluteODataUrl = odataConnection.GetAbsoluteODataUrl(text);
			using (IBCSODataResponse ibcsodataResponse = odataConnection.ExecuteODataServiceRequest(absoluteODataUrl, httpMethod, mimeType, requestHeaders, encodeRequest, list2))
			{
				if (parameterWithDirectionReturn != null)
				{
					obj = this.ReadODataResponse(odataConnection, parameterWithDirectionReturn, ibcsodataResponse, payloadType, mimeType, requestHeaders);
				}
			}
			return obj;
		}

		// Token: 0x06020F6E RID: 135022 RVA: 0x00B6B064 File Offset: 0x00B69264
		private void SetETagHeader(MethodInstanceType methodInstType, IDictionary<string, string> requestHeaders)
		{
			if (methodInstType == MethodInstanceType.Deleter || methodInstType == MethodInstanceType.Updater)
			{
				requestHeaders["If-Match"] = "*";
			}
		}

		// Token: 0x06020F6F RID: 135023 RVA: 0x00B6B080 File Offset: 0x00B69280
		private void PrepareInput(IParameterCollection methodInputParameters, object[] methodInputArgs, out List<ParameterInputValue> headerInputValues, out List<ParameterInputValue> nonHeaderInputValues)
		{
			headerInputValues = new List<ParameterInputValue>();
			nonHeaderInputValues = new List<ParameterInputValue>();
			int num = 0;
			foreach (IParameter parameter in methodInputParameters)
			{
				ParameterInputValue parameterInputValue = new ParameterInputValue();
				parameterInputValue.ParameterName = parameter.Name;
				parameterInputValue.Parameter = parameter;
				parameterInputValue.Value = methodInputArgs[num++];
				ITypeDescriptor rootTypeDescriptor = parameter.GetRootTypeDescriptor();
				INamedPropertyDictionary properties = rootTypeDescriptor.GetProperties();
				if (properties.ContainsKey("ODataRequestHeaderName"))
				{
					headerInputValues.Add(parameterInputValue);
				}
				else
				{
					nonHeaderInputValues.Add(parameterInputValue);
				}
			}
			nonHeaderInputValues.Sort(new Comparison<ParameterInputValue>(ParameterInputValue.Comparer));
		}

		// Token: 0x06020F70 RID: 135024 RVA: 0x00B6B144 File Offset: 0x00B69344
		private string SetODataUrlParameters(ILobSystemStruct lobSystemStruct, string odataEntityUrl, List<ParameterInputValue> inputParamDetails)
		{
			string text = odataEntityUrl;
			foreach (ParameterInputValue parameterInputValue in inputParamDetails)
			{
				IParameter parameter = parameterInputValue.Parameter;
				ITypeDescriptor rootTypeDescriptor = parameter.GetRootTypeDescriptor();
				Type type = parameter.TypeReflector.ResolveDotNetType(rootTypeDescriptor.TypeName, lobSystemStruct);
				if (!type.IsAssignableFrom(typeof(DynamicType)) && !type.IsAssignableFrom(typeof(DynamicType[])))
				{
					string text2 = null;
					if (parameterInputValue.Value != null)
					{
						if (!rootTypeDescriptor.IsSortInput)
						{
							if (type.IsAssignableFrom(typeof(string)))
							{
								text2 = (string)parameterInputValue.Value;
								text2 = text2.Replace("'", "''");
								text2 = Uri.EscapeDataString(text2);
							}
							else if (type.IsAssignableFrom(typeof(DateTime)))
							{
								DateTime dateTime = (DateTime)parameterInputValue.Value;
								text2 = XmlConvert.ToString(dateTime, "yyyy-MM-dd'T'HH:mm:ss.fff");
							}
							else if (type.IsAssignableFrom(typeof(DateTimeOffset)))
							{
								DateTimeOffset dateTimeOffset = (DateTimeOffset)parameterInputValue.Value;
								text2 = XmlConvert.ToString(dateTimeOffset, "yyyy-MM-dd'T'HH:mm:ss.fffZ");
							}
							else if (type.IsAssignableFrom(typeof(TimeSpan)))
							{
								TimeSpan timeSpan = (TimeSpan)parameterInputValue.Value;
								text2 = XmlConvert.ToString(timeSpan);
							}
							else if (type.IsAssignableFrom(typeof(short)))
							{
								short num = (short)parameterInputValue.Value;
								text2 = XmlConvert.ToString(num);
							}
							else if (type.IsAssignableFrom(typeof(int)))
							{
								int num2 = (int)parameterInputValue.Value;
								text2 = XmlConvert.ToString(num2);
							}
							else if (type.IsAssignableFrom(typeof(long)))
							{
								long num3 = (long)parameterInputValue.Value;
								text2 = XmlConvert.ToString(num3);
							}
							else if (type.IsAssignableFrom(typeof(bool)))
							{
								bool flag = (bool)parameterInputValue.Value;
								text2 = XmlConvert.ToString(flag);
							}
							else if (type.IsAssignableFrom(typeof(char)))
							{
								char c = (char)parameterInputValue.Value;
								text2 = XmlConvert.ToString(c);
							}
							else if (type.IsAssignableFrom(typeof(byte)))
							{
								byte b = (byte)parameterInputValue.Value;
								text2 = XmlConvert.ToString(b);
							}
							else if (type.IsAssignableFrom(typeof(sbyte)))
							{
								sbyte b2 = (sbyte)parameterInputValue.Value;
								text2 = XmlConvert.ToString(b2);
							}
							else if (type.IsAssignableFrom(typeof(ushort)))
							{
								ushort num4 = (ushort)parameterInputValue.Value;
								text2 = XmlConvert.ToString(num4);
							}
							else if (type.IsAssignableFrom(typeof(uint)))
							{
								uint num5 = (uint)parameterInputValue.Value;
								text2 = XmlConvert.ToString(num5);
							}
							else if (type.IsAssignableFrom(typeof(ulong)))
							{
								ulong num6 = (ulong)parameterInputValue.Value;
								text2 = XmlConvert.ToString(num6);
							}
							else if (type.IsAssignableFrom(typeof(float)))
							{
								float num7 = (float)parameterInputValue.Value;
								text2 = XmlConvert.ToString(num7);
							}
							else if (type.IsAssignableFrom(typeof(double)))
							{
								double num8 = (double)parameterInputValue.Value;
								text2 = XmlConvert.ToString(num8);
							}
							else if (type.IsAssignableFrom(typeof(decimal)))
							{
								decimal num9 = (decimal)parameterInputValue.Value;
								text2 = XmlConvert.ToString(num9);
							}
							else if (type.IsAssignableFrom(typeof(Guid)))
							{
								Guid guid = (Guid)parameterInputValue.Value;
								text2 = XmlConvert.ToString(guid);
							}
							else
							{
								text2 = parameterInputValue.Value.ToString();
							}
						}
						else
						{
							text2 = parameterInputValue.Value.ToString();
						}
					}
					string name = parameter.Name;
					INamedPropertyDictionary properties = rootTypeDescriptor.GetProperties();
					if (properties.ContainsKey("ODataFilterUrl"))
					{
						string text3 = (string)properties["ODataFilterUrl"];
						string text4 = "true";
						if (text2 != null)
						{
							text4 = text3.Replace(name, text2);
						}
						text = text.Replace(name, text4);
					}
					else if (text2 != null)
					{
						if (rootTypeDescriptor.IsSortInput)
						{
							text2 = this.GetODataOrderByParameter(text2);
						}
						text = text.Replace(name, text2);
					}
					else
					{
						text = text.Replace(name, "null");
					}
				}
			}
			return text;
		}

		// Token: 0x06020F71 RID: 135025 RVA: 0x00B6B5FC File Offset: 0x00B697FC
		private object ReadODataResponse(ODataConnection odataConnection, IParameter parameterWithDirectionReturn, IBCSODataResponse odataResponseMsg, PayloadKind payloadKind, string mimeType, IDictionary<string, string> requestHeaders)
		{
			object obj2;
			using (new SPMonitoredScope(true, "ODataServiceProxy.ReadODataResponse - Reading OData Response for Payload : " + payloadKind.ToString(), TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(1000U)
			}))
			{
				object obj = null;
				switch (payloadKind)
				{
				case PayloadKind.Entry:
					obj = ODataLibHelper.ReadODataEntry(odataResponseMsg, parameterWithDirectionReturn, odataConnection.ODataMetadata);
					break;
				case PayloadKind.Feed:
					obj = new ODataFeedReader(parameterWithDirectionReturn, this.connectionManager, odataConnection, odataResponseMsg, mimeType, requestHeaders, this.connectionExplicitlyManaged);
					break;
				case PayloadKind.Value:
					obj = ODataLibHelper.ReadODataValue(odataResponseMsg, odataConnection.ODataMetadata);
					break;
				case PayloadKind.Property:
					obj = ODataLibHelper.ReadODataProperty(odataResponseMsg, parameterWithDirectionReturn, odataConnection.ODataMetadata);
					break;
				case PayloadKind.Collection:
					obj = ODataLibHelper.ReadODataCollection(odataResponseMsg, parameterWithDirectionReturn, odataConnection.ODataMetadata);
					break;
				case PayloadKind.Stream:
				{
					Uri uri = ODataLibHelper.ReadODataStreamUri(odataResponseMsg, parameterWithDirectionReturn, odataConnection.ODataMetadata);
					if (uri != null)
					{
						IBCSODataResponse ibcsodataResponse = odataConnection.ExecuteODataServiceRequest(uri.OriginalString, "GET", "*", requestHeaders, false, null);
						obj = new ODataStreamingAdapterObject(ibcsodataResponse, this.connectionManager, odataConnection, this.connectionExplicitlyManaged);
					}
					break;
				}
				}
				obj2 = obj;
			}
			return obj2;
		}

		// Token: 0x06020F72 RID: 135026 RVA: 0x00B6B730 File Offset: 0x00B69930
		private IDictionary<string, string> GetRequestHeaders(IList<ParameterInputValue> headerInputValues)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (ParameterInputValue parameterInputValue in headerInputValues)
			{
				IParameter parameter = parameterInputValue.Parameter;
				ITypeDescriptor rootTypeDescriptor = parameter.GetRootTypeDescriptor();
				INamedPropertyDictionary properties = rootTypeDescriptor.GetProperties();
				if (properties.ContainsKey("ODataRequestHeaderName"))
				{
					string text = properties["ODataRequestHeaderName"] as string;
					if (parameterInputValue.Value != null)
					{
						string text2 = parameterInputValue.Value.ToString();
						dictionary.Add(text, text2);
					}
				}
			}
			ILobSystem lobSystem = this.lobSystemInstance.GetLobSystem();
			ODataServiceProxy.SetTraceHeader(lobSystem.GetProperties(), dictionary);
			ODataServiceProxy.SetCustomHeaders(this.lobSystemInstance.GetProperties(), dictionary);
			return dictionary;
		}

		// Token: 0x06020F73 RID: 135027 RVA: 0x00B6B800 File Offset: 0x00B69A00
		private string GetODataOrderByParameter(string paramValueXml)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(paramValueXml))
			{
				List<SortingUtils.SortType> listOfSortTypesFromXml = SortingUtils.GetListOfSortTypesFromXml(paramValueXml);
				if (listOfSortTypesFromXml != null && listOfSortTypesFromXml.Count > 0)
				{
					for (int i = 0; i < listOfSortTypesFromXml.Count; i++)
					{
						if (i > 0)
						{
							stringBuilder.Append(",");
						}
						stringBuilder.Append(listOfSortTypesFromXml[i].ColumnName);
						if (listOfSortTypesFromXml[i].Ascending)
						{
							stringBuilder.Append(" asc");
						}
						else
						{
							stringBuilder.Append(" desc");
						}
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06020F74 RID: 135028 RVA: 0x00B6B890 File Offset: 0x00B69A90
		private PayloadKind GetAssociationPayloadKind(IParameter returnParameter)
		{
			PayloadKind payloadKind = PayloadKind.Entry;
			ITypeDescriptor rootTypeDescriptor = returnParameter.GetRootTypeDescriptor();
			Type dotNetType = returnParameter.TypeReflector.GetDotNetType(rootTypeDescriptor);
			if (dotNetType.IsAssignableFrom(typeof(DynamicType)))
			{
				payloadKind = PayloadKind.Entry;
			}
			else if (dotNetType.IsAssignableFrom(typeof(IDynamicTypeEnumerator)))
			{
				payloadKind = PayloadKind.Feed;
			}
			return payloadKind;
		}

		// Token: 0x06020F75 RID: 135029 RVA: 0x00B6B8E0 File Offset: 0x00B69AE0
		internal static void SetTraceHeader(INamedPropertyDictionary lobProperties, IDictionary<string, string> headers)
		{
			headers["SPActivityId"] = ULS.CorrelationGetVisibleID().ToString();
			if (lobProperties.ContainsKey("TraceHeader"))
			{
				string text = lobProperties["TraceHeader"] as string;
				if (string.IsNullOrWhiteSpace(text))
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataSystemPropertyParser_cs0"), new object[] { "TraceHeader", text }));
				}
				HttpContext httpContext = HttpContext.Current;
				if (httpContext != null && httpContext.Request != null)
				{
					NameValueCollection headers2 = httpContext.Request.Headers;
					string text2 = headers2[text];
					if (!string.IsNullOrWhiteSpace(text2))
					{
						headers[text] = text2;
						string text3 = Guid.NewGuid().ToString();
						headers["SPConnectionId"] = text3;
						ULS.SendTraceTag(2433361U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "ConnectionId header '{0}' with value '{1}' sent in the new http request.", new object[] { "SPConnectionId", text3 });
						ULS.SendTraceTag(2433362U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Trace header '{0}' with value '{1}' detected in the incoming request.", new object[] { text, text2 });
					}
				}
			}
		}

		// Token: 0x06020F76 RID: 135030 RVA: 0x00B6BA28 File Offset: 0x00B69C28
		internal static void SetCustomHeaders(INamedPropertyDictionary properties, Dictionary<string, string> requestHeaders)
		{
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			if (requestHeaders == null)
			{
				throw new ArgumentNullException("requestHeaders");
			}
			foreach (string text in properties.Keys)
			{
				if (text.StartsWith("ODataCustomHeader", StringComparison.OrdinalIgnoreCase))
				{
					string text2 = text.Substring("ODataCustomHeader".Length).Trim();
					if (string.IsNullOrEmpty(text2))
					{
						throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataSystemPropertyParser_cs1"), new object[]
						{
							text,
							string.Empty
						}));
					}
					string text3 = properties[text] as string;
					if (!string.IsNullOrWhiteSpace(text3))
					{
						requestHeaders[text2] = text3;
					}
				}
			}
		}

		// Token: 0x0401ABA2 RID: 109474
		private ILobSystemInstance lobSystemInstance;

		// Token: 0x0401ABA3 RID: 109475
		private ODataConnectionManager connectionManager;

		// Token: 0x0401ABA4 RID: 109476
		private bool connectionExplicitlyManaged;
	}
}
