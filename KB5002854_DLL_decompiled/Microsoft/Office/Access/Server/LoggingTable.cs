using System;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server;

internal class LoggingTable
{
	internal const string Name = "USysApplicationLog";

	internal const string DataMacroInstanceIDInternalName = "DataMacroInstanceID";

	internal const string ErrorNumberInternalName = "ErrorNumber";

	internal const string DescriptionInternalName = "Description";

	internal const string CategoryInternalName = "Category";

	internal const string ObjectTypeInternalName = "ObjectType";

	internal const string SourceObjectInternalName = "Title";

	internal const string ContextInternalName = "Context";

	public static void LogEvent(SPWeb web, LoggingCategory category, AccessServerObjectType objectType, string sourceObject, string description, Guid macroInstanceId, int errorNumber, string context)
	{
		LogEvent(web, category, objectType, sourceObject, description, macroInstanceId, errorNumber, context, isMacroEvent: true);
	}

	public static void LogEvent(SPWeb web, LoggingCategory category, AccessServerObjectType objectType, string souceObject, StringManager.StringId messageId, params object[] args)
	{
		LogEvent(web, category, objectType, souceObject, StringManager.GetString(messageId, args));
	}

	public static void LogEvent(SPWeb web, LoggingCategory category, AccessServerObjectType objectType, string souceObject, string description)
	{
		LogEvent(web, category, objectType, souceObject, description, Guid.Empty, 0, null, isMacroEvent: false);
	}

	private static void LogEvent(SPWeb web, LoggingCategory category, AccessServerObjectType objectType, string sourceObject, string description, Guid macroInstanceId, int errorNumber, string context, bool isMacroEvent)
	{
		try
		{
			SPList val = web.Lists["USysApplicationLog"];
			SPListItem val2 = val.AddItem();
			if (!string.IsNullOrEmpty(sourceObject))
			{
				SPField fieldByInternalName = val.Fields.GetFieldByInternalName("Title");
				SPFieldText val3 = (SPFieldText)(object)((fieldByInternalName is SPFieldText) ? fieldByInternalName : null);
				if (val3 != null)
				{
					((SPField)val3).ValidateParseAndSetValue(val2, sourceObject.Substring(0, Math.Min(sourceObject.Length, val3.MaxLength)));
				}
			}
			SPField fieldByInternalName2 = val.Fields.GetFieldByInternalName("Description");
			fieldByInternalName2.ValidateParseAndSetValue(val2, description);
			SPField fieldByInternalName3 = val.Fields.GetFieldByInternalName("Category");
			SPFieldChoice val4 = (SPFieldChoice)(object)((fieldByInternalName3 is SPFieldChoice) ? fieldByInternalName3 : null);
			((SPField)val4).ValidateParseAndSetValue(val2, ((SPFieldMultiChoice)val4).Choices[(int)category]);
			int index = (int)(objectType + 1);
			SPField fieldByInternalName4 = val.Fields.GetFieldByInternalName("ObjectType");
			SPFieldChoice val5 = (SPFieldChoice)(object)((fieldByInternalName4 is SPFieldChoice) ? fieldByInternalName4 : null);
			((SPField)val5).ValidateParseAndSetValue(val2, ((SPFieldMultiChoice)val5).Choices[index]);
			if (isMacroEvent)
			{
				SPField fieldByInternalName5 = val.Fields.GetFieldByInternalName("DataMacroInstanceID");
				fieldByInternalName5.ValidateParseAndSetValue(val2, macroInstanceId.ToString());
				SPField fieldByInternalName6 = val.Fields.GetFieldByInternalName("ErrorNumber");
				fieldByInternalName6.ValidateParseAndSetValue(val2, errorNumber.ToString(CultureInfo.InvariantCulture));
				if (!string.IsNullOrEmpty(context))
				{
					SPField fieldByInternalName7 = val.Fields.GetFieldByInternalName("Context");
					SPFieldText val6 = (SPFieldText)(object)((fieldByInternalName7 is SPFieldText) ? fieldByInternalName7 : null);
					if (val6 != null)
					{
						((SPField)val6).ValidateParseAndSetValue(val2, context.Substring(0, Math.Min(context.Length, val6.MaxLength)));
					}
				}
			}
			((SPItem)val2).Update();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1664645238u, ULSCat.msoulscat_ACCSRV14_Data, ex, "An attempt to add an entry to logging table failed.");
			throw;
		}
	}
}
