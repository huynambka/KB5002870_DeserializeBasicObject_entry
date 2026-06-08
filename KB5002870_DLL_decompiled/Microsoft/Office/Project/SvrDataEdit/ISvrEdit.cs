using System;

namespace Microsoft.Office.Project.SvrDataEdit;

internal interface ISvrEdit
{
	ISvrDocEdit InitSvrEditForDoc(Guid docGuid);

	double GetAvailability(Guid rscGuid, DateTime dtStart, DateTime dtEnd);
}
