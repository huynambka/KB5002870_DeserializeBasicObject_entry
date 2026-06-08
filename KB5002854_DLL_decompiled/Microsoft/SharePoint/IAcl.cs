namespace Microsoft.SharePoint;

internal interface IAcl
{
	string StrWebUrl { get; }

	string StrMailUrl { get; }

	string StrUrl { get; }

	string StrName { get; }

	string StrMailSubject { get; }

	string StrMailBody { get; }

	string StrWarningToUnique { get; }

	string StrWarningToUniqueHasUniqueColumns { get; }

	string StrWarningToInherit { get; }

	string StrUniquePermPageDescription { get; }

	string StrInheritedPermPageDescription { get; }

	string StrUniquePermPageStatus { get; }

	string StrInheritedPermPageStatus { get; }

	string StrObjectType { get; }

	bool IrmEnabled { get; }

	bool CanManageSharingLink { get; }
}
