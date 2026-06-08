using System;
using System.Globalization;
using System.Net;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class OMExceptionManager
{
	private class SavedOMExceptionInfo
	{
		private Exception _originalException;

		private Exception _newException;

		internal Exception OriginalException => _originalException;

		internal Exception ThrownException => _newException;

		internal SavedOMExceptionInfo(Exception originalException, Exception newException)
		{
			_originalException = originalException;
			_newException = newException;
		}
	}

	internal static ExceptionFilterResult DefaultExceptionFilter(Exception e, out Exception newException)
	{
		newException = new InvalidOperationException(e.Message, e);
		return ExceptionFilterResult.Converted;
	}

	internal static ExceptionFilterResult DefaultExceptionNoFilter(Exception e, out Exception newException)
	{
		newException = null;
		return ExceptionFilterResult.Rethrow;
	}

	internal static ExceptionFilterResult DataAdapterExceptionFilter(Exception e, out Exception newException)
	{
		if (e is WebException)
		{
			newException = null;
			return ExceptionFilterResult.Rethrow;
		}
		newException = new WebException(e.Message, e);
		return ExceptionFilterResult.Converted;
	}

	internal static ExceptionFilterResult XPathConversionExceptionFilter(Exception e, out Exception newException)
	{
		if (e is XPathException)
		{
			newException = null;
			return ExceptionFilterResult.Rethrow;
		}
		if (e is ConverterException ex)
		{
			if (ex.InnerException != null && ex.InnerException is XPathException)
			{
				newException = ex.InnerException;
			}
			else
			{
				newException = new InvalidOperationException(e.Message, e);
			}
			return ExceptionFilterResult.Converted;
		}
		return DefaultExceptionFilter(e, out newException);
	}

	internal static InvalidOperationException CreateEventBindingException(string eventName)
	{
		return new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.OMInvalidStartupContext, InfoPathResourceManager.Conversion.ConvertToManaged), new object[1] { eventName }));
	}

	internal static InvalidOperationException CreateEventHookupDifferentThanConversionException(string eventName)
	{
		return new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.OMInvalidEventsHookedUpAtRuntime), new object[1] { eventName }));
	}

	internal static InvalidOperationException CreateEventMultipleRegistrationException()
	{
		return new InvalidOperationException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.OMInvalidNumberOfDelegates));
	}

	internal static InvalidOperationException CreateInvalidControlException(string controlID)
	{
		return new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.OMInvalidControlId, InfoPathResourceManager.Conversion.ConvertToManaged), new object[1] { controlID }));
	}

	internal static InvalidOperationException CreateInvalidControlSelectionException(string controlID)
	{
		return new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.OMInvalidControlIdSelection, InfoPathResourceManager.Conversion.ConvertToManaged), new object[1] { controlID }));
	}

	internal static ArgumentException CreateOMArgumentException(string argumentName)
	{
		return new ArgumentException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.OMInvalidArgument, InfoPathResourceManager.Conversion.ConvertToManaged), new object[1] { argumentName }), argumentName);
	}

	internal static ArgumentException CreateInvalidXPathException(string xpath)
	{
		return new ArgumentException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.OMInvalidXPath, InfoPathResourceManager.Conversion.ConvertToManaged), new object[1] { xpath }));
	}

	internal static InvalidOperationException CreateInvalidOnLoadSwitchViewException()
	{
		return new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.OMInvalidOnLoadContextSwitchView, InfoPathResourceManager.Conversion.ConvertToManaged)));
	}

	internal static InvalidOperationException CreateAuxDomEventBindingException(string eventName)
	{
		return new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.OMInvalidEventAuxDomBindingContext, InfoPathResourceManager.Conversion.ConvertToManaged), new object[1] { eventName }));
	}

	internal static ArgumentException CreateNotInCollectionException()
	{
		return new ArgumentException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.OMCannotRemoveFromCollection));
	}

	internal static ArgumentException CreateInvalidViewException(string viewName)
	{
		return new ArgumentException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.OMInvalidViewName, InfoPathResourceManager.Conversion.ConvertToManaged), new object[1] { viewName }), viewName);
	}

	internal static ArgumentException CreateErrorBoardRemoveException()
	{
		return new ArgumentException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.OMErrorBoardDelOnlyUserDefined));
	}

	internal static ArgumentException CreateInvalidDataObjectException(string objectName)
	{
		return new ArgumentException(string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.OMInvalidDataObject, InfoPathResourceManager.Conversion.ConvertToManaged), new object[1] { objectName }), objectName);
	}

	internal static void ExecuteOMCallWithExceptions(OMCall d, ExceptionFilter exceptionFilter)
	{
		try
		{
			d();
		}
		catch (Exception ex)
		{
			if (UserMessages.IsFatalException(ex))
			{
				throw;
			}
			if (ex is ArgumentException || ex is InvalidOperationException)
			{
				throw;
			}
			if (exceptionFilter == null)
			{
				exceptionFilter = DefaultExceptionFilter;
			}
			if (exceptionFilter(ex, out var convertedException) == ExceptionFilterResult.Rethrow)
			{
				throw;
			}
			if (convertedException == null)
			{
				throw;
			}
			ULS.SendTraceTag(1831893352u, ULSCat.msoulscat_formservices_runtime_businesslogic, ULSTraceLevel.Verbose, "Exception of type {0} thrown from an OM call; rethrowing to form code as type {1}", ex.GetType().ToString(), convertedException.GetType().ToString());
			SavedOMExceptionInfo value = new SavedOMExceptionInfo(ex, convertedException);
			GlobalStorage.SetItem(GlobalItems.LastOMException, value);
			throw convertedException;
		}
	}

	internal static Exception GetInternalExceptionFromPublicException(UserMessages userMessages, Exception exception)
	{
		SavedOMExceptionInfo item = GlobalStorage.GetItem<SavedOMExceptionInfo>(GlobalItems.LastOMException);
		if (item != null)
		{
			if (userMessages != null && UserMessages.IsFatalException(item.OriginalException))
			{
				userMessages.ShowFailureMessage(item.OriginalException);
				throw item.OriginalException;
			}
			if (item.ThrownException.Equals(exception))
			{
				exception = item.OriginalException;
			}
		}
		return exception;
	}

	internal static void CallFormCodeWithExceptionHandling(UserMessages userMessages, OMCall d)
	{
		try
		{
			d();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1831893353u, ULSCat.msoulscat_formservices_runtime_businesslogic, ULSTraceLevel.Medium, "Exception thrown from business logic event listener: {0}", ex.ToString());
			if (UserMessages.IsFatalException(ex))
			{
				userMessages.ShowFailureMessage(ex);
				InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSSESSIONSTERMINATEWITHCRITICALEXCEPTIONINBL);
				throw;
			}
			Exception internalExceptionFromPublicException = GetInternalExceptionFromPublicException(userMessages, ex);
			userMessages.AddWarningMessage(internalExceptionFromPublicException, ULS.GetMappedEventId(ULSEvent.eventIpfsBusinessLogicFailed).ToString(CultureInfo.InstalledUICulture));
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSSESSIONSWITHWARNINGNG);
		}
	}
}
