using System;

namespace Microsoft.Project.Server.Capabilities;

internal static class Compat
{
	internal enum featureId
	{
		NotSpecified,
		Compat_CoreProject16,
		Compat_ResourceMgmt,
		Compat_EditProjectUtilizationInfo,
		Compat_DiagnosticSchedulingReplay,
		Compat_Agile,
		Compat_CustomFieldLossMitigation
	}

	internal static Guid GetFeatureGuid(featureId eFeature)
	{
		return eFeature switch
		{
			featureId.Compat_CoreProject16 => new Guid("{B39A4C07-6566-4D3B-ABD2-336CB24AE498}"), 
			featureId.Compat_ResourceMgmt => new Guid("{84CA76AC-B32F-4950-830D-19E8D81DC17A}"), 
			featureId.Compat_EditProjectUtilizationInfo => new Guid("{90502124-4B57-461F-8518-ECBD6C29BC28}"), 
			featureId.Compat_DiagnosticSchedulingReplay => new Guid("{E2260223-E908-41DB-9065-52FC38001CB8}"), 
			featureId.Compat_Agile => new Guid("{A65BF85E-ABBB-4C11-AF77-DF5B050B02B9}"), 
			featureId.Compat_CustomFieldLossMitigation => new Guid("{DEECB6DE-B0C0-4137-B1E4-72255AED76BA}"), 
			_ => Guid.Empty, 
		};
	}
}
