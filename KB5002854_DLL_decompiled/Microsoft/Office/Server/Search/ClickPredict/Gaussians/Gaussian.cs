using System;
using System.Globalization;
using System.IO;

namespace Microsoft.Office.Server.Search.ClickPredict.Gaussians;

[Serializable]
public struct Gaussian
{
	public double PrecisionMean;

	public double Precision;

	public double Mu => PrecisionMean / Precision;

	public double Mean => PrecisionMean / Precision;

	public double Variance => 1.0 / Precision;

	public double StandardDeviation => Math.Sqrt(1.0 / Precision);

	public double Sigma => Math.Sqrt(1.0 / Precision);

	public Gaussian(double precisionMean, double precision)
	{
		PrecisionMean = precisionMean;
		Precision = precision;
	}

	public override string ToString()
	{
		return Mu.ToString("g", CultureInfo.InvariantCulture) + "," + Variance.ToString("g", CultureInfo.InvariantCulture);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public override bool Equals(object obj)
	{
		if (((Gaussian)obj).Precision == Precision)
		{
			return ((Gaussian)obj).PrecisionMean == PrecisionMean;
		}
		return false;
	}

	public static bool operator ==(Gaussian value1, Gaussian value2)
	{
		if (value1.Precision == value2.Precision)
		{
			return value1.PrecisionMean == value2.PrecisionMean;
		}
		return false;
	}

	public static bool operator !=(Gaussian value1, Gaussian value2)
	{
		if (value1.Precision == value2.Precision)
		{
			return value1.PrecisionMean != value2.PrecisionMean;
		}
		return true;
	}

	public Gaussian Multiply(Gaussian value)
	{
		return new Gaussian(PrecisionMean + value.PrecisionMean, Precision + value.Precision);
	}

	public static Gaussian operator *(Gaussian value1, Gaussian value2)
	{
		return value1.Multiply(value2);
	}

	public Gaussian Divide(Gaussian value)
	{
		return new Gaussian(PrecisionMean - value.PrecisionMean, Precision - value.Precision);
	}

	public static Gaussian operator /(Gaussian value1, Gaussian value2)
	{
		return value1.Divide(value2);
	}

	public double Subtract(Gaussian value)
	{
		return Math.Max(Math.Abs(PrecisionMean - value.PrecisionMean), Math.Sqrt(Math.Abs(Precision - value.Precision)));
	}

	public static double operator -(Gaussian value1, Gaussian value2)
	{
		return value1.Subtract(value2);
	}

	public static Gaussian CreateFromMeanAndVariance(double mean, double variance)
	{
		return new Gaussian(mean / variance, 1.0 / variance);
	}

	public void WriteBinary(BinaryWriter writer)
	{
		writer.Write(PrecisionMean);
		writer.Write(Precision);
	}

	public static Gaussian ReadBinary(BinaryReader reader)
	{
		return new Gaussian(reader.ReadDouble(), reader.ReadDouble());
	}
}
