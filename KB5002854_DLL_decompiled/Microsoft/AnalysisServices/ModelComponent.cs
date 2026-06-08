using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;
using Microsoft.AnalysisServices.Hosting;

namespace Microsoft.AnalysisServices;

[Designer("Microsoft.DataWarehouse.Design.ModelComponentDesigner, Microsoft.DataWarehouse, PublicKeyToken=89845dcd8080cc91", typeof(IDesigner))]
[Guid("FBB03F30-DECD-4a40-9E8F-06ACB99A0A97")]
[XmlRoot(Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine")]
public abstract class ModelComponent : Component, IModelComponent, IComponent, IDisposable, IHostableComponent
{
	private ModelComponentCollection owningCollection;

	private AnnotationCollection annotations = new AnnotationCollection();

	private IServiceProvider host;

	IModelComponentCollection IModelComponent.OwningCollection
	{
		get
		{
			return OwningCollection;
		}
		set
		{
			owningCollection = (ModelComponentCollection)value;
		}
	}

	string IModelComponent.FriendlyPath => FriendlyPath;

	protected internal abstract string KeyForCollection { get; }

	protected internal abstract string FriendlyName { get; }

	internal string FriendlyPath => GetType().Name + " " + GetObjectPath();

	[Browsable(false)]
	[XmlIgnore]
	public ModelComponentCollection OwningCollection
	{
		get
		{
			return owningCollection;
		}
		set
		{
			owningCollection = value;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public IModelComponent Parent
	{
		get
		{
			if (OwningCollection == null)
			{
				return null;
			}
			return OwningCollection.Parent;
		}
	}

	[Browsable(false)]
	[XmlArray(Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine")]
	public virtual AnnotationCollection Annotations => annotations;

	IServiceProvider IHostableComponent.Host
	{
		get
		{
			return host;
		}
		set
		{
			host = value;
		}
	}

	internal virtual ModelType GetModelType()
	{
		if (Parent is ModelComponent modelComponent)
		{
			return modelComponent.GetModelType();
		}
		return ModelType.Default;
	}

	internal virtual int GetCompatibilityLevel()
	{
		if (Parent is ModelComponent modelComponent)
		{
			return modelComponent.GetCompatibilityLevel();
		}
		return 0;
	}

	internal void ValidateCompatibility(ModelType modelType, int compatibilityLevel)
	{
		if (!IsCompatible(modelType, compatibilityLevel, out var error))
		{
			throw new InvalidOperationException(error);
		}
	}

	internal virtual bool IsCompatible(ModelType modelType, int compatibilityLevel, out string error)
	{
		error = null;
		throw new NotImplementedException();
	}

	internal string GetObjectPath()
	{
		StringCollection stringCollection = new StringCollection();
		stringCollection.Add(FriendlyName);
		ModelComponent modelComponent = Parent as ModelComponent;
		while (modelComponent != null && !(modelComponent is Database) && !(modelComponent is Server))
		{
			stringCollection.Add(modelComponent.FriendlyName);
			modelComponent = modelComponent.Parent as ModelComponent;
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int num = stringCollection.Count - 1; num >= 0; num--)
		{
			stringBuilder.Append('[');
			stringBuilder.Append(stringCollection[num]);
			stringBuilder.Append(']');
			if (num > 0)
			{
				stringBuilder.Append('.');
			}
		}
		return stringBuilder.ToString();
	}

	public virtual void Submit(bool submitPermanently)
	{
		IHostMaterializationService hostMaterializationService = (IHostMaterializationService)GetHostService(typeof(IHostMaterializationService));
		if (hostMaterializationService == null)
		{
			throw new InvalidOperationException(SR.Collections_NoServiceForAddNew(GetType()));
		}
		hostMaterializationService.UpdateMaterialization(this, submitPermanently);
	}

	public virtual void Submit()
	{
		Submit(submitPermanently: true);
	}

	protected void CopyTo(ModelComponent obj)
	{
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		if (obj == this)
		{
			throw new InvalidOperationException(SR.Copy_DestinationIsSelf);
		}
		Annotations.CopyTo(obj.Annotations);
	}

	protected void Reset()
	{
		annotations.Clear();
	}

	protected internal virtual void AfterInsert(int index)
	{
	}

	protected internal virtual void AfterMove(int fromIndex, int toIndex)
	{
	}

	protected internal virtual void BeforeRemove(bool cleanUp)
	{
	}

	protected internal virtual void AfterRemove(ModelComponentCollection collection)
	{
	}

	protected internal virtual void AddToContainer(IContainer container)
	{
		if (IsContainerVolatile(container))
		{
			return;
		}
		if (base.Container == null)
		{
			container.Add(this);
		}
		if (this is IMajorObject && !((IMajorObject)this).IsLoaded)
		{
			return;
		}
		PropertyInfo[] properties = GetType().GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (propertyInfo.GetCustomAttributes(typeof(XmlIgnoreAttribute), inherit: false).Length != 0)
			{
				continue;
			}
			Type propertyType = propertyInfo.PropertyType;
			if (propertyType.GetInterface(typeof(IComponent).Name) != null && propertyInfo.CanWrite)
			{
				AddToContainer(propertyInfo.GetValue(this, null), container);
			}
			else
			{
				if (propertyType.GetInterface(typeof(ICollection).Name) == null)
				{
					continue;
				}
				object value = propertyInfo.GetValue(this, null);
				IEnumerable enumerable = (IEnumerable)value;
				if (enumerable == null)
				{
					continue;
				}
				IOnDemandLoadableCollection onDemandLoadableCollection = value as IOnDemandLoadableCollection;
				try
				{
					onDemandLoadableCollection?.BlockOnDemandLoad(block: true);
					foreach (object item in enumerable)
					{
						AddToContainer(item, container);
					}
				}
				finally
				{
					onDemandLoadableCollection?.BlockOnDemandLoad(block: false);
				}
			}
		}
	}

	private void AddToContainer(object obj, IContainer container)
	{
		if (obj == null)
		{
			return;
		}
		if (obj is ModelComponent)
		{
			((ModelComponent)obj).AddToContainer(container);
		}
		else
		{
			if (obj is IComponent && ((IComponent)obj).Site == null)
			{
				container.Add((IComponent)obj);
			}
			if (obj is IDataItem)
			{
				IBinding source = ((IDataItem)obj).Source;
				if (source != null && source.Site == null)
				{
					container.Add(source);
				}
			}
		}
		if (!(obj is IEnumerable))
		{
			return;
		}
		foreach (object item in (IEnumerable)obj)
		{
			AddToContainer(item, container);
		}
	}

	protected internal virtual void RemoveFromContainer(IContainer container)
	{
		container.Remove(this);
		if (this is IMajorObject && !((IMajorObject)this).IsLoaded)
		{
			return;
		}
		PropertyInfo[] properties = GetType().GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (propertyInfo.GetCustomAttributes(typeof(XmlIgnoreAttribute), inherit: false).Length != 0)
			{
				continue;
			}
			Type propertyType = propertyInfo.PropertyType;
			if (propertyType.GetInterface(typeof(IComponent).Name) != null && propertyInfo.CanWrite)
			{
				RemoveFromContainer(propertyInfo.GetValue(this, null), container);
			}
			else
			{
				if (propertyType.GetInterface(typeof(ICollection).Name) == null)
				{
					continue;
				}
				IEnumerable enumerable = (IEnumerable)propertyInfo.GetValue(this, null);
				if (enumerable == null)
				{
					continue;
				}
				foreach (object item in enumerable)
				{
					RemoveFromContainer(item, container);
				}
			}
		}
	}

	private void RemoveFromContainer(object obj, IContainer container)
	{
		if (obj == null)
		{
			return;
		}
		if (obj is ModelComponent)
		{
			((ModelComponent)obj).RemoveFromContainer(container);
		}
		else if (obj is IDataItem)
		{
			container.Remove((IComponent)obj);
			IBinding source = ((IDataItem)obj).Source;
			if (source != null)
			{
				container.Remove(source);
			}
		}
		else if (obj is IComponent)
		{
			container.Remove((IComponent)obj);
		}
		if (!(obj is IEnumerable))
		{
			return;
		}
		foreach (object item in (IEnumerable)obj)
		{
			RemoveFromContainer(item, container);
		}
	}

	public bool Validate(ValidationErrorCollection errors)
	{
		return Validate(errors, includeDetailedErrors: true);
	}

	public bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors)
	{
		Server server = null;
		for (IModelComponent modelComponent = this; modelComponent != null; modelComponent = modelComponent.Parent)
		{
			server = modelComponent as Server;
			if (server != null)
			{
				break;
			}
		}
		if (server == null)
		{
			throw new AmoException(ValidationSR.ParentServerIsMissing);
		}
		return Validate(errors, includeDetailedErrors, server.Edition);
	}

	public virtual bool Validate(ValidationErrorCollection errors, bool includeDetailedErrors, ServerEdition serverEdition)
	{
		if (errors == null)
		{
			throw new ArgumentNullException("errors");
		}
		if (this is Database || this is Server)
		{
			return true;
		}
		if (Parent == null)
		{
			errors.Add(this, ValidationSR.ParentIsMissing);
			return false;
		}
		return true;
	}

	private bool IsContainerVolatile(IContainer container)
	{
		if (container == null)
		{
			return true;
		}
		if (!(container is IDesignerHost designerHost))
		{
			return false;
		}
		return designerHost.Loading;
	}

	internal object GetHostService(Type serviceType)
	{
		object obj = null;
		for (IModelComponent modelComponent = this; modelComponent != null; modelComponent = modelComponent.Parent)
		{
			IHostableComponent hostableComponent = modelComponent as IHostableComponent;
			if (modelComponent != null)
			{
				IServiceProvider serviceProvider = hostableComponent.Host;
				if (serviceProvider != null)
				{
					obj = serviceProvider.GetService(serviceType);
					if (obj != null)
					{
						break;
					}
				}
			}
		}
		if (obj == null)
		{
			return null;
		}
		return obj;
	}

	public override string ToString()
	{
		return FriendlyName;
	}
}
