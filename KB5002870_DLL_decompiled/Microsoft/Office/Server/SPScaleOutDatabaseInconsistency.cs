using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPScaleOutDatabaseInconsistency
{
	public SPScaleoutDatabaseInconsistencyType InconsistencyType { get; private set; }

	public SPScaleoutDatabaseInconsistencyLocation InconsistencyLocationOnPrimary { get; private set; }

	public SPDatabase PrimaryDatabase { get; private set; }

	public SPScaleOutDatabaseDataRange PrimaryDatabaseRange { get; private set; }

	public SPDatabase SecondaryDatabase { get; private set; }

	public SPScaleOutDatabaseDataRange SecondaryDatabaseRange { get; private set; }

	public byte[] RangeStart { get; private set; }

	public byte[] RangeEnd { get; private set; }

	public SPScaleOutDatabaseInconsistency(SPScaleoutDatabaseInconsistencyType type, SPScaleoutDatabaseInconsistencyLocation inconsistencyLocationOnPrimary, SPDatabase primaryDatabase, SPScaleOutDatabaseDataRange primaryDatabaseRange, SPDatabase secondaryDatabase, SPScaleOutDatabaseDataRange secondaryDatabaseRange, byte[] rangeStart, byte[] rangeEnd)
	{
		InconsistencyType = type;
		InconsistencyLocationOnPrimary = inconsistencyLocationOnPrimary;
		PrimaryDatabase = primaryDatabase;
		PrimaryDatabaseRange = primaryDatabaseRange;
		SecondaryDatabase = secondaryDatabase;
		SecondaryDatabaseRange = secondaryDatabaseRange;
		RangeStart = rangeStart;
		RangeEnd = rangeEnd;
	}
}
