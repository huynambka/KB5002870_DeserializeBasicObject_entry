using System;
using System.Collections.Generic;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public static class RelationshipReaderWriterFactory
{
	public enum APIFlavor
	{
		AMO,
		TOM
	}

	public static IRelationshipReader GetRelationshipCollectionReader(int compatLevel, CompatibilityType compatType, APIFlavor apiFlavor = APIFlavor.AMO)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Invalid comparison between Unknown and I4
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Invalid comparison between Unknown and I4
		if (((int)compatType == 0 && compatLevel >= 400) || ((int)compatType == 1 && compatLevel >= 1200))
		{
			IRelationshipReader relationshipReader = new RelationshipReaderSQL15_O16();
			if (apiFlavor == APIFlavor.AMO)
			{
				relationshipReader.Strategy = new RelationshipO16AMOReaderStrategy();
			}
			else
			{
				relationshipReader.Strategy = new RelationshipO16TabularReaderStrategy();
			}
			return relationshipReader;
		}
		if (((int)compatType == 0 && compatLevel >= 200) || ((int)compatType == 1 && compatLevel >= 1100))
		{
			return new RelationshipReaderDenali();
		}
		if (((int)compatType == 0 && compatLevel == 100) || ((int)compatType == 1 && compatLevel == 1050))
		{
			return new RelationshipReaderKJ();
		}
		throw new ArgumentException();
	}

	public static IRelationshipWriter GetRelationshipCollectionWriter(int compatLevel, int upgradeClientCompatLevel, CompatibilityType compatType, APIFlavor apiFlavor = APIFlavor.AMO)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Invalid comparison between Unknown and I4
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Invalid comparison between Unknown and I4
		if (((int)compatType == 0 && compatLevel >= 400) || ((int)compatType == 1 && compatLevel >= 1200))
		{
			IRelationshipWriter relationshipWriter = new RelationshipWriterSQL15_O16();
			if (apiFlavor == APIFlavor.AMO)
			{
				relationshipWriter.Strategy = new RelationshipO16AMOWriterStrategy();
			}
			else
			{
				relationshipWriter.Strategy = new RelationshipO16TabularWriterStrategy();
			}
			return relationshipWriter;
		}
		if (((int)compatType == 0 && compatLevel >= 200) || ((int)compatType == 1 && compatLevel >= 1100))
		{
			if (upgradeClientCompatLevel >= 400)
			{
				return new RelationshipUpgradeToO16Writer();
			}
			return new RelationshipWriterDenali();
		}
		if (((int)compatType == 0 && compatLevel == 100) || ((int)compatType == 1 && compatLevel == 1050))
		{
			return new RelationshipWriterKJ();
		}
		throw new ArgumentException();
	}

	public static ICleaner<ICollection<Relationship>, Relationship> GetRelationshipCollectionCleaner(int compatLevel, CompatibilityType compatType)
	{
		return new RelationshipCleaner();
	}
}
