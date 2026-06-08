using System;
using System.Globalization;
using System.IO;
using System.Linq;

namespace Microsoft.Office.Server.Search.ClickPredict;

public class PredictionStatistics
{
	private const int binaryVersion = 1;

	private long trials;

	private long clicks;

	private double epsilon = 1E-07;

	public double TotalLogScore { get; private set; }

	public CalibrationBin[] Bins { get; private set; }

	public long Trials => trials;

	public long Clicks => clicks;

	public double AverageLogScore
	{
		get
		{
			if (trials <= 0)
			{
				return 0.0;
			}
			return TotalLogScore / (double)trials;
		}
	}

	public double NegativeEntropy
	{
		get
		{
			if (clicks == 0 || trials == 0)
			{
				return 0.0;
			}
			double num = (double)clicks / (double)trials;
			return num * Math.Log(num) + (1.0 - num) * Math.Log(1.0 - num);
		}
	}

	public double LogScoreGain => AverageLogScore - NegativeEntropy;

	public PredictionStatistics(CalibrationBin[] bins, long initialTrials, long initialClicks, double initialTotalLogScore)
	{
		trials = initialTrials;
		clicks = initialClicks;
		TotalLogScore = initialTotalLogScore;
		Bins = bins;
	}

	public PredictionStatistics(int binCount)
	{
		trials = 0L;
		clicks = 0L;
		TotalLogScore = 0.0;
		Bins = CreateBins(binCount);
	}

	public void AddResult(double pClick, bool clicked)
	{
		int num = Math.Min(Bins.Length - 1, (int)Math.Floor(pClick * (double)Bins.Length));
		CalibrationBin calibrationBin = new CalibrationBin(Bins[num].TotalPClick + pClick, Bins[num].Trials + 1, Bins[num].Clicks + Convert.ToInt64(clicked));
		Bins[num] = calibrationBin;
		trials++;
		if (clicked)
		{
			clicks++;
		}
		if ((clicked && pClick < epsilon) || (!clicked && pClick > 1.0 - epsilon))
		{
			TotalLogScore += Math.Log(epsilon);
		}
		else
		{
			TotalLogScore += (clicked ? Math.Log(pClick) : Math.Log(1.0 - pClick));
		}
	}

	public PredictionStatistics Clone()
	{
		return new PredictionStatistics(Bins.ToArray(), trials, clicks, TotalLogScore);
	}

	public PredictionStatistics Project(int binCount)
	{
		if (binCount > Bins.Length)
		{
			throw new ArgumentException("binCount must be lower than the number of bins in the source statistics.", "binCount");
		}
		CalibrationBin[] array = CreateBins(binCount);
		CalibrationBin[] bins = Bins;
		for (int i = 0; i < bins.Length; i++)
		{
			CalibrationBin calibrationBin = bins[i];
			int num = Math.Min(binCount - 1, (int)Math.Floor(calibrationBin.PClick * (double)binCount));
			CalibrationBin calibrationBin2 = new CalibrationBin(array[num].TotalPClick + calibrationBin.TotalPClick, array[num].Trials + calibrationBin.Trials, array[num].Clicks + calibrationBin.Clicks);
			array[num] = calibrationBin2;
		}
		return new PredictionStatistics(array, trials, clicks, TotalLogScore);
	}

	public void WriteBinary(BinaryWriter writer)
	{
		writer.Write(5);
		writer.Write("Version");
		writer.Write(1.ToString(CultureInfo.InvariantCulture));
		writer.Write("Trials");
		writer.Write(trials.ToString(CultureInfo.InvariantCulture));
		writer.Write("Clicks");
		writer.Write(clicks.ToString(CultureInfo.InvariantCulture));
		writer.Write("TotalLogScore");
		writer.Write(TotalLogScore.ToString("e30", CultureInfo.InvariantCulture));
		writer.Write("Bins");
		writer.Write(Bins.Length.ToString(CultureInfo.InvariantCulture));
		CalibrationBin[] bins = Bins;
		foreach (CalibrationBin calibrationBin in bins)
		{
			calibrationBin.WriteBinary(writer);
		}
	}

	public static PredictionStatistics ReadBinary(BinaryReader reader)
	{
		long num = 0L;
		long initialClicks = 0L;
		double initialTotalLogScore = 0.0;
		int binCount = 0;
		int num2 = 0;
		int num3 = reader.ReadInt32();
		for (int i = 0; i < num3; i++)
		{
			string text = reader.ReadString();
			string s = reader.ReadString();
			switch (text)
			{
			case "Trials":
				num = long.Parse(s, CultureInfo.InvariantCulture);
				break;
			case "Clicks":
				initialClicks = long.Parse(s, CultureInfo.InvariantCulture);
				break;
			case "TotalLogScore":
				initialTotalLogScore = double.Parse(s, CultureInfo.InvariantCulture);
				break;
			case "Bins":
				binCount = int.Parse(s, CultureInfo.InvariantCulture);
				break;
			case "Version":
				num2 = int.Parse(s, CultureInfo.InvariantCulture);
				break;
			}
		}
		CalibrationBin[] array = CreateBins(binCount);
		if (num2 == 0)
		{
			for (int j = 0; j < array.Length; j++)
			{
				double num4 = reader.ReadDouble();
				long num5 = reader.ReadInt64();
				long num6 = reader.ReadInt64();
				ref CalibrationBin reference = ref array[j];
				reference = new CalibrationBin(num4 * (double)num, num5, num6);
			}
		}
		else
		{
			for (int k = 0; k < array.Length; k++)
			{
				ref CalibrationBin reference2 = ref array[k];
				reference2 = CalibrationBin.ReadBinary(reader);
			}
		}
		return new PredictionStatistics(array, num, initialClicks, initialTotalLogScore);
	}

	public PredictionStatistics DifferenceFrom(PredictionStatistics other)
	{
		if (Bins.Length != other.Bins.Length)
		{
			throw new ArgumentException("Difference can only be computed between prediction statistics with the same number of bins.", "other");
		}
		if (trials < other.trials)
		{
			throw new ArgumentException("Other statistics must have equal or fewer trials in order to calculate the difference.", "other");
		}
		CalibrationBin[] array = CreateBins(Bins.Length);
		for (int i = 0; i < array.Length; i++)
		{
			ref CalibrationBin reference = ref array[i];
			reference = Bins[i].DifferenceFrom(other.Bins[i]);
		}
		return new PredictionStatistics(array, Trials - other.Trials, Clicks - other.Clicks, TotalLogScore - other.TotalLogScore);
	}

	public void Add(PredictionStatistics other)
	{
		if (Bins.Length != other.Bins.Length)
		{
			throw new ArgumentException("Prediction statistics can only be added to one with the same number of bins.", "other");
		}
		for (int i = 0; i < Bins.Length; i++)
		{
			ref CalibrationBin reference = ref Bins[i];
			reference = Bins[i].Add(other.Bins[i]);
		}
		trials += other.Trials;
		clicks += other.Clicks;
		TotalLogScore += other.TotalLogScore;
	}

	private static CalibrationBin[] CreateBins(int binCount)
	{
		CalibrationBin[] array = new CalibrationBin[binCount];
		for (int i = 0; i < binCount; i++)
		{
			array[i] = default(CalibrationBin);
		}
		return array;
	}
}
