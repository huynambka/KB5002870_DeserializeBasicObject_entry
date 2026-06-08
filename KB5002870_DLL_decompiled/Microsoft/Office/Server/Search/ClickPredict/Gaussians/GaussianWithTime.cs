using System;
using System.IO;
using Microsoft.Office.Server.Search.ClickPredict.Time;

namespace Microsoft.Office.Server.Search.ClickPredict.Gaussians;

[Serializable]
public struct GaussianWithTime
{
	public Gaussian Value;

	public ModuloTimeOption Time;

	public GaussianWithTime(Gaussian value, ModuloTimeOption time)
	{
		Value = value;
		Time = time;
	}

	public GaussianWithTime(Gaussian value)
	{
		Value = value;
		Time = default(ModuloTimeOption);
	}

	public double GetPrecisionWithTime(ModuloTimeOption time, ushort maxTimeDifference, double tauSquared)
	{
		double num = (int)Math.Min(time - Time, maxTimeDifference);
		if (num == 0.0 || tauSquared == 0.0)
		{
			return Value.Precision;
		}
		return 1.0 / (Value.Variance + num * tauSquared);
	}

	public Gaussian GetValueWithTime(ModuloTimeOption time, ushort maxTimeDifference, double tauSquared)
	{
		double precisionWithTime = GetPrecisionWithTime(time, maxTimeDifference, tauSquared);
		return new Gaussian(precisionWithTime * Value.Mean, precisionWithTime);
	}

	public override string ToString()
	{
		return Value.ToString() + ";" + Time.ToString();
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public override bool Equals(object obj)
	{
		if (((GaussianWithTime)obj).Value == Value)
		{
			return ((GaussianWithTime)obj).Time == Time;
		}
		return false;
	}

	public static bool operator ==(GaussianWithTime value1, GaussianWithTime value2)
	{
		if (value1.Time == value2.Time)
		{
			return value1.Value == value2.Value;
		}
		return false;
	}

	public static bool operator !=(GaussianWithTime value1, GaussianWithTime value2)
	{
		if (!(value1.Time != value2.Time))
		{
			return value1.Value != value2.Value;
		}
		return true;
	}

	public GaussianWithTime DifferenceFrom(GaussianWithTime other)
	{
		return new GaussianWithTime(Value / other.Value, Time);
	}

	public GaussianWithTime Add(GaussianWithTime other)
	{
		_ = other.Time.Empty;
		return new GaussianWithTime(Value * other.Value, Time);
	}

	public void WriteBinary(BinaryWriter writer)
	{
		Value.WriteBinary(writer);
		Time.WriteBinary(writer);
	}

	public static GaussianWithTime ReadBinary(BinaryReader reader)
	{
		return new GaussianWithTime(Gaussian.ReadBinary(reader), ModuloTimeOption.ReadBinary(reader));
	}
}
