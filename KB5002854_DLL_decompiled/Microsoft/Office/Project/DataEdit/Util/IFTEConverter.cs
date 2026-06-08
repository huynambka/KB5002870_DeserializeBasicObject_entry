using System;

namespace Microsoft.Office.Project.DataEdit.Util;

internal interface IFTEConverter
{
	double FromWork(double work, DateTime start, DateTime end);

	double ToWork(double fte, DateTime start, DateTime end);
}
