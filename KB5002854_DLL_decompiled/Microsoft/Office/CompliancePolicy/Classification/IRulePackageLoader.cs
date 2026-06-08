using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.CompliancePolicy.Classification;

[ComImport]
[Guid("64F24FE0-700A-4C7D-8589-EA47BD09EC57")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
[TypeLibType(TypeLibTypeFlags.FNonExtensible)]
public interface IRulePackageLoader
{
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetRulePackages([In] uint ulRulePackageRequestDetailsSize, [ComAliasName("Microsoft.Mce.Interop.Api.RULE_PACKAGE_REQUEST_DETAILS")][In][MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)][Out] RULE_PACKAGE_REQUEST_DETAILS[] rulePackageRequestDetails);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetUpdatedRulePackageInfo([In] uint ulRulePackageTimestampDetailsSize, [ComAliasName("Microsoft.Mce.Interop.Api.RULE_PACKAGE_TIMESTAMP_DETAILS")][In][MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)][Out] RULE_PACKAGE_TIMESTAMP_DETAILS[] rulePackageTimestampDetails);
}
