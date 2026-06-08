using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace Microsoft.Office.CompliancePolicy.Classification;

[ClassInterface(ClassInterfaceType.None)]
[ComImport]
[Guid("9ACB63F5-A24E-4FDF-80F5-EC909334F2D2")]
[TypeLibType(TypeLibTypeFlags.FCanCreate)]
public class MicrosoftClassificationEngine : IMicrosoftClassificationEngine, ICAClassificationEngine
{
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void Init([In][MarshalAs(UnmanagedType.Interface)] IPropertyBag engineSettings, [In][MarshalAs(UnmanagedType.Interface)] IRulePackageLoader rulePackageLoader);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	[return: MarshalAs(UnmanagedType.Interface)]
	public virtual extern ICAClassificationDefinitionCollection GetClassificationDefinitions([ComAliasName("Microsoft.Mce.Interop.Api.RULE_PACKAGE_DETAILS")][In] ref RULE_PACKAGE_DETAILS rulePackageDetails);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	[return: MarshalAs(UnmanagedType.Interface)]
	public virtual extern ICAClassificationResultCollection ClassifyTextStream([In][MarshalAs(UnmanagedType.Interface)] IStream stream, [In] uint rulePackageSize, [ComAliasName("Microsoft.Mce.Interop.Api.RULE_PACKAGE_DETAILS")][In][MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] RULE_PACKAGE_DETAILS[] rulePackageDetails);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	[return: MarshalAs(UnmanagedType.Interface)]
	public virtual extern ICAClassificationSession GetClassificationSession([In] uint rulePackageSize, [ComAliasName("Microsoft.Mce.Interop.Api.RULE_PACKAGE_DETAILS")][In][MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] RULE_PACKAGE_DETAILS[] rulePackageDetails);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void ClearRulePackageCache([In][MarshalAs(UnmanagedType.BStr)] string rulePackageSetID, [In][MarshalAs(UnmanagedType.BStr)] string rulePackageID);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	[return: ComAliasName("Microsoft.Mce.Interop.Api.VERSION_INFORMATION_DETAILS")]
	public virtual extern VERSION_INFORMATION_DETAILS GetEngineVersion();

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	[return: MarshalAs(UnmanagedType.BStr)]
	public virtual extern string GetPerformanceDiagnostics([In] PerformanceDiagnosticsType performanceDiagnosticsType);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	[return: MarshalAs(UnmanagedType.Interface)]
	public virtual extern ICAClassificationStreamSession GetClassificationStreamSession([In] uint rulePackageSize, [ComAliasName("Microsoft.Mce.Interop.Api.RULE_PACKAGE_DETAILS")][In][MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] RULE_PACKAGE_DETAILS[] rulePackageDetails);
}
