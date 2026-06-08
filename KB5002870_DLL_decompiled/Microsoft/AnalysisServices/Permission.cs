using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("704998A9-D36C-4597-A95C-278D6093BF5B")]
[StrongNameIdentityPermission(SecurityAction.InheritanceDemand, PublicKey = "0024000004800000940000000602000000240000525341310004000001000100272736AD6E5F9586BAC2D531EABC3ACC666C2F8EC879FA94F8F7B0327D2FF2ED523448F83C3D5C5DD2DFC7BC99C5286B2C125117BF5CBE242B9D41750732B2BDFFE649C6EFB8E5526D526FDD130095ECDB7BF210809C6CDAD8824FAA9AC0310AC3CBA2AA0523567B2DFA7FE250B30FACBD62D4EC99B94AC47C7D3B28F1F6E4C8")]
[XmlRoot(Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine")]
public abstract class Permission : MajorObject
{
	private PermissionBody Body => (PermissionBody)(object)((MajorObject)this).Body;

	[XmlElement(IsNullable = false)]
	public string RoleID
	{
		get
		{
			return Body.roleID;
		}
		set
		{
			Body.roleID = value;
		}
	}

	[DefaultValue(false)]
	public bool Process
	{
		get
		{
			return Body.process;
		}
		set
		{
			Body.process = value;
		}
	}

	[DefaultValue(ReadDefinitionAccess.None)]
	public ReadDefinitionAccess ReadDefinition
	{
		get
		{
			return Body.readDefinition;
		}
		set
		{
			Body.readDefinition = value;
		}
	}

	[DefaultValue(ReadAccess.None)]
	public ReadAccess Read
	{
		get
		{
			return Body.read;
		}
		set
		{
			if (value == ReadAccess.None && this is DimensionPermission)
			{
				throw new ArgumentException(SR.InvalidPropertyValue("Read", value.ToString(), typeof(DimensionPermission).Name));
			}
			Body.read = value;
		}
	}

	[DefaultValue(WriteAccess.None)]
	public WriteAccess Write
	{
		get
		{
			return Body.write;
		}
		set
		{
			Body.write = value;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public Role Role
	{
		get
		{
			if (RoleID != null)
			{
				return RoleOrException;
			}
			return null;
		}
	}

	internal Role RoleOrException
	{
		get
		{
			Database parentDatabase = ((IMajorObject)this).ParentDatabase;
			if (parentDatabase == null)
			{
				throw Utils.CreateParentMissingException((ModelComponent)(object)this, typeof(Database));
			}
			return parentDatabase.Roles[RoleID];
		}
	}

	internal Role RoleOrNull => ((IMajorObject)this).ParentDatabase?.Roles.Find(RoleID);

	protected internal override void CopyTo(MajorObject destination, bool forceBodyLoading)
	{
		if (destination == null)
		{
			throw new ArgumentNullException("destination");
		}
		if (!(destination is Permission permission))
		{
			throw new ArgumentException(SR.Copy_InvalidDestination, "destination");
		}
		((MajorObject)this).CopyTo(destination, forceBodyLoading);
		if (((MajorObject)this).IsLoaded || forceBodyLoading)
		{
			permission.RoleID = RoleID;
			permission.Process = Process;
			permission.ReadDefinition = ReadDefinition;
			permission.Read = Read;
			permission.Write = Write;
		}
	}

	protected Permission()
	{
	}

	protected Permission(string roleId, string name, string id)
		: base(name, id)
	{
		RoleID = roleId;
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (!((NamedComponent)this).Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		if (RoleOrNull == null)
		{
			errors.Add((IModelComponent)(object)this, ValidationSR.ReferenceIsInvalid(SR.Role, RoleID, "RoleID"));
			return false;
		}
		return true;
	}
}
