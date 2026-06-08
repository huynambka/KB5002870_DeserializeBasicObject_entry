using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.AnalysisServices.Tabular;

public abstract class ModelRoleMember : NamedMetadataObject
{
	internal class Body : MetadataObjectBody<ModelRoleMember>
	{
		internal string MemberName;

		internal string MemberID;

		internal string IdentityProvider;

		internal RoleMemberType MemberType;

		internal DateTime ModifiedTime;

		internal ParentLink<ModelRoleMember, ModelRole> RoleID;

		public Body(ModelRoleMember owner)
			: base(owner)
		{
			base.owner = owner;
			ModifiedTime = DateTime.MinValue;
			RoleID = new ParentLink<ModelRoleMember, ModelRole>(owner, "Role");
		}

		internal bool IsEqualTo(Body other, CopyContext context)
		{
			if (!PropertyHelper.AreValuesIdentical(MemberName, other.MemberName))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(MemberID, other.MemberID))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(IdentityProvider, other.IdentityProvider))
			{
				return false;
			}
			if (!PropertyHelper.AreValuesIdentical(MemberType, other.MemberType))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties && !PropertyHelper.AreValuesIdentical(ModifiedTime, other.ModifiedTime))
			{
				return false;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				if (!RoleID.IsEqualTo(other.RoleID, context))
				{
					return false;
				}
				RoleID.CopyFrom(other.RoleID, context);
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
			MemberName = other.MemberName;
			MemberID = other.MemberID;
			IdentityProvider = other.IdentityProvider;
			MemberType = other.MemberType;
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				ModifiedTime = other.ModifiedTime;
			}
			if ((context.Flags & CopyFlags.IgnoreInferredProperties) != CopyFlags.IgnoreInferredProperties)
			{
				RoleID.CopyFrom(other.RoleID, context);
			}
		}

		internal void CopyFrom(Body other)
		{
			MemberName = other.MemberName;
			MemberID = other.MemberID;
			IdentityProvider = other.IdentityProvider;
			MemberType = other.MemberType;
			ModifiedTime = other.ModifiedTime;
			RoleID.CopyFrom(other.RoleID, ObjectChangeTracker.BodyCloneContext);
		}

		public override void CopyFrom(MetadataObjectBody<ModelRoleMember> other, CopyContext context)
		{
			base.CopyFrom(other, context);
			CopyFrom((Body)other, context);
		}

		internal void CompareWith(Body other, CompareContext context)
		{
			if (!PropertyHelper.AreValuesIdentical(MemberName, other.MemberName))
			{
				context.RegisterPropertyChange(base.Owner, "MemberName", typeof(string), PropertyFlags.DdlAndUser, other.MemberName, MemberName);
			}
			if (!PropertyHelper.AreValuesIdentical(MemberID, other.MemberID))
			{
				context.RegisterPropertyChange(base.Owner, "MemberID", typeof(string), PropertyFlags.DdlAndUser, other.MemberID, MemberID);
			}
			if (!PropertyHelper.AreValuesIdentical(IdentityProvider, other.IdentityProvider))
			{
				context.RegisterPropertyChange(base.Owner, "IdentityProvider", typeof(string), PropertyFlags.DdlAndUser, other.IdentityProvider, IdentityProvider);
			}
			if (!PropertyHelper.AreValuesIdentical(MemberType, other.MemberType))
			{
				context.RegisterPropertyChange(base.Owner, "MemberType", typeof(RoleMemberType), PropertyFlags.DdlAndUser, other.MemberType, MemberType);
			}
			if (!PropertyHelper.AreValuesIdentical(ModifiedTime, other.ModifiedTime))
			{
				context.RegisterPropertyChange(base.Owner, "ModifiedTime", typeof(DateTime), PropertyFlags.DdlAndUser | PropertyFlags.ReadOnly, other.ModifiedTime, ModifiedTime);
			}
			RoleID.CompareWith(other.RoleID, "RoleID", "Role", PropertyFlags.ReadOnly, context);
		}

		public override void CompareWith(IMetadataObjectBody other, CompareContext context)
		{
			base.CompareWith(other, context);
			CompareWith((Body)other, context);
		}
	}

	internal Body body;

	private ModelRoleMemberAnnotationCollection _Annotations;

	public override string Name
	{
		get
		{
			return ComputeName();
		}
		set
		{
			throw new InvalidOperationException(TomSR.Exception_NameCannotBeSetForReadOnlyNamedObjects);
		}
	}

	public override ObjectType ObjectType => ObjectType.RoleMembership;

	public override MetadataObject Parent
	{
		get
		{
			return body.RoleID.Object;
		}
		internal set
		{
			MetadataObject.UpdateMetadataObjectParent(body.RoleID, (ModelRole)value);
		}
	}

	internal override ObjectId ParentId => body.RoleID.ObjectID;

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

	public ModelRoleMemberAnnotationCollection Annotations => _Annotations;

	public string MemberName
	{
		get
		{
			return body.MemberName;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.MemberName, value))
			{
				if (Parent != null)
				{
					throw new InvalidOperationException(TomSR.Exception_CantChangeImmutableProperty("MemberName", "ModelRoleMember"));
				}
				ObjectChangeTracker.RegisterPropertyChanging(this, "MemberName", typeof(string), body.MemberName, value);
				string memberName = body.MemberName;
				body.MemberName = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "MemberName", typeof(string), memberName, value);
			}
		}
	}

	public string MemberID
	{
		get
		{
			return body.MemberID;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.MemberID, value))
			{
				if (Parent != null)
				{
					throw new InvalidOperationException(TomSR.Exception_CantChangeImmutableProperty("MemberID", "ModelRoleMember"));
				}
				ObjectChangeTracker.RegisterPropertyChanging(this, "MemberID", typeof(string), body.MemberID, value);
				string memberID = body.MemberID;
				body.MemberID = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "MemberID", typeof(string), memberID, value);
			}
		}
	}

	internal string IdentityProvider
	{
		get
		{
			return body.IdentityProvider;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.IdentityProvider, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "IdentityProvider", typeof(string), body.IdentityProvider, value);
				string identityProvider = body.IdentityProvider;
				body.IdentityProvider = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "IdentityProvider", typeof(string), identityProvider, value);
			}
		}
	}

	internal RoleMemberType MemberType
	{
		get
		{
			return body.MemberType;
		}
		set
		{
			if (!PropertyHelper.AreValuesIdentical(body.MemberType, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "MemberType", typeof(RoleMemberType), body.MemberType, value);
				RoleMemberType memberType = body.MemberType;
				body.MemberType = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "MemberType", typeof(RoleMemberType), memberType, value);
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

	public ModelRole Role
	{
		get
		{
			return body.RoleID.Object;
		}
		internal set
		{
			if (!PropertyHelper.AreValuesIdentical(body.RoleID.Object, value))
			{
				ObjectChangeTracker.RegisterPropertyChanging(this, "Role", typeof(Role), body.RoleID.Object, value);
				ModelRole oldValue = body.RoleID.Object;
				body.RoleID.Object = value;
				ObjectChangeTracker.RegisterPropertyChanged(this, "Role", typeof(Role), oldValue, value);
			}
		}
	}

	internal ObjectId _RoleID
	{
		get
		{
			return body.RoleID.ObjectID;
		}
		set
		{
			body.RoleID.ObjectID = value;
		}
	}

	private bool IsWindowsIdentityProvider()
	{
		return string.IsNullOrEmpty(body.IdentityProvider);
	}

	private string ComputeIdentityProviderForName()
	{
		string result = string.Empty;
		if (!IsWindowsIdentityProvider())
		{
			result = ((!body.IdentityProvider.Contains('#')) ? $"#{body.IdentityProvider}" : string.Format("#'{0}'", body.IdentityProvider.Replace("'", "''")));
		}
		return result;
	}

	private string ComputeName()
	{
		string text = (string.IsNullOrEmpty(body.MemberName) ? body.MemberID : body.MemberName);
		return text + ComputeIdentityProviderForName();
	}

	internal override string GetFormattedObjectPath()
	{
		if (Role != null)
		{
			return TomSR.ObjectPath_RoleMembership_2Args(Name, Role.Name);
		}
		return TomSR.ObjectPath_RoleMembership_1Arg(Name);
	}

	internal ModelRoleMember()
	{
		body = new Body(this);
		body.MemberName = string.Empty;
		body.MemberID = string.Empty;
		body.IdentityProvider = string.Empty;
		body.MemberType = PropertyHelper.RoleMemberTypeDefaultFromXsd(1);
		_Annotations = new ModelRoleMemberAnnotationCollection(this);
	}

	internal ModelRoleMember(StringComparerInfo comparerInfo)
	{
		body = new Body(this);
		body.MemberName = string.Empty;
		body.MemberID = string.Empty;
		body.IdentityProvider = string.Empty;
		body.MemberType = PropertyHelper.RoleMemberTypeDefaultFromXsd(1);
		_Annotations = new ModelRoleMemberAnnotationCollection(this, comparerInfo);
	}

	internal override ITxObjectBody CreateBody()
	{
		return new Body(this);
	}

	internal override IMetadataObjectCollection GetParentCollection(MetadataObject parent)
	{
		return ((ModelRole)parent).Members;
	}

	internal override void ResolveLinks(Dictionary<ObjectId, MetadataObject> objectMap, bool throwIfCantResolve)
	{
		body.RoleID.ResolveById(objectMap, throwIfCantResolve);
		if (Parent != null)
		{
			((ModelRole)Parent).Members.Add(this);
		}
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
		yield return body.RoleID;
	}

	internal void CopyFrom(ModelRoleMember other, CopyContext context)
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
		CopyFrom((ModelRoleMember)other, context);
	}

	[Obsolete("Deprecated. Use CopyTo method instead.", false)]
	public void CopyFrom(ModelRoleMember other)
	{
		CopyFrom(other, CopyFlags.UserCopy);
	}

	public void CopyTo(ModelRoleMember other)
	{
		other.CopyFrom(this, CopyFlags.UserCopy);
	}

	public ModelRoleMember Clone()
	{
		return CloneInternal<ModelRoleMember>();
	}

	internal override void WriteAllBodyProperties(IPropertyWriter writer, WriteOptions writeOptions, int dbCompatibilityLevel)
	{
		base.WriteAllBodyProperties(writer, writeOptions, dbCompatibilityLevel);
		if (body.RoleID.Object != null)
		{
			MetadataObject.WriteObjectId(writer, "RoleID", body.RoleID.Object, writeOptions);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.MemberName))
		{
			writer.WriteProperty("MemberName", body.MemberName);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.MemberID))
		{
			writer.WriteProperty("MemberID", body.MemberID);
		}
		if (!PropertyHelper.IsDefaultValueForString(body.IdentityProvider))
		{
			writer.WriteProperty("IdentityProvider", body.IdentityProvider);
		}
		if (body.MemberType != PropertyHelper.RoleMemberTypeDefaultFromXsd(1))
		{
			writer.WriteProperty("MemberType", body.MemberType);
		}
	}

	internal override void ReadAllBodyProperties(IPropertyReader reader)
	{
		base.ReadAllBodyProperties(reader);
		if (reader.TryReadProperty<ObjectId>("RoleID", out var propValue))
		{
			body.RoleID.ObjectID = propValue;
		}
		if (reader.TryReadProperty<string>("MemberName", out var propValue2))
		{
			body.MemberName = propValue2;
		}
		if (reader.TryReadProperty<string>("MemberID", out var propValue3))
		{
			body.MemberID = propValue3;
		}
		if (reader.TryReadProperty<string>("IdentityProvider", out var propValue4))
		{
			body.IdentityProvider = propValue4;
		}
		if (reader.TryReadProperty<RoleMemberType>("MemberType", out var propValue5))
		{
			body.MemberType = propValue5;
		}
		if (reader.TryReadProperty<DateTime>("ModifiedTime", out var propValue6))
		{
			body.ModifiedTime = propValue6;
		}
	}
}
