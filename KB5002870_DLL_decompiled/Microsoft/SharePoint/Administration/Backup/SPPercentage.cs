using System;

namespace Microsoft.SharePoint.Administration.Backup;

internal class SPPercentage : SPAutoSerializingObject
{
	[Persisted]
	private int m_Percentage;

	internal int Value
	{
		get
		{
			return m_Percentage;
		}
		set
		{
			if (value < 0 || value > 100)
			{
				string message = SPResource.GetString("InvalidPercentageZeroToOneHundred");
				throw new ArgumentException(message);
			}
			m_Percentage = value;
		}
	}

	public SPPercentage()
		: this(0)
	{
	}

	internal SPPercentage(int percentage)
	{
		Value = percentage;
	}

	public override string ToString()
	{
		return m_Percentage.ToString(SPGlobal.ServerCulture);
	}
}
