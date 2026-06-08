namespace Microsoft.AnalysisServices.Turtle;

public sealed class RoleMembershipAnnotationCollection : AnnotationCollection<RoleMembership>
{
	internal RoleMembershipAnnotationCollection(RoleMembership parent)
		: base(parent)
	{
	}
}
