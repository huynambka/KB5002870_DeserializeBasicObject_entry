using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using Microsoft.Office.Access.Server.Calculation;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Query.Engine;

internal sealed class ExecutionEngine
{
	internal delegate void FailureEventDelegate();

	internal static DataTable Execute(IDataAccessLayer dal, CultureInfo cultureInfo, ExecutionPlan executionPlan, IDictionary<string, object> queryParameters, int maxRowsPerSource, FailureEventDelegate failureEventDelegate)
	{
		Dictionary<string, object> validatedParameters = null;
		if (dal == null)
		{
			throw new ArgumentNullException("dal");
		}
		if (executionPlan == null)
		{
			throw new ArgumentNullException("executionPlan");
		}
		long ticks = DateTime.Now.Ticks;
		try
		{
			try
			{
				ValidateParameters(cultureInfo, executionPlan, queryParameters, out validatedParameters);
			}
			catch
			{
				ULS.SendTraceTag(1664562487u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Medium, "ExecutionPlan.Execute: Exception thrown while validating parameters for query.");
				throw;
			}
			try
			{
				ExecutionContext executionContext = new ExecutionContext(dal, validatedParameters, maxRowsPerSource);
				if (executionPlan.NeedsDynamicOptimization)
				{
					executionPlan.HeadOperator.PerformDynamicOptimizations(executionContext);
					executionPlan.HeadOperator = executionPlan.HeadOperator.PushRestrictionsToSource(new LinkedList<AbstractSyntaxTreeNode>());
					executionPlan.HeadOperator.OptimizeJoinOrders();
					executionPlan.HeadOperator.InvalidateFieldBindings();
				}
				DataTable dataTableFromOperator = IConsumesDataTableExtensions.GetDataTableFromOperator(executionContext, new BranchContext(), executionPlan.HeadOperator);
				ULS.SendTraceTag(1667838061u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Verbose, "ExecutionPlan.Execute: Successfully executed query. {0} rows returned.", dataTableFromOperator.Rows.Count);
				return dataTableFromOperator;
			}
			catch (Exception ex)
			{
				if (ex is QueryException ex2 && !IsExpectedQueryException(ex2))
				{
					ULS.SendTraceTag(1667838063u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Unexpected, "ExecutionPlan.Execute: Unexpected internal exception thrown while executing query. {0}", ex2);
					failureEventDelegate();
					throw;
				}
				ULS.SendTraceTag(1651193908u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Medium, "ExecutionPlan.Execute: Exception thrown while executing query. {0}", ex);
				throw;
			}
		}
		finally
		{
			PerfmonUtilities.SetDurationMilliseconds(PCID.As14QpExecAverageDuration, PCID.As14QpExecAverageDurationBase, ticks);
		}
	}

	private static bool IsExpectedQueryException(QueryException queryException)
	{
		switch (queryException.ExceptionMessage.Id)
		{
		case AccessServerMessageId.QueryException_InvalidReferenceInExpression_OutsideOfQuery:
		case AccessServerMessageId.QueryException_FailedFilterOperation:
		case AccessServerMessageId.QueryException_FailedFilterEvaluation_DivZero:
		case AccessServerMessageId.QueryException_ServerUpgraded:
			return true;
		default:
			return false;
		}
	}

	private static void ValidateParameters(CultureInfo cultureInfo, ExecutionPlan executionPlan, IDictionary<string, object> userParameters, out Dictionary<string, object> validatedParameters)
	{
		validatedParameters = new Dictionary<string, object>(executionPlan.ExpectedParameters.Count, QueryReferenceComparer.Default);
		if (executionPlan.ExpectedParameters.Count <= 0)
		{
			return;
		}
		foreach (QueryObjectParameter expectedParameter in executionPlan.ExpectedParameters)
		{
			if (!userParameters.ContainsKey(expectedParameter.Name))
			{
				throw new QueryException(AccessServerMessageId.QueryException_RequiredParameterNotSupplied);
			}
			object obj = userParameters[expectedParameter.Name];
			object value;
			if (obj == null || obj == DBNull.Value)
			{
				value = ((expectedParameter.Type != QueryObjectParameterType.Text) ? null : string.Empty);
			}
			else
			{
				try
				{
					switch (expectedParameter.Type)
					{
					case QueryObjectParameterType.Number:
					case QueryObjectParameterType.Currency:
						value = Convert.ToDouble(obj, cultureInfo);
						break;
					case QueryObjectParameterType.Text:
						value = Convert.ToString(obj, cultureInfo);
						break;
					case QueryObjectParameterType.DateTime:
						value = Convert.ToDateTime(obj, cultureInfo);
						break;
					case QueryObjectParameterType.YesNo:
						value = Convert.ToBoolean(obj, cultureInfo);
						break;
					default:
						throw new ArgumentOutOfRangeException("parameterType");
					}
				}
				catch (Exception)
				{
					throw new QueryException(AccessServerMessageId.QueryException_InvalidParameterType);
				}
			}
			validatedParameters.Add(expectedParameter.Name, value);
		}
	}
}
