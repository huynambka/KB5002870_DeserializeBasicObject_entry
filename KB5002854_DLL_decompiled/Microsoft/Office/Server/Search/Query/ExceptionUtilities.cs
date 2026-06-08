using System;
using System.Collections.Generic;
using System.IO;
using System.ServiceModel;
using System.ServiceProcess;
using Microsoft.Ceres.ContentEngine.Services.FlowService;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn;
using Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Query;

internal class ExceptionUtilities
{
	private const string FlowNameProperty = "FlowName";

	private const string RefinementFiltersProperty = "RefinementFilters";

	private const string SortListProperty = "SortList";

	private const string CollapseProperty = "CollapseSpecification";

	internal static void TranslateExceptionToImsServiceFaultException(Exception ex)
	{
		if (ex is CommonEvaluationException)
		{
			ex = ex.InnerException;
		}
		SearchServiceApplicationFault faultFromException = GetFaultFromException(ex);
		if (faultFromException != null)
		{
			throw new FaultException<SearchServiceApplicationFault>(faultFromException, new FaultReason(faultFromException.Message));
		}
		if (ex is EvaluationException)
		{
			if (ex.InnerException != null)
			{
				faultFromException = GetFaultFromException(ex.InnerException);
				if (faultFromException != null)
				{
					throw new FaultException<SearchServiceApplicationFault>(faultFromException, new FaultReason(faultFromException.Message));
				}
			}
			throw new FaultException<SearchServiceApplicationFault>(new SearchServiceApplicationFault(SearchServiceApplicationFaultType.InternalError, ex.Message), new FaultReason(ex.Message));
		}
		throw ex;
	}

	internal static void TranslateExceptionToFaultException(Exception ex)
	{
		SearchServiceApplicationFault faultFromException = GetFaultFromException(ex);
		if (faultFromException != null)
		{
			throw new FaultException<SearchServiceApplicationFault>(faultFromException, new FaultReason(faultFromException.Message));
		}
		if (!(ex is EvaluationException))
		{
			return;
		}
		if (ex.InnerException != null)
		{
			faultFromException = GetFaultFromException(ex.InnerException);
			if (faultFromException != null)
			{
				throw new FaultException<SearchServiceApplicationFault>(faultFromException, new FaultReason(faultFromException.Message));
			}
		}
		throw new FaultException<SearchServiceApplicationFault>(new SearchServiceApplicationFault(SearchServiceApplicationFaultType.InternalError, ex.Message), new FaultReason(ex.Message));
	}

	internal static SearchServiceApplicationFault GetFaultFromException(Exception ex)
	{
		SearchServiceApplicationFault result = null;
		if (ex is FaultException<SearchServiceApplicationFault>)
		{
			result = ((FaultException<SearchServiceApplicationFault>)ex).Detail;
		}
		else if (ex is AllNoiseQueryException)
		{
			result = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.AllNoiseQuery, ex.Message);
		}
		else if (ex is SearchServiceNotFoundException)
		{
			result = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.SearchServiceNotFound, ex.Message);
		}
		else if (ex is QueryMalformedException)
		{
			result = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.QueryMalformed, ex.Message);
		}
		else if (ex is ScopeNotFoundException)
		{
			result = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.ScopeNotFound, ex.Message);
		}
		else if (ex is InvalidPropertyException ex2)
		{
			result = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.InvalidProperty, ex2.Property);
		}
		else if (ex is QueryContainsOnlyExcludedTermsException)
		{
			result = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.OnlyExcludedTerms, ex.Message);
		}
		else if (ex is RankingModelNotFoundException ex3)
		{
			result = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.RankingModelNotFound, ex3.RankingModelId);
		}
		else if (ex is UnSupportedTopologyException)
		{
			result = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.UnSupportedTopology, ex.Message);
		}
		else if (ex is System.ServiceProcess.TimeoutException)
		{
			result = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.Timeout, ex.Message);
		}
		else if (ex is FASTSearchQueryException)
		{
			result = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.FASTSearchQuery, ex.Message);
		}
		else if (ex is PartitionOptionsMismatchException)
		{
			result = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.PartitionOptionsMismatch, ex.Message);
		}
		else if (ex is SearchApplicationIsExtendedConnectorException)
		{
			result = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.ExtendedConnectorApplicaion, ex.Message);
		}
		else if (ex is TooComplexQueryException)
		{
			result = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.TooComplexQueryException, ex.Message);
		}
		else if (ex is QueryThrottledException)
		{
			result = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.QueryThrottled, ex.Message);
		}
		else if (ex is QueryTransformInvalidPropertyException)
		{
			result = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.QueryTransformInvalidProperty, ex.Message);
		}
		else if (ex is RemoteSharepointException)
		{
			result = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.RemoteSharepointSourceFault, ex.Message);
		}
		else if (ex is FlowNotFoundException)
		{
			result = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.InvalidProperty, "FlowName");
		}
		else if (ex is InvalidRefinementException)
		{
			result = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.InvalidProperty, "RefinementFilters");
		}
		else if (ex is InvalidSortSpecException)
		{
			result = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.InvalidProperty, "SortList");
		}
		else if (ex is InvalidCollapseSpecException)
		{
			result = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.InvalidProperty, "CollapseSpecification");
		}
		else if (ex is CommunicationException)
		{
			result = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.InternalError, ex.Message);
		}
		else if (ex is ParseException)
		{
			result = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.QueryMalformed, ex.Message);
		}
		else if (ex is FileNotFoundException)
		{
			result = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.InternalError, ex.Message);
		}
		else if (ex is TenantSiteCollectionMismatchException)
		{
			result = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.TenantSiteCollectionMismatchException, ex.Message);
		}
		else if (ex is InvalidNameException)
		{
			result = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.InvalidNameException, ex.Message);
		}
		else if (ex is InvalidPropertyTypeException)
		{
			result = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.InvalidPropertyTypeException, ex.Message);
		}
		else if (ex is CouldNotModifySchemaException)
		{
			result = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.CouldNotModifySchemaException, ex.Message);
		}
		else if (ex is InvalidMappingException)
		{
			result = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.InvalidMappingException, ex.Message);
		}
		else if (ex is ObjectNotFoundException)
		{
			result = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.ObjectNotFoundException, ex.Message);
		}
		else if (ex is PropertyIsReadOnlyException)
		{
			result = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.PropertyIsReadOnlyException, ex.Message);
		}
		else if (ex is PropertyCannotHaveMappingsException)
		{
			result = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.PropertyCannotHaveMappingsException, ex.Message);
		}
		else if (ex is InvalidManagedPropertyValue)
		{
			result = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.InvalidManagedPropertyValue, ex.Message);
		}
		else if (ex is ArgumentNullException)
		{
			result = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.ArgumentNullException, ex.Message);
		}
		else if (ex is UnauthorizedAccessException)
		{
			result = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.UnauthorizedAccessException, ex.Message);
		}
		else if (ex is DatabaseException)
		{
			result = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.DatabaseException, ex.Message);
		}
		else if (ex is SchemaExportException)
		{
			result = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.SchemaExportException, ex.Message);
		}
		else if (ex is SchemaImportException)
		{
			result = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.SchemaImportException, ex.Message);
		}
		else if (ex is QueryPropertyOutOfRangeException)
		{
			result = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.QueryPropertyOutOfRange, ex.Message);
		}
		else if (ex is QueryConfigurationImportException)
		{
			result = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.QueryConfigurationImportException, ex.Message);
		}
		else if (ex is ApplicationSpecificException ex4)
		{
			result = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.ApplicationSpecific, ex.Message, (int)ex4.ErrorCode);
		}
		else if (ex is InvalidMeQueryException)
		{
			result = new SearchServiceApplicationFault(SearchServiceApplicationFaultType.ApplicationSpecific, StringResourceManager.GetString(LocStringId.SearchResults_InvalidMeQueryMsg_Error), 1);
		}
		return result;
	}

	internal static void ThrowImsServiceBackwardCompatibleException(FaultException<SearchServiceApplicationFault> ex)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (ex != null && ex.Detail.FaultType == SearchServiceApplicationFaultType.QueryPropertyOutOfRange)
		{
			throw new QueryPropertyOutOfRangeException(ex.Detail.Message);
		}
		Exception backwardCompatibleException = GetBackwardCompatibleException(ex);
		if (backwardCompatibleException != null)
		{
			throw backwardCompatibleException;
		}
		if (ex.Detail.FaultType == SearchServiceApplicationFaultType.InternalError)
		{
			throw new EvaluationException(ex.Message);
		}
		if (ex != null)
		{
			throw ex;
		}
	}

	internal static void ThrowBackwardCompatibleException(FaultException<SearchServiceApplicationFault> ex)
	{
		Exception backwardCompatibleException = GetBackwardCompatibleException(ex);
		if (backwardCompatibleException != null)
		{
			throw backwardCompatibleException;
		}
		if (ex != null)
		{
			throw ex;
		}
	}

	internal static Exception GetBackwardCompatibleException(FaultException<SearchServiceApplicationFault> ex)
	{
		Exception result = null;
		if (ex == null)
		{
			return result;
		}
		switch (ex.Detail.FaultType)
		{
		case SearchServiceApplicationFaultType.AllNoiseQuery:
			result = new AllNoiseQueryException(ex);
			break;
		case SearchServiceApplicationFaultType.SearchServiceNotFound:
			result = new SearchServiceNotFoundException(ex);
			break;
		case SearchServiceApplicationFaultType.QueryMalformed:
			result = new QueryMalformedException(ex);
			break;
		case SearchServiceApplicationFaultType.ScopeNotFound:
			result = new ScopeNotFoundException(ex);
			break;
		case SearchServiceApplicationFaultType.InvalidProperty:
			result = new InvalidPropertyException(ex.Detail.Message, ex);
			break;
		case SearchServiceApplicationFaultType.OnlyExcludedTerms:
			result = new QueryContainsOnlyExcludedTermsException(ex);
			break;
		case SearchServiceApplicationFaultType.RankingModelNotFound:
			result = new RankingModelNotFoundException(ex.Message, ex);
			break;
		case SearchServiceApplicationFaultType.UnSupportedTopology:
			result = new UnSupportedTopologyException(ex);
			break;
		case SearchServiceApplicationFaultType.Timeout:
			result = new System.ServiceProcess.TimeoutException(ex.Message);
			break;
		case SearchServiceApplicationFaultType.FASTSearchQuery:
			result = new FASTSearchQueryException(ex);
			break;
		case SearchServiceApplicationFaultType.PartitionOptionsMismatch:
			result = new PartitionOptionsMismatchException(ex);
			break;
		case SearchServiceApplicationFaultType.ExtendedConnectorApplicaion:
			result = new SearchApplicationIsExtendedConnectorException(ex);
			break;
		case SearchServiceApplicationFaultType.TooComplexQueryException:
			result = new TooComplexQueryException(ex);
			break;
		case SearchServiceApplicationFaultType.QueryTransformInvalidProperty:
			result = new QueryTransformInvalidPropertyException(ex);
			break;
		case SearchServiceApplicationFaultType.QueryThrottled:
			result = new QueryThrottledException(ex.Detail.Message, ex);
			break;
		case SearchServiceApplicationFaultType.RemoteSharepointSourceFault:
			result = new RemoteSharepointException(ex.Detail.Message);
			break;
		case SearchServiceApplicationFaultType.TenantSiteCollectionMismatchException:
			result = new TenantSiteCollectionMismatchException(ex.Message);
			break;
		case SearchServiceApplicationFaultType.InvalidNameException:
			result = new InvalidNameException(ex.Message);
			break;
		case SearchServiceApplicationFaultType.InvalidPropertyTypeException:
			result = new InvalidPropertyTypeException(ex.Message);
			break;
		case SearchServiceApplicationFaultType.CouldNotModifySchemaException:
			result = new CouldNotModifySchemaException(ex.Message);
			break;
		case SearchServiceApplicationFaultType.InvalidMappingException:
			result = new InvalidMappingException(ex.Message);
			break;
		case SearchServiceApplicationFaultType.ObjectNotFoundException:
			result = new ObjectNotFoundException(ex.Message);
			break;
		case SearchServiceApplicationFaultType.PropertyIsReadOnlyException:
			result = new PropertyIsReadOnlyException(ex.Message);
			break;
		case SearchServiceApplicationFaultType.PropertyCannotHaveMappingsException:
			result = new PropertyCannotHaveMappingsException(ex.Message);
			break;
		case SearchServiceApplicationFaultType.InvalidManagedPropertyValue:
			result = new InvalidManagedPropertyValue(ex.Message);
			break;
		case SearchServiceApplicationFaultType.ArgumentNullException:
			result = new ArgumentNullException(ex.Message);
			break;
		case SearchServiceApplicationFaultType.UnauthorizedAccessException:
			result = new UnauthorizedAccessException(ex.Message);
			break;
		case SearchServiceApplicationFaultType.DatabaseException:
			result = new DatabaseException(ex.Message);
			break;
		case SearchServiceApplicationFaultType.SchemaExportException:
			result = new SchemaExportException(ex.Message);
			break;
		case SearchServiceApplicationFaultType.SchemaImportException:
		{
			List<string> list = new List<string>();
			list.Add(ex.Message);
			IList<string> errors = list;
			result = new SchemaImportException(errors, null);
			break;
		}
		case SearchServiceApplicationFaultType.QueryPropertyOutOfRange:
			result = new ArgumentOutOfRangeException(ex.Detail.Message);
			break;
		case SearchServiceApplicationFaultType.NotSupported:
			result = new NotSupportedException();
			break;
		case SearchServiceApplicationFaultType.QueryConfigurationImportException:
			result = new QueryConfigurationImportException(ex.Message);
			break;
		case SearchServiceApplicationFaultType.ApplicationSpecific:
			result = new ApplicationSpecificException(ex.Message, ex.Detail.ErrorCode);
			break;
		case SearchServiceApplicationFaultType.InternalError:
			result = new InternalQueryErrorException();
			break;
		}
		return result;
	}

	internal static Exception GetBackwardCompatibleException(SearchServiceApplicationFault fault)
	{
		Exception result = null;
		if (fault == null)
		{
			return result;
		}
		switch (fault.FaultType)
		{
		case SearchServiceApplicationFaultType.AllNoiseQuery:
			result = new AllNoiseQueryException(fault.Message);
			break;
		case SearchServiceApplicationFaultType.SearchServiceNotFound:
			result = new SearchServiceNotFoundException(fault.Message);
			break;
		case SearchServiceApplicationFaultType.QueryMalformed:
			result = new QueryMalformedException(fault.Message);
			break;
		case SearchServiceApplicationFaultType.ScopeNotFound:
			result = new ScopeNotFoundException(fault.Message);
			break;
		case SearchServiceApplicationFaultType.InvalidProperty:
			result = new InvalidPropertyException(fault.Message);
			break;
		case SearchServiceApplicationFaultType.OnlyExcludedTerms:
			result = new QueryContainsOnlyExcludedTermsException(fault.Message);
			break;
		case SearchServiceApplicationFaultType.RankingModelNotFound:
			result = new RankingModelNotFoundException(fault.Message);
			break;
		case SearchServiceApplicationFaultType.UnSupportedTopology:
			result = new UnSupportedTopologyException(fault.Message);
			break;
		case SearchServiceApplicationFaultType.Timeout:
			result = new System.ServiceProcess.TimeoutException();
			break;
		case SearchServiceApplicationFaultType.FASTSearchQuery:
			result = new FASTSearchQueryException(fault.Message);
			break;
		case SearchServiceApplicationFaultType.PartitionOptionsMismatch:
			result = new PartitionOptionsMismatchException();
			break;
		case SearchServiceApplicationFaultType.ExtendedConnectorApplicaion:
			result = new SearchApplicationIsExtendedConnectorException();
			break;
		case SearchServiceApplicationFaultType.TooComplexQueryException:
			result = new TooComplexQueryException(fault.Message);
			break;
		case SearchServiceApplicationFaultType.QueryThrottled:
			result = new QueryThrottledException(fault.Message);
			break;
		case SearchServiceApplicationFaultType.QueryTransformInvalidProperty:
			result = new QueryTransformInvalidPropertyException();
			break;
		case SearchServiceApplicationFaultType.InternalError:
			result = new InternalQueryErrorException();
			break;
		case SearchServiceApplicationFaultType.RemoteSharepointSourceFault:
			result = new RemoteSharepointException();
			break;
		case SearchServiceApplicationFaultType.TenantSiteCollectionMismatchException:
			result = new TenantSiteCollectionMismatchException(fault.Message);
			break;
		case SearchServiceApplicationFaultType.InvalidNameException:
			result = new InvalidNameException(fault.Message);
			break;
		case SearchServiceApplicationFaultType.InvalidPropertyTypeException:
			result = new InvalidPropertyTypeException(fault.Message);
			break;
		case SearchServiceApplicationFaultType.CouldNotModifySchemaException:
			result = new CouldNotModifySchemaException(fault.Message);
			break;
		case SearchServiceApplicationFaultType.InvalidMappingException:
			result = new InvalidMappingException(fault.Message);
			break;
		case SearchServiceApplicationFaultType.ObjectNotFoundException:
			result = new ObjectNotFoundException(fault.Message);
			break;
		case SearchServiceApplicationFaultType.PropertyIsReadOnlyException:
			result = new PropertyIsReadOnlyException(fault.Message);
			break;
		case SearchServiceApplicationFaultType.PropertyCannotHaveMappingsException:
			result = new PropertyCannotHaveMappingsException(fault.Message);
			break;
		case SearchServiceApplicationFaultType.InvalidManagedPropertyValue:
			result = new InvalidManagedPropertyValue(fault.Message);
			break;
		case SearchServiceApplicationFaultType.ArgumentNullException:
			result = new ArgumentNullException(fault.Message);
			break;
		case SearchServiceApplicationFaultType.UnauthorizedAccessException:
			result = new UnauthorizedAccessException(fault.Message);
			break;
		case SearchServiceApplicationFaultType.DatabaseException:
			result = new DatabaseException(fault.Message);
			break;
		case SearchServiceApplicationFaultType.SchemaExportException:
			result = new SchemaExportException(fault.Message);
			break;
		case SearchServiceApplicationFaultType.SchemaImportException:
		{
			List<string> list = new List<string>();
			list.Add(fault.Message);
			IList<string> errors = list;
			result = new SchemaImportException(errors, null);
			break;
		}
		case SearchServiceApplicationFaultType.QueryPropertyOutOfRange:
			result = new ArgumentOutOfRangeException(fault.Message);
			break;
		case SearchServiceApplicationFaultType.NotSupported:
			result = new NotSupportedException();
			break;
		case SearchServiceApplicationFaultType.QueryConfigurationImportException:
			result = new QueryConfigurationImportException(fault.Message);
			break;
		case SearchServiceApplicationFaultType.ApplicationSpecific:
			result = new ApplicationSpecificException(fault.Message, fault.ErrorCode);
			break;
		}
		return result;
	}

	internal static bool IsExceptionTriggerImsEndpointFailure(FaultException<SearchServiceApplicationFault> ex)
	{
		switch (ex.Detail.FaultType)
		{
		case SearchServiceApplicationFaultType.AllNoiseQuery:
		case SearchServiceApplicationFaultType.SearchServiceNotFound:
		case SearchServiceApplicationFaultType.QueryMalformed:
		case SearchServiceApplicationFaultType.ScopeNotFound:
		case SearchServiceApplicationFaultType.InvalidProperty:
		case SearchServiceApplicationFaultType.OnlyExcludedTerms:
		case SearchServiceApplicationFaultType.RankingModelNotFound:
		case SearchServiceApplicationFaultType.UnSupportedTopology:
		case SearchServiceApplicationFaultType.FASTSearchQuery:
		case SearchServiceApplicationFaultType.Timeout:
		case SearchServiceApplicationFaultType.ExtendedConnectorApplicaion:
		case SearchServiceApplicationFaultType.PartitionOptionsMismatch:
		case SearchServiceApplicationFaultType.TooComplexQueryException:
		case SearchServiceApplicationFaultType.QueryThrottled:
		case SearchServiceApplicationFaultType.QueryTransformInvalidProperty:
		case SearchServiceApplicationFaultType.QueryConfigurationImportException:
		case SearchServiceApplicationFaultType.ApplicationSpecific:
		case SearchServiceApplicationFaultType.RemoteSharepointSourceFault:
		case SearchServiceApplicationFaultType.TenantSiteCollectionMismatchException:
		case SearchServiceApplicationFaultType.InvalidNameException:
		case SearchServiceApplicationFaultType.InvalidPropertyTypeException:
		case SearchServiceApplicationFaultType.CouldNotModifySchemaException:
		case SearchServiceApplicationFaultType.InvalidMappingException:
		case SearchServiceApplicationFaultType.ObjectNotFoundException:
		case SearchServiceApplicationFaultType.PropertyIsReadOnlyException:
		case SearchServiceApplicationFaultType.PropertyCannotHaveMappingsException:
		case SearchServiceApplicationFaultType.InvalidManagedPropertyValue:
		case SearchServiceApplicationFaultType.ArgumentNullException:
		case SearchServiceApplicationFaultType.UnauthorizedAccessException:
		case SearchServiceApplicationFaultType.DatabaseException:
		case SearchServiceApplicationFaultType.SchemaExportException:
		case SearchServiceApplicationFaultType.SchemaImportException:
		case SearchServiceApplicationFaultType.QueryPropertyOutOfRange:
			return false;
		default:
			return true;
		}
	}
}
