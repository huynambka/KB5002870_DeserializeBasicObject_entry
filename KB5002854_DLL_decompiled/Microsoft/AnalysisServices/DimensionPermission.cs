using System;
using System.Collections;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("67E4FF55-C379-4dd4-B5BF-67FE43509B70")]
public sealed class DimensionPermission : Permission, IMajorObject, ICloneable, IMajorObject, INamedComponent, IModelComponent, IComponent, IDisposable
{
	Type IMajorObject.BaseType => typeof(DimensionPermission);

	string IMajorObject.Path
	{
		get
		{
			IMajorObject parent = Parent;
			return ((parent == null) ? string.Empty : parent.Path) + "<DimensionPermissionID>" + ((NamedComponent)this).ID + "</DimensionPermissionID>";
		}
	}

	ObjectReference IMajorObject.ObjectReference
	{
		get
		{
			IMajorObject parent = Parent;
			if (parent != null)
			{
				ObjectReference objectReference = parent.ObjectReference;
				if (objectReference != null)
				{
					objectReference.DimensionPermissionID = ((NamedComponent)this).ID;
					return objectReference;
				}
			}
			return null;
		}
	}

	Database IMajorObject.ParentDatabase => ParentDatabaseOrNull;

	Server IMajorObject.ParentServer => ParentServerOrNull;

	Database IMajorObject.ParentDatabase => (Database)(object)ParentDatabaseOrNull;

	Server IMajorObject.ParentServer => (Server)(object)ParentServerOrNull;

	Type IMajorObject.BaseType => typeof(DimensionPermission);

	string IMajorObject.Path => ((IMajorObject)this).Path;

	IObjectReference IMajorObject.ObjectReference => (IObjectReference)(object)((IMajorObject)this).ObjectReference;

	private DimensionPermissionBody Body => (DimensionPermissionBody)(object)((MajorObject)this).Body;

	[XmlArray]
	public AttributePermissionCollection AttributePermissions => Body.attributePermissions;

	[XmlElement(IsNullable = false, Namespace = "http://schemas.microsoft.com/analysisservices/2011/engine/300/300")]
	public string AllowedRowsExpression
	{
		get
		{
			return Body.allowedRowsExpression;
		}
		set
		{
			Body.allowedRowsExpression = value;
		}
	}

	internal Dimension ParentOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Dimension));
			}
			return (Dimension)(object)parent;
		}
	}

	internal Dimension ParentOrNull => (Dimension)(object)((ModelComponent)this).Parent;

	[Browsable(false)]
	[XmlIgnore]
	public Dimension Parent => ParentOrNull;

	internal Database ParentDatabaseOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Dimension));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Database));
			}
			return (Database)(object)parent;
		}
	}

	internal Database ParentDatabaseOrNull
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				return null;
			}
			return (Database)(object)parent.Parent;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public Database ParentDatabase => ParentDatabaseOrNull;

	internal Server ParentServerOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Dimension));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Database));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Server));
			}
			return (Server)(object)parent;
		}
	}

	internal Server ParentServerOrNull
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				return null;
			}
			parent = parent.Parent;
			if (parent == null)
			{
				return null;
			}
			return (Server)(object)parent.Parent;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public Server ParentServer => ParentServerOrNull;

	void IMajorObject.WriteRef(XmlWriter writer)
	{
		((IMajorObject)ParentOrException).WriteRef(writer);
		writer.WriteElementString("DimensionPermissionID", ((NamedComponent)this).ID);
	}

	void IMajorObject.CreateBody()
	{
		((MajorObject)this).body = (MajorObjectBody)(object)new DimensionPermissionBody(this);
	}

	bool IMajorObject.DependsOn(IMajorObject obj)
	{
		if (obj == null)
		{
			return false;
		}
		Database parentDatabaseOrNull = ParentDatabaseOrNull;
		if (ParentOrNull == obj || parentDatabaseOrNull == obj || ParentServerOrNull == obj)
		{
			return true;
		}
		if (parentDatabaseOrNull != obj.ParentDatabase)
		{
			return false;
		}
		if (obj is Role && base.RoleOrNull == obj)
		{
			return true;
		}
		return false;
	}

	void IMajorObject.WriteRef(XmlWriter writer)
	{
		((IMajorObject)this).WriteRef(writer);
	}

	void IMajorObject.CreateBody()
	{
		((MajorObject)this).body = (MajorObjectBody)(object)new DimensionPermissionBody(this);
	}

	bool IMajorObject.DependsOn(IMajorObject obj)
	{
		return ((IMajorObject)this).DependsOn((IMajorObject)obj);
	}

	object ICloneable.Clone()
	{
		return CopyTo(new DimensionPermission());
	}

	protected internal override MajorObject Clone(bool forceBodyLoading)
	{
		MajorObject val = (MajorObject)(object)new DimensionPermission();
		((MajorObject)this).CopyTo(val, forceBodyLoading);
		return val;
	}

	protected internal override void CopyTo(MajorObject destination, bool forceBodyLoading)
	{
		if (destination == null)
		{
			throw new ArgumentNullException("destination");
		}
		if (!(destination is DimensionPermission dimensionPermission))
		{
			throw new ArgumentException(SR.Copy_InvalidDestination, "destination");
		}
		base.CopyTo(destination, forceBodyLoading);
		if (((MajorObject)this).IsLoaded || forceBodyLoading)
		{
			((ModelComponentCollection)AttributePermissions).CopyTo((ModelComponentCollection)(object)dimensionPermission.AttributePermissions);
			dimensionPermission.AllowedRowsExpression = AllowedRowsExpression;
		}
	}

	public DimensionPermission()
	{
	}

	public DimensionPermission(string roleId, string name, string id)
		: base(roleId, name, id)
	{
	}

	public DimensionPermission CopyTo(DimensionPermission obj)
	{
		((MajorObject)this).CopyTo((MajorObject)(object)obj, true);
		return obj;
	}

	public DimensionPermission Clone()
	{
		return CopyTo(new DimensionPermission());
	}

	public override Hashtable GetReferences(Hashtable references, bool forMajorChildrenAlso)
	{
		references = ((MajorObject)this).GetReferences(references, forMajorChildrenAlso);
		Role roleOrNull = base.RoleOrNull;
		if (roleOrNull != null)
		{
			references[roleOrNull] = null;
		}
		return references;
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (!base.Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		int count = errors.Count;
		foreach (AttributePermission item in (ModelComponentCollection)AttributePermissions)
		{
			((ModelComponent)item).Validate(errors, includeDetailedErrors, serverEdition);
		}
		if (base.Write == WriteAccess.Allowed)
		{
			if (base.Read != ReadAccess.Allowed)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.DimensionPermission_WriteAccessRequiresRead);
			}
			else
			{
				foreach (AttributePermission item2 in (ModelComponentCollection)AttributePermissions)
				{
					if (!string.IsNullOrEmpty(item2.AllowedSet) || !string.IsNullOrEmpty(item2.DeniedSet))
					{
						errors.Add((IModelComponent)(object)this, ValidationSR.DimensionPermission_WriteAccessRequiresNoAllowedOrDeniedSets);
						break;
					}
				}
			}
		}
		else if (base.Write == WriteAccess.None && base.Read == ReadAccess.None)
		{
			bool flag = true;
			foreach (DimensionAttribute item3 in (ModelComponentCollection)ParentOrException.Attributes)
			{
				if (!item3.IsAggregatable)
				{
					flag = false;
					break;
				}
			}
			if (!flag)
			{
				errors.Add((IModelComponent)(object)this, ValidationSR.DimensionPermission_AccessNoneRequiresAllAttributesAggregatable);
			}
		}
		return count == errors.Count;
	}

	internal override bool IsSyntacticallyValidID(string newValue, Type type, out string error)
	{
		return Utils.IsSyntacticallyValidID(newValue, type, out error);
	}

	internal override bool IsValidName(string newValue, Type type, ModelType modelType, int compatibilityLevel, NamedComponentCollection namedComponentCollection, out string error)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return Utils.IsValidName(newValue, type, modelType, compatibilityLevel, namedComponentCollection, out error);
	}
}
