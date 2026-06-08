using System.Runtime.InteropServices;

namespace Microsoft.Office.Project.Constants;

[StructLayout(LayoutKind.Sequential, Size = 1)]
internal struct ContourConst
{
	internal enum ContourType
	{
		s_ctur_type_flat,
		s_ctur_type_backloaded,
		s_ctur_type_frontloaded,
		s_ctur_type_doublepeak,
		s_ctur_type_earlypeak,
		s_ctur_type_latepeak,
		s_ctur_type_bell,
		s_ctur_type_turtle,
		s_ctur_type_userdefined
	}

	internal enum EngagementContourType
	{
		s_ctur_type_committed,
		s_ctur_type_proposed,
		s_ctur_type_draft
	}

	internal enum ExceptionType
	{
		s_exception_type_none,
		s_exception_type_engagement_committed,
		s_exception_type_engagement_proposed,
		s_exception_type_engagement_draft
	}

	public const long s_max_contour_amount = 99999999999999L;

	public const double s_load_shift = 16.0;

	public const double UnitsEpsilon = 1E-09;

	public const double WorkEpsilon = 0.001;
}
