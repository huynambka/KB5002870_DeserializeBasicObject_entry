using System;

namespace Microsoft.BusinessData.Infrastructure.SecureStore;

[Flags]
public enum TargetApplicationTypeFlag
{
	IndividualFlag = 0,
	GroupFlag = 1,
	EnableTicketFlag = 2,
	RestrictedFlag = 4
}
