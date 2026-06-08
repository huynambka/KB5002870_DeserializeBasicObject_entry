using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Designer("Microsoft.DataWarehouse.Design.NameComponentDesigner, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91")]
[Guid("AA77A7C5-38A3-41ad-BAE8-3101FE6A116D")]
[StrongNameIdentityPermission(SecurityAction.InheritanceDemand, PublicKey = "0024000004800000940000000602000000240000525341310004000001000100272736AD6E5F9586BAC2D531EABC3ACC666C2F8EC879FA94F8F7B0327D2FF2ED523448F83C3D5C5DD2DFC7BC99C5286B2C125117BF5CBE242B9D41750732B2BDFFE649C6EFB8E5526D526FDD130095ECDB7BF210809C6CDAD8824FAA9AC0310AC3CBA2AA0523567B2DFA7FE250B30FACBD62D4EC99B94AC47C7D3B28F1F6E4C8")]
public abstract class NamedComponent : ModelComponent, INamedComponent, IModelComponent, IComponent, IDisposable, IFormattable
{
	public const int MaxNameLength = 100;

	public const int MaxIDLength = 100;

	private string id;

	private string componentName;

	private string description;

	protected internal override string KeyForCollection => ID;

	[LocalizedCategory("PropertyCategory_Basic")]
	[LocalizedDescription("PropertyDescription_NamedComponent_ID")]
	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public string ID
	{
		get
		{
			if (id == null)
			{
				ID = Name;
			}
			return id;
		}
		set
		{
			string text = Utils.Trim(value);
			string text2 = id;
			if (text != text2)
			{
				if (base.OwningCollection != null)
				{
					throw new InvalidOperationException(SR.PropertyCannotBeChangedForObjectInCollection("ID", typeof(NamedComponent).Name));
				}
				if (!IsSyntacticallyValidID(text, GetType(), out var error))
				{
					throw new InvalidOperationException(error);
				}
				id = text;
			}
		}
	}

	[XmlIgnore]
	internal bool HasID => null != id;

	[LocalizedCategory("PropertyCategory_Basic")]
	[LocalizedDescription("PropertyDescription_NamedComponent_Name")]
	[MergableProperty(false)]
	[XmlElement("Name", IsNullable = false)]
	public string Name
	{
		get
		{
			return componentName;
		}
		set
		{
			string text = Utils.Trim(value);
			string name = Name;
			if (!(text != name))
			{
				return;
			}
			if (base.OwningCollection is NamedComponentCollection namedComponentCollection)
			{
				object obj = namedComponentCollection.BaseGetByName(text, throwIfNotFound: false);
				if (obj == this)
				{
					componentName = text;
					return;
				}
			}
			ModelType modelType = GetModelType();
			int compatibilityLevel = GetCompatibilityLevel();
			if (!IsValidName(text, GetType(), modelType, compatibilityLevel, base.OwningCollection as NamedComponentCollection, out var error))
			{
				throw new InvalidOperationException(error);
			}
			if (this is MajorObject && this is IMajorObject && ((IMajorObject)this).ParentServer != null && ((MajorObject)this).InternalState == MajorObjectState.Ready && ((IMajorObject)this).ParentServer.Connected)
			{
				((MajorObject)this).CheckBody();
			}
			componentName = text;
		}
	}

	[LocalizedCategory("PropertyCategory_Basic")]
	[LocalizedDescription("PropertyDescription_NamedComponent_Descripton")]
	[XmlElement(IsNullable = false)]
	public virtual string Description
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

	[XmlIgnore]
	public override ISite Site
	{
		get
		{
			return base.Site;
		}
		set
		{
			base.Site = value;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public string SiteID
	{
		get
		{
			if (Site == null)
			{
				return null;
			}
			return Site.Name;
		}
		set
		{
			if (Site == null)
			{
				throw new InvalidOperationException();
			}
			Site.Name = value;
		}
	}

	protected internal override string FriendlyName
	{
		get
		{
			if (componentName != null)
			{
				return componentName;
			}
			return id;
		}
	}

	string IFormattable.ToString(string format, IFormatProvider formatProvider)
	{
		if (format == null)
		{
			format = "{0:G}";
		}
		return string.Format(formatProvider, format, Name);
	}

	protected NamedComponent()
	{
	}

	protected NamedComponent(string name)
	{
		Name = name;
	}

	protected NamedComponent(string name, string id)
	{
		Name = name;
		ID = id;
	}

	internal abstract bool IsSyntacticallyValidID(string newValue, Type type, out string error);

	internal abstract bool IsValidName(string newValue, Type type, ModelType modelType, int compatibilityLevel, NamedComponentCollection namedComponentCollection, out string error);

	protected void CopyTo(NamedComponent obj)
	{
		CopyTo((ModelComponent)obj);
		if (obj.OwningCollection == null)
		{
			obj.ID = ID;
		}
		obj.Name = Name;
		obj.Description = Description;
	}

	protected new void Reset()
	{
		base.Reset();
		description = null;
	}

	internal override bool IsCompatible(ModelType modelType, int compatibilityLevel, out string error)
	{
		return IsValidName(componentName, GetType(), modelType, compatibilityLevel, null, out error);
	}

	public override string ToString()
	{
		if (componentName != null)
		{
			return componentName;
		}
		return base.ToString();
	}

	public override bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		if (!base.Validate(errors, includeDetailedErrors, serverEdition))
		{
			return false;
		}
		int count = errors.Count;
		if (Name == null)
		{
			errors.Add(this, ValidationSR.NameIsMissing);
		}
		if (ID == null)
		{
			errors.Add(this, ValidationSR.IDIsMissing);
		}
		return count == errors.Count;
	}
}
