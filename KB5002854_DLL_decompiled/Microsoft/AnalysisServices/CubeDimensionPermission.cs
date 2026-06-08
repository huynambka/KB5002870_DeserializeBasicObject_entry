using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("4666B2A3-340A-46f5-9D59-EEA5B95BA516")]
public sealed class CubeDimensionPermission : ModelComponent, ICloneable
{
	private string cubeDimensionID;

	private string description;

	private ReadAccess read = ReadAccess.Allowed;

	private WriteAccess write;

	private AttributePermissionCollection attributePermissions;

	protected internal override string KeyForCollection => CubeDimensionID;

	[XmlElement(IsNullable = false)]
	public string CubeDimensionID
	{
		get
		{
			return cubeDimensionID;
		}
		set
		{
			if (value != cubeDimensionID)
			{
				if (((ModelComponent)this).OwningCollection != null)
				{
					throw new InvalidOperationException(SR.PropertyCannotBeChangedForObjectInCollection("CubeDimensionID", typeof(CubeDimensionPermission).Name));
				}
				cubeDimensionID = Utils.Trim(value);
				if (Utils.AreIDsEqual(cubeDimensionID, "Measures"))
				{
					read = ReadAccess.Allowed;
				}
			}
		}
	}

	[XmlElement(IsNullable = false)]
	public string Description
	{
		get
		{
			return description;
		}
		set
		{
			description = value;
		}
	}

	public ReadAccess Read
	{
		get
		{
			return read;
		}
		set
		{
			if (value == ReadAccess.None)
			{
				throw new ArgumentException(SR.InvalidPropertyValue("Read", value.ToString(), typeof(CubeDimensionPermission).Name));
			}
			read = value;
		}
	}

	[DefaultValue(WriteAccess.None)]
	public WriteAccess Write
	{
		get
		{
			return write;
		}
		set
		{
			write = value;
		}
	}

	[Browsable(false)]
	[XmlArray]
	public AttributePermissionCollection AttributePermissions => attributePermissions;

	[Browsable(false)]
	[XmlIgnore]
	public CubeDimension CubeDimension
	{
		get
		{
			if (cubeDimensionID != null && !Utils.AreIDsEqual(cubeDimensionID, "Measures"))
			{
				return CubeDimensionOrException;
			}
			return null;
		}
	}

	internal CubeDimension CubeDimensionOrException => ParentCubeOrException.Dimensions[cubeDimensionID];

	internal CubeDimension CubeDimensionOrNull => ParentCubeOrNull?.Dimensions.Find(cubeDimensionID);

	[Browsable(false)]
	[XmlIgnore]
	public Dimension Dimension
	{
		get
		{
			if (cubeDimensionID != null && !Utils.AreIDsEqual(cubeDimensionID, "Measures"))
			{
				return DimensionOrException;
			}
			return null;
		}
	}

	internal Dimension DimensionOrException => CubeDimensionOrException.DimensionOrException;

	internal Dimension DimensionOrNull => CubeDimensionOrNull?.DimensionOrNull;

	protected internal override string FriendlyName
	{
		get
		{
			CubeDimension cubeDimensionOrNull = CubeDimensionOrNull;
			if (cubeDimensionOrNull != null)
			{
				return ((NamedComponent)cubeDimensionOrNull).Name;
			}
			return cubeDimensionID;
		}
	}

	internal CubePermission ParentOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(CubePermission));
			}
			return (CubePermission)(object)parent;
		}
	}

	internal CubePermission ParentOrNull => (CubePermission)(object)((ModelComponent)this).Parent;

	[Browsable(false)]
	[XmlIgnore]
	public CubePermission Parent => ParentOrNull;

	internal Cube ParentCubeOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(CubePermission));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Cube));
			}
			return (Cube)(object)parent;
		}
	}

	internal Cube ParentCubeOrNull
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				return null;
			}
			return (Cube)(object)parent.Parent;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public Cube ParentCube => ParentCubeOrNull;

	internal Database ParentDatabaseOrException
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(CubePermission));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Cube));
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
			parent = parent.Parent;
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
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(CubePermission));
			}
			parent = parent.Parent;
			if (parent == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Cube));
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

	private void Initialize()
	{
		attributePermissions = new AttributePermissionCollection(this);
	}

	object ICloneable.Clone()
	{
		return CopyTo(new CubeDimensionPermission());
	}

	public CubeDimensionPermission()
	{
		Initialize();
	}

	public CubeDimensionPermission(string cubeDimensionId)
	{
		Initialize();
		CubeDimensionID = cubeDimensionId;
	}

	public CubeDimensionPermission CopyTo(CubeDimensionPermission obj)
	{
		((ModelComponent)this).CopyTo((ModelComponent)(object)obj);
		obj.CubeDimensionID = CubeDimensionID;
		obj.Description = Description;
		obj.Read = Read;
		obj.Write = Write;
		((ModelComponentCollection)AttributePermissions).CopyTo((ModelComponentCollection)(object)obj.AttributePermissions);
		return obj;
	}

	public CubeDimensionPermission Clone()
	{
		return CopyTo(new CubeDimensionPermission());
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		if (!((ModelComponent)this).Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		if (Utils.AreIDsEqual(cubeDimensionID, "Measures"))
		{
			return true;
		}
		int count = errors.Count;
		CubeDimension cubeDimensionOrNull = CubeDimensionOrNull;
		if (cubeDimensionOrNull == null)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.ReferenceIsInvalid(SR.CubeDimension, cubeDimensionID, "CubeDimensionID"));
		}
		foreach (AttributePermission item in (ModelComponentCollection)AttributePermissions)
		{
			((ModelComponent)item).Validate(errors, includeDetailedErrors, serverEdition);
		}
		if (Write == WriteAccess.Allowed)
		{
			if (Read != ReadAccess.Allowed)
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
		else if (Write == WriteAccess.None && Read == ReadAccess.None)
		{
			Dimension dimensionOrNull = cubeDimensionOrNull.DimensionOrNull;
			if (dimensionOrNull != null)
			{
				bool flag = true;
				foreach (DimensionAttribute item3 in (ModelComponentCollection)dimensionOrNull.Attributes)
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
		}
		return count == errors.Count;
	}
}
