using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class LogOddsClickLayer : Layer
{
	protected double mC0;

	protected double mS0;

	protected double mA;

	protected double mS;

	protected double mB;

	protected double mC0Mean;

	protected double mS0Mean;

	protected double mC0Prec;

	protected double mS0Prec;

	protected double mGradC0;

	protected double mGradS0;

	protected bool mParamsPinned;

	public override double[] Grad_xE
	{
		get
		{
			throw new NotImplementedException("See InvSatLayer");
		}
	}

	public LogOddsClickLayer()
	{
		y = new double[1];
	}

	public override void MoveParams(double dw)
	{
		mC0 += dw;
		mS0 += dw;
	}

	public override double DeltaEFromGradient(double dw)
	{
		return mGradC0 * dw + mGradS0 * dw;
	}

	public override void ResetParameters(Uniform u)
	{
		if (!mParamsPinned)
		{
			mC0 = mC0Mean + u.Sample();
			mS0 = mS0Mean + u.Sample();
		}
	}

	public override void FProp()
	{
		ConstructX();
		mA = x[0] + RankerTuningUtils.SoftPlus(mC0);
		mS = x[1] + RankerTuningUtils.SoftPlus(mS0);
		mB = mA + mS;
		y[0] = Math.Log(mA / mS);
	}

	public override void DecoratingFProp(XElement xe)
	{
		FProp();
		xe.Element("Inputs").Add(new XElement("InpVal", x[0]));
		xe.Element("Inputs").Add(new XElement("InpVal", x[1]));
		xe.Element("Outputs").Add(new XElement("OutVal", y[0]));
	}

	protected override void BProp(double[] dEdY)
	{
		mGradC0 += dEdY[0] * RankerTuningUtils.GradSoftPlus(mC0) / mA;
		mGradS0 -= dEdY[0] * RankerTuningUtils.GradSoftPlus(mS0) / mS;
		mGradC0 -= mC0Prec * (mC0 - mC0Mean);
		mGradS0 -= mS0Prec * (mS0 - mS0Mean);
	}

	public override void FlushGradientAccumulators(double stepSize)
	{
		mC0 += mGradC0 * stepSize;
		mS0 += mGradS0 * stepSize;
		mGradC0 = (mGradS0 = 0.0);
	}

	public override string PrintParameters()
	{
		return $"Layer:{mName}\t{mC0:E4}\t{mS0:E4}";
	}

	protected override void FromXml(XElement xe, Dictionary<string, ILayer> layersByName, CoffinLiteData cfd)
	{
		base.FromXml(xe, layersByName, cfd);
		XElement xElement = xe.Element("Parameters");
		bool flag2;
		bool flag = (flag2 = Layer.ElementToBePinned(xElement, !RankerTuningConstants.DefaultTrainAll));
		foreach (XElement item in xElement.Elements("Parameter"))
		{
			if (item.Attribute("name").Value == "C0")
			{
				mC0Mean = (mC0 = XmlUtils.GetFromAttribute(item, "mean", mHyperMean));
				mC0Prec = XmlUtils.GetFromAttribute(item, "prec", mHyperPrec);
				flag = Layer.ElementToBePinned(item, flag);
			}
			if (item.Attribute("name").Value == "S0")
			{
				mS0Mean = (mS0 = XmlUtils.GetFromAttribute(item, "mean", mHyperMean));
				mS0Prec = XmlUtils.GetFromAttribute(item, "prec", mHyperPrec);
				flag2 = Layer.ElementToBePinned(item, flag2);
			}
		}
		mParamsPinned = flag || flag2;
	}

	internal override XElement ToXml(CoffinLiteData cfd)
	{
		XElement xElement = base.ToXml(cfd);
		XElement xElement2 = new XElement("Parameters", new XAttribute("pinned", mParamsPinned));
		xElement2.Add(new XElement("Parameter", new XAttribute("name", "C0"), new XAttribute("mean", mC0), new XAttribute("pinned", mParamsPinned)));
		xElement2.Add(new XElement("Parameter", new XAttribute("name", "S0"), new XAttribute("mean", mS0), new XAttribute("pinned", mParamsPinned)));
		xElement.Add(xElement2);
		return xElement;
	}
}
