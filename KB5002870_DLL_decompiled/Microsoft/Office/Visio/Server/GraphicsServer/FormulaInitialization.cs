using System;
using System.Collections.Generic;
using Microsoft.Office.Visio.Server.GraphicsServer.ShapeSheetLibrary;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal static class FormulaInitialization
{
	public static Dictionary<PTGType, double> UnitConversionTable;

	static FormulaInitialization()
	{
		object obj = new object();
		lock (obj)
		{
			InitConversionTable();
		}
	}

	internal static double GetInternalUnitConversionValue(PTGType ptgType)
	{
		double value = 1.0;
		if (!UnitConversionTable.TryGetValue(ptgType, out value))
		{
			value = 1.0;
		}
		return value;
	}

	internal static void InitConversionTable()
	{
		if (UnitConversionTable == null)
		{
			UnitConversionTable = new Dictionary<PTGType, double>();
			UnitConversionTable.Add(PTGType.TOKUTYPEFIRST, 2504.52390685335);
			UnitConversionTable.Add(PTGType.ptgHectare, 3937.0078740157483);
			UnitConversionTable.Add(PTGType.ptgEWeek, 7.0);
			UnitConversionTable.Add(PTGType.ptgEDay, 1.0);
			UnitConversionTable.Add(PTGType.ptgEHour, 1.0 / 24.0);
			UnitConversionTable.Add(PTGType.ptgEMin, 0.0006944444444444445);
			UnitConversionTable.Add(PTGType.ptgESec, 1.1574074074074073E-05);
			UnitConversionTable.Add(PTGType.ptgTypPP, 1.0 / 6.0);
			UnitConversionTable.Add(PTGType.ptgTypPT, 1.0 / 72.0);
			UnitConversionTable.Add(PTGType.ptgTypPI, 1.0 / 6.0);
			UnitConversionTable.Add(PTGType.ptgTypCD, 45.0 / 254.0);
			UnitConversionTable.Add(PTGType.ptgTypDI, 0.014763779527559055);
			UnitConversionTable.Add(PTGType.ptgTypCI, 45.0 / 254.0);
			UnitConversionTable.Add(PTGType.ptgNumI, 1.0);
			UnitConversionTable.Add(PTGType.ptgNumF, 12.0);
			UnitConversionTable.Add(PTGType.ptgNumFI, 12.0);
			UnitConversionTable.Add(PTGType.ptgNumMI, 63360.0);
			UnitConversionTable.Add(PTGType.ptgNumCM, 0.39370078740157477);
			UnitConversionTable.Add(PTGType.ptgNumMM, 0.03937007874015748);
			UnitConversionTable.Add(PTGType.ptgNumM, 39.37007874015748);
			UnitConversionTable.Add(PTGType.ptgNumKM, 39370.07874015748);
			UnitConversionTable.Add(PTGType.ptgNumIfrac, 1.0);
			UnitConversionTable.Add(PTGType.ptgNumMIfrac, 63360.0);
			UnitConversionTable.Add(PTGType.ptgNumYards, 36.0);
			UnitConversionTable.Add(PTGType.ptgNumNM, 72913.38582677166);
			UnitConversionTable.Add(PTGType.ptgAngDD, Math.PI / 180.0);
			UnitConversionTable.Add(PTGType.ptgAngDMS, Math.PI / 180.0);
			UnitConversionTable.Add(PTGType.ptgAngRad, 1.0);
			UnitConversionTable.Add(PTGType.ptgAngMin, 0.0002908882086657216);
			UnitConversionTable.Add(PTGType.ptgAngSec, 4.84813681109536E-06);
		}
	}
}
