using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Runtime.CompilerServices;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Internal.Charting.UI.Resources;

[CompilerGenerated]
[DebuggerNonUserCode]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "2.0.0.0")]
internal class Global
{
	private const string temporaryGlobalString = "TODO_WebuiGlobalString";

	private static SPResourceManager resourceMan;

	private static CultureInfo resourceCulture;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static SPResourceManager ResourceManager
	{
		get
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Expected O, but got Unknown
			if (object.ReferenceEquals(resourceMan, null))
			{
				Assembly assembly = Assembly.Load(ResourceHelper.IntlAssemblyFullName);
				SPResourceManager val = new SPResourceManager("Microsoft.Office.Server.Chart.Strings", assembly);
				resourceMan = val;
			}
			return resourceMan;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static CultureInfo Culture
	{
		get
		{
			return resourceCulture;
		}
		set
		{
			resourceCulture = value;
		}
	}

	internal static string PaletteCannotBeAppliedMessage => ((ResourceManager)(object)ResourceManager).GetString("PaletteCannotBeAppliedMessage", resourceCulture) ?? "TODO_WebuiGlobalString";

	internal static string ChartAdminBasePageErr_WorkingSetDoesNotBelongToUser => ((ResourceManager)(object)ResourceManager).GetString("ChartAdminBasePageErr_WorkingSetDoesNotBelongToUser", resourceCulture) ?? "TODO_WebuiGlobalString";

	internal static string ChartAdminBasePageErr_KeyNotFoundInWorkingSet => ((ResourceManager)(object)ResourceManager).GetString("ChartAdminBasePageErr_KeyNotFoundInWorkingSet", resourceCulture) ?? "TODO_WebuiGlobalString";

	internal static string ChartAdminBasePageErr_WorkingSetNullForTheKey => ((ResourceManager)(object)ResourceManager).GetString("ChartAdminBasePageErr_WorkingSetNullForTheKey", resourceCulture) ?? "TODO_WebuiGlobalString";

	internal static string ChartAdminBasePageErr_WorkingSetIsNull => ((ResourceManager)(object)ResourceManager).GetString("ChartAdminBasePageErr_WorkingSetIsNull", resourceCulture) ?? "TODO_WebuiGlobalString";

	internal static string ChartAdminBasePageErr_WorkingSetNotCommitted => ((ResourceManager)(object)ResourceManager).GetString("ChartAdminBasePageErr_WorkingSetNotCommitted", resourceCulture) ?? "TODO_WebuiGlobalString";

	internal static string ChartAdminBasePageErr_WorkingSetCannotBeSavedIfCommitted => ((ResourceManager)(object)ResourceManager).GetString("ChartAdminBasePageErr_WorkingSetCannotBeSavedIfCommitted", resourceCulture) ?? "TODO_WebuiGlobalString";

	internal static string ChartAdminBasePageErr_WorkingSetCannotBeCommittedIfNoop => ((ResourceManager)(object)ResourceManager).GetString("ChartAdminBasePageErr_WorkingSetCannotBeCommittedIfNoop", resourceCulture) ?? "TODO_WebuiGlobalString";

	internal static string ChartAdminBasePageErr_WorkingSetCannotBeReCommitted => ((ResourceManager)(object)ResourceManager).GetString("ChartAdminBasePageErr_WorkingSetCannotBeReCommitted", resourceCulture) ?? "TODO_WebuiGlobalString";

	internal static string CallbackNotSupportedExceptionMessage => ((ResourceManager)(object)ResourceManager).GetString("CallbackNotSupportedExceptionMessage", resourceCulture) ?? "TODO_WebuiGlobalString";

	internal static string CanNotConnectToWebpartProviderDisabledExceptionMessage => ((ResourceManager)(object)ResourceManager).GetString("CanNotConnectToWebpartProviderDisabledExceptionMessage", resourceCulture) ?? "TODO_WebuiGlobalString";

	internal Global()
	{
	}
}
