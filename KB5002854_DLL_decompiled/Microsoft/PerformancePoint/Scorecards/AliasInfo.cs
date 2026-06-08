using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class AliasInfo : IEquatable<AliasInfo>, IComparable<AliasInfo>, IDiffable
{
	private string aliasName = string.Empty;

	private KpiMeasure aliasCalculationInfo = new KpiMeasure();

	[XmlAttribute]
	public string AliasName
	{
		get
		{
			return aliasName;
		}
		set
		{
			aliasName = value;
		}
	}

	[XmlElement]
	public virtual KpiMeasure AliasCalculationInfo
	{
		get
		{
			return aliasCalculationInfo;
		}
		set
		{
			aliasCalculationInfo = value;
		}
	}

	public AliasInfo Clone()
	{
		AliasInfo aliasInfo = new AliasInfo();
		aliasInfo.CopyFrom(this);
		return aliasInfo;
	}

	public virtual void CopyFrom(AliasInfo aliasInfo)
	{
		if (aliasInfo == null)
		{
			throw new ArgumentNullException("aliasInfo");
		}
		AliasName = aliasInfo.AliasName;
		if (aliasInfo.AliasCalculationInfo != null)
		{
			AliasCalculationInfo = aliasInfo.AliasCalculationInfo.Clone() as KpiMeasure;
			AliasCalculationInfo.Guid = Guid.NewGuid();
		}
	}

	public virtual void Validate()
	{
		Helper.ValidateStringFieldLength(aliasName, "AliasName", GetType().ToString(), RepositoryLocation.Empty(), Helper.GetString("ErrorCode_InvalidAliasName", Helper.GetCurrentUICulture()), ErrorCode.InvalidAliasName, Constants.AliasLength);
	}

	public bool Equals(AliasInfo other)
	{
		if (other != null && string.Compare(other.AliasName, AliasName, StringComparison.CurrentCultureIgnoreCase) == 0 && other.AliasCalculationInfo.Equals(AliasCalculationInfo))
		{
			return true;
		}
		return false;
	}

	public int CompareTo(AliasInfo other)
	{
		if (other != null)
		{
			if (AliasName != null)
			{
				return string.Compare(AliasName, other.AliasName, StringComparison.CurrentCulture);
			}
			if (other.AliasName == null)
			{
				return 0;
			}
			return -1;
		}
		return 1;
	}

	public virtual DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is AliasInfo aliasInfo))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = new DiffCollection();
		diffCollection.AddRange(aliasCalculationInfo.Diff(aliasInfo.AliasCalculationInfo));
		Helper.CheckDiff(diffCollection, Helper.GetString("AliasInfo_AliasName", Helper.GetCurrentUICulture()), AliasName, aliasInfo.AliasName);
		return diffCollection;
	}
}
