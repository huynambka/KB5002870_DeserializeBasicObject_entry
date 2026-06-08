using System;
using System.Collections;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class Banding : IDiffable, IValidate
{
	private BandType type;

	private string bandValue;

	private decimal actualWorst;

	private decimal spreadMinimum;

	private decimal spreadMaximum = 1m;

	private bool increasingIsBetter = true;

	private ArrayList customBoundary = new ArrayList();

	[NonSerialized]
	private Target ownerTarget;

	[XmlIgnore]
	public int NumberOfBands => CustomBoundary.Count + 1;

	[XmlAttribute]
	public BandType Type
	{
		get
		{
			return type;
		}
		set
		{
			type = value;
		}
	}

	[XmlAttribute]
	public virtual string BandValue
	{
		get
		{
			return bandValue;
		}
		set
		{
			if (value == null || value.Length == 0)
			{
				bandValue = null;
			}
			else
			{
				bandValue = value.Trim();
			}
		}
	}

	[XmlAttribute]
	public decimal ActualWorst
	{
		get
		{
			return actualWorst;
		}
		set
		{
			actualWorst = value;
		}
	}

	[XmlAttribute]
	public decimal SpreadMinimum
	{
		get
		{
			return spreadMinimum;
		}
		set
		{
			spreadMinimum = value;
		}
	}

	[XmlAttribute]
	public decimal SpreadMaximum
	{
		get
		{
			return spreadMaximum;
		}
		set
		{
			spreadMaximum = value;
		}
	}

	[XmlArrayItem(Type = typeof(decimal))]
	[XmlArray]
	public ArrayList CustomBoundary => customBoundary;

	[XmlIgnore]
	internal Target OwnerTarget
	{
		get
		{
			return ownerTarget;
		}
		set
		{
			ownerTarget = value;
		}
	}

	public virtual object Clone()
	{
		Banding banding = new Banding();
		banding.CopyFrom(this);
		return banding;
	}

	public virtual void CopyFrom(Banding banding)
	{
		if (banding == null)
		{
			throw new ArgumentNullException("banding");
		}
		type = banding.type;
		bandValue = banding.bandValue;
		actualWorst = banding.actualWorst;
		increasingIsBetter = banding.increasingIsBetter;
		CopyBoundariesFrom(banding);
	}

	public void CopyBoundariesFrom(Banding banding)
	{
		if (banding == null)
		{
			throw new ArgumentNullException("banding");
		}
		spreadMinimum = banding.spreadMinimum;
		spreadMaximum = banding.spreadMaximum;
		if (banding.customBoundary != null)
		{
			customBoundary = (ArrayList)banding.customBoundary.Clone();
		}
		else
		{
			customBoundary = null;
		}
	}

	public DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is Banding banding))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = new DiffCollection();
		Helper.CheckDiff(diffCollection, Helper.GetString("Banding_NumberOfBands", Helper.GetCurrentUICulture()), NumberOfBands, banding.NumberOfBands);
		Helper.CheckDiff(diffCollection, Helper.GetString("Banding_Type", Helper.GetCurrentUICulture()), Type, banding.Type);
		Helper.CheckDiff(diffCollection, Helper.GetString("Banding_BandValue", Helper.GetCurrentUICulture()), BandValue, banding.BandValue);
		Helper.CheckDiff(diffCollection, Helper.GetString("Banding_ActualWorst", Helper.GetCurrentUICulture()), ActualWorst, banding.ActualWorst);
		Helper.CheckDiff(diffCollection, Helper.GetString("Banding_SpreadMinimum", Helper.GetCurrentUICulture()), SpreadMinimum, banding.SpreadMinimum);
		Helper.CheckDiff(diffCollection, Helper.GetString("Banding_SpreadMaximum", Helper.GetCurrentUICulture()), SpreadMaximum, banding.SpreadMaximum);
		if (customBoundary != null && ((Banding)oldValue).customBoundary != null)
		{
			if (customBoundary.Count != ((Banding)oldValue).customBoundary.Count)
			{
				string text = "";
				if (((Banding)oldValue).customBoundary != null)
				{
					for (int i = 0; i < ((Banding)oldValue).customBoundary.Count; i++)
					{
						text = string.Concat(text, ((Banding)oldValue).customBoundary[i], ";");
					}
				}
				string text2 = "";
				if (customBoundary != null)
				{
					for (int j = 0; j < customBoundary.Count; j++)
					{
						text2 = string.Concat(text2, customBoundary[j], ";");
					}
				}
				diffCollection.Add(new Diff(Helper.GetString("Banding_CustomBoundary", Helper.GetCurrentUICulture()), text, text2));
			}
			else
			{
				for (int k = 0; k < customBoundary.Count; k++)
				{
					if (decimal.Compare((decimal)customBoundary[k], (decimal)((Banding)oldValue).customBoundary[k]) != 0)
					{
						diffCollection.Add(new Diff(Helper.GetString("Banding_CustomBoundary", Helper.GetCurrentUICulture()), ((Banding)oldValue).customBoundary[k].ToString(), customBoundary[k].ToString()));
						break;
					}
				}
			}
		}
		return diffCollection;
	}

	public void Validate()
	{
	}
}
