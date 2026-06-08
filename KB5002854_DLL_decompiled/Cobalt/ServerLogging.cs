using System;
using System.Linq;
using System.Reflection;
using System.Text;
using Cobalt.AllMetrics;

namespace Cobalt;

public static class ServerLogging
{
	[Flags]
	public enum ConciseStatementOptions
	{
		Default = 0,
		Metrics = 1,
		RequestOptions = 2,
		CategoryOptions = 4,
		All = 0xF
	}

	private static bool ShouldParameterBeLogged(Type typeOfParameter, string paramName, object value)
	{
		if (typeOfParameter == typeof(CellId) && (CellId)value == CellId.Nil)
		{
			return false;
		}
		if (typeOfParameter == typeof(bool) && !(bool)value)
		{
			return false;
		}
		if (value == null)
		{
			return false;
		}
		if (typeOfParameter.IsAssignableFrom(typeof(Knowledge)))
		{
			return false;
		}
		if (typeOfParameter.IsGenericType)
		{
			return false;
		}
		if (paramName == "StorageIndexId")
		{
			return false;
		}
		if (paramName == "DataElementQuotaInBytes" && (ulong)value == 3670016)
		{
			return false;
		}
		return true;
	}

	public static string GetConciseStatement(RequestBatch requestBatch, ConciseStatementOptions options = ConciseStatementOptions.Default)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("CobaltRoundtrip [Requests={0}]", checked(requestBatch.Requests.Count() - requestBatch.Requests.Count((Request x) => x.RequestCategory == RequestCategory.NoOp)));
			if (requestBatch.HasExecuted)
			{
				ResourceConsumptionMetrics metrics = requestBatch.GetMetrics<ResourceConsumptionMetrics>();
				if (metrics != null && metrics.WallClockTimeInMsec() != 0)
				{
					stringBuilder.AppendFormat(" [ExecutionTime={0}msec]", metrics.WallClockTimeInMsec());
				}
			}
			RequestCategory[] requestCategories = new RequestCategory[1];
			if (requestBatch.GetRequests(requestCategories).Any())
			{
				DataElementCollection requestDataElementCollection = requestBatch.CellRequestBatchOption.Input.RequestDataElementCollection;
				DataElementCollection responseDataElementCollection = requestBatch.CellRequestBatchOption.Output.ResponseDataElementCollection;
				if (requestDataElementCollection.TotalObjectDataSize != 0)
				{
					stringBuilder.AppendFormat(" [RequestDataElementCollection Elements={0} Size={1}]", requestDataElementCollection.Count, requestDataElementCollection.TotalObjectDataSize);
				}
				if (responseDataElementCollection.TotalObjectDataSize != 0)
				{
					stringBuilder.AppendFormat(" [ResponseDataElementCollection Elements={0} Size={1}]", responseDataElementCollection.Count, responseDataElementCollection.TotalObjectDataSize);
				}
			}
			if ((options & ConciseStatementOptions.CategoryOptions) != ConciseStatementOptions.Default)
			{
				foreach (RequestBatchOption theOption in requestBatch.RequestBatchOptions.TheOptions)
				{
					stringBuilder.AppendFormat(" [{0} Input=", theOption);
					InputData inputObject = theOption.InputObject;
					FieldInfo[] fields = inputObject.GetType().GetFields();
					foreach (FieldInfo fieldInfo in fields)
					{
						object value = fieldInfo.GetValue(inputObject);
						if (value != null)
						{
							stringBuilder.AppendFormat("[{0}={1}]", fieldInfo.Name, value);
						}
					}
					PropertyInfo[] properties = inputObject.GetType().GetProperties();
					foreach (PropertyInfo propertyInfo in properties)
					{
						object value2 = propertyInfo.GetValue(inputObject, null);
						if (value2 != null)
						{
							stringBuilder.AppendFormat("[{0}={1}]", propertyInfo.Name, value2);
						}
					}
					stringBuilder.Append(" Output=");
					OutputData outputObject = theOption.OutputObject;
					FieldInfo[] fields2 = outputObject.GetType().GetFields();
					foreach (FieldInfo fieldInfo2 in fields2)
					{
						object value3 = fieldInfo2.GetValue(outputObject);
						if (value3 != null)
						{
							stringBuilder.AppendFormat("[{0}={1}]", fieldInfo2.Name, value3);
						}
					}
					PropertyInfo[] properties2 = outputObject.GetType().GetProperties();
					foreach (PropertyInfo propertyInfo2 in properties2)
					{
						object value4 = propertyInfo2.GetValue(outputObject, null);
						if (value4 != null)
						{
							stringBuilder.AppendFormat("[{0}={1}]", propertyInfo2.Name, value4);
						}
					}
					stringBuilder.Append("]");
				}
			}
			foreach (Request request in requestBatch.Requests)
			{
				if (request.RequestCategory == RequestCategory.NoOp)
				{
					continue;
				}
				ErrorValue errorValue = ErrorValue.Nil;
				string arg;
				if (!request.Completed)
				{
					arg = "NotCompleted";
				}
				else if (request.CompletedSuccessfully)
				{
					arg = "Success";
				}
				else
				{
					arg = request.Error.ToString();
					errorValue = request.Error.ErrorValue;
				}
				string arg2 = ((!request.DirectedAtSinglePartition) ? "(multiple)" : ((request.PartitionId == FilePartitionId.Content) ? "Default" : ((request.PartitionId == FilePartitionId.CoauthMetadata) ? "Metadata" : ((!(request.PartitionId == FilePartitionId.O14EditorsTable)) ? request.PartitionId.GuidId.ToString("B") : "Editors"))));
				stringBuilder.AppendFormat("**[{0} Error={1} Id={2}", request.GetType(), arg, request.RequestId);
				if (request.RequestCategory == RequestCategory.Cell)
				{
					stringBuilder.AppendFormat(" PartitionId={0}", arg2);
				}
				CellRequestConciseLoggingMetrics metrics2 = request.GetMetrics<CellRequestConciseLoggingMetrics>();
				if (metrics2 != null)
				{
					_ = metrics2.CoauthSessionID;
					stringBuilder.AppendFormat(" CoauthSessId={0}", metrics2.CoauthSessionID.ToString("B"));
					stringBuilder.AppendFormat(" NumEditors={0}", metrics2.NumberOfEditors);
				}
				CoauthRequestConciseLoggingMetrics metrics3 = request.GetMetrics<CoauthRequestConciseLoggingMetrics>();
				if (metrics3 != null)
				{
					if (metrics3.ThrottlingReason != ThrottleReason.None)
					{
						stringBuilder.AppendFormat(" TR={0}", metrics3.ThrottlingReason);
					}
					_ = metrics3.CoauthSessionID;
					stringBuilder.AppendFormat(" CoauthSessId={0}", metrics3.CoauthSessionID.ToString("B"));
					stringBuilder.AppendFormat(" NumEditors={0}", metrics3.NumberOfEditors);
				}
				if (options != ConciseStatementOptions.All && (errorValue == ErrorValue.RequestDependencyNotSatisfied || errorValue == ErrorValue.RequestNotSupported || errorValue == ErrorValue.Deprecated_DependentOnlyOnFailRequestSucceeded || errorValue == ErrorValue.DependentOnlyOnNotSupportedRequestGetSupported || errorValue == ErrorValue.Deprecated_DependentOnlyOnSuccessRequestFailed || errorValue == ErrorValue.Deprecated_DependentRequestNotExecuted))
				{
					stringBuilder.Append("]");
					continue;
				}
				if (request.InputObject != null)
				{
					StringBuilder stringBuilder2 = new StringBuilder();
					FieldInfo[] fields = request.TypeOfInputObject.GetFields();
					foreach (FieldInfo fieldInfo3 in fields)
					{
						object value5 = fieldInfo3.GetValue(request.InputObject);
						if (ShouldParameterBeLogged(fieldInfo3.FieldType, fieldInfo3.Name, value5))
						{
							stringBuilder2.AppendFormat(" {0}={1} ", fieldInfo3.Name, value5);
						}
					}
					PropertyInfo[] properties = request.TypeOfInputObject.GetProperties();
					foreach (PropertyInfo propertyInfo3 in properties)
					{
						object value6 = propertyInfo3.GetValue(request.InputObject, null);
						if (ShouldParameterBeLogged(propertyInfo3.PropertyType, propertyInfo3.Name, value6))
						{
							stringBuilder2.AppendFormat(" {0}={1} ", propertyInfo3.Name, value6);
						}
					}
					string text = stringBuilder2.ToString();
					if (!string.IsNullOrEmpty(text))
					{
						stringBuilder.AppendFormat(" [Input:{0}]", text);
					}
				}
				if (request.OutputObject != null)
				{
					StringBuilder stringBuilder3 = new StringBuilder();
					FieldInfo[] fields = request.TypeOfOutputObject.GetFields();
					foreach (FieldInfo fieldInfo4 in fields)
					{
						object value7 = fieldInfo4.GetValue(request.OutputObject);
						if (ShouldParameterBeLogged(fieldInfo4.FieldType, fieldInfo4.Name, value7))
						{
							if (fieldInfo4.Name == "UserName")
							{
								stringBuilder3.AppendFormat(" {0}=<name>{1}</name> ", fieldInfo4.Name, value7);
							}
							else
							{
								stringBuilder3.AppendFormat(" {0}={1} ", fieldInfo4.Name, value7);
							}
						}
					}
					PropertyInfo[] properties = request.TypeOfOutputObject.GetProperties();
					foreach (PropertyInfo propertyInfo4 in properties)
					{
						object value8 = propertyInfo4.GetValue(request.OutputObject, null);
						if (ShouldParameterBeLogged(propertyInfo4.PropertyType, propertyInfo4.Name, value8))
						{
							stringBuilder3.AppendFormat(" {0}={1} ", propertyInfo4.Name, value8);
						}
					}
					string text2 = stringBuilder3.ToString();
					if (!string.IsNullOrEmpty(text2))
					{
						stringBuilder.AppendFormat(" [Output:{0}]", text2);
					}
				}
				if ((options & ConciseStatementOptions.RequestOptions) != ConciseStatementOptions.Default && request.RequestOptions.TheOptions.Count() > 0)
				{
					StringBuilder stringBuilder4 = new StringBuilder();
					foreach (RequestOption theOption2 in request.RequestOptions.TheOptions)
					{
						stringBuilder4.AppendFormat("[{0} Input:", theOption2.GetType());
						FieldInfo[] fields = theOption2.InputObject.GetType().GetFields();
						foreach (FieldInfo fieldInfo5 in fields)
						{
							object value9 = fieldInfo5.GetValue(theOption2.InputObject);
							if (value9 != null)
							{
								stringBuilder4.AppendFormat(" {0}={1} ", fieldInfo5.Name, value9 ?? "null");
							}
						}
						PropertyInfo[] properties = theOption2.InputObject.GetType().GetProperties();
						foreach (PropertyInfo propertyInfo5 in properties)
						{
							object value10 = propertyInfo5.GetValue(theOption2.InputObject, null);
							if (value10 != null)
							{
								stringBuilder4.AppendFormat(" {0}={1} ", propertyInfo5.Name, value10 ?? "null");
							}
						}
						stringBuilder4.AppendFormat(" Output:");
						fields = theOption2.OutputObject.GetType().GetFields();
						foreach (FieldInfo fieldInfo6 in fields)
						{
							object value11 = fieldInfo6.GetValue(theOption2.OutputObject);
							if (value11 != null)
							{
								stringBuilder4.AppendFormat(" {0}={1} ", fieldInfo6.Name, value11 ?? "null");
							}
						}
						properties = theOption2.OutputObject.GetType().GetProperties();
						foreach (PropertyInfo propertyInfo6 in properties)
						{
							object value12 = propertyInfo6.GetValue(theOption2.OutputObject, null);
							if (value12 != null)
							{
								stringBuilder4.AppendFormat(" {0}={1} ", propertyInfo6.Name, value12 ?? "null");
							}
						}
						stringBuilder4.Append("]");
					}
					string text3 = stringBuilder4.ToString();
					if (!string.IsNullOrEmpty(text3))
					{
						stringBuilder.AppendFormat(" Options={0}", text3);
					}
				}
				stringBuilder.Append("]");
			}
			return stringBuilder.ToString();
		}
		catch (Exception ex)
		{
			if (HostServices.Current.IsInternalHostException(ex))
			{
				throw;
			}
			return "Exception thrown in ConciseStatement: " + ex.ToString();
		}
	}
}
