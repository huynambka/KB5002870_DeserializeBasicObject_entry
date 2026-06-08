namespace Microsoft.AnalysisServices.BackEnd;

public static class RelationshipEndMultiplicityEnumHelper
{
	public static Multiplicity Convert(this RelationshipEndMultiplicity multiplicity)
	{
		if (multiplicity == RelationshipEndMultiplicity.One)
		{
			return (Multiplicity)1;
		}
		return (Multiplicity)0;
	}

	public static RelationshipEndMultiplicity Convert(this Multiplicity amoMultiplicity)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)amoMultiplicity != 1)
		{
			return RelationshipEndMultiplicity.Many;
		}
		return RelationshipEndMultiplicity.One;
	}
}
