namespace Microsoft.SharePoint.Client;

public enum ClientCallableConstraintType
{
	None,
	MinValue,
	MaxValue,
	MinLength,
	MaxLength,
	NotNull,
	NotEmpty,
	RegularExpression,
	RegularExpressionMustNotMatch,
	ConditionalExpressionTrue,
	ConditionalExpressionFalse,
	AbsoluteUrl,
	RelativeUrl,
	ServerRelativeUrl,
	RelativeOrAbsoluteUrl,
	Custom
}
