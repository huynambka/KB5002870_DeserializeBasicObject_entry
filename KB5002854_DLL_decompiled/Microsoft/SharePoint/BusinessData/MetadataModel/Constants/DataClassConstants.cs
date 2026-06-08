using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Constants;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class DataClassConstants
{
	internal const string SpGetDataClassById = "proc_ar_GetDataClassById";

	internal const string SpGetDataClassesForSystemWithCount = "proc_ar_GetDataClassesForSystemWithCount";

	internal const string ColNameSystemId = "SystemId";

	internal const string ColNameNamespace = "Namespace";

	internal const string ColNameMajorVersion = "MajorVersion";

	internal const string ColNameMinorVersion = "MinorVersion";

	internal const string ColNameBuildVersion = "BuildVersion";

	internal const string ColNameRevisionVersion = "RevisionVersion";

	internal const string ColNameActive = "Active";

	internal const string ParamNameSystemId = "@SystemId";

	internal const string ParamNameActiveOnly = "@ActiveOnly";

	internal const int MaxDataClassCount = 5000;

	internal const int MaxDataClassesPerLobSystem = 500;
}
