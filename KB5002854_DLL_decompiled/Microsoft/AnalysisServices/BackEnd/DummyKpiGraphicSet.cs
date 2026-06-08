using System;
using System.Drawing;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class DummyKpiGraphicSet : IKpiGraphicSet
{
	public string Name
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public string ServerDescriptor { get; set; }

	public int Steps
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public KpiGraphicSetColorStyle ColorStyle => KpiGraphicSetColorStyle.UnKnown;

	public Bitmap[] GetBitmaps()
	{
		return null;
	}

	public Color[] GetColors()
	{
		throw new NotImplementedException();
	}

	public Image GetColorStyleRepresentationImage(KpiStatusType statusType)
	{
		throw new NotImplementedException();
	}
}
