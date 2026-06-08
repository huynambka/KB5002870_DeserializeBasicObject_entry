namespace Microsoft.Office.Project.DataEdit.Assignments;

internal class SaveWork
{
	private double m_wrkTotal;

	private double m_wrkOvertime;

	private double m_wrkActual;

	private double m_wrkRegular;

	private double m_wrkRemaining;

	private double m_wrkOvtActual;

	private double m_wrkOvtRemaining;

	public double wrkTotal
	{
		get
		{
			return m_wrkTotal;
		}
		set
		{
			m_wrkTotal = value;
		}
	}

	public double wrkOvertime
	{
		get
		{
			return m_wrkOvertime;
		}
		set
		{
			m_wrkOvertime = value;
		}
	}

	public double wrkActual
	{
		get
		{
			return m_wrkActual;
		}
		set
		{
			m_wrkActual = value;
		}
	}

	public double wrkRegular
	{
		get
		{
			return m_wrkRegular;
		}
		set
		{
			m_wrkRegular = value;
		}
	}

	public double wrkRemaining
	{
		get
		{
			return m_wrkRemaining;
		}
		set
		{
			m_wrkRemaining = value;
		}
	}

	public double wrkOvtActual
	{
		get
		{
			return m_wrkOvtActual;
		}
		set
		{
			m_wrkOvtActual = value;
		}
	}

	public double wrkOvtRemaining
	{
		get
		{
			return m_wrkOvtRemaining;
		}
		set
		{
			m_wrkOvtRemaining = value;
		}
	}
}
