using System;

namespace Microsoft.Office.Server;

internal class SPScaleOutDatabaseMapEntry
{
	public Guid ServiceApplicationId { get; private set; }

	public byte[] CompositeKeyStart { get; private set; }

	public byte[] CompositeKeyEnd { get; private set; }

	public SPScaleOutDatabaseConnectionInformation DatabaseConnectionInformation { get; private set; }

	public SPScaleOutDatabaseMapEntry(Guid serviceApplicationId, byte[] compositeKeyStart, byte[] compositeKeyEnd, SPScaleOutDatabaseConnectionInformation databaseConnectionInformation)
	{
		ServiceApplicationId = serviceApplicationId;
		CompositeKeyStart = compositeKeyStart;
		CompositeKeyEnd = compositeKeyEnd;
		DatabaseConnectionInformation = databaseConnectionInformation;
	}
}
