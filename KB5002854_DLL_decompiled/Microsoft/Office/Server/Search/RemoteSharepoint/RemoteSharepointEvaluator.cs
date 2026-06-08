using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Security;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.DataModel.Types.BuiltIn;
using Microsoft.Ceres.Evaluation.Processing;
using Microsoft.Ceres.Evaluation.Processing.Producers;
using Microsoft.Ceres.Evaluation.Processing.Utilities;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.Query.Ims.DataModel.Types;
using Microsoft.Office.Server.Search.Query.Pipeline;
using Microsoft.Office.Server.Search.Query.Pipeline.Utilities;
using Microsoft.Office.Server.Search.Query.Rules;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Client.Search.Query;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.IdentityModel.OAuth2;

namespace Microsoft.Office.Server.Search.RemoteSharepoint;

internal class RemoteSharepointEvaluator : ProducerEvaluator<RemoteSharepointOperator>
{
	private sealed class RemoteSharepointProducer : TransformationBasedProducer<RemoteSharepointOperator>
	{
		internal static readonly Guid LocalSharePointSourceGuid = new Guid("8413CD39-2156-4E00-B54D-11EFD9ABDB89");

		internal static readonly Guid LocalPeopleSourceGuid = new Guid("B09A7990-05EA-4AF9-81EF-EDFAB16C4E31");

		private IQueryPipelineService _queryPipelineService;

		private static string classname = typeof(RemoteSharepointProducer).Name;

		private RemoteSharepointOperator _op;

		private string _serverURL;

		private AuthenticationInformation _authInfo;

		private bool _SPO2SPPDirection;

		private X509Certificate2 _reverseProxyCert;

		private ServicePoint _servicePoint;

		private QueryConfiguration _queryConfiguration;

		private IList<ResultTypeCalculator> _calculators;

		private IUpdateableResultTableCollectionField _resultField;

		private ResultTableCollection _resultTableColl;

		private string _queryId;

		private Guid _remoteSourceId;

		private Guid _sourceId;

		private Guid _SearchServiceApplicationId;

		private Guid _PartitionId;

		private string _Query;

		public RemoteSharepointProducer(RemoteSharepointOperator op, IQueryPipelineService queryPipelineService, IEvaluationContext context)
		{
			_op = op;
			_queryPipelineService = queryPipelineService;
		}

		protected override void Initialize(TransformationHandler handler)
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Expected O, but got Unknown
			_resultField = (IUpdateableResultTableCollectionField)handler.GetHolderFor(_op.ResultTableCollectionFieldName);
		}

		public override void ProcessRecordCore(IRecord record)
		{
			//IL_00ae: Expected O, but got Unknown
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			_resultTableColl = null;
			try
			{
				ReadInputFields(record);
				ULS.SendTraceTag(2389410u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, classname + "Retrieveing data from remote server");
				int tickCount = Environment.TickCount;
				ExecutionContext.Run(_queryConfiguration.UserContext, RetrieveDataFromRemoteServer, null);
				int num = Environment.TickCount - tickCount;
				ULS.SendTraceTag(2488389u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "RemoteSharepoint duration (ms): Local = {0} Remote = {1}", num, (_resultTableColl != null) ? _resultTableColl.ElapsedTime : 0);
				ProcessReceivedRecords();
			}
			catch (RemoteSharepointException ex)
			{
				RemoteSharepointException ex2 = ex;
				ULS.SendTraceTag(2389411u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, classname + Logs.ExceptionInfo((Exception)(object)ex2));
				LogIfClientCertificatesDontMatch();
				throw ex2;
			}
			catch (WebException ex3)
			{
				ULS.SendTraceTag(2389440u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, classname + Logs.ExceptionInfo((Exception)ex3));
				LogIfClientCertificatesDontMatch();
				string text = RemoteSharepointException.RemoteSharepointExceptionMessage((RemoteSharePointExceptionType)1, ex3.ToString());
				throw new RemoteSharepointException(text);
			}
			catch (Exception ex4)
			{
				ULS.SendTraceTag(2389441u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, classname + Logs.ExceptionInfo(ex4));
				LogIfClientCertificatesDontMatch();
				string text2 = RemoteSharepointException.RemoteSharepointExceptionMessage((RemoteSharePointExceptionType)0, ex4.ToString());
				throw new RemoteSharepointException(text2);
			}
			base.SetNextRecord();
		}

		private void LogIfClientCertificatesDontMatch()
		{
			if (_reverseProxyCert != null && _servicePoint != null)
			{
				if (_servicePoint.ClientCertificate == null)
				{
					ULS.SendTraceTag(19011230u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, classname + $"No client certificate sent (client authentication not requested, or certificate with thumbprint {_reverseProxyCert.Thumbprint} did not satisfy server requirements).");
				}
				else if (!(_servicePoint.ClientCertificate is X509Certificate2 x509Certificate))
				{
					ULS.SendTraceTag(19011231u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, classname + $"Could not cast received client certificate to X509Certificate2. Expected certificate with thumbprint: {_reverseProxyCert.Thumbprint}");
				}
				else if (x509Certificate.Thumbprint != _reverseProxyCert.Thumbprint)
				{
					ULS.SendTraceTag(19011232u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, classname + $"Client certificate thumbprints does not match. Expected {_reverseProxyCert.Thumbprint}, got {x509Certificate.Thumbprint}.");
				}
				else
				{
					ULS.SendTraceTag(19011233u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, classname + $"Client certificate with thumbprint {x509Certificate.Thumbprint} was used for client authentication");
				}
			}
		}

		private void ProcessReceivedRecords()
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected O, but got Unknown
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Expected O, but got Unknown
			ULS.SendTraceTag(2389442u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, classname + "Transforming data");
			_resultField.ResultTableCollectionValue = new ResultTableCollection();
			if (_resultTableColl == null)
			{
				return;
			}
			foreach (ResultTable item in (ClientValueObjectCollection<ResultTable>)(object)_resultTableColl)
			{
				if (item.TableType != KnownTableTypes.RelevantResults && item.TableType != KnownTableTypes.RefinementResults)
				{
					continue;
				}
				DataTable dataTable = new DataTable("Items");
				dataTable.Locale = CultureInfo.InvariantCulture;
				ResultTable val = new ResultTable(dataTable, item.TableType, item.RowCount, item.TotalRows, false, 0);
				val.TotalRowsIncludingDuplicates = item.TotalRowsIncludingDuplicates;
				List<string> list = new List<string>();
				List<Type> list2 = new List<Type>();
				List<bool> list3 = new List<bool>();
				Dictionary<string, int> dictionary = new Dictionary<string, int>();
				foreach (IDictionary<string, object> resultRow in item.ResultRows)
				{
					foreach (KeyValuePair<string, object> item2 in resultRow)
					{
						int value = -1;
						if (!dictionary.TryGetValue(item2.Key, out value))
						{
							string text = "";
							value = list2.Count;
							dictionary[item2.Key] = value;
							list3.Add(item: false);
							list2.Add(text.GetType());
							list.Add(item2.Key);
						}
						if (!list3[value])
						{
							if (item2.Value == null)
							{
								continue;
							}
							if (("DocId".Equals(list[value], StringComparison.InvariantCultureIgnoreCase) || "WorkId".Equals(list[value], StringComparison.InvariantCultureIgnoreCase)) && item.TableType == KnownTableTypes.RelevantResults)
							{
								if (item2.Value.GetType() != typeof(long))
								{
									list2[value] = typeof(long);
									list3[value] = true;
									ULS.SendTraceTag(23635789u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, classname + "Changed type of field: Table RelevantResults: Field name: {0}, changed type from type: {1} to Systm.Int64", list[value], item2.Value.GetType().ToString());
								}
							}
							else
							{
								list2[value] = item2.Value.GetType();
								list3[value] = true;
							}
						}
						else
						{
							if (item2.Value == null || !(list2[value] != item2.Value.GetType()))
							{
								continue;
							}
							if (list2[value] == typeof(int) && item2.Value is double)
							{
								list2[value] = item2.Value.GetType();
								if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
								{
									ULS.SendTraceTag(22066052u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, classname + $"Changed type of field: Table {item.TableType}: Field {item2.Key}, changed type from System.Int32 to {list2[value].ToString()}");
								}
							}
							else if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
							{
								ULS.SendTraceTag(2389443u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, classname + $"Table {item.TableType}: Field {item2.Key} in a row is of type {item2.Value.GetType().ToString()}, but in one of the previous rows it was of type {list2[value].ToString()}");
							}
						}
					}
				}
				for (int i = 0; i < list2.Count; i++)
				{
					val.AddColumn(new DataColumn(list[i], list2[i]));
				}
				if (!dictionary.ContainsKey("ResultTypeId"))
				{
					val.AddColumn(new DataColumn("ResultTypeId", typeof(int)));
				}
				foreach (IDictionary<string, object> resultRow2 in item.ResultRows)
				{
					DataRow dataRow = val.Table.NewRow();
					foreach (KeyValuePair<string, object> item3 in resultRow2)
					{
						try
						{
							dataRow[item3.Key] = ((item3.Value == null) ? DBNull.Value : item3.Value);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(2389444u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, classname + string.Format("Exception while assigning column {0} value {1}: {2}", item3.Key, (item3.Value == null) ? "null" : item3.Value, ex.ToString()));
						}
					}
					if (_calculators != null && item.TableType == KnownTableTypes.RelevantResults)
					{
						for (int num = _calculators.Count - 1; num >= 0; num--)
						{
							ResultTypeCalculator val2 = _calculators[num];
							int num2 = 0;
							if (val2.Execute(dataRow, ref num2))
							{
								dataRow["ResultTypeId"] = num2;
								ULS.SendTraceTag(2389445u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, classname + $"Calculated result type {num2}");
								break;
							}
							ULS.SendTraceTag(2389446u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, classname + "Failed to calculate result type");
						}
					}
					val.Table.Rows.Add(dataRow);
				}
				ULS.SendTraceTag(2389447u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, classname + $"{val.Table.Rows.Count} rows transformed");
				foreach (KeyValuePair<string, object> property in item.Properties)
				{
					try
					{
						if (property.Key != "ResultType")
						{
							val.Properties[property.Key] = property.Value;
						}
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(2389448u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, classname + $"Exception while setting ResultTable property {property.Key}: {Logs.ExceptionInfo(ex2)}");
					}
				}
				_resultField.ResultTableCollectionValue.Add(val);
			}
		}

		private void ReadSsoAuthData()
		{
			//IL_0342: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected O, but got Unknown
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Expected O, but got Unknown
			//IL_0303: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0225: Expected O, but got Unknown
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_022b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0230: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_0235: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Expected I4, but got Unknown
			//IL_037f: Unknown result type (might be due to invalid IL or missing references)
			if (SearchHelper.IsSearchSKU)
			{
				string text = RemoteSharepointException.RemoteSharepointExceptionMessage((RemoteSharePointExceptionType)3, StringResourceManager.GetString((LocStringId)2263));
				throw new RemoteSharepointException(text);
			}
			SsoAuthData val = (SsoAuthData)_authInfo.Data;
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TWSRemoveSecureStoreProxy))
			{
				if (_authInfo == null)
				{
					ULS.SendTraceTag(36312270u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "_authInfo is null");
				}
				if (val == null)
				{
					ULS.SendTraceTag(36312271u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "authData is null");
				}
			}
			SecureStoreCredentialCollection val2 = null;
			_reverseProxyCert = null;
			try
			{
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TWSRemoveSecureStoreProxy))
				{
					ULS.SendTraceTag(35414171u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Using flighted version of retrieving credentials - checking query properties first");
					val2 = GetCredentialsFromQueryProperties(val.SsoAppId);
					if (val2 != null)
					{
						ULS.SendTraceTag(35414172u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Successfully retrieved credentials from query properties");
					}
					else
					{
						ULS.SendTraceTag(35414173u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Failed to retrieve credentials from query properties, will need to use secure store provider. Appid: " + val.SsoAppId);
					}
				}
				else
				{
					ULS.SendTraceTag(36963464u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "TWSRemoveSecureStoreProxy flight is disabled.");
				}
				if (val2 == null)
				{
					if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TWSRemoveSecureStoreProxyCall))
					{
						string text2 = (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TWSRemoveSecureStoreProxy) ? "enabled" : "disabled");
						string text3 = "Failed to retrieve certificate from properties, not calling secure store proxy due to TWSRemoveSecureStoreProxyCall flight being enabled. WSRemoveSecureStoreProxy flight is " + text2;
						ULS.SendTraceTag(36815637u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, text3);
						string text4 = RemoteSharepointException.RemoteSharepointExceptionMessage((RemoteSharePointExceptionType)2, text3);
						throw new RemoteSharepointException(text4);
					}
					SPServiceContextScope val3 = new SPServiceContextScope(_queryConfiguration.ServiceContext);
					try
					{
						ISecureStoreProvider val4 = SecureStoreProviderFactory.Create();
						if (val4 == null)
						{
							string text5 = RemoteSharepointException.RemoteSharepointExceptionMessage((RemoteSharePointExceptionType)2, StringResourceManager.GetString((LocStringId)4084));
							if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TWSRemoveSecureStoreProxy))
							{
								ULS.SendTraceTag(36963465u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Secure store provider NOT created: " + text5);
							}
							throw new RemoteSharepointException(text5);
						}
						ULS.SendTraceTag(36312272u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "Secure store provider created. Trying to fetch certificate with appid " + val.SsoAppId);
						val2 = TaskTimeout.GetRestrictedCredentialsTimeout(val4, val.SsoAppId, 1000);
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
				}
				SecureString secureString = null;
				SecureString secureString2 = null;
				if (val2 != null)
				{
					foreach (SecureStoreCredential item in (ReadOnlyCollection<ISecureStoreCredential>)(object)val2)
					{
						SecureStoreCredential val5 = item;
						if (val5 != null)
						{
							SecureStoreCredentialType credentialType = val5.CredentialType;
							switch (credentialType - 7)
							{
							case 0:
								secureString = val5.Credential;
								ULS.SendTraceTag(2389449u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, classname + "RemoteSharepointProducer.ReadSsoAuthData() - certificate is found");
								break;
							case 1:
								secureString2 = val5.Credential;
								ULS.SendTraceTag(2389450u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, classname + "RemoteSharepointProducer.ReadSsoAuthData() - certificate password is found");
								break;
							}
						}
					}
				}
				if (secureString == null)
				{
					string text6 = string.Format(StringResourceManager.GetString((LocStringId)4085), val.SsoAppId);
					string text7 = RemoteSharepointException.RemoteSharepointExceptionMessage((RemoteSharePointExceptionType)2, text6);
					if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TWSRemoveSecureStoreProxy))
					{
						ULS.SendTraceTag(36963466u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Secure certificate is null: " + text7);
					}
					throw new RemoteSharepointException(text7);
				}
				if (secureString2 != null)
				{
					_reverseProxyCert = SecureStoreCertificateHelper.ToCertificate(secureString, secureString2, X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.Exportable | X509KeyStorageFlags.PersistKeySet);
				}
				else
				{
					_reverseProxyCert = SecureStoreCertificateHelper.ToCertificate(secureString);
				}
			}
			catch (Exception ex)
			{
				string text8 = RemoteSharepointException.RemoteSharepointExceptionMessage((RemoteSharePointExceptionType)2, ex.Message);
				throw new RemoteSharepointException(text8);
			}
			finally
			{
				if (val2 != null)
				{
					val2.Dispose();
				}
			}
			if (_reverseProxyCert == null)
			{
				string text9 = string.Format(StringResourceManager.GetString((LocStringId)4085), val.SsoAppId);
				string text10 = RemoteSharepointException.RemoteSharepointExceptionMessage((RemoteSharePointExceptionType)2, text9);
				throw new RemoteSharepointException(text10);
			}
			bool flag = false;
			Stopwatch stopwatch = Stopwatch.StartNew();
			try
			{
				flag = _reverseProxyCert.Verify();
			}
			catch (Exception arg)
			{
				ULS.SendTraceTag(19011234u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, classname + $"RemoteSharepointProducer.ReadSsoAuthData() - Failed to verify certificate: {arg}");
			}
			stopwatch.Stop();
			ULS.SendTraceTag(2389451u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, classname + $"RemoteSharepointProducer.ReadSsoAuthData() - _reverseProxyCert is ready. Certificate is valid: {flag}, time to verify: {stopwatch.ElapsedMilliseconds}ms, has private key: {_reverseProxyCert.HasPrivateKey}, thumbprint: {_reverseProxyCert.Thumbprint}, subject: {_reverseProxyCert.SubjectName.Name}, issuer name: {_reverseProxyCert.IssuerName.Name}");
		}

		private SecureStoreCredentialCollection GetCredentialsFromQueryProperties(string appid)
		{
			SecureStoreCredentialCollection result = null;
			SerializableSecureStoreCredentialCollection val = null;
			object obj = null;
			string text = "certificate." + appid;
			if (_queryConfiguration.QueryProperties.TryGetValue(text, ref obj))
			{
				try
				{
					val = (SerializableSecureStoreCredentialCollection)((obj is SerializableSecureStoreCredentialCollection) ? obj : null);
					result = val.ToSecureStoreCredentialCollection();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(35414174u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, classname + Logs.ExceptionInfo(ex));
				}
			}
			return result;
		}

		private void ReadInputFields(IRecord record)
		{
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Expected O, but got Unknown
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Expected O, but got Unknown
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Expected O, but got Unknown
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Expected O, but got Unknown
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Expected O, but got Unknown
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_0249: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Expected O, but got Unknown
			//IL_023b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0496: Unknown result type (might be due to invalid IL or missing references)
			//IL_050a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0511: Invalid comparison between Unknown and I4
			//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0382: Unknown result type (might be due to invalid IL or missing references)
			//IL_0467: Unknown result type (might be due to invalid IL or missing references)
			int num = ((RecordProducerBase<RemoteSharepointOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position("SearchApplicationId");
			IGuidField val = (IGuidField)((IFieldTuple)record)[num];
			_SearchServiceApplicationId = val.GuidValue ?? Guid.Empty;
			int num2 = ((RecordProducerBase<RemoteSharepointOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position("PartitionId");
			IGuidField val2 = (IGuidField)((IFieldTuple)record)[num2];
			_PartitionId = val2.GuidValue ?? Guid.Empty;
			int num3 = ((RecordProducerBase<RemoteSharepointOperator>)(object)this).Operator.SingleInput.RecordSetType.RecordType.Position("Query");
			IStringField val3 = (IStringField)((IFieldTuple)record)[num3];
			_Query = (((IField)val3).IsNull() ? "" : val3.StringValue);
			IGuidField val4 = null;
			IGuidField val5 = null;
			IGuidField val6 = null;
			int position = ((RecordProducerBase<RemoteSharepointOperator>)(object)this).InputProperties.RecordSetType.RecordType["CorrelationId"].Position;
			int position2 = ((RecordProducerBase<RemoteSharepointOperator>)(object)this).InputProperties.RecordSetType.RecordType["ParentCorrelationId"].Position;
			int position3 = ((RecordProducerBase<RemoteSharepointOperator>)(object)this).InputProperties.RecordSetType.RecordType["SourceId"].Position;
			if (_queryPipelineService == null)
			{
				string text = RemoteSharepointException.RemoteSharepointExceptionMessage((RemoteSharePointExceptionType)4, StringResourceManager.GetString((LocStringId)4086));
				throw new RemoteSharepointException(text);
			}
			val4 = (IGuidField)((IFieldTuple)record)[position];
			val5 = (IGuidField)((IFieldTuple)record)[position2];
			Guid guid = Guid.Empty;
			if (Guid.Empty == guid && val5 != null)
			{
				guid = val5.GuidValue ?? Guid.Empty;
			}
			if (Guid.Empty == guid && val4 != null)
			{
				guid = val4.GuidValue ?? Guid.Empty;
			}
			_queryConfiguration = _queryPipelineService.GetQueryConfiguration(guid);
			if (_queryConfiguration == null)
			{
				string text2 = RemoteSharepointException.RemoteSharepointExceptionMessage((RemoteSharePointExceptionType)4, StringResourceManager.GetString((LocStringId)4087));
				throw new RemoteSharepointException(text2);
			}
			val6 = (IGuidField)((IFieldTuple)record)[position3];
			_sourceId = val6.GuidValue ?? Guid.Empty;
			ISource source = _queryConfiguration.GetSource(_sourceId);
			_calculators = _queryConfiguration.GetResultTypeCalculators(_sourceId);
			if (source.ProviderId == SearchProvider.RemoteSharePointProviderGuid)
			{
				_remoteSourceId = LocalSharePointSourceGuid;
				QueryTransformProperties overrideProperties = source.QueryTransform.OverrideProperties;
				object obj = null;
				if (overrideProperties != null && ((PropertyBag)overrideProperties).TryGetValue("OverrideSourceId", ref obj))
				{
					if (!Guid.TryParse(obj.ToString(), out var result))
					{
						string text3 = "The OverrideSourceId " + obj.ToString() + " could not be parsed to Guid.";
						string text4 = RemoteSharepointException.RemoteSharepointExceptionMessage((RemoteSharePointExceptionType)5, text3);
						ULS.SendTraceTag(20525725u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, classname + text3);
						throw new RemoteSharepointException(text4);
					}
					_remoteSourceId = result;
					if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
					{
						ULS.SendTraceTag(20525724u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, classname + "RemoteSharePointProviderGuid has been overwritten to " + result);
					}
				}
			}
			else
			{
				if (!(source.ProviderId == SearchProvider.RemotePeopleProviderGuid))
				{
					string text5 = string.Format(StringResourceManager.GetString((LocStringId)4088), source.ProviderId);
					string text6 = RemoteSharepointException.RemoteSharepointExceptionMessage((RemoteSharePointExceptionType)4, text5);
					throw new RemoteSharepointException(text6);
				}
				_remoteSourceId = LocalPeopleSourceGuid;
				QueryTransformProperties overrideProperties2 = source.QueryTransform.OverrideProperties;
				object obj2 = null;
				if (overrideProperties2 != null && ((PropertyBag)overrideProperties2).TryGetValue("OverridePeopleSourceId", ref obj2))
				{
					if (!Guid.TryParse(obj2.ToString(), out var result2))
					{
						string text7 = "The OverridePeopleSourceId " + obj2.ToString() + " could not be parsed to Guid.";
						string text8 = RemoteSharepointException.RemoteSharepointExceptionMessage((RemoteSharePointExceptionType)5, text7);
						ULS.SendTraceTag(20525727u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, classname + text7);
						throw new RemoteSharepointException(text8);
					}
					_remoteSourceId = result2;
					if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
					{
						ULS.SendTraceTag(20525726u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, classname + "RemotePeopleProviderGuid has been overwritten to " + result2);
					}
				}
			}
			_serverURL = source.ConnectionUrlTemplate;
			ULS.SendTraceTag(2389452u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, classname + "Remote sharepoint Server URL = <name>" + _serverURL + "</name>");
			_authInfo = source.AuthInfo;
			if (_authInfo == null)
			{
				string text9 = RemoteSharepointException.RemoteSharepointExceptionMessage((RemoteSharePointExceptionType)4, StringResourceManager.GetString((LocStringId)4089));
				throw new RemoteSharepointException(text9);
			}
			_SPO2SPPDirection = (int)_authInfo.AuthenticationType == 10;
			if (_SPO2SPPDirection)
			{
				ReadSsoAuthData();
			}
		}

		private void FillKeywordQuery(KeywordQuery query, IReadOnlyPropertyCollection src)
		{
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Expected O, but got Unknown
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_028e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0294: Expected O, but got Unknown
			//IL_029b: Unknown result type (might be due to invalid IL or missing references)
			KeywordQueryProperties val = (KeywordQueryProperties)(object)((src is KeywordQueryProperties) ? src : null);
			query.HiddenConstraints = val.HiddenConstraints;
			query.Refiners = val.Refiners;
			query.RefinementFilters.Clear();
			StringEnumerator enumerator = val.RefinementFilters.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					query.RefinementFilters.Add(current);
				}
			}
			finally
			{
				if (enumerator is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
			FillSelectProperties(query, val);
			query.SortList.Clear();
			foreach (Sort sort in val.SortList)
			{
				Sort val2 = sort;
				query.SortList.Add(val2.Property, (SortDirection)val2.Direction);
			}
			_queryId = Guid.NewGuid().ToString();
			((Query)query).Culture = ((QueryProperties)val).Culture.LCID;
			((Query)query).EnableNicknames = ((QueryProperties)val).EnableNicknames;
			((Query)query).EnablePhonetic = ((QueryProperties)val).EnablePhonetic;
			((Query)query).EnableStemming = ((QueryProperties)val).EnableStemming;
			((Query)query).QueryText = _Query;
			((Query)query).RankingModelId = ((QueryProperties)val).RankingModelId;
			((Query)query).RowLimit = ((QueryProperties)val).RowLimit;
			((Query)query).RowsPerPage = ((QueryProperties)val).RowsPerPage;
			((Query)query).SourceId = _remoteSourceId;
			((Query)query).StartRow = ((QueryProperties)val).StartRow;
			((Query)query).BlockDedupeMode = ((QueryProperties)val).BlockDedupeMode;
			((Query)query).BypassResultTypes = ((QueryProperties)val).BypassResultTypes;
			query.CollapseSpecification = val.CollapseSpecification;
			((Query)query).DesiredSnippetLength = ((QueryProperties)val).DesiredSnippetLength;
			((Query)query).EnableInterleaving = ((QueryProperties)val).EnableInterleaving;
			((Query)query).EnableNicknames = ((QueryProperties)val).EnableNicknames;
			((Query)query).EnableOrderingHitHighlightedProperty = ((QueryProperties)val).EnableOrderingHitHighlightedProperty;
			((Query)query).EnableQueryRules = false;
			query.EnableSorting = val.EnableSorting;
			((Query)query).GenerateBlockRankLog = ((QueryProperties)val).GenerateBlockRankLog;
			((Query)query).HitHighlightedMultivaluePropertyLimit = ((QueryProperties)val).HitHighlightedMultivaluePropertyLimit;
			((Query)query).MaxSnippetLength = ((QueryProperties)val).MaxSnippetLength;
			((Query)query).ProcessBestBets = ((QueryProperties)val).ProcessBestBets;
			((Query)query).ProcessPersonalFavorites = ((QueryProperties)val).ProcessPersonalFavorites;
			((Query)query).QueryTag = ((QueryProperties)val).QueryTag;
			((Query)query).ResultsUrl = ((QueryProperties)val).ResultsUrl;
			((Query)query).ShowPeopleNameSuggestions = ((QueryProperties)val).ShowPeopleNameSuggestions;
			((Query)query).SummaryLength = ((QueryProperties)val).SummaryLength;
			((Query)query).TotalRowsExactMinimum = ((QueryProperties)val).TotalRowsExactMinimum;
			((Query)query).TrimDuplicates = ((QueryProperties)val).TrimDuplicates;
			query.TrimDuplicatesIncludeId = val.TrimDuplicatesIncludeId;
			((Query)query).UILanguage = ((QueryProperties)val).UILanguage;
			query.ReorderingRules.Clear();
			foreach (ReorderingRule reorderingRule in val.ReorderingRules)
			{
				ReorderingRule val3 = reorderingRule;
				query.ReorderingRules.Add((ReorderingRuleMatchType)val3.MatchType, val3.MatchValue, val3.Boost);
			}
			if (((QueryProperties)val).ContainsKey("EnableDynamicGroups"))
			{
				bool flag = (bool)((QueryProperties)val)["EnableDynamicGroups"];
				query.Properties["EnableDynamicGroups"] = flag;
			}
			else
			{
				query.Properties["EnableDynamicGroups"] = true;
			}
			if (((QueryProperties)val).Timeout < 0 || ((QueryProperties)val).Timeout > 60000)
			{
				((Query)query).Timeout = 60000;
				if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(7342103u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, classname + $", Query Timeout has been reset from: '{((QueryProperties)val).Timeout}' seconds to: '{((Query)query).Timeout}' seconds.");
				}
			}
			else
			{
				((Query)query).Timeout = ((QueryProperties)val).Timeout;
			}
			query.Properties["RemoteSP_OriginalQueryText"] = ((QueryProperties)val).OriginalQueryText;
			if (((QueryProperties)val).ContainsKey(SearchAlert.PropBagKey_AlertBaselineTime))
			{
				DateTime dateTime = (DateTime)((QueryProperties)val)[SearchAlert.PropBagKey_AlertBaselineTime];
				if (dateTime.CompareTo(DateTime.MinValue) == 1)
				{
					query.Properties[SearchAlert.PropBagKey_AlertBaselineTime] = dateTime;
					query.Properties[SearchAlert.PropBagKey_ChangeType] = ((QueryProperties)val)[SearchAlert.PropBagKey_ChangeType];
				}
			}
		}

		private void FillSelectProperties(KeywordQuery query, KeywordQueryProperties props)
		{
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			query.SelectProperties.Clear();
			StringEnumerator enumerator = props.SelectProperties.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					if (!hashSet.Contains(current))
					{
						query.SelectProperties.Add(current);
						hashSet.Add(current);
					}
				}
			}
			finally
			{
				if (enumerator is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
			if (_calculators != null)
			{
				foreach (ResultTypeCalculator calculator in _calculators)
				{
					IRecordTypeDescriptor compatibleRecDescr = ((ExpressionBaseCompatibleRec<int>)(object)calculator).CompatibleRecDescr;
					foreach (FieldOccurrence item in (IEnumerable<FieldOccurrence>)compatibleRecDescr)
					{
						if (!hashSet.Contains(item.Name))
						{
							query.SelectProperties.Add(item.Name);
							hashSet.Add(item.Name);
							ULS.SendTraceTag(2389453u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, classname + $"Adding a field to SelectFields because it is needed for Result Type calculation");
						}
					}
					if (calculator.AlwaysSelectFields != null)
					{
						foreach (string alwaysSelectField in calculator.AlwaysSelectFields)
						{
							if (!hashSet.Contains(alwaysSelectField))
							{
								query.SelectProperties.Add(alwaysSelectField);
								hashSet.Add(alwaysSelectField);
								ULS.SendTraceTag(2389454u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, classname + $"Adding a field to SelectFields because it is needed for Result Type display");
							}
						}
					}
				}
				return;
			}
			ULS.SendTraceTag(2389455u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, classname + "There are no Result Type Calculators");
		}

		private void SPP2SPO_ExecutingWebRequest(object sender, WebRequestEventArgs e)
		{
			e.WebRequestExecutor.RequestHeaders.Add(HttpRequestHeader.Authorization, "Bearer");
		}

		private void SPO2SPP_ExecutingWebRequest(object sender, WebRequestEventArgs e)
		{
			ULS.SendTraceTag(19011235u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, classname + $"Adding client certificate to web request with thumbprint: {_reverseProxyCert.Thumbprint}");
			e.WebRequestExecutor.RequestHeaders.Add(HttpRequestHeader.Authorization, "Bearer");
			e.WebRequestExecutor.WebRequest.ClientCertificates.Add(_reverseProxyCert);
			_servicePoint = e.WebRequestExecutor.WebRequest.ServicePoint;
		}

		private void RetrieveDataFromRemoteServer(object unused)
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Expected O, but got Unknown
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Expected O, but got Unknown
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Expected O, but got Unknown
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Expected O, but got Unknown
			_resultTableColl = null;
			ClientContext val = new ClientContext(_serverURL);
			try
			{
				SPServiceContext serviceContext = _queryConfiguration.ServiceContext;
				SPServiceContextScope val2 = new SPServiceContextScope(serviceContext);
				try
				{
					((ClientRuntimeContext)val).Credentials = (ICredentials)SPOAuth2BearerCredentials.Create();
					if (!_SPO2SPPDirection)
					{
						((ClientRuntimeContext)val).ExecutingWebRequest += SPP2SPO_ExecutingWebRequest;
					}
					else
					{
						((ClientRuntimeContext)val).ExecutingWebRequest += SPO2SPP_ExecutingWebRequest;
					}
					SearchExecutor val3 = new SearchExecutor((ClientRuntimeContext)(object)val);
					KeywordQuery[] array = (KeywordQuery[])(object)new KeywordQuery[1];
					string[] array2 = new string[1];
					KeywordQuery val4 = new KeywordQuery((ClientRuntimeContext)(object)val);
					FillKeywordQuery(val4, _queryConfiguration.QueryProperties);
					array[0] = val4;
					array2[0] = _queryId;
					ClientResult<IDictionary<string, ResultTableCollection>> val5 = val3.ExecuteQueries(array2, (Query[])(object)array, false);
					((ClientRuntimeContext)val).ExecuteQuery();
					foreach (KeyValuePair<string, ResultTableCollection> item in val5.Value)
					{
						if (_queryId == item.Key)
						{
							_resultTableColl = item.Value;
							break;
						}
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			if (_resultTableColl == null)
			{
				ULS.SendTraceTag(2389456u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, classname + "Failed to receive result tables for the query from remote sharepoint server");
			}
		}
	}

	private IQueryPipelineService _queryPipelineService;

	public RemoteSharepointEvaluator(IRemoteSharepointService service)
	{
		_queryPipelineService = service.QueryPipelineService;
	}

	protected override IRecordProducer GetProducer(RemoteSharepointOperator op, IRecordSetTypeDescriptor type, IEvaluationContext context)
	{
		return (IRecordProducer)(object)new RemoteSharepointProducer(op, _queryPipelineService, context);
	}
}
