using System.IO;

namespace Microsoft.Office.Server.Search.ClickPredict;

public struct CalibrationBin
{
	public double TotalPClick;

	public long Trials;

	public long Clicks;

	public double PClick
	{
		get
		{
			if (Trials <= 0)
			{
				return 0.0;
			}
			return TotalPClick / (double)Trials;
		}
	}

	public CalibrationBin(double totalPClick, long trials, long clicks)
	{
		TotalPClick = totalPClick;
		Trials = trials;
		Clicks = clicks;
	}

	public void WriteBinary(BinaryWriter writer)
	{
		writer.Write(TotalPClick);
		writer.Write(Trials);
		writer.Write(Clicks);
	}

	public static CalibrationBin ReadBinary(BinaryReader reader)
	{
		return new CalibrationBin(reader.ReadDouble(), reader.ReadInt64(), reader.ReadInt64());
	}

	public CalibrationBin DifferenceFrom(CalibrationBin other)
	{
		return new CalibrationBin(TotalPClick - other.TotalPClick, Trials - other.Trials, Clicks - other.Clicks);
	}

	public CalibrationBin Add(CalibrationBin other)
	{
		return new CalibrationBin(TotalPClick + other.TotalPClick, Trials + other.Trials, Clicks + other.Clicks);
	}

	public static bool operator ==(CalibrationBin bin1, CalibrationBin bin2)
	{
		if (bin1.TotalPClick == bin2.TotalPClick && bin1.Trials == bin2.Trials)
		{
			return bin1.Clicks == bin2.Clicks;
		}
		return false;
	}

	public static bool operator !=(CalibrationBin bin1, CalibrationBin bin2)
	{
		if (bin1.TotalPClick == bin2.TotalPClick && bin1.Trials == bin2.Trials)
		{
			return bin1.Clicks != bin2.Clicks;
		}
		return true;
	}

	public override bool Equals(object obj)
	{
		return (CalibrationBin)obj == this;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
