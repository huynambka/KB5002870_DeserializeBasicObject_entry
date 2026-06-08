using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Security;
using System.Text;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Win32;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal static class SystemValidationFunctionality
{
	private static readonly bool isValidationActive;

	private static Dictionary<Type, object> ParentObjectsCache;

	private static ValidationMethodsManager ValidationMethods;

	static SystemValidationFunctionality()
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Office Server\\16.0\\ServerSettings", RegistryKeyPermissionCheck.ReadSubTree);
			isValidationActive = (int)registryKey.GetValue("AutomaticValidationEnabled", 0) == 1;
		}
		catch (SecurityException)
		{
			isValidationActive = false;
		}
	}

	public static bool SystemValidate(bool automaticValidation, IPlatformContext _context, string validationContext, ValidationStore store, ValidationItemType item)
	{
		if (automaticValidation && !isValidationActive)
		{
			_context.Error.SendTraceTag(1714911341u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "Validation is disabled for the call [" + CallInfo(store, item) + "]");
			return false;
		}
		if (!ValidatePSIArguments(_context, store, item))
		{
			return false;
		}
		if (automaticValidation)
		{
			validationContext = (string.IsNullOrEmpty(validationContext) ? "AUTO_VALIDATION" : string.Format(CultureInfo.InvariantCulture, "PROJECT_PUBLISH_AUTO_VALIDATION;{0}", new object[1] { validationContext }));
		}
		if (!string.IsNullOrEmpty(validationContext))
		{
			_context.SetCustomProperty("INVARIANT_VALIDATION_CONTEXT", validationContext);
		}
		string format = string.Format(CultureInfo.InvariantCulture, "[SYSVAL CALL] Generic validation {{0}} (Context = \"{0}\", Store = [{1}], ItemType = [{2}])", new object[3] { validationContext, store, item });
		IPSError errorsCollector = _context.Error.Clone();
		bool result = true;
		_context.Error.SendTraceTag(1714911342u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, format, new object[1] { "is called" }));
		if (ValidationMethods == null)
		{
			ValidationMethods = new ValidationMethodsManager();
		}
		if (!ValidationMethods.FindAndExecuteValidations(_context, store, item, ref errorsCollector, CallMethod))
		{
			_context.Error.SendTraceTag(1714911343u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "[SYSVAL WARNING] No generic validation methods were found for [" + CallInfo(store, item) + "]");
			result = false;
		}
		_context.Error = errorsCollector;
		_context.Error.SendTraceTag(1714911344u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, format, new object[1] { "has finished" }));
		return result;
	}

	public static bool SpecificItemValidate(bool automaticValidation, IPlatformContext _context, string validationContext, ValidationStore store, ValidationItemType item, Guid itemUid)
	{
		if (automaticValidation && !isValidationActive)
		{
			_context.Error.SendTraceTag(1714911345u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "Validation is disabled for the call [" + CallInfo(store, item) + "]");
			return false;
		}
		if (!ValidatePSIArguments(_context, store, item))
		{
			return false;
		}
		if (automaticValidation)
		{
			validationContext = (string.IsNullOrEmpty(validationContext) ? "AUTO_VALIDATION" : string.Format(CultureInfo.InvariantCulture, "PROJECT_PUBLISH_AUTO_VALIDATION;{0}", new object[1] { validationContext }));
		}
		if (!string.IsNullOrEmpty(validationContext))
		{
			_context.ClearCustomProperty("INVARIANT_VALIDATION_CONTEXT");
			_context.SetCustomProperty("INVARIANT_VALIDATION_CONTEXT", validationContext);
		}
		string format = string.Format(CultureInfo.InvariantCulture, "[SYSVAL CALL] Specific validation {{0}} (Context = \"{0}\", Store = [{1}], ItemType = [{2}], ItemUID = '{3}')", validationContext, store, item, itemUid);
		IPSError errorsCollector = _context.Error.Clone();
		bool result = true;
		_context.Error.SendTraceTag(1714911346u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, format, new object[1] { "is called" }));
		if (ValidationMethods == null)
		{
			ValidationMethods = new ValidationMethodsManager();
		}
		if (!ValidationMethods.FindAndExecuteValidations(_context, store, item, itemUid, ref errorsCollector, CallMethod))
		{
			_context.Error.SendTraceTag(1714911347u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, "[SYSVAL WARNING] No item validation methods were found for [" + CallInfo(store, item) + "]");
			result = false;
		}
		_context.Error = errorsCollector;
		_context.Error.SendTraceTag(1714911348u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, format, new object[1] { "has finished" }));
		return result;
	}

	private static bool ValidatePSIArguments(IPlatformContext _context, ValidationStore store, ValidationItemType itemType)
	{
		if (store == (ValidationStore)0 || itemType == (ValidationItemType)0)
		{
			_context.Error.AddGeneralErrorTag(1714911350u, ULSCat.msoulscat_Unknown, string.Empty, PSErrorID.InvariantValidationPSIFailed, "SpecificItemValidate", "You must specify what store(s) and item type to validate.");
			return false;
		}
		int num = 0;
		foreach (ValidationItemType value in Enum.GetValues(typeof(ValidationItemType)))
		{
			if ((itemType & value) != 0 && value != ValidationItemType.All)
			{
				num++;
			}
		}
		if (num != 1)
		{
			_context.Error.AddGeneralErrorTag(1714911351u, ULSCat.msoulscat_Unknown, string.Empty, PSErrorID.InvariantValidationPSIFailed, "SpecificItemValidate", "You must specify a single item type for this method.");
			return false;
		}
		return true;
	}

	private static string CallInfo(ValidationStore store, ValidationItemType item)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		bool flag = false;
		bool flag2 = false;
		foreach (ValidationItemType value in Enum.GetValues(typeof(ValidationItemType)))
		{
			if ((item & value) != 0)
			{
				if (stringBuilder.Length == 0)
				{
					stringBuilder.Append(value.ToString());
					continue;
				}
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, ",{0}", new object[1] { value });
				flag2 = true;
			}
		}
		foreach (ValidationStore value2 in Enum.GetValues(typeof(ValidationStore)))
		{
			if ((store & value2) != 0)
			{
				if (stringBuilder2.Length == 0)
				{
					stringBuilder2.Append(value2.ToString());
					continue;
				}
				stringBuilder2.AppendFormat(CultureInfo.InvariantCulture, ",{0}", new object[1] { value2 });
				flag = true;
			}
		}
		return string.Format(CultureInfo.InvariantCulture, "Store{0}: {1};  Item type{2}: {3}", flag ? "s" : string.Empty, (stringBuilder2.Length == 0) ? "None" : stringBuilder2.ToString(), flag2 ? "s" : string.Empty, (stringBuilder.Length == 0) ? "None" : stringBuilder.ToString());
	}

	private static bool CallMethod(IPlatformContext _context, MethodInfo method, object[] parameters, ref IPSError localError)
	{
		_context.Error.ClearAllErrors();
		ExecuteTheValidationMethod(_context, method, parameters);
		return ProcessErrorsFromTheCurrentCall(_context, ref localError, method.Name);
	}

	private static bool ProcessErrorsFromTheCurrentCall(IPlatformContext _context, ref IPSError LocalError, string methodName)
	{
		PSErrorInfo[] allErrors = _context.Error.GetAllErrors();
		StringBuilder stringBuilder = new StringBuilder();
		int num = LocalError.GetAllErrorsXmlString().Length;
		for (int i = 0; i < allErrors.Length; i++)
		{
			if (allErrors[i].ErrId == PSErrorID.ValidationMethodFailed)
			{
				if (allErrors[i].ErrorAttributes.Length > 0)
				{
					stringBuilder.Append(allErrors[i].ErrorAttributes[0]);
				}
				else
				{
					stringBuilder.Append("No detailed message...");
				}
			}
			else
			{
				stringBuilder.AppendFormat("Error: {0}", allErrors[i].ErrName);
				string[] array = allErrors[i].ErrorAttributeNames();
				if (array != null && array.Length > 0)
				{
					stringBuilder.Append("[");
					for (int j = 0; j < array.Length; j++)
					{
						stringBuilder.AppendFormat("{{{0}}} = {1}", array[j], allErrors[i].ErrorAttributes[j]);
					}
					stringBuilder.Append("]");
				}
			}
			if (num + stringBuilder.Length >= 1048576)
			{
				LocalError.AddGeneralErrorTag(1714911352u, ULSCat.msoulscat_Unknown, string.Empty, PSErrorID.InvariantValidationPSIFailed, methodName, "Validation stopped because it found too many errors!");
				return false;
			}
			num += stringBuilder.Length + 10;
			LocalError.AddGeneralErrorTag(1714911353u, ULSCat.msoulscat_Unknown, string.Empty, PSErrorID.InvariantValidationPSIFailed, methodName, stringBuilder.ToString());
			stringBuilder.Remove(0, stringBuilder.Length);
		}
		return true;
	}

	private static void ExecuteTheValidationMethod(IPlatformContext _context, MethodInfo method, object[] parameters)
	{
		if (parameters == null || parameters.Length == 0)
		{
			_context.Error.AddGeneralErrorTag(1714911354u, ULSCat.msoulscat_PS_ProjectServerGeneral, "", PSErrorID.ValidationMethodFailed, string.Format(CultureInfo.InvariantCulture, "'{0}' has invalid signature so it cannot be called during validation", new object[1] { method.Name }));
			return;
		}
		object obj;
		if (ParentObjectsCache == null || !ParentObjectsCache.ContainsKey(method.DeclaringType))
		{
			try
			{
				obj = Assembly.GetExecutingAssembly().CreateInstance(method.DeclaringType.FullName, ignoreCase: false, BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.InvokeMethod, null, null, CultureInfo.InvariantCulture, null);
			}
			catch (Exception ex)
			{
				_context.Error.AddGeneralErrorTag(1714911536u, ULSCat.msoulscat_PS_ProjectServerGeneral, "", PSErrorID.ValidationMethodFailed, string.Format(CultureInfo.InvariantCulture, "Could not create an object that contains '{0}' method: {1}", new object[2] { method.Name, ex.Message }));
				return;
			}
			if (ParentObjectsCache == null)
			{
				ParentObjectsCache = new Dictionary<Type, object>();
			}
			ParentObjectsCache.Add(method.DeclaringType, obj);
		}
		else
		{
			obj = ParentObjectsCache[method.DeclaringType];
		}
		try
		{
			_context.Error.SendTraceTag(1714911537u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "[SYSVAL CALL] Calling validation method: '{0}'", new object[1] { method.Name }));
			method.DeclaringType.InvokeMember(method.Name, BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.InvokeMethod, null, obj, parameters, CultureInfo.InvariantCulture);
		}
		catch (ArgumentNullException)
		{
			_context.Error.AddGeneralErrorTag(1714911538u, ULSCat.msoulscat_Unknown, "", PSErrorID.ValidationMethodFailed, "There is an error in the generic calling mechanism: BindingFlags param contains CreateInstance and typeName parameter is a null reference when calling InvokeMember");
		}
		catch (ArgumentException ex3)
		{
			_context.Error.AddGeneralErrorTag(1714911539u, ULSCat.msoulscat_Unknown, "", PSErrorID.ValidationMethodFailed, "There is an error in the generic calling mechanism: " + ex3.Message);
		}
		catch (MethodAccessException ex4)
		{
			_context.Error.AddGeneralErrorTag(1714911540u, ULSCat.msoulscat_Unknown, "", PSErrorID.ValidationMethodFailed, "There is an error in the generic calling mechanism: " + ex4.Message);
		}
		catch (MissingFieldException ex5)
		{
			_context.Error.AddGeneralErrorTag(1714911541u, ULSCat.msoulscat_Unknown, "", PSErrorID.ValidationMethodFailed, "There is an error in the generic calling mechanism: " + ex5.Message);
		}
		catch (MissingMethodException)
		{
			_context.Error.AddGeneralErrorTag(1714911542u, ULSCat.msoulscat_Unknown, "", PSErrorID.ValidationMethodFailed, "There is an error in the generic calling mechanism: Could not find method, or the Type object represents a type that contains open type parameters");
		}
		catch (TargetException)
		{
			_context.Error.AddGeneralErrorTag(1714911543u, ULSCat.msoulscat_Unknown, "", PSErrorID.ValidationMethodFailed, "There is an error in the generic calling mechanism: The specified member cannot be invoked on target");
		}
		catch (AmbiguousMatchException)
		{
			_context.Error.AddGeneralErrorTag(1714911544u, ULSCat.msoulscat_Unknown, "", PSErrorID.ValidationMethodFailed, "There is an error in the generic calling mechanism: More than one match to the method to be invoked");
		}
		catch (NotSupportedException ex9)
		{
			_context.Error.AddGeneralErrorTag(1714911545u, ULSCat.msoulscat_Unknown, "", PSErrorID.ValidationMethodFailed, "There is an error in the generic calling mechanism: " + ex9.Message);
		}
		catch (InvalidOperationException ex10)
		{
			_context.Error.AddGeneralErrorTag(1714911585u, ULSCat.msoulscat_Unknown, "", PSErrorID.ValidationMethodFailed, "There is an error in the generic calling mechanism: " + ex10.Message);
		}
		catch (TargetInvocationException ex11)
		{
			_context.Error.AddGeneralErrorTag(1714911586u, ULSCat.msoulscat_Unknown, "", PSErrorID.ValidationMethodFailed, string.Format(CultureInfo.InvariantCulture, "Exception: {0}", new object[1] { (ex11.InnerException != null) ? ex11.InnerException.Message : ex11.Message }));
		}
		catch (Exception ex12)
		{
			_context.Error.AddGeneralErrorTag(1714911587u, ULSCat.msoulscat_Unknown, "", PSErrorID.ValidationMethodFailed, string.Format(CultureInfo.InvariantCulture, "Exception: {0}", new object[1] { ex12.Message }));
		}
	}
}
