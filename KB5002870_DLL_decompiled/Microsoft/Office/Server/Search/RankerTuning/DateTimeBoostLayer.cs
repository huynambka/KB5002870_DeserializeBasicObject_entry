using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class DateTimeBoostLayer : Layer
{
	protected double mRawFtr;

	protected double mMaxX;

	protected double mMaxY;

	protected double mA0;

	protected double mB0;

	protected double mE0;

	public override double[] Grad_xE
	{
		get
		{
			throw new NotImplementedException("See InvSatLayer");
		}
	}

	internal DateTimeBoostLayer()
	{
		y = new double[1];
	}

	public override void MoveParams(double dw)
	{
	}

	public override double DeltaEFromGradient(double dw)
	{
		return 0.0;
	}

	public override void ResetParameters(Uniform u)
	{
	}

	public void FProp(double[] inputX)
	{
		mRawFtr = inputX[0];
		if (mRawFtr == 0.0)
		{
			y[0] = mMaxY;
			return;
		}
		if (mRawFtr < 0.0)
		{
			y[0] = mE0;
			return;
		}
		double num = Math.Min(mRawFtr, mMaxX);
		y[0] = Math.Min(Math.Exp(mA0 / num) - mB0, mMaxY);
	}

	public override void FProp()
	{
		ConstructX();
		FProp(x);
	}

	public override void DecoratingFProp(XElement xe)
	{
		FProp();
		xe.Element("Inputs").Add(new XElement("InpVal", x[0]));
		xe.Element("Outputs").Add(new XElement("OutVal", y[0]));
	}

	protected override void BProp(double[] dEdY)
	{
	}

	public override void FlushGradientAccumulators(double stepSize)
	{
	}

	public override string PrintParameters()
	{
		return $"Layer:{mName}\t{mMaxX:E4}\t{mMaxY:E4}\t{mA0:E4}\t{mB0:E4}\t{mE0:E4}";
	}

	protected override void FromXml(XElement xe, Dictionary<string, ILayer> layersByName, CoffinLiteData cfd)
	{
		base.FromXml(xe, layersByName, cfd);
		XElement xElement = xe.Element("Parameters");
		foreach (XElement item in xElement.Elements("Parameter"))
		{
			if (item.Attribute("name").Value == "A0")
			{
				mA0 = XmlUtils.GetFromAttribute(item, "mean", mHyperMean);
			}
			if (item.Attribute("name").Value == "B0")
			{
				mB0 = XmlUtils.GetFromAttribute(item, "mean", mHyperMean);
			}
			if (item.Attribute("name").Value == "Maxx")
			{
				mMaxX = XmlUtils.GetFromAttribute(item, "mean", mHyperMean);
			}
			if (item.Attribute("name").Value == "Maxy")
			{
				mMaxY = XmlUtils.GetFromAttribute(item, "mean", mHyperMean);
			}
			if (item.Attribute("name").Value == "E0")
			{
				mE0 = XmlUtils.GetFromAttribute(item, "mean", mHyperMean);
			}
		}
		OverrideParameters();
	}

	private void OverrideParameters()
	{
		mA0 = 864000000000.0;
		mB0 = 1.0;
		mMaxX = 315360000000000.0;
		mMaxY = Math.E;
		mE0 = -2.0;
	}

	internal override XElement ToXml(CoffinLiteData cfd)
	{
		XElement xElement = base.ToXml(cfd);
		XElement xElement2 = new XElement("Parameters");
		xElement2.Add(new XElement("Parameter", new XAttribute("name", "A0"), new XAttribute("mean", mA0)));
		xElement2.Add(new XElement("Parameter", new XAttribute("name", "B0"), new XAttribute("mean", mB0)));
		xElement2.Add(new XElement("Parameter", new XAttribute("name", "Maxx"), new XAttribute("mean", mMaxX)));
		xElement2.Add(new XElement("Parameter", new XAttribute("name", "Maxy"), new XAttribute("mean", mMaxY)));
		xElement2.Add(new XElement("Parameter", new XAttribute("name", "E0"), new XAttribute("mean", mE0)));
		xElement.Add(xElement2);
		return xElement;
	}
}
