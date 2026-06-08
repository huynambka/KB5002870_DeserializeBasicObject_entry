using System;
using System.Collections;
using System.Globalization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class Target : KpiMeasure, ICloneable, IDiffable, IEquatable<Target>, IComparable<Target>
{
	private RepositoryLocation indicatorLocation = new RepositoryLocation();

	private Banding banding;

	private KpiMeasure statedScore;

	private bool isRollupScore;

	private Guid relatedActualId;

	[XmlElement]
	public RepositoryLocation IndicatorLocation
	{
		get
		{
			return indicatorLocation;
		}
		set
		{
			indicatorLocation = ((value == null) ? new RepositoryLocation() : value.Clone());
		}
	}

	[XmlElement]
	public virtual KpiMeasure StatedScore
	{
		get
		{
			return statedScore;
		}
		set
		{
			statedScore = value;
		}
	}

	[XmlElement]
	public Banding Banding
	{
		get
		{
			return banding;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentException(ClientResources.GetString("Parameter_Null"), ClientResources.GetString("Value"));
			}
			banding = value;
			banding.OwnerTarget = this;
		}
	}

	[XmlAttribute]
	public bool IsRollupScore
	{
		get
		{
			return isRollupScore;
		}
		set
		{
			isRollupScore = value;
		}
	}

	[XmlElement]
	public virtual Guid RelatedActualId
	{
		get
		{
			return relatedActualId;
		}
		set
		{
			relatedActualId = value;
		}
	}

	public Target()
	{
		Banding = new Banding();
	}

	public override object Clone()
	{
		Target target = new Target();
		target.CopyFrom(this);
		return target;
	}

	public override void CopyFrom(Element element)
	{
		base.CopyFrom(element);
		if (element is Target target)
		{
			RelatedActualId = target.RelatedActualId;
			CopyBandingFrom(target);
		}
	}

	public override void CopyCalcTypeFrom(KpiMeasure element)
	{
		base.CopyCalcTypeFrom(element);
		if (element is Target target)
		{
			IsRollupScore = target.IsRollupScore;
		}
	}

	public void CopyBandingFrom(Target target)
	{
		if (target == null)
		{
			throw new ArgumentException(ClientResources.GetString("Parameter_Null"), ClientResources.GetString("Target"));
		}
		if (target.Banding == null)
		{
			Banding = null;
		}
		else
		{
			Banding = (Banding)target.Banding.Clone();
		}
		IndicatorLocation = target.IndicatorLocation;
		base.Pattern = target.Pattern;
		if (target.StatedScore == null)
		{
			StatedScore = null;
			return;
		}
		StatedScore = (KpiMeasure)target.StatedScore.Clone();
		if (StatedScore != null)
		{
			StatedScore.Guid = Guid.NewGuid();
		}
	}

	public void CopyBoundariesFrom(Target target)
	{
		if (target == null)
		{
			throw new ArgumentException(ClientResources.GetString("Parameter_Null"), ClientResources.GetString("Target"));
		}
		Banding.CopyBoundariesFrom(target.Banding);
	}

	public override DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is Target))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = base.Diff(oldValue);
		if (banding != null)
		{
			diffCollection.AddRange(banding.Diff(((Target)oldValue).Banding));
		}
		if (!indicatorLocation.Equals(((Target)oldValue).indicatorLocation))
		{
			string oldValue2 = (RepositoryLocation.IsNullOrEmpty(((Target)oldValue).IndicatorLocation) ? ClientResources.GetString("OldValueMissing") : ClientResources.GetString("See_Target_Indicator"));
			string newValue = (RepositoryLocation.IsNullOrEmpty(indicatorLocation) ? ClientResources.GetString("OldValueMissing") : ClientResources.GetString("See_Target_Indicator"));
			diffCollection.Add(new Diff(ClientResources.GetString("Target_Indicator"), oldValue2, newValue));
		}
		if (((Target)oldValue).statedScore == null && statedScore != null)
		{
			diffCollection.Add(new Diff("Stated Score Data Mappings", ClientResources.GetString("OldValueMissing"), ClientResources.GetString("SeeItem")));
		}
		if (((Target)oldValue).statedScore != null && statedScore == null)
		{
			diffCollection.Add(new Diff("Stated Score Data Mappings", ClientResources.GetString("SeeItem"), ClientResources.GetString("NewValueMissing")));
		}
		if (((Target)oldValue).statedScore != null && statedScore != null)
		{
			DiffCollection diffCollection2 = statedScore.Diff(((Target)oldValue).statedScore);
			foreach (Diff item in diffCollection2)
			{
				item.FieldChanged = string.Format(CultureInfo.CurrentCulture, "Stated Score Data Mappings - {0}", new object[1] { item.FieldChanged });
			}
			diffCollection.AddRange(diffCollection2);
		}
		if (((Target)oldValue).relatedActualId != relatedActualId)
		{
			diffCollection.Add(new Diff("Related Actual", ClientResources.GetString("SeeItem"), ClientResources.GetString("SeeItem")));
		}
		if (isRollupScore != ((Target)oldValue).isRollupScore)
		{
			string oldValue3 = (((Target)oldValue).isRollupScore ? ClientResources.GetString("True") : ClientResources.GetString("False"));
			string newValue2 = (isRollupScore ? ClientResources.GetString("True") : ClientResources.GetString("False"));
			diffCollection.Add(new Diff(ClientResources.GetString("Target_IsRollupScore"), oldValue3, newValue2));
		}
		return diffCollection;
	}

	public override void Validate()
	{
		base.Validate();
		if (banding != null)
		{
			banding.Validate();
		}
	}

	public bool Equals(Target other)
	{
		if (other != null)
		{
			return Equals((KpiMeasure)other);
		}
		return false;
	}

	public bool IsSameBanding(Target compareTarget)
	{
		if (compareTarget == null)
		{
			throw new ArgumentException(ClientResources.GetString("Parameter_Null"), ClientResources.GetString("CompareTarget"));
		}
		bool flag = true;
		if (!IndicatorLocation.Equals(compareTarget.IndicatorLocation))
		{
			flag = false;
		}
		if (flag && base.Pattern != compareTarget.Pattern)
		{
			flag = false;
		}
		Banding banding = compareTarget.Banding;
		if (flag && Banding != null && banding != null)
		{
			if (Banding.NumberOfBands != banding.NumberOfBands)
			{
				flag = false;
			}
			if (flag && Banding.SpreadMaximum != banding.SpreadMaximum)
			{
				flag = false;
			}
			if (flag && Banding.SpreadMinimum != banding.SpreadMinimum)
			{
				flag = false;
			}
			if (flag && Banding.Type != banding.Type)
			{
				flag = false;
			}
			ArrayList customBoundary = banding.CustomBoundary;
			ArrayList customBoundary2 = Banding.CustomBoundary;
			if (flag && customBoundary2 != null && customBoundary != null)
			{
				if (customBoundary2.Count != customBoundary.Count)
				{
					flag = false;
				}
				for (int i = 0; i < customBoundary2.Count; i++)
				{
					decimal num = (decimal)customBoundary2[i];
					decimal num2 = (decimal)customBoundary[i];
					if (num != num2)
					{
						flag = false;
						break;
					}
				}
			}
			else if (flag && customBoundary2 != customBoundary)
			{
				flag = false;
			}
		}
		else if (flag && Banding != banding)
		{
			flag = false;
		}
		return flag;
	}

	public int CompareTo(Target other)
	{
		return CompareTo((KpiMeasure)other);
	}
}
