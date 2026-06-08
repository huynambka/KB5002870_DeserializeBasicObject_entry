using Microsoft.Office.Project.Scheduling;

namespace Microsoft.Office.Project.DataEdit.Assignments;

internal class FreeformRecomputeContoursInfo
{
	private double m_wrkOldActual;

	private double m_wrkOldRemaining;

	private double m_wrkOldTotal;

	private double m_wrkActual;

	private double m_wrkRemaining;

	private RelTime m_durOldActual;

	private RelTime m_durOldRemaining;

	private RelTime m_durOldTotal;

	private RelTime m_durTotal;

	internal double WrkOldActual => m_wrkOldActual;

	internal double WrkOldRemaining => m_wrkOldRemaining;

	internal double WrkOldTotal => m_wrkOldTotal;

	internal double WrkActual => m_wrkActual;

	internal double WrkRemaining => m_wrkRemaining;

	internal RelTime DurOldActual => m_durOldActual;

	internal RelTime DurOldRemaining => m_durOldRemaining;

	internal RelTime DurOldTotal => m_durOldTotal;

	internal RelTime DurTotal => m_durTotal;

	internal FreeformRecomputeContoursInfo(double wrkOldActual, double wrkOldRemaining, double wrkOldTotal, double wrkActual, double wrkRemaining, RelTime durOldActual, RelTime durOldRemaining, RelTime durOldTotal, RelTime durTotal)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		m_wrkOldActual = wrkOldActual;
		m_wrkOldRemaining = wrkOldRemaining;
		m_wrkOldTotal = wrkOldTotal;
		m_wrkActual = wrkActual;
		m_wrkRemaining = wrkRemaining;
		m_durOldActual = durOldActual;
		m_durOldRemaining = durOldRemaining;
		m_durOldTotal = durOldTotal;
		m_durTotal = durTotal;
	}
}
