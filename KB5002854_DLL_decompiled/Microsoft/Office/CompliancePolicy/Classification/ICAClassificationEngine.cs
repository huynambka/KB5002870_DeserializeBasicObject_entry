using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace Microsoft.Office.CompliancePolicy.Classification;

[ComImport]
[Guid("6475565D-98F7-4362-8B1A-BB0AD3D3EB33")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
[TypeLibType(TypeLibTypeFlags.FNonExtensible)]
public interface ICAClassificationEngine
{
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void Init([In][MarshalAs(UnmanagedType.Interface)] IPropertyBag engineSettings, [In][MarshalAs(UnmanagedType.Interface)] IRulePackageLoader rulePackageLoader);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	[return: MarshalAs(UnmanagedType.Interface)]
	ICAClassificationDefinitionCollection GetClassificationDefinitions([ComAliasName("Microsoft.Mce.Interop.Api.RULE_PACKAGE_DETAILS")][In] ref RULE_PACKAGE_DETAILS rulePackageDetails);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	[return: MarshalAs(UnmanagedType.Interface)]
	ICAClassificationResultCollection ClassifyTextStream([In][MarshalAs(UnmanagedType.Interface)] IStream stream, [In] uint rulePackageSize, [ComAliasName("Microsoft.Mce.Interop.Api.RULE_PACKAGE_DETAILS")][In][MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] RULE_PACKAGE_DETAILS[] rulePackageDetails);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	[return: MarshalAs(UnmanagedType.Interface)]
	ICAClassificationSession GetClassificationSession([In] uint rulePackageSize, [ComAliasName("Microsoft.Mce.Interop.Api.RULE_PACKAGE_DETAILS")][In][MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] RULE_PACKAGE_DETAILS[] rulePackageDetails);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void ClearRulePackageCache([In][MarshalAs(UnmanagedType.BStr)] string rulePackageSetID, [In][MarshalAs(UnmanagedType.BStr)] string rulePackageID);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	[return: ComAliasName("Microsoft.Mce.Interop.Api.VERSION_INFORMATION_DETAILS")]
	VERSION_INFORMATION_DETAILS GetEngineVersion();

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	[return: MarshalAs(UnmanagedType.BStr)]
	string GetPerformanceDiagnostics([In] PerformanceDiagnosticsType performanceDiagnosticsType);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	[return: MarshalAs(UnmanagedType.Interface)]
	ICAClassificationStreamSession GetClassificationStreamSession([In] uint rulePackageSize, [ComAliasName("Microsoft.Mce.Interop.Api.RULE_PACKAGE_DETAILS")][In][MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] RULE_PACKAGE_DETAILS[] rulePackageDetails);
}
