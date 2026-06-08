using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Tabular;

public sealed class KPI : MetadataObject
{
	internal class Body : MetadataObjectBody<KPI>
	{
		internal string Description;

		internal string TargetDescription;

		internal string TargetExpression;

		internal string TargetFormatString;

		internal string StatusGraphic;

		internal string StatusDescription;

		internal string StatusExpression;

		internal string TrendGraphic;

		internal string TrendDescription;

		internal string TrendExpression;

		internal DateTime ModifiedTime;

		internal ParentLink<KPI, Measure> MeasureID;

		public Body(KPI owner)
			: base(owner)
		{
			base.owner = owner;
			ModifiedTime = DateTime.MinValue;
			MeasureID = new ParentLink<KPI, Measure>(owner, "Measure");
		}

		internal bool IsEqualTo(Body other, CopyContext context)
		{
			if (!PropertyHelper.AreValuesIdentical(Description, other.Description))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(TargetDescription, other.TargetDescription))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(TargetExpression, other.TargetExpression))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(TargetFormatString, other.TargetFormatString))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(StatusGraphic, other.StatusGraphic))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(StatusDescription, other.StatusDescription))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(StatusExpression, other.StatusExpression))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(TrendGraphic, other.TrendGraphic))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(TrendDescription, other.TrendDescription))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(TrendExpression, other.TrendExpression))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties && !PropertyHelper.AreValuesIdentical(ModifiedTime, other.ModifiedTime))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				if (!MeasureID.IsEqualTo(other.MeasureID, context))
				{
					return false;
				}
				MeasureID.CopyFrom(other.MeasureID, context);
			}
			return true;
		}

		internal void CopyFrom(Body other, CopyContext context)
		{
			if ((context.Flags & CopyFlags.CloningBody) == CopyFlags.CloningBody)
			{
				CopyFrom(other);
				return;
			}
			Description = other.Description;
			TargetDescription = other.TargetDescription;
			TargetExpression = other.TargetExpression;
			TargetFormatString = other.TargetFormatString;
			StatusGraphic = other.StatusGraphic;
			StatusDescription = other.StatusDescription;
			StatusExpression = other.StatusExpression;
			TrendGraphic = other.TrendGraphic;
			TrendDescription = other.TrendDescription;
			TrendExpression = other.TrendExpression;
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				ModifiedTime = other.ModifiedTime;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				MeasureID.CopyFrom(other.MeasureID, context);
			}
		}

		internal void CopyFrom(Body other)
		{
			Description = other.Description;
			TargetDescription = other.TargetDescription;
			TargetExpression = other.TargetExpression;
			TargetFormatString = other.TargetFormatString;
			StatusGraphic = other.StatusGraphic;
			StatusDescription = other.StatusDescription;
			StatusExpression = other.StatusExpression;
			TrendGraphic = other.TrendGraphic;
			TrendDescription = other.TrendDescription;
			TrendExpression = other.TrendExpression;
			ModifiedTime = other.ModifiedTime;
			MeasureID.CopyFrom(other.MeasureID, ObjectChangeTracker.BodyCloneContext);
		}

		public override void CopyFrom(MetadataObjectBody<KPI> other, CopyContext context)
		{
			base.CopyFrom(other, context);
			CopyFrom((Body)other, context);
		}

		internal void CompareWith(Body other, CompareContext context)
		{
			if (!PropertyHelper.AreValuesIdentical(Description, other.Description))
			{
				context.RegisterPropertyChange(base.Owner, "Description", typeof(string), PropertyFlags.DdlAndUser, other.Description, Description);
			}
			if (!PropertyHelper.AreValuesIdentical(TargetDescription, other.TargetDescription))
			{
				context.RegisterPropertyChange(base.Owner, "TargetDescription", typeof(string), PropertyFlags.DdlAndUser, other.TargetDescription, TargetDescription);
			}
			if (!PropertyHelper.AreValuesIdentical(TargetExpression, other.TargetExpression))
			{
				context.RegisterPropertyChange(base.Owner, "TargetExpression", typeof(string), PropertyFlags.DdlAndUser, other.TargetExpression, TargetExpression);
			}
			if (!PropertyHelper.AreValuesIdentical(TargetFormatString, other.TargetFormatString))
			{
				context.RegisterPropertyChange(base.Owner, "TargetFormatString", typeof(string), PropertyFlags.DdlAndUser, other.TargetFormatString, TargetFormatString);
			}
			if (!PropertyHelper.AreValuesIdentical(StatusGraphic, other.StatusGraphic))
			{
				context.RegisterPropertyChange(base.Owner, "StatusGraphic", typeof(string), PropertyFlags.DdlAndUser, other.StatusGraphic, StatusGraphic);
			}
			if (!PropertyHelper.AreValuesIdentical(StatusDescription, other.StatusDescription))
			{
				context.RegisterPropertyChange(base.Owner, "StatusDescription", typeof(string), PropertyFlags.DdlAndUser, other.StatusDescription, StatusDescription);
			}
			if (!PropertyHelper.AreValuesIdentical(StatusExpression, other.StatusExpression))
			{
				context.RegisterPropertyChange(base.Owner, "StatusExpression", typeof(string), PropertyFlags.DdlAndUser, other.StatusExpression, StatusExpression);
			}
			if (!PropertyHelper.AreValuesIdentical(TrendGraphic, other.TrendGraphic))
			{
				context.RegisterPropertyChange(base.Owner, "TrendGraphic", typeof(string), PropertyFlags.DdlAndUser, other.TrendGraphic, TrendGraphic);
			}
			if (!PropertyHelper.AreValuesIdentical(TrendDescription, other.TrendDescription))
			{
				context.RegisterPropertyChange(base.Owner, "TrendDescription", typeof(string), PropertyFlags.DdlAndUser, other.TrendDescription, TrendDescription);
			}
			if (!PropertyHelper.AreValuesIdentical(TrendExpression, other.TrendExpression))
			{
				context.RegisterPropertyChange(base.Owner, "TrendExpression", typeof(string), PropertyFlags.DdlAndUser, other.TrendExpression, TrendExpression);
			}
			if (!PropertyHelper.AreValuesIdentical(ModifiedTime, other.ModifiedTime))
			{
				context.RegisterPropertyChange(base.Owner, "ModifiedTime", typeof(DateTime), PropertyFlags.DdlAndUser | PropertyFlags.ReadOnly, other.ModifiedTime, ModifiedTime);
			}
			MeasureID.CompareWith(other.MeasureID, "MeasureID", "Measure", PropertyFlags.ReadOnly, context);
		}

		public override void CompareWith(IMetadataObjectBody other, CompareContext context)
		{
			base.CompareWith(other, context);
			CompareWith((Body)other, context);
		}
	}

	internal Body body;

	private KPIAnnotationCollection _Annotations;

	public override ObjectType ObjectType => ObjectType.KPI;

	public override MetadataObject Parent
	{
		get
		{
			return body.MeasureID.Object;
		}
		internal set
		{
			MetadataObject.UpdateMetadataObjectParent(body.MeasureID, (Measure)value);
		}
	}

	internal override ObjectId ParentId => body.MeasureID.ObjectID;

	internal override IMetadataObjectBody _Body
	{
		get
		{
			return body;
		}
		set
		{
			body = (Body)value;
		}
	}

	public KPIAnnotationCollection Annotations => _Annotations;

	public string Description
	{
		get
		{
			return body.Description;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.Description, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "Description", typeof(string), body.Description, value);
				string description = body.Description;
				body.Description = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "Description", typeof(string), description, value);
			}
		}
	}

	public string TargetDescription
	{
		get
		{
			return body.TargetDescription;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.TargetDescription, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "TargetDescription", typeof(string), body.TargetDescription, value);
				string targetDescription = body.TargetDescription;
				body.TargetDescription = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "TargetDescription", typeof(string), targetDescription, value);
			}
		}
	}

	public string TargetExpression
	{
		get
		{
			return body.TargetExpression;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.TargetExpression, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "TargetExpression", typeof(string), body.TargetExpression, value);
				string targetExpression = body.TargetExpression;
				body.TargetExpression = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "TargetExpression", typeof(string), targetExpression, value);
			}
		}
	}

	public string TargetFormatString
	{
		get
		{
			return body.TargetFormatString;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.TargetFormatString, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "TargetFormatString", typeof(string), body.TargetFormatString, value);
				string targetFormatString = body.TargetFormatString;
				body.TargetFormatString = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "TargetFormatString", typeof(string), targetFormatString, value);
			}
		}
	}

	public string StatusGraphic
	{
		get
		{
			return body.StatusGraphic;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.StatusGraphic, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "StatusGraphic", typeof(string), body.StatusGraphic, value);
				string statusGraphic = body.StatusGraphic;
				body.StatusGraphic = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "StatusGraphic", typeof(string), statusGraphic, value);
			}
		}
	}

	public string StatusDescription
	{
		get
		{
			return body.StatusDescription;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.StatusDescription, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "StatusDescription", typeof(string), body.StatusDescription, value);
				string statusDescription = body.StatusDescription;
				body.StatusDescription = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "StatusDescription", typeof(string), statusDescription, value);
			}
		}
	}

	public string StatusExpression
	{
		get
		{
			return body.StatusExpression;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.StatusExpression, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "StatusExpression", typeof(string), body.StatusExpression, value);
				string statusExpression = body.StatusExpression;
				body.StatusExpression = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "StatusExpression", typeof(string), statusExpression, value);
			}
		}
	}

	public string TrendGraphic
	{
		get
		{
			return body.TrendGraphic;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.TrendGraphic, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "TrendGraphic", typeof(string), body.TrendGraphic, value);
				string trendGraphic = body.TrendGraphic;
				body.TrendGraphic = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "TrendGraphic", typeof(string), trendGraphic, value);
			}
		}
	}

	public string TrendDescription
	{
		get
		{
			return body.TrendDescription;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.TrendDescription, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "TrendDescription", typeof(string), body.TrendDescription, value);
				string trendDescription = body.TrendDescription;
				body.TrendDescription = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "TrendDescription", typeof(string), trendDescription, value);
			}
		}
	}

	public string TrendExpression
	{
		get
		{
			return body.TrendExpression;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.TrendExpression, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "TrendExpression", typeof(string), body.TrendExpression, value);
				string trendExpression = body.TrendExpression;
				body.TrendExpression = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "TrendExpression", typeof(string), trendExpression, value);
			}
		}
	}

	public DateTime ModifiedTime
	{
		get
		{
			return body.ModifiedTime;
		}
		internal set
		{
			if (!PropertyHelper.AreValuesIdentical(body.ModifiedTime, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "ModifiedTime", typeof(DateTime), body.ModifiedTime, value);
				DateTime modifiedTime = body.ModifiedTime;
				body.ModifiedTime = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "ModifiedTime", typeof(DateTime), modifiedTime, value);
			}
		}
	}

	public Measure Measure
	{
		get
		{
			return body.MeasureID.Object;
		}
		internal set
		{
			if (!PropertyHelper.AreValuesIdentical(body.MeasureID.Object, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "Measure", typeof(Measure), body.MeasureID.Object, value);
				Measure oldValue = body.MeasureID.Object;
				body.MeasureID.Object = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "Measure", typeof(Measure), oldValue, value);
			}
		}
	}

	internal ObjectId _MeasureID
	{
		get
		{
			return body.MeasureID.ObjectID;
		}
		set
		{
			body.MeasureID.ObjectID = value;
		}
	}

	internal override string GetFormattedObjectPath()
	{
		if (Measure != null && Measure.Table != null)
		{
			return TomSR.ObjectPath_KPI_2Args(Measure.Name, Measure.Table.Name);
		}
		if (Measure != null)
		{
			return TomSR.ObjectPath_KPI_1Arg(Measure.Name);
		}
		return TomSR.ObjectPath_KPI_0Args;
	}

	public KPI()
	{
		body = new Body(this);
		body.Description = string.Empty;
		body.TargetDescription = string.Empty;
		body.TargetExpression = string.Empty;
		body.TargetFormatString = string.Empty;
		body.StatusGraphic = string.Empty;
		body.StatusDescription = string.Empty;
		body.StatusExpression = string.Empty;
		body.TrendGraphic = string.Empty;
		body.TrendDescription = string.Empty;
		body.TrendExpression = string.Empty;
		_Annotations = new KPIAnnotationCollection(this);
	}

	internal KPI(StringComparerInfo comparerInfo)
	{
		body = new Body(this);
		body.Description = string.Empty;
		body.TargetDescription = string.Empty;
		body.TargetExpression = string.Empty;
		body.TargetFormatString = string.Empty;
		body.StatusGraphic = string.Empty;
		body.StatusDescription = string.Empty;
		body.StatusExpression = string.Empty;
		body.TrendGraphic = string.Empty;
		body.TrendDescription = string.Empty;
		body.TrendExpression = string.Empty;
		_Annotations = new KPIAnnotationCollection(this, comparerInfo);
	}

	internal override ITxObjectBody CreateBody()
	{
		return new Body(this);
	}

	internal override MetadataObject CreateObjectOfSameType()
	{
		return new KPI();
	}

	internal override IMetadataObjectCollection GetParentCollection(MetadataObject parent)
	{
		return null;
	}

	internal override void ResolveLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
		body.MeasureID.ResolveById(objectMap, throwIfCantResolve);
	}

	internal override void ResolveCrossLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
	}

	internal override IEnumerable<IMetadataObjectCollection> GetChildrenCollections()
	{
		yield return _Annotations;
	}

	internal override IEnumerable<IObjectLink> GetLinks()
	{
		yield return body.MeasureID;
	}

	internal void CopyFrom(KPI other, CopyContext context)
	{
		base.CopyFrom(other, context);
		if (!body.IsEqualTo(other.body, context))
		{
			ObjectChangeTracker.RegisterUpcomingPropertyChange(this);
		}
		body.CopyFrom(other.body, context);
		if ((context.Flags & CopyFlags.ShallowCopy) != CopyFlags.ShallowCopy)
		{
			Annotations.CopyFrom(other.Annotations, context);
		}
	}

	internal override void CopyFrom(MetadataObject other, CopyContext context)
	{
		CopyFrom((KPI)other, context);
	}

	[Obsolete("Deprecated. Use CopyTo method instead.", false)]
	public void CopyFrom(KPI other)
	{
		CopyFrom(other, CopyFlags.UserCopy);
	}

	public void CopyTo(KPI other)
	{
		other.CopyFrom(this, CopyFlags.UserCopy);
	}

	public KPI Clone()
	{
		return CloneInternal<KPI>();
	}

	internal override void WriteAllBodyProperties(IPropertyWriter writer, WriteOptions writeOptions, int dbCompatibilityLevel)
	{
		base.WriteAllBodyProperties(writer, writeOptions, dbCompatibilityLevel);
		if (body.MeasureID.Object != null)
		{
			MetadataObject.WriteObjectId(writer, "MeasureID", body.MeasureID.Object, writeOptions);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.Description))
		{
			writer.WriteProperty("Description", body.Description);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.TargetDescription))
		{
			writer.WriteProperty("TargetDescription", body.TargetDescription);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.TargetExpression))
		{
			writer.WriteProperty("TargetExpression", body.TargetExpression);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.TargetFormatString))
		{
			writer.WriteProperty("TargetFormatString", body.TargetFormatString);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.StatusGraphic))
		{
			writer.WriteProperty("StatusGraphic", body.StatusGraphic);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.StatusDescription))
		{
			writer.WriteProperty("StatusDescription", body.StatusDescription);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.StatusExpression))
		{
			writer.WriteProperty("StatusExpression", body.StatusExpression);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.TrendGraphic))
		{
			writer.WriteProperty("TrendGraphic", body.TrendGraphic);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.TrendDescription))
		{
			writer.WriteProperty("TrendDescription", body.TrendDescription);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.TrendExpression))
		{
			writer.WriteProperty("TrendExpression", body.TrendExpression);
		}
	}

	internal override void ReadAllBodyProperties(IPropertyReader reader)
	{
		base.ReadAllBodyProperties(reader);
		if (reader.TryReadProperty<ObjectId>("MeasureID", out var propValue))
		{
			body.MeasureID.ObjectID = propValue;
		}
		if (reader.TryReadProperty<string>("Description", out var propValue2))
		{
			body.Description = propValue2;
		}
		if (reader.TryReadProperty<string>("TargetDescription", out var propValue3))
		{
			body.TargetDescription = propValue3;
		}
		if (reader.TryReadProperty<string>("TargetExpression", out var propValue4))
		{
			body.TargetExpression = propValue4;
		}
		if (reader.TryReadProperty<string>("TargetFormatString", out var propValue5))
		{
			body.TargetFormatString = propValue5;
		}
		if (reader.TryReadProperty<string>("StatusGraphic", out var propValue6))
		{
			body.StatusGraphic = propValue6;
		}
		if (reader.TryReadProperty<string>("StatusDescription", out var propValue7))
		{
			body.StatusDescription = propValue7;
		}
		if (reader.TryReadProperty<string>("StatusExpression", out var propValue8))
		{
			body.StatusExpression = propValue8;
		}
		if (reader.TryReadProperty<string>("TrendGraphic", out var propValue9))
		{
			body.TrendGraphic = propValue9;
		}
		if (reader.TryReadProperty<string>("TrendDescription", out var propValue10))
		{
			body.TrendDescription = propValue10;
		}
		if (reader.TryReadProperty<string>("TrendExpression", out var propValue11))
		{
			body.TrendExpression = propValue11;
		}
		if (reader.TryReadProperty<DateTime>("ModifiedTime", out var propValue12))
		{
			body.ModifiedTime = propValue12;
		}
	}
}
